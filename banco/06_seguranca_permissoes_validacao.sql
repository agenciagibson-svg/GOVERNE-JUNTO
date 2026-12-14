-- Segurança, permissões por perfil e validação de dados.
-- Reescreve visivel, anexar, detalhe e gj_cadastro, e aplica correções pontuais em gj_crm e gj_app
-- (cada correção troca um trecho exato da função; se o trecho não existir, a migração para com erro).
set search_path = governe_junto, public, extensions;

create or replace function governe_junto.visivel(u governe_junto.usuarios, m governe_junto.manifestacoes) returns boolean language sql stable as $$
  select coalesce(
    (m.status <> 'moderacao' or governe_junto.tem(u,'moderacao')) and (
      governe_junto.tem(u,'ouvidoria') or governe_junto.tem(u,'moderacao')
      or (governe_junto.tem(u,'secretaria')   and m.secretaria_id = u.secretaria_id)
      or (governe_junto.tem(u,'equipe_campo') and m.equipe_id     = u.equipe_id)), false) $$;

create or replace function governe_junto.anexar(p_m int, p_origem text, p_autor uuid, p_fotos jsonb) returns void language plpgsql as $$
declare f jsonb;
begin
  if p_fotos is null or jsonb_typeof(p_fotos)<>'array' then return; end if;
  if jsonb_array_length(p_fotos) > 5 then raise exception 'MUITOS_ARQUIVOS'; end if;
  for f in select * from jsonb_array_elements(p_fotos) loop
    if jsonb_typeof(f) <> 'string' then raise exception 'ARQUIVO_INVALIDO'; end if;
    if length(f #>> '{}') > 900000 then raise exception 'ARQUIVO_GRANDE'; end if;
    if (f #>> '{}') !~ '^data:(image/(jpeg|png|webp|gif)|video/(mp4|webm|quicktime));base64,[A-Za-z0-9+/=]+$' then raise exception 'ARQUIVO_INVALIDO'; end if;
    insert into governe_junto.anexos(manifestacao_id,origem,autor_id,mime,dados)
      values (p_m,p_origem,p_autor,split_part(split_part(f #>> '{}',';',1),':',2), f #>> '{}');
  end loop;
end $$;

create or replace function governe_junto.detalhe(p_m int, p_interno boolean) returns jsonb language sql stable as $$
  select governe_junto.mj(m) || jsonb_build_object(
   'eventos',(select coalesce(jsonb_agg(jsonb_build_object('id',e.id,'tipo',e.tipo,'texto',e.texto,'interno',e.interno,'criado_em',e.criado_em,
        'autor',case when p_interno then (select nome from governe_junto.usuarios u where u.id=e.autor_id) end,
        'autor_admin',(select papel='admin' from governe_junto.usuarios u where u.id=e.autor_id)) order by e.criado_em),'[]'::jsonb)
      from governe_junto.eventos e where e.manifestacao_id=m.id and (p_interno or not e.interno)),
   'anexos',(select coalesce(jsonb_agg(jsonb_build_object('id',x.id,'origem',x.origem,'mime',x.mime,'dados',x.dados,'criado_em',x.criado_em) order by x.id),'[]'::jsonb)
      from governe_junto.anexos x where x.manifestacao_id=m.id and (p_interno or x.origem<>'interno')
        and x.dados ~ '^data:(image/(jpeg|png|webp|gif)|video/(mp4|webm|quicktime));base64,[A-Za-z0-9+/=]+$'),
   'apoios_politicos',(select coalesce(jsonb_agg(jsonb_build_object('vereador',v.nome,'partido',p.sigla,'motivo',ap.motivo,'criado_em',ap.criado_em)),'[]'::jsonb)
      from governe_junto.apoios_politicos ap join governe_junto.vereadores v on v.id=ap.vereador_id left join governe_junto.partidos p on p.id=v.partido_id where ap.manifestacao_id=m.id),
   'cidadao_info', case when p_interno then (select jsonb_build_object('nome',u.nome,'email',u.email,'telefone',u.telefone,'desde',u.criado_em,
        'total',(select count(*) from governe_junto.manifestacoes x where x.cidadao_id=u.id),
        'resolvidas',(select count(*) from governe_junto.manifestacoes x where x.cidadao_id=u.id and x.status in ('respondida','avaliada')),
        'nota_media',(select round(avg(nota)::numeric,1) from governe_junto.manifestacoes x where x.cidadao_id=u.id and nota is not null))
      from governe_junto.usuarios u where u.id=m.cidadao_id) else null end,
   'proximas', (select count(*) from governe_junto.manifestacoes x where x.id<>m.id and x.servico=m.servico and x.bairro_id=m.bairro_id and x.status not in ('cancelada','avaliada','respondida','moderacao'))
  ) from governe_junto.manifestacoes m where m.id=p_m $$;

create or replace function public.gj_cadastro(p_nome text, p_email text, p_senha text, p_bairro int default null, p_telefone text default null) returns jsonb
language plpgsql security definer set search_path = governe_junto, public, extensions as $$
declare uid uuid; t text;
begin
  if p_nome is null or p_email is null or p_senha is null then raise exception 'DADO_INVALIDO'; end if;
  if length(trim(p_nome)) not between 2 and 80 then raise exception 'NOME_INVALIDO'; end if;
  if trim(p_email) !~ '^[^@\s]+@[^@\s]+\.[^@\s]+$' or length(p_email) > 160 then raise exception 'EMAIL_INVALIDO'; end if;
  if length(p_senha)<4 or length(p_senha)>100 then raise exception 'SENHA_CURTA'; end if;
  if p_bairro is not null and not exists(select 1 from governe_junto.bairros where id=p_bairro) then raise exception 'BAIRRO_INVALIDO'; end if;
  if exists(select 1 from governe_junto.usuarios where lower(email)=lower(trim(p_email))) then raise exception 'EMAIL_EXISTE'; end if;
  insert into governe_junto.usuarios(email,nome,senha_hash,bairro_id,telefone) values (lower(trim(p_email)),trim(p_nome),extensions.crypt(p_senha,extensions.gen_salt('bf',10)),p_bairro,left(p_telefone,20)) returning id into uid;
  t := encode(extensions.gen_random_bytes(24),'hex');
  insert into governe_junto.sessoes(token,usuario_id) values (t,uid);
  return jsonb_build_object('token',t,'usuario',(select governe_junto.uj(u) from governe_junto.usuarios u where u.id=uid));
end $$;

create or replace function governe_junto._patch(src text, old text, novo text) returns text language plpgsql as $$
begin
  if position(old in src) = 0 then raise exception 'PATCH NAO ENCONTRADO: %', left(old,90); end if;
  return replace(src, old, novo);
end $$;

do $do$
declare s text; exc text := $n$  end case;
exception
  when invalid_text_representation or invalid_datetime_format or numeric_value_out_of_range or datetime_field_overflow or foreign_key_violation or check_violation or not_null_violation or invalid_row_count_in_limit_clause or string_data_right_truncation then raise exception 'DADO_INVALIDO';
  when unique_violation then raise exception 'JA_EXISTE';$n$;
begin
  -- ===================== gj_crm =====================
  s := pg_get_functiondef('public.gj_crm(text,text,jsonb)'::regprocedure);
  s := governe_junto._patch(s, $o$declare u governe_junto.usuarios; m governe_junto.manifestacoes; mid int;$o$, $n$declare u governe_junto.usuarios; m governe_junto.manifestacoes; ord governe_junto.ordens_servico; mid int;$n$);
  -- permissões por perfil, conferidas no servidor
  s := governe_junto._patch(s, $o$case p_acao$o$, $n$if p_acao in ('vereadores','vereador_salvar','assessores','assessor_salvar','eleitores','eleitor_salvar','grupo_salvar','visitas','visita_salvar','ranking','apoio_politico','resposta_pronta_salvar','usuarios','usuario_salvar','config_salvar','secretaria_salvar')
     and not governe_junto.tem(u,'administrador') then raise exception 'SEM_PERFIL'; end if;
  if p_acao in ('cidadaos','comunicados','comunicado_criar') and not governe_junto.tem(u,'ouvidoria') then raise exception 'SEM_PERFIL'; end if;
  if p_acao in ('os_lista','os_atualizar') and not (governe_junto.tem(u,'ouvidoria') or governe_junto.tem(u,'secretaria') or governe_junto.tem(u,'equipe_campo')) then raise exception 'SEM_PERFIL'; end if;
  if p_acao = 'os_criar' and not (governe_junto.tem(u,'ouvidoria') or governe_junto.tem(u,'secretaria')) then raise exception 'SEM_PERFIL'; end if;
  case p_acao$n$);
  -- ordens de serviço: cada perfil só vê e altera as suas
  s := governe_junto._patch(s, $o$where (governe_junto.tem(u,'ouvidoria') or governe_junto.tem(u,'secretaria') or o.equipe_id=u.equipe_id));$o$,
       $n$where coalesce(governe_junto.tem(u,'ouvidoria') or (governe_junto.tem(u,'secretaria') and e.secretaria_id=u.secretaria_id) or (governe_junto.tem(u,'equipe_campo') and o.equipe_id=u.equipe_id),false));$n$);
  s := governe_junto._patch(s, $o$    select array_agg(x::int) into ids from jsonb_array_elements_text(d->'manifestacao_ids') x;$o$,
       $n$    select array_agg(x::int) into ids from jsonb_array_elements_text(d->'manifestacao_ids') x;
    if ids is null or not exists(select 1 from equipes where id=nullif(d->>'equipe_id','')::int) then raise exception 'DADO_INVALIDO'; end if;
    if exists(select 1 from unnest(ids) x left join manifestacoes mm on mm.id=x where mm.id is null or not governe_junto.visivel(u,mm) or mm.status not in ('nova','encaminhada','andamento')) then raise exception 'NAO_PODE_ABRIR_OS'; end if;$n$);
  s := governe_junto._patch(s, $o$    select manifestacao_ids into ids from ordens_servico where id=nid;$o$,
       $n$    select * into ord from ordens_servico where id=nid;
    if ord.id is null then raise exception 'NAO_ENCONTRADA'; end if;
    if not coalesce(governe_junto.tem(u,'ouvidoria')
         or (governe_junto.tem(u,'secretaria') and exists(select 1 from equipes eq where eq.id=ord.equipe_id and eq.secretaria_id=u.secretaria_id))
         or (governe_junto.tem(u,'equipe_campo') and ord.equipe_id=u.equipe_id), false) then raise exception 'SEM_PERFIL'; end if;
    if ord.status='concluida' then raise exception 'OS_JA_CONCLUIDA'; end if;
    if d ? 'status' and coalesce(d->>'status','') not in ('agendada','execucao','concluida') then raise exception 'DADO_INVALIDO'; end if;
    if d ? 'checklist' and jsonb_typeof(d->'checklist')<>'array' then raise exception 'DADO_INVALIDO'; end if;
    ids := ord.manifestacao_ids;$n$);
  s := governe_junto._patch(s, $o$      update manifestacoes set resposta=coalesce(d->>'resposta','O serviço foi concluído pela equipe. Seguem as fotos.'), respondido_em=now(), status='respondida' where id=any(ids) and status not in ('respondida','avaliada');$o$,
       $n$      ids := array(select mm.id from manifestacoes mm where mm.id=any(ids) and mm.status in ('nova','encaminhada','andamento'));
      update manifestacoes set resposta=coalesce(nullif(trim(d->>'resposta'),''),'O serviço foi concluído pela equipe. Seguem as fotos.'), respondido_em=now(), status='respondida' where id=any(ids);$n$);
  -- moderação
  s := governe_junto._patch(s, $o$    if (d->>'aprovar')::boolean then$o$, $n$    if d->>'aprovar' is null then raise exception 'DADO_INVALIDO'; end if;
    if (d->>'aprovar')::boolean then$n$);
  s := governe_junto._patch(s, $o$      update manifestacoes set status='cancelada' where id=mid and status='moderacao';$o$,
       $n$      update manifestacoes set status='cancelada' where id=mid and status='moderacao';
      if not found then raise exception 'JA_MODERADA'; end if;$n$);
  -- resposta, nota interna e mensagem respeitam a situação da manifestação
  s := governe_junto._patch(s, $o$    if coalesce(trim(d->>'texto'),'')='' then raise exception 'RESPOSTA_VAZIA'; end if;$o$,
       $n$    if coalesce(trim(d->>'texto'),'')='' then raise exception 'RESPOSTA_VAZIA'; end if;
    if m.status not in ('nova','encaminhada','andamento','respondida') then raise exception 'NAO_PODE_RESPONDER'; end if;$n$);
  s := governe_junto._patch(s, $o$    perform governe_junto.ev(m.id,'comentario',u.id,d->>'texto',true);$o$,
       $n$    if coalesce(trim(d->>'texto'),'')='' and coalesce(jsonb_array_length(case when jsonb_typeof(d->'fotos')='array' then d->'fotos' end),0)=0 then raise exception 'RESPOSTA_VAZIA'; end if;
    perform governe_junto.ev(m.id,'comentario',u.id,coalesce(nullif(trim(d->>'texto'),''),'Foto anexada'),true);$n$);
  s := governe_junto._patch(s, $o$perform governe_junto.anexar(m.id,'equipe',u.id,d->'fotos');$o$, $n$perform governe_junto.anexar(m.id,'interno',u.id,d->'fotos');$n$);
  s := governe_junto._patch(s, $o$    perform governe_junto.ev(m.id,'mensagem',u.id,d->>'texto',false);$o$,
       $n$    if coalesce(trim(d->>'texto'),'')='' then raise exception 'RESPOSTA_VAZIA'; end if;
    if m.status in ('moderacao','cancelada') then raise exception 'NAO_PODE_RESPONDER'; end if;
    perform governe_junto.ev(m.id,'mensagem',u.id,d->>'texto',false);$n$);
  s := governe_junto._patch(s, $o$    if d ? 'status' and d->>'status' in ('encaminhada','andamento','cancelada') then update manifestacoes set status=d->>'status' where id=m.id;$o$,
       $n$    if d ? 'status' and (coalesce(d->>'status','') not in ('encaminhada','andamento','cancelada') or m.status not in ('nova','encaminhada','andamento')) then raise exception 'TRANSICAO_INVALIDA'; end if;
    if d ? 'status' and d->>'status'='cancelada' then perform governe_junto.notif(m.id,'Sua manifestação foi cancelada',coalesce(nullif(trim(d->>'motivo'),''),'Cancelada pelo órgão.')); end if;
    if d ? 'status' and d->>'status' in ('encaminhada','andamento','cancelada') then update manifestacoes set status=d->>'status' where id=m.id;$n$);
  s := governe_junto._patch(s, $o$    if d ? 'tipo' then update manifestacoes set tipo=d->>'tipo' where id=m.id; end if;$o$,
       $n$    if d ? 'tipo' and coalesce(d->>'tipo','') not in ('solicitacao','sugestao','informacao','critica','denuncia','elogio') then raise exception 'DADO_INVALIDO'; end if;
    if d ? 'tipo' then update manifestacoes set tipo=d->>'tipo' where id=m.id; end if;$n$);
  s := governe_junto._patch(s, $o$    insert into apoios_politicos(manifestacao_id,vereador_id,motivo) values ((d->>'id')::int,(d->>'vereador_id')::int,d->>'motivo') on conflict do nothing;$o$,
       $n$    select * into m from manifestacoes where id=(d->>'id')::int;
    if m.id is null or not exists(select 1 from vereadores where id=nullif(d->>'vereador_id','')::int and ativo) then raise exception 'NAO_ENCONTRADA'; end if;
    insert into apoios_politicos(manifestacao_id,vereador_id,motivo) values ((d->>'id')::int,(d->>'vereador_id')::int,left(d->>'motivo',200)) on conflict do nothing;$n$);
  -- configurações: só chaves e tipos conhecidos
  s := governe_junto._patch(s, $o$    insert into config(chave,valor) select key,value from jsonb_each(d) on conflict (chave) do update set valor=excluded.valor;$o$,
       $n$    if exists(select 1 from jsonb_object_keys(d) k where k not in ('prazo_interno_dias','moderacao_automatica','nome_orgao'))
       or (d ? 'prazo_interno_dias' and jsonb_typeof(d->'prazo_interno_dias')<>'number')
       or (d ? 'moderacao_automatica' and jsonb_typeof(d->'moderacao_automatica')<>'boolean')
       or (d ? 'nome_orgao' and jsonb_typeof(d->'nome_orgao')<>'string') then raise exception 'DADO_INVALIDO'; end if;
    if d ? 'prazo_interno_dias' and ((d->>'prazo_interno_dias')::numeric < 1 or (d->>'prazo_interno_dias')::numeric > 60 or (d->>'prazo_interno_dias')::numeric <> trunc((d->>'prazo_interno_dias')::numeric)) then raise exception 'DADO_INVALIDO'; end if;
    insert into config(chave,valor) select key,value from jsonb_each(d) on conflict (chave) do update set valor=excluded.valor;$n$);
  -- datas no fuso do Brasil
  s := governe_junto._patch(s, $o$m.criado_em::date=dia::date$o$, $n$(m.criado_em at time zone 'America/Sao_Paulo')::date=dia::date$n$);
  s := governe_junto._patch(s, $o$generate_series(current_date-29,current_date,'1 day') dia$o$, $n$generate_series((now() at time zone 'America/Sao_Paulo')::date-29,(now() at time zone 'America/Sao_Paulo')::date,'1 day') dia$n$);
  -- erros crus do banco viram códigos conhecidos
  s := governe_junto._patch(s, $o$  end case;$o$, exc);
  execute s;

  -- ===================== gj_app =====================
  s := pg_get_functiondef('public.gj_app(text,text,jsonb)'::regprocedure);
  -- manifestação de outra pessoa: só o que é público
  s := governe_junto._patch(s, $o$    if (r->>'cidadao_id')::uuid <> u.id then r := r - 'cidadao' - 'cidadao_id' - 'anexos' || jsonb_build_object('minha',false); else r := r || jsonb_build_object('minha',true); end if;$o$,
       $n$    if (r->>'cidadao_id')::uuid is distinct from u.id then
      r := jsonb_build_object('id',r->'id','protocolo',r->'protocolo','titulo',r->'titulo','servico',r->'servico','categoria',r->'categoria',
            'status',r->'status_base','status_base',r->'status_base','bairro',r->'bairro','bairro_id',r->'bairro_id','criado_em',r->'criado_em',
            'apoios',r->'apoios','resposta',r->'resposta','anexos','[]'::jsonb,
            'eventos',(select coalesce(jsonb_agg(jsonb_build_object('tipo',e->'tipo','criado_em',e->'criado_em')),'[]'::jsonb)
                       from jsonb_array_elements(r->'eventos') e where e->>'tipo' in ('criada','aprovada','encaminhada','os_aberta','respondida','avaliada')),
            'minha',false);
    else
      r := (r - 'prazo_interno' - 'responsavel' - 'responsavel_id' - 'apoios_politicos' - 'vereadores' - 'cidadao_info') || jsonb_build_object('status',r->'status_base','minha',true);
    end if;$n$);
  -- registro: serviço, tipo, tamanhos, bairro, esfera e coordenadas conferidos
  s := governe_junto._patch(s, $o$    select * into s from servicos where slug=d->>'servico';$o$,
       $n$    select * into s from servicos where slug=d->>'servico';
    if d->>'servico' is not null and s.slug is null then raise exception 'SERVICO_INVALIDO'; end if;
    if s.slug is null and coalesce(d->>'categoria','') not in ('personalizada','outro_governo') then raise exception 'SERVICO_OBRIGATORIO'; end if;
    if coalesce(d->>'tipo','solicitacao') not in ('solicitacao','sugestao','informacao','critica','denuncia','elogio') then raise exception 'DADO_INVALIDO'; end if;
    if length(coalesce(d->>'titulo',''))>120 or length(coalesce(d->>'descricao',''))>2000 or length(coalesce(d->>'endereco',''))>200 then raise exception 'TEXTO_LONGO'; end if;
    if nullif(d->>'bairro_id','') is null or not exists(select 1 from bairros where id=(d->>'bairro_id')::int) then raise exception 'BAIRRO_INVALIDO'; end if;
    if d->>'esfera' is not null and d->>'esfera' not in ('Governo do Estado','Governo Federal') then raise exception 'DADO_INVALIDO'; end if;
    if nullif(d->>'lat','') is not null and ((d->>'lat')::float8 < -90 or (d->>'lat')::float8 > 90 or coalesce(nullif(d->>'lng','')::float8,999) < -180 or coalesce(nullif(d->>'lng','')::float8,999) > 180) then raise exception 'DADO_INVALIDO'; end if;$n$);
  -- nota de 0 a 5, uma vez só, depois da resposta
  s := governe_junto._patch(s, $o$    update manifestacoes set nota=(d->>'nota')::int, comentario_nota=d->>'comentario', avaliado_em=now(), status='avaliada'$o$,
       $n$    if coalesce(d->>'nota','') !~ '^[0-5]$' then raise exception 'NOTA_INVALIDA'; end if;
    update manifestacoes set nota=(d->>'nota')::int, comentario_nota=left(d->>'comentario',500), avaliado_em=now(), status='avaliada'$n$);
  s := governe_junto._patch(s, $o$where id=mid and cidadao_id=u.id and status in ('respondida','avaliada');$o$, $n$where id=mid and cidadao_id=u.id and status='respondida';$n$);
  -- "Eu também" só em manifestação publicada e de outra pessoa
  s := governe_junto._patch(s, $o$    if exists(select 1 from apoios where manifestacao_id=mid and usuario_id=u.id) then delete from apoios$o$,
       $n$    if not exists(select 1 from manifestacoes where id=mid and status not in ('moderacao','cancelada') and cidadao_id is distinct from u.id) then raise exception 'NAO_ENCONTRADA'; end if;
    if exists(select 1 from apoios where manifestacao_id=mid and usuario_id=u.id) then delete from apoios$n$);
  s := governe_junto._patch(s, $o$  end case;$o$, exc);
  execute s;
end $do$;

drop function governe_junto._patch(text,text,text);

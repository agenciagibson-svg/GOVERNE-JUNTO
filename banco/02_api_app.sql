set search_path = governe_junto, public, extensions;

create or replace function governe_junto.st(m governe_junto.manifestacoes) returns text language sql stable as $$
  select case when m.status in ('nova','encaminhada','andamento') and m.prazo_interno < now() then 'sem_resposta' else m.status end $$;

create or replace function governe_junto.mj(m governe_junto.manifestacoes) returns jsonb language sql stable as $$
 select jsonb_build_object('id',m.id,'protocolo',m.protocolo,'tipo',m.tipo,'servico',m.servico,'categoria',m.categoria,'titulo',m.titulo,'descricao',m.descricao,
 'status', governe_junto.st(m), 'status_base', m.status, 'bairro_id',m.bairro_id,'bairro',(select nome from governe_junto.bairros b where b.id=m.bairro_id),
 'endereco',m.endereco,'lat',m.lat,'lng',m.lng,'secretaria_id',m.secretaria_id,'secretaria',(select nome from governe_junto.secretarias s where s.id=m.secretaria_id),
 'equipe_id',m.equipe_id,'equipe',(select nome from governe_junto.equipes e where e.id=m.equipe_id),'responsavel_id',m.responsavel_id,
 'responsavel',(select nome from governe_junto.usuarios u where u.id=m.responsavel_id),'prazo_interno',m.prazo_interno,'anonimo',m.anonimo,'esfera',m.esfera,
 'resposta',m.resposta,'respondido_em',m.respondido_em,'nota',m.nota,'comentario_nota',m.comentario_nota,'avaliado_em',m.avaliado_em,
 'criado_em',m.criado_em,'atualizado_em',m.atualizado_em,
 'apoios',(select count(*) from governe_junto.apoios a where a.manifestacao_id=m.id),
 'cidadao_id', m.cidadao_id, 'cidadao', case when m.anonimo then 'Anônimo' else (select nome from governe_junto.usuarios u where u.id=m.cidadao_id) end,
 'n_anexos',(select count(*) from governe_junto.anexos x where x.manifestacao_id=m.id),
 'vereadores',(select coalesce(jsonb_agg(v.nome),'[]'::jsonb) from governe_junto.apoios_politicos ap join governe_junto.vereadores v on v.id=ap.vereador_id where ap.manifestacao_id=m.id)) $$;

create or replace function governe_junto.uj(u governe_junto.usuarios) returns jsonb language sql stable as $$
 select jsonb_build_object('id',u.id,'email',u.email,'nome',u.nome,'papel',u.papel,'perfis',to_jsonb(u.perfis),'secretaria_id',u.secretaria_id,
 'secretaria',(select nome from governe_junto.secretarias s where s.id=u.secretaria_id),'equipe_id',u.equipe_id,
 'equipe',(select nome from governe_junto.equipes e where e.id=u.equipe_id),'bairro_id',u.bairro_id,
 'bairro',(select nome from governe_junto.bairros b where b.id=u.bairro_id),'telefone',u.telefone,'cargo',u.cargo,'ativo',u.ativo,
 'criado_em',u.criado_em,'ultimo_acesso',u.ultimo_acesso) $$;

create or replace function governe_junto.sessao(p_token text) returns governe_junto.usuarios language plpgsql stable as $$
declare u governe_junto.usuarios;
begin
  select us.* into u from governe_junto.sessoes s join governe_junto.usuarios us on us.id=s.usuario_id
   where s.token=p_token and s.expira_em>now() and us.ativo;
  if u.id is null then raise exception 'SESSAO_INVALIDA'; end if;
  return u;
end $$;

create or replace function governe_junto.tem(u governe_junto.usuarios, p text) returns boolean language sql immutable as $$
  select u.papel='admin' and ('administrador' = any(u.perfis) or p = any(u.perfis)) $$;

create or replace function governe_junto.ev(p_m int, p_tipo text, p_autor uuid, p_texto text, p_interno boolean default false) returns void language sql as $$
  insert into governe_junto.eventos(manifestacao_id,tipo,autor_id,texto,interno) values (p_m,p_tipo,p_autor,p_texto,p_interno);
  update governe_junto.manifestacoes set atualizado_em=now() where id=p_m; $$;

create or replace function governe_junto.notif(p_m int, p_titulo text, p_texto text) returns void language sql as $$
  insert into governe_junto.notificacoes(usuario_id,titulo,texto,manifestacao_id)
  select cidadao_id,p_titulo,p_texto,id from governe_junto.manifestacoes where id=p_m and cidadao_id is not null; $$;

create or replace function governe_junto.anexar(p_m int, p_origem text, p_autor uuid, p_fotos jsonb) returns void language plpgsql as $$
declare f jsonb;
begin
  if p_fotos is null or jsonb_typeof(p_fotos)<>'array' then return; end if;
  for f in select * from jsonb_array_elements(p_fotos) loop
    if length(f #>> '{}') > 900000 then raise exception 'ARQUIVO_GRANDE'; end if;
    insert into governe_junto.anexos(manifestacao_id,origem,autor_id,mime,dados)
      values (p_m,p_origem,p_autor,split_part(split_part(f #>> '{}',';',1),':',2), f #>> '{}');
  end loop;
end $$;

create or replace function governe_junto.detalhe(p_m int, p_interno boolean) returns jsonb language sql stable as $$
  select governe_junto.mj(m) || jsonb_build_object(
   'eventos',(select coalesce(jsonb_agg(jsonb_build_object('id',e.id,'tipo',e.tipo,'texto',e.texto,'interno',e.interno,'criado_em',e.criado_em,
        'autor',(select nome from governe_junto.usuarios u where u.id=e.autor_id),'autor_admin',(select papel='admin' from governe_junto.usuarios u where u.id=e.autor_id)) order by e.criado_em),'[]'::jsonb)
      from governe_junto.eventos e where e.manifestacao_id=m.id and (p_interno or not e.interno)),
   'anexos',(select coalesce(jsonb_agg(jsonb_build_object('id',x.id,'origem',x.origem,'mime',x.mime,'dados',x.dados,'criado_em',x.criado_em) order by x.id),'[]'::jsonb) from governe_junto.anexos x where x.manifestacao_id=m.id),
   'apoios_politicos',(select coalesce(jsonb_agg(jsonb_build_object('vereador',v.nome,'partido',p.sigla,'motivo',ap.motivo,'criado_em',ap.criado_em)),'[]'::jsonb)
      from governe_junto.apoios_politicos ap join governe_junto.vereadores v on v.id=ap.vereador_id left join governe_junto.partidos p on p.id=v.partido_id where ap.manifestacao_id=m.id),
   'cidadao_info', case when p_interno then (select jsonb_build_object('nome',u.nome,'email',u.email,'telefone',u.telefone,'desde',u.criado_em,
        'total',(select count(*) from governe_junto.manifestacoes x where x.cidadao_id=u.id),
        'resolvidas',(select count(*) from governe_junto.manifestacoes x where x.cidadao_id=u.id and x.status in ('respondida','avaliada')),
        'nota_media',(select round(avg(nota)::numeric,1) from governe_junto.manifestacoes x where x.cidadao_id=u.id and nota is not null))
      from governe_junto.usuarios u where u.id=m.cidadao_id) else null end,
   'proximas', (select count(*) from governe_junto.manifestacoes x where x.id<>m.id and x.servico=m.servico and x.bairro_id=m.bairro_id and x.status not in ('cancelada','avaliada','respondida'))
  ) from governe_junto.manifestacoes m where m.id=p_m $$;

-- ===================== LOGIN =====================
create or replace function public.gj_login(p_email text, p_senha text, p_app text default 'app') returns jsonb
language plpgsql security definer set search_path = governe_junto, public, extensions as $$
declare u governe_junto.usuarios; t text;
begin
  select * into u from governe_junto.usuarios where lower(email)=lower(trim(p_email)) and ativo;
  if u.id is null or u.senha_hash <> extensions.crypt(p_senha, u.senha_hash) then raise exception 'LOGIN_INVALIDO'; end if;
  if p_app='crm' and u.papel<>'admin' then raise exception 'SEM_ACESSO_CRM'; end if;
  t := encode(extensions.gen_random_bytes(24),'hex');
  insert into governe_junto.sessoes(token,usuario_id) values (t,u.id);
  update governe_junto.usuarios set ultimo_acesso=now() where id=u.id;
  return jsonb_build_object('token',t,'usuario',governe_junto.uj(u));
end $$;

create or replace function public.gj_cadastro(p_nome text, p_email text, p_senha text, p_bairro int default null, p_telefone text default null) returns jsonb
language plpgsql security definer set search_path = governe_junto, public, extensions as $$
declare uid uuid; t text;
begin
  if length(coalesce(p_senha,''))<4 then raise exception 'SENHA_CURTA'; end if;
  if exists(select 1 from governe_junto.usuarios where lower(email)=lower(trim(p_email))) then raise exception 'EMAIL_EXISTE'; end if;
  insert into governe_junto.usuarios(email,nome,senha_hash,bairro_id,telefone) values (lower(trim(p_email)),trim(p_nome),extensions.crypt(p_senha,extensions.gen_salt('bf')),p_bairro,p_telefone) returning id into uid;
  t := encode(extensions.gen_random_bytes(24),'hex');
  insert into governe_junto.sessoes(token,usuario_id) values (t,uid);
  return jsonb_build_object('token',t,'usuario',(select governe_junto.uj(u) from governe_junto.usuarios u where u.id=uid));
end $$;

-- ===================== APP DO CIDADÃO =====================
create or replace function public.gj_app(p_token text, p_acao text, d jsonb default '{}'::jsonb) returns jsonb
language plpgsql security definer set search_path = governe_junto, public, extensions as $$
declare u governe_junto.usuarios; mid int; r jsonb; s governe_junto.servicos;
begin
  u := governe_junto.sessao(p_token);
  case p_acao
  when 'me' then
    return jsonb_build_object('usuario',governe_junto.uj(u),
      'nao_lidas',(select count(*) from notificacoes where usuario_id=u.id and not lida),
      'bairros',(select jsonb_agg(jsonb_build_object('id',id,'nome',nome,'lat',lat,'lng',lng) order by nome) from bairros),
      'servicos',(select jsonb_agg(jsonb_build_object('slug',slug,'nome',nome) order by ordem) from servicos),
      'stats',jsonb_build_object('registradas',(select count(*) from manifestacoes where cidadao_id=u.id),
         'resolvidas',(select count(*) from manifestacoes where cidadao_id=u.id and status in ('respondida','avaliada')),
         'no_bairro',(select count(*) from manifestacoes where bairro_id=u.bairro_id and status not in ('cancelada','moderacao','avaliada'))));
  when 'minhas' then
    return (select coalesce(jsonb_agg(governe_junto.mj(m) order by m.criado_em desc),'[]') from manifestacoes m where m.cidadao_id=u.id);
  when 'detalhe' then
    mid := (d->>'id')::int;
    if not exists(select 1 from manifestacoes where id=mid and (cidadao_id=u.id or status not in ('moderacao','cancelada'))) then raise exception 'NAO_ENCONTRADA'; end if;
    r := governe_junto.detalhe(mid,false);
    if (r->>'cidadao_id')::uuid <> u.id then r := r - 'cidadao' - 'cidadao_id' - 'anexos' || jsonb_build_object('minha',false); else r := r || jsonb_build_object('minha',true); end if;
    return r || jsonb_build_object('apoiei',exists(select 1 from apoios where manifestacao_id=mid and usuario_id=u.id));
  when 'similares' then
    return (select coalesce(jsonb_agg(jsonb_build_object('id',m.id,'titulo',m.titulo,'protocolo',m.protocolo,'apoios',(select count(*) from apoios a where a.manifestacao_id=m.id),'status',m.status)),'[]')
      from manifestacoes m where m.servico=d->>'servico' and m.bairro_id=(d->>'bairro_id')::int and m.status not in ('cancelada','moderacao','avaliada','respondida') and m.cidadao_id<>u.id);
  when 'criar' then
    select * into s from servicos where slug=d->>'servico';
    insert into manifestacoes(protocolo,tipo,servico,categoria,titulo,descricao,status,cidadao_id,bairro_id,endereco,lat,lng,secretaria_id,anonimo,esfera)
    values ('GJ-'||lpad(nextval('protocolo_seq')::text,6,'0'), coalesce(d->>'tipo','solicitacao'), s.slug, coalesce(d->>'categoria','servico'),
      coalesce(nullif(trim(d->>'titulo'),''), s.nome, 'Manifestação'), d->>'descricao',
      case when coalesce((select (valor)::text::boolean from config where chave='moderacao_automatica'),false) then 'nova' else 'moderacao' end,
      u.id, nullif(d->>'bairro_id','')::int, d->>'endereco', nullif(d->>'lat','')::float8, nullif(d->>'lng','')::float8, s.secretaria_id,
      coalesce((d->>'anonimo')::boolean,false), d->>'esfera')
    returning id into mid;
    perform governe_junto.anexar(mid,'cidadao',u.id,d->'fotos');
    perform governe_junto.ev(mid,'criada',u.id,'Registrada pelo app');
    if (select status from manifestacoes where id=mid)='nova' then
      update manifestacoes set prazo_interno=now()+make_interval(days=>coalesce((select (valor)::text::int from config where chave='prazo_interno_dias'),5)) where id=mid;
    end if;
    return governe_junto.mj((select m from manifestacoes m where id=mid));
  when 'avaliar' then
    mid := (d->>'id')::int;
    update manifestacoes set nota=(d->>'nota')::int, comentario_nota=d->>'comentario', avaliado_em=now(), status='avaliada'
      where id=mid and cidadao_id=u.id and status in ('respondida','avaliada');
    if not found then raise exception 'NAO_PODE_AVALIAR'; end if;
    perform governe_junto.ev(mid,'avaliada',u.id,'Nota '||(d->>'nota')||coalesce(' · '||nullif(d->>'comentario',''),''));
    return governe_junto.detalhe(mid,false);
  when 'cancelar' then
    mid := (d->>'id')::int;
    update manifestacoes set status='cancelada' where id=mid and cidadao_id=u.id and status in ('moderacao','nova','encaminhada');
    if not found then raise exception 'NAO_PODE_CANCELAR'; end if;
    perform governe_junto.ev(mid,'cancelada',u.id,coalesce(d->>'motivo','Cancelada pelo cidadão'));
    return jsonb_build_object('ok',true);
  when 'apoiar' then
    mid := (d->>'id')::int;
    if exists(select 1 from apoios where manifestacao_id=mid and usuario_id=u.id) then delete from apoios where manifestacao_id=mid and usuario_id=u.id;
    else insert into apoios(manifestacao_id,usuario_id) values (mid,u.id); end if;
    return jsonb_build_object('apoios',(select count(*) from apoios where manifestacao_id=mid),'apoiei',exists(select 1 from apoios where manifestacao_id=mid and usuario_id=u.id));
  when 'proximas' then
    return (select coalesce(jsonb_agg(jsonb_build_object('id',m.id,'titulo',m.titulo,'servico',m.servico,'categoria',m.categoria,'status',m.status,'bairro',b.nome,'bairro_id',m.bairro_id,
        'lat',m.lat,'lng',m.lng,'criado_em',m.criado_em,'minha',m.cidadao_id=u.id,'apoios',(select count(*) from apoios a where a.manifestacao_id=m.id),
        'apoiei',exists(select 1 from apoios a where a.manifestacao_id=m.id and a.usuario_id=u.id)) order by (m.bairro_id=u.bairro_id) desc, m.criado_em desc),'[]')
      from manifestacoes m left join bairros b on b.id=m.bairro_id where m.status not in ('cancelada','moderacao') and m.criado_em > now()-interval '120 days');
  when 'notificacoes' then
    return jsonb_build_object('notificacoes',(select coalesce(jsonb_agg(jsonb_build_object('id',id,'titulo',titulo,'texto',texto,'manifestacao_id',manifestacao_id,'lida',lida,'criado_em',criado_em) order by criado_em desc),'[]') from notificacoes where usuario_id=u.id),
      'comunicados',(select coalesce(jsonb_agg(jsonb_build_object('id',c.id,'titulo',c.titulo,'texto',c.texto,'bairro',b.nome,'enviado_em',c.enviado_em) order by c.enviado_em desc),'[]') from comunicados c left join bairros b on b.id=c.bairro_id where c.bairro_id is null or c.bairro_id=u.bairro_id));
  when 'ler_notificacoes' then
    update notificacoes set lida=true where usuario_id=u.id; return jsonb_build_object('ok',true);
  when 'perfil_salvar' then
    update usuarios set nome=coalesce(nullif(trim(d->>'nome'),''),nome), telefone=d->>'telefone', bairro_id=nullif(d->>'bairro_id','')::int where id=u.id;
    return (select governe_junto.uj(x) from usuarios x where x.id=u.id);
  when 'sair' then
    delete from sessoes where token=p_token; return jsonb_build_object('ok',true);
  else raise exception 'ACAO_INVALIDA';
  end case;
end $$;

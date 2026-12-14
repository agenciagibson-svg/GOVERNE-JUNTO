set search_path = governe_junto, public, extensions;

create or replace function governe_junto.visivel(u governe_junto.usuarios, m governe_junto.manifestacoes) returns boolean language sql stable as $$
  select governe_junto.tem(u,'ouvidoria') or governe_junto.tem(u,'moderacao')
    or (governe_junto.tem(u,'secretaria') and m.secretaria_id = u.secretaria_id)
    or (governe_junto.tem(u,'equipe_campo') and m.equipe_id = u.equipe_id) $$;

create or replace function public.gj_crm(p_token text, p_acao text, d jsonb default '{}'::jsonb) returns jsonb
language plpgsql security definer set search_path = governe_junto, public, extensions as $$
declare u governe_junto.usuarios; m governe_junto.manifestacoes; mid int; r jsonb; nid int; ids int[]; v text; prazo int;
begin
  u := governe_junto.sessao(p_token);
  if u.papel<>'admin' then raise exception 'SEM_ACESSO_CRM'; end if;
  prazo := coalesce((select (valor)::text::int from config where chave='prazo_interno_dias'),5);
  case p_acao
  when 'meta' then
    return jsonb_build_object('usuario',governe_junto.uj(u),
      'secretarias',(select coalesce(jsonb_agg(jsonb_build_object('id',id,'nome',nome,'sigla',sigla,'cor',cor) order by nome),'[]') from secretarias),
      'equipes',(select coalesce(jsonb_agg(jsonb_build_object('id',e.id,'nome',e.nome,'secretaria_id',e.secretaria_id,'lider',e.lider) order by e.nome),'[]') from equipes e),
      'bairros',(select coalesce(jsonb_agg(jsonb_build_object('id',id,'nome',nome,'lat',lat,'lng',lng) order by nome),'[]') from bairros),
      'servicos',(select coalesce(jsonb_agg(jsonb_build_object('slug',slug,'nome',nome,'secretaria_id',secretaria_id) order by ordem),'[]') from servicos),
      'equipe_crm',(select coalesce(jsonb_agg(jsonb_build_object('id',id,'nome',nome,'perfis',to_jsonb(perfis),'secretaria_id',secretaria_id) order by nome),'[]') from usuarios where papel='admin' and ativo),
      'vereadores',(select coalesce(jsonb_agg(jsonb_build_object('id',v.id,'nome',v.nome,'partido',p.sigla) order by v.nome),'[]') from vereadores v left join partidos p on p.id=v.partido_id where v.ativo),
      'partidos',(select coalesce(jsonb_agg(jsonb_build_object('id',id,'sigla',sigla,'nome',nome,'cor',cor) order by sigla),'[]') from partidos),
      'grupos',(select coalesce(jsonb_agg(jsonb_build_object('id',id,'nome',nome,'vereador_id',vereador_id) order by nome),'[]') from grupos_eleitores),
      'respostas_prontas',(select coalesce(jsonb_agg(jsonb_build_object('id',id,'titulo',titulo,'texto',texto) order by id),'[]') from respostas_prontas),
      'config',(select coalesce(jsonb_object_agg(chave,valor),'{}') from config),
      'contadores',jsonb_build_object(
        'caixa',(select count(*) from manifestacoes m where m.status in ('nova','encaminhada') and governe_junto.visivel(u,m)),
        'moderacao',(select count(*) from manifestacoes where status='moderacao'),
        'os',(select count(*) from ordens_servico o where o.status<>'concluida' and (not governe_junto.tem(u,'equipe_campo') or governe_junto.tem(u,'ouvidoria') or o.equipe_id=u.equipe_id))));
  when 'resumo' then
    return jsonb_build_object(
      'por_status',(select coalesce(jsonb_object_agg(s,n),'{}') from (select governe_junto.st(m) s,count(*) n from manifestacoes m where governe_junto.visivel(u,m) group by 1) x),
      'nota_media',(select round(avg(nota)::numeric,1) from manifestacoes m where nota is not null and governe_junto.visivel(u,m)),
      'avaliacoes',(select count(*) from manifestacoes m where nota is not null and governe_junto.visivel(u,m)),
      'respondidas_30',(select count(*) from manifestacoes m where respondido_em>now()-interval '30 days' and governe_junto.visivel(u,m)),
      'total_30',(select count(*) from manifestacoes m where criado_em>now()-interval '30 days' and governe_junto.visivel(u,m)),
      'tempo_medio_h',(select round(avg(extract(epoch from respondido_em-criado_em)/3600)::numeric,0) from manifestacoes m where respondido_em is not null and governe_junto.visivel(u,m)),
      'por_dia',(select jsonb_agg(jsonb_build_object('dia',dia::date,'n',(select count(*) from manifestacoes m where m.criado_em::date=dia::date and governe_junto.visivel(u,m))) order by dia)
           from generate_series(current_date-29,current_date,'1 day') dia),
      'por_servico',(select coalesce(jsonb_agg(jsonb_build_object('servico',coalesce(m.servico,m.categoria),'n',n) order by n desc),'[]') from (select servico,categoria,count(*) n from manifestacoes m where governe_junto.visivel(u,m) and status<>'cancelada' group by 1,2) m),
      'por_bairro',(select coalesce(jsonb_agg(jsonb_build_object('bairro',b.nome,'bairro_id',b.id,'n',x.n) order by x.n desc),'[]') from (select bairro_id,count(*) n from manifestacoes m where governe_junto.visivel(u,m) and status<>'cancelada' group by 1 order by 2 desc limit 8) x join bairros b on b.id=x.bairro_id),
      'por_secretaria',(select coalesce(jsonb_agg(jsonb_build_object('secretaria',s.nome,'nota',x.nota,'n',x.n,'abertas',x.abertas) order by x.n desc),'[]') from (select secretaria_id,round(avg(nota)::numeric,1) nota,count(*) n,count(*) filter (where status in ('nova','encaminhada','andamento')) abertas from manifestacoes m where governe_junto.visivel(u,m) and secretaria_id is not null group by 1) x join secretarias s on s.id=x.secretaria_id),
      'notas',(select jsonb_agg(jsonb_build_object('nota',g,'n',(select count(*) from manifestacoes m where nota=g and governe_junto.visivel(u,m))) order by g) from generate_series(0,5) g),
      'fila',(select coalesce(jsonb_agg(governe_junto.mj(m) order by m.prazo_interno),'[]') from (select * from manifestacoes m where m.status in ('nova','encaminhada','andamento') and governe_junto.visivel(u,m) order by prazo_interno limit 5) m));
  when 'lista' then
    return (select coalesce(jsonb_agg(governe_junto.mj(m) order by m.criado_em desc),'[]') from (
      select * from manifestacoes m where governe_junto.visivel(u,m)
        and (coalesce(d->>'status','')='' or (d->>'status'='abertas' and governe_junto.st(m) in ('nova','encaminhada','andamento','sem_resposta')) or governe_junto.st(m)=d->>'status' or m.status=d->>'status')
        and (coalesce(d->>'servico','')='' or m.servico=d->>'servico' or m.categoria=d->>'servico')
        and (coalesce(d->>'bairro_id','')='' or m.bairro_id=(d->>'bairro_id')::int)
        and (coalesce(d->>'secretaria_id','')='' or m.secretaria_id=(d->>'secretaria_id')::int)
        and (coalesce(d->>'cidadao_id','')='' or m.cidadao_id=(d->>'cidadao_id')::uuid)
        and (coalesce(d->>'busca','')='' or m.titulo ilike '%'||(d->>'busca')||'%' or m.protocolo ilike '%'||(d->>'busca')||'%' or m.descricao ilike '%'||(d->>'busca')||'%' or m.endereco ilike '%'||(d->>'busca')||'%')
        and (coalesce(d->>'status','')='moderacao' or m.status<>'moderacao' or governe_junto.tem(u,'moderacao'))
      order by m.criado_em desc limit coalesce((d->>'limite')::int,300)) m);
  when 'detalhe' then
    select * into m from manifestacoes where id=(d->>'id')::int;
    if m.id is null or not governe_junto.visivel(u,m) then raise exception 'NAO_ENCONTRADA'; end if;
    if m.status='nova' then update manifestacoes set status='encaminhada' where id=m.id and secretaria_id is not null and false; end if;
    return governe_junto.detalhe(m.id,true);
  when 'atualizar' then
    select * into m from manifestacoes where id=(d->>'id')::int;
    if m.id is null or not governe_junto.visivel(u,m) then raise exception 'NAO_ENCONTRADA'; end if;
    if d ? 'secretaria_id' and (d->>'secretaria_id')::int is distinct from m.secretaria_id then
      update manifestacoes set secretaria_id=(d->>'secretaria_id')::int, status=case when status='nova' then 'encaminhada' else status end where id=m.id;
      perform governe_junto.ev(m.id,'encaminhada',u.id,'Encaminhada à '||(select nome from secretarias where id=(d->>'secretaria_id')::int));
      perform governe_junto.notif(m.id,'Sua manifestação foi encaminhada',(select nome from secretarias where id=(d->>'secretaria_id')::int)||' vai cuidar do '||m.protocolo||'.');
    end if;
    if d ? 'responsavel_id' then update manifestacoes set responsavel_id=nullif(d->>'responsavel_id','')::uuid where id=m.id;
      perform governe_junto.ev(m.id,'responsavel',u.id,'Responsável: '||coalesce((select nome from usuarios where id=nullif(d->>'responsavel_id','')::uuid),'nenhum'),true); end if;
    if d ? 'equipe_id' then update manifestacoes set equipe_id=nullif(d->>'equipe_id','')::int where id=m.id; end if;
    if d ? 'tipo' then update manifestacoes set tipo=d->>'tipo' where id=m.id; end if;
    if d ? 'prazo_interno' then update manifestacoes set prazo_interno=(d->>'prazo_interno')::timestamptz where id=m.id;
      perform governe_junto.ev(m.id,'prazo',u.id,'Prazo interno alterado',true); end if;
    if d ? 'status' and d->>'status' in ('encaminhada','andamento','cancelada') then update manifestacoes set status=d->>'status' where id=m.id;
      perform governe_junto.ev(m.id,d->>'status',u.id,coalesce(d->>'motivo','Situação alterada')); end if;
    return governe_junto.detalhe(m.id,true);
  when 'responder' then
    select * into m from manifestacoes where id=(d->>'id')::int;
    if m.id is null or not governe_junto.visivel(u,m) then raise exception 'NAO_ENCONTRADA'; end if;
    if coalesce(trim(d->>'texto'),'')='' then raise exception 'RESPOSTA_VAZIA'; end if;
    update manifestacoes set resposta=d->>'texto', respondido_em=now(), status='respondida' where id=m.id;
    perform governe_junto.anexar(m.id,'orgao',u.id,d->'fotos');
    perform governe_junto.ev(m.id,'respondida',u.id,d->>'texto');
    perform governe_junto.notif(m.id,'A prefeitura respondeu','Veja a resposta do '||m.protocolo||' e dê sua nota de 0 a 5.');
    return governe_junto.detalhe(m.id,true);
  when 'nota_interna' then
    select * into m from manifestacoes where id=(d->>'id')::int;
    if m.id is null or not governe_junto.visivel(u,m) then raise exception 'NAO_ENCONTRADA'; end if;
    perform governe_junto.ev(m.id,'comentario',u.id,d->>'texto',true);
    perform governe_junto.anexar(m.id,'equipe',u.id,d->'fotos');
    return governe_junto.detalhe(m.id,true);
  when 'mensagem' then
    select * into m from manifestacoes where id=(d->>'id')::int;
    if m.id is null or not governe_junto.visivel(u,m) then raise exception 'NAO_ENCONTRADA'; end if;
    perform governe_junto.ev(m.id,'mensagem',u.id,d->>'texto',false);
    perform governe_junto.notif(m.id,'Nova mensagem da prefeitura',left(d->>'texto',120));
    return governe_junto.detalhe(m.id,true);
  when 'moderar' then
    if not governe_junto.tem(u,'moderacao') then raise exception 'SEM_PERFIL'; end if;
    mid := (d->>'id')::int;
    if (d->>'aprovar')::boolean then
      update manifestacoes set status='nova', prazo_interno=now()+make_interval(days=>prazo),
        secretaria_id=coalesce(nullif(d->>'secretaria_id','')::int,secretaria_id), titulo=coalesce(nullif(trim(d->>'titulo'),''),titulo) where id=mid and status='moderacao';
      if not found then raise exception 'JA_MODERADA'; end if;
      perform governe_junto.ev(mid,'aprovada',u.id,'Aprovada na moderação');
      perform governe_junto.notif(mid,'Sua manifestação chegou à prefeitura',(select protocolo||' · '||titulo from manifestacoes where id=mid));
    else
      update manifestacoes set status='cancelada' where id=mid and status='moderacao';
      perform governe_junto.ev(mid,'reprovada',u.id,coalesce(d->>'motivo','Não aprovada na moderação'));
      perform governe_junto.notif(mid,'Sua manifestação não foi publicada',coalesce(d->>'motivo','Ela não seguiu as regras de uso.'));
    end if;
    return jsonb_build_object('ok',true);
  when 'mapa' then
    return (select coalesce(jsonb_agg(jsonb_build_object('id',m.id,'protocolo',m.protocolo,'titulo',m.titulo,'servico',m.servico,'categoria',m.categoria,'status',governe_junto.st(m),'lat',m.lat,'lng',m.lng,'bairro_id',m.bairro_id,'criado_em',m.criado_em,'apoios',(select count(*) from apoios a where a.manifestacao_id=m.id))),'[]')
      from manifestacoes m where m.lat is not null and m.status not in ('moderacao','cancelada') and governe_junto.visivel(u,m)
      and (coalesce(d->>'dias','')='' or m.criado_em>now()-make_interval(days=>(d->>'dias')::int)));
  when 'os_lista' then
    return (select coalesce(jsonb_agg(jsonb_build_object('id',o.id,'codigo',o.codigo,'status',o.status,'equipe_id',o.equipe_id,'equipe',e.nome,'lider',e.lider,'agendada_para',o.agendada_para,'checklist',o.checklist,'observacao',o.observacao,'criado_em',o.criado_em,'concluida_em',o.concluida_em,
        'manifestacoes',(select coalesce(jsonb_agg(governe_junto.mj(m)),'[]') from manifestacoes m where m.id = any(o.manifestacao_ids))) order by (o.status='concluida'), o.agendada_para),'[]')
      from ordens_servico o left join equipes e on e.id=o.equipe_id
      where (governe_junto.tem(u,'ouvidoria') or governe_junto.tem(u,'secretaria') or o.equipe_id=u.equipe_id));
  when 'os_criar' then
    select array_agg(x::int) into ids from jsonb_array_elements_text(d->'manifestacao_ids') x;
    insert into ordens_servico(codigo,manifestacao_ids,equipe_id,agendada_para,checklist,observacao)
      values ('OS-'||(2240+(select count(*) from ordens_servico)), ids, (d->>'equipe_id')::int, coalesce((d->>'agendada_para')::timestamptz, now()+interval '1 day'),
        coalesce(d->'checklist','[{"t":"Fotografar antes","ok":false},{"t":"Executar o serviço","ok":false},{"t":"Fotografar o serviço concluído","ok":false}]'::jsonb), d->>'observacao') returning id into nid;
    update manifestacoes set equipe_id=(d->>'equipe_id')::int, status='andamento' where id=any(ids);
    perform governe_junto.ev(x,'os_aberta',u.id,'Ordem de serviço '||(select codigo from ordens_servico where id=nid)||' · '||(select nome from equipes where id=(d->>'equipe_id')::int)) from unnest(ids) x;
    perform governe_junto.notif(x,'Equipe agendada','Uma equipe da prefeitura vai até o local.') from unnest(ids) x;
    return jsonb_build_object('id',nid);
  when 'os_atualizar' then
    nid := (d->>'id')::int;
    select manifestacao_ids into ids from ordens_servico where id=nid;
    if d ? 'checklist' then update ordens_servico set checklist=d->'checklist' where id=nid; end if;
    if d ? 'status' then
      update ordens_servico set status=d->>'status', concluida_em=case when d->>'status'='concluida' then now() end where id=nid;
      if d->>'status'='execucao' then
        perform governe_junto.ev(x,'no_local',u.id,'Equipe no local') from unnest(ids) x;
        perform governe_junto.notif(x,'Equipe no local','A equipe da prefeitura chegou ao endereço.') from unnest(ids) x;
      elsif d->>'status'='concluida' then
        perform governe_junto.ev(x,'concluida',u.id,coalesce(d->>'observacao','Serviço concluído pela equipe')) from unnest(ids) x;
      end if;
    end if;
    if d ? 'fotos' then perform governe_junto.anexar(x,'equipe',u.id,d->'fotos') from unnest(ids) x; end if;
    if (d->>'responder')::boolean then
      update manifestacoes set resposta=coalesce(d->>'resposta','O serviço foi concluído pela equipe. Seguem as fotos.'), respondido_em=now(), status='respondida' where id=any(ids) and status not in ('respondida','avaliada');
      perform governe_junto.ev(x,'respondida',u.id,coalesce(d->>'resposta','O serviço foi concluído pela equipe. Seguem as fotos.')) from unnest(ids) x;
      perform governe_junto.notif(x,'Serviço concluído','Veja as fotos e dê sua nota de 0 a 5.') from unnest(ids) x;
    end if;
    return jsonb_build_object('ok',true);
  when 'cidadaos' then
    return (select coalesce(jsonb_agg(x order by x->>'nome'),'[]') from (select governe_junto.uj(c) || jsonb_build_object(
       'total',(select count(*) from manifestacoes m where m.cidadao_id=c.id),
       'abertas',(select count(*) from manifestacoes m where m.cidadao_id=c.id and status in ('nova','encaminhada','andamento','moderacao')),
       'nota_media',(select round(avg(nota)::numeric,1) from manifestacoes m where m.cidadao_id=c.id),
       'apoios',(select count(*) from apoios a where a.usuario_id=c.id)) x
      from usuarios c where c.papel='cidadao' and (coalesce(d->>'busca','')='' or c.nome ilike '%'||(d->>'busca')||'%' or c.email ilike '%'||(d->>'busca')||'%')) s);
  when 'comunicados' then
    return (select coalesce(jsonb_agg(jsonb_build_object('id',c.id,'titulo',c.titulo,'texto',c.texto,'bairro',b.nome,'canal',c.canal,'alcance',c.alcance,'autor',a.nome,'enviado_em',c.enviado_em) order by c.enviado_em desc),'[]')
      from comunicados c left join bairros b on b.id=c.bairro_id left join usuarios a on a.id=c.autor_id);
  when 'comunicado_criar' then
    insert into comunicados(titulo,texto,bairro_id,canal,autor_id,alcance) values (d->>'titulo',d->>'texto',nullif(d->>'bairro_id','')::int,coalesce(d->>'canal','push'),u.id,
      (select count(*) from usuarios where papel='cidadao' and (nullif(d->>'bairro_id','') is null or bairro_id=(d->>'bairro_id')::int))) returning id into nid;
    insert into notificacoes(usuario_id,titulo,texto) select id,d->>'titulo',d->>'texto' from usuarios where papel='cidadao' and (nullif(d->>'bairro_id','') is null or bairro_id=(d->>'bairro_id')::int);
    return jsonb_build_object('id',nid);
  when 'usuarios' then
    if not governe_junto.tem(u,'administrador') then raise exception 'SEM_PERFIL'; end if;
    return (select coalesce(jsonb_agg(governe_junto.uj(x) order by x.nome),'[]') from usuarios x where x.papel='admin');
  when 'usuario_salvar' then
    if not governe_junto.tem(u,'administrador') then raise exception 'SEM_PERFIL'; end if;
    if nullif(d->>'id','') is null then
      insert into usuarios(email,nome,senha_hash,papel,perfis,secretaria_id,equipe_id,cargo,telefone)
      values (lower(trim(d->>'email')),d->>'nome',extensions.crypt(coalesce(nullif(d->>'senha',''),'1234'),extensions.gen_salt('bf')),'admin',
        array(select jsonb_array_elements_text(d->'perfis')),nullif(d->>'secretaria_id','')::int,nullif(d->>'equipe_id','')::int,d->>'cargo',d->>'telefone');
    else
      update usuarios set nome=d->>'nome', email=lower(trim(d->>'email')), perfis=array(select jsonb_array_elements_text(d->'perfis')),
        secretaria_id=nullif(d->>'secretaria_id','')::int, equipe_id=nullif(d->>'equipe_id','')::int, cargo=d->>'cargo', telefone=d->>'telefone',
        ativo=coalesce((d->>'ativo')::boolean,true), senha_hash=case when coalesce(d->>'senha','')<>'' then extensions.crypt(d->>'senha',extensions.gen_salt('bf')) else senha_hash end
      where id=(d->>'id')::uuid;
    end if;
    return jsonb_build_object('ok',true);
  when 'config_salvar' then
    if not governe_junto.tem(u,'administrador') then raise exception 'SEM_PERFIL'; end if;
    insert into config(chave,valor) select key,value from jsonb_each(d) on conflict (chave) do update set valor=excluded.valor;
    return jsonb_build_object('ok',true);
  when 'resposta_pronta_salvar' then
    if nullif(d->>'id','') is null then insert into respostas_prontas(titulo,texto) values (d->>'titulo',d->>'texto');
    elsif (d->>'excluir')::boolean then delete from respostas_prontas where id=(d->>'id')::int;
    else update respostas_prontas set titulo=d->>'titulo',texto=d->>'texto' where id=(d->>'id')::int; end if;
    return jsonb_build_object('ok',true);
  when 'secretaria_salvar' then
    if not governe_junto.tem(u,'administrador') then raise exception 'SEM_PERFIL'; end if;
    if d->>'tipo'='equipe' then
      if nullif(d->>'id','') is null then insert into equipes(nome,secretaria_id,lider) values (d->>'nome',(d->>'secretaria_id')::int,d->>'lider');
      else update equipes set nome=d->>'nome',secretaria_id=(d->>'secretaria_id')::int,lider=d->>'lider' where id=(d->>'id')::int; end if;
    else
      if nullif(d->>'id','') is null then insert into secretarias(nome,sigla,cor) values (d->>'nome',d->>'sigla',d->>'cor');
      else update secretarias set nome=d->>'nome',sigla=d->>'sigla',cor=d->>'cor' where id=(d->>'id')::int; end if;
    end if;
    return jsonb_build_object('ok',true);
  -- =============== GABINETE ===============
  when 'vereadores' then
    return (select coalesce(jsonb_agg(jsonb_build_object('id',v.id,'nome',v.nome,'partido_id',v.partido_id,'partido',p.sigla,'partido_cor',p.cor,'cargo',v.cargo,'bairro_base_id',v.bairro_base_id,'bairro_base',b.nome,
        'email',v.email,'telefone',v.telefone,'gabinete',v.gabinete,'mandato',v.mandato,'ativo',v.ativo,
        'assessores',(select count(*) from assessores a where a.vereador_id=v.id and a.ativo),'eleitores',(select count(*) from eleitores e where e.vereador_id=v.id),
        'apoios',(select count(*) from apoios_politicos ap where ap.vereador_id=v.id)) order by v.nome),'[]')
      from vereadores v left join partidos p on p.id=v.partido_id left join bairros b on b.id=v.bairro_base_id);
  when 'vereador_salvar' then
    if (d->>'excluir')::boolean then update vereadores set ativo=false where id=(d->>'id')::int; return jsonb_build_object('ok',true); end if;
    if nullif(d->>'id','') is null then
      insert into vereadores(nome,partido_id,cargo,bairro_base_id,email,telefone,gabinete,mandato) values (d->>'nome',nullif(d->>'partido_id','')::int,coalesce(d->>'cargo','Vereador'),nullif(d->>'bairro_base_id','')::int,d->>'email',d->>'telefone',d->>'gabinete',d->>'mandato');
    else
      update vereadores set nome=d->>'nome',partido_id=nullif(d->>'partido_id','')::int,cargo=d->>'cargo',bairro_base_id=nullif(d->>'bairro_base_id','')::int,email=d->>'email',telefone=d->>'telefone',gabinete=d->>'gabinete',mandato=d->>'mandato',ativo=coalesce((d->>'ativo')::boolean,true) where id=(d->>'id')::int;
    end if;
    return jsonb_build_object('ok',true);
  when 'assessores' then
    return (select coalesce(jsonb_agg(jsonb_build_object('id',a.id,'nome',a.nome,'vereador_id',a.vereador_id,'vereador',v.nome,'email',a.email,'telefone',a.telefone,
        'bairro_ids',to_jsonb(a.bairro_ids),'bairros',(select coalesce(jsonb_agg(b.nome order by b.nome),'[]') from bairros b where b.id=any(a.bairro_ids)),
        'lat',a.lat,'lng',a.lng,'visto_em',a.visto_em,'ativo',a.ativo,'visitas',(select count(*) from visitas_gabinete g where g.assessor_id=a.id)) order by a.nome),'[]')
      from assessores a left join vereadores v on v.id=a.vereador_id where a.ativo);
  when 'assessor_salvar' then
    if (d->>'excluir')::boolean then update assessores set ativo=false where id=(d->>'id')::int; return jsonb_build_object('ok',true); end if;
    if nullif(d->>'id','') is null then
      insert into assessores(nome,vereador_id,email,telefone,bairro_ids,lat,lng,visto_em) values (d->>'nome',nullif(d->>'vereador_id','')::int,d->>'email',d->>'telefone',
        coalesce(array(select jsonb_array_elements_text(d->'bairro_ids')::int),'{}'),
        (select lat from bairros where id=(d->'bairro_ids'->>0)::int),(select lng from bairros where id=(d->'bairro_ids'->>0)::int),now());
    else
      update assessores set nome=d->>'nome',vereador_id=nullif(d->>'vereador_id','')::int,email=d->>'email',telefone=d->>'telefone',bairro_ids=coalesce(array(select jsonb_array_elements_text(d->'bairro_ids')::int),'{}') where id=(d->>'id')::int;
    end if;
    return jsonb_build_object('ok',true);
  when 'eleitores' then
    return (select coalesce(jsonb_agg(jsonb_build_object('id',e.id,'nome',e.nome,'email',e.email,'telefone',e.telefone,'nascimento',e.nascimento,'sexo',e.sexo,'bairro_id',e.bairro_id,'bairro',b.nome,
        'endereco',e.endereco,'grupo_id',e.grupo_id,'grupo',g.nome,'vereador_id',e.vereador_id,'vereador',v.nome,'observacao',e.observacao,'criado_em',e.criado_em) order by e.nome),'[]')
      from eleitores e left join bairros b on b.id=e.bairro_id left join grupos_eleitores g on g.id=e.grupo_id left join vereadores v on v.id=e.vereador_id
      where (coalesce(d->>'grupo_id','')='' or e.grupo_id=(d->>'grupo_id')::int) and (coalesce(d->>'vereador_id','')='' or e.vereador_id=(d->>'vereador_id')::int)
        and (coalesce(d->>'busca','')='' or e.nome ilike '%'||(d->>'busca')||'%' or e.email ilike '%'||(d->>'busca')||'%' or e.telefone ilike '%'||(d->>'busca')||'%'));
  when 'eleitor_salvar' then
    if (d->>'excluir')::boolean then delete from eleitores where id=(d->>'id')::int; return jsonb_build_object('ok',true); end if;
    if nullif(d->>'id','') is null then
      insert into eleitores(nome,email,telefone,nascimento,sexo,bairro_id,endereco,grupo_id,vereador_id,observacao) values (d->>'nome',d->>'email',d->>'telefone',nullif(d->>'nascimento','')::date,d->>'sexo',nullif(d->>'bairro_id','')::int,d->>'endereco',nullif(d->>'grupo_id','')::int,nullif(d->>'vereador_id','')::int,d->>'observacao');
    else
      update eleitores set nome=d->>'nome',email=d->>'email',telefone=d->>'telefone',nascimento=nullif(d->>'nascimento','')::date,sexo=d->>'sexo',bairro_id=nullif(d->>'bairro_id','')::int,endereco=d->>'endereco',grupo_id=nullif(d->>'grupo_id','')::int,vereador_id=nullif(d->>'vereador_id','')::int,observacao=d->>'observacao' where id=(d->>'id')::int;
    end if;
    return jsonb_build_object('ok',true);
  when 'grupo_salvar' then
    if nullif(d->>'id','') is null then insert into grupos_eleitores(nome,vereador_id) values (d->>'nome',nullif(d->>'vereador_id','')::int);
    else update grupos_eleitores set nome=d->>'nome',vereador_id=nullif(d->>'vereador_id','')::int where id=(d->>'id')::int; end if;
    return jsonb_build_object('ok',true);
  when 'apoio_politico' then
    insert into apoios_politicos(manifestacao_id,vereador_id,motivo) values ((d->>'id')::int,(d->>'vereador_id')::int,d->>'motivo') on conflict do nothing;
    perform governe_junto.ev((d->>'id')::int,'apoio_politico',u.id,(select nome from vereadores where id=(d->>'vereador_id')::int)||' apoiou: '||coalesce(d->>'motivo',''),true);
    return governe_junto.detalhe((d->>'id')::int,true);
  when 'visita_salvar' then
    insert into visitas_gabinete(vereador_id,assessor_id,bairro_id,titulo,data,status) values ((d->>'vereador_id')::int,nullif(d->>'assessor_id','')::int,nullif(d->>'bairro_id','')::int,d->>'titulo',coalesce((d->>'data')::timestamptz,now()),coalesce(d->>'status','agendada'));
    return jsonb_build_object('ok',true);
  when 'visitas' then
    return (select coalesce(jsonb_agg(jsonb_build_object('id',g.id,'titulo',g.titulo,'data',g.data,'status',g.status,'vereador',v.nome,'assessor',a.nome,'bairro',b.nome) order by g.data desc),'[]')
      from visitas_gabinete g left join vereadores v on v.id=g.vereador_id left join assessores a on a.id=g.assessor_id left join bairros b on b.id=g.bairro_id);
  when 'ranking' then
    return (select coalesce(jsonb_agg(x order by (x->>'pontos')::numeric desc),'[]') from (
      select jsonb_build_object('id',v.id,'nome',v.nome,'partido',p.sigla,'partido_cor',p.cor,'cargo',v.cargo,'bairro_base',b.nome,
        'apoios',ap.n,'resolvidas',ap.res,'nota_media',ap.nota,'visitas',(select count(*) from visitas_gabinete g where g.vereador_id=v.id and g.status='realizada'),
        'eleitores',(select count(*) from eleitores e where e.vereador_id=v.id),'assessores',(select count(*) from assessores a where a.vereador_id=v.id and a.ativo),
        'pontos', round(ap.n*3 + ap.res*5 + (select count(*) from visitas_gabinete g where g.vereador_id=v.id and g.status='realizada')*2 + (select count(*) from eleitores e where e.vereador_id=v.id)*0.2 + coalesce(ap.nota,0)*2,1)) x
      from vereadores v left join partidos p on p.id=v.partido_id left join bairros b on b.id=v.bairro_base_id
      cross join lateral (select count(*) n, count(*) filter (where m.status in ('respondida','avaliada')) res, round(avg(m.nota)::numeric,1) nota from apoios_politicos a join manifestacoes m on m.id=a.manifestacao_id where a.vereador_id=v.id) ap
      where v.ativo) s);
  when 'novidades' then
    return jsonb_build_object('novas',(select count(*) from manifestacoes m where m.criado_em > (d->>'desde')::timestamptz and governe_junto.visivel(u,m)),
      'ultimas',(select coalesce(jsonb_agg(jsonb_build_object('id',m.id,'titulo',m.titulo,'protocolo',m.protocolo,'status',m.status)),'[]') from manifestacoes m where m.criado_em > (d->>'desde')::timestamptz and governe_junto.visivel(u,m)),
      'avaliadas',(select count(*) from manifestacoes m where m.avaliado_em > (d->>'desde')::timestamptz and governe_junto.visivel(u,m)),
      'agora',now());
  when 'sair' then delete from sessoes where token=p_token; return jsonb_build_object('ok',true);
  else raise exception 'ACAO_INVALIDA';
  end case;
end $$;

revoke all on function public.gj_login(text,text,text), public.gj_cadastro(text,text,text,int,text), public.gj_app(text,text,jsonb), public.gj_crm(text,text,jsonb) from public;
grant execute on function public.gj_login(text,text,text), public.gj_cadastro(text,text,text,int,text), public.gj_app(text,text,jsonb), public.gj_crm(text,text,jsonb) to anon, authenticated;

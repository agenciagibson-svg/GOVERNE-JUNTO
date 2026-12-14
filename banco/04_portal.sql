-- Governe Junto · Portal de notícias e site oficial
-- Esquema governe_junto (não exposto pela API). Acesso público só pelas funções gj_portal, gj_site_contato,
-- gj_portal_redacao (sessão do CRM) e gj_portal_agente (chave do agente de redação).

create table if not exists governe_junto.portal_pautas(
  id serial primary key,
  servico text, categoria text not null default 'servico',
  bairro_id int references governe_junto.bairros(id),
  lat float8, lng float8, endereco text,
  manifestacao_ids int[] not null default '{}',
  registros int not null default 0, vozes int not null default 0,
  anexo_id int,
  status text not null default 'apurando' check (status in ('apurando','publicada','revisao','descartada')),
  primeira_em timestamptz, ultima_em timestamptz,
  criado_em timestamptz default now(), atualizado_em timestamptz default now());

create table if not exists governe_junto.portal_noticias(
  id serial primary key, slug text unique not null,
  pauta_id int references governe_junto.portal_pautas(id),
  status text not null default 'publicada' check (status in ('rascunho','publicada','arquivada')),
  chapeu text, titulo text not null, linha_fina text, corpo text,
  servico text, categoria text not null default 'servico',
  bairro_id int references governe_junto.bairros(id), bairro text, local text, cidade text,
  imagem text, anexo_id int, imagem_alt text, imagem_credito text,
  registros int not null default 0, vozes int not null default 0,
  situacao text default 'registrada', resposta text, nota numeric(2,1),
  contexto text, contexto_fonte text, contexto_url text,
  redator text not null default 'modelo', demo boolean not null default false, destaque boolean not null default false,
  leituras int not null default 0, primeiro_registro timestamptz,
  publicado_em timestamptz default now(), atualizado_em timestamptz default now());
create index if not exists portal_noticias_pub on governe_junto.portal_noticias(status, publicado_em desc);

create table if not exists governe_junto.site_contatos(
  id serial primary key, nome text not null, orgao text, cargo text, email text, telefone text, mensagem text,
  criado_em timestamptz default now(), lido boolean default false);

alter table governe_junto.portal_pautas enable row level security;
alter table governe_junto.portal_noticias enable row level security;
alter table governe_junto.site_contatos enable row level security;

insert into governe_junto.config(chave, valor) values ('portal', jsonb_build_object(
  'ativo', true, 'minimo', 5, 'raio_m', 300, 'janela_dias', 45, 'publicacao', 'automatica',
  'revisao', jsonb_build_array('maus_tratos','personalizada','outro_governo'),
  'cidade', 'Uberlândia', 'uf', 'MG', 'agente_chave', encode(extensions.gen_random_bytes(24), 'hex')))
on conflict (chave) do nothing;

create or replace function governe_junto.portal_cfg() returns jsonb language sql stable as $$
  select valor from governe_junto.config where chave = 'portal' $$;

create or replace function governe_junto.slug(t text) returns text language sql immutable as $$
  select trim(both '-' from regexp_replace(translate(lower(t), 'áàâãäéèêëíìîïóòôõöúùûüçñ', 'aaaaaeeeeiiiiooooouuuucn'), '[^a-z0-9]+', '-', 'g')) $$;

create or replace function governe_junto.dist_m(a float8, b float8, c float8, d float8) returns float8 language sql immutable as $$
  select 111320 * sqrt(power(a - c, 2) + power((b - d) * cos(radians((a + c) / 2)), 2)) $$;

create or replace function governe_junto.rua(t text) returns text language sql immutable as $$
  select lower(trim(split_part(coalesce(t, ''), ',', 1))) $$;

create or replace function governe_junto.portal_situacao(ids int[]) returns text language sql stable as $$
  select case when count(*) = 0 then null
    when bool_and(status in ('respondida','avaliada')) then 'respondida'
    when bool_or(status = 'andamento') then 'andamento'
    when bool_or(status in ('encaminhada','respondida','avaliada')) then 'encaminhada'
    else 'registrada' end
  from governe_junto.manifestacoes where id = any(ids) and status not in ('cancelada','moderacao') $$;

-- Notícia em JSON (cartão ou completa). A situação vem do CRM quando a notícia nasceu de uma pauta.
create or replace function governe_junto.nj(n governe_junto.portal_noticias, completo boolean) returns jsonb
language sql stable set search_path = governe_junto, public, extensions as $$
  select jsonb_build_object('id', n.id, 'slug', n.slug, 'chapeu', n.chapeu, 'titulo', n.titulo, 'linha_fina', n.linha_fina,
    'servico', coalesce(n.servico, n.categoria), 'bairro', n.bairro, 'bairro_id', n.bairro_id, 'local', n.local, 'cidade', n.cidade,
    'imagem', coalesce(n.imagem, case when n.anexo_id is not null then '/portal/foto/' || n.anexo_id end),
    'imagem_alt', n.imagem_alt, 'imagem_credito', n.imagem_credito,
    'registros', n.registros, 'vozes', n.vozes,
    'situacao', coalesce((select portal_situacao(p.manifestacao_ids) from portal_pautas p where p.id = n.pauta_id), n.situacao, 'registrada'),
    'demo', n.demo, 'destaque', n.destaque, 'redator', n.redator, 'leituras', n.leituras, 'status', n.status,
    'publicado_em', n.publicado_em, 'atualizado_em', n.atualizado_em,
    'primeiro_registro', coalesce(n.primeiro_registro, (select p.primeira_em from portal_pautas p where p.id = n.pauta_id)))
  || case when completo then jsonb_build_object('corpo', n.corpo, 'resposta', n.resposta, 'nota', n.nota,
       'contexto', n.contexto, 'contexto_fonte', n.contexto_fonte, 'contexto_url', n.contexto_url,
       'secretaria', (select se.nome from servicos sv join secretarias se on se.id = sv.secretaria_id where sv.slug = n.servico))
     else '{}'::jsonb end $$;

-- Agente de redação (modo modelo): escreve a notícia a partir dos dados estruturados da pauta.
-- Não cita nome de cidadão nem texto livre. Serviços sensíveis ficam sem endereço e vão para revisão.
create or replace function governe_junto.portal_redigir(p_id int) returns int
language plpgsql set search_path = governe_junto, public, extensions as $$
declare p portal_pautas; c jsonb := portal_cfg(); b text; s text; sec text; rua text; onde text; sens boolean;
  v_t text; v_l text; v_c text; v_id int; v_st text; reg text; voz text; d1 text; d2 text;
begin
  select * into p from portal_pautas where id = p_id;
  if p.id is null or exists(select 1 from portal_noticias where pauta_id = p_id) then return null; end if;
  select nome into b from bairros where id = p.bairro_id;
  select sv.nome, se.nome into s, sec from servicos sv left join secretarias se on se.id = sv.secretaria_id where sv.slug = p.servico;
  s := coalesce(s, case p.categoria when 'outro_governo' then 'Outro governo' else 'Reclamação personalizada' end);
  sec := coalesce(sec, 'Ouvidoria-Geral');
  sec := case when sec ~* '^(secretaria|ouvidoria)' then 'a ' else 'o setor de ' end || sec;
  d1 := to_char(p.primeira_em at time zone 'America/Sao_Paulo', 'DD/MM'); d2 := to_char(p.ultima_em at time zone 'America/Sao_Paulo', 'DD/MM');
  sens := coalesce(p.servico, p.categoria) in (select jsonb_array_elements_text(coalesce(c->'revisao', '[]'::jsonb)));
  rua := nullif(trim(split_part(coalesce(p.endereco, ''), ',', 1)), '');
  onde := case when sens or rua is null then 'no bairro ' || b else 'na ' || rua || ', no bairro ' || b end;
  reg := p.registros || case when p.registros = 1 then ' registro' else ' registros' end;
  voz := p.vozes || case when p.vozes = 1 then ' morador' else ' moradores' end;
  v_t := case coalesce(p.servico, p.categoria)
    when 'buraco' then voz || ' apontam buraco ' || onde
    when 'bueiro' then 'Bueiro entupido ' || onde || ' mobiliza ' || voz
    when 'lixo' then 'Lixo acumulado ' || onde || ' leva ' || voz || ' ao aplicativo'
    when 'poda_arvore' then voz || ' pedem poda de árvore ' || onde
    when 'capina' then 'Terreno com mato alto ' || onde || ' reúne ' || voz
    when 'mato_canteiro' then 'Mato em canteiro ' || onde || ' incomoda ' || voz
    when 'pragas' then voz || ' relatam foco de pragas ' || onde
    when 'maus_tratos' then 'Denúncia de maus-tratos a animais ' || onde || ' tem apoio de ' || voz
    when 'outro_governo' then 'Sem resposta de outro governo, ' || voz || ' pedem ajuda da prefeitura ' || onde
    else 'Reclamação ' || onde || ' reúne ' || voz end;
  v_l := case when p.registros = 1 then 'Um registro pelo aplicativo, em ' || d1 else 'Foram ' || reg || ' pelo aplicativo desde ' || d1 end || '. A demanda está com ' || sec || '.';
  v_c := 'O problema foi registrado ' || case when p.registros = 1 then 'uma vez' else p.registros || ' vezes' end || ' pelo aplicativo Governe Junto, ' || onde
      || case when d1 = d2 then ', em ' || d1 else ', entre ' || d1 || ' e ' || d2 end
      || '. Somando quem registrou e quem tocou em “Eu também”, ' || voz || ' confirmam a mesma situação.'
      || E'\n\n' || 'Cada registro chega ao órgão com o tipo de serviço, o local e a foto ou o vídeo feitos na hora. Este caso está com ' || sec || ', que acompanha a manifestação pelo sistema.'
      || E'\n\n' || 'O Portal Governe Junto publica um caso quando a demanda dos moradores confirma o problema. A situação no órgão é atualizada nesta página a cada resposta.'
      || E'\n\n' || 'Viu o mesmo problema? Abra o aplicativo, encontre o registro no seu bairro e toque em “Eu também”.';
  v_st := case when sens or c->>'publicacao' = 'revisao' then 'rascunho' else 'publicada' end;
  insert into portal_noticias(slug, pauta_id, status, chapeu, titulo, linha_fina, corpo, servico, categoria, bairro_id, bairro, local, cidade,
      anexo_id, imagem_alt, imagem_credito, registros, vozes, redator)
    values (slug(v_t) || '-' || p.id, p.id, v_st, s, v_t, v_l, v_c, p.servico, p.categoria, p.bairro_id, b,
      case when sens then null else rua end, coalesce(c->>'cidade', '') , case when sens then null else p.anexo_id end,
      'Foto enviada por morador no registro', 'Foto: registro de morador pelo app', p.registros, p.vozes, 'modelo')
    returning id into v_id;
  update portal_pautas set status = case v_st when 'publicada' then 'publicada' else 'revisao' end, atualizado_em = now() where id = p.id;
  if coalesce(c->>'agente_url', '') <> '' then
    begin
      perform net.http_post(url := c->>'agente_url', body := jsonb_build_object('noticia', v_id),
        headers := jsonb_build_object('content-type', 'application/json', 'x-gj-chave', c->>'agente_chave'));
    exception when others then raise warning 'portal agente: %', sqlerrm; end;
  end if;
  return v_id;
end $$;

-- Agente de apuração: agrupa registros do mesmo serviço no mesmo lugar, conta as vozes (quem registrou + "Eu também"),
-- escolhe a foto de melhor qualidade e valida a pauta quando a demanda chega ao mínimo configurado.
create or replace function governe_junto.portal_apurar(p_m int) returns void
language plpgsql set search_path = governe_junto, public, extensions as $$
declare m manifestacoes; c jsonb := portal_cfg(); p portal_pautas; v_ids int[]; v_vozes int; v_anexo int;
  v_min int; v_raio float8; v_jan interval; v_agr boolean;
begin
  if c is null or coalesce((c->>'ativo')::boolean, true) = false then return; end if;
  select * into m from manifestacoes where id = p_m;
  if m.id is null or m.bairro_id is null then return; end if;
  v_min := coalesce((c->>'minimo')::int, 5); v_raio := coalesce((c->>'raio_m')::float8, 300);
  v_jan := make_interval(days => coalesce((c->>'janela_dias')::int, 45));
  v_agr := m.categoria = 'servico' and m.servico is not null;
  select * into p from portal_pautas x
   where x.status <> 'descartada' and (p_m = any(x.manifestacao_ids)
     or (v_agr and x.servico = m.servico and x.bairro_id = m.bairro_id and x.ultima_em > now() - v_jan
         and (x.lat is null or m.lat is null or dist_m(x.lat, x.lng, m.lat, m.lng) <= v_raio or (rua(m.endereco) <> '' and rua(x.endereco) = rua(m.endereco)))))
   order by (p_m = any(x.manifestacao_ids)) desc, x.id limit 1;
  if p.id is null then
    if m.status in ('moderacao','cancelada') then return; end if;
    insert into portal_pautas(servico, categoria, bairro_id, lat, lng, endereco, primeira_em, ultima_em)
      values (m.servico, m.categoria, m.bairro_id, m.lat, m.lng, m.endereco, m.criado_em, m.criado_em) returning * into p;
  end if;
  if v_agr then
    select array_agg(x.id order by x.criado_em) into v_ids from manifestacoes x
     where x.categoria = 'servico' and x.servico = p.servico and x.bairro_id = p.bairro_id and x.status not in ('moderacao','cancelada')
       and (x.criado_em > now() - v_jan or x.id = any(p.manifestacao_ids))
       and (p.lat is null or x.lat is null or dist_m(p.lat, p.lng, x.lat, x.lng) <= v_raio or (rua(p.endereco) <> '' and rua(x.endereco) = rua(p.endereco)));
  else
    select array_agg(x.id) into v_ids from manifestacoes x where x.id = any(p.manifestacao_ids || p_m) and x.status not in ('moderacao','cancelada');
  end if;
  v_ids := coalesce(v_ids, '{}');
  select count(distinct u) into v_vozes from (
    select cidadao_id u from manifestacoes where id = any(v_ids) and cidadao_id is not null
    union select usuario_id from apoios where manifestacao_id = any(v_ids)) q;
  select a.id into v_anexo from anexos a
   where a.manifestacao_id = any(v_ids) and a.origem = 'cidadao' and a.mime like 'image/%' and length(a.dados) > 4000
   order by length(a.dados) desc limit 1;
  update portal_pautas set manifestacao_ids = v_ids, registros = coalesce(array_length(v_ids, 1), 0), vozes = v_vozes,
      anexo_id = coalesce(v_anexo, anexo_id), atualizado_em = now(),
      primeira_em = coalesce((select min(criado_em) from manifestacoes where id = any(v_ids)), primeira_em),
      ultima_em = coalesce((select max(criado_em) from manifestacoes where id = any(v_ids)), ultima_em)
    where id = p.id returning * into p;
  if p.status = 'apurando' and p.registros > 0 and p.vozes >= v_min then
    perform portal_redigir(p.id);
  elsif p.status in ('publicada','revisao') then
    update portal_noticias set registros = p.registros, vozes = p.vozes, atualizado_em = now()
     where pauta_id = p.id and (registros <> p.registros or vozes <> p.vozes);
  end if;
end $$;

create or replace function governe_junto.tg_portal() returns trigger
language plpgsql set search_path = governe_junto, public, extensions as $$
declare j jsonb := to_jsonb(new);
begin
  begin
    perform portal_apurar(coalesce((j->>'manifestacao_id')::int, (j->>'id')::int));
  exception when others then raise warning 'portal: %', sqlerrm; end;
  return null;
end $$;

drop trigger if exists portal_manifestacao on governe_junto.manifestacoes;
create trigger portal_manifestacao after insert or update of status, bairro_id on governe_junto.manifestacoes
  for each row execute function governe_junto.tg_portal();
drop trigger if exists portal_apoio on governe_junto.apoios;
create trigger portal_apoio after insert on governe_junto.apoios
  for each row execute function governe_junto.tg_portal();

-- API pública do Portal (leitura).
create or replace function public.gj_portal(p_acao text, d jsonb default '{}'::jsonb) returns jsonb
language plpgsql security definer set search_path = governe_junto, public, extensions as $$
declare r jsonb; n portal_noticias; v_lim int; v_off int; v_q text := nullif(trim(coalesce(d->>'q', '')), '');
begin
  if p_acao = 'lista' then
    v_lim := least(greatest(coalesce((d->>'limite')::int, 12), 1), 40);
    v_off := greatest(coalesce((d->>'pagina')::int, 1) - 1, 0) * v_lim;
    with f as (select x.id, x.publicado_em from portal_noticias x where x.status = 'publicada'
        and (d->>'servico' is null or coalesce(x.servico, x.categoria) = d->>'servico')
        and (d->>'bairro' is null or x.bairro_id = (d->>'bairro')::int)
        and (v_q is null or x.titulo ilike '%' || v_q || '%' or x.linha_fina ilike '%' || v_q || '%' or x.bairro ilike '%' || v_q || '%' or x.chapeu ilike '%' || v_q || '%'))
    select jsonb_build_object('total', (select count(*) from f),
      'itens', coalesce((select jsonb_agg(nj(x, false) order by x.publicado_em desc) from portal_noticias x
                 where x.id in (select id from f order by publicado_em desc limit v_lim offset v_off)), '[]'::jsonb)) into r;
    return r;
  elsif p_acao = 'noticia' then
    update portal_noticias set leituras = leituras + 1 where slug = d->>'slug' and status = 'publicada' returning * into n;
    if n.id is null then raise exception 'NAO_ENCONTRADA'; end if;
    return nj(n, true) || jsonb_build_object('relacionadas', coalesce((select jsonb_agg(nj(x, false)) from (
      select * from portal_noticias y where y.status = 'publicada' and y.id <> n.id
      order by (coalesce(y.servico, y.categoria) = coalesce(n.servico, n.categoria)) desc, (y.bairro_id = n.bairro_id) desc, y.publicado_em desc limit 3) x), '[]'::jsonb));
  elsif p_acao = 'painel' then
    select jsonb_build_object('noticias', count(*), 'registros', coalesce(sum(registros), 0), 'vozes', coalesce(sum(vozes), 0),
      'bairros_n', count(distinct bairro_id), 'atualizado', max(atualizado_em), 'minimo', (portal_cfg()->>'minimo')::int,
      'cidade', portal_cfg()->>'cidade', 'uf', portal_cfg()->>'uf') into r from portal_noticias where status = 'publicada';
    return r || jsonb_build_object(
      'servicos', coalesce((select jsonb_agg(jsonb_build_object('slug', k, 'n', c) order by c desc) from (
        select coalesce(servico, categoria) k, count(*) c from portal_noticias where status = 'publicada' group by 1) s), '[]'::jsonb),
      'bairros', coalesce((select jsonb_agg(jsonb_build_object('id', bairro_id, 'nome', bairro, 'n', c, 'vozes', v) order by v desc) from (
        select bairro_id, bairro, count(*) c, sum(vozes) v from portal_noticias where status = 'publicada' and bairro_id is not null group by 1, 2) s), '[]'::jsonb),
      'situacoes', coalesce((select jsonb_object_agg(s, c) from (
        select nj(x, false)->>'situacao' s, count(*) c from portal_noticias x where x.status = 'publicada' group by 1) s), '{}'::jsonb));
  elsif p_acao = 'foto' then
    select jsonb_build_object('mime', a.mime, 'dados', a.dados) into r from anexos a
     where a.id = (d->>'id')::int and exists(select 1 from portal_noticias x where x.anexo_id = a.id and x.status = 'publicada');
    if r is null then raise exception 'NAO_ENCONTRADA'; end if;
    return r;
  end if;
  raise exception 'ACAO_INVALIDA';
end $$;

-- Formulário "Fale com a equipe" do site.
create or replace function public.gj_site_contato(d jsonb) returns jsonb
language plpgsql security definer set search_path = governe_junto, public, extensions as $$
begin
  if coalesce(d->>'site', '') <> '' then return jsonb_build_object('ok', true); end if; -- campo-isca
  if length(trim(coalesce(d->>'nome', ''))) < 2 or (coalesce(d->>'email', '') !~ '^[^@\s]+@[^@\s]+\.[^@\s]+$' and length(regexp_replace(coalesce(d->>'telefone', ''), '\D', '', 'g')) < 10) then
    raise exception 'CONTATO_INVALIDO'; end if;
  if (select count(*) from site_contatos where criado_em > now() - interval '1 hour') > 40 then raise exception 'TENTE_DEPOIS'; end if;
  insert into site_contatos(nome, orgao, cargo, email, telefone, mensagem)
    values (left(trim(d->>'nome'), 120), left(d->>'orgao', 160), left(d->>'cargo', 120), left(d->>'email', 160), left(d->>'telefone', 40), left(d->>'mensagem', 2000));
  return jsonb_build_object('ok', true);
end $$;

-- Redação do Portal: exige sessão do CRM com perfil administrador, moderação ou ouvidoria.
create or replace function public.gj_portal_redacao(p_token text, p_acao text, d jsonb default '{}'::jsonb) returns jsonb
language plpgsql security definer set search_path = governe_junto, public, extensions as $$
declare u usuarios := sessao(p_token); n portal_noticias;
begin
  if not (tem(u, 'moderacao') or tem(u, 'ouvidoria')) then raise exception 'SEM_PERFIL'; end if;
  if p_acao = 'lista' then
    return jsonb_build_object('usuario', u.nome,
      'config', portal_cfg() - 'agente_chave',
      'noticias', coalesce((select jsonb_agg(nj(x, false) order by x.publicado_em desc) from portal_noticias x), '[]'::jsonb),
      'pautas', coalesce((select jsonb_agg(jsonb_build_object('id', p.id, 'servico', coalesce(p.servico, p.categoria), 'bairro', b.nome,
          'registros', p.registros, 'vozes', p.vozes, 'status', p.status, 'ultima_em', p.ultima_em) order by p.vozes desc)
        from portal_pautas p left join bairros b on b.id = p.bairro_id where p.status = 'apurando'), '[]'::jsonb),
      'contatos', case when tem(u, 'administrador') then coalesce((select jsonb_agg(to_jsonb(s) order by s.criado_em desc) from site_contatos s), '[]'::jsonb) else '[]'::jsonb end);
  elsif p_acao = 'status' then
    if d->>'status' not in ('rascunho','publicada','arquivada') then raise exception 'ACAO_INVALIDA'; end if;
    update portal_noticias set status = d->>'status', atualizado_em = now(),
        publicado_em = case when status = 'rascunho' and d->>'status' = 'publicada' then now() else publicado_em end
      where id = (d->>'id')::int returning * into n;
    update portal_pautas set status = case n.status when 'publicada' then 'publicada' when 'arquivada' then 'descartada' else 'revisao' end where id = n.pauta_id;
  elsif p_acao = 'destaque' then
    update portal_noticias set destaque = false where destaque and (d->>'valor')::boolean;
    update portal_noticias set destaque = (d->>'valor')::boolean where id = (d->>'id')::int returning * into n;
  elsif p_acao = 'editar' then
    update portal_noticias set chapeu = coalesce(d->>'chapeu', chapeu), titulo = coalesce(nullif(d->>'titulo', ''), titulo),
        linha_fina = coalesce(d->>'linha_fina', linha_fina), corpo = coalesce(d->>'corpo', corpo), redator = 'redacao', atualizado_em = now()
      where id = (d->>'id')::int returning * into n;
  elsif p_acao = 'config' then
    if not tem(u, 'administrador') then raise exception 'SEM_PERFIL'; end if;
    update config set valor = valor || jsonb_strip_nulls(jsonb_build_object(
        'minimo', case when d ? 'minimo' then least(greatest((d->>'minimo')::int, 1), 50) end,
        'publicacao', case when d->>'publicacao' in ('automatica','revisao') then d->>'publicacao' end,
        'ativo', (d->>'ativo')::boolean)) where chave = 'portal';
    return portal_cfg() - 'agente_chave';
  else raise exception 'ACAO_INVALIDA'; end if;
  if n.id is null then raise exception 'NAO_ENCONTRADA'; end if;
  return nj(n, true);
end $$;

-- Agente de redação (função na Vercel): busca o material da pauta e grava o texto reescrito.
create or replace function public.gj_portal_agente(p_chave text, p_acao text, d jsonb default '{}'::jsonb) returns jsonb
language plpgsql security definer set search_path = governe_junto, public, extensions as $$
declare c jsonb := portal_cfg(); n portal_noticias; x jsonb;
begin
  if coalesce(p_chave, '') = '' or p_chave is distinct from c->>'agente_chave' then raise exception 'SEM_ACESSO'; end if;
  if p_acao = 'pendentes' then
    return coalesce((select jsonb_agg(nj(q, true) || jsonb_build_object('relatos', (
        select coalesce(jsonb_agg(jsonb_build_object('titulo', m.titulo, 'descricao', left(m.descricao, 500), 'quando', m.criado_em)), '[]'::jsonb)
        from portal_pautas p join manifestacoes m on m.id = any(p.manifestacao_ids) where p.id = q.pauta_id)))
      from (select * from portal_noticias where redator = 'modelo' and pauta_id is not null
              and ((d->>'noticia') is null or id = (d->>'noticia')::int) order by id desc limit 5) q), '[]'::jsonb);
  elsif p_acao = 'gravar' then
    update portal_noticias set titulo = left(d->>'titulo', 140), chapeu = coalesce(left(d->>'chapeu', 40), chapeu), linha_fina = left(d->>'linha_fina', 260),
        corpo = left(d->>'corpo', 6000), redator = 'ia', atualizado_em = now()
      where id = (d->>'id')::int and redator = 'modelo' and length(coalesce(d->>'titulo', '')) > 12 and length(coalesce(d->>'corpo', '')) > 200 returning * into n;
    return jsonb_build_object('ok', n.id is not null);
  elsif p_acao = 'semear' then
    for x in select * from jsonb_array_elements(d->'noticias') loop
      insert into portal_noticias(slug, chapeu, titulo, linha_fina, corpo, servico, categoria, bairro_id, bairro, local, cidade, imagem, imagem_alt, imagem_credito,
          registros, vozes, situacao, resposta, nota, contexto, contexto_fonte, contexto_url, redator, demo, destaque, primeiro_registro, publicado_em, atualizado_em)
      values (x->>'slug', x->>'chapeu', x->>'titulo', x->>'linha_fina', x->>'corpo', x->>'servico', coalesce(x->>'categoria', 'servico'),
          (select id from bairros where nome = x->>'bairro'), x->>'bairro', x->>'local', c->>'cidade', x->>'imagem', x->>'imagem_alt', x->>'imagem_credito',
          (x->>'registros')::int, (x->>'vozes')::int, coalesce(x->>'situacao', 'registrada'), x->>'resposta', (x->>'nota')::numeric, x->>'contexto', x->>'contexto_fonte', x->>'contexto_url',
          'agente', true, coalesce((x->>'destaque')::boolean, false), (x->>'primeiro_registro')::timestamptz, (x->>'publicado_em')::timestamptz, (x->>'publicado_em')::timestamptz)
      on conflict (slug) do update set chapeu = excluded.chapeu, titulo = excluded.titulo, linha_fina = excluded.linha_fina, corpo = excluded.corpo,
          servico = excluded.servico, categoria = excluded.categoria, bairro_id = excluded.bairro_id, bairro = excluded.bairro, local = excluded.local,
          imagem = excluded.imagem, imagem_alt = excluded.imagem_alt, imagem_credito = excluded.imagem_credito, registros = excluded.registros, vozes = excluded.vozes,
          situacao = excluded.situacao, resposta = excluded.resposta, nota = excluded.nota, contexto = excluded.contexto, contexto_fonte = excluded.contexto_fonte,
          contexto_url = excluded.contexto_url, destaque = excluded.destaque, primeiro_registro = excluded.primeiro_registro, publicado_em = excluded.publicado_em;
    end loop;
    return jsonb_build_object('ok', true, 'total', (select count(*) from portal_noticias));
  end if;
  raise exception 'ACAO_INVALIDA';
end $$;

revoke all on function public.gj_portal(text, jsonb), public.gj_site_contato(jsonb), public.gj_portal_redacao(text, text, jsonb), public.gj_portal_agente(text, text, jsonb) from public;
grant execute on function public.gj_portal(text, jsonb), public.gj_site_contato(jsonb), public.gj_portal_redacao(text, text, jsonb), public.gj_portal_agente(text, text, jsonb) to anon, authenticated, service_role;

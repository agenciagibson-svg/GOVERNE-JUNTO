-- Governe Junto · esquema do banco (PostgreSQL / Supabase)
-- Tudo fica no esquema governe_junto, que não é exposto na API. O acesso é só pelas funções públicas gj_*.
create schema if not exists governe_junto;
revoke all on schema governe_junto from public, anon, authenticated;
set search_path = governe_junto;

create table secretarias (id serial primary key, nome text not null, sigla text, cor text);
create table equipes (id serial primary key, nome text not null, secretaria_id int references secretarias(id), lider text);
create table bairros (id serial primary key, nome text not null unique, lat double precision, lng double precision);
create table servicos (slug text primary key, nome text not null, secretaria_id int references secretarias(id), ordem int);
create table usuarios (
  id uuid primary key default gen_random_uuid(),
  email text not null unique,
  nome text not null,
  senha_hash text not null,
  papel text not null default 'cidadao' check (papel in ('cidadao','admin')),
  perfis text[] not null default '{}',
  secretaria_id int references secretarias(id),
  equipe_id int references equipes(id),
  bairro_id int references bairros(id),
  telefone text,
  cargo text,
  ativo boolean not null default true,
  criado_em timestamptz not null default now(),
  ultimo_acesso timestamptz
);
create table sessoes (token text primary key, usuario_id uuid references usuarios(id) on delete cascade, criado_em timestamptz default now(), expira_em timestamptz default now() + interval '30 days');
create table manifestacoes (
  id serial primary key,
  protocolo text unique,
  tipo text not null default 'solicitacao',
  servico text references servicos(slug),
  categoria text not null default 'servico' check (categoria in ('servico','personalizada','outro_governo')),
  titulo text not null,
  descricao text,
  status text not null default 'moderacao',
  cidadao_id uuid references usuarios(id),
  bairro_id int references bairros(id),
  endereco text,
  lat double precision, lng double precision,
  secretaria_id int references secretarias(id),
  equipe_id int references equipes(id),
  responsavel_id uuid references usuarios(id),
  prazo_interno timestamptz,
  anonimo boolean default false,
  esfera text,
  resposta text,
  respondido_em timestamptz,
  nota int check (nota between 0 and 5),
  comentario_nota text,
  avaliado_em timestamptz,
  criado_em timestamptz not null default now(),
  atualizado_em timestamptz not null default now()
);
create table eventos (id serial primary key, manifestacao_id int references manifestacoes(id) on delete cascade, tipo text not null, autor_id uuid references usuarios(id), texto text, interno boolean default false, criado_em timestamptz default now());
create table anexos (id serial primary key, manifestacao_id int references manifestacoes(id) on delete cascade, origem text default 'cidadao', autor_id uuid references usuarios(id), mime text, dados text, legenda text, criado_em timestamptz default now());
create table apoios (manifestacao_id int references manifestacoes(id) on delete cascade, usuario_id uuid references usuarios(id) on delete cascade, criado_em timestamptz default now(), primary key (manifestacao_id, usuario_id));
create table ordens_servico (id serial primary key, codigo text unique, manifestacao_ids int[] not null default '{}', equipe_id int references equipes(id), status text default 'agendada', agendada_para timestamptz, checklist jsonb default '[]', observacao text, criado_em timestamptz default now(), concluida_em timestamptz);
create table comunicados (id serial primary key, titulo text, texto text, bairro_id int references bairros(id), canal text, alcance int, autor_id uuid references usuarios(id), enviado_em timestamptz default now());
create table notificacoes (id serial primary key, usuario_id uuid references usuarios(id) on delete cascade, titulo text, texto text, manifestacao_id int references manifestacoes(id) on delete cascade, lida boolean default false, criado_em timestamptz default now());
create table respostas_prontas (id serial primary key, titulo text, texto text);
create table config (chave text primary key, valor jsonb);
-- gabinete
create table partidos (id serial primary key, sigla text, nome text, cor text);
create table vereadores (id serial primary key, nome text not null, partido_id int references partidos(id), cargo text default 'Vereador', bairro_base_id int references bairros(id), email text, telefone text, gabinete text, mandato text, ativo boolean default true, criado_em timestamptz default now());
create table assessores (id serial primary key, nome text not null, vereador_id int references vereadores(id) on delete set null, email text, telefone text, bairro_ids int[] default '{}', lat double precision, lng double precision, visto_em timestamptz, ativo boolean default true, criado_em timestamptz default now());
create table grupos_eleitores (id serial primary key, nome text not null, vereador_id int references vereadores(id) on delete cascade, criado_em timestamptz default now());
create table eleitores (id serial primary key, nome text not null, email text, telefone text, nascimento date, sexo text, bairro_id int references bairros(id), endereco text, grupo_id int references grupos_eleitores(id) on delete set null, vereador_id int references vereadores(id) on delete set null, observacao text, criado_em timestamptz default now());
create table apoios_politicos (id serial primary key, manifestacao_id int references manifestacoes(id) on delete cascade, vereador_id int references vereadores(id) on delete cascade, motivo text, criado_em timestamptz default now(), unique (manifestacao_id, vereador_id));
create table visitas_gabinete (id serial primary key, vereador_id int references vereadores(id) on delete cascade, assessor_id int references assessores(id) on delete set null, bairro_id int references bairros(id), titulo text, data timestamptz, status text default 'agendada', criado_em timestamptz default now());

create index on manifestacoes(status); create index on manifestacoes(cidadao_id); create index on eventos(manifestacao_id); create index on anexos(manifestacao_id); create index on notificacoes(usuario_id);
create sequence protocolo_seq start 132;

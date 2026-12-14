-- Ajustes da revisão do CRM.
do $do$
declare s text; a text; b text;
begin
  s := pg_get_functiondef('public.gj_crm(text,text,jsonb)'::regprocedure);
  -- código da OS nunca repete, mesmo depois de apagar ordens
  a := $o$'OS-'||(2240+(select count(*) from ordens_servico))$o$;
  b := $n$'OS-'||(select coalesce(max(nullif(regexp_replace(codigo,'\D','','g'),'')::int),2240)+1 from ordens_servico)$n$;
  if position(a in s)=0 then raise exception 'PATCH 1'; end if; s := replace(s,a,b);
  -- responder e mandar mensagem: só ouvidoria e secretaria
  a := $o$if p_acao = 'os_criar' and not$o$;
  b := $n$if p_acao in ('os_criar','responder','mensagem') and not$n$;
  if position(a in s)=0 then raise exception 'PATCH 2'; end if; s := replace(s,a,b);
  -- manifestação cancelada ou avaliada não muda mais
  a := $o$when 'atualizar' then
    select * into m from manifestacoes where id=(d->>'id')::int;
    if m.id is null or not governe_junto.visivel(u,m) then raise exception 'NAO_ENCONTRADA'; end if;$o$;
  b := a || $n$
    if m.status in ('cancelada','avaliada') and (d - 'id') <> '{}'::jsonb then raise exception 'TRANSICAO_INVALIDA'; end if;$n$;
  if position(a in s)=0 then raise exception 'PATCH 3'; end if; s := replace(s,a,b);
  execute s;
end $do$;

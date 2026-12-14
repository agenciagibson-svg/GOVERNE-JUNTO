-- Em gj_app e gj_crm, nomes de coluna ganham das variáveis de mesmo nome (evita "column reference is ambiguous").
-- Em produção isto foi aplicado direto no banco; este arquivo é uma reescrita equivalente e pode rodar mais de uma vez.
do $do$
declare s text; f regprocedure;
begin
  foreach f in array array['public.gj_app(text,text,jsonb)'::regprocedure, 'public.gj_crm(text,text,jsonb)'::regprocedure] loop
    s := pg_get_functiondef(f);
    if position('#variable_conflict' in s) = 0 then
      s := regexp_replace(s, '(AS \$function\$\s*)', E'\\1#variable_conflict use_column\n');
      execute s;
    end if;
  end loop;
end $do$;

-- Correção de segurança: sem senha (nula ou vazia) o login é recusado.
create or replace function public.gj_login(p_email text, p_senha text, p_app text default 'app') returns jsonb
language plpgsql security definer set search_path = governe_junto, public, extensions as $$
declare u governe_junto.usuarios; t text;
begin
  if p_email is null or p_senha is null or length(p_senha) = 0 then raise exception 'LOGIN_INVALIDO'; end if;
  select * into u from governe_junto.usuarios where lower(email)=lower(trim(p_email)) and ativo;
  if u.id is null or u.senha_hash is null
     or u.senha_hash is distinct from extensions.crypt(p_senha, u.senha_hash) then
    raise exception 'LOGIN_INVALIDO';
  end if;
  if p_app='crm' and u.papel<>'admin' then raise exception 'SEM_ACESSO_CRM'; end if;
  t := encode(extensions.gen_random_bytes(24),'hex');
  insert into governe_junto.sessoes(token,usuario_id) values (t,u.id);
  update governe_junto.usuarios set ultimo_acesso=now() where id=u.id;
  return jsonb_build_object('token',t,'usuario',governe_junto.uj(u));
end $$;
revoke all on function public.gj_login(text,text,text) from public;
grant execute on function public.gj_login(text,text,text) to anon, authenticated;

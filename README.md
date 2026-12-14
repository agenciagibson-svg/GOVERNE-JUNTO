# Governe Junto · CRM do órgão e app do cidadão (ambiente de teste)

Site estático publicado na Vercel. Sem build.

- `/` — página de entrada do ambiente de teste
- `/crm/` — CRM do órgão (perfis: administrador, ouvidoria, secretaria, equipe de campo, moderação; gabinete: vereadores, assessores, eleitores, ranking)
- `/app/` — app do cidadão (PWA instalável; visual iOS, Android e tablet)
- `/shared/` — marca, ícones, estilos e cliente da API
- `banco/` — funções SQL da API (`gj_login`, `gj_cadastro`, `gj_app`, `gj_crm`)

Banco: Supabase, esquema isolado `governe_junto` (o esquema não é exposto pela API; o acesso é só pelas funções `gj_*`, que conferem o token de sessão e o perfil).

Dados fictícios. Nomes, protocolos, vereadores e partidos são exemplos.

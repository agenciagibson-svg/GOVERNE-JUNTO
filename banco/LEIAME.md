# Banco de dados do Governe Junto

PostgreSQL no Supabase. Tudo fica no esquema `governe_junto`, que não é exposto na API.
O site fala com o banco só por cinco funções públicas: `gj_login`, `gj_cadastro`, `gj_app`, `gj_crm` e `gj_bairros`.

## Ordem de aplicação

| Arquivo | O que faz |
|---|---|
| `01_esquema.sql` | Tabelas, índices e a sequência de protocolos |
| `02_api_app.sql` | Funções de apoio, login, cadastro e a API do app do cidadão |
| `03_api_crm.sql` | API do CRM |
| `03b_variable_conflict.sql` | Ajuste de nomes ambíguos em `gj_app` e `gj_crm` |
| `04_login_exige_senha.sql` | Correção de segurança do login |
| `05_bairros_uberlandia.sql` | 89 bairros de Uberlândia e a lista pública de bairros |
| `06_seguranca_permissoes_validacao.sql` | Permissões por perfil no servidor, validação de dados e privacidade |
| `07_bairros_distritos_loteamentos.sql` | Mais 14 loteamentos e os 4 distritos (107 no total) |
| `08_ajustes_revisao_crm.sql` | Código de OS sem repetição, resposta só para ouvidoria e secretaria, manifestação encerrada travada |

Os arquivos 01 a 08 (menos o 03b) são o texto aplicado em produção.
O 03b foi aplicado direto no banco e está aqui como reescrita equivalente.

## O que não está aqui

Os dados fictícios de demonstração (secretarias, equipes, serviços, manifestações, vereadores, eleitores)
e as contas de teste foram inseridos direto no banco e não fazem parte do repositório.
Um banco novo criado com estes arquivos nasce vazio.

## Antes de usar com dados reais

- Senha mínima de 4 caracteres e sem limite de tentativas de login: servem só para teste.
- Os tokens de sessão ficam gravados em texto puro na tabela `sessoes`.
- Fotos e vídeos ficam dentro do banco, em base64. Para produção, mover para armazenamento de arquivos.
- O endereço automático usa os serviços públicos do OpenStreetMap (Nominatim e Photon), que têm limite de uso.

# Governe Junto · site oficial e Portal

Site institucional e Portal de notícias do Governe Junto. Publicado na Vercel (projeto `governe-junto-site`, branch `site`), com dados no Supabase (projeto Leme One, esquema `governe_junto`, o mesmo do CRM e do app).

## Estrutura

- `index.html` — site institucional (gerado por `node tools/build.js` a partir de `tools/index.src.html`)
- `assets/` — estilos, interações, fontes, marca e imagens
- `api/portal.js`, `api/noticia.js` — Portal e matérias, renderizados no servidor a cada visita, direto do banco
- `api/foto.js` — foto enviada por morador (só de notícia publicada)
- `api/feeds.js` — RSS (`/portal/rss.xml`) e mapa do site
- `api/agente.js` — agente de notícias (reescrita por IA quando há chave configurada)
- `portal/redacao/` — Redação do Portal (entra com a conta do CRM)
- `portal/img/` — fotos das notícias de demonstração
- `banco/04_portal.sql` — tabelas, agentes e API do Portal · `banco/noticias_demo.json` — as dez notícias de demonstração

## Como uma notícia nasce

1. O morador registra pelo app (foto ou vídeo, bairro, endereço, data e hora). O registro passa pela moderação do CRM.
2. **Agente de apuração** (`governe_junto.portal_apurar`, disparado a cada registro, mudança de situação ou “Eu também”): junta os registros do mesmo serviço no mesmo lugar (mesma rua ou até 300 m, no mesmo bairro, em 45 dias), conta os moradores (quem registrou + quem tocou em “Eu também”) e escolhe a foto de melhor qualidade.
3. Com 5 moradores (configurável na Redação), a pauta é confirmada e o **agente de redação** (`portal_redigir`) escreve e publica a matéria. O banco avisa `api/agente.js`, que reescreve o texto com IA quando existe `ANTHROPIC_API_KEY` ou `OPENAI_API_KEY` nas variáveis da Vercel.
4. A matéria acompanha o CRM: número de registros, moradores e situação no órgão mudam sozinhos.

Regras de cuidado: o Portal não publica nome de morador; maus-tratos, reclamação personalizada e outro governo ficam sem endereço e só vão ao ar depois de revisão na Redação.

## Variáveis na Vercel

- `GJ_AGENTE_CHAVE` — chave do agente (igual a `config.portal.agente_chave` no banco)
- `GJ_SITE_URL` — endereço público do site
- `ANTHROPIC_API_KEY` ou `OPENAI_API_KEY` (opcional) — liga a redação por IA · `GJ_MODELO` (opcional)

Conferência local: `node tools/dev.js` e abrir http://localhost:4173.

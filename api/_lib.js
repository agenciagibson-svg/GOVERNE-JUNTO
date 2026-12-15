// Governe Junto · base das páginas do site e do Portal (renderizadas no servidor a partir do Supabase)
const ICONS = require('./_icons.js');
const SB = 'https://auhpiwpxidsdawylwtaz.supabase.co/rest/v1/rpc/';
// chave pública (anon) do Supabase, a mesma do app e do CRM; o acesso passa pelas funções gj_*
const KEY = 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImF1aHBpd3B4aWRzZGF3eWx3dGF6Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3OTYyOTgzNTcsImV4cCI6MjExMTg3NDM1N30.-YLSKiqZgsoB2k-1vYQNzjg-Kyf5hVO9sVNl2sNVdv0';
const APP = 'https://governe-junto-crm.vercel.app';
const SITE = process.env.GJ_SITE_URL || 'https://governe-junto.vercel.app';

async function rpc(fn, body) {
  const r = await fetch(SB + fn, { method: 'POST', headers: { apikey: KEY, Authorization: 'Bearer ' + KEY, 'Content-Type': 'application/json' }, body: JSON.stringify(body || {}) });
  const t = await r.text(); let j = null; try { j = JSON.parse(t); } catch (e) {}
  if (!r.ok) { const e = new Error((j && j.message) || 'ERRO'); e.code = (j && j.message) || 'ERRO'; throw e; }
  return j;
}
const esc = s => String(s == null ? '' : s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
const ic = (n, s = 20, w = 1.8) => `<svg aria-hidden="true" width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="${w}" stroke-linecap="round" stroke-linejoin="round" style="flex:none">${ICONS[n] || ''}</svg>`;

// serviço: [ícone, nome, fundo claro, tinta, cor forte]
const SERV = {
  buraco: ['buraco', 'Buraco na rua', '#E3EEF7', '#124A75', '#175E94'],
  bueiro: ['bueiro', 'Bueiro entupido', '#E3EEF7', '#124A75', '#124A75'],
  lixo: ['lixo', 'Lixo na via', '#F8DFE9', '#AF1555', '#AF1555'],
  poda_arvore: ['arvore', 'Poda de árvore', '#E4F2E1', '#2F6E2A', '#2F6E2A'],
  capina: ['capina', 'Capina de terreno', '#E4F2E1', '#2F6E2A', '#3A8433'],
  mato_canteiro: ['rotatoria', 'Mato em canteiro e rotatória', '#E4F2E1', '#2F6E2A', '#225A1E'],
  pragas: ['praga', 'Pragas e insetos', '#FBF0D5', '#855C00', '#855C00'],
  maus_tratos: ['pata', 'Maus-tratos a animais', '#F8DFE9', '#AF1555', '#8E0F44'],
  personalizada: ['pen', 'Reclamação personalizada', '#FBF0D5', '#855C00', '#0E2A47'],
  outro_governo: ['landmark', 'Outro governo', '#E3EEF7', '#124A75', '#16406B'],
};
const sv = k => SERV[k] || SERV.personalizada;
const SIT = { registrada: 'Aguardando o órgão', encaminhada: 'Encaminhada ao órgão', andamento: 'Em andamento', respondida: 'Respondida pelo órgão' };
const sit = s => `<span class="chip s-${esc(s)}"><i></i>${SIT[s] || SIT.registrada}</span>`;
const TZ = 'America/Sao_Paulo';
const f = (o) => new Intl.DateTimeFormat('pt-BR', Object.assign({ timeZone: TZ }, o));
const dia = d => d ? f({ day: '2-digit', month: 'short' }).format(new Date(d)).replace('.', '') : '';
const diaHora = d => d ? f({ day: '2-digit', month: 'short', year: 'numeric' }).format(new Date(d)).replace('.', '') + ', ' + f({ hour: '2-digit', minute: '2-digit' }).format(new Date(d)).replace(':', 'h') : '';
const hoje = () => f({ weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' }).format(new Date());
const plural = (n, a, b) => `${n} ${n === 1 ? a : b}`;
const onde = n => [n.bairro, n.cidade].filter(Boolean).join(', ');

function header(atual) {
  const a = (h, t, k, c = '') => `<a href="${h}"${atual === k ? ' aria-current="page"' : ''}${c ? ` class="${c}"` : ''}>${t}</a>`;
  return `<a class="sr" href="#conteudo">Ir para o conteúdo</a>
<header class="top"><div class="wrap">
<a class="logo" href="/" aria-label="Governe Junto, página inicial"><img src="/assets/marca/assinatura-horizontal.svg" alt="Governe Junto" width="102" height="36"></a>
<nav class="nav" id="nav" aria-label="Principal">
${a('/#como-funciona', 'Como funciona', 'como')}${a('/#servicos', 'Serviços', 'serv')}${a('/#aplicativo', 'Aplicativo', 'app')}${a('/#prefeituras', 'Para prefeituras', 'pref')}${a('/portal', 'Portal', 'portal', 'pt')}
</nav>
<a class="btn btn-p cta-top" href="${APP}/app/">Abrir o app</a>
<button class="burger" aria-label="Abrir o menu" aria-expanded="false" aria-controls="nav">${ic('menu', 22)}</button>
</div></header>`;
}
function footer() {
  return `<footer class="foot"><div class="wrap">
<div class="g">
<div><img src="/assets/marca/assinatura-horizontal-branca.svg" alt="Governe Junto" width="136" height="48" style="height:48px;width:auto;margin-bottom:16px"><p style="max-width:34ch">Participar é governar junto. A plataforma que liga quem mora na cidade a quem cuida dela.</p></div>
<div><h4>Plataforma</h4><a href="/#como-funciona">Como funciona</a><a href="/#servicos">Serviços</a><a href="/#aplicativo">Aplicativo do cidadão</a><a href="/#prefeituras">Para prefeituras</a><a href="/#base-legal">Base legal</a></div>
<div><h4>Portal</h4><a href="/portal">Últimas notícias</a><a href="/portal?servico=buraco">Buraco na rua</a><a href="/portal?servico=lixo">Lixo na via</a><a href="/portal?servico=pragas">Pragas e insetos</a><a href="/portal/rss.xml">RSS</a></div>
<div><h4>Acesso</h4><a href="${APP}/app/">App do cidadão</a><a href="${APP}/baixar/">Baixar no celular</a><a href="${APP}/crm/">CRM do órgão</a><a href="/portal/redacao/">Redação do Portal</a><a href="/#contato">Fale com a equipe</a></div>
</div>
<div class="low"><span>© 2026 Governe Junto</span><span>Ambiente de demonstração: nomes, protocolos, registros e notícias são exemplos.</span></div>
</div></footer>
<script src="/assets/site.js?v=7" defer></script>`;
}
function page({ title, desc, path = '/', img = '/og.jpg', body, noindex = false, atual = '', extra = '' }) {
  const url = SITE + path, og = img.startsWith('http') ? img : SITE + img;
  return `<!doctype html>
<html lang="pt-BR"><head>
<meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>${esc(title)}</title><meta name="description" content="${esc(desc)}">
${noindex ? '<meta name="robots" content="noindex">' : ''}<link rel="canonical" href="${esc(url)}">
<meta property="og:type" content="${path.startsWith('/portal/') ? 'article' : 'website'}"><meta property="og:site_name" content="Governe Junto"><meta property="og:locale" content="pt_BR">
<meta property="og:title" content="${esc(title)}"><meta property="og:description" content="${esc(desc)}"><meta property="og:url" content="${esc(url)}"><meta property="og:image" content="${esc(og)}">
<meta name="twitter:card" content="summary_large_image"><meta name="theme-color" content="#0E2A47">
<link rel="icon" href="/assets/marca/favicon.svg" type="image/svg+xml">
<link rel="preload" href="/assets/bricolage.woff2" as="font" type="font/woff2" crossorigin><link rel="preload" href="/assets/figtree.woff2" as="font" type="font/woff2" crossorigin>
<link rel="alternate" type="application/rss+xml" title="Portal Governe Junto" href="/portal/rss.xml">
<link rel="stylesheet" href="/assets/site.css?v=7"><script>document.documentElement.classList.add('js')</script>${extra}
</head><body>
${header(atual)}
<main id="conteudo">${body}</main>
${footer()}
</body></html>`;
}
// capa: foto da notícia; sem foto de morador, uma foto ilustrativa do serviço (Envato)
const FOTO = { buraco: 'buraco', bueiro: 'bueiro', lixo: 'capa-lixo', poda_arvore: 'capa-poda', capina: 'capina', mato_canteiro: 'mato', pragas: 'pragas', maus_tratos: 'animal', personalizada: 'praca', outro_governo: 'faixa' };
// IMGV muda o endereço das fotos do Portal: o navegador guarda as imagens por uma semana (e guardou também respostas 404 antigas)
const IMGV = '2';
const foto = n => { const u = n.imagem || '/portal/img/' + (FOTO[n.servico] || 'buraco') + '.webp'; return u.startsWith('/portal/img/') && !u.includes('?') ? u + '?v=' + IMGV : u; };
function capa(n, big) {
  return `<img src="${esc(foto(n))}" alt="${esc(n.imagem ? (n.imagem_alt || '') : 'Imagem ilustrativa: ' + sv(n.servico)[1].toLowerCase())}" loading="${big ? 'eager' : 'lazy'}" decoding="async"${big ? ' fetchpriority="high"' : ''}>`;
}
const kick = n => `<span class="kick" style="--kc:${sv(n.servico)[3]}">${esc(n.chapeu || sv(n.servico)[1])}<em>${esc(onde(n))}</em></span>`;
const meta = n => `<div class="meta"><span>${ic('clock', 15)}${dia(n.publicado_em)}</span><span>${ic('users', 15)}${plural(n.vozes, 'morador', 'moradores')}</span><span>${ic('file', 15)}${plural(n.registros, 'registro', 'registros')}</span></div>`;
function card(n, o = {}) {
  return `<a class="nc" href="/portal/${esc(n.slug)}"><div class="ph">${capa(n)}${o.semSit ? '' : sit(n.situacao)}</div><div class="tx" style="display:flex;flex-direction:column;gap:10px">${kick(n)}<h3>${esc(n.titulo)}</h3>${o.semLinha ? '' : `<p>${esc(n.linha_fina)}</p>`}${meta(n)}</div></a>`;
}
function send(res, html, cache = 's-maxage=30, stale-while-revalidate=300', type = 'text/html; charset=utf-8', status = 200) {
  res.statusCode = status; res.setHeader('Content-Type', type); res.setHeader('Cache-Control', 'public, max-age=0, ' + cache); res.end(html);
}
function erro(res, e) {
  const nf = e && e.code === 'NAO_ENCONTRADA';
  send(res, page({ title: nf ? 'Notícia não encontrada · Portal Governe Junto' : 'Portal Governe Junto', desc: '', path: '/portal', noindex: true, atual: 'portal',
    body: `<div class="wrap" style="padding:96px 0;text-align:center"><h1 class="h2">${nf ? 'Esta notícia não está mais no ar.' : 'O Portal não respondeu agora.'}</h1><p class="lead" style="margin:18px auto 28px">${nf ? 'Ela pode ter sido arquivada pela redação.' : 'Tente de novo em instantes.'}</p><a class="btn btn-p" href="/portal">Voltar ao Portal</a></div>` }), 'no-store', 'text/html; charset=utf-8', nf ? 404 : 502);
}
module.exports = { rpc, esc, ic, SERV, sv, SIT, sit, dia, diaHora, hoje, plural, onde, header, footer, page, capa, foto, kick, meta, card, send, erro, APP, SITE };

// Portal Governe Junto · matéria
const L = require('./_lib.js');
const corpo = t => String(t || '').split(/\n{2,}/).map(p => p.trim()).filter(Boolean).map(p =>
  p.startsWith('## ') ? `<h2>${L.esc(p.slice(3))}</h2>` : p.startsWith('> ') ? `<blockquote>${L.esc(p.slice(2))}</blockquote>` : `<p>${L.esc(p)}</p>`).join('\n');
module.exports = async (req, res) => {
  try {
    const u = new URL(req.url, 'http://x'), slug = (u.searchParams.get('slug') || '').slice(0, 200);
    const n = await L.rpc('gj_portal', { p_acao: 'noticia', d: { slug } }), e = L.esc, s = L.sv(n.servico), url = L.SITE + '/portal/' + n.slug;
    const ordem = ['registrada', 'encaminhada', 'andamento', 'respondida'], i = Math.max(0, ordem.indexOf(n.situacao));
    const et = [['Registros no aplicativo', n.primeiro_registro ? 'Primeiro registro em ' + L.dia(n.primeiro_registro) : 'Foto, local, data e hora enviados pelos moradores'],
      ['Caso confirmado e publicado', 'A demanda de ' + L.plural(n.vozes, 'morador', 'moradores') + ' confirmou o problema em ' + L.dia(n.publicado_em)],
      ['Encaminhada ao órgão', n.secretaria ? 'Responsável: ' + n.secretaria : 'Órgão responsável definido no sistema'],
      ['Em andamento', 'A equipe do órgão trabalha na demanda'], ['Respondida', 'O órgão publicou a resposta e os moradores podem dar a nota']];
    const pos = i + 1; // etapa atual na lista acima
    const tl = `<ol class="tl">${et.map((x, k) => `<li class="${k < pos || (k === pos && n.situacao === 'respondida') ? 'ok' : k === pos ? 'now' : ''}"><div><b>${x[0]}</b><span>${e(x[1])}</span></div></li>`).join('')}</ol>`;
    const zap = 'https://wa.me/?text=' + encodeURIComponent(n.titulo + ' ' + url);
    const body = `${n.demo ? '<div class="aviso"><div class="wrap">Conteúdo de demonstração: registro e personagens fictícios, criados para mostrar o Portal em funcionamento.</div></div>' : ''}
<article style="--kc:${s[3]}"><div class="wrap">
<header class="art"><nav class="crumb" aria-label="Você está em"><a href="/portal">Portal</a>${L.ic('chev', 14)}<a href="/portal?servico=${e(n.servico)}">${e(s[1])}</a></nav>
<h1>${e(n.titulo)}</h1><p class="lf">${e(n.linha_fina)}</p>
<div class="meta"><span>${L.ic('clock', 16)}${e(L.diaHora(n.publicado_em))}</span><span>${L.ic('pin', 16)}${e([n.local, n.bairro, n.cidade].filter(Boolean).join(' · '))}</span>${L.sit(n.situacao)}</div></header>
<figure class="fig"><div class="im">${L.capa(n, true)}</div><figcaption><span>${e(n.imagem ? (n.imagem_alt || '') : 'Este caso não tem foto de morador publicada.')}</span><span>${e(n.imagem ? (n.imagem_credito || '') : 'Foto: Envato (imagem ilustrativa)')}</span></figcaption></figure>
<div class="corpo">
<div class="nums"><div><b>${n.vozes}</b><span>${n.vozes === 1 ? 'morador confirma' : 'moradores confirmam'} o problema</span></div><div><b>${n.registros}</b><span>${n.registros === 1 ? 'registro' : 'registros'} com foto ou vídeo</span></div><div><b>${e(L.dia(n.primeiro_registro || n.publicado_em))}</b><span>data do primeiro registro</span></div></div>
${corpo(n.corpo)}
${n.resposta ? `<div class="resp"><b>O que o órgão respondeu</b>${e(n.resposta)}${n.nota != null ? `<p style="margin-top:10px;font-weight:700">Nota dos moradores para a resposta: ${String(n.nota).replace('.', ',')} de 5</p>` : ''}</div>` : ''}
${n.contexto ? `<aside class="ctx"><b>Por que isso importa</b>${e(n.contexto)}${n.contexto_url ? ` <a href="${e(n.contexto_url)}" target="_blank" rel="noopener">Fonte: ${e(n.contexto_fonte || 'ver')}</a>` : ''}</aside>` : ''}
<h2>A situação no órgão</h2>${tl}
<div class="share"><a class="btn btn-s" href="${e(zap)}" target="_blank" rel="noopener">${L.ic('send', 18)}Enviar no WhatsApp</a><button class="btn btn-s" data-copy="${e(url)}">${L.ic('file', 18)}Copiar o link</button></div>
<div class="cta-n"><div><h3>Viu o mesmo problema?</h3><p>Abra o aplicativo, encontre o registro no seu bairro e toque em “Eu também”. Cada voz conta na apuração.</p></div><a class="btn btn-w" href="${L.APP}/app/">Abrir o app ${L.ic('arrow', 18)}</a></div>
<p style="font-size:14px;color:var(--mut)">${n.redator === 'modelo' ? 'Texto gerado automaticamente a partir dos dados dos registros.' : n.redator === 'ia' ? 'Texto escrito pelo agente de notícias a partir dos registros dos moradores.' : 'Texto do agente de notícias, com base nos registros dos moradores.'} O Portal não publica nome de quem registrou.</p>
</div>
${(n.relacionadas || []).length ? `<section style="padding:56px 0 84px"><div class="rule"><h2>Leia também</h2></div><div class="cards">${n.relacionadas.map(x => L.card(x, { semLinha: true })).join('')}</div></section>` : ''}
</div></article>`;
    const ld = { '@context': 'https://schema.org', '@type': 'NewsArticle', headline: n.titulo, description: n.linha_fina, datePublished: n.publicado_em, dateModified: n.atualizado_em, mainEntityOfPage: url, publisher: { '@type': 'Organization', name: 'Portal Governe Junto' } };
    L.send(res, L.page({ title: n.titulo + ' · Portal Governe Junto', desc: n.linha_fina || '', path: '/portal/' + n.slug, atual: 'portal', body, noindex: !!n.demo,
      img: L.foto(n).startsWith('/portal/foto') ? '/og.jpg' : L.foto(n), extra: `<script type="application/ld+json">${JSON.stringify(ld).replace(/</g, '\\u003c')}</script>` }), 's-maxage=60, stale-while-revalidate=600');
  } catch (err) { L.erro(res, err); }
};

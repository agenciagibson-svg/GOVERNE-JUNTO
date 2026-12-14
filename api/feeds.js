// RSS do Portal e mapa do site
const L = require('./_lib.js');
module.exports = async (req, res) => {
  const tipo = new URL(req.url, 'http://x').searchParams.get('t');
  try {
    const { itens } = await L.rpc('gj_portal', { p_acao: 'lista', d: { limite: 40 } }), e = L.esc;
    if (tipo === 'sitemap') {
      const us = ['/', '/portal'].concat(itens.filter(n => !n.demo).map(n => '/portal/' + n.slug));
      return L.send(res, `<?xml version="1.0" encoding="UTF-8"?><urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">${us.map(u => `<url><loc>${e(L.SITE + u)}</loc></url>`).join('')}</urlset>`, 's-maxage=600', 'application/xml; charset=utf-8');
    }
    L.send(res, `<?xml version="1.0" encoding="UTF-8"?><rss version="2.0"><channel><title>Portal Governe Junto</title><link>${L.SITE}/portal</link><description>Casos registrados por moradores e confirmados pela demanda.</description><language>pt-BR</language>${itens.map(n =>
      `<item><title>${e(n.titulo)}</title><link>${e(L.SITE + '/portal/' + n.slug)}</link><guid>${e(L.SITE + '/portal/' + n.slug)}</guid><pubDate>${new Date(n.publicado_em).toUTCString()}</pubDate><category>${e(L.sv(n.servico)[1])}</category><description>${e(n.linha_fina)}</description></item>`).join('')}</channel></rss>`, 's-maxage=300', 'application/rss+xml; charset=utf-8');
  } catch (err) { res.statusCode = 502; res.end(''); }
};

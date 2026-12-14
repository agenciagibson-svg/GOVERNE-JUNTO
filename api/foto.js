// Foto enviada por morador, servida só quando a notícia que a usa está publicada
const L = require('./_lib.js');
module.exports = async (req, res) => {
  try {
    const id = (new URL(req.url, 'http://x').searchParams.get('id') || '').replace(/\D/g, '');
    const r = await L.rpc('gj_portal', { p_acao: 'foto', d: { id } }), m = /^data:(image\/[\w+.-]+);base64,(.+)$/s.exec(r.dados || '');
    if (!m) throw Object.assign(new Error('x'), { code: 'NAO_ENCONTRADA' });
    res.statusCode = 200; res.setHeader('Content-Type', m[1]); res.setHeader('Cache-Control', 'public, max-age=3600, s-maxage=86400'); res.end(Buffer.from(m[2], 'base64'));
  } catch (e) { res.statusCode = 404; res.setHeader('Cache-Control', 'no-store'); res.end('Foto não encontrada'); }
};

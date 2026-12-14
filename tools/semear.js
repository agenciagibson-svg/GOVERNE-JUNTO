// Carrega as notícias de demonstração no banco: GJ_AGENTE_CHAVE=... node tools/semear.js
// Uma notícia só leva a foto quando o arquivo existe em portal/img; sem arquivo, o Portal mostra a capa do serviço.
const fs = require('fs'), path = require('path'), L = require('../api/_lib.js');
const chave = process.env.GJ_AGENTE_CHAVE, raiz = path.join(__dirname, '..');
const ns = JSON.parse(fs.readFileSync(path.join(raiz, 'banco/noticias_demo.json'), 'utf8')).map(n => {
  if (n.imagem && !fs.existsSync(path.join(raiz, n.imagem))) { n.imagem = null; n.imagem_credito = null; }
  return n;
});
L.rpc('gj_portal_agente', { p_chave: chave, p_acao: 'semear', d: { noticias: ns } }).then(r => console.log(r, ns.map(n => n.imagem ? 1 : 0).join(''))).catch(e => { console.error('erro', e.message); process.exit(1); });

// Monta o index.html a partir de tools/index.src.html, com o mesmo cabeçalho e rodapé do Portal.
const fs = require('fs'), path = require('path'), L = require('../api/_lib.js');
const src = fs.readFileSync(path.join(__dirname, 'index.src.html'), 'utf8')
  .replace(/\{\{ic:(\w+):(\d+)(?::(\w+))?\}\}/g, (_, n, s, c) => c ? L.ic(n, +s).replace('<svg ', `<svg class="${c}" `) : L.ic(n, +s));
fs.writeFileSync(path.join(__dirname, '..', 'index.html'), L.page({ title: 'Governe Junto · Participar é governar junto',
  desc: 'A plataforma que liga quem mora na cidade a quem cuida dela. O cidadão registra com foto, o órgão responde e a resposta recebe uma nota de 0 a 5.', path: '/', body: src }));
console.log('index.html', fs.statSync(path.join(__dirname, '..', 'index.html')).size);

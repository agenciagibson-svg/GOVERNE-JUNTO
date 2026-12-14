// Servidor local que imita as rotas da Vercel (só para conferência): node tools/dev.js
const http = require('http'), fs = require('fs'), path = require('path'), root = path.join(__dirname, '..');
const T = { '.html': 'text/html; charset=utf-8', '.css': 'text/css', '.js': 'text/javascript', '.svg': 'image/svg+xml', '.webp': 'image/webp', '.woff2': 'font/woff2', '.jpg': 'image/jpeg', '.png': 'image/png', '.json': 'application/json' };
const R = [[/^\/portal\/?$/, 'portal', ''], [/^\/portal\/rss\.xml$/, 'feeds', 't=rss'], [/^\/sitemap\.xml$/, 'feeds', 't=sitemap'], [/^\/portal\/foto\/(\d+)$/, 'foto', 'id=$1'], [/^\/api\/agente$/, 'agente', '']];
http.createServer((req, res) => {
  const u = new URL(req.url, 'http://x'); let p = decodeURIComponent(u.pathname);
  for (const f of [p, p + '.html', path.join(p, 'index.html')]) { const a = path.join(root, f); if (a.startsWith(root) && fs.existsSync(a) && fs.statSync(a).isFile() && !f.startsWith('/api/')) { res.setHeader('Content-Type', T[path.extname(a)] || 'application/octet-stream'); return fs.createReadStream(a).pipe(res); } }
  let m, fn, q;
  for (const r of R) if ((m = r[0].exec(p))) { fn = r[1]; q = r[2].replace('$1', m[1]); break; }
  if (!fn && (m = /^\/portal\/([^/]+)$/.exec(p))) { fn = 'noticia'; q = 'slug=' + encodeURIComponent(m[1]); }
  if (!fn) { res.statusCode = 404; return res.end('404'); }
  req.url = '/api/' + fn + '?' + [q, u.search.slice(1)].filter(Boolean).join('&');
  let b = ''; req.on('data', c => b += c).on('end', () => { try { req.body = b ? JSON.parse(b) : {}; } catch (e) { req.body = {}; } require('../api/' + fn + '.js')(req, res); });
}).listen(process.env.PORT || 4173, () => console.log('http://localhost:' + (process.env.PORT || 4173)));

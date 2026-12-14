const C='gj-app-v6', SHELL=['/app/','/app/app.css','/app/app.js','/app/ios.css','/app/ios.js','/shared/assinatura-vertical.svg','/shared/gj.css','/shared/api.js','/shared/icons.js','/shared/assinatura-horizontal.svg','/shared/simbolo.svg','/shared/simbolo-branco.svg'];
self.addEventListener('install',e=>{e.waitUntil(caches.open(C).then(c=>c.addAll(SHELL)));self.skipWaiting();});
self.addEventListener('activate',e=>{e.waitUntil(caches.keys().then(k=>Promise.all(k.filter(x=>x!==C).map(x=>caches.delete(x)))));self.clients.claim();});
self.addEventListener('fetch',e=>{const u=new URL(e.request.url); if(e.request.method!=='GET'||u.origin!==location.origin) return;
  e.respondWith(fetch(e.request).then(r=>{const cp=r.clone();caches.open(C).then(c=>c.put(e.request,cp));return r;}).catch(()=>caches.match(e.request)));});

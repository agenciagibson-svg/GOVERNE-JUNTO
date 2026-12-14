(function(){
const {rpc,esc,ST,chip,SERV,servOf,sico,PIN,dt,dia,rel,toast,modal,lightbox,compress} = GJ;
const ua=navigator.userAgent; const isAndroid=/Android/i.test(ua)||new URLSearchParams(location.search).get('plataforma')==='android';
document.documentElement.classList.add(isAndroid?'android':'ios');
if('serviceWorker' in navigator) navigator.serviceWorker.register('/app/sw.js',{scope:'/app/'}).catch(()=>{});
const S={token:localStorage.getItem('gj_app_token'),me:null,d:{},draft:null,maps:[]};
const $=s=>document.querySelector(s); const app=$('#app');
const api=(a,d)=>rpc('gj_app',{p_token:S.token,p_acao:a,d:d||{}}).catch(e=>{ if(e.code==='SESSAO_INVALIDA'){ sair(true); } throw e; });
const ini=n=>(n||'?').split(' ').filter(Boolean).slice(0,2).map(x=>x[0]).join('').toUpperCase();
const STC={moderacao:'Recebida',nova:'Na prefeitura',encaminhada:'Encaminhada',andamento:'Em andamento',respondida:'Respondida',avaliada:'Avaliada',cancelada:'Cancelada'};
const chipC=s=>chip(s==='moderacao'?'nova':s,STC[s]);
const back=(href,t,right='')=>`<div class="hd"><a class="cb" href="${href}" aria-label="Voltar"><span style="display:grid;transform:${isAndroid?'scaleX(-1)':'none'}">${ic(isAndroid?'arrow':'back',20,null,2)}</span></a><span class="t">${t}</span>${right||'<span style="width:44px"></span>'}</div>`;
function clearMaps(){ S.maps.forEach(m=>{try{m.remove()}catch(e){}}); S.maps=[]; }
function tabs(on){ const it=[['','home','Início'],['minhas','inbox','Minhas'],['registrar',null,'Registrar'],['bairro','pin','Bairro'],['perfil','user','Perfil']];
  const n=S.me&&S.me.nao_lidas;
  return `<nav class="tabs" aria-label="Abas">${it.map(([k,i,l])=>i?`<a href="#/${k}" class="${on===k?'on':''}"><span class="pill">${ic(i,23)}</span>${l}${k==='perfil'&&n?`<span class="nb">${n}</span>`:''}</a>`:`<a href="#/registrar" class="fab" aria-label="Registrar manifestação">${ic('camera',26,'#fff',2)}</a>`).join('')}</nav>
  <a class="mfab" href="#/registrar">${ic('camera',22,'#fff',2)}Registrar</a>
  <nav class="rail" aria-label="Seções"><img src="/shared/assinatura-horizontal.svg" alt="Governe Junto" style="height:30px;width:auto;align-self:flex-start;margin:0 8px 24px">${[['','home','Início'],['minhas','inbox','Minhas manifestações'],['bairro','pin','Meu bairro'],['avisos','bell','Avisos'],['perfil','user','Perfil']].map(([k,i,l])=>`<a href="#/${k}" class="${on===k?'on':''}">${ic(i,21)}${l}${k==='avisos'&&n?`<span class="chip s-avaliada" style="margin-left:auto">${n}</span>`:''}</a>`).join('')}<a class="reg" href="#/registrar">${ic('camera',21,'#fff',2)}Registrar</a></nav>`; }
const page=(on,inner,cls='')=>`<div class="lay ${cls.includes('nb')?'flow':''} ${on==='registrar'?'noreg':''}">${tabs(on)}<main class="ph ${cls}">${inner}</main></div>`;

// ========== ENTRAR ==========
function telaEntrar(modo){
  clearMaps(); modo=modo||'inicio';
  if(modo==='inicio'){ app.innerHTML=`<div class="splash"><img class="bg" src="https://governe-junto-brandbook.vercel.app/assets/k_fecho.webp" alt=""><div class="veil"></div><div class="band"><i class="b1"></i><i class="b2"></i></div><i class="sqm"></i><i class="sqv"></i><div class="vs"><svg viewBox="0 0 80 84" aria-hidden="true"><circle cx="40" cy="14" r="12" fill="#DFA128"/><path d="M12 42 L40 70 L68 42" fill="none" stroke="#DFA128" stroke-width="15" stroke-linecap="round" stroke-linejoin="round"/></svg><svg viewBox="0 0 80 84" aria-hidden="true"><circle cx="40" cy="14" r="12" fill="#FFFFFF"/><path d="M12 42 L40 70 L68 42" fill="none" stroke="#FFFFFF" stroke-width="15" stroke-linecap="round" stroke-linejoin="round"/></svg><svg viewBox="0 0 80 84" aria-hidden="true"><circle cx="40" cy="14" r="12" fill="#AF1555"/><path d="M12 42 L40 70 L68 42" fill="none" stroke="#AF1555" stroke-width="15" stroke-linecap="round" stroke-linejoin="round"/></svg><svg viewBox="0 0 80 84" aria-hidden="true"><circle cx="40" cy="14" r="12" fill="#539E49"/><path d="M12 42 L40 70 L68 42" fill="none" stroke="#539E49" stroke-width="15" stroke-linecap="round" stroke-linejoin="round"/></svg></div><div class="sp-in"><img class="sp-logo" src="/shared/assinatura-horizontal-branca.svg" alt="Governe Junto"><h1 class="sp-tags"><span class="tg tg1">Governe junto,</span><span class="tg tg2">Brasil!</span></h1><p class="sp-sub">Participar é governar junto.</p><div class="sp-bt"><button class="btn btn-lg sp-gov" data-a="govbr">Entrar com gov.br</button><div class="row"><button class="btn btn-lg sp-ln grow" data-a="entrar">Entrar com e-mail</button><button class="btn btn-lg sp-ln grow" data-a="cadastro">Criar conta</button></div></div></div></div>`; return; }
  const cad=modo==='cadastro';
  app.innerHTML=`<main class="ph" style="padding-bottom:40px">${back('#/', cad?'Criar conta':'Entrar')}<form id="fa" class="col" style="gap:14px"><div class="col" style="gap:6px;margin-bottom:6px"><img src="/shared/simbolo.svg" alt="" style="width:44px"><h1 style="font-size:30px;margin-top:8px">${cad?'Crie sua conta':'Que bom te ver'}</h1><p class="mut">${cad?'Leva menos de um minuto.':'Entre para registrar e acompanhar.'}</p></div>
  ${cad?`<label class="field">Nome<input class="inp" name="nome" required autocomplete="name"></label>`:''}
  <label class="field">E-mail<input class="inp" name="email" type="email" required autocomplete="username" inputmode="email"></label>
  <label class="field">Senha<input class="inp" name="senha" type="password" required autocomplete="${cad?'new-password':'current-password'}"></label>
  ${cad?`<label class="field">Seu bairro<select class="sel" name="bairro" id="cbairro"><option value="">Carregando…</option></select></label><label class="field">Celular (opcional)<input class="inp" name="tel" type="tel" inputmode="tel" autocomplete="tel"></label>`:''}
  <button class="btn btn-p btn-lg" type="submit">${cad?'Criar conta':'Entrar'}</button>
  <p class="mut" style="text-align:center;font-size:14px">${cad?'Já tem conta? <a href="#/" data-a="entrar">Entrar</a>':'Não tem conta? <a href="#/" data-a="cadastro">Criar agora</a>'}</p></form></main>`;
  if(cad){ const B=[['Centro',1],['Granada',13],['Jardim Sul',2],['Laranjeiras',14],['Luizote de Freitas',5],['Martins',7],['Morumbi',12],['Planalto',10],['Roosevelt',6],['Santa Mônica',3],['Saraiva',8],['Shopping Park',11],['Tibery',4],['Umuarama',9]]; $('#cbairro').innerHTML='<option value="">Escolha</option>'+B.map(b=>`<option value="${b[1]}">${b[0]}</option>`).join(''); }
  $('#fa').onsubmit=async e=>{ e.preventDefault(); const f=e.target, b=f.querySelector('[type=submit]'); b.disabled=true;
    try{ const r=cad?await rpc('gj_cadastro',{p_nome:f.nome.value,p_email:f.email.value,p_senha:f.senha.value,p_bairro:f.bairro.value?+f.bairro.value:null,p_telefone:f.tel.value||null}):await rpc('gj_login',{p_email:f.email.value,p_senha:f.senha.value,p_app:'app'});
      S.token=r.token; localStorage.setItem('gj_app_token',r.token); location.hash='#/'; await boot(); toast(cad?'Conta criada. Bem-vindo!':'Você entrou.'); }
    catch(err){ toast(err.message,true); b.disabled=false; } };
}
async function sair(sil){ try{ if(!sil) await rpc('gj_app',{p_token:S.token,p_acao:'sair',d:{}}); }catch(e){} localStorage.removeItem('gj_app_token'); S.token=null; S.me=null; location.hash='#/'; telaEntrar(); if(sil) toast('Sua sessão terminou. Entre de novo.',true); }

// ========== ROTAS ==========
const R={};
async function go(){
  if(!S.token){ const h=location.hash.slice(2); return telaEntrar(h==='entrar'||h==='cadastro'?h:'inicio'); }
  clearMaps(); const [r,p]=location.hash.slice(2).split('/');
  try{ const html=await (R[r||'inicio']||R.inicio)(p); app.innerHTML=html; R[(r||'inicio')+'_after']&&R[(r||'inicio')+'_after'](p); }
  catch(e){ app.innerHTML=page('',`<div class="empty">${ic('alert',28)}<b>Não deu para abrir</b><span>${esc(e.message)}</span><button class="btn btn-s" onclick="location.reload()">Tentar de novo</button></div>`); }
  window.scrollTo(0,0);
}
async function boot(){ if(!S.token) return go(); try{ S.me=await api('me'); }catch(e){ return; } go(); }
window.addEventListener('hashchange',go);

R.inicio=async()=>{
  S.me=await api('me'); const u=S.me.usuario; const ms=await api('minhas'); S.minhas=ms;
  const q=['buraco','lixo','poda_arvore','bueiro','pragas','capina'];
  return page('',`<div class="hd"><img class="hdlogo" src="/shared/assinatura-horizontal.svg" alt="Governe Junto" style="height:28px;width:auto"><span class="row" style="gap:8px"><a class="cb" href="#/avisos" aria-label="Avisos">${ic('bell',20)}${S.me.nao_lidas?'<span class="dotn"></span>':''}</a><a class="av" href="#/perfil" aria-label="Perfil">${ini(u.nome)}</a></span></div>
  <div class="col" style="gap:18px"><div class="col" style="gap:4px"><span class="mut b" style="font-size:14px">Olá, ${esc(u.nome.split(' ')[0])}${u.bairro?' · '+esc(u.bairro):''}</span><h1 style="font-size:30px">O que a sua rua precisa hoje?</h1></div>
  <a class="hero" href="#/registrar"><img src="/shared/simbolo-branco.svg" alt=""><span style="font-size:13px;font-weight:600;opacity:.85">Foto ou vídeo na hora</span><span class="d" style="font-size:25px;max-width:230px">Registrar uma manifestação</span><span class="cta">${ic('camera',17)}Começar</span></a>
  <div class="qs">${q.map(k=>`<button data-a="rapido" data-k="${k}">${sico(k,56,26,18)}${SERV[k][1].split(' ')[0]}</button>`).join('')}</div>
  <div style="display:grid;grid-template-columns:repeat(3,1fr);gap:10px">${[['registradas','registradas','var(--az7)'],['resolvidas','resolvidas','var(--vd7)'],['no_bairro','abertas no bairro','var(--mg)']].map(([k,l,c])=>`<div class="box" style="padding:14px"><div class="d" style="font-size:28px;color:${c}">${S.me.stats[k]}</div><div class="mut" style="font-size:12px;font-weight:600">${l}</div></div>`).join('')}</div>
  <div class="col" style="gap:0"><div class="row sb" style="padding-bottom:4px"><h2 style="font-size:20px">Suas manifestações</h2>${ms.length?'<a href="#/minhas" class="b" style="font-size:14px">Ver todas</a>':''}</div>
  ${ms.length?ms.slice(0,4).map(li).join(''):`<div class="box empty" style="padding:28px">${ic('camera',28)}<b>Nenhuma ainda</b><span>Viu algo na rua? Fotografe e registre.</span></div>`}</div></div>`);
};
const li=m=>`<a class="li" href="#/m/${m.id}">${sico(m,42,21,12)}<span class="grow col" style="gap:3px"><span class="t">${esc(m.titulo)}</span><span class="mut" style="font-size:12px">${m.protocolo} · ${rel(m.criado_em)}</span></span>${chipC(m.status_base||m.status)}</a>`;

R.minhas=async()=>{ const ms=await api('minhas'); const f=S.fm||'';
  const l=ms.filter(m=>!f||(f==='abertas'?['moderacao','nova','encaminhada','andamento'].includes(m.status_base):f==='avaliar'?m.status_base==='respondida':m.status_base==='avaliada'));
  return page('minhas',`<div class="hd"><h1 style="font-size:28px">Minhas manifestações</h1></div><div class="seg" style="margin-bottom:8px">${[['','Todas'],['abertas','Abertas'],['avaliar','Para avaliar'],['avaliadas','Avaliadas']].map(([k,t])=>`<button class="${f===k?'on':''}" data-a="fm" data-k="${k}">${t}</button>`).join('')}</div>
  ${l.length?l.map(li).join(''):`<div class="empty">Nada neste filtro.</div>`}`); };

// ========== REGISTRAR ==========
R.registrar=async()=>{
  if(!S.draft) S.draft={fotos:[],anonimo:false};
  const g=Object.entries(SERV).filter(([k])=>!['personalizada','outro_governo'].includes(k));
  return page('registrar',`${back('#/','Nova manifestação','<span class="mut b" style="width:44px;text-align:right;font-size:13px">1 de 3</span>')}<div class="steps"><i class="on"></i><i></i><i></i></div>
  <h1 style="font-size:28px;margin-bottom:14px">O que você quer registrar?</h1><div class="sgrid">${g.map(([k,v])=>`<button class="sbtn ${S.draft.servico===k?'on':''}" data-a="serv" data-k="${k}">${sico(k,38,20,11)}<span>${v[1]}</span></button>`).join('')}</div>
  <div class="lbl" style="margin:18px 0 10px">Outros casos</div><div class="col" style="gap:10px">
  <button class="box row" style="text-align:left" data-a="cat" data-k="personalizada">${sico('personalizada',40,21,12)}<span class="grow col" style="gap:2px"><b style="font-size:14px">Reclamação personalizada</b><span class="mut" style="font-size:12px">Um caso só seu, com as suas palavras</span></span>${ic('chev',18,'#64666C')}</button>
  <button class="box row" style="text-align:left" data-a="cat" data-k="outro_governo">${sico('outro_governo',40,21,12)}<span class="grow col" style="gap:2px"><b style="font-size:14px">Outro governo</b><span class="mut" style="font-size:12px">Sem resposta do Estado ou da União</span></span>${ic('chev',18,'#64666C')}</button></div>
  <p class="mut" style="font-size:13px;text-align:center;margin-top:16px">Escolha o serviço e envie a foto ou o vídeo do local.</p>`);
};
R.passo=async()=>{
  const d=S.draft; if(!d||(!d.servico&&!d.categoria)){ location.hash='#/registrar'; return ''; }
  const nome=d.servico?SERV[d.servico][1]:SERV[d.categoria][1];
  const bs=S.me.bairros;
  return page('registrar',`${back('#/registrar',esc(nome),'<span class="mut b" style="width:44px;text-align:right;font-size:13px">2 de 3</span>')}<div class="steps"><i class="on"></i><i class="on"></i><i></i></div>
  <div class="col" style="gap:16px">
  <div class="col" style="gap:8px"><span class="b" style="font-size:14px">Foto ou vídeo do local</span><div class="photos" id="ph">${phHTML()}</div></div>
  ${d.categoria==='outro_governo'?`<label class="field">Qual governo não respondeu?<select class="sel" id="esf"><option>Governo do Estado</option><option>Governo Federal</option></select></label>`:''}
  ${d.categoria?`<label class="field">Assunto<input class="inp" id="tit" placeholder="Em poucas palavras" value="${esc(d.titulo||'')}"></label>`:''}
  <div class="box col" style="gap:10px;padding:14px"><div class="row"><span style="width:56px;height:56px;border-radius:12px;overflow:hidden;flex:none;background:#EAEEF0" id="mm"></span><span class="grow col" style="gap:2px"><b style="font-size:14px" id="loct">${d.lat?'Local marcado pelo GPS':'Onde é?'}</b><span class="mut" style="font-size:12px" id="locs">${d.lat?d.lat.toFixed(5)+', '+d.lng.toFixed(5):'Use sua localização ou escolha o bairro'}</span></span><button class="btn btn-sm" style="background:var(--az1);color:var(--az7)" data-a="gps">${ic('locate',16)}GPS</button></div>
  <select class="sel" id="bai" aria-label="Bairro"><option value="">Bairro</option>${bs.map(b=>`<option value="${b.id}" ${(d.bairro_id||S.me.usuario.bairro_id)==b.id?'selected':''}>${esc(b.nome)}</option>`).join('')}</select>
  <input class="inp" id="end" placeholder="Rua e número ou ponto de referência" value="${esc(d.endereco||'')}"></div>
  <label class="field">Conte em poucas palavras<textarea class="ta" id="desc" rows="3" placeholder="O que está acontecendo?">${esc(d.descricao||'')}</textarea></label>
  <div id="sim"></div>
  <label class="row sb" style="font-size:14px;font-weight:600;cursor:pointer">Não mostrar meu nome no bairro<input type="checkbox" id="ano" class="sr" ${d.anonimo?'checked':''}><span class="sw"></span></label>
  </div><div class="fix"><button class="btn btn-p big" data-a="enviar">${ic('send',19)}Enviar para a prefeitura</button></div>`,'nb');
};
function phHTML(){ const d=S.draft; return d.fotos.map((f,i)=>`<div class="p">${f.startsWith('data:video')?`<video src="${f}" muted></video>`:`<img src="${f}" alt="Foto ${i+1}">`}<button data-a="rmfoto" data-i="${i}" aria-label="Remover foto">${ic('x',14)}</button></div>`).join('')+(d.fotos.length<3?`<label class="add">${ic('camera',24)}${d.fotos.length?'Mais uma':'Fotografar'}<input type="file" accept="image/*,video/*" capture="environment" hidden id="fin"></label>${d.fotos.length?'':`<label class="add" style="color:var(--mut)">${ic('image',24)}Da galeria<input type="file" accept="image/*,video/*" multiple hidden id="fin2"></label>`}`:''); }
function bindFotos(){ ['#fin','#fin2'].forEach(s=>{ const i=$(s); if(i) i.onchange=async()=>{ for(const f of i.files){ if(S.draft.fotos.length>=3) break; try{ S.draft.fotos.push(await compress(f)); }catch(e){ toast(e.message,true); } } $('#ph').innerHTML=phHTML(); bindFotos(); }; }); }
R.passo_after=async()=>{ bindFotos(); const d=S.draft; if(d.lat) miniMap();
  const b=$('#bai'); const chk=async()=>{ if(!d.servico||!b.value) return $('#sim').innerHTML=''; const s=await api('similares',{servico:d.servico,bairro_id:+b.value}); $('#sim').innerHTML=s.length?`<div class="box col" style="gap:10px;background:var(--az1);color:var(--az7)"><div class="row">${ic('users',20)}<b style="font-size:14px">${s.length===1?'Um vizinho já registrou':'Vizinhos já registraram'} algo parecido no bairro</b></div>${s.slice(0,3).map(x=>`<div class="row" style="background:#fff;border-radius:14px;padding:10px;color:var(--gr)"><span class="grow col" style="gap:1px"><b style="font-size:14px">${esc(x.titulo)}</b><span class="mut" style="font-size:12px">${x.protocolo} · ${x.apoios} apoios</span></span><button class="eu" data-a="apoiar" data-id="${x.id}">${ic('plus',15)}Eu também</button></div>`).join('')}<span style="font-size:12px">Apoiar soma força ao pedido. Se for outro caso, siga com o envio.</span></div>`:''; };
  b.onchange=chk; chk(); if(!d.lat) gps(true); };
function miniMap(){ const el=$('#mm'); if(!el||!window.L) return; el.innerHTML=''; const m=L.map(el,{zoomControl:false,attributionControl:false,dragging:false,scrollWheelZoom:false,doubleClickZoom:false,touchZoom:false}).setView([S.draft.lat,S.draft.lng],16); L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png').addTo(m); L.circleMarker([S.draft.lat,S.draft.lng],{radius:6,color:'#fff',weight:3,fillColor:'#175E94',fillOpacity:1}).addTo(m); S.maps.push(m); }
function gps(silencioso){ if(!navigator.geolocation){ if(!silencioso) toast('GPS indisponível neste aparelho.',true); return; }
  navigator.geolocation.getCurrentPosition(p=>{ S.draft.lat=p.coords.latitude; S.draft.lng=p.coords.longitude; const t=$('#loct'); if(t){ t.textContent='Local marcado pelo GPS'; $('#locs').textContent=S.draft.lat.toFixed(5)+', '+S.draft.lng.toFixed(5); miniMap();
    const bs=S.me.bairros; let best=null,bd=1e9; bs.forEach(b=>{ const dd=(b.lat-S.draft.lat)**2+(b.lng-S.draft.lng)**2; if(dd<bd){bd=dd;best=b;} }); if(best&&bd<0.002){ $('#bai').value=best.id; $('#bai').dispatchEvent(new Event('change')); } } },
  ()=>{ if(!silencioso) toast('Não deu para pegar o GPS. Escolha o bairro.',true); },{enableHighAccuracy:true,timeout:8000}); }
R.enviado=async(id)=>{ const m=await api('detalhe',{id:+id});
  return page('minhas',`<div class="col" style="gap:18px;align-items:center;text-align:center;padding-top:40px"><img src="/shared/simbolo.svg" alt="" style="width:120px"><span class="chip s-andamento">${ic('check',14)}Enviada</span><h1 style="font-size:32px">Recebemos, obrigado!</h1><p class="mut" style="font-size:16px;line-height:1.5;max-width:340px">Sua manifestação passa por uma revisão rápida e segue para a secretaria responsável. Você recebe aviso a cada passo.</p>
  <div class="box col" style="gap:4px;width:100%"><span class="lbl">Protocolo</span><span class="d" style="font-size:34px">${m.protocolo}</span><span class="mut" style="font-size:13px">${esc(m.titulo)} · ${esc(m.bairro||'')}</span></div>
  <a class="btn btn-p btn-lg" style="width:100%" href="#/m/${m.id}">Acompanhar</a><a class="btn btn-g" href="#/">Voltar ao início</a></div>`); };

// ========== DETALHE ==========
const PASSOS=[['moderacao','Registrada','Você enviou a manifestação','var(--az)'],['nova','Na prefeitura','Aprovada e recebida pelo órgão','var(--noite)'],['andamento','Em andamento','Uma equipe foi chamada','var(--vd)'],['respondida','Respondida','O órgão publicou a resposta','var(--am)'],['avaliada','Sua nota','Diga se a resposta atendeu','var(--mg)']];
const ORD={moderacao:0,nova:1,encaminhada:1,andamento:2,respondida:3,avaliada:4,cancelada:-1};
R.m=async(id)=>{
  const m=await api('detalhe',{id:+id}); S.det=m; const sb=m.status_base; const o=ORD[sb]; const ev=t=>(m.eventos.find(e=>e.tipo===t)||{}).criado_em;
  const evDt={0:ev('criada'),1:ev('aprovada'),2:ev('os_aberta')||ev('encaminhada'),3:ev('respondida'),4:ev('avaliada')};
  const fotosO=(m.anexos||[]).filter(a=>a.origem!=='cidadao'), fotosC=(m.anexos||[]).filter(a=>a.origem==='cidadao');
  const msgs=m.eventos.filter(e=>e.tipo==='mensagem');
  return page('minhas',`${back(m.minha?'#/minhas':'#/bairro','Acompanhamento')}<div class="col" style="gap:14px">
  <div class="col" style="gap:8px"><div class="row wrap" style="gap:6px">${chipC(sb)}<span class="chip" style="background:${servOf(m)[2]};color:${servOf(m)[3]}">${ic(servOf(m)[0],13)}${esc(servOf(m)[1])}</span></div><h1 style="font-size:27px">${esc(m.titulo)}</h1><span class="mut" style="font-size:13px">Protocolo ${m.protocolo} · ${esc(m.bairro||'')} · ${dia(m.criado_em)}</span></div>
  ${sb==='cancelada'?`<div class="box" style="background:#ECEAE4">${ic('x',18)} <b>Cancelada.</b> <span class="mut">${esc((m.eventos.filter(e=>e.tipo==='reprovada'||e.tipo==='cancelada').pop()||{}).texto||'')}</span></div>`:
  `<div class="box tlv">${PASSOS.map(([k,t,s,c],i)=>{const dn=i<=o&&!(i===4&&sb!=='avaliada'); return `<div class="st"><span class="c" style="${dn?'background:'+c:'border:2px solid '+c+';background:#fff'}">${dn?ic('check',15):''}</span><span class="col" style="gap:2px"><b style="font-size:14px">${t}</b><span class="mut" style="font-size:12px">${s}</span></span><span class="mut" style="font-size:12px">${dn&&evDt[i]?dt(evDt[i],{day:'2-digit',month:'short'}):''}</span></div>`}).join('')}</div>`}
  ${m.minha&&m.descricao?`<div class="box col" style="gap:8px"><span class="lbl">Você escreveu</span><p style="font-size:14px;line-height:1.5">${esc(m.descricao)}</p>${fotosC.length?`<div class="thumbs">${fotosC.map(a=>a.mime&&a.mime.startsWith('video')?`<video src="${a.dados}" data-a="zoom" muted></video>`:`<img src="${a.dados}" data-a="zoom" alt="">`).join('')}</div>`:''}</div>`:''}
  ${msgs.map(e=>`<div class="box col" style="gap:6px;background:var(--az1);color:var(--az7)"><span class="row b" style="font-size:12px;gap:6px">${ic('chat',15)}Mensagem da prefeitura · ${dt(e.criado_em)}</span><p style="font-size:14px;line-height:1.5">${esc(e.texto)}</p></div>`).join('')}
  ${m.resposta?`<div class="box col" style="gap:10px"><span class="row b" style="gap:8px;font-size:12px;letter-spacing:.06em;text-transform:uppercase;color:var(--am8)">${ic('landmark',16)}Resposta da prefeitura</span><p style="font-size:15px;line-height:1.5">${esc(m.resposta)}</p>${fotosO.length?`<div class="thumbs">${fotosO.map(a=>`<img src="${a.dados}" data-a="zoom" alt="Foto do serviço">`).join('')}</div>`:''}</div>`:''}
  ${sb==='avaliada'?`<div class="box row" style="background:var(--mg1);color:var(--mg)"><span class="d" style="font-size:38px">${m.nota}</span><span class="col" style="gap:2px"><b>Sua nota</b><span style="font-size:13px">${esc(m.comentario_nota||'Obrigado por avaliar.')}</span></span></div>`:''}
  ${!m.minha?`<button class="eu ${m.apoiei?'on':''}" style="height:48px;justify-content:center" data-a="apoiar" data-id="${m.id}" data-re="1">${ic(m.apoiei?'check':'plus',17)}${m.apoiei?'Você apoia':'Eu também'} · ${m.apoios} apoios</button>`:(m.apoios?`<span class="note">${ic('users',14)}${m.apoios} ${m.apoios>1?'vizinhos apoiam':'vizinho apoia'} este pedido</span>`:'')}
  ${m.minha&&['moderacao','nova','encaminhada'].includes(sb)?`<button class="btn btn-g" data-a="cancelar" data-id="${m.id}" style="color:var(--mg)">Cancelar manifestação</button>`:''}
  </div>${m.minha&&sb==='respondida'?`<div class="fix"><a class="btn btn-m big" href="#/avaliar/${m.id}">Dar a nota de 0 a 5</a></div>`:''}`,m.minha&&sb==='respondida'?'nb':'');
};
R.avaliar=async(id)=>{ const m=S.det&&S.det.id==id?S.det:await api('detalhe',{id:+id}); S.nota=null;
  return page('minhas',`${back('#/m/'+id,'Avaliar resposta')}<div class="col" style="gap:16px;align-items:center;text-align:center"><img src="/shared/simbolo.svg" alt="" style="width:96px;margin-top:6px"><h1 style="font-size:28px">A resposta atendeu ao que você pediu?</h1><p class="mut" style="font-size:14px;line-height:1.45">Dê uma nota de 0 a 5. Sua avaliação ajuda a acompanhar a qualidade do atendimento.</p>
  <div class="nota" style="width:100%">${[0,1,2,3,4,5].map(n=>`<button data-a="nota" data-n="${n}" aria-label="Nota ${n}">${n}</button>`).join('')}</div><div class="row sb mut" style="width:100%;font-size:12px;font-weight:600"><span>Não atendeu</span><span>Atendeu totalmente</span></div>
  <label class="field" style="width:100%;text-align:left">Comentário (opcional)<textarea class="ta" id="com" rows="3" placeholder="Conte o que achou"></textarea></label></div>
  <div class="fix"><button class="btn btn-m big" data-a="avaliar" data-id="${id}" id="bav" disabled>Enviar avaliação</button></div>`,'nb'); };

// ========== BAIRRO ==========
R.bairro=async()=>{ const l=await api('proximas'); S.prox=l; const u=S.me.usuario;
  const no=l.filter(x=>x.bairro_id===u.bairro_id&&!['avaliada'].includes(x.status));
  const lista=(no.length?no:l).slice(0,25);
  return `<div class="lay">${tabs('bairro')}<div style="position:relative"><div class="mapc" id="mapb"></div>
  <div class="sheet"><div class="grab"></div><div class="row sb"><h2 style="font-size:21px">${no.length?'Perto de você':'Na cidade'}</h2><span class="mut b" style="font-size:13px">${esc(u.bairro||'')}${no.length?' · '+no.length+' abertas':''}</span></div>
  <p class="mut" style="font-size:13px;line-height:1.4;margin:6px 0 4px">Já registraram? Toque em <b style="color:var(--az7)">Eu também</b> e a prefeitura vê quantos vizinhos pedem a mesma coisa.</p>
  ${lista.map(x=>`<div class="li">${sico(x,40,20,12)}<a class="grow col" style="gap:2px;color:var(--gr)" href="#/m/${x.id}"><b style="font-size:14px">${esc(x.titulo)}</b><span class="mut" style="font-size:12px">${esc(x.bairro||'')} · ${esc(STC[x.status]||x.status)} · ${rel(x.criado_em)}</span></a>${x.minha?'<span class="tag">sua</span>':`<button class="eu ${x.apoiei?'on':''}" data-a="apoiar" data-id="${x.id}">${ic(x.apoiei?'check':'plus',15)}${x.apoios}</button>`}</div>`).join('')}</div></div></div>`; };
R.bairro_after=()=>{ const u=S.me.usuario; const b=S.me.bairros.find(x=>x.id===u.bairro_id)||{lat:-18.925,lng:-48.275};
  const m=L.map('mapb',{zoomControl:false}).setView([b.lat-0.008,b.lng],14); L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png',{attribution:'© OpenStreetMap'}).addTo(m); S.maps.push(m);
  S.prox.filter(x=>x.lat).forEach(x=>L.marker([x.lat,x.lng],{icon:L.divIcon({className:'',html:`<div class="pin" style="background:${PIN[x.servico||x.categoria]||'#175E94'};${x.minha?'width:22px;height:22px':''}"></div>`,iconSize:[16,16]})}).bindPopup(`<b>${esc(x.titulo)}</b><br><a href="#/m/${x.id}">Ver</a>`).addTo(m)); };

// ========== AVISOS / PERFIL ==========
R.avisos=async()=>{ const d=await api('notificacoes'); api('ler_notificacoes').then(()=>{ if(S.me) S.me.nao_lidas=0; });
  return page('avisos',`${back('#/','Avisos')}<div class="col" style="gap:10px">${d.notificacoes.map(n=>`<a class="box row" style="align-items:flex-start;color:var(--gr);${n.lida?'':'box-shadow:inset 3px 0 0 var(--mg)'}" href="${n.manifestacao_id?'#/m/'+n.manifestacao_id:'#/avisos'}"><span style="width:40px;height:40px;border-radius:12px;background:var(--az1);color:var(--az7);display:grid;place-items:center;flex:none">${ic(n.manifestacao_id?'bell':'send',19)}</span><span class="col grow" style="gap:3px"><b style="font-size:14px">${esc(n.titulo)}</b><span class="mut" style="font-size:13px;line-height:1.4">${esc(n.texto)}</span><span class="mut" style="font-size:12px">${rel(n.criado_em)}</span></span></a>`).join('')||'<div class="empty">Nenhum aviso ainda.</div>'}
  ${d.comunicados.length?`<div class="lbl" style="margin-top:10px">Comunicados da prefeitura</div>${d.comunicados.map(c=>`<div class="box col" style="gap:4px"><b>${esc(c.titulo)}</b><span style="font-size:14px;line-height:1.45">${esc(c.texto)}</span><span class="mut" style="font-size:12px">${esc(c.bairro||'Toda a cidade')} · ${dia(c.enviado_em)}</span></div>`).join('')}`:''}</div>`); };
R.perfil=async()=>{ S.me=await api('me'); const u=S.me.usuario;
  return page('perfil',`<div class="hd"><h1 style="font-size:28px">Perfil</h1><a class="cb" href="#/avisos" aria-label="Avisos">${ic('bell',20)}${S.me.nao_lidas?'<span class="dotn"></span>':''}</a></div><div class="col" style="gap:14px">
  <div class="box row"><span class="av" style="width:56px;height:56px;font-size:18px">${ini(u.nome)}</span><div class="col" style="gap:2px"><b style="font-size:17px">${esc(u.nome)}</b><span class="mut" style="font-size:13px">${esc(u.email)}</span></div></div>
  <label class="field">Nome<input class="inp" id="pn" value="${esc(u.nome)}"></label><label class="field">Celular<input class="inp" id="pt" type="tel" value="${esc(u.telefone||'')}"></label>
  <label class="field">Bairro<select class="sel" id="pb">${S.me.bairros.map(b=>`<option value="${b.id}" ${u.bairro_id===b.id?'selected':''}>${esc(b.nome)}</option>`).join('')}</select></label>
  <button class="btn btn-p" data-a="salvar">Salvar</button>
  <div class="box col" style="gap:8px"><b>Instalar o app</b><span class="mut" style="font-size:13px;line-height:1.45">${isAndroid?'No Chrome, toque em ⋮ e depois em “Instalar app”.':'No Safari, toque em Compartilhar e depois em “Adicionar à Tela de Início”.'}</span>${S.install?'<button class="btn btn-s" data-a="instalar">Instalar agora</button>':''}</div>
  <button class="btn btn-s" data-a="sair">${ic('logout',18)}Sair</button><p class="note" style="justify-content:center">Ambiente de demonstração · dados fictícios</p></div>`); };

// ========== AÇÕES ==========
const A={
  govbr:()=>modal(`<div class="row sb"><h2 style="font-size:22px">Entrar com gov.br</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div><p style="line-height:1.5">A integração com o gov.br entra na versão oficial, depois do credenciamento do órgão. Neste teste, entre com e-mail e senha.</p><button class="btn btn-p btn-lg" data-close onclick="location.hash='#/entrar'">Entrar com e-mail</button>`),
  entrar:(el,e)=>{ e.preventDefault(); location.hash='#/entrar'; telaEntrar('entrar'); },
  cadastro:(el,e)=>{ e.preventDefault(); location.hash='#/cadastro'; telaEntrar('cadastro'); },
  rapido:el=>{ S.draft={fotos:[],anonimo:false,servico:el.dataset.k}; location.hash='#/passo'; },
  serv:el=>{ S.draft={...(S.draft||{fotos:[]}),servico:el.dataset.k,categoria:null}; location.hash='#/passo'; },
  cat:el=>{ S.draft={...(S.draft||{fotos:[]}),servico:null,categoria:el.dataset.k}; location.hash='#/passo'; },
  rmfoto:el=>{ S.draft.fotos.splice(+el.dataset.i,1); $('#ph').innerHTML=phHTML(); bindFotos(); },
  gps:()=>gps(false),
  zoom:el=>lightbox(el.getAttribute('src')),
  fm:el=>{ S.fm=el.dataset.k; go(); },
  enviar:async el=>{ const d=S.draft; d.bairro_id=$('#bai').value; d.endereco=$('#end').value; d.descricao=$('#desc').value; d.anonimo=$('#ano').checked; if($('#tit')) d.titulo=$('#tit').value; if($('#esf')) d.esfera=$('#esf').value;
    if(!d.fotos.length&&!d.categoria) return toast('Fotografe o local antes de enviar.',true);
    if(!d.bairro_id) return toast('Escolha o bairro.',true);
    if(d.categoria&&!(d.titulo||'').trim()) return toast('Escreva o assunto.',true);
    el.disabled=true; el.innerHTML='<span class="spin" style="border-color:rgba(255,255,255,.3);border-top-color:#fff"></span>Enviando…';
    try{ const m=await api('criar',{servico:d.servico,categoria:d.categoria||'servico',titulo:d.titulo,descricao:d.descricao,bairro_id:+d.bairro_id,endereco:d.endereco,lat:d.lat,lng:d.lng,anonimo:d.anonimo,esfera:d.esfera,fotos:d.fotos,tipo:d.categoria==='personalizada'?'critica':'solicitacao'});
      S.draft=null; location.hash='#/enviado/'+m.id; }
    catch(e){ toast(e.message,true); el.disabled=false; el.innerHTML=ic('send',19)+'Enviar para a prefeitura'; } },
  apoiar:async el=>{ try{ const r=await api('apoiar',{id:+el.dataset.id}); if(el.dataset.re) return go(); el.classList.toggle('on',r.apoiei); el.innerHTML=ic(r.apoiei?'check':'plus',15)+(el.textContent.includes('Eu')?(r.apoiei?'Você apoia':'Eu também'):r.apoios); toast(r.apoiei?'Apoio registrado. A prefeitura vê que você também pede.':'Apoio retirado.'); }catch(e){ toast(e.message,true); } },
  cancelar:async el=>{ if(!confirm('Cancelar esta manifestação?')) return; try{ await api('cancelar',{id:+el.dataset.id}); toast('Manifestação cancelada.'); go(); }catch(e){ toast(e.message,true); } },
  nota:el=>{ document.querySelectorAll('.nota button').forEach(b=>b.classList.toggle('on',b===el)); S.nota=+el.dataset.n; const b=$('#bav'); b.disabled=false; b.textContent='Enviar nota '+S.nota; },
  avaliar:async el=>{ if(S.nota==null) return; el.disabled=true; try{ await api('avaliar',{id:+el.dataset.id,nota:S.nota,comentario:$('#com').value}); toast('Obrigado! Sua nota foi enviada.'); location.hash='#/m/'+el.dataset.id; }catch(e){ toast(e.message,true); el.disabled=false; } },
  salvar:async()=>{ try{ await api('perfil_salvar',{nome:$('#pn').value,telefone:$('#pt').value,bairro_id:$('#pb').value}); toast('Perfil salvo.'); go(); }catch(e){ toast(e.message,true); } },
  sair:()=>sair(),
  instalar:async()=>{ if(S.install){ S.install.prompt(); S.install=null; } },
};
document.addEventListener('click',e=>{ const el=e.target.closest('[data-a]'); if(!el) return; const f=A[el.dataset.a]; if(f){ if(el.tagName==='BUTTON') e.preventDefault(); f(el,e); } });
window.addEventListener('beforeinstallprompt',e=>{ e.preventDefault(); S.install=e; });
setInterval(async()=>{ if(!S.token||document.hidden) return; try{ const me=await api('me'); if(S.me&&me.nao_lidas>(S.me.nao_lidas||0)){ toast('Você tem um aviso novo da prefeitura.'); } S.me=me; }catch(e){} },30000);
boot();
})();

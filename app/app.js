(function(){
const {rpc,esc,ST,chip,SERV,servOf,sico,PIN,dt,dia,rel,toast,modal,lightbox,compress} = GJ;
const ua=navigator.userAgent; const isAndroid=/Android/i.test(ua)||new URLSearchParams(location.search).get('plataforma')==='android';
document.documentElement.classList.add(isAndroid?'android':'ios');
// sem zoom: o app tem que se comportar como app nativo
['gesturestart','gesturechange','gestureend'].forEach(ev=>document.addEventListener(ev,e=>e.preventDefault(),{passive:false}));
['touchstart','touchmove'].forEach(ev=>document.addEventListener(ev,e=>{ if(e.touches.length>1&&!e.target.closest('.leaflet-container')) e.preventDefault(); },{passive:false}));
document.addEventListener('dblclick',e=>{ if(!e.target.closest('.leaflet-container')) e.preventDefault(); });
document.addEventListener('wheel',e=>{ if(e.ctrlKey) e.preventDefault(); },{passive:false});
// cor da barra do sistema (Android e Safari): acompanha a foto na abertura e o Papel nas telas internas
const setTC=c=>{ const m=document.querySelector('meta[name=theme-color]'); if(m&&m.content!==c) m.content=c; };
const standalone=()=>(window.matchMedia&&matchMedia('(display-mode: standalone)').matches)||navigator.standalone===true;
if('serviceWorker' in navigator) navigator.serviceWorker.register('/app/sw.js',{scope:'/app/'}).catch(()=>{});
const S={token:localStorage.getItem('gj_app_token'),me:null,d:{},draft:null,maps:[],seq:0,rota:null,de:null,deAv:'#/'};
const $=s=>document.querySelector(s); const app=$('#app');
// mensagens em português para os códigos de erro do servidor que o cliente da API ainda não conhece
const MSGL={DADO_INVALIDO:'Algum dado não foi aceito. Confira e tente de novo.',SERVICO_INVALIDO:'Este serviço não está disponível. Escolha outro.',SERVICO_OBRIGATORIO:'Escolha o serviço.',BAIRRO_INVALIDO:'Escolha um bairro da lista.',TEXTO_LONGO:'O texto ficou longo demais. Encurte um pouco.',ARQUIVO_INVALIDO:'Não deu para ler este arquivo. Tente outra foto.',ARQUIVO_GRANDE:'Arquivo grande demais. Tente outra foto.',MUITOS_ARQUIVOS:'Cabem até 3 fotos ou vídeos.',NOTA_INVALIDA:'Escolha uma nota de 0 a 5.',NAO_ENCONTRADA:'Manifestação não encontrada.',ACAO_INVALIDA:'Esta ação não está disponível.'};
const trad=e=>{ if(e&&e.code&&(MSGL[e.code]&&e.message===e.code||/^[A-Z0-9_]+$/.test(e.message||''))) e.message=MSGL[e.code]||'Algo deu errado. Tente de novo.'; return e; };
const api=(a,d)=>rpc('gj_app',{p_token:S.token,p_acao:a,d:d||{}}).catch(e=>{ if(e.code==='SESSAO_INVALIDA'){ sair(true); } throw trad(e); });
const ini=n=>esc(String(n||'?').split(' ').filter(Boolean).slice(0,2).map(x=>[...x][0]).join('').toUpperCase());
// só aceita foto ou vídeo embutido (data URL); qualquer outra coisa vinda do servidor não vira src
const dsrc=GJ.src||(v=>/^data:(image\/(jpeg|png|webp|gif)|video\/(mp4|webm|quicktime));base64,[A-Za-z0-9+\/=]+$/.test(v||'')?v:'');
const num=v=>{ const n=Number(v); return Number.isFinite(n)?n:0; };
const STC={moderacao:'Recebida',nova:'Na prefeitura',encaminhada:'Encaminhada',andamento:'Em andamento',respondida:'Respondida',avaliada:'Avaliada',cancelada:'Cancelada'};
const chipC=s=>STC[s]?chip(s==='moderacao'?'nova':s,STC[s]):chip('cancelada',String(s||''));
const back=(href,t,right='')=>`<div class="hd"><a class="cb" href="${href}" aria-label="Voltar"><span style="display:grid;transform:${isAndroid?'scaleX(-1)':'none'}">${ic(isAndroid?'arrow':'back',20,null,2)}</span></a><span class="t">${t}</span>${right||'<span style="width:44px"></span>'}</div>`;
function clearMaps(){ S.maps.forEach(m=>{try{m.remove()}catch(e){}}); S.maps=[]; S.mm=null; }
function tabs(on){ const it=[['','home','Início'],['minhas','inbox','Minhas'],['registrar',null,'Registrar'],['bairro','pin','Bairro'],['perfil','user','Perfil']];
  const n=S.me&&S.me.nao_lidas;
  return `<nav class="tabs" aria-label="Abas">${it.map(([k,i,l])=>i?`<a href="#/${k}" class="${on===k?'on':''}"><span class="pill">${ic(i,23)}</span>${l}${k==='perfil'?`<span class="nb" ${n?'':'hidden'}>${num(n)||''}</span>`:''}</a>`:`<a href="#/registrar" class="fab" aria-label="Registrar manifestação">${ic('camera',26,'#fff',2)}</a>`).join('')}</nav>
  <a class="mfab" href="#/registrar">${ic('camera',22,'#fff',2)}Registrar</a>
  <nav class="rail" aria-label="Seções"><img src="/shared/assinatura-horizontal.svg" alt="Governe Junto" style="height:30px;width:auto;align-self:flex-start;margin:0 8px 24px">${[['','home','Início'],['minhas','inbox','Minhas manifestações'],['bairro','pin','Meu bairro'],['avisos','bell','Avisos'],['perfil','user','Perfil']].map(([k,i,l])=>`<a href="#/${k}" class="${on===k?'on':''}">${ic(i,21)}${l}${k==='avisos'?`<span class="chip s-avaliada nbr" style="margin-left:auto" ${n?'':'hidden'}>${num(n)||''}</span>`:''}</a>`).join('')}<a class="reg" href="#/registrar">${ic('camera',21,'#fff',2)}Registrar</a></nav>`; }
const page=(on,inner,cls='')=>`<div class="lay ${cls.includes('nb')?'flow':''} ${on==='registrar'?'noreg':''}">${tabs(on)}<main class="ph ${cls}">${inner}</main></div>`;
const sino=()=>`<a class="cb" href="#/avisos" aria-label="Avisos">${ic('bell',20)}<span class="dotn" ${S.me&&S.me.nao_lidas?'':'hidden'}></span></a>`;
// atualiza o ponto do sino e o contador sem redesenhar a tela
function selos(){ const n=(S.me&&S.me.nao_lidas)||0; document.querySelectorAll('.tabs .nb,.rail .nbr').forEach(e=>{ e.textContent=n||''; e.hidden=!n; }); document.querySelectorAll('.cb .dotn').forEach(e=>e.hidden=!n); }
const SKEL=`<div class="skl" aria-busy="true" aria-label="Carregando"><i class="skel" style="height:40px;width:62%"></i><i class="skel" style="height:148px;border-radius:24px"></i><i class="skel" style="height:68px;border-radius:20px"></i><i class="skel" style="height:68px;border-radius:20px"></i><i class="skel" style="height:68px;border-radius:20px"></i></div>`;
const ABA={'':'',inicio:'',minhas:'minhas',m:'minhas',avaliar:'minhas',enviado:'minhas',registrar:'registrar',passo:'registrar',bairro:'bairro',avisos:'avisos',perfil:'perfil'};

// ========== ENTRAR ==========
function telaEntrar(modo){
  clearMaps(); S.rota=null; modo=modo||'inicio'; document.documentElement.classList.toggle('abertura',modo==='inicio'); setTC(modo==='inicio'?'#757C80':'#F7F5F0');
  if(modo==='inicio'){ app.innerHTML=`<div class="splash"><img class="bg" src="https://governe-junto-brandbook.vercel.app/assets/k_fecho.webp" alt=""><div class="veil"></div><div class="sp-in"><div class="sp-mid"><img class="sp-logo" src="/shared/assinatura-vertical.svg" alt="Governe Junto"></div><div class="sp-bt"><button class="btn btn-lg btn-p" data-a="govbr">Entrar com gov.br</button><div class="row"><button class="btn btn-lg sp-ln grow" data-a="entrar">Entrar com e-mail</button><button class="btn btn-lg sp-ln grow" data-a="cadastro">Criar conta</button></div></div></div></div>`; return; }
  const cad=modo==='cadastro';
  app.innerHTML=`<main class="ph in" style="padding-bottom:40px">${back('#/', cad?'Criar conta':'Entrar')}<form id="fa" class="col" style="gap:14px"><div class="col" style="gap:6px;margin-bottom:6px"><img src="/shared/simbolo.svg" alt="" style="width:44px"><h1 style="font-size:30px;margin-top:8px">${cad?'Crie sua conta':'Que bom te ver'}</h1><p class="mut">${cad?'Leva menos de um minuto.':'Entre para registrar e acompanhar.'}</p></div>
  ${cad?`<label class="field">Nome<input class="inp" name="nome" required autocomplete="name" autocapitalize="words" enterkeyhint="next"></label>`:''}
  <label class="field">E-mail<input class="inp" name="email" type="email" required autocomplete="username" inputmode="email" autocapitalize="none" autocorrect="off" spellcheck="false" enterkeyhint="next"></label>
  <label class="field">Senha<input class="inp" name="senha" type="password" required minlength="4" autocomplete="${cad?'new-password':'current-password'}" enterkeyhint="${cad?'next':'go'}"></label>
  ${cad?`<label class="field">Seu bairro<select class="sel" name="bairro" id="cbairro"><option value="">Carregando…</option></select></label><label class="field">Celular (opcional)<input class="inp" name="tel" type="tel" inputmode="tel" autocomplete="tel"></label>`:''}
  <button class="btn btn-p btn-lg" type="submit">${cad?'Criar conta':'Entrar'}</button>
  <p class="mut" style="text-align:center;font-size:14px">${cad?'Já tem conta? <a class="lnk b" href="#/" data-a="entrar">Entrar</a>':'Não tem conta? <a class="lnk b" href="#/" data-a="cadastro">Criar agora</a>'}</p></form></main>`;
  if(cad){ const sel=$('#cbairro'); const poe=B=>{ if(sel.isConnected) sel.innerHTML='<option value="">Escolha</option>'+B.map(b=>`<option value="${num(b.id)}">${esc(b.nome)}</option>`).join(''); };
    if(S.bairrosPub) poe(S.bairrosPub); else rpc('gj_bairros',{}).then(B=>{ S.bairrosPub=B||[]; poe(S.bairrosPub); }).catch(()=>{ if(sel.isConnected) sel.innerHTML='<option value="">Não deu para carregar. Escolha depois, no Perfil.</option>'; }); }
  $('#fa').onsubmit=async e=>{ e.preventDefault(); const f=e.target, b=f.querySelector('[type=submit]'); if(b.disabled) return; b.disabled=true; const rot=b.textContent; b.innerHTML='<span class="spin" style="border-color:rgba(255,255,255,.3);border-top-color:#fff"></span>'+(cad?'Criando…':'Entrando…'); if(document.activeElement&&document.activeElement.blur) document.activeElement.blur();
    try{ const r=cad?await rpc('gj_cadastro',{p_nome:f.nome.value,p_email:f.email.value,p_senha:f.senha.value,p_bairro:f.bairro.value?+f.bairro.value:null,p_telefone:f.tel.value||null}):await rpc('gj_login',{p_email:f.email.value,p_senha:f.senha.value,p_app:'app'});
      S.token=r.token; localStorage.setItem('gj_app_token',r.token); S.draft=null; S.fm=''; if(location.hash!=='#/') history.replaceState(null,'','#/'); await boot(); toast(cad?'Conta criada. Bem-vindo!':'Você entrou.'); }
    catch(err){ toast(trad(err).message,true); b.disabled=false; b.textContent=rot; } };
}
async function sair(sil){ try{ if(!sil) await rpc('gj_app',{p_token:S.token,p_acao:'sair',d:{}}); }catch(e){} localStorage.removeItem('gj_app_token'); S.token=null; S.me=null; S.draft=null; S.seq++; document.querySelectorAll('.modal-bg,.lightbox').forEach(x=>x.remove()); if(location.hash!=='#/'&&location.hash!=='') history.replaceState(null,'','#/'); telaEntrar(); window.scrollTo(0,0); if(sil) toast('Sua sessão terminou. Entre de novo.',true); }

// ========== ROTAS ==========
const R={};
const ERRO=e=>`<div class="empty">${ic('alert',28)}<b>Não deu para abrir</b><span>${esc(e.message)}</span><button class="btn btn-s" onclick="location.reload()">Tentar de novo</button></div>`;
async function go(){
  // a sessão vale o que está guardado no aparelho: se o token sumiu (saiu em outra aba, dados limpos), volta para a abertura
  const guard=localStorage.getItem('gj_app_token'); if(S.token&&!guard){ S.token=null; S.me=null; S.draft=null; }
  if(!S.token){ S.seq++; const h=location.hash.slice(2); return telaEntrar(h==='entrar'||h==='cadastro'?h:'inicio'); }
  const eu=++S.seq; document.documentElement.classList.remove('abertura'); setTC('#F7F5F0');
  const [r0,p]=location.hash.slice(2).split('/'); const r=R[r0]&&!/_after$/.test(r0)?r0:'inicio'; const rota=r+'/'+(p||''); const nova=rota!==S.rota;
  // de onde a pessoa veio, para o botão voltar levar ao lugar certo
  if(nova){ const ant=S.rota?S.rota.split('/')[0]:''; const h=a=>'#/'+(a==='inicio'?'':a); if(r==='m'&&ant!=='avaliar'&&ant!=='m') S.de=['inicio','minhas','bairro','avisos'].includes(ant)?h(ant):null; if(r==='avisos'&&ant!=='m') S.deAv=['perfil','minhas','bairro'].includes(ant)?h(ant):'#/'; }
  // se a resposta demora, mostra a tela nova em esqueleto em vez de deixar a antiga parada
  const esp=nova?setTimeout(()=>{ if(eu===S.seq){ clearMaps(); app.innerHTML=page(ABA[r]||'',SKEL); window.scrollTo(0,0); } },220):0;
  try{ const html=await R[r](p); if(eu!==S.seq) return; clearTimeout(esp); clearMaps(); app.innerHTML=html; if(nova){ const ph=app.querySelector('.ph'); if(ph) ph.classList.add('in'); } S.rota=rota; R[r+'_after']&&R[r+'_after'](p); }
  catch(e){ clearTimeout(esp); if(eu!==S.seq) return; if(!S.token) return telaEntrar(); S.rota=null; app.innerHTML=page(ABA[r]||'',ERRO(e)); }
  if(nova) window.scrollTo(0,0);
}
async function boot(){ if(!S.token) return go(); try{ S.me=await api('me'); }catch(e){ if(S.token) app.innerHTML=`<main class="ph">${ERRO(e)}</main>`; return; } go(); }
window.addEventListener('hashchange',go);

R.inicio=async()=>{
  const [me,ms]=await Promise.all([api('me'),api('minhas')]); S.me=me; S.minhas=ms; const u=me.usuario;
  const q=['buraco','lixo','poda_arvore','bueiro','pragas','capina'];
  return page('',`<div class="hd"><img class="hdlogo" src="/shared/assinatura-horizontal.svg" alt="Governe Junto" style="height:28px;width:auto"><span class="row" style="gap:8px">${sino()}<a class="av" href="#/perfil" aria-label="Perfil">${ini(u.nome)}</a></span></div>
  <div class="col" style="gap:18px"><div class="col" style="gap:4px"><span class="mut b" style="font-size:14px">Olá, ${esc(String(u.nome||'').split(' ')[0])}${u.bairro?' · '+esc(u.bairro):''}</span><h1 style="font-size:30px">O que a sua rua precisa hoje?</h1></div>
  <a class="hero" href="#/registrar"><img src="/shared/simbolo-branco.svg" alt=""><span style="font-size:13px;font-weight:600;opacity:.85">Foto ou vídeo na hora</span><span class="d" style="font-size:25px;max-width:230px">Registrar uma manifestação</span><span class="cta">${ic('camera',17)}Começar</span></a>
  <div class="qs">${q.map(k=>`<button data-a="rapido" data-k="${k}">${sico(k,56,26,18)}${SERV[k][1].split(' ')[0]}</button>`).join('')}</div>
  <div style="display:grid;grid-template-columns:repeat(3,1fr);gap:10px">${[['registradas','registradas','var(--az7)'],['resolvidas','resolvidas','var(--vd7)'],['no_bairro','abertas no bairro','var(--mg)']].map(([k,l,c])=>`<div class="box" style="padding:14px"><div class="d" style="font-size:28px;color:${c}">${num(S.me.stats[k])}</div><div class="mut" style="font-size:12px;font-weight:600">${l}</div></div>`).join('')}</div>
  <div class="col" style="gap:0"><div class="row sb" style="padding-bottom:4px"><h2 style="font-size:20px">Suas manifestações</h2>${ms.length?'<a href="#/minhas" class="b lnk" style="font-size:14px">Ver todas</a>':''}</div>
  ${ms.length?ms.slice(0,4).map(li).join(''):`<div class="box empty" style="padding:28px">${ic('camera',28)}<b>Nenhuma ainda</b><span>Viu algo na rua? Fotografe e registre.</span></div>`}</div></div>`);
};
const li=m=>`<a class="li" href="#/m/${num(m.id)}">${sico(m,42,21,12)}<span class="grow col" style="gap:3px"><span class="t">${esc(m.titulo)}</span><span class="mut" style="font-size:12px">${esc(m.protocolo)} · ${esc(rel(m.criado_em))}</span></span>${chipC(m.status_base||m.status)}</a>`;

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
  <div class="col" style="gap:8px"><span class="b" style="font-size:14px">Foto ou vídeo do local${d.categoria?' <span class="mut" style="font-weight:500">(opcional)</span>':''}</span><div class="photos" id="ph">${phHTML()}</div></div>
  ${d.categoria==='outro_governo'?`<label class="field">Qual governo não respondeu?<select class="sel" id="esf">${['Governo do Estado','Governo Federal'].map(o=>`<option ${d.esfera===o?'selected':''}>${o}</option>`).join('')}</select></label>`:''}
  ${d.categoria?`<label class="field">Assunto<input class="inp" id="tit" placeholder="Em poucas palavras" maxlength="120" enterkeyhint="next" value="${esc(d.titulo||'')}"></label>`:''}
  <div class="box col" style="gap:10px;padding:14px" id="loc">
   <div class="mm" id="mm" hidden></div>
   <div class="row" style="align-items:flex-start"><span class="grow col" style="gap:3px"><b class="row" style="font-size:15px;gap:8px;line-height:1.3" id="loct">Onde é?</b><span class="mut" style="font-size:13px;line-height:1.35" id="locs"></span></span><button class="btn btn-sm" style="background:var(--az1);color:var(--az7);flex:none" data-a="gps" id="bgps">${ic('locate',16)}GPS</button></div>
   <span class="note" id="loca" hidden>${ic('pin',14)}Não é aqui? Arraste o pino.</span>
   <label class="field" id="numw" hidden>Número (se souber)<input class="inp" id="num" inputmode="numeric" maxlength="10" autocomplete="off" enterkeyhint="done" style="max-width:170px" value="${esc(d.numero||'')}"></label>
   <button class="lnk b" id="bcorr" data-a="corrigir" style="align-self:flex-start;color:var(--az);font-size:14px;min-height:28px" hidden>Corrigir endereço</button>
   <div class="col" id="locf" style="gap:10px">
    <select class="sel" id="bai" aria-label="Bairro"><option value="">Bairro</option>${bs.map(b=>`<option value="${num(b.id)}" ${(d.bairro_id!=null?d.bairro_id:S.me.usuario.bairro_id)==b.id?'selected':''}>${esc(b.nome)}</option>`).join('')}</select>
    <input class="inp" id="end" placeholder="Rua e número ou ponto de referência" aria-label="Endereço" maxlength="180" autocomplete="street-address" enterkeyhint="next" value="${esc(d.endereco||'')}">
   </div></div>
  <label class="field">Conte em poucas palavras<textarea class="ta" id="desc" rows="3" maxlength="2000" placeholder="O que está acontecendo?">${esc(d.descricao||'')}</textarea></label>
  <div id="sim"></div>
  <label class="row sb" style="font-size:14px;font-weight:600;cursor:pointer">Não mostrar meu nome no bairro<input type="checkbox" id="ano" class="sr" ${d.anonimo?'checked':''}><span class="sw"></span></label>
  </div><div class="fix"><button class="btn btn-p big" data-a="enviar">${ic('send',19)}Enviar para a prefeitura</button></div>`,'nb');
};
function phHTML(){ const d=S.draft; return d.fotos.map((f,i)=>`<div class="p">${f.startsWith('data:video')?`<video src="${f}" muted></video>`:`<img src="${f}" alt="Foto ${i+1}">`}<button data-a="rmfoto" data-i="${i}" aria-label="Remover foto">${ic('x',14)}</button></div>`).join('')+(d.fotos.length>=3?'':d.fotos.length===2?`<label class="add">${ic('plus',24)}Mais uma<input type="file" accept="image/*,video/*" hidden id="fin2"></label>`:`<label class="add">${ic('camera',24)}${d.fotos.length?'Outra foto':'Fotografar'}<input type="file" accept="image/*,video/*" capture="environment" hidden id="fin"></label><label class="add" style="color:var(--mut)">${ic('image',24)}Da galeria<input type="file" accept="image/*,video/*" multiple hidden id="fin2"></label>`); }
function bindFotos(){ ['#fin','#fin2'].forEach(s=>{ const i=$(s); if(i) i.onchange=async()=>{ const fs=[...i.files]; if(!fs.length) return; const lb=i.closest('.add'); if(lb){ lb.style.pointerEvents='none'; lb.insertAdjacentHTML('afterbegin','<span class="spin"></span>'); const sv=lb.querySelector('svg'); if(sv) sv.remove(); } let sobrou=false; for(const f of fs){ if(S.draft.fotos.length>=3){ sobrou=true; break; } try{ S.draft.fotos.push(await compress(f)); }catch(e){ toast(e.message,true); } } if(sobrou) toast('Cabem até 3 fotos ou vídeos.',true); if(!$('#ph')) return; $('#ph').innerHTML=phHTML(); bindFotos(); }; }); }
R.passo_after=async()=>{ const d=S.draft; if(!d||!$('#bai')) return; bindFotos();
  // guarda o que foi digitado: voltar um passo não apaga o rascunho
  [['#desc','descricao'],['#tit','titulo'],['#esf','esfera']].forEach(([s,k])=>{ const e=$(s); if(e) e.addEventListener('input',()=>{ d[k]=e.value; }); }); $('#ano').addEventListener('change',e=>{ d.anonimo=e.target.checked; });
  $('#end').addEventListener('input',e=>{ d.endereco=e.target.value; locUI(); }); $('#num').addEventListener('input',e=>{ d.numero=e.target.value.trim(); locUI(); });
  const b=$('#bai'); const chk=async()=>{ d.bairro_id=b.value; if(!d.servico||!b.value) return $('#sim').innerHTML=''; let s; try{ s=await api('similares',{servico:d.servico,bairro_id:+b.value}); }catch(e){ return; } if(!$('#sim')||b.value!=d.bairro_id) return; $('#sim').innerHTML=s.length?`<div class="box col" style="gap:10px;background:var(--az1);color:var(--az7)"><div class="row">${ic('users',20)}<b style="font-size:14px">${s.length===1?'Um vizinho já registrou':'Vizinhos já registraram'} algo parecido no bairro</b></div>${s.slice(0,3).map(x=>`<div class="row" style="background:#fff;border-radius:14px;padding:10px;color:var(--gr)"><span class="grow col" style="gap:1px"><b style="font-size:14px">${esc(x.titulo)}</b><span class="mut" style="font-size:12px">${esc(x.protocolo)} · <span data-ap="${num(x.id)}">${apTxt(x.apoios)}</span></span></span><button class="eu" data-a="apoiar" data-id="${num(x.id)}" data-rot="1">${ic('plus',15)}Eu também</button></div>`).join('')}<span style="font-size:12px">Apoiar soma força ao pedido. Se for outro caso, siga com o envio.</span></div>`:''; };
  b.onchange=()=>{ chk(); locUI(); }; chk();
  if(d.lat!=null){ d.geo='ok'; d.buscando=false; locUI(); miniMap(); } else if(d.geo==='falha'){ locUI(); } else gps(true); };

// ---------- local: GPS, endereço automático e pino arrastável ----------
const semAc=v=>String(v||'').normalize('NFD').replace(/[\u0300-\u036f]/g,'').toLowerCase().replace(/[^a-z0-9 ]/g,' ').replace(/\s+/g,' ').trim();
const metros=(la1,lo1,la2,lo2)=>{ const r=x=>x*Math.PI/180, h=Math.sin(r(la2-la1)/2)**2+Math.cos(r(la1))*Math.cos(r(la2))*Math.sin(r(lo2-lo1)/2)**2; return 12742000*Math.asin(Math.sqrt(h)); };
// bairro pelo nome que o mapa devolveu (sem acento e sem caixa); se não bater, o de centro mais próximo, em metros
function bairroDe(nome,lat,lng){ const bs=(S.me&&S.me.bairros)||[]; const perto=l=>l.filter(b=>b.lat!=null&&b.lng!=null).map(b=>[metros(lat,lng,+b.lat,+b.lng),b]).sort((x,y)=>x[0]-y[0]);
  const n=semAc(nome); if(n.length>=4){ const ig=bs.find(b=>semAc(b.nome)===n); if(ig) return ig; const ct=bs.filter(b=>{ const k=semAc(b.nome); return k.length>=4&&(k.includes(n)||n.includes(k)); }); if(ct.length===1) return ct[0]; if(ct.length>1){ const p=perto(ct); return p.length?p[0][1]:ct[0]; } }
  const p=perto(bs); return p.length&&p[0][0]<8000?p[0][1]:null; }
const GEO={cache:{},ult:0,seq:0,tmr:0};
async function pegaJSON(url){ const c=new AbortController(), t=setTimeout(()=>c.abort(),6000); try{ const r=await fetch(url,{signal:c.signal}); if(!r.ok) throw new Error('http'); return await r.json(); } finally{ clearTimeout(t); } }
// coordenada -> rua, número e bairro. Nominatim primeiro, Photon se falhar; no máximo 1 chamada por segundo e cache por coordenada (5 casas)
async function reverso(lat,lng){ const la=(+lat).toFixed(5), lo=(+lng).toFixed(5), k=la+','+lo; if(GEO.cache[k]) return GEO.cache[k];
  const agora=Date.now(), quando=Math.max(agora,GEO.ult+1000); GEO.ult=quando; if(quando>agora) await new Promise(r=>setTimeout(r,quando-agora));
  let o=null;
  try{ const j=await pegaJSON(`https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=${la}&lon=${lo}&zoom=18&addressdetails=1&accept-language=pt-BR`); const a=j&&j.address; if(a) o={rua:a.road||a.pedestrian||a.footway||a.residential||'',num:a.house_number||'',bairro:a.suburb||a.neighbourhood||a.quarter||a.city_district||''}; }catch(e){}
  if(!o||(!o.rua&&!o.bairro)){ try{ const j=await pegaJSON(`https://photon.komoot.io/reverse?lon=${lo}&lat=${la}&lang=default`); const p=j&&j.features&&j.features[0]&&j.features[0].properties; if(p) o={rua:p.street||p.name||'',num:p.housenumber||'',bairro:p.district||p.locality||''}; }catch(e){} }
  if(!o||(!o.rua&&!o.bairro)) return null;
  o={rua:String(o.rua).trim().slice(0,150),num:String(o.num).trim().slice(0,10),bairro:String(o.bairro).trim()}; GEO.cache[k]=o; return o; }
const endTxt=d=>{ const e=(d.endereco||'').trim(); return (d.auto&&d.semnum&&d.numero&&e?e+', '+d.numero:e).slice(0,200); };
const precTxt=d=>d.pino?'ajustado no mapa':d.precisao!=null?'precisão de ~'+d.precisao+' m':'';
// desenha o cartão do local conforme o estado: buscando o GPS, localizado (com ou sem endereço) ou sem GPS
function locUI(){ const d=S.draft, t=$('#loct'); if(!d||!t) return; const s=$('#locs'), est=d.geo||'', b=$('#bai'); const bn=b&&b.value?b.selectedOptions[0].textContent:'';
  const sp='<span class="spin" style="width:16px;height:16px;border-width:2px;flex:none"></span>';
  if(est==='busca'){ t.innerHTML=sp+'Localizando…'; s.textContent='Buscando a sua posição pelo GPS.'; }
  else if(est==='ok'&&d.buscando){ t.innerHTML=sp+'Buscando o endereço…'; s.textContent=precTxt(d); }
  else if(est==='ok'){ t.textContent=endTxt(d)||(d.pino?'Local marcado no mapa':'Local marcado pelo GPS'); s.textContent=[bn,precTxt(d)].filter(Boolean).join(' · ')||(d.lat.toFixed(5)+', '+d.lng.toFixed(5)); }
  else if(est==='falha'){ t.textContent='Onde é?'; s.textContent='Não conseguimos sua localização. Informe o bairro e a rua.'; }
  else { t.textContent='Onde é?'; s.textContent='Use o GPS ou informe o bairro e a rua.'; }
  const auto=est==='ok'&&d.auto&&!d.buscando, fechado=!d.aberto&&(est==='busca'||(est==='ok'&&(d.buscando||d.auto)));
  $('#mm').hidden=est!=='ok'; $('#loca').hidden=est!=='ok'; $('#numw').hidden=!(auto&&d.semnum); $('#locf').hidden=fechado;
  const bc=$('#bcorr'); bc.hidden=!fechado||(est==='ok'&&d.buscando); bc.textContent=est==='busca'?'Preencher à mão':'Corrigir endereço';
  const bg=$('#bgps'); bg.disabled=est==='busca'; bg.innerHTML=ic('locate',16)+(est==='falha'?'Tentar de novo':'GPS'); }
// fixa a coordenada (do GPS ou do pino), busca o endereço e preenche rua, número e bairro sozinho
async function fixarLocal(lat,lng,prec,doPino){ const d=S.draft; if(!d) return; d.lat=lat; d.lng=lng; d.pino=!!doPino; d.precisao=doPino||prec==null?null:Math.max(1,Math.round(prec)); d.geo='ok'; d.buscando=true; const eu=++GEO.seq; locUI(); miniMap();
  const o=await reverso(lat,lng); if(eu!==GEO.seq||S.draft!==d) return; d.buscando=false;
  const b=bairroDe(o&&o.bairro,lat,lng);
  if(o&&o.rua){ d.rua=o.rua; d.semnum=!o.num; d.endereco=o.rua+(o.num?', '+o.num:''); d.numero=''; d.auto=true; }
  else { if(d.auto) d.endereco=''; d.auto=false; d.semnum=false; d.numero=''; }
  if(b) d.bairro_id=String(b.id);
  const sel=$('#bai'); if(!sel) return; if(b) sel.value=b.id; $('#end').value=d.endereco||''; $('#num').value=''; locUI(); sel.dispatchEvent(new Event('change')); }
function miniMap(){ const el=$('#mm'), d=S.draft; if(!el||!window.L||!d||d.lat==null) return; el.hidden=false;
  if(S.mm&&S.mm.el===el){ S.mm.pin.setLatLng([d.lat,d.lng]); S.mm.map.invalidateSize(); S.mm.map.setView([d.lat,d.lng],S.mm.map.getZoom(),{animate:true}); return; }
  if(el._leaflet_id){ try{ S.mm&&S.mm.map.remove(); }catch(e){} el._leaflet_id=null; el.innerHTML=''; }
  const m=L.map(el,{zoomControl:false,attributionControl:false,scrollWheelZoom:false,doubleClickZoom:false}).setView([d.lat,d.lng],17);
  L.control.attribution({prefix:false,position:'bottomright'}).addTo(m); L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png',{attribution:'© OpenStreetMap',maxZoom:19}).addTo(m);
  const pin=L.marker([d.lat,d.lng],{draggable:true,autoPan:true,keyboard:false,icon:L.divIcon({className:'',html:'<div class="pino" aria-label="Pino do local"></div>',iconSize:[44,44],iconAnchor:[22,22]})}).addTo(m);
  // ao soltar o pino (ou tocar em outro ponto do mapa), refaz o endereço; o atraso evita chamadas em sequência
  const moveu=ll=>{ clearTimeout(GEO.tmr); GEO.tmr=setTimeout(()=>fixarLocal(+ll.lat.toFixed(6),+ll.lng.toFixed(6),null,true),350); };
  pin.on('dragend',()=>moveu(pin.getLatLng())); m.on('click',e=>{ pin.setLatLng(e.latlng); moveu(e.latlng); });
  S.maps.push(m); S.mm={el,map:m,pin}; }
function gps(silencioso){ const d=S.draft; if(!d) return;
  const falhou=()=>{ if(S.draft!==d) return; d.geo=d.lat!=null?'ok':'falha'; locUI(); if(d.geo==='ok') miniMap(); if(!silencioso) toast('Não conseguimos sua localização. Informe o bairro e a rua.',true); };
  if(!navigator.geolocation) return falhou();
  d.geo='busca'; locUI();
  navigator.geolocation.getCurrentPosition(p=>{ if(S.draft===d) fixarLocal(p.coords.latitude,p.coords.longitude,p.coords.accuracy,false); },falhou,{enableHighAccuracy:true,timeout:10000,maximumAge:0}); }
R.enviado=async(id)=>{ const m=await api('detalhe',{id:+id});
  return page('minhas',`<div class="col" style="gap:18px;align-items:center;text-align:center;padding-top:40px"><img src="/shared/simbolo.svg" alt="" style="width:120px"><span class="chip s-andamento">${ic('check',14)}Enviada</span><h1 style="font-size:32px">Recebemos, obrigado!</h1><p class="mut" style="font-size:16px;line-height:1.5;max-width:340px">Sua manifestação passa por uma revisão e segue para a secretaria responsável. Você recebe um aviso a cada passo.</p>
  <div class="box col" style="gap:4px;width:100%"><span class="lbl">Protocolo</span><span class="d" style="font-size:34px">${esc(m.protocolo)}</span><span class="mut" style="font-size:13px">${esc(m.titulo)} · ${esc(m.bairro||'')}</span></div>
  <a class="btn btn-p btn-lg" style="width:100%" href="#/m/${num(m.id)}">Acompanhar</a><a class="btn btn-g" href="#/">Voltar ao início</a></div>`); };

// ========== DETALHE ==========
// [chave, título, texto quando feito, cor, texto enquanto não chegou]
const PASSOS=[['moderacao','Registrada','Você enviou a manifestação','var(--az)',''],['nova','Na prefeitura','Aprovada e recebida pelo órgão','var(--noite)','Em revisão antes de seguir para o órgão'],['andamento','Em andamento','Uma equipe foi chamada','var(--vd)','Quando uma equipe for chamada'],['respondida','Respondida','O órgão publicou a resposta','var(--am)','Quando o órgão publicar a resposta'],['avaliada','Sua nota','Você avaliou a resposta','var(--mg)','Diga se a resposta atendeu']];
const ORD={moderacao:0,nova:1,encaminhada:1,andamento:2,respondida:3,avaliada:4,cancelada:-1};
R.m=async(id)=>{
  const m=await api('detalhe',{id:+id}); S.det=m; const minha=m.minha===true, evs=Array.isArray(m.eventos)?m.eventos:[], mid=num(m.id);
  // pedido de outra pessoa: nada de nota, comentário, mensagens, texto ou fotos de quem pediu; "avaliada" aparece como respondida
  const sb=!minha&&m.status_base==='avaliada'?'respondida':m.status_base; const o=ORD[sb]==null?-1:ORD[sb]; const ev=t=>(evs.find(e=>e.tipo===t)||{}).criado_em;
  const evDt={0:ev('criada'),1:ev('aprovada'),2:ev('os_aberta')||ev('encaminhada'),3:ev('respondida'),4:ev('avaliada')};
  const anx=minha&&Array.isArray(m.anexos)?m.anexos.filter(a=>a&&dsrc(a.dados)):[]; const fotosO=anx.filter(a=>a.origem!=='cidadao'), fotosC=anx.filter(a=>a.origem==='cidadao');
  const msgs=minha?evs.filter(e=>e.tipo==='mensagem'):[]; const fim=evs.filter(e=>e.tipo==='reprovada'||e.tipo==='cancelada').pop()||{};
  const volta=S.de||(minha?'#/minhas':'#/bairro'); const sv=servOf(m), ap=num(m.apoios);
  const passos=(minha?PASSOS:PASSOS.slice(0,4)).map(([k,t,s,c,sp],i)=>{ const dn=i<=o&&!(i===4&&sb!=='avaliada'); if(i===0&&!minha) s='Um vizinho enviou a manifestação'; if(i===4){ if(dn) s='Você deu nota '+num(m.nota); else if(sb==='respondida') sp='Falta a sua nota'; }
    return `<div class="st ${dn?'':'pend'}"><span class="c" style="${dn?'background:'+c:'border:2px solid '+c+';background:#fff'}">${dn?ic('check',15):''}</span><span class="col" style="gap:2px"><b style="font-size:14px">${t}</b><span class="mut" style="font-size:12px">${dn?s:sp}</span></span><span class="mut" style="font-size:12px">${dn&&evDt[i]?esc(dt(evDt[i],{day:'2-digit',month:'short'})):''}</span></div>`; }).join('');
  const fimTxt=fim.tipo==='reprovada'?esc(fim.texto||'Ela não seguiu as regras de uso.'):fim.tipo==='cancelada'&&/^Cancelada pelo cidad/.test(fim.texto||'')?(minha?'Você cancelou esta manifestação.':'Quem pediu cancelou.'):esc(fim.texto||'');
  const avaliar=minha&&sb==='respondida';
  return page(minha?'minhas':'bairro',`${back(volta,'Acompanhamento')}<div class="col" style="gap:14px">
  <div class="col" style="gap:8px"><div class="row wrap" style="gap:6px">${chipC(sb)}<span class="chip" style="background:${sv[2]};color:${sv[3]}">${ic(sv[0],13)}${esc(sv[1])}</span></div><h1 style="font-size:27px">${esc(m.titulo)}</h1><span class="mut" style="font-size:13px">Protocolo ${esc(m.protocolo)} · ${esc(m.bairro||'')} · ${esc(dia(m.criado_em))}</span></div>
  ${sb==='cancelada'?`<div class="box row" style="background:#ECEAE4;align-items:flex-start">${ic('x',18)}<span class="col" style="gap:3px"><b>${fim.tipo==='reprovada'?'Não foi publicada':'Cancelada'}</b><span class="mut" style="font-size:14px;line-height:1.45">${fimTxt}</span></span></div>`:`<div class="box tlv">${passos}</div>`}
  ${m.resposta?`<div class="box col" style="gap:10px"><span class="row b" style="gap:8px;font-size:12px;letter-spacing:.06em;text-transform:uppercase;color:var(--am8)">${ic('landmark',16)}Resposta da prefeitura</span><p style="font-size:15px;line-height:1.5">${esc(m.resposta)}</p>${fotosO.length?`<div class="thumbs">${fotosO.map(a=>`<img src="${dsrc(a.dados)}" data-a="zoom" alt="Foto do serviço">`).join('')}</div>`:''}</div>`:''}
  ${minha&&sb==='avaliada'?`<div class="box row" style="background:var(--mg1);color:var(--mg)"><span class="d" style="font-size:38px">${num(m.nota)}</span><span class="col" style="gap:2px"><b>Sua nota</b><span style="font-size:13px">${esc(m.comentario_nota||'Obrigado por avaliar.')}</span></span></div>`:''}
  ${msgs.map(e=>`<div class="box col" style="gap:6px;background:var(--az1);color:var(--az7)"><span class="row b" style="font-size:12px;gap:6px">${ic('chat',15)}Mensagem da prefeitura · ${esc(dt(e.criado_em))}</span><p style="font-size:14px;line-height:1.5">${esc(e.texto)}</p></div>`).join('')}
  ${minha&&(m.descricao||fotosC.length)?`<div class="box col" style="gap:8px"><span class="lbl">Você escreveu</span>${m.descricao?`<p style="font-size:14px;line-height:1.5">${esc(m.descricao)}</p>`:''}${fotosC.length?`<div class="thumbs">${fotosC.map(a=>dsrc(a.dados).startsWith('data:video')?`<video src="${dsrc(a.dados)}" data-a="zoom" muted playsinline></video>`:`<img src="${dsrc(a.dados)}" data-a="zoom" alt="Foto que você enviou">`).join('')}</div>`:''}</div>`:''}
  ${!minha?`<button class="eu ${m.apoiei?'on':''}" style="height:48px;justify-content:center" data-a="apoiar" data-id="${mid}" data-re="1">${ic(m.apoiei?'check':'plus',17)}${m.apoiei?'Você apoia':'Eu também'} · ${apTxt(ap)}</button>`:(ap?`<span class="note">${ic('users',14)}${ap} ${ap>1?'vizinhos apoiam':'vizinho apoia'} este pedido</span>`:'')}
  ${minha&&['moderacao','nova','encaminhada'].includes(sb)?`<button class="btn btn-g" data-a="cancelar" data-id="${mid}" style="color:var(--mg)">Cancelar manifestação</button>`:''}
  </div>${avaliar?`<div class="fix"><a class="btn btn-m big" href="#/avaliar/${mid}">Dar a nota de 0 a 5</a></div>`:''}`,avaliar?'nb':'');
};
R.avaliar=async(id)=>{ const m=S.det&&S.det.id==id?S.det:await api('detalhe',{id:+id}); S.nota=null;
  if(m.minha!==true||m.status_base!=='respondida'){ history.replaceState(null,'','#/m/'+num(id)); return R.m(id); }
  id=num(id); return page('minhas',`${back('#/m/'+id,'Avaliar resposta')}<div class="col" style="gap:16px;align-items:center;text-align:center"><img src="/shared/simbolo.svg" alt="" style="width:96px;margin-top:6px"><h1 style="font-size:28px">A resposta atendeu ao que você pediu?</h1><p class="mut" style="font-size:14px;line-height:1.45">Dê uma nota de 0 a 5. Sua avaliação ajuda a acompanhar a qualidade do atendimento.</p>
  <div class="nota" style="width:100%">${[0,1,2,3,4,5].map(n=>`<button data-a="nota" data-n="${n}" aria-label="Nota ${n}">${n}</button>`).join('')}</div><div class="row sb mut" style="width:100%;font-size:12px;font-weight:600"><span>Não atendeu</span><span>Atendeu totalmente</span></div>
  <label class="field" style="width:100%;text-align:left">Comentário (opcional)<textarea class="ta" id="com" rows="3" maxlength="500" placeholder="Conte o que achou"></textarea></label></div>
  <div class="fix"><button class="btn btn-m big" data-a="avaliar" data-id="${id}" id="bav" disabled>Enviar avaliação</button></div>`,'nb'); };

// ========== BAIRRO ==========
R.bairro=async()=>{ const l=await api('proximas'); S.prox=l; const u=S.me.usuario;
  const no=l.filter(x=>x.bairro_id===u.bairro_id&&!['avaliada'].includes(x.status));
  const lista=(no.length?no:l).slice(0,25).map(x=>({...x,id:num(x.id)}));
  return `<div class="lay bairro" data-sheet="0">${tabs('bairro')}<div style="position:relative"><div class="mapc" id="mapb"></div>
  <div class="sheet" id="folha"><div class="sheet-h" id="folhah" role="button" tabindex="0" aria-label="Abrir ou recolher a lista"><div class="grab"></div><div class="row sb"><h2 style="font-size:21px">${no.length?'Perto de você':'Na cidade'}</h2><span class="mut b" style="font-size:13px">${esc(u.bairro||'')}${no.length?' · '+no.length+(no.length===1?' aberta':' abertas'):''}</span></div></div>
  <p class="mut" style="font-size:13px;line-height:1.4;margin:6px 0 4px">Já registraram? Toque em <b style="color:var(--az7)">Eu também</b> e a prefeitura vê quantos vizinhos pedem a mesma coisa.</p>
  ${lista.map(x=>`<div class="li">${sico(x,40,20,12)}<a class="grow col" style="gap:2px;color:var(--gr)" href="#/m/${x.id}"><b style="font-size:14px">${esc(x.titulo)}</b><span class="mut" style="font-size:12px">${no.length?'':esc(x.bairro||'')+' · '}${esc(STC[x.status]||x.status)} · ${esc(rel(x.criado_em))} · <span data-ap="${x.id}" style="white-space:nowrap">${apTxt(x.apoios)}</span></span></a>${x.minha?'<span class="chip s-nova" style="flex:none">Sua</span>':`<button class="eu ${x.apoiei?'on':''}" data-a="apoiar" data-id="${x.id}" data-rot="1" aria-pressed="${x.apoiei?'true':'false'}">${ic(x.apoiei?'check':'plus',15)}${x.apoiei?'Você apoia':'Eu também'}</button>`}</div>`).join('')||'<div class="empty" style="padding:28px 0">Nenhuma manifestação aberta por aqui.</div>'}</div></div></div>`; };
const apTxt=n=>n===1?'1 apoio':(n||0)+' apoios';
R.bairro_after=()=>{ const u=S.me.usuario; const b=S.me.bairros.find(x=>x.id===u.bairro_id)||{lat:-18.925,lng:-48.275};
  const m=L.map('mapb',{zoomControl:false,attributionControl:false}).setView([(+b.lat||-18.925)-0.008,+b.lng||-48.275],14); L.control.attribution({position:'topright',prefix:false}).addTo(m); L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png',{attribution:'© OpenStreetMap'}).addTo(m); S.maps.push(m);
  // folha: toque ou arraste na alça para abrir, voltar ao meio ou recolher
  const fo=$('#folha'), fh=$('#folhah'), lay=fo.closest('.lay'); let est=0, y0=null, arr=0; const poe=n=>{ est=Math.max(-1,Math.min(1,n)); fo.classList.toggle('up',est===1); fo.classList.toggle('mini',est===-1); lay.dataset.sheet=est; if(est===-1) fo.scrollTop=0; };
  fh.addEventListener('touchstart',e=>{ y0=e.touches[0].clientY; },{passive:true});
  fh.addEventListener('touchend',e=>{ if(y0==null) return; const dy=e.changedTouches[0].clientY-y0; y0=null; if(Math.abs(dy)>24){ arr=Date.now(); poe(est+(dy<0?1:-1)); } });
  fh.addEventListener('click',()=>{ if(Date.now()-arr<400) return; poe(est===0?1:0); });
  fh.addEventListener('keydown',e=>{ if(e.key==='Enter'||e.key===' '){ e.preventDefault(); poe(est===0?1:0); } });
  S.prox.filter(x=>Number.isFinite(+x.lat)&&Number.isFinite(+x.lng)&&x.lat!=null).forEach(x=>L.marker([+x.lat,+x.lng],{icon:L.divIcon({className:'',html:`<div class="pin" style="background:${PIN[x.servico||x.categoria]||'#175E94'};${x.minha?'width:22px;height:22px':''}"></div>`,iconSize:[16,16]})}).bindPopup(`<b>${esc(x.titulo)}</b><br><a href="#/m/${num(x.id)}">Ver</a>`).addTo(m)); };

// ========== AVISOS / PERFIL ==========
R.avisos=async()=>{ const d=await api('notificacoes'); if(d.notificacoes.some(n=>!n.lida)||(S.me&&S.me.nao_lidas)){ if(S.me) S.me.nao_lidas=0; api('ler_notificacoes').catch(()=>{}); }
  return page('avisos',`${back(S.deAv||'#/','Avisos')}<div class="col" style="gap:10px">${d.notificacoes.map(n=>`<a class="box row ${n.lida?'':'nl'}" style="align-items:flex-start;color:var(--gr)" href="${n.manifestacao_id?'#/m/'+num(n.manifestacao_id):'#/avisos'}"><span style="width:40px;height:40px;border-radius:12px;background:${n.lida?'var(--az1)':'var(--mg1)'};color:${n.lida?'var(--az7)':'var(--mg)'};display:grid;place-items:center;flex:none">${ic(n.manifestacao_id?'bell':'send',19)}</span><span class="col grow" style="gap:3px"><b style="font-size:14px">${esc(n.titulo)}${n.lida?'':' <span class="novo" aria-label="novo"></span>'}</b><span class="mut" style="font-size:13px;line-height:1.4">${esc(n.texto)}</span><span class="mut" style="font-size:12px">${esc(rel(n.criado_em))}</span></span></a>`).join('')||'<div class="empty">Nenhum aviso ainda.</div>'}
  ${d.comunicados.length?`<div class="lbl" style="margin-top:10px">Comunicados da prefeitura</div>${d.comunicados.map(c=>`<div class="box col" style="gap:4px"><b>${esc(c.titulo)}</b><span style="font-size:14px;line-height:1.45">${esc(c.texto)}</span><span class="mut" style="font-size:12px">${esc(c.bairro||'Toda a cidade')} · ${esc(dia(c.enviado_em))}</span></div>`).join('')}`:''}</div>`); };
R.perfil=async()=>{ S.me=await api('me'); const u=S.me.usuario;
  return page('perfil',`<div class="hd"><h1 style="font-size:28px">Perfil</h1>${sino()}</div><div class="col" style="gap:14px">
  <div class="box row"><span class="av" style="width:56px;height:56px;font-size:18px">${ini(u.nome)}</span><div class="col" style="gap:2px"><b style="font-size:17px">${esc(u.nome)}</b><span class="mut" style="font-size:13px">${esc(u.email)}</span></div></div>
  <label class="field">Nome<input class="inp" id="pn" maxlength="80" autocomplete="name" autocapitalize="words" value="${esc(u.nome)}"></label><label class="field">Celular<input class="inp" id="pt" type="tel" inputmode="tel" autocomplete="tel" value="${esc(u.telefone||'')}"></label>
  <label class="field">Bairro<select class="sel" id="pb">${u.bairro_id==null?'<option value="">Escolha</option>':''}${S.me.bairros.map(b=>`<option value="${num(b.id)}" ${u.bairro_id===b.id?'selected':''}>${esc(b.nome)}</option>`).join('')}</select></label>
  <button class="btn btn-p" data-a="salvar">Salvar</button>
  ${standalone()?'':`<div class="box col" style="gap:8px"><b>Instalar o app</b><span class="mut" style="font-size:13px;line-height:1.45">${isAndroid?'No Chrome, toque em ⋮ e depois em “Instalar app”.':'No Safari, toque em Compartilhar e depois em “Adicionar à Tela de Início”.'}</span>${S.install?'<button class="btn btn-s" data-a="instalar">Instalar agora</button>':''}</div>`}
  <button class="btn btn-s" data-a="sair">${ic('logout',18)}Sair</button><p class="note" style="justify-content:center">Ambiente de demonstração · dados fictícios</p></div>`); };

// ========== AÇÕES ==========
const A={
  govbr:()=>modal(`<div class="row sb"><h2 style="font-size:22px">Entrar com gov.br</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div><p style="line-height:1.5">A integração com o gov.br entra na versão oficial, depois do credenciamento do órgão. Neste teste, entre com e-mail e senha.</p><button class="btn btn-p btn-lg" data-close onclick="location.hash='#/entrar'">Entrar com e-mail</button>`),
  entrar:(el,e)=>{ e.preventDefault(); location.hash='#/entrar'; telaEntrar('entrar'); },
  cadastro:(el,e)=>{ e.preventDefault(); location.hash='#/cadastro'; telaEntrar('cadastro'); },
  rapido:el=>{ S.draft={...(S.draft||{fotos:[],anonimo:false}),servico:el.dataset.k,categoria:null}; location.hash='#/passo'; },
  serv:el=>{ S.draft={...(S.draft||{fotos:[]}),servico:el.dataset.k,categoria:null}; location.hash='#/passo'; },
  cat:el=>{ S.draft={...(S.draft||{fotos:[]}),servico:null,categoria:el.dataset.k}; location.hash='#/passo'; },
  rmfoto:el=>{ S.draft.fotos.splice(+el.dataset.i,1); $('#ph').innerHTML=phHTML(); bindFotos(); },
  gps:()=>gps(false),
  corrigir:()=>{ const d=S.draft; if(!d) return; d.aberto=true; locUI(); const e=$('#end'); if(e&&d.geo!=='busca'){ e.focus(); try{ e.setSelectionRange(e.value.length,e.value.length); }catch(x){} } },
  zoom:el=>lightbox(el.getAttribute('src')),
  fm:el=>{ S.fm=el.dataset.k; go(); },
  enviar:async el=>{ const d=S.draft; d.bairro_id=$('#bai').value; d.endereco=$('#end').value; d.numero=$('#num').value.trim(); d.descricao=$('#desc').value; d.anonimo=$('#ano').checked; if($('#tit')) d.titulo=$('#tit').value; if($('#esf')) d.esfera=$('#esf').value;
    if(!d.fotos.length&&!d.categoria) return toast('Fotografe o local antes de enviar.',true);
    if(!d.bairro_id){ d.aberto=true; locUI(); return toast('Escolha o bairro.',true); }
    if(d.categoria&&!(d.titulo||'').trim()) return toast('Escreva o assunto.',true);
    el.disabled=true; el.innerHTML='<span class="spin" style="border-color:rgba(255,255,255,.3);border-top-color:#fff"></span>Enviando…';
    try{ const m=await api('criar',{servico:d.servico,categoria:d.categoria||'servico',titulo:d.categoria?d.titulo:null,descricao:d.descricao,bairro_id:+d.bairro_id,endereco:endTxt(d),lat:d.lat,lng:d.lng,anonimo:d.anonimo,esfera:d.categoria==='outro_governo'?d.esfera:null,fotos:d.fotos,tipo:d.categoria==='personalizada'?'critica':'solicitacao'});
      S.draft=null; location.replace('#/enviado/'+m.id); }
    catch(e){ toast(e.message,true); el.disabled=false; el.innerHTML=ic('send',19)+'Enviar para a prefeitura'; } },
  apoiar:async el=>{ if(el.dataset.ocup) return; el.dataset.ocup='1'; try{ const r=await api('apoiar',{id:+el.dataset.id}); if(el.dataset.re){ toast(r.apoiei?'Apoio registrado. A prefeitura vê que você também pede.':'Apoio retirado.'); return go(); } el.classList.toggle('on',r.apoiei); el.setAttribute('aria-pressed',r.apoiei?'true':'false'); el.innerHTML=ic(r.apoiei?'check':'plus',15)+(el.dataset.rot?(r.apoiei?'Você apoia':'Eu também'):num(r.apoios)); const c=document.querySelector('[data-ap="'+el.dataset.id+'"]'); if(c) c.textContent=apTxt(r.apoios); toast(r.apoiei?'Apoio registrado. A prefeitura vê que você também pede.':'Apoio retirado.'); }catch(e){ toast(e.message,true); } finally{ delete el.dataset.ocup; } },
  cancelar:el=>{ const id=+el.dataset.id; modal(`<div class="row sb"><h2 style="font-size:22px">Cancelar a manifestação?</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div><p style="line-height:1.5">Ela sai da fila da prefeitura. Se precisar, você registra de novo depois.</p><button class="btn btn-m btn-lg" id="simcanc">Cancelar manifestação</button><button class="btn btn-g btn-lg" data-close>Manter</button>`,(box,fecha)=>{ box.querySelector('#simcanc').onclick=async ev=>{ ev.currentTarget.disabled=true; try{ await api('cancelar',{id}); fecha(); toast('Manifestação cancelada.'); go(); }catch(e){ fecha(); toast(e.message,true); } }; }); },
  nota:el=>{ document.querySelectorAll('.nota button').forEach(b=>b.classList.toggle('on',b===el)); S.nota=+el.dataset.n; const b=$('#bav'); b.disabled=false; b.textContent='Enviar nota '+S.nota; },
  avaliar:async el=>{ if(S.nota==null) return; el.disabled=true; try{ await api('avaliar',{id:+el.dataset.id,nota:S.nota,comentario:$('#com').value}); S.det=null; toast('Obrigado! Sua nota foi enviada.'); location.replace('#/m/'+el.dataset.id); }catch(e){ toast(e.message,true); el.disabled=false; } },
  salvar:async el=>{ if(!$('#pn').value.trim()) return toast('Escreva o seu nome.',true); el.disabled=true; try{ await api('perfil_salvar',{nome:$('#pn').value,telefone:$('#pt').value,bairro_id:$('#pb').value}); toast('Perfil salvo.'); go(); }catch(e){ toast(e.message,true); el.disabled=false; } },
  sair:()=>sair(),
  instalar:async()=>{ if(S.install){ S.install.prompt(); S.install=null; } },
};
document.addEventListener('click',e=>{ const tt=e.target.closest('.toast'); if(tt) return tt.remove(); const el=e.target.closest('[data-a]'); if(!el) return; const f=A[el.dataset.a]; if(f){ if(el.tagName==='BUTTON') e.preventDefault(); f(el,e); } });
window.addEventListener('beforeinstallprompt',e=>{ e.preventDefault(); S.install=e; });
setInterval(async()=>{ if(!S.token||document.hidden) return; try{ const me=await api('me'); const novo=S.me&&me.nao_lidas>(S.me.nao_lidas||0); S.me=me; selos(); if(novo){ toast('Você tem um aviso novo da prefeitura.'); const r=(S.rota||'').split('/')[0]; if(['inicio','minhas','m'].includes(r)&&!document.querySelector('.modal-bg,.lightbox')) go(); } }catch(e){} },30000);
// ao voltar para o app (ou trocar de aba do navegador), confere a sessão e os avisos na hora
document.addEventListener('visibilitychange',async()=>{ if(document.hidden||!S.token) return; if(!localStorage.getItem('gj_app_token')) return go(); try{ S.me=await api('me'); selos(); }catch(e){} });
boot();
})();

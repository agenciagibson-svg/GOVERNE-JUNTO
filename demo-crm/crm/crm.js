(function(){
const {rpc,esc,src,ST,chip,SERV,servOf,sico,PIN,dt,dia,rel,prazo,toast,modal,lightbox,compress,csv} = GJ;
const S = { token: localStorage.getItem('gj_crm_token'), me:null, meta:null, verComo:'', sel:new Set(), caixa:{status:'abertas',servico:'',bairro_id:'',secretaria_id:'',busca:''}, prev:null, maps:[] , desde:new Date().toISOString() };
const $ = s => document.querySelector(s);
const app = $('#app');
const api = (a,d) => rpc('gj_crm',{p_token:S.token,p_acao:a,d:d||{}}).catch(e=>{ if(e.code==='SESSAO_INVALIDA'){ sair(true); } throw e; });
const tem = p => { const pf=(S.verComo?[S.verComo]:S.me.perfis); return pf.includes('administrador')||pf.includes(p); };
const ini = n => esc(String(n||'?').split(' ').filter(Boolean).slice(0,2).map(x=>x[0]).join('').toUpperCase());
const PERFIS = {administrador:'Administrador',ouvidoria:'Ouvidoria',secretaria:'Secretaria',equipe_campo:'Equipe de campo',moderacao:'Moderação'};
const TIPOS = {solicitacao:'Solicitação',sugestao:'Sugestão',informacao:'Pedido de informação',critica:'Crítica',denuncia:'Denúncia',elogio:'Elogio'};
const nomeServ = m => servOf(m)[1];
const opt = (arr,val,label='nome',key='id',vazio) => (vazio!==undefined?`<option value="">${esc(vazio)}</option>`:'')+arr.map(x=>`<option value="${esc(x[key])}" ${String(x[key])===String(val)?'selected':''}>${esc(x[label])}</option>`).join('');
const curto = a => a.map(x=>({...x,nome:x.nome.replace('Secretaria de ','')}));
const sec = id => (S.meta.secretarias.find(s=>s.id==id)||{}).nome||'—';
// a prévia lateral da caixa só existe em telas largas; abaixo disso o toque abre a manifestação completa
const PV = () => innerWidth>=1240;
// anexo só vira <img>/<video> se for mesmo uma foto ou um vídeo em data URL; qualquer outro texto vira um aviso (evita HTML injetado pelo conteúdo do anexo)
const midia = (a,alt='Foto') => !a||!src(a.dados) ? `<span class="semfoto" title="Arquivo que não é foto nem vídeo">${ic('image',20)}<small>Arquivo inválido</small></span>` : a.dados.startsWith('data:video') ? `<video src="${src(a.dados)}" muted playsinline data-a="zoom"></video>` : `<img src="${src(a.dados)}" alt="${esc(alt)}" data-a="zoom">`;
const n1 = v => v==null||v===''||isNaN(v) ? '—' : Number(v).toFixed(1).replace('.',','); // nota e pontos sempre com uma casa
const tmr = h => h==null?'—':(h>=48?String(Math.round(h/24*10)/10).replace('.',',')+' dias':h+' h');
const temR = p => S.me.perfis.includes('administrador')||S.me.perfis.includes(p);
const ACESSO = {visao:()=>true,mapa:()=>true,m:()=>true,caixa:()=>temR('ouvidoria')||temR('secretaria')||temR('moderacao'),os:()=>temR('ouvidoria')||temR('secretaria')||temR('equipe_campo'),moderacao:()=>temR('moderacao'),
  cidadaos:()=>temR('ouvidoria'),comunicados:()=>temR('ouvidoria'),indicadores:()=>temR('ouvidoria')||temR('secretaria'),
  vereadores:()=>temR('administrador'),assessores:()=>temR('administrador'),eleitores:()=>temR('administrador'),ranking:()=>temR('administrador'),secretarias:()=>temR('administrador'),usuarios:()=>temR('administrador'),config:()=>temR('administrador')};
function loading(){ return `<div class="col">${'<div class="skel" style="height:120px"></div>'.repeat(3)}</div>`; }
function clearMaps(){ S.maps.forEach(m=>{try{m.remove()}catch(e){}}); S.maps=[]; }

// ===================== LOGIN =====================
const DEMO=[['rita@governejunto.test','Ouvidoria','Rita Carvalho'],['julia@governejunto.test','Moderação','Júlia Mendes'],['carlos@governejunto.test','Secretaria de Obras','Carlos Prado'],['marcos@governejunto.test','Equipe de campo','Marcos Vieira']];
function telaLogin(){
  clearMaps();
  app.innerHTML = `<div class="login"><div class="art"><img class="sym" src="/demo-crm/shared/simbolo-branco.svg" alt=""><img src="/demo-crm/shared/assinatura-horizontal-branca.svg" alt="Governe Junto" style="height:40px;width:auto;align-self:flex-start">
  <div style="display:flex;flex-direction:column;gap:18px;max-width:520px;position:relative"><span class="chip" style="background:rgba(255,255,255,.12);color:#fff;align-self:flex-start">Ambiente do órgão</span><h1 style="font-size:56px;letter-spacing:-.035em">A cidade fala.<br>O órgão responde.</h1><p style="font-size:18px;line-height:1.5;color:#C9D5E2">Caixa de entrada, mapa, equipes de campo e indicadores em um só lugar. Participar é governar junto.</p></div>
  <p style="font-size:13px;color:#9FB2C7;position:relative">Ambiente de demonstração · todos os dados são fictícios</p></div>
  <div class="frm"><form id="flogin" autocomplete="on"><div class="col" style="gap:6px"><img src="/demo-crm/shared/simbolo.svg" alt="" style="width:44px;height:auto"><h2 style="font-size:30px;margin-top:10px">Entrar no CRM</h2><p class="mut">Use o e-mail cadastrado pelo administrador.</p></div>
  <label class="field">E-mail<input class="inp" name="email" type="email" required autocomplete="username"></label>
  <label class="field">Senha<input class="inp" name="senha" type="password" required autocomplete="current-password"></label>
  <button class="btn btn-p btn-lg" type="submit">Entrar</button>
  <div class="col" style="gap:8px;margin-top:8px"><span class="lbl">Contas fictícias para testar cada perfil</span><div class="demo">${DEMO.map(d=>`<button type="button" data-demo="${d[0]}">${esc(d[1])}<small>${esc(d[2])}</small></button>`).join('')}</div><p class="note">${ic('lock',14)}Senha de todas: a mesma do teste.</p></div>
  <p class="note" style="justify-content:center">É cidadão? <a class="tapm" href="/app/" style="display:inline-flex;align-items:center">Abra o app do Governe Junto</a></p></form></div></div>`;
  const f=$('#flogin');
  f.onsubmit = async e => { e.preventDefault(); const b=f.querySelector('[type=submit]'); b.disabled=true; b.textContent='Entrando…';
    try{ const r=await rpc('gj_login',{p_email:f.email.value,p_senha:f.senha.value,p_app:'crm'}); S.token=r.token; localStorage.setItem('gj_crm_token',r.token); await boot(); }
    catch(err){ toast(err.message,true); b.disabled=false; b.textContent='Entrar'; } };
  f.querySelectorAll('[data-demo]').forEach(b=>b.onclick=()=>{ f.email.value=b.dataset.demo; f.senha.focus(); });
}
async function sair(silencioso){ if(silencioso&&!S.token) return; try{ if(!silencioso) await rpc('gj_crm',{p_token:S.token,p_acao:'sair',d:{}}); }catch(e){} localStorage.removeItem('gj_crm_token'); S.token=null; S.me=null; location.hash=''; telaLogin(); if(silencioso) toast('Sua sessão terminou. Entre de novo.',true); }

// ===================== SHELL =====================
function menu(){
  const c=S.meta.contadores;
  const G=[
    ['Atendimento',[['visao','dashboard','Visão geral',null,true],['caixa','inbox','Caixa de entrada',c.caixa,tem('ouvidoria')||tem('secretaria')||tem('moderacao'),true],['mapa','pin','Mapa da cidade',null,true],
      ['os','checks','Ordens de serviço',c.os,tem('ouvidoria')||tem('secretaria')||tem('equipe_campo')],['moderacao','eye','Moderação',c.moderacao,tem('moderacao'),c.moderacao>0]]],
    ['Relacionamento',[['cidadaos','users','Cidadãos',null,tem('ouvidoria')],['comunicados','send','Comunicados',null,tem('ouvidoria')],['indicadores','chart','Indicadores',null,tem('ouvidoria')||tem('secretaria')]]],
    ['Gabinete',[['vereadores','landmark','Vereadores',null,tem('administrador')],['assessores','handshake','Assessores',null,tem('administrador')],['eleitores','user','Eleitores',null,tem('administrador')],['ranking','trophy','Ranking de vereadores',null,tem('administrador')]]],
    ['Administração',[['secretarias','building','Secretarias e equipes',null,tem('administrador')],['usuarios','key','Usuários e perfis',null,tem('administrador')],['config','settings','Configurações',null,tem('administrador')]]]];
  const r=(location.hash.slice(2).split('/')[0])||'';
  return G.map(([g,it])=>{ const v=it.filter(x=>x[4]); if(!v.length) return ''; return `<div class="grp">${g}</div>`+v.map(([k,i,l,n,_,hot])=>`<a href="#/${k}" class="${r===k||(r==='m'&&k==='caixa')?'on':''}">${ic(i,19)}${l}${n?`<span class="bd ${hot?'hot':''}">${n}</span>`:''}</a>`).join(''); }).join('');
}
function shell(inner){
  const u=S.me; const admin=u.perfis.includes('administrador');
  return `<div class="shell" id="shell"><div class="topbar-m"><button class="ibtn" style="background:transparent;border-color:rgba(255,255,255,.2);color:#fff" data-a="menu" aria-label="Abrir menu">${ic('menu',20)}</button><img src="/demo-crm/shared/assinatura-horizontal-branca.svg" alt="Governe Junto" style="height:26px"><span class="av" style="width:34px;height:34px;border-radius:50%;background:var(--am);display:grid;place-items:center;font-weight:800;font-size:12px">${ini(u.nome)}</span></div>
  <nav class="side" aria-label="Menu do CRM"><img class="logo" src="/demo-crm/shared/assinatura-horizontal-branca.svg" alt="Governe Junto"><div class="nav">${menu()}</div>
  <div class="foot"><div class="org"><small>Ambiente do órgão</small><b style="font-size:14px;line-height:1.3">${esc((S.meta.config.nome_orgao)||'Prefeitura Municipal')}</b><span style="font-size:12px;color:#C9D5E2">${esc(u.secretaria||'')}</span></div>
  ${admin?`<label style="display:flex;flex-direction:column;gap:6px;font-size:11px;font-weight:700;letter-spacing:.06em;text-transform:uppercase;color:#9FB2C7">Ver menu como<select data-a="vercomo"><option value="">Todos os meus perfis</option>${Object.entries(PERFIS).filter(([k])=>k!=='administrador').map(([k,v])=>`<option value="${k}" ${S.verComo===k?'selected':''}>${v}</option>`).join('')}</select></label>`:''}
  <div class="me"><span class="av">${ini(u.nome)}</span><div class="grow" style="display:flex;flex-direction:column"><b style="font-size:14px">${esc(u.nome)}</b><span style="font-size:12px;color:#C9D5E2">${esc(u.perfis.map(p=>PERFIS[p]).join(' · '))}</span></div><button class="ibtn" style="background:transparent;border-color:rgba(255,255,255,.15);color:#fff;width:38px;height:38px" data-a="sair" aria-label="Sair" title="Sair">${ic('logout',18)}</button></div></div></nav>
  <main class="main" id="main">${inner}</main></div>`;
}
function topo(k,t,dir=''){ return `<div class="top"><div><div class="k">${k}</div><h1>${t}</h1></div><div class="row wrap">${dir}</div></div>`; }

// ===================== ROUTER =====================
const R={};
async function go(){
  if(!S.me) return;
  clearMaps();
  const [r,p]=location.hash.slice(2).split('/');
  const padrao = S.me.perfis.length===1&&S.me.perfis[0]==='equipe_campo'?'os':(S.me.perfis.length===1&&S.me.perfis[0]==='moderacao'?'moderacao':'visao');
  let rota = r || padrao;
  if(!R[rota]) rota = padrao; // rota que não existe volta para a tela inicial do perfil
  if(rota!==r) history.replaceState(null,'','#/'+rota);
  const NOMES = {os:'Ordens de serviço',moderacao:'Moderação',visao:'Visão geral'};
  const semAcesso = `<div class="card empty">${ic('lock',28)}<b>Seu perfil não tem acesso a esta área</b><span>Se precisar deste acesso, fale com o administrador do CRM.</span><a class="btn btn-p" href="#/${padrao}">Ir para ${NOMES[padrao]}</a></div>`;
  const negado = !ACESSO[rota] || !ACESSO[rota]();
  const vez = S.vez = (S.vez||0)+1; const mesma = S.rotaAtual===location.hash; const y = mesma?window.scrollY:0; S.rotaAtual = location.hash;
  const nv0 = document.querySelector('.side .nav'); const ny = nv0?nv0.scrollTop:0;
  app.innerHTML = shell(loading()); const nv = document.querySelector('.side .nav'); if(nv) nv.scrollTop = ny;
  if(negado){ $('#main').innerHTML = semAcesso; window.scrollTo(0,0); return; }
  try{ const html = await R[rota](p); if(vez!==S.vez||!$('#main')) return; $('#main').innerHTML = html; R[rota+'_after'] && R[rota+'_after'](p); }
  catch(e){ if(vez!==S.vez||!$('#main')) return; $('#main').innerHTML = e.code==='SEM_PERFIL' ? semAcesso : `<div class="card empty">${ic('alert',28)}<b>Não deu para abrir esta tela</b><span>${esc(e.message)}</span><button class="btn btn-s" data-a="recarregar">Tentar de novo</button></div>`; }
  window.scrollTo(0,y);
}
async function refreshMeta(){ S.meta = await api('meta'); S.me = S.meta.usuario; }
async function boot(){
  if(!S.token) return telaLogin();
  try{ await refreshMeta(); }catch(e){ return telaLogin(); }
  await go();
}
window.addEventListener('hashchange', go);
setInterval(async()=>{ if(!S.token||!S.me) return; try{ const n=await api('novidades',{desde:S.desde}); S.desde=n.agora;
  if(n.novas>0){ toast(n.novas===1?`Nova manifestação: ${n.ultimas[0].titulo}`:`${n.novas} novas manifestações`); await refreshMeta(); const side=document.querySelector('.side'); if(side){ const nv=side.querySelector('.nav'); const ny=nv?nv.scrollTop:0; const tmp=document.createElement('div'); tmp.innerHTML=shell(''); side.innerHTML=tmp.querySelector('.side').innerHTML; const n2=side.querySelector('.nav'); if(n2) n2.scrollTop=ny; } }
  if(n.avaliadas>0) toast(n.avaliadas===1?'Um cidadão deu nota a uma resposta':`${n.avaliadas} novas notas de cidadãos`);
}catch(e){} }, 20000);

// ===================== VISÃO GERAL =====================
R.visao = async()=>{
  const d = await api('resumo'); const ps=d.por_status||{};
  const abertas=(ps.nova||0)+(ps.encaminhada||0);
  const k=[['nova','Novas',abertas,'aguardando leitura ou triagem'],['andamento','Em andamento',ps.andamento||0,'com equipe definida'],['respondida','Respondidas',d.respondidas_30||0,'nos últimos 30 dias'],['sem_resposta','Sem resposta',ps.sem_resposta||0,'passaram do prazo interno'],['avaliada','Nota média',n1(d.nota_media),`de 0 a 5 · ${d.avaliacoes} avaliações`]];
  const mx=Math.max(1,...d.por_dia.map(x=>x.n));
  const bars=d.por_dia.map((x,i)=>`<div data-t="${dia(x.dia)} · ${x.n}" style="height:${Math.max(2,x.n/mx*100)}%;${i>=27?'background:var(--am)':''}"></div>`).join('');
  const sv=d.por_servico.slice(0,8), mxs=Math.max(1,...sv.map(x=>x.n));
  const bai=d.por_bairro, mxb=Math.max(1,...bai.map(x=>x.n));
  const h=new Date().getHours(); const saud=h<12?'Bom dia':h<18?'Boa tarde':'Boa noite';
  return topo(`${saud}, ${esc(S.me.nome.split(' ')[0])} · ${new Date().toLocaleDateString('pt-BR',{weekday:'long',day:'numeric',month:'long'})}`,'Visão geral da cidade',`<a class="btn btn-s" href="#/indicadores">${ic('chart',18)}Indicadores</a><a class="btn btn-p" href="#/caixa">${ic('inbox',18)}Caixa de entrada</a>`)+
  `<div class="kpis">${k.map(([s,l,n,t])=>`<div class="card kpi">${chip(s,l)}<span class="n">${n}</span><span class="mut" style="font-size:13px">${t}</span></div>`).join('')}</div>
  <div class="grid2"><div class="card pad col" style="gap:16px"><div class="row sb wrap"><div class="col" style="gap:4px"><h2>Entradas por dia</h2><span class="mut" style="font-size:13px">${d.total_30} manifestações em 30 dias · os 3 últimos dias em amarelo</span></div><span class="tag">Tempo médio de resposta: ${tmr(d.tempo_medio_h)}</span></div>
  <div class="bars">${bars}</div><div class="row sb mut" style="font-size:12px"><span>${dia(d.por_dia[0].dia)}</span><span>${dia(d.por_dia[14].dia)}</span><span>hoje</span></div></div>
  <div class="card pad col" style="gap:14px"><div class="col" style="gap:4px"><h2>Nota por secretaria</h2><span class="mut" style="font-size:13px">Média de 0 a 5 e abertas agora</span></div>
  ${d.por_secretaria.map(s=>`<div class="col" style="gap:6px"><div class="row sb" style="font-size:14px"><b>${esc(s.secretaria.replace('Secretaria de ',''))}</b><span><b>${n1(s.nota)}</b> <span class="mut">· ${s.abertas} abertas</span></span></div><div class="hbar"><i style="width:${(s.nota||0)/5*100}%;background:${(s.nota||0)>=4?'var(--vd)':(s.nota||0)>=3?'var(--am)':'var(--mg)'}"></i></div></div>`).join('')}</div></div>
  <div class="grid3"><div class="card pad col" style="gap:12px"><h2>Serviços mais pedidos</h2>${sv.map(x=>`<a href="#/caixa" data-a="filtro" data-k="servico" data-v="${esc(x.servico)}" class="row tapm" style="color:var(--gr)">${sico(x.servico,34,18,10)}<div class="grow col" style="gap:5px"><div class="row sb" style="font-size:13px"><b>${esc(SERV[x.servico]?SERV[x.servico][1]:x.servico)}</b><b>${x.n}</b></div><div class="hbar" style="height:6px"><i style="height:6px;width:${x.n/mxs*100}%;background:${SERV[x.servico]?SERV[x.servico][3]:'var(--az)'}"></i></div></div></a>`).join('')}</div>
  <div class="card pad col" style="gap:8px"><div class="row sb"><h2>Bairros</h2><a href="#/mapa" class="b row tapm" style="font-size:13px">Ver no mapa</a></div>${bai.map((b,i)=>`<div class="row" style="padding:8px 0;border-top:1px solid var(--ln)"><span class="b mut" style="width:20px;font-size:13px">${i+1}</span><span class="grow" style="font-weight:600;font-size:14px">${esc(b.bairro)}</span><span class="row" style="gap:2px">${Array.from({length:8},(_,j)=>`<i style="width:8px;height:16px;border-radius:2px;background:${j<Math.round(b.n/mxb*8)?'var(--az)':'var(--az1)'}"></i>`).join('')}</span><b style="width:30px;text-align:right">${b.n}</b></div>`).join('')}</div>
  <div class="card pad col" style="gap:8px"><div class="col" style="gap:4px"><h2>Precisa de você</h2><span class="mut" style="font-size:13px">Mais perto do prazo interno</span></div>
  ${d.fila.length?d.fila.map(m=>{const p=prazo(m.prazo_interno);return `<a href="#/m/${m.id}" class="row" style="padding:10px 0;border-top:1px solid var(--ln);color:var(--gr)">${sico(m,36,18,10)}<div class="grow col" style="gap:2px"><b class="cl2" style="font-size:14px">${esc(m.titulo)}</b><span class="mut" style="font-size:12px">${esc(m.protocolo)} · ${esc(m.bairro||'')}</span></div><span class="row b nw" style="gap:4px;font-size:12px;color:${p[1]}">${ic('clock',14)}${p[0]}</span></a>`}).join(''):'<div class="empty">Tudo em dia.</div>'}
  <a class="btn btn-p" href="#/caixa" style="margin-top:auto">Abrir caixa de entrada${ic('arrow',17)}</a></div></div>`;
};

// ===================== CAIXA =====================
function linha(m){ const p=prazo(m.prazo_interno); const done=['respondida','avaliada','cancelada'].includes(m.status);
  return `<div class="mrow ${S.prev===m.id&&PV()?'atv':''}" data-a="prev" data-id="${m.id}" role="button" tabindex="0"><label class="ckw"><input class="ck" type="checkbox" data-a="ck" data-id="${m.id}" ${S.sel.has(m.id)?'checked':''} aria-label="Selecionar ${esc(m.protocolo)}"></label>${sico(m,40,20,11)}
  <span class="mn"><span class="t">${esc(m.titulo)}</span><span class="s">${esc(m.protocolo)} · ${esc(m.bairro||'sem bairro')} · ${rel(m.criado_em)} · ${ic('users',12)} ${m.apoios}${m.n_anexos?` · ${ic('camera',12)} ${m.n_anexos}`:''}${m.vereadores&&m.vereadores.length?` · ${ic('landmark',12)} ${m.vereadores.length}`:''}</span></span>
  <span class="rt"><span class="c5">${chip(m.status)}</span><span class="c4"><span class="sc">${esc((m.secretaria||'Sem secretaria').replace('Secretaria de ',''))}</span><span class="pz" style="color:${done?'var(--mut)':p[1]}">${done?(m.status==='cancelada'?'cancelada':m.nota!=null?'nota '+esc(m.nota):'aguarda nota'):p[0]}</span></span></span></div>`; }
function selbar(){ const n=S.sel.size; return n?`<div class="selbar"><b>${n} selecionada${n>1?'s':''}</b><span class="grow"></span><button class="btn btn-sm btn-p" data-a="os-nova">${ic('checks',16)}Abrir ordem de serviço</button><button class="btn btn-sm btn-s" data-a="limpa-sel">Limpar</button></div>`:''; }
R.caixa = async()=>{
  const f=S.caixa; // as abas Novas, Encaminhadas e Em andamento não repetem o que já passou do prazo (isso fica em "Sem resposta")
  const lst = (await api('lista',f)).filter(m=>!['nova','encaminhada','andamento'].includes(f.status)||m.status===f.status); S.lista=lst;
  const tabs=[['abertas','Abertas'],['nova','Novas'],['encaminhada','Encaminhadas'],['andamento','Em andamento'],['sem_resposta','Sem resposta'],['respondida','Respondidas'],['avaliada','Avaliadas'],['','Todas']];
  if(!S.prev||!lst.find(x=>x.id===S.prev)) S.prev = lst[0]?lst[0].id:null;
  [...S.sel].forEach(id=>{ if(!lst.find(x=>x.id===id)) S.sel.delete(id); });
  const filtrado = f.servico||f.bairro_id||f.secretaria_id||f.busca;
  return topo(`${lst.length} ${lst.length===1?'manifestação':'manifestações'} neste filtro${filtrado?` · <a href="#/caixa" class="b" data-a="limpa-filtro">Limpar filtros</a>`:''}`,'Caixa de entrada',`<label class="search" style="width:320px;max-width:100%">${ic('search',18)}<input id="busca" placeholder="Protocolo, assunto, rua…" value="${esc(f.busca)}" aria-label="Buscar"></label><button class="btn btn-s" data-a="csv-caixa">${ic('download',17)}Exportar</button>`)+
  `<div class="seg scroll" role="tablist" aria-label="Situação">${tabs.map(([k,l])=>`<button class="${f.status===k?'on':''}" data-a="tab" data-k="${k}">${l}</button>`).join('')}</div>
  <div class="split cx"><section class="card l" style="padding:16px;display:flex;flex-direction:column;gap:12px">
  <div class="row wrap fbar" style="gap:8px"><select class="sel sel-sm" data-a="filtro" data-k="servico" aria-label="Serviço"><option value="">Todos os serviços</option>${Object.entries(SERV).map(([k,v])=>`<option value="${k}" ${f.servico===k?'selected':''}>${v[1]}</option>`).join('')}</select>
  <select class="sel sel-sm" data-a="filtro" data-k="bairro_id" aria-label="Bairro">${opt(S.meta.bairros,f.bairro_id,'nome','id','Todos os bairros')}</select>
  <select class="sel sel-sm" data-a="filtro" data-k="secretaria_id" aria-label="Secretaria">${opt(curto(S.meta.secretarias),f.secretaria_id,'nome','id','Todas as secretarias')}</select></div>
  <div id="selbar">${selbar()}</div>
  <div id="lista">${lst.length?lst.map(linha).join(''):`<div class="empty">${ic('inbox',28)}<b>Nada por aqui</b><span>Nenhuma manifestação neste filtro.</span>${filtrado?`<button class="btn btn-s" data-a="limpa-filtro">Limpar filtros</button>`:''}</div>`}</div></section>
  <aside class="card r" id="prev" style="padding:22px">${S.prev?'<div class="skel" style="height:300px"></div>':'<div class="empty">Escolha uma manifestação.</div>'}</aside></div>`;
};
R.caixa_after = ()=>{ const b=$('#busca'); let t; b.oninput=()=>{clearTimeout(t);t=setTimeout(()=>{S.caixa.busca=b.value;S.prev=null;go().then(()=>{const x=$('#busca');if(!x)return;x.focus();x.setSelectionRange(x.value.length,x.value.length)})},400)}; if(S.prev&&PV()) preview(S.prev); };
async function preview(id){
  S.prev=id; document.querySelectorAll('.mrow').forEach(r=>r.classList.toggle('atv',r.dataset.id==id));
  const box=$('#prev'); if(!box) return; box.innerHTML='<div class="skel" style="height:300px"></div>';
  let m; try{ m=await api('detalhe',{id}); }catch(e){ if(S.prev===id&&document.body.contains(box)) box.innerHTML=`<div class="empty">${ic('alert',26)}<b>Não deu para abrir a prévia</b><span>${esc(e.message)}</span></div>`; return; }
  if(S.prev!==id||!document.body.contains(box)) return; box.scrollTop=0;
  const fotos=m.anexos.filter(a=>a.origem==='cidadao');
  box.innerHTML=`<div class="col" style="gap:14px"><div class="row wrap" style="gap:8px">${chip(m.status)}<span class="chip" style="background:${servOf(m)[2]};color:${servOf(m)[3]}">${ic(servOf(m)[0],13)}${esc(nomeServ(m))}</span><span class="mut b" style="margin-left:auto;font-size:12px">${esc(m.protocolo)}</span></div>
  <div class="col" style="gap:6px"><h2 class="cl2" style="font-size:24px;-webkit-line-clamp:3">${esc(m.titulo)}</h2><span class="mut" style="font-size:13px">${esc(m.cidadao||'')} · ${dt(m.criado_em)}</span>${m.endereco||m.bairro?`<span class="note">${ic('pin',14)}<span>${esc([m.endereco,m.bairro].filter(Boolean).join(' · '))}</span></span>`:''}</div>
  <p style="font-size:15px;line-height:1.55;overflow-wrap:anywhere">${esc(m.descricao||'')}</p>
  ${fotos.length?`<div class="thumbs">${fotos.map(a=>midia(a,'Foto enviada pelo cidadão')).join('')}</div>`:`<div class="note">${ic('image',14)}Sem foto anexada</div>`}
  ${m.apoios?`<div class="row" style="padding:12px;border-radius:12px;background:var(--az1);color:var(--az7);font-size:13px;font-weight:600">${ic('users',18)}<span><b>${m.apoios} ${m.apoios>1?'vizinhos também pediram':'vizinho também pediu'}</b> isto</span></div>`:''}
  ${m.status==='moderacao'?`<a class="btn btn-p" href="#/moderacao">Ir para a moderação</a>`:`
  ${['avaliada','cancelada'].includes(m.status)?'':`<div class="g2"><label class="field mut">Secretaria<select class="sel sel-c" data-a="upd" data-k="secretaria_id" data-id="${m.id}">${opt(curto(S.meta.secretarias),m.secretaria_id,'nome','id',m.secretaria_id?undefined:'Escolha a secretaria')}</select></label>
  <label class="field mut">Responsável<select class="sel sel-c" data-a="upd" data-k="responsavel_id" data-id="${m.id}">${opt(S.meta.equipe_crm,m.responsavel_id,'nome','id','Ninguém')}</select></label></div>`}
  ${['respondida','avaliada','cancelada'].includes(m.status)?`${m.resposta?`<div class="msg o" style="max-width:none"><b>Resposta enviada:</b> ${esc(m.resposta)}</div>`:''}${m.nota!=null?`<div class="row"><span class="chip s-avaliada">Nota ${esc(m.nota)}</span><span class="mut" style="font-size:13px">${esc(m.comentario_nota||'')}</span></div>`:''}<a class="btn btn-s" href="#/m/${m.id}">Abrir completa</a>`:`
  <div class="col" style="gap:8px"><span class="lbl">Respostas prontas</span><div class="row wrap" style="gap:6px">${S.meta.respostas_prontas.map(r=>`<button class="btn btn-sm" style="background:var(--papel);border-radius:99px" data-a="pronta" data-t="${esc(r.texto)}">${esc(r.titulo)}</button>`).join('')}</div>
  <textarea class="ta" id="resp" rows="3" placeholder="Escreva a resposta ao cidadão. Ela fica visível no app dele."></textarea></div>
  <div class="row"><button class="btn btn-p grow" data-a="responder" data-id="${m.id}">${ic('send',17)}Responder</button><a class="btn btn-s" href="#/m/${m.id}">Abrir completa</a></div>`}`}</div>`;
}

// ===================== DETALHE =====================
const EV={criada:['check','var(--az)'],aprovada:['eye','var(--roxo)'],reprovada:['x','var(--mut)'],encaminhada:['shuffle','var(--noite)'],os_aberta:['checks','var(--vd)'],no_local:['pin','var(--vd7)'],concluida:['check','var(--vd7)'],respondida:['send','var(--am)'],avaliada:['heart','var(--mg)'],cancelada:['x','var(--mut)'],comentario:['lock','var(--am8)'],mensagem:['chat','var(--az7)'],apoio_politico:['landmark','var(--noite)'],responsavel:['user','var(--mut)'],prazo:['clock','var(--mut)'],andamento:['refresh','var(--vd)']};
const EVN={criada:'Registrada pelo cidadão',aprovada:'Aprovada na moderação',reprovada:'Não aprovada',encaminhada:'Encaminhada',os_aberta:'Ordem de serviço aberta',no_local:'Equipe no local',concluida:'Serviço concluído',respondida:'Resposta enviada',avaliada:'Avaliada pelo cidadão',cancelada:'Cancelada',comentario:'Nota interna',mensagem:'Mensagem ao cidadão',apoio_politico:'Apoio de vereador',responsavel:'Responsável definido',prazo:'Prazo interno',andamento:'Em andamento'};
R.m = async(id)=>{
  const m = await api('detalhe',{id:+id}); S.det=m; const ci=m.cidadao_info||{};
  const fotosC=m.anexos.filter(a=>a.origem==='cidadao'), fotosO=m.anexos.filter(a=>a.origem!=='cidadao');
  const done=['respondida','avaliada','cancelada'].includes(m.status); const p=prazo(m.prazo_interno);
  // o servidor só aceita cada ação em certas situações; a tela mostra só o que ele aceita
  const base=m.status_base||m.status, aberta=['nova','encaminhada','andamento'].includes(base), emMod=base==='moderacao', gere=temR('ouvidoria')||temR('secretaria'), respAberta=aberta||base==='respondida', podeResp=respAberta&&gere, travaSec=!podeResp, fim=['cancelada','avaliada'].includes(base);
  const th = a => midia(a, a.origem==='cidadao'?'Foto enviada pelo cidadão':'Foto da equipe');
  const volta = ACESSO.caixa() ? ['#/caixa','Caixa de entrada'] : ACESSO.os() ? ['#/os','Ordens de serviço'] : ['#/visao','Visão geral'];
  return `<a href="${volta[0]}" class="b tapm" style="font-size:13px;display:inline-flex;gap:6px;align-items:center;align-self:flex-start">${ic('back',15)}${volta[1]}</a>`+
  topo(`<span class="row wrap" style="gap:8px">${chip(m.status)}<span class="chip" style="background:${servOf(m)[2]};color:${servOf(m)[3]}">${ic(servOf(m)[0],13)}${esc(nomeServ(m))}</span><span class="chip" style="background:#fff;border:1px solid var(--ln)">${esc(TIPOS[m.tipo]||m.tipo||'')}</span>${m.esfera?`<span class="chip s-encaminhada">${esc(m.esfera)}</span>`:''}</span>`, esc(m.titulo),
    `${aberta&&gere?`<button class="btn btn-s" data-a="os-uma" data-id="${m.id}">${ic('checks',17)}Ordem de serviço</button>`:''}${temR('administrador')&&!emMod?`<button class="btn btn-s" data-a="apoio" data-id="${m.id}">${ic('landmark',17)}Apoio de vereador</button>`:''}${aberta&&gere?`<button class="btn btn-d" data-a="cancelar-m" data-id="${m.id}">Cancelar</button>`:''}`)+
  `<p class="mut" style="font-size:14px;margin-top:-10px">Protocolo ${esc(m.protocolo)} · aberta ${dt(m.criado_em)} · ${esc(m.secretaria||'sem secretaria')}${m.equipe?' · '+esc(m.equipe):''}</p>
  <div class="split"><div class="l col" style="gap:16px">
   <section class="card pad col" style="gap:12px"><h2>O que o cidadão disse</h2><p style="font-size:16px;line-height:1.55;overflow-wrap:anywhere">${esc(m.descricao||'(sem descrição)')}</p>${fotosC.length?`<div class="thumbs">${fotosC.map(th).join('')}</div>`:`<span class="note">${ic('image',14)}Sem foto ou vídeo</span>`}
   ${m.apoios?`<div class="row" style="padding:12px;border-radius:12px;background:var(--az1);color:var(--az7);font-size:13px;font-weight:600">${ic('users',18)}<b>${m.apoios} ${m.apoios>1?'vizinhos apoiam':'vizinho apoia'}</b>${m.proximas?` · ${m.proximas} pedidos iguais no bairro`:''}</div>`:''}</section>
   <section class="card pad col" style="gap:16px"><h2>Linha do tempo</h2><ol class="tl">${m.eventos.map(e=>{const v=EV[e.tipo]||['dot','var(--mut)'];return `<li><span class="dot" style="background:${v[1]}">${ic(v[0],16)}</span><span class="col" style="gap:3px;padding-top:2px"><b style="font-size:15px">${esc(EVN[e.tipo]||e.tipo)}${e.interno?' <span class="tag">interno</span>':''}</b><span class="mut" style="font-size:13px;line-height:1.45;overflow-wrap:anywhere">${esc([e.texto&&e.texto!==EVN[e.tipo]?e.texto:'',e.autor].filter(Boolean).join(' · '))}</span></span><span class="mut" style="font-size:12px;font-weight:600;padding-top:4px">${dt(e.criado_em)}</span></li>`}).join('')}</ol></section>
   <section class="card pad col" style="gap:14px"><div class="row sb wrap"><h2>${emMod?'Em moderação':podeResp?(done?'Resposta':'Responder'):(m.resposta?'Resposta':'Notas internas')}</h2>${podeResp?`<div class="seg scroll" role="tablist"><button class="on" data-a="modo" data-k="responder">Resposta oficial</button><button data-a="modo" data-k="mensagem">Mensagem</button><button data-a="modo" data-k="nota_interna">Nota interna</button></div>`:''}</div>
   ${m.resposta?`<div class="msg o" style="max-width:none"><b>Resposta oficial · ${dt(m.respondido_em)}</b><br>${esc(m.resposta)}</div>`:''}
   ${m.nota!=null?`<div class="row" style="padding:14px;border-radius:14px;background:var(--mg1);color:var(--mg)"><span class="d" style="font-size:34px">${esc(m.nota)}</span><span class="col" style="gap:2px"><b>Nota do cidadão</b><span style="font-size:13px">${esc(m.comentario_nota||'Sem comentário')}</span></span></div>`:''}
   ${fotosO.length?`<span class="lbl">Fotos da equipe e do órgão</span><div class="thumbs">${fotosO.map(th).join('')}</div>`:''}
   ${emMod?`<p class="mut" style="font-size:14px;line-height:1.5">Esta manifestação ainda não foi aprovada. Depois da moderação ela pode receber resposta, ordem de serviço e encaminhamento.</p>${temR('moderacao')?`<a class="btn btn-p" href="#/moderacao" style="align-self:flex-start">Ir para a moderação</a>`:''}`:`
   ${podeResp?`<div class="row wrap" style="gap:6px" id="prontas">${S.meta.respostas_prontas.map(r=>`<button class="btn btn-sm" style="background:var(--papel);border-radius:99px" data-a="pronta" data-t="${esc(r.texto)}">${esc(r.titulo)}</button>`).join('')}</div>`:`<span class="note">${ic('lock',14)}${respAberta?'Seu perfil não envia resposta ao cidadão. Dá para guardar nota interna.':'Manifestação encerrada: não recebe mais resposta nem mensagem. Ainda dá para guardar nota interna.'}</span>`}
   <div class="col" style="gap:10px;border:1px solid var(--ln2);border-radius:14px;padding:12px"><textarea class="ta" id="resp" rows="4" style="border:0;padding:4px;box-shadow:none" placeholder="${!podeResp?'Escreva a nota interna. Só a equipe do CRM vê.':done?'Complementar a resposta ao cidadão…':'Escreva a resposta ao cidadão. Ela fica visível no app.'}"></textarea>
   <div id="fprev" class="thumbs"></div><div class="row wrap"><label class="btn btn-sm btn-s">${ic('attach',15)}Anexar foto<input type="file" accept="image/*,video/*" multiple hidden id="fup"></label><span class="note grow" id="modohint">${!podeResp?'Só a equipe do CRM vê. O cidadão não recebe.':done?'Nova resposta substitui a anterior e o cidadão é avisado.':'O cidadão recebe um aviso no app.'}</span><button class="btn btn-p" data-a="enviar" data-id="${m.id}">${ic(podeResp?'send':'lock',16)}<span id="modolbl">${podeResp?'Enviar resposta':'Salvar nota interna'}</span></button></div></div>`}</section>
  </div><div class="r col" style="gap:16px">
   <section class="card" style="overflow:hidden">${m.lat?`<div id="minimap" class="minimap"></div>`:''}<div style="padding:16px" class="col"><b>${esc(m.endereco||'Sem endereço')}</b><span class="mut" style="font-size:13px">${esc(m.bairro||'')}${m.lat?' · local do GPS do celular':''}</span></div></section>
   <section class="card pad col" style="gap:12px"><h2 style="font-size:18px">Encaminhamento</h2>${travaSec&&!emMod?`<span class="note">${ic('lock',14)}Encerrada: secretaria e prazo não mudam mais.</span>`:''}
   <label class="field mut">Secretaria<select class="sel" data-a="upd" data-k="secretaria_id" data-id="${m.id}" ${travaSec?'disabled':''}>${opt(S.meta.secretarias,m.secretaria_id,'nome','id',m.secretaria_id?undefined:(travaSec?'Sem secretaria':'Escolha a secretaria'))}</select></label>
   <label class="field mut">Responsável<select class="sel" data-a="upd" data-k="responsavel_id" data-id="${m.id}" ${emMod||fim?'disabled':''}>${opt(S.meta.equipe_crm,m.responsavel_id,'nome','id','Ninguém')}</select></label>
   <label class="field mut">Tipo<select class="sel" data-a="upd" data-k="tipo" data-id="${m.id}" ${emMod||fim?'disabled':''}>${Object.entries(TIPOS).map(([k,v])=>`<option value="${k}" ${m.tipo===k?'selected':''}>${v}</option>`).join('')}</select></label>
   <label class="field mut"><span>Prazo interno <span style="font-weight:700;color:${p[1]}">· ${done?'encerrado':p[0]}</span></span><input class="inp" type="datetime-local" data-a="upd" data-k="prazo_interno" data-id="${m.id}" ${travaSec?'disabled':''} value="${m.prazo_interno?new Date(new Date(m.prazo_interno).getTime()-new Date().getTimezoneOffset()*60000).toISOString().slice(0,16):''}"></label></section>
   ${ci.nome?`<section class="card pad col" style="gap:4px"><div class="row" style="padding-bottom:8px"><span class="av2" style="background:var(--mg1);color:var(--mg);width:44px;height:44px;border-radius:50%">${ini(m.anonimo?'?':ci.nome)}</span><div class="col" style="gap:0"><b>${esc(m.anonimo?'Anônimo no bairro':ci.nome)}</b><span class="mut" style="font-size:13px">${m.anonimo?esc(ci.nome)+' · nome oculto para vizinhos':'Cidadão desde '+dia(ci.desde)}</span></div></div>
   <div class="kv"><span class="mut">E-mail</span><b>${esc(ci.email)}</b></div><div class="kv"><span class="mut">Telefone</span><b>${esc(ci.telefone||'—')}</b></div><div class="kv"><span class="mut">Manifestações</span><b>${ci.total} · ${ci.resolvidas} resolvidas</b></div><div class="kv"><span class="mut">Nota média que deu</span><b>${n1(ci.nota_media)}</b></div></section>`:''}
   ${m.apoios_politicos.length?`<section class="card pad col" style="gap:8px"><h2 style="font-size:18px">Vereadores que apoiam</h2>${m.apoios_politicos.map(a=>`<div class="kv" style="flex-direction:column;gap:2px"><b style="text-align:left">${esc(a.vereador)} <span class="tag">${esc(a.partido||'')}</span></b><span class="mut" style="font-size:13px">${esc(a.motivo||'')}</span></div>`).join('')}</section>`:''}
  </div></div>`;
};
R.m_after = ()=>{ const m=S.det; const b=m.status_base||m.status; S.modo=(['nova','encaminhada','andamento','respondida'].includes(b)&&(temR('ouvidoria')||temR('secretaria')))?'responder':'nota_interna'; S.fotos=[];
  if(m.lat && window.L){ const mp=L.map('minimap',{zoomControl:false,attributionControl:false,dragging:false,scrollWheelZoom:false}).setView([m.lat,m.lng],16); L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png').addTo(mp); L.marker([m.lat,m.lng],{icon:L.divIcon({className:'',html:`<div class="pin" style="background:${PIN[m.servico||m.categoria]||'#175E94'};width:22px;height:22px"></div>`,iconSize:[22,22]})}).addTo(mp); S.maps.push(mp); }
  const up=$('#fup'); if(up) up.onchange=async()=>{ for(const f of up.files){ try{ S.fotos.push(await compress(f)); }catch(e){ toast(e.message,true);} } $('#fprev').innerHTML=S.fotos.map((s,i)=>`<span style="position:relative"><img src="${src(s)}" alt="Foto anexada"><button class="ibtn" style="position:absolute;top:4px;right:4px;width:28px;height:28px;min-width:0;min-height:0;border-radius:50%" data-a="tira-foto" data-i="${i}" aria-label="Tirar foto">${ic('x',14)}</button></span>`).join(''); up.value=''; };
};
window.GJCRM={S,api,go,R,preview,refreshMeta,shell,topo,opt,ini,PERFIS,TIPOS,loading,sec,linha,sair,boot,PV,tmr,n1,selbar,curto,midia,temR,ACESSO};
})();

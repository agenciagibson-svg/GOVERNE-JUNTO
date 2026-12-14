(function(){
const {rpc,esc,ST,chip,SERV,servOf,sico,PIN,dt,dia,rel,prazo,toast,modal,lightbox,compress,csv} = GJ;
const {S,api,go,R,preview,refreshMeta,topo,opt,ini,PERFIS,TIPOS,sec,linha,sair,boot} = GJCRM;
const $ = s => document.querySelector(s);
const tem = p => { const pf=(S.verComo?[S.verComo]:S.me.perfis); return pf.includes('administrador')||pf.includes(p); };
const tile = () => L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png',{attribution:'© OpenStreetMap',maxZoom:19});
const pinIcon = (c,big) => L.divIcon({className:'',html:`<div class="pin" style="background:${c};${big?'width:24px;height:24px':''}"></div>`,iconSize:big?[24,24]:[16,16]});
const CENTRO=[-18.925,-48.275];
const dist=(a,b)=>{const R=6371000,t=x=>x*Math.PI/180;const dl=t(b.lat-a.lat),dn=t(b.lng-a.lng);const h=Math.sin(dl/2)**2+Math.cos(t(a.lat))*Math.cos(t(b.lat))*Math.sin(dn/2)**2;return 2*R*Math.asin(Math.sqrt(h));};
const ok = async (p,msg) => { try{ const r=await p; if(msg) toast(msg); return r; }catch(e){ toast(e.message,true); throw e; } };

// ===================== MAPA =====================
R.mapa = async()=>{
  S.mapaDados = await api('mapa',{dias:S.mapaDias||''});
  S.mapaServ = S.mapaServ || new Set(Object.keys(SERV));
  const abertas=S.mapaDados.filter(m=>['nova','encaminhada','andamento','sem_resposta'].includes(m.status));
  // agrupamentos: mesmo serviço a até 450 m
  const usados=new Set(), grupos=[];
  abertas.forEach(a=>{ if(usados.has(a.id)) return; const g=abertas.filter(b=>!usados.has(b.id)&&b.servico===a.servico&&dist(a,b)<450); if(g.length>=2){ g.forEach(x=>usados.add(x.id)); grupos.push(g);} });
  S.grupos=grupos;
  const cnt=k=>S.mapaDados.filter(m=>(m.servico||m.categoria)===k).length;
  return topo(`${S.mapaDados.length} registros com local`,'Mapa da cidade',`<div class="seg">${[['','Tudo'],['15','15 dias'],['30','30 dias']].map(([k,l])=>`<button class="${(S.mapaDias||'')===k?'on':''}" data-a="mapadias" data-k="${k}">${l}</button>`).join('')}</div>`)+
  `<div class="split"><aside class="card" style="flex:1 1 270px;padding:20px;display:flex;flex-direction:column;gap:12px;align-self:flex-start"><h2 style="font-size:18px">Serviços</h2>
  ${Object.entries(SERV).map(([k,v])=>`<label class="row" style="font-size:14px;cursor:pointer;gap:10px"><input type="checkbox" class="ck" data-a="mapaserv" data-k="${k}" ${S.mapaServ.has(k)?'checked':''}>${sico(k,28,15,8)}<span class="grow b" style="font-weight:600">${v[1]}</span><span class="mut" style="font-size:13px">${cnt(k)}</span></label>`).join('')}
  <div class="col" style="gap:8px;padding-top:8px;border-top:1px solid var(--ln)"><h2 style="font-size:18px">Concentrações</h2>${grupos.length?grupos.slice(0,4).map((g,i)=>`<div class="col" style="gap:8px;padding:12px;border-radius:14px;background:var(--papel)"><div class="row">${sico(g[0],34,18,10)}<div class="col grow" style="gap:0"><b style="font-size:14px">${g.length}× ${esc(SERV[g[0].servico]?SERV[g[0].servico][1]:'')}</b><span class="mut" style="font-size:12px">em menos de 450 m · abertas</span></div></div><div class="row"><button class="btn btn-sm btn-p grow" data-a="grupo-os" data-i="${i}">Agrupar em uma OS</button><button class="btn btn-sm btn-s" data-a="grupo-ver" data-i="${i}">Ver</button></div></div>`).join(''):'<span class="mut" style="font-size:13px">Nenhum agrupamento aberto agora.</span>'}</div></aside>
  <section style="flex:3 1 600px;min-width:0"><div id="mapa" class="map"></div></section></div>`;
};
R.mapa_after = ()=>{ const mp=L.map('mapa').setView(CENTRO,13); tile().addTo(mp); S.maps.push(mp); S.mapaObj=mp; S.mapaLayer=L.layerGroup().addTo(mp); desenhaMapa(); };
function desenhaMapa(){ S.mapaLayer.clearLayers(); S.mapaDados.filter(m=>S.mapaServ.has(m.servico||m.categoria)).forEach(m=>{
  L.marker([m.lat,m.lng],{icon:pinIcon(PIN[m.servico||m.categoria]||'#175E94',m.status==='sem_resposta')}).bindPopup(`<div style="font-family:Figtree;min-width:200px;display:flex;flex-direction:column;gap:6px"><b style="font-size:14px">${esc(m.titulo)}</b><span style="font-size:12px;color:#64666C">${m.protocolo} · ${esc(ST[m.status])} · ${m.apoios} apoios</span><a href="#/m/${m.id}" style="font-weight:700">Abrir</a></div>`).addTo(S.mapaLayer); }); }

// ===================== ORDENS DE SERVIÇO =====================
R.os = async()=>{
  const lst = await api('os_lista'); S.os=lst;
  const soCampo = S.me.perfis.length===1&&S.me.perfis[0]==='equipe_campo' || S.verComo==='equipe_campo';
  const col=(st,t)=>{ const it=lst.filter(o=>o.status===st); return `<div class="colk"><div class="row sb" style="padding:4px 6px"><b>${t}</b><span class="tag">${it.length}</span></div>${it.map(cardOS).join('')||'<span class="mut" style="font-size:13px;padding:6px">Nada aqui.</span>'}</div>`; };
  return topo(soCampo?`${esc(S.me.equipe||'Sua equipe')} · ${esc(S.me.nome)}`:`${lst.filter(o=>o.status!=='concluida').length} em aberto`,'Ordens de serviço',tem('ouvidoria')||tem('secretaria')?`<a class="btn btn-p" href="#/caixa">${ic('plus',18)}Nova a partir da caixa</a>`:'')+
  `<div class="kan">${col('agendada','Agendadas')}${col('execucao','Em execução')}${col('concluida','Concluídas')}</div>`;
};
function cardOS(o){ const m=o.manifestacoes; const feitos=(o.checklist||[]).filter(c=>c.ok).length;
  return `<div class="card oscard"><div class="row sb"><b style="font-size:13px" class="mut">${o.codigo}</b>${o.status==='concluida'?chip('respondida','Concluída'):o.status==='execucao'?chip('andamento','Em execução'):chip('nova','Agendada')}</div>
  ${m.slice(0,3).map(x=>`<a href="#/m/${x.id}" class="row" style="color:var(--gr)">${sico(x,36,18,10)}<span class="col grow" style="gap:1px"><b style="font-size:14px">${esc(x.titulo)}</b><span class="mut" style="font-size:12px">${esc(x.bairro||'')} · ${x.protocolo}</span></span></a>`).join('')}${m.length>3?`<span class="mut" style="font-size:12px">+${m.length-3} manifestações</span>`:''}
  <div class="row mut" style="font-size:12px;gap:6px">${ic('users',14)}${esc(o.equipe||'—')}<span class="grow"></span>${ic('calendar',14)}${dt(o.agendada_para)}</div>
  ${o.status!=='concluida'?`<div class="cl">${(o.checklist||[]).map((c,i)=>`<label><input type="checkbox" data-a="os-ck" data-id="${o.id}" data-i="${i}" ${c.ok?'checked':''}>${esc(c.t)}</label>`).join('')}</div>
  <div class="row" style="font-size:12px"><div class="hbar grow"><i style="width:${(o.checklist||[]).length?feitos/o.checklist.length*100:0}%;background:var(--vd)"></i></div><span class="b">${feitos}/${(o.checklist||[]).length}</span></div>
  <div class="row wrap" style="gap:8px">${o.status==='agendada'?`<button class="btn btn-sm btn-s grow" data-a="os-st" data-id="${o.id}" data-k="execucao">${ic('pin',15)}Cheguei no local</button>`:''}
  <label class="btn btn-sm btn-s">${ic('camera',15)}Foto<input type="file" accept="image/*" capture="environment" hidden data-a="os-foto" data-id="${o.id}"></label>
  <button class="btn btn-sm btn-v grow" data-a="os-fim" data-id="${o.id}">${ic('check',15)}Concluir e avisar</button></div>`:`<span class="note">${ic('check',14)}Concluída ${dt(o.concluida_em)}</span>`}</div>`; }
function modalOS(ids){
  const ms=(S.lista||[]).concat(S.det?[S.det]:[]).filter(m=>ids.includes(m.id));
  const sugest = ms[0] ? (S.meta.equipes.find(e=>e.secretaria_id===ms[0].secretaria_id)||{}).id : '';
  const amanha=new Date(Date.now()+86400000); amanha.setHours(8,0,0,0);
  modal(`<div class="row sb"><h2 style="font-size:24px">Nova ordem de serviço</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div>
  <p class="mut">${ids.length} manifestaç${ids.length>1?'ões':'ão'}: os cidadãos são avisados de que uma equipe vai ao local.</p>
  <label class="field">Equipe<select class="sel" id="oseq">${opt(S.meta.equipes,sugest)}</select></label>
  <label class="field">Agendada para<input class="inp" type="datetime-local" id="osdt" value="${new Date(amanha.getTime()-amanha.getTimezoneOffset()*60000).toISOString().slice(0,16)}"></label>
  <label class="field">Observação para a equipe<textarea class="ta" id="osob" rows="2" placeholder="Material, acesso, ponto de referência…"></textarea></label>
  <div class="row" style="justify-content:flex-end"><button class="btn btn-s" data-close>Cancelar</button><button class="btn btn-p" id="osok">${ic('checks',17)}Criar ordem</button></div>`,(el,close)=>{
    el.querySelector('#osok').onclick=async()=>{ await ok(api('os_criar',{manifestacao_ids:ids,equipe_id:+el.querySelector('#oseq').value,agendada_para:new Date(el.querySelector('#osdt').value).toISOString(),observacao:el.querySelector('#osob').value}),'Ordem de serviço criada'); close(); S.sel.clear(); await refreshMeta(); location.hash='#/os'; };
  });
}

// ===================== MODERAÇÃO =====================
R.moderacao = async()=>{
  const lst = await api('lista',{status:'moderacao'});
  return topo('Antes de ir para o órgão','Moderação',`<span class="tag">Regra: sem dados pessoais expostos, sem ofensas, sem duplicadas</span>`)+
  (lst.length?`<div class="grid3" style="grid-template-columns:repeat(auto-fill,minmax(340px,1fr))">${lst.map(m=>`<article class="card pad col" style="gap:12px" id="mod${m.id}"><div class="row">${sico(m,44,22,12)}<div class="col grow" style="gap:2px"><b>${esc(nomeServ(m))}</b><span class="mut" style="font-size:12px">${m.protocolo} · ${esc(m.cidadao||'')} · ${rel(m.criado_em)}</span></div>${chip('moderacao')}</div>
  <label class="field mut">Título<input class="inp" value="${esc(m.titulo)}" data-k="titulo"></label><p style="font-size:14px;line-height:1.5">${esc(m.descricao||'')}</p><div class="thumbs" data-fotos="${m.id}">${m.n_anexos?'<div class="skel" style="aspect-ratio:1"></div>':''}</div>
  <span class="mut" style="font-size:13px">${ic('pin',13)} ${esc(m.endereco||'')} · ${esc(m.bairro||'')}</span>
  <label class="field mut">Enviar para<select class="sel" data-k="secretaria_id">${opt(S.meta.secretarias,m.secretaria_id)}</select></label>
  <div class="row"><button class="btn btn-d" data-a="mod" data-id="${m.id}" data-ok="0">Não aprovar</button><button class="btn btn-p grow" data-a="mod" data-id="${m.id}" data-ok="1">${ic('check',17)}Aprovar e enviar</button></div></article>`).join('')}</div>`:`<div class="card empty">${ic('check',30)}<b>Nada para moderar</b><span>Quando um cidadão registrar, aparece aqui.</span></div>`);
};
R.moderacao_after = async()=>{ for(const el of document.querySelectorAll('[data-fotos]')){ if(!el.innerHTML) continue; const m=await api('detalhe',{id:+el.dataset.fotos}); el.innerHTML=m.anexos.map(a=>a.mime&&a.mime.startsWith('video')?`<video src="${a.dados}" data-a="zoom" muted></video>`:`<img src="${a.dados}" data-a="zoom" alt="">`).join(''); } };

// ===================== CIDADÃOS =====================
R.cidadaos = async()=>{
  const lst = await api('cidadaos',{busca:S.cbusca||''}); S.cids=lst;
  return topo(`${lst.length} cidadãos com conta no app`,'Cidadãos',`<label class="search" style="width:300px;max-width:100%">${ic('search',18)}<input id="cbusca" placeholder="Nome ou e-mail" value="${esc(S.cbusca||'')}" aria-label="Buscar"></label><button class="btn btn-s" data-a="csv-cid">${ic('download',17)}Exportar</button>`)+
  `<div class="card" style="overflow-x:auto"><table class="tbl"><thead><tr><th>Cidadão</th><th>Bairro</th><th>Manifestações</th><th>Abertas</th><th>Nota média</th><th>Apoios</th><th>Desde</th></tr></thead><tbody>${lst.map(c=>`<tr class="click" data-a="cid" data-id="${c.id}"><td><div class="row"><span class="av2" style="width:36px;height:36px;border-radius:50%;font-size:13px;background:var(--az1);color:var(--az7)">${ini(c.nome)}</span><div class="col" style="gap:0"><b>${esc(c.nome)}</b><span class="mut" style="font-size:12px">${esc(c.email)}</span></div></div></td><td>${esc(c.bairro||'—')}</td><td><b>${c.total}</b></td><td>${c.abertas}</td><td>${c.nota_media==null?'—':String(c.nota_media).replace('.',',')}</td><td>${c.apoios}</td><td class="mut">${dia(c.criado_em)}</td></tr>`).join('')}</tbody></table></div>`;
};
R.cidadaos_after=()=>{ const b=$('#cbusca'); let t; b.oninput=()=>{clearTimeout(t);t=setTimeout(()=>{S.cbusca=b.value;go().then(()=>{const x=$('#cbusca');x.focus();x.setSelectionRange(x.value.length,x.value.length)})},400)}; };

// ===================== COMUNICADOS =====================
R.comunicados = async()=>{
  const lst = await api('comunicados');
  return topo('Avisos no app do cidadão','Comunicados')+`<div class="split"><section class="card pad col l" style="gap:14px;flex:1 1 380px"><h2>Novo comunicado</h2>
  <label class="field">Título<input class="inp" id="cot" placeholder="Ex.: Mutirão de limpeza no sábado"></label><label class="field">Mensagem<textarea class="ta" id="cox" rows="4" placeholder="Texto curto e claro. Sem promessa de prazo."></textarea></label>
  <div style="display:grid;grid-template-columns:1fr 1fr;gap:10px"><label class="field">Para quem<select class="sel" id="cob">${opt(S.meta.bairros,'','nome','id','Toda a cidade')}</select></label><label class="field">Canal<select class="sel" id="coc"><option value="push">Aviso no app</option><option value="whatsapp">WhatsApp (simulado)</option><option value="email">E-mail (simulado)</option></select></label></div>
  <button class="btn btn-p" data-a="comunicar">${ic('send',17)}Enviar comunicado</button></section>
  <section class="card pad col r" style="gap:4px;flex:2 1 480px;position:static"><h2 style="padding-bottom:8px">Enviados</h2>${lst.map(c=>`<div class="kv" style="flex-direction:column;gap:4px;align-items:stretch"><div class="row sb"><b>${esc(c.titulo)}</b><span class="mut" style="font-size:12px">${dt(c.enviado_em)}</span></div><span style="font-size:14px;line-height:1.5">${esc(c.texto)}</span><span class="row wrap" style="gap:6px"><span class="tag">${esc(c.bairro||'Toda a cidade')}</span><span class="tag">${esc(c.canal)}</span><span class="tag">${c.alcance} pessoas</span><span class="tag">${esc(c.autor||'')}</span></span></div>`).join('')||'<span class="mut">Nenhum ainda.</span>'}</section></div>`;
};

// ===================== INDICADORES =====================
R.indicadores = async()=>{
  const d = await api('resumo'); S.ind=d; const tot=Object.values(d.por_status||{}).reduce((a,b)=>a+b,0);
  const resp=(d.por_status.respondida||0)+(d.por_status.avaliada||0); const mxn=Math.max(1,...d.notas.map(x=>x.n));
  const sv=d.por_servico, mxs=Math.max(1,...sv.map(x=>x.n));
  return topo('Para a gestão e para a prestação de contas','Indicadores',`<button class="btn btn-s" data-a="csv-ind">${ic('download',17)}Exportar CSV</button><button class="btn btn-s" onclick="window.print()">${ic('file',17)}Imprimir</button>`)+
  `<div class="kpis">${[['Total registrado',tot],['Taxa de resposta',tot?Math.round(resp/tot*100)+'%':'—'],['Nota média',d.nota_media==null?'—':String(d.nota_media).replace('.',',')],['Tempo médio de resposta',d.tempo_medio_h==null?'—':Math.round(d.tempo_medio_h/24*10)/10+' dias'],['Sem resposta no prazo',d.por_status.sem_resposta||0]].map(([l,n])=>`<div class="card kpi"><span class="lbl">${l}</span><span class="n">${String(n).replace('.',',')}</span></div>`).join('')}</div>
  <div class="grid3"><div class="card pad col" style="gap:12px"><h2>Situação</h2>${Object.entries(ST).map(([k,l])=>`<div class="row sb">${chip(k)}<b>${d.por_status[k]||0}</b></div>`).join('')}</div>
  <div class="card pad col" style="gap:12px"><h2>Notas dos cidadãos</h2><div style="display:flex;align-items:flex-end;gap:10px;height:180px">${d.notas.map(x=>`<div class="col" style="flex:1;gap:6px;align-items:center;justify-content:flex-end;height:100%"><b style="font-size:13px">${x.n}</b><div style="width:100%;height:${x.n/mxn*130}px;min-height:3px;border-radius:8px 8px 2px 2px;background:${x.nota>=4?'var(--vd)':x.nota>=3?'var(--am)':'var(--mg)'}"></div><span class="d" style="font-size:18px">${x.nota}</span></div>`).join('')}</div></div>
  <div class="card pad col" style="gap:10px"><h2>Por serviço</h2>${sv.map(x=>`<div class="row">${sico(x.servico,30,16,9)}<div class="grow col" style="gap:4px"><div class="row sb" style="font-size:13px"><b>${esc(SERV[x.servico]?SERV[x.servico][1]:x.servico)}</b><b>${x.n}</b></div><div class="hbar" style="height:6px"><i style="height:6px;width:${x.n/mxs*100}%;background:var(--az)"></i></div></div></div>`).join('')}</div></div>
  <div class="card" style="overflow-x:auto"><table class="tbl"><thead><tr><th>Secretaria</th><th>Total</th><th>Abertas</th><th>Nota média</th></tr></thead><tbody>${d.por_secretaria.map(s=>`<tr><td><b>${esc(s.secretaria)}</b></td><td>${s.n}</td><td>${s.abertas}</td><td>${s.nota==null?'—':String(s.nota).replace('.',',')}</td></tr>`).join('')}</tbody></table></div>`;
};

// ===================== GABINETE =====================
const cor = c => c||'#175E94';
R.vereadores = async()=>{
  const [lst,vis] = await Promise.all([api('vereadores'),api('visitas')]); S.vers=lst;
  return topo('Câmara Municipal · dados fictícios','Vereadores',`<button class="btn btn-p" data-a="ver-novo">${ic('plus',18)}Novo vereador</button>`)+
  `<div class="grid3" style="grid-template-columns:repeat(auto-fill,minmax(300px,1fr))">${lst.map(v=>`<article class="card vcard"><div class="row"><span class="av2" style="background:${cor(v.partido_cor)}">${ini(v.nome)}</span><div class="col grow" style="gap:2px"><b style="font-size:16px">${esc(v.nome)}</b><span class="mut" style="font-size:13px">${esc(v.cargo)} · <b style="color:${cor(v.partido_cor)}">${esc(v.partido||'')}</b></span></div><button class="ibtn" style="width:38px;height:38px" data-a="ver-edit" data-id="${v.id}" aria-label="Editar">${ic('pen',16)}</button></div>
  <div style="display:grid;grid-template-columns:repeat(3,1fr);gap:8px;text-align:center">${[['Apoios',v.apoios],['Assessores',v.assessores],['Eleitores',v.eleitores]].map(([l,n])=>`<div style="background:var(--papel);border-radius:12px;padding:10px 4px"><div class="d" style="font-size:24px">${n}</div><div class="mut" style="font-size:11px;font-weight:700">${l}</div></div>`).join('')}</div>
  <div class="col" style="gap:2px;font-size:13px"><span class="mut">${ic('pin',13)} Base: ${esc(v.bairro_base||'—')} · ${esc(v.gabinete||'')}</span><span class="mut">${ic('phone',13)} ${esc(v.telefone||'')} · ${esc(v.email||'')}</span></div>
  <div class="row"><a class="btn btn-sm btn-s grow" href="#/eleitores" data-a="ver-eleitores" data-id="${v.id}">Eleitores</a><button class="btn btn-sm btn-s grow" data-a="visita-nova" data-id="${v.id}">${ic('calendar',15)}Agendar visita</button></div></article>`).join('')}</div>
  <section class="card pad col" style="gap:8px"><div class="row sb"><h2>Agenda do gabinete</h2><span class="tag">${vis.filter(v=>v.status==='agendada').length} agendadas</span></div><div style="overflow-x:auto"><table class="tbl"><thead><tr><th>Data</th><th>Compromisso</th><th>Vereador</th><th>Assessor</th><th>Bairro</th><th>Situação</th></tr></thead><tbody>${vis.slice(0,14).map(v=>`<tr><td class="b">${dt(v.data)}</td><td>${esc(v.titulo)}</td><td>${esc(v.vereador)}</td><td class="mut">${esc(v.assessor||'—')}</td><td>${esc(v.bairro||'')}</td><td>${v.status==='realizada'?chip('respondida','Realizada'):chip('nova','Agendada')}</td></tr>`).join('')}</tbody></table></div></section>`;
};
function modalVer(v){ v=v||{};
  modal(`<div class="row sb"><h2 style="font-size:24px">${v.id?'Editar':'Novo'} vereador</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div>
  <label class="field">Nome<input class="inp" data-f="nome" value="${esc(v.nome||'')}"></label>
  <div style="display:grid;grid-template-columns:1fr 1fr;gap:10px"><label class="field">Partido<select class="sel" data-f="partido_id">${opt(S.meta.partidos,v.partido_id,'sigla','id','—')}</select></label><label class="field">Cargo<input class="inp" data-f="cargo" value="${esc(v.cargo||'Vereador(a)')}"></label>
  <label class="field">Bairro base<select class="sel" data-f="bairro_base_id">${opt(S.meta.bairros,v.bairro_base_id,'nome','id','—')}</select></label><label class="field">Gabinete<input class="inp" data-f="gabinete" value="${esc(v.gabinete||'')}"></label>
  <label class="field">Telefone<input class="inp" data-f="telefone" value="${esc(v.telefone||'')}"></label><label class="field">E-mail<input class="inp" data-f="email" value="${esc(v.email||'')}"></label></div>
  <label class="field">Mandato<input class="inp" data-f="mandato" value="${esc(v.mandato||'2025–2028')}"></label>
  <div class="row sb">${v.id?`<button class="btn btn-d" data-x="1">Desativar</button>`:'<span></span>'}<div class="row"><button class="btn btn-s" data-close>Cancelar</button><button class="btn btn-p" data-ok>Salvar</button></div></div>`,(el,close)=>{
    const get=()=>{const o={id:v.id||''};el.querySelectorAll('[data-f]').forEach(i=>o[i.dataset.f]=i.value);return o;};
    el.querySelector('[data-ok]').onclick=async()=>{ await ok(api('vereador_salvar',get()),'Vereador salvo'); close(); await refreshMeta(); go(); };
    const x=el.querySelector('[data-x]'); if(x) x.onclick=async()=>{ if(!confirm('Desativar este vereador?')) return; await ok(api('vereador_salvar',{id:v.id,excluir:true}),'Vereador desativado'); close(); go(); };
  }); }
R.assessores = async()=>{
  const lst = await api('assessores'); S.ass=lst;
  return topo(`${lst.length} assessores ativos`,'Assessores',`<button class="btn btn-p" data-a="ass-novo">${ic('plus',18)}Novo assessor</button>`)+
  `<div class="split"><section class="card l" style="overflow-x:auto;flex:3 1 560px"><table class="tbl"><thead><tr><th>Assessor</th><th>Vereador</th><th>Bairros</th><th>Visitas</th><th>Visto</th><th></th></tr></thead><tbody>${lst.map(a=>`<tr><td><div class="row"><span class="av2" style="width:36px;height:36px;border-radius:50%;font-size:13px;background:var(--vd1);color:var(--vd7)">${ini(a.nome)}</span><div class="col" style="gap:0"><b>${esc(a.nome)}</b><span class="mut" style="font-size:12px">${esc(a.telefone||'')}</span></div></div></td><td>${esc(a.vereador||'—')}</td><td><span class="row wrap" style="gap:4px">${(a.bairros||[]).map(b=>`<span class="tag">${esc(b)}</span>`).join('')}</span></td><td>${a.visitas}</td><td class="mut">${rel(a.visto_em)}</td><td><button class="ibtn" style="width:36px;height:36px" data-a="ass-edit" data-id="${a.id}" aria-label="Editar">${ic('pen',15)}</button></td></tr>`).join('')}</tbody></table></section>
  <section class="r" style="flex:2 1 360px"><div id="mapaass" class="map" style="height:520px"></div><p class="note" style="margin-top:8px">${ic('pin',13)}Última posição informada pelo app do assessor (simulada).</p></section></div>`;
};
R.assessores_after=()=>{ const mp=L.map('mapaass').setView(CENTRO,12); tile().addTo(mp); S.maps.push(mp); S.ass.filter(a=>a.lat).forEach(a=>L.marker([a.lat,a.lng],{icon:pinIcon('#2F6E2A')}).bindPopup(`<b>${esc(a.nome)}</b><br>${esc(a.vereador||'')}`).addTo(mp)); };
function modalAss(a){ a=a||{bairro_ids:[]};
  modal(`<div class="row sb"><h2 style="font-size:24px">${a.id?'Editar':'Novo'} assessor</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div>
  <label class="field">Nome<input class="inp" data-f="nome" value="${esc(a.nome||'')}"></label><label class="field">Vereador<select class="sel" data-f="vereador_id">${opt(S.meta.vereadores,a.vereador_id,'nome','id','—')}</select></label>
  <div style="display:grid;grid-template-columns:1fr 1fr;gap:10px"><label class="field">Telefone<input class="inp" data-f="telefone" value="${esc(a.telefone||'')}"></label><label class="field">E-mail<input class="inp" data-f="email" value="${esc(a.email||'')}"></label></div>
  <div class="field">Bairros que atende<div class="row wrap" style="gap:6px">${S.meta.bairros.map(b=>`<label class="tag" style="display:inline-flex;gap:6px;align-items:center;padding:6px 10px;cursor:pointer"><input type="checkbox" value="${b.id}" ${(a.bairro_ids||[]).includes(b.id)?'checked':''}>${esc(b.nome)}</label>`).join('')}</div></div>
  <div class="row sb">${a.id?`<button class="btn btn-d" data-x="1">Remover</button>`:'<span></span>'}<div class="row"><button class="btn btn-s" data-close>Cancelar</button><button class="btn btn-p" data-ok>Salvar</button></div></div>`,(el,close)=>{
    el.querySelector('[data-ok]').onclick=async()=>{ const o={id:a.id||'',bairro_ids:[...el.querySelectorAll('input[type=checkbox]:checked')].map(i=>i.value)}; el.querySelectorAll('[data-f]').forEach(i=>o[i.dataset.f]=i.value); await ok(api('assessor_salvar',o),'Assessor salvo'); close(); go(); };
    const x=el.querySelector('[data-x]'); if(x) x.onclick=async()=>{ if(!confirm('Remover este assessor?')) return; await ok(api('assessor_salvar',{id:a.id,excluir:true}),'Assessor removido'); close(); go(); };
  }); }
R.eleitores = async()=>{
  const f=S.ef||(S.ef={busca:'',grupo_id:'',vereador_id:''}); const lst=await api('eleitores',f); S.els=lst;
  return topo(`${lst.length} eleitores neste filtro`,'Eleitores',`<button class="btn btn-s" data-a="grupo-novo">${ic('users',17)}Novo grupo</button><button class="btn btn-s" data-a="csv-el">${ic('download',17)}Exportar</button><button class="btn btn-p" data-a="el-novo">${ic('plus',18)}Novo eleitor</button>`)+
  `<div class="row wrap" style="gap:8px"><label class="search" style="width:300px;max-width:100%">${ic('search',18)}<input id="ebusca" placeholder="Nome, e-mail ou telefone" value="${esc(f.busca)}" aria-label="Buscar"></label>
  <select class="sel" style="width:auto" data-a="efiltro" data-k="grupo_id" aria-label="Grupo">${opt(S.meta.grupos,f.grupo_id,'nome','id','Todos os grupos')}</select><select class="sel" style="width:auto" data-a="efiltro" data-k="vereador_id" aria-label="Vereador">${opt(S.meta.vereadores,f.vereador_id,'nome','id','Todos os vereadores')}</select></div>
  <div class="card" style="overflow-x:auto"><table class="tbl"><thead><tr><th>Eleitor</th><th>Telefone</th><th>Bairro</th><th>Grupo</th><th>Vereador</th><th>Observação</th></tr></thead><tbody>${lst.map(e=>`<tr class="click" data-a="el-edit" data-id="${e.id}"><td><b>${esc(e.nome)}</b><div class="mut" style="font-size:12px">${esc(e.email||'')}</div></td><td>${esc(e.telefone||'')}</td><td>${esc(e.bairro||'')}</td><td>${e.grupo?`<span class="tag">${esc(e.grupo)}</span>`:'—'}</td><td>${esc(e.vereador||'—')}</td><td class="mut" style="font-size:13px">${esc(e.observacao||'')}</td></tr>`).join('')}</tbody></table></div>`;
};
R.eleitores_after=()=>{ const b=$('#ebusca'); let t; b.oninput=()=>{clearTimeout(t);t=setTimeout(()=>{S.ef.busca=b.value;go().then(()=>{const x=$('#ebusca');x.focus();x.setSelectionRange(x.value.length,x.value.length)})},400)}; };
function modalEl(e){ e=e||{};
  modal(`<div class="row sb"><h2 style="font-size:24px">${e.id?'Editar':'Novo'} eleitor</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div>
  <label class="field">Nome<input class="inp" data-f="nome" value="${esc(e.nome||'')}"></label>
  <div style="display:grid;grid-template-columns:1fr 1fr;gap:10px"><label class="field">Telefone<input class="inp" data-f="telefone" value="${esc(e.telefone||'')}"></label><label class="field">E-mail<input class="inp" data-f="email" value="${esc(e.email||'')}"></label>
  <label class="field">Nascimento<input class="inp" type="date" data-f="nascimento" value="${esc(e.nascimento||'')}"></label><label class="field">Sexo<select class="sel" data-f="sexo"><option value="">—</option><option ${e.sexo==='F'?'selected':''}>F</option><option ${e.sexo==='M'?'selected':''}>M</option></select></label>
  <label class="field">Bairro<select class="sel" data-f="bairro_id">${opt(S.meta.bairros,e.bairro_id,'nome','id','—')}</select></label><label class="field">Endereço<input class="inp" data-f="endereco" value="${esc(e.endereco||'')}"></label>
  <label class="field">Grupo<select class="sel" data-f="grupo_id">${opt(S.meta.grupos,e.grupo_id,'nome','id','—')}</select></label><label class="field">Vereador<select class="sel" data-f="vereador_id">${opt(S.meta.vereadores,e.vereador_id,'nome','id','—')}</select></label></div>
  <label class="field">Observação<textarea class="ta" rows="2" data-f="observacao">${esc(e.observacao||'')}</textarea></label>
  <div class="row sb">${e.id?`<button class="btn btn-d" data-x="1">Excluir</button>`:'<span></span>'}<div class="row"><button class="btn btn-s" data-close>Cancelar</button><button class="btn btn-p" data-ok>Salvar</button></div></div>`,(el,close)=>{
    el.querySelector('[data-ok]').onclick=async()=>{ const o={id:e.id||''}; el.querySelectorAll('[data-f]').forEach(i=>o[i.dataset.f]=i.value); await ok(api('eleitor_salvar',o),'Eleitor salvo'); close(); go(); };
    const x=el.querySelector('[data-x]'); if(x) x.onclick=async()=>{ if(!confirm('Excluir este eleitor?')) return; await ok(api('eleitor_salvar',{id:e.id,excluir:true}),'Eleitor excluído'); close(); go(); };
  }); }
R.ranking = async()=>{
  const lst = await api('ranking'); const top=lst.slice(0,3);
  const p=(v,i,h)=>v?`<div class="card p" style="${i===0?'background:var(--noite);color:#fff':''}"><span class="d" style="font-size:${i===0?44:32}px;color:${i===0?'var(--am)':'var(--mut)'}">${i+1}º</span><span class="av2" style="background:${cor(v.partido_cor)};width:${h}px;height:${h}px;border-radius:50%">${ini(v.nome)}</span><b style="font-size:17px">${esc(v.nome)}</b><span style="font-size:13px;opacity:.8">${esc(v.partido||'')} · ${esc(v.bairro_base||'')}</span><span class="d" style="font-size:30px">${String(v.pontos).replace('.',',')}</span><span style="font-size:12px;opacity:.75">pontos</span></div>`:'<div></div>';
  return topo('Quem mais acompanha as demandas da cidade','Ranking de vereadores',`<span class="tag">Pontos = apoios × 3 + resolvidas × 5 + visitas × 2 + nota média × 2 + eleitores × 0,2</span>`)+
  `<div class="pod">${p(top[1],1,64)}${p(top[0],0,84)}${p(top[2],2,64)}</div>
  <div class="card" style="overflow-x:auto"><table class="tbl"><thead><tr><th>#</th><th>Vereador</th><th>Apoios</th><th>Resolvidas</th><th>Nota média</th><th>Visitas</th><th>Eleitores</th><th>Assessores</th><th>Pontos</th></tr></thead><tbody>${lst.map((v,i)=>`<tr><td class="d" style="font-size:18px">${i+1}</td><td><div class="row"><span class="av2" style="background:${cor(v.partido_cor)};width:34px;height:34px;border-radius:50%;font-size:12px">${ini(v.nome)}</span><div class="col" style="gap:0"><b>${esc(v.nome)}</b><span class="mut" style="font-size:12px">${esc(v.partido||'')} · ${esc(v.cargo)}</span></div></div></td><td>${v.apoios}</td><td>${v.resolvidas}</td><td>${v.nota_media==null?'—':String(v.nota_media).replace('.',',')}</td><td>${v.visitas}</td><td>${v.eleitores}</td><td>${v.assessores}</td><td><b class="d" style="font-size:18px">${String(v.pontos).replace('.',',')}</b></td></tr>`).join('')}</tbody></table></div>
  <p class="note">${ic('alert',14)}Partidos e políticos fictícios, só para demonstração. O ranking mede acompanhamento das demandas registradas, não opinião política.</p>`;
};

// ===================== ADMINISTRAÇÃO =====================
R.secretarias = async()=>{
  await refreshMeta();
  return topo('Quem recebe cada serviço','Secretarias e equipes',`<button class="btn btn-s" data-a="eq-novo">${ic('users',17)}Nova equipe</button><button class="btn btn-p" data-a="sec-novo">${ic('plus',18)}Nova secretaria</button>`)+
  `<div class="grid3" style="grid-template-columns:repeat(auto-fill,minmax(320px,1fr))">${S.meta.secretarias.map(s=>`<article class="card pad col" style="gap:10px"><div class="row"><span class="av2" style="background:${s.cor||'#175E94'};width:44px;height:44px;font-size:13px">${esc(s.sigla||'')}</span><b class="grow" style="font-size:16px">${esc(s.nome)}</b><button class="ibtn" style="width:36px;height:36px" data-a="sec-edit" data-id="${s.id}" aria-label="Editar">${ic('pen',15)}</button></div>
  <span class="lbl">Serviços</span><div class="row wrap" style="gap:6px">${S.meta.servicos.filter(v=>v.secretaria_id===s.id).map(v=>`<span class="chip" style="background:${SERV[v.slug][2]};color:${SERV[v.slug][3]}">${ic(SERV[v.slug][0],13)}${esc(v.nome)}</span>`).join('')||'<span class="mut" style="font-size:13px">Recebe manifestações encaminhadas</span>'}</div>
  <span class="lbl">Equipes</span>${S.meta.equipes.filter(e=>e.secretaria_id===s.id).map(e=>`<div class="kv"><span>${esc(e.nome)}</span><span class="row" style="gap:6px"><span class="mut">${esc(e.lider||'')}</span><button class="btn btn-sm btn-g" data-a="eq-edit" data-id="${e.id}">Editar</button></span></div>`).join('')||'<span class="mut" style="font-size:13px">Sem equipe</span>'}</article>`).join('')}</div>`;
};
function modalSec(s,tipo){ s=s||{};
  modal(`<div class="row sb"><h2 style="font-size:24px">${tipo==='equipe'?(s.id?'Editar equipe':'Nova equipe'):(s.id?'Editar secretaria':'Nova secretaria')}</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div>
  <label class="field">Nome<input class="inp" data-f="nome" value="${esc(s.nome||'')}"></label>
  ${tipo==='equipe'?`<label class="field">Secretaria<select class="sel" data-f="secretaria_id">${opt(S.meta.secretarias,s.secretaria_id)}</select></label><label class="field">Líder<input class="inp" data-f="lider" value="${esc(s.lider||'')}"></label>`:
  `<div style="display:grid;grid-template-columns:1fr 1fr;gap:10px"><label class="field">Sigla<input class="inp" data-f="sigla" value="${esc(s.sigla||'')}"></label><label class="field">Cor<input class="inp" type="color" data-f="cor" value="${esc(s.cor||'#175E94')}" style="padding:4px"></label></div>`}
  <div class="row" style="justify-content:flex-end"><button class="btn btn-s" data-close>Cancelar</button><button class="btn btn-p" data-ok>Salvar</button></div>`,(el,close)=>{
    el.querySelector('[data-ok]').onclick=async()=>{ const o={id:s.id||'',tipo}; el.querySelectorAll('[data-f]').forEach(i=>o[i.dataset.f]=i.value); await ok(api('secretaria_salvar',o),'Salvo'); close(); go(); };
  }); }
R.usuarios = async()=>{
  const lst = await api('usuarios'); S.usrs=lst;
  return topo('Perfis de acesso do CRM','Usuários e perfis',`<button class="btn btn-p" data-a="usr-novo">${ic('plus',18)}Novo usuário</button>`)+
  `<div class="card pad row wrap" style="gap:10px;padding:16px">${Object.entries({administrador:'Tudo, inclusive gabinete e configurações',ouvidoria:'Caixa, respostas, cidadãos e comunicados',secretaria:'Só as manifestações da sua secretaria',equipe_campo:'Ordens de serviço da sua equipe',moderacao:'Aprova o que chega antes de ir ao órgão'}).map(([k,v])=>`<div class="col" style="gap:2px;flex:1 1 180px;padding:10px 12px;border-radius:12px;background:var(--papel)"><b style="font-size:14px">${PERFIS[k]}</b><span class="mut" style="font-size:12px">${v}</span></div>`).join('')}</div>
  <div class="card" style="overflow-x:auto"><table class="tbl"><thead><tr><th>Usuário</th><th>Perfis</th><th>Secretaria</th><th>Equipe</th><th>Último acesso</th><th></th></tr></thead><tbody>${lst.map(u=>`<tr><td><div class="row"><span class="av2" style="width:36px;height:36px;border-radius:50%;font-size:13px;background:var(--am);color:var(--gr)">${ini(u.nome)}</span><div class="col" style="gap:0"><b>${esc(u.nome)}</b><span class="mut" style="font-size:12px">${esc(u.email)}</span></div></div></td><td><span class="row wrap" style="gap:4px">${u.perfis.map(p=>`<span class="tag">${PERFIS[p]||p}</span>`).join('')}</span></td><td>${esc(u.secretaria||'—')}</td><td>${esc(u.equipe||'—')}</td><td class="mut">${u.ultimo_acesso?rel(u.ultimo_acesso):'nunca'}</td><td><button class="ibtn" style="width:36px;height:36px" data-a="usr-edit" data-id="${u.id}" aria-label="Editar">${ic('pen',15)}</button></td></tr>`).join('')}</tbody></table></div>`;
};
function modalUsr(u){ u=u||{perfis:[]};
  modal(`<div class="row sb"><h2 style="font-size:24px">${u.id?'Editar':'Novo'} usuário</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div>
  <div style="display:grid;grid-template-columns:1fr 1fr;gap:10px"><label class="field">Nome<input class="inp" data-f="nome" value="${esc(u.nome||'')}"></label><label class="field">E-mail<input class="inp" type="email" data-f="email" value="${esc(u.email||'')}"></label>
  <label class="field">Cargo<input class="inp" data-f="cargo" value="${esc(u.cargo||'')}"></label><label class="field">${u.id?'Nova senha (opcional)':'Senha'}<input class="inp" type="password" data-f="senha" autocomplete="new-password"></label>
  <label class="field">Secretaria<select class="sel" data-f="secretaria_id">${opt(S.meta.secretarias,u.secretaria_id,'nome','id','—')}</select></label><label class="field">Equipe<select class="sel" data-f="equipe_id">${opt(S.meta.equipes,u.equipe_id,'nome','id','—')}</select></label></div>
  <div class="field">Perfis<div class="row wrap" style="gap:6px">${Object.entries(PERFIS).map(([k,v])=>`<label class="tag" style="display:inline-flex;gap:6px;align-items:center;padding:8px 12px;cursor:pointer;font-size:13px"><input type="checkbox" value="${k}" ${u.perfis.includes(k)?'checked':''}>${v}</label>`).join('')}</div></div>
  <div class="row" style="justify-content:flex-end"><button class="btn btn-s" data-close>Cancelar</button><button class="btn btn-p" data-ok>Salvar</button></div>`,(el,close)=>{
    el.querySelector('[data-ok]').onclick=async()=>{ const o={id:u.id||'',perfis:[...el.querySelectorAll('input[type=checkbox]:checked')].map(i=>i.value)}; el.querySelectorAll('[data-f]').forEach(i=>o[i.dataset.f]=i.value); if(!o.perfis.length) return toast('Escolha pelo menos um perfil.',true); await ok(api('usuario_salvar',o),'Usuário salvo'); close(); await refreshMeta(); go(); };
  }); }
R.config = async()=>{
  await refreshMeta(); const c=S.meta.config;
  return topo('Regras do ambiente','Configurações')+`<div class="split"><section class="card pad col l" style="gap:16px;flex:1 1 380px"><h2>Atendimento</h2>
  <label class="field">Nome do órgão<input class="inp" id="cfnome" value="${esc(c.nome_orgao||'')}"></label>
  <label class="field">Prazo interno (dias)<input class="inp" id="cfprazo" type="number" min="1" max="60" value="${esc(c.prazo_interno_dias||5)}"><span class="note" style="font-weight:500">Só aparece no CRM. O app não promete prazo ao cidadão.</span></label>
  <label class="row sb" style="font-weight:700;font-size:14px;cursor:pointer">Aprovar automaticamente (pular moderação)<input type="checkbox" id="cfauto" class="ck" ${c.moderacao_automatica?'checked':''}></label>
  <button class="btn btn-p" data-a="cfg-salvar">Salvar</button></section>
  <section class="card pad col r" style="gap:10px;flex:2 1 460px;position:static"><div class="row sb"><h2>Respostas prontas</h2><button class="btn btn-sm btn-s" data-a="rp-nova">${ic('plus',15)}Nova</button></div>${S.meta.respostas_prontas.map(r=>`<div class="kv" style="align-items:flex-start"><div class="col grow" style="gap:2px"><b style="text-align:left">${esc(r.titulo)}</b><span class="mut" style="font-size:13px;line-height:1.45">${esc(r.texto)}</span></div><span class="row" style="gap:4px"><button class="btn btn-sm btn-g" data-a="rp-edit" data-id="${r.id}">Editar</button><button class="btn btn-sm btn-g" style="color:var(--mg)" data-a="rp-del" data-id="${r.id}">Excluir</button></span></div>`).join('')}</section></div>`;
};
function modalRP(r){ r=r||{}; modal(`<div class="row sb"><h2 style="font-size:24px">Resposta pronta</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div><label class="field">Título<input class="inp" data-f="titulo" value="${esc(r.titulo||'')}"></label><label class="field">Texto<textarea class="ta" rows="4" data-f="texto">${esc(r.texto||'')}</textarea></label><div class="row" style="justify-content:flex-end"><button class="btn btn-s" data-close>Cancelar</button><button class="btn btn-p" data-ok>Salvar</button></div>`,(el,close)=>{ el.querySelector('[data-ok]').onclick=async()=>{ const o={id:r.id||''}; el.querySelectorAll('[data-f]').forEach(i=>o[i.dataset.f]=i.value); await ok(api('resposta_pronta_salvar',o),'Salvo'); close(); await refreshMeta(); go(); }; }); }

// ===================== AÇÕES =====================
const A={
  menu:()=>$('#shell').classList.toggle('open'),
  sair:()=>sair(),
  recarregar:()=>go(),
  zoom:el=>lightbox(el.getAttribute('src')),
  prev:(el,e)=>{ if(e.target.closest('[data-a=ck]')) return; if(innerWidth<900){ location.hash='#/m/'+el.dataset.id; return; } preview(+el.dataset.id); },
  ck:(el,e)=>{ e.stopPropagation(); const id=+el.dataset.id; el.checked?S.sel.add(id):S.sel.delete(id); go(); },
  'limpa-sel':()=>{ S.sel.clear(); go(); },
  tab:el=>{ S.caixa.status=el.dataset.k; S.prev=null; go(); },
  filtro:(el,e)=>{ if(el.tagName==='A'){ e.preventDefault(); S.caixa={status:'',servico:'',bairro_id:'',secretaria_id:'',busca:''}; S.caixa[el.dataset.k]=el.dataset.v; location.hash='#/caixa'; go(); } },
  pronta:el=>{ const t=$('#resp'); if(t){ t.value=el.dataset.t; t.focus(); } },
  responder:async el=>{ const t=$('#resp').value.trim(); if(!t) return toast('Escreva a resposta antes de enviar.',true); await ok(api('responder',{id:+el.dataset.id,texto:t}),'Resposta enviada ao cidadão'); await refreshMeta(); go(); },
  modo:el=>{ document.querySelectorAll('[data-a=modo]').forEach(b=>b.classList.toggle('on',b===el)); S.modo=el.dataset.k; const L={responder:['Enviar resposta','A resposta oficial muda a situação para Respondida e o cidadão é avisado.'],mensagem:['Enviar mensagem','Mensagem pública ao cidadão, sem encerrar a manifestação.'],nota_interna:['Salvar nota interna','Só a equipe do CRM vê. O cidadão não recebe.']}[S.modo]; $('#modolbl').textContent=L[0]; $('#modohint').textContent=L[1]; $('#prontas').style.display=S.modo==='nota_interna'?'none':'flex'; },
  enviar:async el=>{ const t=$('#resp').value.trim(); if(!t&&!S.fotos.length) return toast('Escreva algo antes de enviar.',true);
    const acao=S.modo==='responder'?'responder':S.modo==='mensagem'?'mensagem':'nota_interna';
    if(acao==='responder'&&!t) return toast('Escreva a resposta antes de enviar.',true);
    el.disabled=true; await ok(api(acao,{id:+el.dataset.id,texto:t,fotos:S.fotos}),acao==='responder'?'Resposta enviada ao cidadão':acao==='mensagem'?'Mensagem enviada':'Nota interna salva').finally(()=>el.disabled=false); await refreshMeta(); go(); },
  'cancelar-m':async el=>{ const mot=prompt('Motivo do cancelamento (o cidadão vê):','Duplicada de outra manifestação'); if(mot==null) return; await ok(api('atualizar',{id:+el.dataset.id,status:'cancelada',motivo:mot}),'Manifestação cancelada'); go(); },
  'os-nova':()=>modalOS([...S.sel]),
  'os-uma':el=>modalOS([+el.dataset.id]),
  apoio:el=>modal(`<div class="row sb"><h2 style="font-size:24px">Apoio de vereador</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div><p class="mut">Registra que um vereador acompanha esta demanda. Conta no ranking.</p><label class="field">Vereador<select class="sel" id="apv">${opt(S.meta.vereadores,'')}</select></label><label class="field">Motivo<input class="inp" id="apm" placeholder="Ex.: moradores procuraram o gabinete"></label><div class="row" style="justify-content:flex-end"><button class="btn btn-s" data-close>Cancelar</button><button class="btn btn-p" id="apok">Registrar apoio</button></div>`,(m,close)=>{ m.querySelector('#apok').onclick=async()=>{ await ok(api('apoio_politico',{id:+el.dataset.id,vereador_id:+m.querySelector('#apv').value,motivo:m.querySelector('#apm').value}),'Apoio registrado'); close(); go(); }; }),
  mapadias:el=>{ S.mapaDias=el.dataset.k; go(); },
  'grupo-os':el=>{ const g=S.grupos[+el.dataset.i]; S.lista=g.map(x=>({...x,secretaria_id:(S.meta.servicos.find(s=>s.slug===x.servico)||{}).secretaria_id})); modalOS(g.map(x=>x.id)); },
  'grupo-ver':el=>{ const g=S.grupos[+el.dataset.i]; S.mapaObj.fitBounds(g.map(x=>[x.lat,x.lng]),{padding:[80,80],maxZoom:17}); },
  'os-st':async el=>{ await ok(api('os_atualizar',{id:+el.dataset.id,status:el.dataset.k}),'Cidadãos avisados: equipe no local'); go(); },
  'os-fim':el=>modal(`<div class="row sb"><h2 style="font-size:24px">Concluir e avisar o cidadão</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div><label class="field">Resposta ao cidadão<textarea class="ta" id="fimt" rows="3">A equipe esteve no local e concluiu o serviço. Seguem as fotos. Obrigado por participar.</textarea></label><label class="btn btn-s">${ic('camera',17)}Foto do serviço concluído<input type="file" accept="image/*" capture="environment" hidden id="fimf"></label><div class="thumbs" id="fimp"></div><div class="row" style="justify-content:flex-end"><button class="btn btn-s" data-close>Cancelar</button><button class="btn btn-v" id="fimok">${ic('check',17)}Concluir</button></div>`,(m,close)=>{ let fotos=[]; m.querySelector('#fimf').onchange=async e=>{ for(const f of e.target.files) fotos.push(await compress(f)); m.querySelector('#fimp').innerHTML=fotos.map(s=>`<img src="${s}" alt="">`).join(''); };
    m.querySelector('#fimok').onclick=async()=>{ await ok(api('os_atualizar',{id:+el.dataset.id,status:'concluida',responder:true,resposta:m.querySelector('#fimt').value,fotos}),'Serviço concluído e cidadãos avisados'); close(); await refreshMeta(); go(); }; }),
  'os-ck':async el=>{ const o=S.os.find(x=>x.id==el.dataset.id); o.checklist[+el.dataset.i].ok=el.checked; await ok(api('os_atualizar',{id:o.id,checklist:o.checklist})); },
  mod:async el=>{ const card=$('#mod'+el.dataset.id); const aprovar=el.dataset.ok==='1'; let motivo='';
    if(!aprovar){ motivo=prompt('Por que não aprovar? (o cidadão recebe este motivo)','Duplicada de outra manifestação'); if(motivo==null) return; }
    await ok(api('moderar',{id:+el.dataset.id,aprovar,motivo,titulo:card.querySelector('[data-k=titulo]').value,secretaria_id:card.querySelector('[data-k=secretaria_id]').value}),aprovar?'Aprovada e enviada ao órgão':'Não aprovada'); await refreshMeta(); go(); },
  cid:el=>{ const c=S.cids.find(x=>x.id===el.dataset.id); modal(`<div class="row sb"><h2 style="font-size:24px">${esc(c.nome)}</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div><div class="row wrap" style="gap:6px"><span class="tag">${esc(c.email)}</span><span class="tag">${esc(c.telefone||'sem telefone')}</span><span class="tag">${esc(c.bairro||'')}</span></div><div id="cidl"><div class="skel" style="height:120px"></div></div>`,async m=>{ const l=await api('lista',{cidadao_id:c.id}); m.querySelector('#cidl').innerHTML=l.length?l.map(x=>`<a href="#/m/${x.id}" data-close class="row" style="padding:10px 0;border-top:1px solid var(--ln);color:var(--gr)">${sico(x,36,18,10)}<span class="col grow" style="gap:1px"><b style="font-size:14px">${esc(x.titulo)}</b><span class="mut" style="font-size:12px">${x.protocolo} · ${dia(x.criado_em)}</span></span>${chip(x.status)}</a>`).join(''):'<p class="mut">Nenhuma manifestação visível para o seu perfil.</p>'; }); },
  comunicar:async()=>{ const t=$('#cot').value.trim(), x=$('#cox').value.trim(); if(!t||!x) return toast('Preencha título e mensagem.',true); await ok(api('comunicado_criar',{titulo:t,texto:x,bairro_id:$('#cob').value,canal:$('#coc').value}),'Comunicado enviado ao app'); go(); },
  'ver-novo':()=>modalVer(), 'ver-edit':el=>modalVer(S.vers.find(v=>v.id==el.dataset.id)),
  'ver-eleitores':(el,e)=>{ S.ef={busca:'',grupo_id:'',vereador_id:el.dataset.id}; },
  'visita-nova':el=>modal(`<div class="row sb"><h2 style="font-size:24px">Agendar visita</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div><label class="field">Compromisso<input class="inp" id="vt" placeholder="Ex.: Reunião com moradores"></label><div style="display:grid;grid-template-columns:1fr 1fr;gap:10px"><label class="field">Data<input class="inp" type="datetime-local" id="vd"></label><label class="field">Bairro<select class="sel" id="vb">${opt(S.meta.bairros,'')}</select></label></div><div class="row" style="justify-content:flex-end"><button class="btn btn-s" data-close>Cancelar</button><button class="btn btn-p" id="vok">Agendar</button></div>`,(m,close)=>{ m.querySelector('#vok').onclick=async()=>{ const d=m.querySelector('#vd').value; await ok(api('visita_salvar',{vereador_id:+el.dataset.id,titulo:m.querySelector('#vt').value||'Visita',bairro_id:m.querySelector('#vb').value,data:d?new Date(d).toISOString():null}),'Visita agendada'); close(); go(); }; }),
  'ass-novo':()=>modalAss(), 'ass-edit':el=>modalAss(S.ass.find(a=>a.id==el.dataset.id)),
  'el-novo':()=>modalEl(), 'el-edit':el=>modalEl(S.els.find(a=>a.id==el.dataset.id)),
  'grupo-novo':()=>modal(`<div class="row sb"><h2 style="font-size:24px">Novo grupo de eleitores</h2><button class="ibtn" data-close aria-label="Fechar">${ic('x',18)}</button></div><label class="field">Nome<input class="inp" id="gn"></label><label class="field">Vereador<select class="sel" id="gv">${opt(S.meta.vereadores,'','nome','id','—')}</select></label><div class="row" style="justify-content:flex-end"><button class="btn btn-s" data-close>Cancelar</button><button class="btn btn-p" id="gok">Criar</button></div>`,(m,close)=>{ m.querySelector('#gok').onclick=async()=>{ await ok(api('grupo_salvar',{nome:m.querySelector('#gn').value,vereador_id:m.querySelector('#gv').value}),'Grupo criado'); close(); await refreshMeta(); go(); }; }),
  'sec-novo':()=>modalSec(null,'secretaria'), 'sec-edit':el=>modalSec(S.meta.secretarias.find(s=>s.id==el.dataset.id),'secretaria'),
  'eq-novo':()=>modalSec(null,'equipe'), 'eq-edit':el=>modalSec(S.meta.equipes.find(s=>s.id==el.dataset.id),'equipe'),
  'usr-novo':()=>modalUsr(), 'usr-edit':el=>modalUsr(S.usrs.find(u=>u.id===el.dataset.id)),
  'cfg-salvar':async()=>{ await ok(api('config_salvar',{nome_orgao:$('#cfnome').value,prazo_interno_dias:+$('#cfprazo').value||5,moderacao_automatica:$('#cfauto').checked}),'Configurações salvas'); await refreshMeta(); go(); },
  'rp-nova':()=>modalRP(), 'rp-edit':el=>modalRP(S.meta.respostas_prontas.find(r=>r.id==el.dataset.id)),
  'rp-del':async el=>{ if(!confirm('Excluir esta resposta pronta?')) return; await ok(api('resposta_pronta_salvar',{id:el.dataset.id,excluir:true}),'Excluída'); await refreshMeta(); go(); },
  'csv-caixa':()=>csv('manifestacoes.csv',(S.lista||[]).map(m=>({protocolo:m.protocolo,titulo:m.titulo,servico:nomeServ(m),situacao:ST[m.status],bairro:m.bairro,endereco:m.endereco,secretaria:m.secretaria,apoios:m.apoios,nota:m.nota,aberta_em:dt(m.criado_em)}))),
  'csv-cid':()=>csv('cidadaos.csv',S.cids.map(c=>({nome:c.nome,email:c.email,telefone:c.telefone,bairro:c.bairro,manifestacoes:c.total,abertas:c.abertas,nota_media:c.nota_media}))),
  'csv-el':()=>csv('eleitores.csv',S.els.map(e=>({nome:e.nome,email:e.email,telefone:e.telefone,bairro:e.bairro,grupo:e.grupo,vereador:e.vereador}))),
  'csv-ind':()=>csv('indicadores.csv',S.ind.por_secretaria.map(s=>({secretaria:s.secretaria,total:s.n,abertas:s.abertas,nota_media:s.nota}))),
};
function nomeServ(m){ return servOf(m)[1]; }
document.addEventListener('click',e=>{ const el=e.target.closest('[data-a]'); if(!el||el.tagName==='SELECT'||(el.tagName==='INPUT'&&el.type!=='checkbox')) return; const f=A[el.dataset.a]; if(f){ if(el.tagName!=='A'&&el.tagName!=='INPUT'&&el.tagName!=='LABEL') e.preventDefault(); f(el,e); } });
document.addEventListener('keydown',e=>{ if(e.key==='Enter'&&e.target.matches('.mrow')) A.prev(e.target,e); });
document.addEventListener('change',async e=>{ const el=e.target; const a=el.dataset.a;
  if(a==='filtro'){ S.caixa[el.dataset.k]=el.value; S.prev=null; go(); }
  else if(a==='efiltro'){ S.ef[el.dataset.k]=el.value; go(); }
  else if(a==='vercomo'){ S.verComo=el.value; go(); }
  else if(a==='mapaserv'){ el.checked?S.mapaServ.add(el.dataset.k):S.mapaServ.delete(el.dataset.k); desenhaMapa(); }
  else if(a==='upd'){ const d={id:+el.dataset.id}; d[el.dataset.k]=el.dataset.k==='prazo_interno'?new Date(el.value).toISOString():el.value; await ok(api('atualizar',d),'Atualizado'); if(el.dataset.k==='secretaria_id'){ await refreshMeta(); } if(location.hash.startsWith('#/m/')) go(); }
  else if(a==='os-foto'){ const fotos=[]; for(const f of el.files) fotos.push(await compress(f)); await ok(api('os_atualizar',{id:+el.dataset.id,fotos}),'Foto anexada às manifestações'); }
});
boot();
})();

window.GJ = (function(){
  const URL_='https://auhpiwpxidsdawylwtaz.supabase.co/rest/v1/rpc/';
  const KEY='eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImF1aHBpd3B4aWRzZGF3eWx3dGF6Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3OTYyOTgzNTcsImV4cCI6MjExMTg3NDM1N30.-YLSKiqZgsoB2k-1vYQNzjg-Kyf5hVO9sVNl2sNVdv0';
  const MSG={LOGIN_INVALIDO:'E-mail ou senha incorretos.',SEM_ACESSO_CRM:'Esta conta não tem acesso ao CRM.',SESSAO_INVALIDA:'Sua sessão terminou. Entre de novo.',EMAIL_EXISTE:'Já existe uma conta com este e-mail.',
    SENHA_CURTA:'A senha precisa ter pelo menos 4 caracteres.',SEM_PERFIL:'Seu perfil não permite esta ação.',NAO_ENCONTRADA:'Manifestação não encontrada.',RESPOSTA_VAZIA:'Escreva a resposta antes de enviar.',
    ARQUIVO_GRANDE:'Arquivo grande demais.',ACAO_INVALIDA:'Esta ação não existe.',
    DADO_INVALIDO:'Confira os dados e tente de novo.',JA_EXISTE:'Já existe um registro com estes dados.',TRANSICAO_INVALIDA:'Esta manifestação já foi encerrada.',NAO_PODE_RESPONDER:'Esta manifestação não pode mais receber resposta.',
    NAO_PODE_ABRIR_OS:'Só dá para abrir ordem de serviço para manifestações em aberto.',OS_JA_CONCLUIDA:'Esta ordem de serviço já foi concluída.',ARQUIVO_INVALIDO:'Envie só foto ou vídeo.',MUITOS_ARQUIVOS:'São arquivos demais de uma vez. Envie menos.',
    NOTA_INVALIDA:'A nota vai de 0 a 5.',SERVICO_INVALIDO:'Este serviço não existe.',SERVICO_OBRIGATORIO:'Escolha o serviço.',BAIRRO_INVALIDO:'Escolha um bairro da lista.',TEXTO_LONGO:'O texto ficou longo demais. Encurte e tente de novo.',
    NOME_INVALIDO:'Confira o nome.',EMAIL_INVALIDO:'Confira o e-mail.',NAO_PODE_AVALIAR:'Esta manifestação ainda não pode ser avaliada.',NAO_PODE_CANCELAR:'Esta manifestação não pode mais ser cancelada.',JA_MODERADA:'Já foi moderada por outra pessoa.'};
  // Demonstração do site: nenhuma chamada sai daqui. Os dados fictícios vêm de mock.json, com as datas trazidas para hoje.
  const DADOS = fetch('/demo-crm/mock.json').then(r=>r.json()).then(M=>{ const d=Date.now()-new Date(M.gerado).getTime();
    const mv=o=>{ if(Array.isArray(o)) return o.map(mv); if(o&&typeof o==='object'){ const r={}; for(const k in o) r[k]=mv(o[k]); return r; }
      if(typeof o==='string'&&/^\d{4}-\d{2}-\d{2}T/.test(o)) return new Date(new Date(o).getTime()+d).toISOString(); return o; }; return mv(M); });
  const espera = ms => new Promise(r=>setTimeout(r,ms));
  async function rpc(fn, body){
    const M = await DADOS; await espera(120); const a=body&&body.p_acao, d=(body&&body.d)||{};
    if(fn!=='gj_crm') return {};
    if(a==='meta') return M.meta;
    if(a==='resumo') return M.resumo;
    if(a==='novidades') return Object.assign({},M.novidades,{agora:new Date().toISOString()});
    if(a==='lista'){ const st=d.status; return (!st||st==='abertas')?M.lista:M.lista.filter(m=>m.status===st); }
    if(a==='detalhe'){ if(+d.id===M.detalhe.id) return M.detalhe; const b=M.lista.concat(M.resumo.fila).find(m=>m.id===+d.id)||M.lista[1];
      return Object.assign({},b,{anexos:[],proximas:0,apoios_politicos:[],cidadao_info:{nome:b.cidadao,desde:b.criado_em,total:1,resolvidas:0,nota_media:null},eventos:[{id:1,tipo:'criada',autor:b.cidadao,texto:'Registrada pelo app',interno:false,criado_em:b.criado_em,autor_admin:false}]}); }
    if(a==='responder') return {ok:true};
    return Array.isArray(M[a])?M[a]:{ok:true};
  }
  const esc = s => String(s==null?'':s).replace(/[&<>"']/g, c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
  const ST = {moderacao:'Em moderação',nova:'Nova',encaminhada:'Encaminhada',andamento:'Em andamento',respondida:'Respondida',avaliada:'Avaliada',sem_resposta:'Sem resposta',cancelada:'Cancelada'};
  // só aceita foto ou vídeo em data URL; qualquer outro valor vira vazio (nunca entra em src="")
  const src = s => /^data:(image\/(jpeg|png|webp|gif)|video\/(mp4|webm|quicktime));base64,[A-Za-z0-9+\/=]+$/.test(s||'') ? s : '';
  const chip = (s,l) => `<span class="chip s-${String(s||'').replace(/[^a-z_]/g,'')}"><i></i>${esc(l||ST[s]||s)}</span>`;
  const SERV = {poda_arvore:['arvore','Poda de árvore','#E4F2E1','#2F6E2A'],maus_tratos:['pata','Maus-tratos a animais','#F8DFE9','#AF1555'],bueiro:['bueiro','Bueiro entupido','#E3EEF7','#124A75'],
    capina:['capina','Capina de terreno','#E4F2E1','#2F6E2A'],pragas:['praga','Pragas e insetos','#FBF0D5','#855C00'],mato_canteiro:['rotatoria','Mato em canteiro e rotatória','#E4F2E1','#2F6E2A'],
    lixo:['lixo','Lixo na via','#F8DFE9','#AF1555'],buraco:['buraco','Buraco na rua','#E3EEF7','#124A75'],personalizada:['pen','Reclamação personalizada','#FBF0D5','#855C00'],outro_governo:['landmark','Outro governo','#E3EEF7','#124A75']};
  const servOf = m => SERV[m.servico] || SERV[m.categoria] || SERV.personalizada;
  const sico = (m,s=40,i=20,r=12) => { const v = typeof m==='string' ? (SERV[m]||SERV.personalizada) : servOf(m); return `<span class="sico" style="width:${s}px;height:${s}px;border-radius:${r}px;background:${v[2]};color:${v[3]}">${ic(v[0],i)}</span>`; };
  const PIN = {buraco:'#124A75',bueiro:'#124A75',lixo:'#AF1555',maus_tratos:'#AF1555',poda_arvore:'#2F6E2A',capina:'#2F6E2A',mato_canteiro:'#2F6E2A',pragas:'#855C00',personalizada:'#855C00',outro_governo:'#0E2A47'};
  const dt = (s,o) => s ? new Date(s).toLocaleString('pt-BR',o||{day:'2-digit',month:'short',hour:'2-digit',minute:'2-digit'}).replace('.','') : '';
  // data sem hora ("2026-12-14") é lida ao meio-dia local, para não cair no dia anterior no fuso do Brasil
  const dia = s => s ? new Date(/^\d{4}-\d{2}-\d{2}$/.test(s)?s+'T12:00:00':s).toLocaleDateString('pt-BR',{day:'2-digit',month:'short'}).replace('.','') : '';
  function rel(s){ if(!s) return ''; const d=(Date.now()-new Date(s))/1000; if(d<60) return 'agora'; if(d<3600) return Math.floor(d/60)+' min'; if(d<86400) return Math.floor(d/3600)+' h'; if(d<172800) return 'ontem'; return dia(s); }
  function prazo(s){ if(!s) return ['—','var(--mut)']; const h=(new Date(s)-Date.now())/3600000; if(h<0) return ['passou '+Math.max(1,Math.round(-h/24))+' dia'+(Math.round(-h/24)>1?'s':''),'var(--mg)']; if(h<24) return ['vence hoje','var(--mg)']; if(h<48) return ['vence amanhã','var(--am8)']; return ['em '+Math.round(h/24)+' dias','var(--mut)']; }
  function toast(msg, err){ let b=document.querySelector('.toastbox'); if(!b){b=document.createElement('div');b.className='toastbox';b.setAttribute('role','status');document.body.appendChild(b);} const t=document.createElement('div'); t.className='toast'+(err?' err':''); t.innerHTML=(err?ic('alert',18):ic('check',18))+'<span>'+esc(msg)+'</span>'; b.appendChild(t); setTimeout(()=>t.remove(),4200); }
  function modal(html, onMount){ const bg=document.createElement('div'); bg.className='modal-bg'; bg.innerHTML=`<div class="modal" role="dialog" aria-modal="true">${html}</div>`; document.body.appendChild(bg);
    const close=()=>bg.remove(); bg.addEventListener('click',e=>{ if(e.target===bg||e.target.closest('[data-close]')) close(); }); document.addEventListener('keydown',function k(e){ if(e.key==='Escape'){close();document.removeEventListener('keydown',k);} });
    onMount && onMount(bg.querySelector('.modal'), close); const f=bg.querySelector('input,select,textarea'); f&&f.focus(); return close; }
  function lightbox(u){ u=src(u); if(!u) return; const d=document.createElement('div'); d.className='lightbox'; let m;
    if(u.startsWith('data:video')){ m=document.createElement('video'); m.controls=true; m.autoplay=true; m.style.maxWidth='100%'; m.style.maxHeight='90vh'; } else { m=document.createElement('img'); m.alt='Foto ampliada'; }
    m.src=u; d.appendChild(m); d.onclick=()=>d.remove(); document.body.appendChild(d); }
  function compress(file, max=1280, q=0.72){ return new Promise((ok,ko)=>{
    if(file.type.startsWith('video/')){ if(file.size>650000) return ko(new Error('Vídeo grande demais para o teste (máx. ~0,6 MB). Envie uma foto ou um vídeo curto.')); const fr=new FileReader(); fr.onload=()=>ok(fr.result); fr.readAsDataURL(file); return; }
    const img=new Image(); const u=URL.createObjectURL(file); img.onload=()=>{ let w=img.width,h=img.height; const s=Math.min(1,max/Math.max(w,h)); w=Math.round(w*s); h=Math.round(h*s); const c=document.createElement('canvas'); c.width=w; c.height=h; c.getContext('2d').drawImage(img,0,0,w,h); URL.revokeObjectURL(u); ok(c.toDataURL('image/jpeg',q)); }; img.onerror=()=>ko(new Error('Não deu para ler a imagem.')); img.src=u; }); }
  function csv(name, rows){ if(!rows.length) return; const k=Object.keys(rows[0]); const s=[k.join(';')].concat(rows.map(r=>k.map(x=>{ let v=String(r[x]==null?'':r[x]); if(/^[=+\-@]/.test(v)) v="'"+v; return '"'+v.replace(/"/g,'""')+'"'; }).join(';'))).join('\n'); const a=document.createElement('a'); a.href=URL.createObjectURL(new Blob(['﻿'+s],{type:'text/csv'})); a.download=name; a.click(); }
  return {rpc,esc,src,ST,chip,SERV,servOf,sico,PIN,dt,dia,rel,prazo,toast,modal,lightbox,compress,csv};
})();

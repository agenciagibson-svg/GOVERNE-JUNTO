// Passeio automático pelo CRM de demonstração (site oficial). Toques, rolagem e digitação simulados; nada sai daqui.
(function(){
  const D=document; let ativo=false, acordar=null, rodando=false;
  const dorme=ms=>new Promise(r=>setTimeout(r,ms));
  const espera=()=>ativo?Promise.resolve():new Promise(r=>{acordar=r});
  async function pausa(ms){ for(let t=0;t<ms;t+=100){ await espera(); await dorme(100); } }
  const ease=t=>t<.5?4*t*t*t:1-Math.pow(-2*t+2,3)/2;
  async function rola(y,ms){ await espera(); const max=D.documentElement.scrollHeight-innerHeight, y0=scrollY, dy=Math.max(0,Math.min(y,max))-y0, t0=performance.now();
    if(Math.abs(dy)<2) return; await new Promise(res=>{ (function f(now){ const k=Math.min(1,(now-t0)/ms); scrollTo(0,y0+dy*ease(k)); k<1?requestAnimationFrame(f):res(); })(t0); }); }
  async function aparece(sel,ms=6000){ for(let t=0;t<ms;t+=100){ const e=D.querySelector(sel); if(e) return e; await dorme(100); } return null; }
  const topo=el=>el.getBoundingClientRect().top+scrollY;
  const dedo=D.createElement('div'); dedo.className='gj-dedo'; let px=innerWidth*.62, py=innerHeight*.7; dedo.style.transform=`translate(${px}px,${py}px)`;
  function mostra(){ if(!dedo.isConnected) D.body.appendChild(dedo); dedo.classList.add('on'); }
  async function toca(el,ox=.5,oy=.5){ if(!el) return; await espera();
    const r0=el.getBoundingClientRect(); if(r0.top<80||r0.bottom>innerHeight-60){ await rola(topo(el)-innerHeight*.4,900); }
    const r=el.getBoundingClientRect(); px=r.left+r.width*ox; py=r.top+r.height*oy; mostra(); await dorme(60);
    dedo.style.transform=`translate(${px}px,${py}px)`; await pausa(850);
    dedo.classList.add('toca'); const o=D.createElement('div'); o.className='gj-onda'; o.style.left=px+'px'; o.style.top=py+'px'; D.body.appendChild(o); setTimeout(()=>o.remove(),700);
    await dorme(170); dedo.classList.remove('toca'); el.click(); await pausa(260); }
  const some=()=>dedo.classList.remove('on');
  async function digita(el,txt){ el.value=''; for(const c of txt){ await espera(); el.value+=c; el.scrollTop=el.scrollHeight; await dorme(c===' '?24:15); } }
  async function ciclo(){
    if(location.hash!=='#/visao'){ location.hash='#/visao'; } await aparece('.kpis'); scrollTo(0,0); some();
    await pausa(1500); await rola(520,2300); await pausa(1300); await rola(D.documentElement.scrollHeight,2300); await pausa(1200); await rola(0,1500); await pausa(300);
    await toca(D.querySelector('.side a[href="#/caixa"]'),.45,.5); some();
    const lin=await aparece('.mrow[data-id="21"]'); await pausa(1100); await rola(240,1500); await pausa(600); await rola(0,1100);
    await toca(D.querySelector('.mrow[data-id="21"] .mn'),.35,.5); some();
    await aparece('[data-a="pronta"]'); scrollTo(0,0); await pausa(1300);
    const tl=[...D.querySelectorAll('h2')].find(h=>/Linha do tempo/.test(h.textContent)); if(tl){ await rola(topo(tl)-90,2000); await pausa(1300); }
    const pr=D.querySelectorAll('[data-a="pronta"]'); const alvo=pr[1]||pr[0]; await rola(topo(alvo)-innerHeight*.28,1500); await pausa(500);
    await toca(alvo); const ta=D.querySelector('#resp'); if(ta){ const txt=ta.value||'A equipe esteve no local e concluiu o serviço. Seguem as fotos. Obrigado por participar.'; await digita(ta,txt); }
    await pausa(700); await toca(D.querySelector('[data-a="enviar"],[data-a="responder"]'),.5,.5); some(); await pausa(2600);
    await rola(0,1200); await toca(D.querySelector('.side a[href="#/visao"]'),.45,.5); some(); await pausa(600);
  }
  async function roda(){ if(rodando) return; rodando=true; while(true){ try{ await ciclo(); }catch(e){ await dorme(1000); } } }
  addEventListener('message',e=>{ if(e.origin!==location.origin||!e.data||e.data.gj!=='tour') return; ativo=!!e.data.play; if(ativo){ if(acordar){acordar();acordar=null;} roda(); } });
  window.GJTour={play(){ ativo=true; if(acordar){acordar();acordar=null;} roda(); }, pause(){ ativo=false; }};
})();

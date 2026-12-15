// Governe Junto · interações do site e do Portal
(function(){
  var $=function(s,c){return (c||document).querySelector(s)},$$=function(s,c){return [].slice.call((c||document).querySelectorAll(s))};
  var SB='https://auhpiwpxidsdawylwtaz.supabase.co/rest/v1/rpc/',KEY='eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImF1aHBpd3B4aWRzZGF3eWx3dGF6Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3OTYyOTgzNTcsImV4cCI6MjExMTg3NDM1N30.-YLSKiqZgsoB2k-1vYQNzjg-Kyf5hVO9sVNl2sNVdv0';
  function rpc(fn,body){return fetch(SB+fn,{method:'POST',headers:{apikey:KEY,Authorization:'Bearer '+KEY,'Content-Type':'application/json'},body:JSON.stringify(body||{})}).then(function(r){return r.json().then(function(j){if(!r.ok){var e=new Error(j&&j.message||'ERRO');throw e}return j})})}
  window.GJS={rpc:rpc};
  var esc=function(s){return String(s==null?'':s).replace(/[&<>"']/g,function(c){return {'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]})};

  // menu
  var b=$('.burger'),nav=$('#nav');
  if(b&&nav){b.addEventListener('click',function(){var o=nav.classList.toggle('on');b.setAttribute('aria-expanded',o)});nav.addEventListener('click',function(e){if(e.target.closest('a')){nav.classList.remove('on');b.setAttribute('aria-expanded',false)}})}

  // entrada ao rolar
  if('IntersectionObserver' in window){var io=new IntersectionObserver(function(es){es.forEach(function(e){if(e.isIntersecting){e.target.classList.add('in');io.unobserve(e.target)}})},{rootMargin:'0px 0px -8% 0px',threshold:.08});
    $$('[data-a]').forEach(function(el){if(!el.closest('.in'))io.observe(el)})}else{$$('[data-a]').forEach(function(el){el.classList.add('in')})}

  // quatro passos
  var stps=$$('.cfc');
  stps.forEach(function(s){function on(){stps.forEach(function(x){var a=x===s;x.classList.toggle('on',a);x.setAttribute('aria-pressed',a)});$$('.cf-r img').forEach(function(i){i.classList.toggle('on',i.dataset.k===s.dataset.tel)})}
    s.addEventListener('click',on);s.addEventListener('mouseenter',function(){if(matchMedia('(hover:hover) and (min-width:901px)').matches)on()})});

  // nota de 0 a 5
  var TXT=['Nota 0 · não atendeu ao que foi pedido','Nota 1 · atendeu muito pouco','Nota 2 · atendeu em parte','Nota 3 · atendeu, com ressalvas','Nota 4 · atendeu ao que foi pedido','Nota 5 · atendeu muito bem'];
  $$('.nota .ns button').forEach(function(bt,i,all){bt.addEventListener('click',function(){all.forEach(function(x){x.classList.toggle('on',x===bt)});$('.nota output').textContent=TXT[i]+'. Avaliação simulada.'})});

  // últimas do Portal na página inicial
  var ul=$('#ultimas');
  if(ul){var SV={buraco:'Buraco na rua',bueiro:'Bueiro entupido',lixo:'Lixo na via',poda_arvore:'Poda de árvore',capina:'Capina de terreno',mato_canteiro:'Mato em canteiro e rotatória',pragas:'Pragas e insetos',maus_tratos:'Maus-tratos a animais',personalizada:'Reclamação personalizada',outro_governo:'Outro governo'};
    var FT={buraco:'buraco',bueiro:'bueiro',lixo:'capa-lixo',poda_arvore:'capa-poda',capina:'capina',mato_canteiro:'mato',pragas:'pragas',maus_tratos:'animal',personalizada:'praca',outro_governo:'faixa'};
    var ST={registrada:'Aguardando o órgão',encaminhada:'Encaminhada ao órgão',andamento:'Em andamento',respondida:'Respondida pelo órgão'};
    rpc('gj_portal',{p_acao:'lista',d:{limite:9}}).then(function(r){var it=(r.itens||[]).sort(function(a,b){return (b.imagem?1:0)-(a.imagem?1:0)}).slice(0,3);if(!it.length){ul.innerHTML='<p>O Portal publica o primeiro caso assim que a demanda dos moradores confirmar.</p>';return}
      ul.innerHTML=it.map(function(n){var d=new Date(n.publicado_em).toLocaleDateString('pt-BR',{day:'2-digit',month:'short'}).replace('.','');
        return '<a class="nc" href="/portal/'+esc(n.slug)+'"><div class="ph">'+'<img src="'+esc((function(u){return u.indexOf('/portal/img/')===0&&u.indexOf('?')<0?u+'?v=2':u})(n.imagem||'/portal/img/'+(FT[n.servico]||'buraco')+'.webp'))+'" alt="'+esc(n.imagem_alt||'')+'" loading="lazy">'+'<span class="chip s-'+esc(n.situacao)+'"><i></i>'+(ST[n.situacao]||ST.registrada)+'</span></div><span class="kick" style="--kc:#DFA128">'+esc(n.chapeu||SV[n.servico]||'')+'<em style="color:rgba(255,255,255,.6)">'+esc(n.bairro||'')+'</em></span><h3>'+esc(n.titulo)+'</h3><div class="meta"><span>'+d+'</span><span>'+n.vozes+' moradores</span><span>'+n.registros+' registros</span></div></a>'}).join('')
    }).catch(function(){ul.innerHTML='<p>Não deu para carregar agora. <a href="/portal" style="color:#DFA128">Abrir o Portal</a></p>'})}

  // aplicativo: um celular por vez, trocando sozinho; a aba mostra o tempo até a próxima tela
  var ap=$('.ap'),abas=$$('.aba'),cels=$$('.ap-p img'),ordem=['home','nova','acomp','avalia'],atual=0,giro=null,TEMPO=4500,quieto=matchMedia('(prefers-reduced-motion:reduce)').matches;
  function tela(i){ i=(i+ordem.length)%ordem.length; var k=ordem[i];
    cels.forEach(function(im){ var on=im.dataset.k===k; if(im.classList.contains('on')&&!on){ im.classList.remove('on'); im.classList.add('sai'); setTimeout(function(){ im.classList.remove('sai') },800); } else if(on){ im.classList.remove('sai'); im.classList.add('on'); } });
    abas.forEach(function(a){ var on=a.dataset.k===k; a.classList.remove('on'); a.setAttribute('aria-selected',on); if(on){ void a.offsetWidth; a.classList.add('on'); } }); atual=i; }
  function gira(){ clearInterval(giro); if(!quieto) giro=setInterval(function(){ tela(atual+1) },TEMPO); }
  if(ap&&abas.length){ ap.style.setProperty('--tempo',TEMPO+'ms'); if(quieto) ap.classList.add('parado');
    abas.forEach(function(a){ a.addEventListener('click',function(){ tela(ordem.indexOf(a.dataset.k)); if(!ap.classList.contains('parado')) gira(); }) });
    if('IntersectionObserver' in window) new IntersectionObserver(function(es){ es.forEach(function(e){ if(quieto) return; ap.classList.toggle('parado',!e.isIntersecting); if(e.isIntersecting){ tela(atual); gira(); } else clearInterval(giro); }) },{threshold:.35}).observe(ap); }

  // tablet: o CRM de demonstração roda dentro da tela e só se mexe quando está à vista
  var tb=$('.tab'),fr=tb&&$('.tab-tela iframe',tb),tl=tb&&$('.tab-tela',tb);
  if(tb&&fr){ var escala=function(){ tl.style.setProperty('--s',tl.clientWidth/1100) }; escala(); if('ResizeObserver' in window) new ResizeObserver(escala).observe(tl); else addEventListener('resize',escala);
    var visivel=false,manda=function(){ try{ fr.contentWindow.postMessage({gj:'tour',play:visivel&&!quieto},location.origin) }catch(e){} };
    fr.addEventListener('load',function(){ setTimeout(manda,400) });
    if('IntersectionObserver' in window) new IntersectionObserver(function(es){ es.forEach(function(e){ if(e.isIntersecting&&!fr.src) fr.src=fr.dataset.src; visivel=e.isIntersecting&&e.intersectionRatio>.3; manda(); }) },{rootMargin:'300px 0px',threshold:[0,.3,.6]}).observe(tb); else fr.src=fr.dataset.src; }

  // contato: uma pergunta por vez
  var f=$('#f-contato');
  if(f){var qs=$$('.q',f),at=0,m=$('.msg',f),bt=$('button[type=submit]',f),vt=$('[data-volta]',f),ft=$('.feitas',f);
    var val=function(n){return (f.elements[n].value||'').trim()};
    var resumo=[function(){return val('nome')},function(){return [val('orgao'),val('cargo')].filter(Boolean).join(' · ')||'Não informado'},function(){return [val('telefone'),val('email')].filter(Boolean).join(' · ')},function(){return val('mensagem')||'Sem mensagem'}];
    var rot=['Seu nome','Órgão ou cidade','Contato','Mensagem'];
    function mostra(i){at=i;qs.forEach(function(q,k){q.classList.toggle('on',k===i)});$$('.prog i',f).forEach(function(p,k){p.classList.toggle('on',k<=i)});$('.conv-n b',f).textContent=i+1;vt.hidden=i===0;$('[data-rot]',f).textContent=i===qs.length-1?'Enviar':'Continuar';m.textContent='';
      ft.innerHTML=resumo.slice(0,i).map(function(r,k){return '<button type="button" class="feita" data-ir="'+k+'" title="'+rot[k]+'"><span>'+esc(r())+'</span><em>Editar</em></button>'}).join('');
      var c=$('.inp',qs[i]);if(c&&f.dataset.tocou)setTimeout(function(){c.focus({preventScroll:true})},60)}
    function valida(i){if(i===0&&val('nome').length<2)return 'Diga o seu nome para continuar.';if(i===2&&!/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(val('email'))&&val('telefone').replace(/\D/g,'').length<10)return 'Informe um telefone com DDD ou um e-mail.';return ''}
    $$('.chips button',f).forEach(function(c){c.addEventListener('click',function(){var on=!c.classList.contains('on');$$('.chips button',f).forEach(function(x){x.classList.remove('on')});c.classList.toggle('on',on);f.elements.cargo.value=on?c.textContent:''})});
    ft.addEventListener('click',function(e){var b=e.target.closest('[data-ir]');if(b){f.dataset.tocou=1;mostra(+b.dataset.ir)}});
    vt.addEventListener('click',function(){mostra(at-1)});
    f.addEventListener('keydown',function(e){if(e.key==='Enter'&&e.target.tagName==='INPUT'){e.preventDefault();bt.click()}});
    f.addEventListener('submit',function(e){e.preventDefault();f.dataset.tocou=1;var er=valida(at);if(er){m.textContent=er;return}
      if(at<qs.length-1){mostra(at+1);return}
      var d={};['nome','orgao','cargo','telefone','email','mensagem','site'].forEach(function(n){d[n]=val(n)});bt.disabled=true;m.textContent='Enviando…';
      rpc('gj_site_contato',{d:d}).then(function(){qs.forEach(function(q){q.classList.remove('on')});ft.innerHTML='';$('.conv-ac',f).hidden=true;$('.conv-top',f).hidden=true;$('.conv-ok',f).hidden=false}).catch(function(){m.textContent='Não deu para enviar agora. Tente de novo em instantes.'}).then(function(){bt.disabled=false})});
    mostra(0)}

  // copiar link da matéria
  $$('[data-copy]').forEach(function(bt){bt.addEventListener('click',function(){var t=bt.dataset.copy,ok=function(){var o=bt.innerHTML;bt.textContent='Link copiado';setTimeout(function(){bt.innerHTML=o},1800)};
    if(navigator.clipboard)navigator.clipboard.writeText(t).then(ok);else{var i=document.createElement('input');i.value=t;document.body.appendChild(i);i.select();document.execCommand('copy');i.remove();ok()}})});
})();

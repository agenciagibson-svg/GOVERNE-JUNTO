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
  var stps=$$('.stp');
  stps.forEach(function(s){function on(){stps.forEach(function(x){var a=x===s;x.classList.toggle('on',a);x.setAttribute('aria-pressed',a)});$$('.tel img').forEach(function(i){i.classList.toggle('on',i.dataset.k===s.dataset.tel)})}
    s.addEventListener('click',on);s.addEventListener('mouseenter',function(){if(matchMedia('(hover:hover) and (min-width:901px)').matches)on()})});

  // nota de 0 a 5
  var TXT=['Nota 0 · não atendeu ao que foi pedido','Nota 1 · atendeu muito pouco','Nota 2 · atendeu em parte','Nota 3 · atendeu, com ressalvas','Nota 4 · atendeu ao que foi pedido','Nota 5 · atendeu muito bem'];
  $$('.nota .ns button').forEach(function(bt,i,all){bt.addEventListener('click',function(){all.forEach(function(x){x.classList.toggle('on',x===bt)});$('.nota output').textContent=TXT[i]+'. Avaliação simulada.'})});

  // últimas do Portal na página inicial
  var ul=$('#ultimas');
  if(ul){var SV={buraco:'Buraco na rua',bueiro:'Bueiro entupido',lixo:'Lixo na via',poda_arvore:'Poda de árvore',capina:'Capina de terreno',mato_canteiro:'Mato em canteiro e rotatória',pragas:'Pragas e insetos',maus_tratos:'Maus-tratos a animais',personalizada:'Reclamação personalizada',outro_governo:'Outro governo'};
    var ST={registrada:'Aguardando o órgão',encaminhada:'Encaminhada ao órgão',andamento:'Em andamento',respondida:'Respondida pelo órgão'};
    rpc('gj_portal',{p_acao:'lista',d:{limite:9}}).then(function(r){var it=(r.itens||[]).sort(function(a,b){return (b.imagem?1:0)-(a.imagem?1:0)}).slice(0,3);if(!it.length){ul.innerHTML='<p>O Portal publica o primeiro caso assim que a demanda dos moradores confirmar.</p>';return}
      ul.innerHTML=it.map(function(n){var d=new Date(n.publicado_em).toLocaleDateString('pt-BR',{day:'2-digit',month:'short'}).replace('.','');
        return '<a class="nc" href="/portal/'+esc(n.slug)+'"><div class="ph">'+(n.imagem?'<img src="'+esc(n.imagem)+'" alt="'+esc(n.imagem_alt||'')+'" loading="lazy">':'<div class="cover" style="background:#16406B"><span class="cd" style="position:relative;font-size:26px;padding:0 20px;text-align:center">'+esc(SV[n.servico]||'')+'</span></div>')+'<span class="chip s-'+esc(n.situacao)+'"><i></i>'+(ST[n.situacao]||ST.registrada)+'</span></div><span class="kick" style="--kc:#DFA128">'+esc(n.chapeu||SV[n.servico]||'')+'<em style="color:rgba(255,255,255,.6)">'+esc(n.bairro||'')+'</em></span><h3>'+esc(n.titulo)+'</h3><div class="meta"><span>'+d+'</span><span>'+n.vozes+' moradores</span><span>'+n.registros+' registros</span></div></a>'}).join('')
    }).catch(function(){ul.innerHTML='<p>Não deu para carregar agora. <a href="/portal" style="color:#DFA128">Abrir o Portal</a></p>'})}

  // contato
  var f=$('#f-contato');
  if(f){f.addEventListener('submit',function(e){e.preventDefault();var m=$('.msg',f),d={};$$('[name]',f).forEach(function(i){d[i.name]=i.value.trim()});
    if(d.nome.length<2||(!/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(d.email)&&d.telefone.replace(/\D/g,'').length<10)){m.style.color='var(--mg)';m.textContent='Informe o nome e um e-mail ou telefone para o retorno.';return}
    var bt=$('button[type=submit]',f);bt.disabled=true;m.style.color='var(--mut)';m.textContent='Enviando…';
    rpc('gj_site_contato',{d:d}).then(function(){f.reset();m.style.color='var(--vd7)';m.textContent='Recebido. A equipe retorna pelo contato informado.'}).catch(function(){m.style.color='var(--mg)';m.textContent='Não deu para enviar agora. Tente de novo em instantes.'}).then(function(){bt.disabled=false})})}

  // copiar link da matéria
  $$('[data-copy]').forEach(function(bt){bt.addEventListener('click',function(){var t=bt.dataset.copy,ok=function(){var o=bt.innerHTML;bt.textContent='Link copiado';setTimeout(function(){bt.innerHTML=o},1800)};
    if(navigator.clipboard)navigator.clipboard.writeText(t).then(ok);else{var i=document.createElement('input');i.value=t;document.body.appendChild(i);i.select();document.execCommand('copy');i.remove();ok()}})});
})();

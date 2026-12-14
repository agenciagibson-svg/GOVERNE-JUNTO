/* iPhone e iPad: o app instalado na tela de início pode receber uma área útil mais curta que a tela.
   Aqui a página passa a ter sempre a altura real da tela, o que faz o iOS entregar a tela inteira.
   Só se, mesmo assim, sobrar um vão embaixo (medido com a tela já parada) é que entra a compensação (--gap). */
(function(){
  var ua=navigator.userAgent, d=document.documentElement;
  var ios=/iPhone|iPad|iPod/.test(ua)||(navigator.platform==='MacIntel'&&navigator.maxTouchPoints>1);
  if(!ios) return;
  d.classList.add('iosapp');
  try{ if(window.CSS&&CSS.supports&&CSS.supports('anchor-name','--a')) d.classList.add('ios26'); }catch(e){}
  var standalone=navigator.standalone===true||(window.matchMedia&&matchMedia('(display-mode: standalone)').matches);
  if(!standalone) return;
  d.classList.add('instalado');
  var iphone=/iPhone|iPod/.test(ua);
  function tela(){ var a=Math.max(screen.width,screen.height), b=Math.min(screen.width,screen.height);
    var retrato=window.innerWidth<=b+1; return {h:retrato?a:b, retrato:retrato, entalhe:iphone&&a>=812}; }
  function altura(){ var t=tela(); d.style.minHeight=t.h+'px'; if(document.body) document.body.style.minHeight=t.h+'px'; }
  function medir(){
    if(!document.body) return; altura();
    var t=tela(), p=document.createElement('div');
    p.style.cssText='position:fixed;left:0;bottom:0;width:1px;height:0;box-sizing:content-box;padding-bottom:env(safe-area-inset-bottom);visibility:hidden;pointer-events:none';
    document.body.appendChild(p);
    var r=p.getBoundingClientRect(), base=r.bottom, sab=Math.round(r.height); p.remove();
    if(!(sab>0)) sab=t.entalhe?(t.retrato?34:21):0;
    d.style.setProperty('--sab',sab+'px');
    var gap=Math.round(t.h-base); if(!(gap>=16&&gap<=80)) gap=0;
    d.style.setProperty('--gap',gap+'px');
  }
  altura();
  if(document.readyState==='loading') document.addEventListener('DOMContentLoaded',medir); else medir();
  [300,1200,3000].forEach(function(ms){ setTimeout(medir,ms); });
  ['load','pageshow','resize','orientationchange'].forEach(function(ev){ window.addEventListener(ev,function(){ setTimeout(medir,120); }); });
  document.addEventListener('visibilitychange',function(){ if(!document.hidden) setTimeout(medir,200); });
})();

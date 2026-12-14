// iPhone e iPad: mede a tela real quando o app está na tela de início.
// Em modo tela cheia o iOS entrega uma área útil mais curta que a tela (sobra uma faixa embaixo);
// aqui medimos essa sobra e passamos para o CSS em --gap, e a área segura real em --sab.
(function(){
  var ua=navigator.userAgent, d=document.documentElement;
  var ios=/iPhone|iPad|iPod/.test(ua)||(navigator.platform==='MacIntel'&&navigator.maxTouchPoints>1);
  if(!ios) return;
  d.classList.add('iosapp');
  try{ if(window.CSS&&CSS.supports&&CSS.supports('anchor-name','--a')) d.classList.add('ios26'); }catch(e){}
  var standalone=navigator.standalone===true||(window.matchMedia&&matchMedia('(display-mode: standalone)').matches);
  if(standalone) d.classList.add('instalado');
  function medir(){
    if(!document.body) return;
    var p=document.createElement('div');
    p.style.cssText='position:fixed;left:0;bottom:0;width:1px;height:1px;padding-bottom:env(safe-area-inset-bottom);visibility:hidden;pointer-events:none';
    document.body.appendChild(p);
    var r=p.getBoundingClientRect(), base=r.bottom, sab=Math.max(0,r.height-1);
    p.remove();
    var retrato=window.innerWidth<=Math.min(screen.width,screen.height)+1;
    var total=retrato?Math.max(screen.width,screen.height):Math.min(screen.width,screen.height);
    var gap=standalone?Math.round(total-base):0;
    if(!(gap>=16&&gap<=72)) gap=0;
    if(gap){
      d.classList.add('gapfix');
      d.style.setProperty('--gap',gap+'px');
      d.style.setProperty('--sab',(sab>0?sab:(gap>=40&&retrato?34:(retrato?0:21)))+'px');
    } else {
      d.classList.remove('gapfix');
      d.style.removeProperty('--gap'); d.style.removeProperty('--sab');
    }
  }
  if(document.readyState==='loading') document.addEventListener('DOMContentLoaded',medir); else medir();
  ['load','pageshow','resize','orientationchange'].forEach(function(ev){ window.addEventListener(ev,function(){ setTimeout(medir,60); }); });
})();

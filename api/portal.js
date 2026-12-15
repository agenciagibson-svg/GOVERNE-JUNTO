// Portal Governe Junto · página inicial e listas por serviço, bairro e busca
const L = require('./_lib.js');
module.exports = async (req, res) => {
  try {
    const u = new URL(req.url, 'http://x'), q = u.searchParams;
    const servico = L.SERV[q.get('servico')] ? q.get('servico') : null, bairro = /^\d+$/.test(q.get('bairro') || '') ? q.get('bairro') : null;
    const busca = (q.get('q') || '').slice(0, 60).trim(), pagina = Math.max(1, parseInt(q.get('p') || '1', 10) || 1);
    const filtro = !!(servico || bairro || busca), d = { limite: filtro ? 12 : 13, pagina };
    if (servico) d.servico = servico; if (bairro) d.bairro = bairro; if (busca) d.q = busca;
    const [lista, painel] = await Promise.all([L.rpc('gj_portal', { p_acao: 'lista', d }), L.rpc('gj_portal', { p_acao: 'painel' })]);
    const it = lista.itens || [], e = L.esc, cidade = [painel.cidade, painel.uf].filter(Boolean).join(', ');
    const bNome = bairro && ((painel.bairros || []).find(b => String(b.id) === bairro) || {}).nome;
    const qs = o => { const p = new URLSearchParams(); const m = Object.assign({ servico, bairro, q: busca }, o); for (const k in m) if (m[k]) p.set(k, m[k]); const s = p.toString(); return '/portal' + (s ? '?' + s : ''); };
    const secs = `<nav class="secs" aria-label="Editorias"><a href="/portal"${!servico ? ' aria-current="page"' : ''}>Tudo</a>${(painel.servicos || []).map(s => `<a href="/portal?servico=${s.slug}"${servico === s.slug ? ' aria-current="page"' : ''}>${L.ic(L.sv(s.slug)[0], 17)}${e(L.sv(s.slug)[1])}</a>`).join('')}</nav>`;
    let corpo;
    if (!it.length) corpo = `<div class="vazio"><h2 style="font-size:26px;margin-bottom:8px">${filtro ? 'Nenhuma notícia com este filtro.' : 'O Portal ainda não tem notícias.'}</h2><p>${filtro ? 'Tente outra editoria ou outro bairro.' : 'Assim que a demanda dos moradores confirmar um caso, ele aparece aqui.'}</p>${filtro ? '<p style="margin-top:18px"><a class="btn btn-p" href="/portal">Ver tudo</a></p>' : ''}</div>`;
    else if (filtro || pagina > 1) corpo = `<div class="cards" style="grid-template-columns:repeat(auto-fill,minmax(280px,1fr))">${it.map(n => L.card(n)).join('')}</div>`;
    else {
      const m = it.find(n => n.destaque) || it[0], resto = it.filter(n => n !== m), lado = resto.slice(0, 3), mais = resto.slice(3);
      corpo = `<section class="lead-n" aria-label="Destaques">
<a class="big" href="/portal/${e(m.slug)}">${L.capa(m, true)}<span class="tag-d">Destaque</span><div class="tx">${L.kick(m)}<h2>${e(m.titulo)}</h2><p>${e(m.linha_fina)}</p><div style="display:flex;gap:10px 16px;flex-wrap:wrap;align-items:center">${L.sit(m.situacao)}${L.meta(m)}</div></div></a>
<div class="side">${lado.map(n => `<a class="nc" href="/portal/${e(n.slug)}"><div class="ph">${L.capa(n)}</div><div class="tx">${L.kick(n)}<h3>${e(n.titulo)}</h3>${L.meta(n)}</div></a>`).join('')}</div></section>
<div class="rule"><h2>Últimas</h2></div><div class="cards">${mais.map(n => L.card(n)).join('')}</div>`;
    }
    const tot = lista.total || 0, pags = Math.ceil(tot / d.limite);
    const pag = pags > 1 ? `<nav style="display:flex;gap:10px;justify-content:center;margin-top:36px" aria-label="Páginas">${pagina > 1 ? `<a class="btn btn-s" href="${qs({ p: pagina - 1 })}">Mais recentes</a>` : ''}${pagina < pags ? `<a class="btn btn-s" href="${qs({ p: pagina + 1 })}">Mais antigas</a>` : ''}</nav>` : '';
    const max = Math.max(1, ...(painel.bairros || []).map(b => b.vozes)), sitn = painel.situacoes || {};
    const lado = `<aside>
<div class="box"><h3>A cidade em números</h3><div class="kpi"><div><b>${painel.noticias}</b><span>casos confirmados</span></div><div><b>${painel.vozes}</b><span>moradores ouvidos</span></div><div><b>${painel.registros}</b><span>registros no app</span></div><div><b>${sitn.respondida || 0}</b><span>respondidos pelo órgão</span></div></div></div>
<div class="box"><h3>Bairros que mais registram</h3><ul class="bars">${(painel.bairros || []).slice(0, 7).map(b => `<li><a href="/portal?bairro=${b.id}" style="color:inherit">${e(b.nome)}</a><span>${b.vozes}</span><i style="--p:${Math.round(b.vozes / max * 100)}%"></i></li>`).join('')}</ul><span style="font-size:12.5px;color:var(--mut)">Moradores que registraram ou tocaram em “Eu também”.</span></div>
<div class="box nt"><h3>Como uma notícia nasce</h3><p><b style="color:#DFA128">1.</b> O morador registra pelo app, com foto, local, data e hora.</p><p><b style="color:#DFA128">2.</b> Os agentes de apuração juntam os registros do mesmo lugar. Com ${painel.minimo || 5} moradores, o caso é confirmado.</p><p><b style="color:#DFA128">3.</b> O agente de notícias escolhe a melhor foto, escreve a matéria e publica aqui.</p><a class="btn btn-am" href="${L.APP}/app/" style="margin-top:6px">Registrar pelo app ${L.ic('arrow', 18)}</a></div>
</aside>`;
    const tit = servico ? L.sv(servico)[1] : bNome ? 'Bairro ' + bNome : busca ? 'Busca: ' + busca : '';
    const body = `<div class="aviso"><div class="wrap">Ambiente de demonstração: os registros e as notícias desta edição são exemplos.</div></div>
<div class="mast2"><img src="/assets/img/portal-topo.webp" alt="Mão segura um celular e fotografa uma rua da cidade" fetchpriority="high"><div class="fx" aria-hidden="true"><i style="left:50%;top:30%;width:50%;height:12%;background:#2476B5"></i><i style="left:0;top:58%;width:50%;height:12%;background:#124A75"></i><i style="left:86%;top:66%;width:26%;aspect-ratio:1;background:#DFA128"></i><i style="left:-12%;top:25%;width:24%;aspect-ratio:1;background:#AF1555"></i></div>
<div class="wrap"><h1><span class="bk am rot">Portal Governe Junto</span><span class="bk w">O que a cidade</span><span class="bk tam">registra</span><span class="bk tw">vira notícia.</span></h1><div class="ed"><b>${e(L.hoje())}</b>${e(cidade)} · atualizado em ${e(L.diaHora(painel.atualizado))}</div></div></div>
<div class="secbar"><div class="wrap">${secs}</div></div>
<div class="wrap pmain">
<form class="busca" action="/portal" method="get" role="search">${servico ? `<input type="hidden" name="servico" value="${servico}">` : ''}<label class="sr" for="q">Buscar no Portal</label><input class="inp" id="q" name="q" type="search" placeholder="Buscar por rua, bairro ou assunto" value="${e(busca)}" maxlength="60"><button class="btn btn-p" type="submit">${L.ic('search', 18)}<span>Buscar</span></button></form>
${tit ? `<div class="rule"><h2>${e(tit)}</h2></div><p class="meta" style="margin:-10px 0 24px">${L.plural(tot, 'notícia', 'notícias')} · <a href="/portal">limpar filtro</a></p>` : ''}
${filtro || pagina > 1 ? `<div class="pgrid"><div>${corpo}${pag}</div>${lado}</div>` : it.length ? corpo.replace('<div class="rule"><h2>Últimas</h2></div>', '<div class="pgrid"><div><div class="rule"><h2>Últimas</h2></div>') + pag + `</div>${lado}</div>` : corpo}
</div>`;
    L.send(res, L.page({ title: (tit ? tit + ' · ' : '') + 'Portal Governe Junto', desc: 'O que os moradores registram pelo aplicativo vira notícia: casos confirmados pela demanda, com foto, local e a situação no órgão.', path: '/portal', atual: 'portal', body, noindex: filtro, img: '/og-portal.jpg' }));
  } catch (err) { L.erro(res, err); }
};

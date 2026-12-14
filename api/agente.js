// Agente de notícias · reescreve as matérias que saíram no modo modelo.
// Chamado pelo banco (pg_net) quando uma pauta é confirmada. Sem chave de IA na Vercel, o texto do modelo permanece.
const L = require('./_lib.js');
const REGRAS = `Você é o agente de notícias do Portal Governe Junto, portal de uma plataforma de participação cidadã.
Escreva em português do Brasil uma notícia curta e chamativa sobre um problema urbano confirmado por registros de moradores.
Regras: use só os fatos recebidos; não invente números, falas, nomes nem causas; nunca cite nome, telefone ou dado pessoal de morador;
não prometa prazo nem resultado; não acuse pessoas; tom claro, direto e responsável, sem sensacionalismo; título com até 90 caracteres.
Responda apenas com JSON: {"chapeu": "até 3 palavras", "titulo": "", "linha_fina": "uma frase", "corpo": "3 a 5 parágrafos separados por linha em branco"}`;
async function escrever(material) {
  const user = 'Dados do caso (JSON):\n' + JSON.stringify(material);
  if (process.env.ANTHROPIC_API_KEY) {
    const r = await fetch('https://api.anthropic.com/v1/messages', { method: 'POST', headers: { 'x-api-key': process.env.ANTHROPIC_API_KEY, 'anthropic-version': '2023-06-01', 'content-type': 'application/json' },
      body: JSON.stringify({ model: process.env.GJ_MODELO || 'claude-haiku-5-5', max_tokens: 1200, system: REGRAS, messages: [{ role: 'user', content: user }] }) });
    const j = await r.json(); if (!r.ok) throw new Error('IA ' + r.status); return j.content.map(c => c.text || '').join('');
  }
  if (process.env.OPENAI_API_KEY) {
    const r = await fetch('https://api.openai.com/v1/chat/completions', { method: 'POST', headers: { Authorization: 'Bearer ' + process.env.OPENAI_API_KEY, 'content-type': 'application/json' },
      body: JSON.stringify({ model: process.env.GJ_MODELO || 'gpt-4o-mini', response_format: { type: 'json_object' }, messages: [{ role: 'system', content: REGRAS }, { role: 'user', content: user }] }) });
    const j = await r.json(); if (!r.ok) throw new Error('IA ' + r.status); return j.choices[0].message.content;
  }
  return null;
}
module.exports = async (req, res) => {
  const out = (s, o) => { res.statusCode = s; res.setHeader('Content-Type', 'application/json'); res.setHeader('Cache-Control', 'no-store'); res.end(JSON.stringify(o)); };
  const chave = process.env.GJ_AGENTE_CHAVE;
  if (req.method !== 'POST' || !chave || req.headers['x-gj-chave'] !== chave) return out(401, { erro: 'SEM_ACESSO' });
  try {
    const b = typeof req.body === 'object' && req.body ? req.body : {};
    const pend = await L.rpc('gj_portal_agente', { p_chave: chave, p_acao: 'pendentes', d: b.noticia ? { noticia: b.noticia } : {} });
    if (!process.env.ANTHROPIC_API_KEY && !process.env.OPENAI_API_KEY) return out(200, { modo: 'modelo', pendentes: pend.length });
    const feitas = [];
    for (const n of pend) {
      const t = await escrever({ servico: L.sv(n.servico)[1], bairro: n.bairro, cidade: n.cidade, local: n.local, registros: n.registros, moradores: n.vozes,
        primeiro_registro: n.primeiro_registro, orgao: n.secretaria, situacao: L.SIT[n.situacao], relatos: n.relatos });
      const m = /\{[\s\S]*\}/.exec(t || ''); if (!m) continue;
      const j = JSON.parse(m[0]);
      const g = await L.rpc('gj_portal_agente', { p_chave: chave, p_acao: 'gravar', d: { id: n.id, titulo: j.titulo, chapeu: j.chapeu, linha_fina: j.linha_fina, corpo: j.corpo } });
      if (g.ok) feitas.push(n.id);
    }
    out(200, { modo: 'ia', reescritas: feitas });
  } catch (e) { out(500, { erro: String(e.message || e) }); }
};

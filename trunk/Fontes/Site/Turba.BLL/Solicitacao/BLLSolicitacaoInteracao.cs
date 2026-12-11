using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Solicitacao
{
    public class BLLSolicitacaoInteracao : AbstractBLLTurbaModel<Turba.DAO.SolicitacaoInteracao_Tb>
    {
        public IList<SolicitacaoInteracao_Tb> buscaInteracoesPorIdSolicitacao(int idSolicitacao)
        {
            var query = Context.SolicitacaoInteracao_Tb.AsQueryable();
            query = query.Where(p => p.IdSolicitacao == idSolicitacao);
            return query.OrderByDescending(p => p.DtCadastro).ToList();
        }

        public IList<Interacao> BuscaInteracoesPorSolicitacao(int idSolicitacao)
        {
            var query = this.Context.SolicitacaoInteracao_Tb.AsQueryable();

            query = query.Where(p => p.IdSolicitacao.Value == idSolicitacao);

            BLLSolicitacaoAnexo bllAnexo = CriarObjetoNoMesmoContexto<BLLSolicitacaoAnexo>();

            IList<Interacao> interacoes = query.Select(p => new Interacao()
            {
                DsHistorico = p.DsHistorico,
                DsInteracao = p.DsInteracao,
                DtCadastro = p.DtCadastro.Value,
                IdSolicitacao = p.IdSolicitacao.Value,
                IdSolicitacaoInteracao = p.IdSolicitacaoInteracao,
                IdStatusSolicitacaoAnterior = p.IdStatusSolicitacaoAnterior,
                IdStatusSolicitacaoAtual = p.IdStatusSolicitacaoAtual,
                IdUsuarioInteracao = p.IdUsuarioInteracao
            }).ToList();

            foreach (Interacao i in interacoes)
            {
                i.Anexos = bllAnexo.BuscaAnexosPorInteracao(i.IdSolicitacaoInteracao);
            }

            return interacoes;
        }

        public enum StatusLogSolicitacao
        {
            Criada = 1,
            Respondida = 2,
            Avaliada = 3,
            NaoRespondida = 4
        }

    }
}

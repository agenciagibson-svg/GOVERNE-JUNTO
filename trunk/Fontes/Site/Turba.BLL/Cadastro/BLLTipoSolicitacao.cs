using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Cadastro
{
    public class BLLTipoSolicitacao : AbstractBLLTurbaModel<TipoSolicitacao_Tb>
    {
        /// <summary>
        /// Método para obter todos os tipos de solicitacoes
        /// </summary>
        /// <returns>Lista com todos os tipos de solicitacoes</returns>
        /// Criado por Nadson em 11/08/2012
        public IList<TipoSolicitacao_Tb> GetAll()
        {
            return Context.TipoSolicitacao_Tb
                .OrderBy(p => p.DsTipoSolicitacao)
                .ToList();
        }

        public IList<DDLTipoSolicitacao> GetAllBySegmento(int _IdSegmento)
        {
            
            var tiposolicitacao = Context.TipoSolicitacao_Tb
               .Where(p => p.IdSegmento == _IdSegmento)
               .OrderBy(p => p.DsTipoSolicitacao)
               .ToList();

            IList<DDLTipoSolicitacao> listaSolicitacao = new List<DDLTipoSolicitacao>();

            foreach (TipoSolicitacao_Tb tb in tiposolicitacao)
            {
                listaSolicitacao.Add(new DDLTipoSolicitacao(tb.IdTipoSolicitacao, tb.DsTipoSolicitacao));
            }

            return listaSolicitacao;
        }

        public IList<TipoSolicitacao_Tb> GetAllPorSegmento(int _IdSegmento)
        {

            var tiposolicitacao = Context.TipoSolicitacao_Tb
               .Where(p => p.IdSegmento == _IdSegmento)
               .OrderBy(p => p.DsTipoSolicitacao)
               .ToList();

            return tiposolicitacao;
        }

    }

    public class DDLTipoSolicitacao
    {
        public int IdTipoSolicitacao;
        public string DsTipoSolicitacao;

        public DDLTipoSolicitacao(int IdTipoSolicitacao, string DsTipoSolicitacao)
        {
            this.IdTipoSolicitacao = IdTipoSolicitacao;
            this.DsTipoSolicitacao = DsTipoSolicitacao;
        }
    }
}

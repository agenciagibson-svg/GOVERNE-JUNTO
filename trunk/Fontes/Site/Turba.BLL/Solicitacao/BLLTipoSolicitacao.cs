using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Solicitacao
{
    public class BLLTipoSolicitacao : AbstractBLLTurbaModel<TipoSolicitacao_Tb>
    {
        /// <summary>
        /// Método para obter todas os Tipos de Solicitacoes
        /// </summary>
        /// <returns>Lista com todos os Tipos de Solicitacoes ordenados por nome.</returns>
        /// Criado por Wander em 06/08/2012
        public IList<TipoSolicitacao_Tb> GetAll()
        {
            return Context.TipoSolicitacao_Tb
                .OrderBy(p => p.DsTipoSolicitacao)
                .ToList();
        }

        /// <summary>
        /// Método para gerar uma query de filtro dos estados com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a serem pesquisados os estados</param>
        /// <returns>Query básica para ser finalizada pelos outros métodos</returns>
        private IQueryable<TipoSolicitacao_Tb> GetQueryById(int codigo)
        {
            var query = Context.TipoSolicitacao_Tb.AsQueryable();
            if (codigo >0 )
            {
                //Sempre realize os ajustes nas variáveis de consulta fora do método "Where"
                query = query.Where(p => p.IdTipoSolicitacao.Equals(codigo));
            }
            return query.OrderBy(p => p.DsTipoSolicitacao);
        }

        /// <summary>
        /// Método para obter todos os tipos de solicitações por segmento
        /// </summary>
        /// <param name="idSegmento">id do segmento</param>
        /// <returns>Lista com os tipos de solicitação por segmento</returns>
        /// Criado por Nadson Luiz 15/08/2012
        public IList<TipoSolicitacao_Tb> GetAllPorSegmento(int idSegmento)
        {
            return Context.TipoSolicitacao_Tb
                .Where(p => p.IdSegmento == idSegmento)
                .OrderBy(p => p.DsTipoSolicitacao)
                .ToList();
        }
    }
}

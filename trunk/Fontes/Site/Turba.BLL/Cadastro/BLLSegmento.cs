using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Cadastro
{
    public class BLLSegmento : AbstractBLLTurbaModel<Segmento_Tb>
    {
        /// <summary>
        /// Método para obter todos os Segmentos
        /// </summary>
        /// <returns>Lista com todos os Segmentos ordenados por nome.</returns>
        /// Criado por Nadson Luiz em 15/08/2012
        public IList<Segmento_Tb> GetAll()
        {
            return Context.Segmento_Tb
                .OrderBy(p => p.DsSegmento)
                .ToList();
        }

        public IList<Segmento_Tb> GetAllComTipo()
        {
            return Context.Segmento_Tb
                .Join(this.Context.TipoSolicitacao_Tb, p => p.IdSegmento, p => p.IdSegmento, (Segmento_Tb, TipoSolicitacao_Tb) => new { Segmento_Tb, TipoSolicitacao_Tb })
                .GroupBy(p=>p.Segmento_Tb)
                .Where(p=>p.Count() > 0)
                .Select(p=>p.Key)
                .OrderBy(p => p.DsSegmento)
                .ToList();
        }

        public IList<Segmento_Tb> GetAllComTipo(Turba.BLL.Solicitacao.TipoSegmento tipoSegmento)
        {
            int tipoSegmentoInt = (int)tipoSegmento;
            return Context.Segmento_Tb
                .Join(this.Context.TipoSolicitacao_Tb, p => p.IdSegmento, p => p.IdSegmento, (Segmento_Tb, TipoSolicitacao_Tb) => new { Segmento_Tb, TipoSolicitacao_Tb })
                .GroupBy(p => p.Segmento_Tb)
                .Where(p => p.Count() > 0 && p.Key.FlTipoSegmento == tipoSegmentoInt)
                .Select(p => p.Key)
                .OrderBy(p => p.DsSegmento)
                .ToList();
        }

        /// <summary>
        /// Método para obter um segmento com base no código
        /// </summary>
        /// <param name="codigo">Código do segmento</param>
        /// <returns>Query básica para ser finalizada pelos outros métodos</returns>
        /// Criado por Nadson Luiz em 15/08/2012
        private IQueryable<Segmento_Tb> GetQueryById(int codigo)
        {
            var query = Context.Segmento_Tb.AsQueryable();
            if (codigo > 0)
            {
                //Sempre realize os ajustes nas variáveis de consulta fora do método "Where"
                query = query.Where(p => p.IdSegmento.Equals(codigo));
            }
            return query.OrderBy(p => p.DsSegmento);
        }

        /// <summary>
        /// Método para obter todos os Segmentos
        /// </summary>
        /// <returns>Lista com todos os Segmentos ordenados por nome.</returns>
        /// Criado por Nadson Luiz em 15/08/2012
        public IList<DDLSegmento> GetAllDDL()
        {
            var segmento = Context.Segmento_Tb
                  .OrderBy(p => p.DsSegmento)
                  .ToList();

            IList<DDLSegmento> listaSegmento = new List<DDLSegmento>();

            foreach (Segmento_Tb tb in segmento)
            {
                listaSegmento.Add(new DDLSegmento(tb.IdSegmento, tb.DsSegmento));
            }

            return listaSegmento;
        }
    }

    public class DDLSegmento
    {
        public int IdSegmento;
        public string DsSegmento;

        public DDLSegmento(int idSegmento, string dsSegmento)
        {
            this.IdSegmento = idSegmento;
            this.DsSegmento = dsSegmento;
        }
    }
}

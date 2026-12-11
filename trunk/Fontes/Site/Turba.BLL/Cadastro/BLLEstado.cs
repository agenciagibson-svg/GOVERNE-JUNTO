using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Cadastro
{
    public class BLLEstado : AbstractBLLTurbaModel<UF_Tb>
    {
        /// <summary>
        /// Método para obter todos os estados
        /// </summary>
        /// <returns>Lista com os estados</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public IList<UF_Tb> GetAll()
        {
            return Context.UF_Tb
                .OrderBy(p => p.DsUF)
                .ToList();
        }

        public IList<UF_Tb> GetAllAtivados()
        {
            return this.Context.UF_Tb
                .Join(this.Context.Cidade_Tb, p => p.CdUF, p => p.CdUF, (tb1, tb2) => new { UF_Tb = tb1, Cidade_Tb = tb2 })
                .Where(p => p.Cidade_Tb.FlCidadeAtivada)
                .GroupBy(p => p.UF_Tb)
                .Select(p => p.Key)
                .ToList();
        }

        public IList<UF_Tb> GetAllComDestaque()
        {
            var query = this.Context.UF_Tb
                .Join(this.Context.Cidade_Tb, p => p.CdUF, p => p.CdUF, (tb1, tb2) => new { UF_Tb = tb1, Cidade_Tb = tb2 })
                .Join(this.Context.Destaque_Tb, p => p.Cidade_Tb.IdCidade, p => p.IdCidade, (tb1, tb2) => new { UF_Tb = tb1.UF_Tb, Cidade_Tb = tb1.Cidade_Tb, Destaque_Tb = tb2 });
            return query
                .GroupBy(p => p.UF_Tb)
                .Where(p => p.Count() > 0)
                .Select(p => p.Key)
                .ToList();
        }

        /// <summary>
        /// Método para obter os estados com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a serem pesquisados os estados</param>
        /// <returns>Lista com os estados</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public IList<UF_Tb> GetByName(string nome)
        {
            return GetQueryByName(nome).ToList();
        }

        /// <summary>
        /// Método para obter os estados com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a serem pesquisados os estados</param>
        /// <param name="registroInicial">Primeiro registro a ser apresentado na página de resultado.</param>
        /// <param name="quatidade">Quantidade de registros a serem apresentados na página de resultado.</param>
        /// <returns>Lista com os estados</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public IList<UF_Tb> GetByName(string nome, int registroInicial, int quatidade)
        {
            return GetQueryByName(nome).Skip(registroInicial).Take(quatidade).ToList();
        }

        /// <summary>
        /// Método para obter a quantidade de estados com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a serem pesquisados os estados</param>
        /// <returns>A quantidade de estados existentes</returns>
        public int GetQuantityByName(string nome)
        {
            return GetQueryByName(nome).Count();
        }

        /// <summary>
        /// Método para gerar uma query de filtro dos estados com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a serem pesquisados os estados</param>
        /// <returns>Query básica para ser finalizada pelos outros métodos</returns>
        private IQueryable<UF_Tb> GetQueryByName(string nome)
        {
            var query = Context.UF_Tb.AsQueryable();
            if (!string.IsNullOrWhiteSpace(nome))
            {
                //Sempre realize os ajustes nas variáveis de consulta fora do método "Where"
                nome = nome.ToLower();
                query = query.Where(p => p.DsUF.ToLower().Contains(nome));
            }
            return query.OrderBy(p => p.DsUF);
        }

        public IList<DDLEstado> GetEstadoDDl()
        {
            var Estados = this.GetAll();
            IList<DDLEstado> estadolist = new List<DDLEstado>();
            foreach (UF_Tb tb in Estados)
            {
                estadolist.Add(new DDLEstado(tb.CdUF, tb.DsUF));
            }

            return estadolist;
        }

    }

    public class DDLEstado
    {
        public String CdUF;
        public String DsUF;

        public DDLEstado(String _CdUf, String _DsUF)
        {
            CdUF = _CdUf;
            DsUF = _DsUF;
        }
    }
}

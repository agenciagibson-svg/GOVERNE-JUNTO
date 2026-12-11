using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Comparador
{
    public class BLLBairro : AbstractBLLTurbaModel<Bairro_Tb>
    {
        /// <summary>
        /// Método para obter todas os bairros
        /// </summary>
        /// <returns>Lista com os bairros</returns>
        /// Criado por Eduardo Mendes
        public IList<Bairro_Tb> GetAll()
        {
            return Context.Bairro_Tb
                .OrderBy(p => p.DsNome)
                .ToList();
        }

        /// <summary>
        /// Método para obter todas os bairros ativos
        /// </summary>
        /// <returns>Lista com os usuários</returns>
        /// Criado por Eduardo Mendes
        public IList<Bairro_Tb> GetAllAtivos()
        {
            return Context.Bairro_Tb
                .Where(p => p.DtDesativacao == null)
                .OrderBy(p => p.DsNome)
                .ToList();
        }

        /// <summary>
        /// Método para obter todas os bairros ativos
        /// </summary>
        /// <returns>Lista com os usuários</returns>
        /// Criado por Eduardo Mendes
        public IList<Bairro_Tb> GetAllAtivosPorCidade(int cidadeId)
        {
            return Context.Bairro_Tb
                .Where(p => p.DtDesativacao == null && p.IdCidade == cidadeId)
                .OrderBy(p => p.DsNome)
                .ToList();
        }

        public IList<DDLBairro> GetAllAtivosPorEstadoDdl(int cidadeid)
        {
            var Bairros = Context.Bairro_Tb
                 .Where(p => p.DtDesativacao == null && p.IdCidade == cidadeid)
                 .OrderBy(p => p.DsNome)
                 .ToList();
            IList<DDLBairro> bairrolist = new List<DDLBairro>();
            foreach (Bairro_Tb tb in Bairros)
            {
                bairrolist.Add(new DDLBairro(tb.IdBairro, tb.DsNome));
            }

            return bairrolist;
        }
    }

    public class DDLBairro
    {
        public Int32 IdBairro;
        public String DsNome;

        public DDLBairro(Int32 id, String nome)
        {
            IdBairro = id;
            DsNome = nome;
        }
    }
}

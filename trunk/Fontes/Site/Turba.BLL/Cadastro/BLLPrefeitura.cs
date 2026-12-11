using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Cadastro
{
    public class BLLPrefeitura : AbstractBLLTurbaModel<Prefeitura_Tb>
    {
        public int GetQuantity()
        {
            return Context.Prefeitura_Tb.Count();       
        }

        public IList<Prefeitura_Tb> GetByFiltro(string busca, int take)
        {
            return Context.Prefeitura_Tb.Where(p => p.DsNome.Contains(busca)).Take(take).ToList();
        }

        public Prefeitura_Tb GetPrefeituraByIdCidade(int idCidade)
        {
            return Context.Prefeitura_Tb.AsQueryable().Where(pref => pref.IdCidade == idCidade).First();
        }

    }
}

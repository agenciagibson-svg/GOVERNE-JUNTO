using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Cadastro
{
    public class BLLPartidoPolitico : AbstractBLLTurbaModel<Turba.DAO.PartidoPolitico_Tb>
    {
        public IList<Turba.DAO.PartidoPolitico_Tb> GetPartidosPorFiltro(string filtro, int take)
        {
            return Context.PartidoPolitico_Tb.Where(p => p.DsNome.Contains(filtro) || p.DsSigla.Contains(filtro)).OrderBy(p => p.DsNome).Take(take).ToList();
        }
    }
}

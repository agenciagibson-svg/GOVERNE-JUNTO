using System;
using System.Collections.Generic;
using System.Linq;
using Turba.DAO;

namespace Turba.BLL.Performance
{

    public class BLLCachePaginaQuerystringPersistencia : AbstractBLLTurbaModel<CachePaginaQuerystring_Tb>
    {

        public IList<CachePaginaQuerystring_Tb> GetCacheExpirado()
        {
            DateTime dataLimite = DateTime.Now.AddMinutes(-Constantes.AppSettings.TempoRegeracaoCacheMinutos);
            return this.Context.CachePaginaQuerystring_Tb.Where(p => p.FlGerar && (p.DtUltimaCriacao == null || p.DtUltimaCriacao <= dataLimite)).ToList();
        }

        public IList<CachePaginaQuerystring_Tb> GetCacheCompleto()
        {
            return this.Context.CachePaginaQuerystring_Tb.Where(p => p.FlGerar).ToList();
        }
    }
}


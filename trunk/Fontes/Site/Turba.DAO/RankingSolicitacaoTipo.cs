using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.EntityClient;
using System.Data.Common;

namespace Turba.DAO
{
    public class RankingSolicitacaoTipo
    {
        public int IdTipoSolicitacao { get; set; }
        public int IdSegmento { get; set; }
        public string DsTipoSolicitacao { get; set; }
        public decimal? Valor { get; set; }
    }
}

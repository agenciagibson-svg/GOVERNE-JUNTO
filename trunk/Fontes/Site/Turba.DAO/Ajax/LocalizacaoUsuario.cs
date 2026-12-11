using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO.Ajax
{
    public class LocalizacaoUsuario
    {
        public int IdUsuario { get; set; }
        public string VrLatitude { get; set; }
        public string VrLongitude { get; set; }
        public Decimal? VrAccuracy { get; set; }
        public DateTime DtCriacao { get; set; }
        public string StrDtCriacao { get; set; }
    }
}

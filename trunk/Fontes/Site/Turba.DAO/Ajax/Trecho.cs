using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO.Ajax
{
    public class Trecho
    {
        public IList<LocalizacaoUsuario> Caminho { get; set; }
        public int IdUsuario { get; set; }
        public DateTime DtCriacao { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO
{
    public class GrupoEleitor
    {
        public int IdGrupoEleitor { get; set; }
        public string DsNome { get; set; }
        public DateTime DtCriacao { get; set; }
        public int IdUsuarioCriacao { get; set; }
        public string DsNomeCriador { get; set; }
        public int IdUsuarioPolitico { get; set; }
        public string DsNomeUsuarioPolitico { get; set; }
        public int QtdEleitores { get; set; }
    }
}

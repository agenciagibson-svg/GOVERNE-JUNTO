using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO
{
    public class EleitorCompleto
    {
        public int? IdEleitor { get; set; }
        public int IdGrupoEleitor { get; set; }
        public string DsNome { get; set; }
        public string DsEmail { get; set; }
        public DateTime? DtNascimento { get; set; }
        public string DsTelefone { get; set; }
        public string CdSexo { get; set; }
        public string DsCep { get; set; }
        public string CdUF { get; set; }
        public int? IdCidade { get; set; }
        public int? IdBairro { get; set; }
        public string DsEndereco { get; set; }
        public string DsNumero { get; set; }
        public string DsReferencia { get; set; }
    }
}

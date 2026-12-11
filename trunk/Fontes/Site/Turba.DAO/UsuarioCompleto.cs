using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO
{
    public class UsuarioCompleto
    {
        public int IdUsuario { get; set; }
        public string DsNome { get; set; }
        public string DsEmail { get; set; }
        public string VrLatitude { get; set; }
        public string VrLongitude { get; set; }
        public int? IdUsuarioPoliticoAssessor { get; set; }
        public bool FlPermiteLocalizacao { get; set; }
        public string DsPathImagem { get; set; }
        public string DsUrlAmigavel { get; set; }
        public string DsTelefone { get; set; }
        public DateTime DtUltimoAcesso { get; set; }
        public bool IsOnline { get; set; }
    }
}

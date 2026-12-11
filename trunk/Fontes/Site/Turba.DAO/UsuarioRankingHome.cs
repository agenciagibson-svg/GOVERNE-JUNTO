using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO
{
    public class UsuarioRankingHome
    {
        public string DsNome { get; set; }
        public int QtdSolicitacoes { get; set; }
        public int IdUsuario { get; set; }
        public string DsPathImagem { get; set; }
        public string DsBairro { get; set; }
        public string DsCidade { get; set; }
        public int FlTipoLogin { get; set; }
        public string DsUrlAmigavel { get; set; }
        public int QtdCurtirSolicitacoes { get; set; }
        public string VrLatitude { get; set; }
        public string VrLongitude { get; set; }
    }
}

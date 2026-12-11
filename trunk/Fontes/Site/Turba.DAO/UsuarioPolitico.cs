using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO
{
    public class UsuarioPolitico
    {
        public string DsNome { get; set; }
        public int IdUsuario { get; set; }
        public int IdUsuarioPolitico { get; set; }
        public string DsPathImagem { get; set; }
        public int QtSolicitacoesApoio { get; set; }
        public int QtSolicitacoesApoiada { get; set; }
        public int QtSolicitacoesNaoApoiada { get; set; }
        public int QtSolicitacoesApoioPendente { get; set; }
        public string DsUrlAmigavel { get; set; }
        public int PosicaoRanking { get; set; }
        public string DsNomePrefeitura { get; set; }
        public int IdPrefeitura { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO
{
    public class SolicitacaoCompleta
    {
        public int NrPosicao { get; set; }
        public int IdSolicitacao { get; set; }
        public string DsTituloSolicitacao { get; set; }
        public string DsPathImagem { get; set; }
        public string DsUrlAmigavel { get; set; }
        public DateTime DtCadastro { get; set; }
        public DateTime DtUltimaInteracao { get; set; }
        public string DsSegmento { get; set; }
        public string DsStatusSolicitacao { get; set; }
        public string DsSolicitacao { get; set; }
        public string DsTipoSolicitacao { get; set; }
        public string DsNomeCidade { get; set; }
        public string CdUF { get; set; }
        public int IdStatusSolicitacao { get; set; }
        public int QtApoioPositivo { get; set; }
        public int QtApoioNegativo { get; set; }
        public bool? SolicitacaoAprovada { get; set; }
        public string DsHashRespostaPrefeitura { get; set; }
        public string DsNomeSolicitante { get; set; }
        public int IdUsuarioSolicitante { get; set; }
        public bool? FlApoioPolitico { get; set; }
        public bool FlPublicadoFacebook { get; set; }
        public DateTime? DtInicio { get; set; }
        public DateTime? DtTermino { get; set; }
    }
}

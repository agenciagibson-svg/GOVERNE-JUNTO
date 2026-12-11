using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO
{
    public class SolicitacaoDAO
    {
        public int IdSolicitacao { get; set; }
        public int IdCidade { get; set; }
        public int? IdBairro { get; set; }
        public string CdUF { get; set; }
        public int IdTipoSolicitacao { get; set; }
        public int IdUsuarioSolicitante { get; set; }
        public int IdStatusSolicitacao { get; set; }
        public string DsTituloSolicitacao { get; set; }
        public string CdCep { get; set; }
        public string DsLogradouro { get; set; }
        public string NrLogradouro { get; set; }
        public string DsComplemento { get; set; }
        public string DsUrlAmigavel { get; set; }
        public DateTime DtCadastro { get; set; }
        public string VrLatitude { get; set; }
        public string VrLongitude { get; set; }
        public int QtApoioPositivo { get; set; }
        public int QtApoioNegativo { get; set; }
        public DateTime DtUltimaInteracao { get; set; }
        public bool FlSolicitacaoAprovada { get; set; }
        public string DsSolicitacao { get; set; }
        public DateTime? DtResolucao { get; set; }
        public string DsRespostaSolicitacao { get; set; }
        public int? VrNota { get; set; }
        public string DsComentarioNota { get; set; }
        public string DsHashAvaliacaoUsuario { get; set; }
        public string DsHashRespostaPrefeitura { get; set; }
        public bool FlReportada { get; set; }
        public DateTime? DtReportada { get; set; }
        public string DsMotivoCancelamento { get; set; }
        public DateTime? DtCancelamento { get; set; }
        public int? IdUsuarioCancelamento { get; set; }
        public int QtLikes { get; set; }
        public bool FlEnviadoPrefeitura { get; set; }
        public bool FlEnviadoUsuario { get; set; }
        public int? IdUsuarioPolitico { get; set; }
        public bool FlApoioPolitico { get; set; }
        public DateTime? DtApoioPolitico { get; set; }
        public bool FlEnviadoPolitico { get; set; }
        public string DsHashPolitico { get; set; }
        public string DsMotivoApoio { get; set; }
        public bool FlPublicadoFacebook { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO
{
    public class SolicitacaoHome
    {
        public int NrPosicao { get; set; }
        public int IdSolicitacao { get; set; }
        public int IdSegmento { get; set; }
        public int IdTipoSolicitacao { get; set; }
        public int IdUsuarioSolicitante { get; set; }
        public string DsIcone { get; set; }
        public string DsIconeMapa { get; set; }
        public string DsSegmento { get; set; }
        public string DsNomeEstado { get; set; }
        public string DsTipoSolicitacao { get; set; }
        public string DsSolicitacao { get; set; }
        public string DsPathImagem { get; set; }
        public string DsPathImagemPequena { get; set; }
        public string DsTituloSolicitacao { get; set; }
        public string DsUrlAmigavel { get; set; }
        public string DsNomeCidade { get; set; }
        public string DsNomeBairro { get; set; }
        public int IdStatusSolicitacao { get; set; }
        public string DsStatusSolicitacao { get; set; }
        public string DsLogradouro { get; set; }
        public string DsComplemento { get; set; }
        public string NrLogradouro { get; set; }
        public int QtApoioPositivo { get; set; }
        public int QtApoioNegativo { get; set; }
        public string VrLatitude { get; set; }
        public string VrLongitude { get; set; }
        public int? VrNota { get; set; }
        public DateTime DtCadastro { get; set; }
        public string strDtCadastro { get; set; }
        public string DsFotoUsuario { get; set; }
        public Turba.DAO.DadosUsuario Eleitor { get; set; }
        public string DsNomeSolicitante { get; set; }
        public string DsUrlAmigavelSolicitante { get; set; }
    }
}

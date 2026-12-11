using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Template_EmailAberturaSolicitacaoEleitor : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int idSolicitacao = 0;
        if(Request.QueryString["sid"] != null
            && Int32.TryParse(Request.QueryString["sid"].ToString(), out idSolicitacao))
        {
            Turba.DAO.Solicitacao_Tb solicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao()
                .GetById(idSolicitacao);
            string linkSolicitacao = Turba.BLL.Constantes.AppSettings.URLAcessoSite
                + solicitacao.DsUrlAmigavel;

            ltrNome.Text = solicitacao.Eleitor_Tb.DsNome;
            ltrTituloSolicitacao.Text = solicitacao.DsTituloSolicitacao;
            ltrPrefeituraNome.Text = solicitacao.Cidade_Tb.Prefeitura_Tb.FirstOrDefault().DsNome;
            lnkSolicitacao.NavigateUrl = linkSolicitacao;
            ltrSolicitacao.Text = linkSolicitacao;
        }
        ((ITemplateMaster)this.Master).TituloEmail = "Abertura de solicitação";
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Template_EmailAvaliacaoRespostaPrefeitura : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int idSolicitacao = Turba.SessionController.SolicitacaoSession.IdSolicitacao;
        Turba.DAO.Solicitacao_Tb solicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao().GetById(idSolicitacao);
        ltrNome.Text = solicitacao.Usuario_Tb.DsNome;
        ltrTituloSolicitacao.Text = solicitacao.DsTituloSolicitacao;
        ltrLinkAvaliacao.Text = lnkAvaliacaoResposta.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.DsUrlAmigavel + "?chave_avaliacao=" + solicitacao.DsHashAvaliacaoUsuario;
        ltrPrefeituraNome.Text = "";
        ((ITemplateMaster)this.Master).TituloEmail = "Avaliação de resposta";
    }
}
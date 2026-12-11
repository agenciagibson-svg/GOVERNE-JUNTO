using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Template_EmailReportarAbuso : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Turba.DAO.Solicitacao_Tb solicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao().GetById(Turba.SessionController.SolicitacaoSession.IdSolicitacao);
        Turba.DAO.Usuario_Tb usuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(Turba.SessionController.UsuarioSession.IdUsuario);
        ltrDsTituloSolicitacao.Text = solicitacao.DsTituloSolicitacao;
        ltrDsNomeUsuario.Text = usuario.DsNome;
        ltrDataReport.Text = solicitacao.DtReportada.Value.ToString();
        lnkUrlSolicitacao.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.DsUrlAmigavel;

        ((ITemplateMaster)this.Master).TituloEmail = "Reportar Abuso";

    }
}
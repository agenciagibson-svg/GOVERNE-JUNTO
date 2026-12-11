using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Template_EmailAtualizacaoInteracao : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["uid"] != null && Request.QueryString["sid"] != null)
        {
            int usuarioId = 0;
            int solicitacaoId = 0;
            if (Int32.TryParse(Request.QueryString["uid"].ToString(), out usuarioId) && Int32.TryParse(Request.QueryString["sid"].ToString(), out solicitacaoId))
            {
                Turba.DAO.Usuario_Tb usuarioTb = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(usuarioId);
                Turba.DAO.Solicitacao_Tb solicitacaoTb = new Turba.BLL.Solicitacao.BLLSolicitacao().GetById(solicitacaoId);

                ltrNomeUsuario.Text = usuarioTb.DsNome;
                ltrNomeSolicitacao.Text = solicitacaoTb.DsTituloSolicitacao;
                lnkUrlSolicitacao.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacaoTb.DsUrlAmigavel;
                ltrUrlSolicitacao.Text = lnkUrlSolicitacao.NavigateUrl;

                ((ITemplateMaster)this.Master).TituloEmail = "Atualização de Solicitação";
            }
        }
        else
        {
            Response.Write("error");
            Response.End();
        }

    }
}
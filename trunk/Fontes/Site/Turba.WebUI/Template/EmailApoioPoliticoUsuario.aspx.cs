using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Template_EmailApoioPolitico : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["id"] != null && Request.QueryString["id"].ToString() != "")
        {

            int idSolicitacao = Convert.ToInt32(Request.QueryString["id"].ToString());

            using (Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao())
            {
                Turba.DAO.Solicitacao_Tb solicitacao = bllSolicitacao.GetById(idSolicitacao);

                if (solicitacao != null)
                {
                    ltrNomeSolicitante.Text = solicitacao.Usuario_Tb.DsNome;
                    ltrTipoPolitico.Text = "Vereador"; //Quando houver mais tipo fazer a correta alteração
                    ltrNomePolitico.Text = solicitacao.UsuarioPolitico_Tb.Usuario_Tb.DsNome;
                    ltrSolicitacaoTitulo.Text = solicitacao.DsTituloSolicitacao;
                    ltrLnkSolicitacao.Text = lnkSolicitacao.NavigateUrl = lnkSolicitacao2.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.DsUrlAmigavel;
                    lnkPerfilPolitico.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.UsuarioPolitico_Tb.DsUrlAmigavel;
                    ltrNomeCidade.Text = ltrNomeCidade2.Text = solicitacao.Cidade_Tb.DsNome;
                }
            }
        }
    }
}
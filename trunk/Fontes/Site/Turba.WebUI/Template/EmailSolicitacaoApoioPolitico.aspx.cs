using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Template_EmailSolicitacaoApoioPolitico : System.Web.UI.Page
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
                    string linkSolicitacaoComHash = string.Format("{0}{1}?hashPolitico={2}",
                                                                    Turba.BLL.Constantes.AppSettings.URLAcessoSite,
                                                                    solicitacao.DsUrlAmigavel,
                                                                    solicitacao.DsHashPolitico);

                    ltrNomeVereador.Text = solicitacao.UsuarioPolitico_Tb.Usuario_Tb.DsNome;
                    ltrNomeCidade.Text = solicitacao.Cidade_Tb.DsNome;
                    ltrTituloSolicitacao.Text = solicitacao.DsTituloSolicitacao;
                    lnkGoverne.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite;

                    lnkSolicitacao.NavigateUrl = lnkSolicitacao2.NavigateUrl = ltrLnkSolicitacao.Text = linkSolicitacaoComHash;

                }
            }
        }
    }
}
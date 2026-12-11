using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Turba.DAO;
using Turba.BLL.Constantes;

public partial class RankingVereadores : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        rptVereadores.DataSource = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetPoliticosMaisAtivosPorCidade(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
        rptVereadores.DataBind();
    }

    public void rptVereadores_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            HyperLink lnkPerfilVereador = (HyperLink)e.Item.FindControl("lnkPerfilVereador");
            Literal ltrPosicao = (Literal)e.Item.FindControl("ltrPosicao");
            Image imgFotoVereador = (Image)e.Item.FindControl("imgFotoVereador");
            Literal ltrNomeVereador = (Literal)e.Item.FindControl("ltrNomeVereador");
            UsuarioPolitico usuario = (UsuarioPolitico)e.Item.DataItem;

            Literal ltrSolicitacoesApoio = (Literal)e.Item.FindControl("ltrSolicitacoesApoio");
            Literal ltrSolicitacoesApoiadas = (Literal)e.Item.FindControl("ltrSolicitacoesApoiadas");
            Literal ltrSolicitacoesNaoApoiadas = (Literal)e.Item.FindControl("ltrSolicitacoesNaoApoiadas");
            Literal ltrSolicitacoesPendente = (Literal)e.Item.FindControl("ltrSolicitacoesPendente");

            lnkPerfilVereador.NavigateUrl = AppSettings.URLAcessoSite + usuario.DsUrlAmigavel;
            ltrNomeVereador.Text = usuario.DsNome;

            ltrSolicitacoesApoio.Text = usuario.QtSolicitacoesApoio.ToString();
            ltrSolicitacoesNaoApoiadas.Text = usuario.QtSolicitacoesNaoApoiada.ToString();
            ltrSolicitacoesApoiadas.Text = usuario.QtSolicitacoesApoiada.ToString();
            ltrSolicitacoesPendente.Text = usuario.QtSolicitacoesApoioPendente.ToString();

            if (!string.IsNullOrWhiteSpace(usuario.DsPathImagem))
            {
                if (usuario.DsPathImagem.Contains("http"))
                {
                    imgFotoVereador.ImageUrl = usuario.DsPathImagem;
                }
                else
                {
                    imgFotoVereador.ImageUrl = string.Format(AppSettings.DiretorioImagensUsuario, usuario.IdUsuario) + usuario.DsPathImagem;
                }
            }
            else
            {
                imgFotoVereador.ImageUrl = AppSettings.URLAcessoSite + "images/img-solicitante.png";
            }

        }
    }

}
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
        int idSolicitacao = 0;

        if (Request.QueryString["DadosSolicitacao"] != null && Request.QueryString["DadosSolicitacao"] != "")
        {
            string Dados = Request.QueryString["DadosSolicitacao"].ToString(); // Turba.BLL.Utilitarios.Utilitario.Descriptografar(Request.QueryString["DadosSolicitacao"].ToString());
            if (Dados.Split('$').Length > 1)
                idSolicitacao = Convert.ToInt32(Dados.Split('$')[1].ToString());
        }
        else
            idSolicitacao = Turba.SessionController.SolicitacaoSession.IdSolicitacao;

        Turba.DAO.Solicitacao_Tb solicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao().GetById(idSolicitacao);
        ltrSegmento.Text = solicitacao.TipoSolicitacao_Tb.Segmento_Tb.DsSegmento.ToLower();
        ltrTituloSolicitacao.Text = solicitacao.DsTituloSolicitacao;
        ltrSolicitacao.Text = lnkSolicitacao.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + "ResponderSolicitacao.aspx?id=" + solicitacao.IdSolicitacao.ToString() + "&codigo_resposta=" + solicitacao.DsHashRespostaPrefeitura;
        ltrPrefeituraNome.Text = solicitacao.Cidade_Tb.DsNome;
        ((ITemplateMaster)this.Master).TituloEmail = "Abertura de solicitação";

    }
}
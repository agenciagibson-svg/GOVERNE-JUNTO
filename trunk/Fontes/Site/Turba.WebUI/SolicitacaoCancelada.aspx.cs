using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SolicitacaoCancelada : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.Request.QueryString["id"] == null)
        {
            Response.Redirect("~/Default.aspx");
        }

        int idSolicitacao = 0;
        Int32.TryParse(this.Request.QueryString["id"].ToString(), out idSolicitacao);
        if (idSolicitacao == 0)
        {
            Response.Redirect("~/Default.aspx");
        }

        Turba.DAO.Solicitacao_Tb solicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao().GetById(idSolicitacao);
        if (solicitacao.DsMotivoCancelamento == null)
            Response.Redirect(solicitacao.DsUrlAmigavel);
        pSolicitacaoCanceladaMotivo.InnerHtml = solicitacao.DsMotivoCancelamento;

    }
}
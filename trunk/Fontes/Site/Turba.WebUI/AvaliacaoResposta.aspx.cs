using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AvaliacaoResposta : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        //Verifico se tem id
        if (Request.QueryString["id"] == null)
            Response.Redirect("~/Default.aspx");
        int idSolicitacao = Convert.ToInt32(Request.QueryString["id"].ToString());

        //Verifico se o usuário está logado
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            Response.Redirect("~/Default.aspx");

        Turba.DAO.Solicitacao_Tb solicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao().GetById(idSolicitacao);
        if (solicitacao == null)
            Response.Redirect("~/Default.aspx");

        //Verifico se o solicitante é o mesmo que o usuário que está logado
        if (solicitacao.IdUsuarioSolicitante != Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario)
            Response.Redirect("~/Default.aspx");

    }

}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Sair : FormBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //Verifica se o usuário esta logado
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null)
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.Deslogar();
        Response.Redirect("~/Default.aspx");
    }
}
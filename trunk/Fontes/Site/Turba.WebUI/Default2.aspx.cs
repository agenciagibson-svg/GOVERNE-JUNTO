using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Turba.DAO;
using Turba.BLL.Autenticacao;
using System.IO;

public partial class Default2 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null)
        Response.Write("ID: " + Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario.ToString());
        else
            Response.Write("ID: Não logado");
        Response.End();
    }

}
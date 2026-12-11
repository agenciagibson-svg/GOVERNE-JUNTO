using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Calendario : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //Remove o botão de adicionar evento pelo calendário
        faddbtn.Visible = false;
        separator1.Visible = false;
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null ||
            (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Politico && 
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Assessor))
            Response.Redirect("~/Default.aspx");
    }
}
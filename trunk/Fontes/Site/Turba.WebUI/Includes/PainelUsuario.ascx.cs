using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Includes_PainelUsuario : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null)
        {
            this.Visible = (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Comum ||
                Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Assessor) &&
                Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoLogin == Turba.BLL.Autenticacao.TipoLogin.Turba;
            lnkMinhaAgenda.Visible = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Assessor;
            liListarConhecimentos.Visible = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Assessor;
        }
    }
}
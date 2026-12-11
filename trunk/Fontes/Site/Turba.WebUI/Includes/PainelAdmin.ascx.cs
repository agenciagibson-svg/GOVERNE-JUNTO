using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Includes_PainelAdmin : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Visible = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Administrador ||
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Master;

        linkCadastrarConhecimento.Visible = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Master;
        linkListarAssessores.Visible = linkCadastrarConhecimento.Visible;
        linkListarDestaques.Visible = linkCadastrarConhecimento.Visible;
        linkListarGrupos.Visible = linkCadastrarConhecimento.Visible;
        linkListarPoliticos.Visible = linkCadastrarConhecimento.Visible;
        linkSolicitacoesAprovacao.Visible = linkCadastrarConhecimento.Visible;
        
        
    }
}
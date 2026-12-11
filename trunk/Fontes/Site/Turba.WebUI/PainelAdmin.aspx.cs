using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PainelUsuario : System.Web.UI.Page, IHttpHandler
{
    protected void Page_Load(object sender, EventArgs e)
    {

        //Verifico login e se é admin
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null ||
           ( Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Administrador &&
           Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master) )
        {
            Response.Redirect("~/Default.aspx");
        }

        if (!IsPostBack)
        {
            Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao();
            Turba.BLL.Cadastro.BLLPrefeitura bllPrefeitura = new Turba.BLL.Cadastro.BLLPrefeitura();
            Turba.BLL.Cadastro.BLLUsuarioPrefeitura bllUsuarioPrefeitura = new Turba.BLL.Cadastro.BLLUsuarioPrefeitura();
            Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia();

            ltrSolicitacoesNaoAprovadas.Text = bllSolicitacao.GetQuantitySolicitacoesNaoAprovadas().ToString();
            ltrQuantidadePrefeituras.Text = bllPrefeitura.GetQuantity().ToString();
            ltrQuantidadeUsuariosPrefeitura.Text = bllUsuarioPrefeitura.GetQuantityUsuariosPrefeitura().ToString();
            ltrQuantidadeUsuarios.Text = bllUsuario.GetQuantityAtivos().ToString();
            
        }
    }
}
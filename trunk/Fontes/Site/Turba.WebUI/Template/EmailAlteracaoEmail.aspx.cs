using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Template_EmailAlteracaoEmail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int idUsuario = Turba.SessionController.UsuarioSession.IdUsuario;
        Turba.DAO.Usuario_Tb usuarioTB = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(idUsuario);
        ltrLinkEmail.Text = lnkEmail.NavigateUrl = string.Format("{0}ConfirmarAlteracaoEmail.aspx?email={1}&novoEmail={2}&token={3}", Turba.BLL.Constantes.AppSettings.URLAcessoSite, usuarioTB.DsEmail, usuarioTB.DsEmailAlteracao, usuarioTB.DsTokenAlteracaoEmail);
        ltrNome.Text = usuarioTB.DsNome;

        ((ITemplateMaster)this.Master).TituloEmail = "Alteração de e-mail";

    }
}
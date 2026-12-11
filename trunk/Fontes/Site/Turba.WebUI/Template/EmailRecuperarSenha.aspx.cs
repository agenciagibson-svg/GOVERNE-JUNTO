using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Template_EmailRecuperarSenha : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int idUsuario = Turba.SessionController.UsuarioSession.IdUsuario;
        Turba.DAO.Usuario_Tb usuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(idUsuario);
        ltrNome.Text = usuario.DsNome;
        ltrEmail.Text = usuario.DsEmail;
        ltrSenha.Text = Turba.SessionController.UsuarioSession.Senha;
        lnkAcesso.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite;

        ((ITemplateMaster)this.Master).TituloEmail = "Recuperação de senha";

    }
}
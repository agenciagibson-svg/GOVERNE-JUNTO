using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class Template_EmailValidacao : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrNome.Text = Turba.SessionController.CadastrarSession.NomeUsuario;
        lnkValidacao.HRef = Turba.BLL.Constantes.AppSettings.URLAcessoSite + ((Turba.BLL.Constantes.Pagina.CONFIRMAR_EMAIL.StartsWith("~/")) ? Turba.BLL.Constantes.Pagina.CONFIRMAR_EMAIL.Substring(2) : Turba.BLL.Constantes.Pagina.CONFIRMAR_EMAIL);
        ltrCodigo.Text = Turba.SessionController.CadastrarSession.HashValidacaoEmail;
        ltrLinkValidacao.Text = lnkValidacao.HRef;
        lnkValidacao.HRef += "?codigo_confirmacao=" + Turba.SessionController.CadastrarSession.HashValidacaoEmail+"&email="+Turba.SessionController.CadastrarSession.EmailEnvio;

        ((ITemplateMaster)this.Master).TituloEmail = "Validação de e-mail";
    }
}
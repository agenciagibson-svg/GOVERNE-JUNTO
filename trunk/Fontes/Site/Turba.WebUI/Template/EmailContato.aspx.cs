using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class Template_EmailContato : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrNome.Text = Turba.SessionController.ContatoSession.NomeUsuario;
        ltrEmail.Text = Turba.SessionController.ContatoSession.EmailEnvio;
        ltrAssunto.Text = Turba.SessionController.ContatoSession.Assunto;
        ltrMensagem.Text = Turba.SessionController.ContatoSession.Mensagem;
        ltrCidadeEstado.Text = Turba.SessionController.ContatoSession.NomeCidade + "/" + Turba.SessionController.ContatoSession.CdUF;
        ltrTelefone.Text = Turba.SessionController.ContatoSession.Telefone;

        ((ITemplateMaster)this.Master).TituloEmail = "Solicitacão de contato";
    }
}
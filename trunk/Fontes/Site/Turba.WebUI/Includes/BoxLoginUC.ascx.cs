using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

[Turba.BLL.Performance.Cache.NoCacheControl(false)]
public partial class Includes_BoxLoginUC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Turba.BLL.Performance.Cache.FileCacheControler.DeveExecutarPageLoad(this))
            return;

        if (!IsPostBack)
        {
        }

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null)
        {

            int notificacoes = new Turba.BLL.Solicitacao.BLLUsuarioAtividade().GetQuantityAtividadesPendenteResposta(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);
            lnkNotificacoes.Visible = notificacoes > 0;
            ltrQtdNotificacoes.Text = notificacoes.ToString();

            divLogin.Visible = false;
            divLogado.Visible = true;
            ltrLoginUsuario.Text = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.DsNome;

            lnkPainel.NavigateUrl = "~/PainelUsuario.aspx";
            spanPainelPrefeitura.Visible = lnkPainelPrefeitura.Visible = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura ||
                                                                         Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Master;
            lnkPainel.Visible = spanPainelUsuario.Visible = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Comum ||
                                                            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Master ||
                                                            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Administrador; //*/
            spanPainelAdmin.Visible = lnkPainelAdmin.Visible = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Administrador ||
                Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Master;
        }
    }

    protected override void Render(HtmlTextWriter writer)
    {
        Turba.BLL.Performance.Cache.FileCacheControler.VerificarFileCacheControlRender(this, writer, base.Render);
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class SiteMaster : System.Web.UI.MasterPage
{

    public void MostraConteudo(bool v)
    {

        MainContent.Visible = v;

    }

    public string CanonicalUrl
    {
        get
        {
            return lnkRelCanonical.Attributes["href"];
        }
        set
        {
            lnkRelCanonical.Visible = true;
            lnkRelCanonical.Attributes["href"] = value;
        }
    }

    public void rptChatsAbertos_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Repeater rptMensagens = (Repeater)e.Item.FindControl("rptMensagens");
            Turba.BLL.Utilitarios.BLLChat.ChatMessageList chatMessageList = (Turba.BLL.Utilitarios.BLLChat.ChatMessageList)e.Item.DataItem;
            rptMensagens.DataSource = chatMessageList.Messages;
            rptMensagens.DataBind();
        }
    }

    public void rptUsuariosSite_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Image imgUsuarioOnline = (Image)e.Item.FindControl("imgUsuarioOnline");
            Turba.DAO.UsuarioCompleto usuario = (Turba.DAO.UsuarioCompleto)e.Item.DataItem;
            imgUsuarioOnline.ImageUrl = "~/Images/Status/" + (usuario.IsOnline ? "online" : "offline") + ".png";
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Turba.BLL.Constantes.AppSettings.AtivaLoginSite)
        {
            if ((Session["usuario"] == null) ||
               ((Session["usuario"] != "admin") &&
                (Session["senha"] != "admin2099")))
            {
                Response.Redirect("autoriza.aspx");
            }
        }

        //Força login do usuário
        string strPaginaAtual = Request.CurrentExecutionFilePath;
        strPaginaAtual = strPaginaAtual.Remove(0, strPaginaAtual.LastIndexOf("/") + 1).ToLower();
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null && !Turba.BLL.Constantes.AppSettings.PaginasSemRealizarLogin.Contains(strPaginaAtual))
            Response.Redirect("~/Login.aspx");

        #region CODIGOS DO CHAT
        divChats.Visible = false;
        /*divChats.Visible = Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null;
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null)
        {

            // Exibo, ou não, o botão de eleitor
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico)
                liCadastrarGrupo.Visible = true;

            //Atualizo tempo dele
            new Utilitarios().AtualizaDtUltimoLogin(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);

            //Recupero a lista de mensagens do chat a ser exibida
            IList<Turba.BLL.Utilitarios.BLLChat.ChatMessageList> lista = new Turba.BLL.Utilitarios.BLLChat().RecuperaListaDeMensagens(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);
            rptChatsAbertos.DataSource = lista;
            rptChatsAbertos.DataBind();

            //Recupero os usuários do site
            int idMeuUsuario = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
            IList<Turba.DAO.UsuarioCompleto> usuarios = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetUsuariosOnline(idMeuUsuario);
            rptUsuariosSite.DataSource = usuarios;
            rptUsuariosSite.DataBind();
        }
         */
        #endregion

        liMapaAssessores.Visible = false;
        liCadastrarAtividade.Visible = false;
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null)
        {
            liMapaAssessores.Visible = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico;
            liCadastrarAtividade.Visible = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico;
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "IdUsuarioLogado", "var IdUsuarioLogado = " + Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario.ToString() + ";", true);
        }

        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "HasUsuarioLogado", "var HasUsuarioLogado = " + (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null ? "false" : "true") + ";", true);

        this.Page.ClientIDMode = System.Web.UI.ClientIDMode.Static;
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "AppsExternas", "var facebookPermissionScope = \"" + Turba.BLL.Constantes.AppSettings.FacebookPermission + "\"; var facebookAppId = \"" + Turba.BLL.Constantes.AppSettings.FacebookAppId + "\"; var urlSite = \"" + Turba.BLL.Constantes.AppSettings.URLAcessoSite + "\"; var googleClientID = \"" + Turba.BLL.Constantes.AppSettings.GoogleClientID + "\"; var googleSimpleAPIAccess = \"" + Turba.BLL.Constantes.AppSettings.GoogleSimpleAPIAccess + "\";", true);
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "IsMobileVar", "var IsMobile = " + (Turba.BLL.Utilitarios.Mobile.isMobileBrowser() ? "true" : "false") + ";", true);
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "IsLoggedIn", "var IsLoggedIn = " + (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null ? "true" : "false") + ";", true);
        this.Page.ClientScript.RegisterClientScriptInclude("application.js", this.Page.ResolveUrl("~/Scripts/application.js"));

        CssApplication.Href = "~/css/application.css?v=" + new System.IO.FileInfo(Server.MapPath("~/css/application.css")).LastWriteTime.Ticks.ToString();
        ltrUtilitarioJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Utilitario.js")).LastWriteTime.Ticks.ToString();
        ltrMainJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/main.js")).LastWriteTime.Ticks.ToString();
        ltrApiLoginJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/ApiLogin.js")).LastWriteTime.Ticks.ToString();
        if (!IsPostBack)
        {
            rptTipos.DataSource = new Turba.BLL.Cadastro.BLLSegmento().GetAll().OrderBy(p => p.DsSegmento).ToList();
            rptTipos.DataBind();

            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null && Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
            {
                liCadastrarSolicitacao.Visible = false;
            }

            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null)
            {
                if (!Turba.BLL.Autenticacao.Usuario.UsuarioAtual.FlEmailConfirmado)
                {
                    divAvisoLoginExpirar.Visible = true;
                    ltrDiasRestantes.Text = (10 - ((long)(DateTime.Now - Turba.BLL.Autenticacao.Usuario.UsuarioAtual.DtCadastro).TotalDays)).ToString();
                    lnkValidarEmail.Text = "Validar E-mail";
                    lnkValidarEmail.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + "ConfirmarEmail.aspx?email=" + Turba.BLL.Autenticacao.Usuario.UsuarioAtual.DsEmail;
                }
            }
            #region REMOVIDO
            // Funcao isMobileBrowser está contida em Turba.BLL.Utilitarios.Mobile agora
            /*
            if (isMobileBrowser())
            {
                links.Visible = false;
                group.Visible = false;
                rodapemaster.Visible = false;
                CssApplication.Href = "~/css/a.css?v=" + new System.IO.FileInfo(Server.MapPath("~/css/application.css")).LastWriteTime.Ticks.ToString();

                MostraConteudo(!Page.Request.RawUrl.ToLower().Contains("default"));

                if (Page.Request.RawUrl.ToLower().Contains("cadastrarsolicitacao"))
                {

                }
            }
            //*/
            #endregion
        }
    }
}
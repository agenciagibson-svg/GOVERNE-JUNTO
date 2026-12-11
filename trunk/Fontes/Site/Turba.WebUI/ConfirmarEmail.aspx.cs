using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ConfirmarEmail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Turba.BLL.Performance.Cache.FileCacheControler.DeveExecutarPageLoad(this))
            return;

        ltrConfirmarEmailJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/ConfirmarEmail.js")).LastWriteTime.Ticks.ToString();

        if (!IsPostBack && !string.IsNullOrWhiteSpace(Request.QueryString["email"]))
            txtEmail.Value = Request.QueryString["email"];
        if (!IsPostBack && !string.IsNullOrWhiteSpace(Request.QueryString["email"]) && !string.IsNullOrWhiteSpace(Request.QueryString["codigo_confirmacao"]))
            this.ClientScript.RegisterClientScriptBlock(this.GetType(), "confirmação", "RetornoConfirmarEmail(" + VerificarConfirmarEmail(Request.QueryString["email"], Request.QueryString["codigo_confirmacao"]) + ");", true);
    }

    protected override void Render(HtmlTextWriter writer)
    {
        Turba.BLL.Performance.Cache.FileCacheControler.VerificarFileCacheControlRender(this, writer, base.Render);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static int VerificarConfirmarEmail(string email, string codigo)
    {
        try
        {
            if (new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().ConfirmarEmail(email.Trim(), codigo.Trim()))
                return 0; //Sucesso
            else
                return 1; //O código de confirmação informado não foi localizado
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1; //Exceção
        }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static int ReenviarEmail(string email)
    {
        try
        {
            if(new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().EnviarValidacaoEmail(email))
                return 0; //Sucesso
            else
                return 1; //"O e-mail informado não foi localizado.
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1; //Exceção
        }
    }
}
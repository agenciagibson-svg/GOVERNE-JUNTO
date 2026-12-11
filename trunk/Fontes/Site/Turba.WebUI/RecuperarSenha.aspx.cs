using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RecuperarSenha : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null)
            Response.Redirect("~/Default.aspx");
        if (!Turba.BLL.Performance.Cache.FileCacheControler.DeveExecutarPageLoad(this))
            return;

        ltrRecuperarSenhaJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/RecuperarSenha.js")).LastWriteTime.Ticks.ToString();
    }

    protected override void Render(HtmlTextWriter writer)
    {
        Turba.BLL.Performance.Cache.FileCacheControler.VerificarFileCacheControlRender(this, writer, base.Render);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static int EnviarNovaSenha(string email)
    {
        try
        {
            if (new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().RecuperarSenha(email))
                return 0; //Sucesso
            else
                return 1; //O e-mail não foi encontrado
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1; //Exceção
        }
    }
}
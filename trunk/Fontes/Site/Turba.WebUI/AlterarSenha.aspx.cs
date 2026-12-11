using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AlterarSenha : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrAlterarSenhaJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/AlterarSenha.js")).LastWriteTime.Ticks.ToString();
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string AlterarASenha(string senha, string novaSenha, string confirmaSenha)
    {
        if (novaSenha != confirmaSenha)
            return "A nova senha não confere com a confirmação de nova senha.";
        return new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().AlterarSenha(senha, novaSenha);
    }

}
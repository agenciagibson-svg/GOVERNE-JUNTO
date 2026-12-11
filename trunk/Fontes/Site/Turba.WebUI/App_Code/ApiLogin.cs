using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Summary description for FacebookWS
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.Web.Script.Services.ScriptService]
public class ApiLoginWS : System.Web.Services.WebService {

    public ApiLoginWS() { }

    [System.Web.Services.WebMethod(false)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public int VerificarLoginFacebook(string state, string code)
    {
        if (Convert.ToInt32(state.Split(',')[0]) != (int)Turba.BLL.Autenticacao.TipoLogin.Facebook)
            return -1;
        return Turba.BLL.Autenticacao.BLLUsuarioPersistencia.LoginFacebook(Convert.ToInt32(state.Split(',')[1]), code);
    }

    [System.Web.Services.WebMethod(false)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public int VerificarLoginGoogleAccounts(string state, string access_token, string token_type, int expires_in)
    {
        if (Convert.ToInt32(state.Split(',')[0]) != (int)Turba.BLL.Autenticacao.TipoLogin.GoogleAccount)
            return -1;
        return Turba.BLL.Autenticacao.BLLUsuarioPersistencia.LoginGoogleAccounts(Convert.ToInt32(state.Split(',')[1]), access_token);
    }

    [System.Web.Services.WebMethod(false)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public int Logar(string email, string senha)
    {
        try
        {
            return Turba.BLL.Autenticacao.BLLUsuarioPersistencia.Login(email, senha);
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1;
        }
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public int MudarCidade(int cidade)
    {
        try
        {
            Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada = cidade;
            return 0;
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1;
        }
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public int Deslogar()
    {
        try
        {
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null)
                Turba.BLL.Autenticacao.Usuario.UsuarioAtual.Deslogar();
            return 0;
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1;
        }
    }

    [System.Web.Services.WebMethod(false)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public int DefinirAccessCodeYoutube(string code)
    {
        try
        {
            Turba.BLL.Utilitarios.Youtube.SetAccessCode(code);
            return 0;
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1;
        }
    }
}

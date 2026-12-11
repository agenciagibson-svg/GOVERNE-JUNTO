using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Summary description for Mobile
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class Mobile : System.Web.Services.WebService
{

    public Mobile()
    {
        //InitializeComponent(); 
    }

    [WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public JsonReturnObject Login(string email, string senha)
    {
        JsonReturnObject response = new JsonReturnObject();

        using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
        {
            try
            {
                string hashResponse = bllUsuario.LoginMobile(email, senha);
                response.Status = 200;
                response.Data = hashResponse;
            }
            catch (Exception ex)
            {
                response.Status = 500;
                response.Data = ex.Message;
            }
        }

        return response;
    }

    [WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public void SalvarPosicoes(Turba.DAO.Ajax.LocalizacaoUsuario[] posicoes, string hashMobile, int idTrecho)
    {
        using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
        {
            Turba.DAO.Usuario_Tb usuarioTb = bllUsuario.GetByHashMobile(hashMobile);
            if (usuarioTb != null)
            {
                for (int i = 0; i < posicoes.Length; i++)
                    posicoes[i].IdUsuario = usuarioTb.IdUsuario;
                bllUsuario.InserirPosicoes(posicoes, idTrecho);
            }
        }
    }

    [WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public bool LoginActive(string hashMobile)
    {
        using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
        {
            Turba.DAO.Usuario_Tb usuarioTb = bllUsuario.GetByHashMobile(hashMobile);
            if (usuarioTb == null)
                return false;
            return usuarioTb.DtExpiracaoLoginMobile.Value > DateTime.Now;
        }
    }

    [WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public JsonReturnObject CriarNovoTrecho(string hashLogin)
    {
        JsonReturnObject response = new JsonReturnObject();
        using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
        {
            Turba.DAO.Usuario_Tb usuarioTb = bllUsuario.GetByHashMobile(hashLogin);
            if (usuarioTb == null)
            {
                response.Status = 900;
                response.Data = "Usuário não encontrado.";
            }
            else
            {
                using (Turba.BLL.Autenticacao.BLLLocalizacaoTrecho bllTrecho = new Turba.BLL.Autenticacao.BLLLocalizacaoTrecho())
                {
                    try
                    {
                        int idTrecho = bllTrecho.CriarNovoTrecho(usuarioTb.IdUsuario);
                        response.Status = 200;
                        response.Data = idTrecho;
                    }
                    catch (Exception ex)
                    {
                        response.Status = 500;
                        response.Data = ex.Message;
                    }
                }
            }
        }
        return response;
    }
}

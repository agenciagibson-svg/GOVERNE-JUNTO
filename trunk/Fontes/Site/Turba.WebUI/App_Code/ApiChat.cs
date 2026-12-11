using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Summary description for ApiChat
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class ApiChat : System.Web.Services.WebService
{

    public ApiChat()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string HelloWorld()
    {
        return "Hello World";
    }

    public IList<Turba.BLL.Utilitarios.BLLChat.ChatMessageList> GetMessageList()
    {
        return null;
    }

    [WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public JsonReturnObject GetMensagensUsuarioLogado()
    {
        JsonReturnObject jro = new JsonReturnObject()
        {
            Status = 400
        };
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
        {
            jro.Status = 222;
            jro.Data = "Você deve estar conectado para poder enviar uma mensagem.";
            return jro;
        }

        try
        {
            int idUsuario = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
            jro.Data = new Turba.BLL.Utilitarios.BLLChat().RecuperaListaDeMensagens(idUsuario, buscaLidas: false);
            jro.Status = 200;
        }
        catch (Exception ex)
        {
            jro.Status = 559;
            jro.Data = ex.Message;
        }

        return jro;
    }

    [WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public JsonReturnObject EnviarMensagem(int idUsuarioPara, string mensagem)
    {
        JsonReturnObject jro = new JsonReturnObject()
        {
            Status = 400
        };
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
        {
            jro.Status = 222;
            jro.Data = "Você deve estar conectado para poder enviar uma mensagem.";
            return jro;
        }

        using (Turba.BLL.Utilitarios.BLLChat bllChat = new Turba.BLL.Utilitarios.BLLChat())
        {
            try
            {
                int idUsuarioDe = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
                jro.Data = new Turba.BLL.Utilitarios.BLLChat().CadastrarMensagem(idUsuarioDe, idUsuarioPara, mensagem);
                jro.Status = ((string)jro.Data).Length == 0 ? 200 : 550;
            }
            catch (Exception ex)
            {
                jro.Data = ex.Message;
                jro.Status = 555;
            }
        }
        return jro;
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ReenviarEmail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string ReenviarEmailConfirmacao(string email)
    {
        if (!Turba.BLL.Utilitarios.Validacao.ValidarEmail(email))
            return "E-mail fornecido não é válido.";


        Turba.DAO.Usuario_Tb usuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetByEmail(email, Turba.BLL.Autenticacao.TipoLogin.Turba);

        if (usuario != null)
        {
            if (usuario.FlEmailConfirmado != null && usuario.FlEmailConfirmado.Value == true)
            {
                return "Seu e-mail já foi confirmado anteriormente.\nVocê pode fazer o login normalmente.";
            }
            else
            {
                if (new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().EnviarValidacaoEmail(email))
                {
                    return "";
                }
                else
                {
                    return "E-mail não localizado.";
                }
            }

        }
        else
        {
            return "E-mail não localizado.";
        }
    }
}
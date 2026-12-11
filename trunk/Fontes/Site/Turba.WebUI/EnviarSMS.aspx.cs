using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EnviarSMS : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        telefonesInput.Attributes.Add("multiple", "multiple");
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null
            || !new Turba.BLL.Autenticacao.TipoUsuario[]
            {
                Turba.BLL.Autenticacao.TipoUsuario.Master,
                Turba.BLL.Autenticacao.TipoUsuario.Politico
            }.Contains(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario))
        {
            Response.Redirect("~/Default.aspx");
        }
        int? idUsuarioPolitico = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico;
        ddlGruposEleitor.Items.Clear();
        ddlGruposEleitor.DataSource = new Turba.BLL.Eleitor.BLLGrupoEleitor().GetGrupos(idUsuarioPolitico, null, null, null, Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.Nenhum);
        ddlGruposEleitor.DataBind();
        ddlGruposEleitor.Items.Insert(0, new ListItem("Selecione um grupo", ""));

        int idUsuario = 0;
        if (Request.QueryString["id"] != null && Int32.TryParse(Request.QueryString["id"].ToString(), out idUsuario))
        {
            Turba.DAO.Usuario_Tb usuarioTb = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(idUsuario);
            if (usuarioTb != null)
            {
                if (!string.IsNullOrWhiteSpace(usuarioTb.DsTelefone))
                {
                    string telefone = usuarioTb.DsTelefone.Replace("(", "").Replace(")", "").Replace(" ", "").Replace("-", "");
                    string nome = usuarioTb.DsNome;
                    telefonesInput.Items.Insert(0, new ListItem(string.Format("{0},{1}", telefone, nome), string.Format("{0} - {1}", telefone, nome)));
                }
            }
        }

    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static JsonReturnObject EnviarMensagens(string mensagem, Turba.DAO.DestinatarioSms[] destinatarios)
    {
        JsonReturnObject jro = new JsonReturnObject();
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
        {
            jro.Data = "Usuário não conectado.";
            jro.Status = 400;
            return jro;
        }
        try
        {
            jro.Status = 200;
            jro.Data = "OK";
            new Turba.BLL.Sms.BLLSms().CadastrarEnvioSms(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario, mensagem, destinatarios);
        }
        catch (Exception ex)
        {
            jro.Status = 500;
            jro.Data = ex.Message + (ex.InnerException != null ? "\n" + ex.InnerException.Message : "");
        }
        return jro;
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static JsonReturnObject RecuperaEleitores(int idGrupoEleitor, string[] jaSelecionados)
    {
        JsonReturnObject jro = new JsonReturnObject();
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
        {
            jro.Data = "Usuário não conectado.";
            jro.Status = 400;
            return jro;
        }
        try
        {
            jro.Status = 200;
            jro.Data = new Turba.BLL.Eleitor.BLLEleitor()
                .GetEleitoresComTelefone(idGrupoEleitor, jaSelecionados)
                .Select(p => new Turba.DAO.EleitorCompleto()
                {
                    DsNome = p.DsNome,
                    DsTelefone = p.DsTelefone.Replace("(", "").Replace(")", "").Replace(" ", "").Replace("-", ""),
                    DsEmail = p.DsEmail
                })
                .OrderBy(p => p.DsNome)
     
                .ToList();
        }
        catch (Exception ex)
        {
            jro.Status = 500;
            jro.Data = ex.InnerException.Message;
        }
        return jro;
    }

}
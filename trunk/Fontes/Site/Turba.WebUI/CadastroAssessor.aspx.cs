using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CadastroAssessor : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            Response.Redirect("~/Default.aspx");
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master &&
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.ChefeGabinete &&
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Politico)
            Response.Redirect("~/Default.aspx");

        ddlEstado.Items.Clear();
        ddlEstado.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAll();
        ddlEstado.DataValueField = "CdUF";
        ddlEstado.DataTextField = "DsUF";
        ddlEstado.DataBind();
        ddlEstado.Items.Insert(0, new ListItem("Selecione um estado", ""));
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static JsonReturnObject CadastrarAssessor(string apelido, string cdUf, string cep, string complemento,
            string cpf, string dtNascimento, string email, string endereco, int? idBairro, int? idCidade,
            string nome, string numero, string rg, string senha, string telefone)
    {
        JsonReturnObject jro = new JsonReturnObject()
        {
            Status = 500,
            Data = "Objeto criado."
        };

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
        {
            jro.Status = 100;
            jro.Data = "Você precisa estar logado para realizar esta ação.";
            return jro;
        }

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Politico)
        {
            jro.Status = 200;
            jro.Data = "Você não tem permissão para realizar esta ação.";
            return jro;
        }

        try
        {
            DateTime? dataNascimento = null;
            if(!string.IsNullOrWhiteSpace(dtNascimento))
                dataNascimento = (DateTime?)DateTime.Parse(dtNascimento);
            Turba.DAO.Usuario_Tb usuarioGravacao = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia()
            .CadastrarAssessor(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico.Value,
            apelido, cdUf, cep, complemento, cpf, dataNascimento, email, endereco, idBairro, idCidade, nome, numero, rg, senha, telefone);
            if (usuarioGravacao != null)
                jro.Status = 200;
            jro.Data = "Gravado com sucesso";
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            jro.Status = 500;
            jro.Data = ex.Message + (ex.InnerException != null ? "\n" + ex.InnerException.Message : "");
        }

        return jro;
    }

}
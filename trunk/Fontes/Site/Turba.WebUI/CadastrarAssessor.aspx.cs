using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CadastrarAssessor : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            Response.Redirect("~/Default.aspx");
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master &&
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.ChefeGabinete &&
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Politico)
            Response.Redirect("~/Default.aspx");

        int idUsuario = 0;

        PreencheEstado();

        if (Request.QueryString["id"] != null && Request.QueryString["id"].ToString() != "" && Int32.TryParse(Request.QueryString["id"].ToString(), out idUsuario))
        {
            //Edição
            Turba.DAO.Usuario_Tb usuarioSelecionado = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(idUsuario);
            if (usuarioSelecionado != null && usuarioSelecionado.IdUsuarioPoliticoAssessor != null)
            {
                Turba.DAO.UsuarioPolitico_Tb usuarioPolitico = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetById(usuarioSelecionado.IdUsuarioPoliticoAssessor.Value);
                if (usuarioPolitico == null)
                {
                    Response.Redirect("~/ListarmAssessores.aspx");
                }
                else
                {
                    //Descubro a cidade de atuação do Vereador
                    Turba.DAO.Cidade_Tb cidadeAtuacaoVereador = new Turba.BLL.Cadastro.BLLCidade().GetById(usuarioPolitico.Prefeitura_Tb.IdCidade);
                    if (cidadeAtuacaoVereador == null)
                        Response.Redirect("~/ListarmAssessores.aspx");
                    Turba.DAO.UF_Tb estadoAtuacaoVereador = cidadeAtuacaoVereador.UF_Tb;
                    if (estadoAtuacaoVereador == null)
                        Response.Redirect("~/ListarmAssessores.aspx");

                    //Preenche os dados todos
                    ddlEstado.Items.FindByValue(estadoAtuacaoVereador.CdUF).Selected = true;

                    //Preenche as cidades
                    ddlCidade.Items.Clear();
                    ddlCidade.DataSource = new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(estadoAtuacaoVereador.CdUF);
                    ddlCidade.DataBind();
                    ddlCidade.Items.Insert(0, new ListItem("Selecione uma cidade", ""));
                    ddlCidade.Items.FindByValue(cidadeAtuacaoVereador.IdCidade.ToString()).Selected = true;

                    //Preenche os vereadores desta cidade
                    ddlVereador.Items.Clear();
                    ddlVereador.DataSource = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetUsuarioPoliticoPorCidade(cidadeAtuacaoVereador.IdCidade);
                    ddlVereador.DataBind();
                    ddlVereador.Items.Insert(0, new ListItem("Selecione um vereador", ""));
                    ddlVereador.Items.FindByValue(usuarioSelecionado.IdUsuarioPoliticoAssessor.Value.ToString()).Selected = true;
                }
            }
        }
        else
        {
            Response.Redirect("~/ListarAssessores.aspx");
        }
    }

    public void PreencheEstado()
    {
        ddlEstado.Items.Clear();
        ddlEstado.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAll();
        ddlEstado.DataBind();
        ddlEstado.Items.Insert(0, new ListItem("Selecione um estado", ""));
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<Cidade> RetornaCidades(string cdUf)
    {
        return new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(cdUf).Select(p => new Cidade()
        {
            DsNome = p.DsNome,
            IdCidade = p.IdCidade.ToString()
        }).ToList();
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<Vereador> RetornaVereadores(int idCidade)
    {
        return new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetAllPorCidade(idCidade).Select(p => new Vereador()
        {
            DsNome = p.Usuario_Tb.DsNome,
            IdUsuarioPolitico = p.IdUsuarioPolitico.ToString()
        }).ToList();
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet=false, ResponseFormat=System.Web.Script.Services.ResponseFormat.Json)]
    public static string SalvarAssessor(int idUsuario, int? idPolitico)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            return "Você estar logado para realizar esta operação.";

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master)
            return "Você não tem permissão para executar esta ação.";

        using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
        {
            Turba.DAO.Usuario_Tb usuarioTb = bllUsuario.GetById(idUsuario);
            if (usuarioTb == null)
                return "Usuário não encontrado com esta ID.";
            try
            {
                usuarioTb.IdUsuarioPoliticoAssessor = idPolitico;
                bllUsuario.Gravar(usuarioTb);
                return "";
            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                return ex.Message;
            }
        }
    }

    public class Cidade
    {
        public string IdCidade;
        public string DsNome;
    }

    public class Vereador
    {
        public string IdUsuarioPolitico;
        public string DsNome;
    }
}
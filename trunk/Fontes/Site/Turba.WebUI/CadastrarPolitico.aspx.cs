using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CadastrarPolitico : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrVCadastrarPoliticoJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/CadastrarPolitico.js")).LastWriteTime.Ticks.ToString();

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null ||
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master)
        {
            Response.Redirect("~/Default.aspx");
        }

        if (!IsPostBack)
        {
            ddlEstado.Items.Clear();
            ddlEstado.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAll();
            ddlEstado.DataValueField = "CdUF";
            ddlEstado.DataTextField = "DsUF";
            ddlEstado.DataBind();
            ddlEstado.Items.Insert(0, new ListItem("Selecione um estado", ""));

            ddlCidade.Items.Clear();
            if (Request.QueryString["id"] != null)
            {
                int id = Convert.ToInt32(Request.QueryString["id"]);
                Turba.DAO.UsuarioPolitico_Tb usuarioTb = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetById(id);
                if (usuarioTb == null) Response.Redirect("~/PainelAdmin.aspx");

                ddlEstado.Items.FindByValue(usuarioTb.Cidade_Tb.CdUF).Selected = true;

                ddlCidade.DataSource = new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(usuarioTb.Cidade_Tb.CdUF);
                ddlCidade.DataValueField = "IdCidade";
                ddlCidade.DataTextField = "DsNome";
                ddlCidade.DataBind();
                ddlCidade.Items.FindByValue(usuarioTb.IdCidadeNatal.ToString()).Selected = true;

                txtEmail.Value = usuarioTb.Usuario_Tb.DsEmail;
                txtNomeUsuario.Value = usuarioTb.Usuario_Tb.DsNome + (usuarioTb.Usuario_Tb.FlTipoLogin == (int)Turba.BLL.Autenticacao.TipoLogin.Facebook ? " (Facebook)" : usuarioTb.Usuario_Tb.FlTipoLogin == (int)Turba.BLL.Autenticacao.TipoLogin.GoogleAccount ? " (Google)" : "");
                txtId.Value = usuarioTb.Usuario_Tb.IdUsuario.ToString();
                txtPartidoPolitico.Value = usuarioTb.PartidoPolitico_Tb.DsSigla + " - " + usuarioTb.PartidoPolitico_Tb.DsNome;
                txtIdPartidoPolitico.Value = usuarioTb.PartidoPolitico_Tb.IdPartidoPolitico.ToString();
                txtSitePessoal.Value = usuarioTb.DsSitePessoal;
                txtPrefeitura.Value = usuarioTb.Prefeitura_Tb.DsNome;
                txtIdPrefeitura.Value = usuarioTb.IdPrefeitura.ToString();

                rptEscritorioPolitico.DataSource = usuarioTb.EscritorioPolitico_Tb.ToList();
                rptEscritorioPolitico.DataBind();

                rptGabinete.DataSource = usuarioTb.GabinetePolitico_Tb.ToList();
                rptGabinete.DataBind();

                rptTelefones.DataSource = usuarioTb.TelefonePolitico_Tb.ToList();
                rptTelefones.DataBind();

                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "VarIdUsuarioAtual", "var idUsuarioPoliticoAtual = '" + usuarioTb.IdUsuarioPolitico.ToString() + "';", true);
            }
            else
            {
                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "VarIdUsuarioAtual", "var idUsuarioPoliticoAtual = null;", true);
            }

            ddlCidade.Items.Insert(0, new ListItem("Selecione um estado primeiro", ""));
        }

    }

    public class UsuarioPolitico
    {
        public string Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<UsuarioPolitico> FiltrarUsuarios(string nomeFiltro, int take)
    {
        return new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetPoliticosComFiltro(nomeFiltro, take)
            .Select(p => new UsuarioPolitico() { Email = p.DsEmail, Id = p.IdUsuario.ToString(), Nome = p.DsNome + (p.FlTipoLogin == (int)Turba.BLL.Autenticacao.TipoLogin.Turba ? "" : p.FlTipoLogin == (int)Turba.BLL.Autenticacao.TipoLogin.Facebook ? " (Facebook)" : " (Google)") }).ToList();
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<UsuarioPolitico> FiltroPartidoPolitico(string busca, int take)
    {
        return new Turba.BLL.Cadastro.BLLPartidoPolitico().GetPartidosPorFiltro(busca, take).Select(p => new UsuarioPolitico() { Id = p.IdPartidoPolitico.ToString(), Nome = p.DsSigla + " - " + p.DsNome }).ToList();
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<UsuarioPolitico> FiltroPrefeitura(string busca, int take)
    {
        return new Turba.BLL.Cadastro.BLLPrefeitura().GetByFiltro(busca, take).Select(p => new UsuarioPolitico() { Id = p.IdPrefeitura.ToString(), Nome = p.DsNome }).ToList();
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<Cidade> BuscaCidades(string CdUF)
    {
        return new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(CdUF).Select(p => new Cidade() { IdCidade = p.IdCidade.ToString(), DsCidade = p.DsNome }).ToList();
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string Cadastrar(int? idUsuarioPolitico, int idUsuario, int idPartidoPolitico, int idPrefeitura, string flTipoPolitico, string sitePessoal, int idCidadeNatal, Turba.BLL.Cadastro.BLLUsuarioPolitico.TelefonePoliticoPost[] arrayTelefone, Turba.BLL.Cadastro.BLLUsuarioPolitico.GabinetePoliticoPost[] arrayGabinete, Turba.BLL.Cadastro.BLLUsuarioPolitico.EscritorioPoliticoPost[] arrayEscritorio)
    {

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            return "Você deve estar logado para realizar esta ação";

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master)
            return "Apenas administradores podem cadastrar políticos";

        Turba.DAO.UsuarioPolitico_Tb usuarioTb;
        using (Turba.BLL.Cadastro.BLLUsuarioPolitico bllPolitico = new Turba.BLL.Cadastro.BLLUsuarioPolitico())
        {
            if (idUsuarioPolitico != null)
            {
                usuarioTb = bllPolitico.GetById(idUsuarioPolitico.Value);
            }
            else
            {
                usuarioTb = new Turba.DAO.UsuarioPolitico_Tb();
            }

            usuarioTb.IdUsuario = idUsuario;
            usuarioTb.IdPartidoPolitico = idPartidoPolitico;
            usuarioTb.FlTipoPolitico = flTipoPolitico;
            usuarioTb.DsSitePessoal = sitePessoal;
            usuarioTb.IdCidadeNatal = idCidadeNatal;
            usuarioTb.IdPrefeitura = idPrefeitura;

            bllPolitico.Salvar(usuarioTb, arrayTelefone, arrayGabinete, arrayEscritorio);
        }


        return "";
    }

    public class Cidade
    {
        public string IdCidade { get; set; }
        public string DsCidade { get; set; }
    }

}
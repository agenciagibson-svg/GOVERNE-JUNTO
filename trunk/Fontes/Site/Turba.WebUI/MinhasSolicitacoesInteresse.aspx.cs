using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Collections;

public partial class MinhasSolicitacoesInteresse : FormBase, IHttpHandler, IPaginaPesquisa
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //Verifica se o usuário esta logado
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
        {
            Response.Redirect("~/Default.aspx");
        }

        ltrUtilitarioJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Utilitario.js")).LastWriteTime.Ticks.ToString();
        ltrMinhasSolicitacoesInteresseJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/MinhasSolicitacoesInteresse.js")).LastWriteTime.Ticks.ToString();

        if (!IsPostBack)
        {
            PopularSegmento();
            PopularEstado();
            PopularCidade();
            PopularBairro();

            txtTitulo.Value = Request.QueryString["titulo"];
            if (!string.IsNullOrWhiteSpace(Request.QueryString["situacao"]))
                ddlSituacao.Items.FindByValue(Request.QueryString["situacao"]).Selected = true;
        }
    }

    private bool PopularDropDownListOrdernacao(System.Web.UI.WebControls.DropDownList dropDownList)
    {
        dropDownList.Items.Clear();
        dropDownList.Items.Add(new ListItem("Titulo (crescente)", Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.TituloC.ToString()));
        dropDownList.Items.Add(new ListItem("Titulo (decrescente)", Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.TituloD.ToString()));
        dropDownList.Items.Add(new ListItem("Mais novos", Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.DataD.ToString()));
        dropDownList.Items.Add(new ListItem("Mais antigos", Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.DataC.ToString()));
        dropDownList.Items.Add(new ListItem("Local (crescente)", Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.LocalC.ToString()));
        dropDownList.Items.Add(new ListItem("Local (decrescente)", Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.LocalD.ToString()));
        dropDownList.Items.Add(new ListItem("Segmento (crescente)", Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.SegmentoC.ToString()));
        dropDownList.Items.Add(new ListItem("Segmento (decrescente)", Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.SegmentoD.ToString()));

        return true;
    }

    public void PopularSegmento()
    {
        IList<Turba.DAO.Segmento_Tb> listaSegmento = new Turba.BLL.Cadastro.BLLSegmento().GetAll().ToList();
        ddlSegmento.DataSource = listaSegmento;
        ddlSegmento.DataTextField = "DsSegmento";
        ddlSegmento.DataValueField = "IdSegmento";
        ddlSegmento.DataBind();
        ddlSegmento.Items.Insert(0, new ListItem("Todos", ""));

        if (!string.IsNullOrWhiteSpace(Request.QueryString["segmento"]))
            ddlSegmento.Items.FindByValue(Request.QueryString["segmento"]).Selected = true;
    }

    public void PopularEstado()
    {
        IList<Turba.DAO.UF_Tb> listaUf = new Turba.BLL.Cadastro.BLLEstado().GetAll();
        ddlEstado.DataSource = listaUf;
        ddlEstado.DataTextField = "DsUF";
        ddlEstado.DataValueField = "CdUF";
        ddlEstado.DataBind();
        ddlEstado.Items.Insert(0, new ListItem("Todos", ""));

        if (!string.IsNullOrWhiteSpace(Request.QueryString["uf"]))
            ddlEstado.Items.FindByValue(Request.QueryString["uf"]).Selected = true;
    }

    public void PopularCidade()
    {
        if (!string.IsNullOrWhiteSpace(Request.QueryString["uf"]))
        {
            IList<Turba.DAO.Cidade_Tb> listaCidade = new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(Request.QueryString["uf"]);
            ddlCidade.DataSource = listaCidade;
            ddlCidade.DataTextField = "DsNome";
            ddlCidade.DataValueField = "IdCidade";
            ddlCidade.DataBind();
            ddlCidade.Items.Insert(0, new ListItem("Todas", ""));

            if (!string.IsNullOrWhiteSpace(Request.QueryString["cidade"]))
                ddlCidade.Items.FindByValue(Request.QueryString["cidade"]).Selected = true;
        }
    }

    public void PopularBairro()
    {
        if (!string.IsNullOrWhiteSpace(Request.QueryString["cidade"]))
        {
            IList<Turba.DAO.Bairro_Tb> listaBairro = new Turba.BLL.Comparador.BLLBairro().GetAllAtivosPorCidade(Convert.ToInt32(Request.QueryString["cidade"]));
            ddlBairro.DataSource = listaBairro;
            ddlBairro.DataTextField = "DsNome";
            ddlBairro.DataValueField = "IdBairro";
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Todos", ""));

            if (!string.IsNullOrWhiteSpace(Request.QueryString["bairro"]))
                ddlBairro.Items.FindByValue(Request.QueryString["bairro"]).Selected = true;
        }
    }

    public Repeater PopularGrid()
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            Response.End();

        string dsTitulo = Request.QueryString["titulo"];
        int? idSituacao = ((!string.IsNullOrWhiteSpace(Request.QueryString["situacao"])) ? (int?)Convert.ToInt32(Request.QueryString["situacao"]) : null);
        int? idSegmento = ((!string.IsNullOrWhiteSpace(Request.QueryString["segmento"])) ? (int?)Convert.ToInt32(Request.QueryString["segmento"]) : null);
        string cdUF = ((!string.IsNullOrWhiteSpace(Request.QueryString["uf"])) ? Request.QueryString["uf"] : null);
        int? idCidade = ((!string.IsNullOrWhiteSpace(Request.QueryString["cidade"])) ? (int?)Convert.ToInt32(Request.QueryString["cidade"]) : null);
        int? idBairro = ((!string.IsNullOrWhiteSpace(Request.QueryString["bairro"])) ? (int?)Convert.ToInt32(Request.QueryString["bairro"]) : null);
        Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta order = ((!string.IsNullOrWhiteSpace(Request.QueryString["order"])) ? (Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta)Enum.Parse(typeof(Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta), Request.QueryString["order"]) : Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.DataD);

        //Popula o grid com os dados de paginação, etc
        using (Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao())
        {
            WebControlBind.TotalRegistros = bllSolicitacao.GetQuantitySolicitacoesByInteresse(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario, dsTitulo, idSituacao, idSegmento, cdUF, idCidade, idBairro, false);
            IList<Turba.DAO.SolicitacaoCompleta> solicitacaoList = bllSolicitacao.GetSolicitacoesByInteresse(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario, dsTitulo, idSituacao, idSegmento, cdUF, idCidade, idBairro, false, order, WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
            WebControlBind.RepeaterBind<Turba.DAO.SolicitacaoCompleta>(rptMinhasSolicitacoesInteresse, solicitacaoList, WebControlBind.PaginaAtual, WebControlBind.QtdRegistrosPagina, WebControlBind.TotalRegistros, null, PopularDropDownListOrdernacao, null);
        }

        rptMinhasSolicitacoesInteresse.Visible = rptMinhasSolicitacoesInteresse.Items.Count > 0;

        return rptMinhasSolicitacoesInteresse;
    }


    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<Turba.BLL.Cadastro.DDLCidade> RetornaCidades(string _Estado)
    {
        return new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstadoDdl(_Estado);
    }


    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<Turba.BLL.Comparador.DDLBairro> RetornaBairros(int _IdCidade)
    {
        return new Turba.BLL.Comparador.BLLBairro().GetAllAtivosPorEstadoDdl(_IdCidade);

    }
}
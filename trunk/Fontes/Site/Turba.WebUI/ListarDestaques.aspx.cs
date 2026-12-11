using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ListarDestaques : FormBase, IHttpHandler, IPaginaPesquisa
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null ||
            (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master &&
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Politico &&
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.ChefeGabinete))
        {
            Response.Redirect("~/Default.aspx");
        }

        //popular estados
        ddlEstado.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAllComDestaque();
        ddlEstado.DataTextField = "DsUF";
        ddlEstado.DataValueField = "CdUF";
        ddlEstado.DataBind();
        ddlEstado.Items.Insert(0, new ListItem("Selecione um estado", ""));

        ddlCidade.Items.Clear();
        ddlCidade.Items.Insert(0, new ListItem("Selecione um estado primeiro", ""));

    }

    private bool PopularDropDownListOrdernacao(System.Web.UI.WebControls.DropDownList dropDownList)
    {
        dropDownList.Items.Clear();

        dropDownList.Items.Add(new ListItem("Sem Ordenação", Turba.BLL.Cadastro.OrdemDestaque.Nenhum.ToString()));

        dropDownList.Items.Add(new ListItem("ID (Crescente)", Turba.BLL.Cadastro.OrdemDestaque.IdC.ToString()));
        dropDownList.Items.Add(new ListItem("ID (Decrescente)", Turba.BLL.Cadastro.OrdemDestaque.IdD.ToString()));

        dropDownList.Items.Add(new ListItem("Título (Crescente)", Turba.BLL.Cadastro.OrdemDestaque.TituloC.ToString()));
        dropDownList.Items.Add(new ListItem("Título (Decrescente)", Turba.BLL.Cadastro.OrdemDestaque.TituloD.ToString()));

        dropDownList.Items.Add(new ListItem("Cidade (Crescente)", Turba.BLL.Cadastro.OrdemDestaque.CidadeC.ToString()));
        dropDownList.Items.Add(new ListItem("Cidade (Decrescente)", Turba.BLL.Cadastro.OrdemDestaque.CidadeD.ToString()));

        dropDownList.Items.Add(new ListItem("Dt. Entrada (Crescente)", Turba.BLL.Cadastro.OrdemDestaque.EntradaC.ToString()));
        dropDownList.Items.Add(new ListItem("Dt. Entrada (Decrescente)", Turba.BLL.Cadastro.OrdemDestaque.EntradaD.ToString()));

        dropDownList.Items.Add(new ListItem("Dt. Saída (Crescente)", Turba.BLL.Cadastro.OrdemDestaque.SaidaC.ToString()));
        dropDownList.Items.Add(new ListItem("Dt. Saída (Decrescente)", Turba.BLL.Cadastro.OrdemDestaque.SaidaD.ToString()));

        //dropDownList.Items.Add(new ListItem("Usuário (Crescente)", Turba.BLL.Cadastro.OrdemDestaque.UsuarioC.ToString()));
        //dropDownList.Items.Add(new ListItem("Usuário (Decrescente)", Turba.BLL.Cadastro.OrdemDestaque.UsuarioD.ToString()));

        return true;
    }

    public Repeater PopularGrid()
    {

        string strBusca = Request.QueryString["strBusca"] != null ? Request.QueryString["strBusca"].ToString() : null;
        DateTime? dtEntrada = null, dtSaida = null;
        DateTime dtTemp;
        if (Request.QueryString["dtEntrada"] != null && !string.IsNullOrWhiteSpace(Request.QueryString["dtEntrada"].ToString()) && DateTime.TryParse(Request.QueryString["dtEntrada"].ToString(), out dtTemp))
            dtEntrada = (DateTime?)dtTemp;

        if (Request.QueryString["dtSaida"] != null && !string.IsNullOrWhiteSpace(Request.QueryString["dtSaida"].ToString()) && DateTime.TryParse(Request.QueryString["dtSaida"].ToString(), out dtTemp))
            dtSaida = (DateTime?)dtTemp;
        string cdUf = Request.QueryString["cdUf"] != null && Request.QueryString["cdUf"].ToString() != "" ? Request.QueryString["cdUf"].ToString() : null;
        int? idCidade = Request.QueryString["idCidade"] != null && !string.IsNullOrWhiteSpace(Request.QueryString["idCidade"].ToString()) ? (int?)Convert.ToInt32(Request.QueryString["idCidade"].ToString()) : null;
        Turba.BLL.Cadastro.OrdemDestaque ordem = Request.QueryString["order"] != null && Request.QueryString["order"].ToString() != "" ? (Turba.BLL.Cadastro.OrdemDestaque)Enum.Parse(typeof(Turba.BLL.Cadastro.OrdemDestaque), Request.QueryString["order"].ToString()) : Turba.BLL.Cadastro.OrdemDestaque.Nenhum;

        using (Turba.BLL.Cadastro.BLLDestaque bllDestaque = new Turba.BLL.Cadastro.BLLDestaque())
        {
            IList<Turba.DAO.Destaque_Tb> lista = bllDestaque.GetDestaquesPorFiltro(strBusca, dtEntrada, dtSaida, cdUf, idCidade, ordem, WebControlBind.PaginaAtual*WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
            WebControlBind.TotalRegistros = bllDestaque.GetQuantityByQuery(strBusca, dtEntrada, dtSaida, cdUf, idCidade, ordem);
            WebControlBind.RepeaterBind<Turba.DAO.Destaque_Tb>(rptDestaques, lista, WebControlBind.PaginaAtual, WebControlBind.QtdRegistrosPagina, WebControlBind.TotalRegistros, null, PopularDropDownListOrdernacao, null);
        }

        return rptDestaques;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static AjaxHelper RecuperaCidades(string CDUf)
    {
        AjaxHelper ajaxHelper = new AjaxHelper();
        if (CDUf.Length != 2)
        {
            ajaxHelper.StatusCode = "1";
            ajaxHelper.Data = "Código do estado inválido.";
        }
        else
        {
            IList<AjaxCidadeHelper> cidades = null;
            //tento encontrar as cidades para este estado
            using (Turba.BLL.Cadastro.BLLCidade bllCidade = new Turba.BLL.Cadastro.BLLCidade())
            {
                cidades = bllCidade.GetAllAtivosPorEstadoEComDestaque(CDUf)
                    .Select(p => new AjaxCidadeHelper() { IdCidade = p.IdCidade.ToString(), DsNome = p.DsNome })
                    .ToList();
            }
            if (cidades.Count > 0)
            {
                ajaxHelper.StatusCode = "0";
                ajaxHelper.Data = cidades;
            }
            else
            {
                ajaxHelper.StatusCode = "1";
                ajaxHelper.Data = "Não foi possível localizar nenhuma cidade para o estado selecionado.";
            }
        }
        return ajaxHelper;
    }

    public class AjaxHelper
    {
        public string StatusCode { get; set; }
        public object Data { get; set; }
    }

    class AjaxCidadeHelper
    {
        public string IdCidade { get; set; }
        public string DsNome { get; set; }
    }

    class AjaxBairroHelper
    {
        public string IdBairro { get; set; }
        public string DsBairro { get; set; }
    }

}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SolicitacoesAprovacao : FormBase, IHttpHandler, IPaginaPesquisa
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrUtilitarioJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Utilitario.js")).LastWriteTime.Ticks.ToString();
        ltrSolicitacoesAprovacaoJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/SolicitacoesAprovacao.js")).LastWriteTime.Ticks.ToString();

        if (!IsPostBack)
        {
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master)
                Response.Redirect("~/Default.aspx");

            PopularSegmento();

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
        //Segmento
        IList<Turba.DAO.Segmento_Tb> listaSegmento = new Turba.BLL.Cadastro.BLLSegmento().GetAll().ToList();
        ddlSegmento.DataSource = listaSegmento;
        ddlSegmento.DataTextField = "DsSegmento";
        ddlSegmento.DataValueField = "IdSegmento";
        ddlSegmento.DataBind();
        ddlSegmento.Items.Insert(0, new ListItem("Todos", ""));

        if (!string.IsNullOrWhiteSpace(Request.QueryString["segmento"]))
            ddlSegmento.Items.FindByValue(Request.QueryString["segmento"]).Selected = true;
    }

    public Repeater PopularGrid()
    {
        string dsTitulo = Request.QueryString["titulo"];
        int? idSituacao = ((!string.IsNullOrWhiteSpace(Request.QueryString["situacao"])) ? (int?)Convert.ToInt32(Request.QueryString["situacao"]) : null);
        int? idSegmento = ((!string.IsNullOrWhiteSpace(Request.QueryString["segmento"])) ? (int?)Convert.ToInt32(Request.QueryString["segmento"]) : null);
        Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta order = ((!string.IsNullOrWhiteSpace(Request.QueryString["order"])) ? (Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta)Enum.Parse(typeof(Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta), Request.QueryString["order"]) : Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.DataD);

        //Popula o grid com os dados de paginação, etc
        using (Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao())
        {
            WebControlBind.TotalRegistros = bllSolicitacao.GetQuantitySolicitacoesAprovacao(dsTitulo, idSituacao, idSegmento);
            IList<Turba.DAO.SolicitacaoCompleta> solicitacaoList = bllSolicitacao.GetSolicitacoesAprovacao(dsTitulo, idSituacao, idSegmento, order, WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
            WebControlBind.RepeaterBind<Turba.DAO.SolicitacaoCompleta>(rptMinhasSolicitacoes, solicitacaoList, WebControlBind.PaginaAtual, WebControlBind.QtdRegistrosPagina, WebControlBind.TotalRegistros, null, PopularDropDownListOrdernacao, null);
        }

        rptMinhasSolicitacoes.Visible = rptMinhasSolicitacoes.Items.Count > 0;

        return rptMinhasSolicitacoes;
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string AprovarSolicitacao(int idSolicitacao, bool aprovar)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            return "Você deve se logar para realizar esta ação!";

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master)
            return "Você não possui permissão para realizar esta ação!";

        if (idSolicitacao <= 0)
            return "Não foi possível localizar a solicitação!";

        return new Turba.BLL.Solicitacao.BLLSolicitacao().AprovarSolicitacao(idSolicitacao, aprovar);
    }

}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Collections;

public partial class MinhasSolicitacoes : FormBase, IHttpHandler, IPaginaPesquisa
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //Verifica se o usuário esta logado
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
        {
            Response.Redirect("~/Default.aspx");
        }

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
        {
            Response.Redirect("~/MinhasSolicitacoesPrefeitura.aspx");
        }

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico)
            Response.Redirect("~/MinhasSolicitacoesPolitico.aspx");

        ltrUtilitarioJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Utilitario.js")).LastWriteTime.Ticks.ToString();
        ltrMinhasSolicitacoesJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/MinhasSolicitacoes.js")).LastWriteTime.Ticks.ToString();

        if (!IsPostBack)
        {
            PopularSegmento();

            txtTitulo.Value = Request.QueryString["titulo"];
            if (!string.IsNullOrWhiteSpace(Request.QueryString["situacao"]))
                ddlSituacao.Items.FindByValue(Request.QueryString["situacao"]).Selected = true;
        }
    }

    protected void rptMinhasSolicitacoes_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.SolicitacaoCompleta solicitacao = (Turba.DAO.SolicitacaoCompleta)e.Item.DataItem;
            HtmlButton btnCancelarSolicitacao = (HtmlButton)e.Item.FindControl("btnCancelarSolicitacao");
            Literal ltrLinkSolicitacao = (Literal)e.Item.FindControl("ltrLinkSolicitacao");

            if (solicitacao.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta ||
                solicitacao.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Visualizada ||
                solicitacao.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Encaminhada)
            {
                //Verifico se ela possui tempo de cancelamento
                btnCancelarSolicitacao.Visible = DateTime.Now < solicitacao.DtCadastro.AddMinutes(Turba.BLL.Constantes.AppSettings.TempoCancelamentoSolicitacaoMinutos);

                btnCancelarSolicitacao.Attributes.Add("onclick", "CancelarSolicitacao(" + solicitacao.IdSolicitacao.ToString() + "); return false;");
            }
            else
            {
                btnCancelarSolicitacao.Visible = false;
            }

            if (solicitacao.IdStatusSolicitacao != (int)Turba.BLL.Solicitacao.StatusSolicitacao.Cancelada)
                ltrLinkSolicitacao.Text = "<a target=\"_blank\" href=\"" + solicitacao.DsUrlAmigavel + "\">" + solicitacao.DsTituloSolicitacao + "</a>";
            else
                ltrLinkSolicitacao.Text = solicitacao.DsTituloSolicitacao;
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
        IList<Turba.DAO.Segmento_Tb> listaSegmento = new Turba.BLL.Cadastro.BLLSegmento()
                .GetAll()
                .Where(p => p.FlTipoSegmento == 1) //Linha adicionada para remover os segmentos de atividade (1 == solicitacao)
                .ToList();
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
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            Response.End();

        string dsTitulo = Request.QueryString["titulo"];
        int? idSituacao = ((!string.IsNullOrWhiteSpace(Request.QueryString["situacao"])) ? (int?)Convert.ToInt32(Request.QueryString["situacao"]) : null);
        int? idSegmento = ((!string.IsNullOrWhiteSpace(Request.QueryString["segmento"])) ? (int?)Convert.ToInt32(Request.QueryString["segmento"]) : null);
        Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta order = ((!string.IsNullOrWhiteSpace(Request.QueryString["order"])) ? (Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta)Enum.Parse(typeof(Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta), Request.QueryString["order"]) : Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.DataD);

        //Popula o grid com os dados de paginação, etc
        int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
        using (Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao())
        {
            WebControlBind.TotalRegistros = bllSolicitacao.GetQuantitySolicitacoesBySolicitante(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario, dsTitulo, idSituacao, idSegmento, idFlTipoSolicitacao);
            IList<Turba.DAO.SolicitacaoCompleta> solicitacaoList = bllSolicitacao.GetSolicitacoesBySolicitante(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario, dsTitulo, idSituacao, idSegmento, idFlTipoSolicitacao, order, WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
            WebControlBind.RepeaterBind<Turba.DAO.SolicitacaoCompleta>(rptMinhasSolicitacoes, solicitacaoList, WebControlBind.PaginaAtual, WebControlBind.QtdRegistrosPagina, WebControlBind.TotalRegistros, null, PopularDropDownListOrdernacao, null);
        }

        rptMinhasSolicitacoes.Visible = rptMinhasSolicitacoes.Items.Count > 0;

        return rptMinhasSolicitacoes;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string CancelarSolicitacao(int idSolicitacao)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            return "Você deve estar logado para cancelar esta solicitação!";
        int idUsuario = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
        string msgCancelamento = "Cancelado pelo usuário.";
        return new Turba.BLL.Solicitacao.BLLSolicitacao().CancelarSolicitacao(idSolicitacao, idUsuario, msgCancelamento);
    }

}
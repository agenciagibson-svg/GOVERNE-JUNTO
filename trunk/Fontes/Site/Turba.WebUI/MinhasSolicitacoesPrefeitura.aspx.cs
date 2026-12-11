using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;

public partial class MinhasSolicitacoesPrefeitura : FormBase, IHttpHandler, IPaginaPesquisa
{
    //private Turba.DAO.UsuarioPrefeitura_Tb usuarioPrefeitura;

    protected void Page_Load(object sender, EventArgs e)
    {
        ltrUtilitarioJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Utilitario.js")).LastWriteTime.Ticks.ToString();
        ltrMinhasSolicitacoesJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/MinhasSolicitacoes.js")).LastWriteTime.Ticks.ToString();

        //Verifica se o usuário esta logado e é uma prefeitura
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null ||
            (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura &&
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master))
        {
            Response.Redirect("~/Default.aspx");
        }

        if (!IsPostBack)
        {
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
            int? idCidadeSelecionada = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura ? Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdCidadePrefeitura :
                Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Master ? Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada : 0;
            WebControlBind.TotalRegistros = bllSolicitacao.GetQuantitySolicitacoesByCidade(idCidadeSelecionada, dsTitulo, idSituacao, idSegmento, true);
            IList<Turba.DAO.SolicitacaoCompleta> solicitacaoList = bllSolicitacao.GetSolicitacoesByCidade(idCidadeSelecionada, dsTitulo, idSituacao, idSegmento, order, WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina, true);
            WebControlBind.RepeaterBind<Turba.DAO.SolicitacaoCompleta>(rptMinhasSolicitacoes, solicitacaoList, WebControlBind.PaginaAtual, WebControlBind.QtdRegistrosPagina, WebControlBind.TotalRegistros, null, PopularDropDownListOrdernacao, rptMinhasSolicitacoes_ItemDataBound);
        }

        rptMinhasSolicitacoes.Visible = rptMinhasSolicitacoes.Items.Count > 0;

        return rptMinhasSolicitacoes;
    }

    protected void rptMinhasSolicitacoes_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.SolicitacaoCompleta solicitacaoCompleta = (Turba.DAO.SolicitacaoCompleta)e.Item.DataItem;
            HyperLink lnkEnderecoSolicitacao = (HyperLink)e.Item.FindControl("lnkEnderecoSolicitacao");

            if (solicitacaoCompleta.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta ||
                solicitacaoCompleta.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Visualizada ||
                solicitacaoCompleta.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Encaminhada ||
                solicitacaoCompleta.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.NaoRespondida)
            {                lnkEnderecoSolicitacao.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + "ResponderSolicitacao.aspx?id=" + solicitacaoCompleta.IdSolicitacao + "&codigo_resposta="+solicitacaoCompleta.DsHashRespostaPrefeitura;
            }
            else
            {
                lnkEnderecoSolicitacao.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacaoCompleta.DsUrlAmigavel;
            }

        }
    }
}
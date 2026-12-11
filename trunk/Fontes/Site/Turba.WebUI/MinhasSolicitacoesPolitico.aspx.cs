using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Collections;

public partial class MinhasSolicitacoesPolitico : FormBase, IHttpHandler, IPaginaPesquisa
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null
            || !new Turba.BLL.Autenticacao.TipoUsuario[]{
                Turba.BLL.Autenticacao.TipoUsuario.Master,
                Turba.BLL.Autenticacao.TipoUsuario.Politico
            }.Contains(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario))
            Response.Redirect("~/Default.aspx");
        
        ltrUtilitarioJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Utilitario.js")).LastWriteTime.Ticks.ToString();
        ltrMinhasSolicitacoesJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/MinhasSolicitacoes.js")).LastWriteTime.Ticks.ToString();

        Turba.DAO.UsuarioPolitico usuarioRanking = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetUsuarioRankingByIdPolitico(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico.Value);

        if (!string.IsNullOrWhiteSpace(usuarioRanking.DsPathImagem))
        {
            if (usuarioRanking.DsPathImagem.Contains("http"))
            {
                imgFotoPolitico.ImageUrl = usuarioRanking.DsPathImagem;
            }
            else
            {
                imgFotoPolitico.ImageUrl = string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensUsuario, usuarioRanking.IdUsuario) + usuarioRanking.DsPathImagem;
            }
        }
        else
        {
            imgFotoPolitico.ImageUrl = "images/img-solicitante.png";
        }

        ddlAssessores.Items.Clear();
        ddlAssessores.DataSource = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetAllUsuariosAssessores(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico).OrderBy(p => p.DsNome).ToList();
        ddlAssessores.DataValueField = "IdUsuario";
        ddlAssessores.DataTextField = "DsNome";
        ddlAssessores.DataBind();
        ddlAssessores.Items.Insert(0, new ListItem("Todos", ""));

        ltrNomePolitico.Text = usuarioRanking.DsNome;
        ltrNomeCidade.Text = usuarioRanking.DsNomePrefeitura;
        ltrPosicaoRanking.Text = usuarioRanking.PosicaoRanking.ToString();
        ltrQtSolicitacoesApoio.Text = usuarioRanking.QtSolicitacoesApoiada.ToString();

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
            Literal ltrLinkSolicitacao = (Literal)e.Item.FindControl("ltrLinkSolicitacao");
            Literal ltrDtEncerramento = (Literal)e.Item.FindControl("ltrDtEncerramento");
            HtmlButton btnApoiarSolicitacao = (HtmlButton)e.Item.FindControl("btnApoiarSolicitacao");
            HtmlTableCell trDtCadastro = (HtmlTableCell)e.Item.FindControl("trDtCadastro");

            // btnApoiarSolicitacao.Visible = solicitacao.FlApoioPolitico == null && solicitacao.IdStatusSolicitacao != (int)Turba.BLL.Solicitacao.StatusSolicitacao.Cancelada;
            // btnApoiarSolicitacao.Attributes.Add("onclick", "location.href='" + solicitacao.DsUrlAmigavel + "'");

            ltrDtEncerramento.Text = solicitacao.DtCadastro.AddDays(Turba.BLL.Constantes.AppSettings.DiasSolicitacaoVencida).ToString("dd/MM/yyyy");

            if (solicitacao.DtCadastro.AddDays(Turba.BLL.Constantes.AppSettings.DiasSolicitacaoVencida) < DateTime.Now && solicitacao.IdStatusSolicitacao != (int)Turba.BLL.Solicitacao.StatusSolicitacao.Respondida)
                trDtCadastro.Attributes.Add("class", "vencido");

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
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            Response.End();

        string dsTitulo = Request.QueryString["titulo"];
        int? idSituacao = ((!string.IsNullOrWhiteSpace(Request.QueryString["situacao"])) ? (int?)Convert.ToInt32(Request.QueryString["situacao"]) : null);
        int? idSegmento = ((!string.IsNullOrWhiteSpace(Request.QueryString["segmento"])) ? (int?)Convert.ToInt32(Request.QueryString["segmento"]) : null);
        int? idAssessor = ((!string.IsNullOrWhiteSpace(Request.QueryString["assessor"])) ? (int?)Convert.ToInt32(Request.QueryString["assessor"]) : null);
        Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta order = ((!string.IsNullOrWhiteSpace(Request.QueryString["order"])) ? (Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta)Enum.Parse(typeof(Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta), Request.QueryString["order"]) : Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.DataD);

        DateTime? dataInicio = null;
        DateTime? dataTermino = null;
        DateTime dtTemp = DateTime.Now;
        if (Request.QueryString["dtInicio"] != null && DateTime.TryParse(Request.QueryString["dtInicio"].ToString(), out dtTemp))
            dataInicio = (DateTime?)dtTemp;
        if (Request.QueryString["dtTermino"] != null && DateTime.TryParse(Request.QueryString["dtTermino"].ToString(), out dtTemp))
            dataTermino = (DateTime?)dtTemp;

        //Popula o grid com os dados de paginação, etc
        using (Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao())
        {
            int flTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            WebControlBind.TotalRegistros = bllSolicitacao.GetQuantitySolicitacoesByVereador(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico, idAssessor, dsTitulo, idSituacao, idSegmento, flTipoSolicitacao, dataInicio, dataTermino);
            IList<Turba.DAO.SolicitacaoCompleta> solicitacaoList = bllSolicitacao.GetSolicitacoesByVereador(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico, idAssessor, dsTitulo, idSituacao, idSegmento, flTipoSolicitacao, dataInicio, dataTermino, order, WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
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
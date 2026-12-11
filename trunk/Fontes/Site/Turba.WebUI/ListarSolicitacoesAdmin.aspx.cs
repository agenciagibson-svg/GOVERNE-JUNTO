using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Collections;
using System.Net;
using System.IO;
using System.Text;

public partial class ListarSolicitacoesAdmin : FormBase, IHttpHandler, IPaginaPesquisa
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

        ltrUtilitarioJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Utilitario.js")).LastWriteTime.Ticks.ToString();
        ltrSolicitacoesAdminJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/ListarSolicitacoesAdmin.js")).LastWriteTime.Ticks.ToString();

        if (!IsPostBack)
        {
            PopularSegmento();
            PopularEstados();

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
            HtmlButton btnPublicarFacebook = (HtmlButton)e.Item.FindControl("btnPublicarFacebook");
            Literal ltrLinkSolicitacao = (Literal)e.Item.FindControl("ltrLinkSolicitacao");

            btnPublicarFacebook.Visible = false;

            if (solicitacao.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta ||
                solicitacao.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Visualizada ||
                solicitacao.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Encaminhada)
            {
                //Verifico se ela possui tempo de cancelamento
                btnCancelarSolicitacao.Visible = true; //DateTime.Now < solicitacao.DtCadastro.AddMinutes(Turba.BLL.Constantes.AppSettings.TempoCancelamentoSolicitacaoMinutos);

                btnCancelarSolicitacao.Attributes.Add("onclick", "CancelarSolicitacao(" + solicitacao.IdSolicitacao.ToString() + "); return false;");
                btnPublicarFacebook.Attributes.Add("onclick", "PublicarFacebook(" + solicitacao.IdSolicitacao.ToString() + "); return false;");

                btnPublicarFacebook.Visible = false; // !solicitacao.FlPublicadoFacebook;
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
        dropDownList.Items.Add(new ListItem("ID (crescente)", Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.IdC.ToString()));
        dropDownList.Items.Add(new ListItem("ID (decrescente)", Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.IdD.ToString()));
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

    protected void PopularEstados()
    {
        ddlEstado.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAll().OrderBy(estado => estado.DsUF).ToList();
        ddlEstado.DataTextField = "DsUF";
        ddlEstado.DataValueField = "CdUF";
        ddlEstado.DataBind();
        ddlEstado.Items.Insert(0, new ListItem("Selecione um estado", ""));
    }

    public Repeater PopularGrid()
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            Response.End();

        string dsTitulo = Request.QueryString["titulo"];
        int? idSituacao = ((!string.IsNullOrWhiteSpace(Request.QueryString["situacao"])) ? (int?)Convert.ToInt32(Request.QueryString["situacao"]) : null);
        int? idSegmento = ((!string.IsNullOrWhiteSpace(Request.QueryString["segmento"])) ? (int?)Convert.ToInt32(Request.QueryString["segmento"]) : null);
        int? idCidade = ((!string.IsNullOrWhiteSpace(Request.QueryString["cidade"])) ? (int?)Convert.ToInt32(Request.QueryString["cidade"]) : null);
        Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta order = ((!string.IsNullOrWhiteSpace(Request.QueryString["order"])) ? (Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta)Enum.Parse(typeof(Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta), Request.QueryString["order"]) : Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.DataD);

        //Popula o grid com os dados de paginação, etc
        using (Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao())
        {
            IList<Turba.DAO.SolicitacaoCompleta> solicitacaoList = bllSolicitacao.GetSolicitacoesByCidade(idCidade, dsTitulo, idSituacao, idSegmento, order, WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
            WebControlBind.TotalRegistros = solicitacaoList.Count;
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

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string PublicarFacebook(int idSolicitacao)
    {
        return PublicarPostFacebook(idSolicitacao);
    }

    public class DDLCidade
    {
        public string Id { get; set; }
        public string Nome { get; set; }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<DDLCidade> RecuperaCidades(string CdUF)
    {
        return new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(CdUF).Select(p => new DDLCidade() { Id = p.IdCidade.ToString(), Nome = p.DsNome }).ToList();
    }

    public static string PublicarPostFacebook(int idSolicicatao)
    {
        // DEBUB DO TOKEN = https://developers.facebook.com/tools/debug/access_token?q=AAAFsPVxCmGIBABfakPMZCMrKGkKAyykxQsm7UwvQsf1UV7YvDYZChQHPoK3ZCrOVNQupFYckZC8FvQtz75gdKXcdZCdslu3w2zY9PEOBjUQZDZD
        // VER EXPIRACAO DO TOKEN = https://graph.facebook.com/turbadigital?access_token=AAAFsPVxCmGIBABfakPMZCMrKGkKAyykxQsm7UwvQsf1UV7YvDYZChQHPoK3ZCrOVNQupFYckZC8FvQtz75gdKXcdZCdslu3w2zY9PEOBjUQZDZD
        // ALTERARACAO DE TOKEN = https://graph.facebook.com/oauth/access_token?client_id=APP_ID&client_secret=APP_SECRET&grant_type=fb_exchange_token&fb_exchange_token=EXISTING_ACCESS_TOKEN

        //AAAFsPVxCmGIBACCRDP0zeZCuLb6fGIF5i5MoivzXrqQvJCObm03llALEsHZBuSLu7zSJChuV0oLnROdiAroCeIOSHJfqlH2mQ1SUCQv2icckzR50hD <------- 1
        //AAAFsPVxCmGIBABfakPMZCMrKGkKAyykxQsm7UwvQsf1UV7YvDYZChQHPoK3ZCrOVNQupFYckZC8FvQtz75gdKXcdZCdslu3w2zY9PEOBjUQZDZD <------- 2
        
        try
        {
            Turba.DAO.Solicitacao_Tb solicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao().GetById(idSolicicatao);

            if (solicitacao == null)
                return "Solicitação não localizada!";

            // Create a request for the URL. 		
            WebRequest request = WebRequest.Create("https://graph.facebook.com/oauth/access_token?client_id=" + Turba.BLL.Constantes.AppSettings.FacebookAppId + "&client_secret=" + Turba.BLL.Constantes.AppSettings.FacebookAppSecret + "&grant_type=client_credentials&scope=share_item");
            // If required by the server, set the credentials.
            request.Credentials = CredentialCache.DefaultCredentials;
            // Get the response.
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            // Display the status.
            Console.WriteLine(response.StatusDescription);
            // Get the stream containing content returned by the server.
            Stream dataStream = response.GetResponseStream();
            // Open the stream using a StreamReader for easy access.
            StreamReader reader = new StreamReader(dataStream);
            // Read the content.
            string facebookToken = reader.ReadToEnd();

            reader.Close();
            dataStream.Close();
            response.Close();

            string strToken, strUrl, strMsg, strUsuario;
            strToken = Turba.BLL.Constantes.AppSettings.FacebookUsuarioToken;
            strUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.DsUrlAmigavel;
            strMsg = solicitacao.DsSolicitacao.PadRight(90).Substring(0, 90).Trim();
            strUsuario = Turba.BLL.Constantes.AppSettings.FacebookAppPage;
            string strRequestPost = string.Format("https://graph.facebook.com/{0}/links?access_token={1}&message={2}&method=POST&link={3}", new string[] { strUsuario, strToken, strMsg, strUrl });

            // Create a request for the URL. 		
            request = WebRequest.Create(strRequestPost);
            // If required by the server, set the credentials.
            request.Credentials = CredentialCache.DefaultCredentials;
            // Get the response.
            response = (HttpWebResponse)request.GetResponse();
            // Display the status.
            Console.WriteLine(response.StatusDescription);
            // Get the stream containing content returned by the server.
            dataStream = response.GetResponseStream();
            // Open the stream using a StreamReader for easy access.
            reader = new StreamReader(dataStream);
            // Read the content.
            facebookToken = reader.ReadToEnd();

            reader.Close();
            dataStream.Close();
            response.Close();

            return "SUCESSO";
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return "Erro ao publicar no Facebook. Veja o log.";
        }
    }
}
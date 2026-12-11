using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using Turba.BLL.Utilitarios;

public partial class _CadastrarDestaque : FormBase, IHttpHandler
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrCadastrarDestaqueJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/CadastrarDestaque.js")).LastWriteTime.Ticks.ToString();

        Page.Form.Enctype = "multipart/form-data";

        if (!Page.IsPostBack)
        {
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null ||
                (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master &&
                Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Politico &&
                Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Assessor))
                Response.Redirect("~/Default.aspx");

            //Popula estado
            ddlEstado.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAllAtivados();
            ddlEstado.DataTextField = "DsUF";
            ddlEstado.DataValueField = "CdUF";
            ddlEstado.DataBind();
            ddlEstado.Items.Insert(0, new ListItem("Selecione um estado", ""));

            if (Request.QueryString["id"] != null)
            {
                int idDestaque = Convert.ToInt32(Request.QueryString["id"].ToString());
                Turba.DAO.Destaque_Tb destaque = new Turba.BLL.Cadastro.BLLDestaque().GetById(idDestaque);

                txtTitulo.Value = destaque.DsTitulo;
                txtLink.Value = destaque.DsLink;
                txtDataEntrada.Value = destaque.DtEntrada.Date.ToString("dd/MM/yyyy");
                if (destaque.DtSaida != null)
                    txtDataSaida.Value = destaque.DtSaida.Value.Date.ToString("dd/MM/yyyy");

                if (!string.IsNullOrWhiteSpace(destaque.DsPathImagem))
                {
                    imgDestaque.Src = this.Page.ResolveClientUrl(Turba.BLL.Constantes.AppSettings.DiretorioImagensDestaque + destaque.DsPathImagem);
                    lblUploadArquivo.Attributes.Add("style", "display:none;");
                    btnExcluirImagem.Attributes.Add("href", Turba.BLL.Constantes.AppSettings.DiretorioImagensDestaque + destaque.DsPathImagem);
                    btnExcluirImagem.Attributes.Add("onclick", "ExcluirArquivoJaUpado(" + destaque.IdDestaque.ToString() + ", this); return false;");
                }

                //Popula a cidade
                ddlCidade.DataSource = new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(destaque.Cidade_Tb.CdUF);
                ddlCidade.DataTextField = "DsNome";
                ddlCidade.DataValueField = "IdCidade";
                ddlCidade.DataBind();
                ddlCidade.Items.Insert(0, new ListItem("Selecione uma cidade", ""));
                ddlCidade.Items.FindByValue(destaque.IdCidade.ToString()).Selected = true;

                ddlEstado.Items.FindByValue(destaque.Cidade_Tb.CdUF).Selected = true;

            }
            else
            {
                liExcluirImagem.Visible = false;
            }

        }
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DefinicoesFileUpload", "var tamanhoMaximoArquivo = " + Turba.BLL.Constantes.AppSettings.TamanhoMaximoEmBytesArquivoUpload + "; var extensoesPermitidas = [" + string.Join(", ", Turba.BLL.Constantes.AppSettings.ExtensaoImagem.Concat(Turba.BLL.Constantes.AppSettings.ExtensaoDocumento).Concat(Turba.BLL.Constantes.AppSettings.ExtensaoVideo).Select(p => "\"" + p.Substring(1) + "\"")) + "];", true);
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "IdDestaque", "var idDestaque = " + (Request.QueryString["id"] != null ? Request.QueryString["id"].ToString() : "null") + ";", true);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static int SalvarCadastro(int? idDestaque, string dsTitulo, string dsLink, string dataEntrada, string dataSaida, string dsPathImagem, int idCidade)
    {

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null ||
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master &&
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Politico &&
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Assessor)
            return 0;

        try
        {
            DateTime dtParse = DateTime.MinValue;

            if (string.IsNullOrEmpty(dataEntrada))
                return 0;

            if (string.IsNullOrWhiteSpace(dataEntrada) || (!DateTime.TryParse(dataEntrada, out dtParse)))
                return 0;

            if (!string.IsNullOrWhiteSpace(dataSaida) && (!DateTime.TryParse(dataSaida, out dtParse)))
                return 0;
            Turba.DAO.Destaque_Tb destaque;

            Turba.BLL.Cadastro.BLLDestaque bllDestaque = new Turba.BLL.Cadastro.BLLDestaque();

            if (idDestaque != null)
            {
                destaque = bllDestaque.GetById(idDestaque.Value);
            }
            else
            {
                destaque = new Turba.DAO.Destaque_Tb();
            }

            if (!string.IsNullOrWhiteSpace(dsTitulo))
            {
                destaque.DsTitulo = dsTitulo;
            }

            if (!string.IsNullOrWhiteSpace(dsLink))
            {
                destaque.DsLink = dsLink;
            }

            if (!string.IsNullOrWhiteSpace(dataSaida))
            {
                destaque.DtSaida = Convert.ToDateTime(dataSaida);
            }

            destaque.DtEntrada = Convert.ToDateTime(dataEntrada);
            destaque.IdUsuarioCadastro = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
            destaque.DtCadastro = DateTime.Now;
            destaque.IdCidade = idCidade;
            //destaque.DsPathImagem = dsPathImagem;

            bllDestaque.Gravar(destaque, dsPathImagem);

            return 1;

        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1; //Exceção
        }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static int ExcluirImagem(string nomeImagem, int idImagem)
    {
        try
        {
            string[] extensao = nomeImagem.Split('.');

            //Caso ainda seja um arquivo temporario
            if (extensao.Length > 1)
            {
                if (File.Exists(HttpContext.Current.Server.MapPath(nomeImagem)))
                    File.Delete(HttpContext.Current.Server.MapPath(nomeImagem));
            }

            return 0; //Sucesso
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1; //Exceção
        }
    }

    //TODO: centralizar a busca de cidades por estado
    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string RecuperaCidades(string CDUf)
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
                cidades = bllCidade.GetAllAtivosPorEstado(CDUf)
                    .Select(p => new AjaxCidadeHelper() { IdCidade = p.IdCidade.ToString(), DsNome = p.DsNome })
                    .ToList();
            }
            if (cidades.Count > 0)
            {
                ajaxHelper.StatusCode = "0";
                ajaxHelper.Data = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(cidades);
            }
            else
            {
                ajaxHelper.StatusCode = "1";
                ajaxHelper.Data = "Não foi possível localizar nenhuma cidade para o estado selecionado.";
            }
        }
        return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ajaxHelper);
    }

    class AjaxHelper
    {
        public string StatusCode { get; set; }
        public string Data { get; set; }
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
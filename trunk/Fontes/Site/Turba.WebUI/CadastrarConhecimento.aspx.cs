using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using Turba.BLL.Utilitarios;

public partial class CadastrarConhecimento : FormBase, IHttpHandler
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrNoticiaCadastroJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/NoticiaCadastro.js")).LastWriteTime.Ticks.ToString();

        Page.Form.Enctype = "multipart/form-data";

        if (!Page.IsPostBack)
        {
            //Verifico permissão de acesso (JUST ADMIN)
            //if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Administrador)
            //    Response.Redirect("~/Default.aspx");

            PopulaEstados();

            //txtNoticia.ImageGalleryUrl = "ftb.imagegallery.aspx?rif=" + Turba.BLL.Constantes.AppSettings.DiretorioImagensNoticia + "&cif=" + Turba.BLL.Constantes.AppSettings.EnderecoImagensNoticia;
            int idNoticia = 0;
            if (Page.Request.QueryString["id"] != null && Int32.TryParse(Page.Request.QueryString["id"].ToString(), out idNoticia))
            {
                Turba.DAO.Noticia_Tb noticia = new Turba.BLL.Cadastro.BLLNoticia().GetById(idNoticia);

                if (noticia != null)
                {
                    txtAutor.Value = noticia.DsAutor;
                    txtDataCadastro.Value = (noticia.DtCadastro != null ? string.Format("{0:dd/MM/yyyy}", noticia.DtCadastro) : "");
                    txtDataNoticia.Value = (noticia.DtNoticia != null ? string.Format("{0:dd/MM/yyyy}", noticia.DtNoticia) : "");
                    txtRelease.Value = noticia.DsRelease;
                    txtNoticia.InnerText = noticia.DsNoticia;
                    txtTitulo.Value = noticia.DsTituloNoticia;
                    ddlEstado.Items.FindByValue(noticia.Cidade_Tb.UF_Tb.CdUF).Selected = true;
                    PopulaCidades(noticia.Cidade_Tb.UF_Tb.CdUF);
                    ddlCidade.Items.FindByValue(noticia.IdCidade.ToString()).Selected = true;
                    txtUrlExterna.Value = noticia.DsUrlExterna;
                    rptImagens.DataSource = noticia.ImagemNoticia_Tb.ToList();
                    rptImagens.DataBind();
                    if (rptImagens.Items.Count > 0)
                    {
                        this.ClientScript.RegisterClientScriptBlock(this.GetType(), "ShowTela", "$(window).load(function(){ $('#lblImagensInseridas').show(); });", true);
                    }


                    //Busca as imagens associadas a noticia
                    List<Turba.DAO.ImagemNoticia_Tb> listImagem = new Turba.BLL.Cadastro.BLLImagemNoticia().GetAllPorNoticia(noticia.IdNoticia).ToList();
                    System.Text.StringBuilder html = new System.Text.StringBuilder("");
                    int qtd = 0;

                    foreach (Turba.DAO.ImagemNoticia_Tb img in listImagem)
                    {
                        qtd++;
                        html.Append("<tr>");
                        html.Append("<td>");
                        html.Append(img.DsPathImagem);
                        html.Append("<img class='hand' src='Images/bg_closeColumn.gif' alt='Excluir' title='Excluir' onClick='ExcluirImagem(\"" + img.DsPathImagem + "\",this.parentNode.parentNode.rowIndex," + img.IdImagemNoticia + ")'/>");
                        html.Append("<input type=hidden value='" + img.DsPathImagem + "' id='fileName" + qtd + "' />");
                        html.Append("</td>");
                        html.Append("<td>");
                        html.Append("Release: <input type=text style='width:450px' id='txtRelease" + qtd + "' value='" + img.DsRelease + "'/>");
                        html.Append("</td>");
                        html.Append("<td>");
                        html.Append("Ordem: <input type=text id='txtOrdem" + qtd + "' value='" + img.NrOrdemImagem + "'/>");
                        html.Append("</td></tr>");
                    }

                    if (html.Length > 0)
                    {

                    }

                }
            }
            else
            {
                txtDataCadastro.Value = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                txtDataNoticia.Value = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
            }
        }
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DefinicoesFileUpload", "var tamanhoMaximoArquivo = " + Turba.BLL.Constantes.AppSettings.TamanhoMaximoEmBytesArquivoUpload + "; var extensoesPermitidas = [" + string.Join(", ", Turba.BLL.Constantes.AppSettings.ExtensaoImagem.Concat(Turba.BLL.Constantes.AppSettings.ExtensaoDocumento).Concat(Turba.BLL.Constantes.AppSettings.ExtensaoVideo).Select(p => "\"" + p.Substring(1) + "\"")) + "];", true);
    }

    public void PopulaEstados()
    {
        ddlEstado.Items.Clear();
        ddlEstado.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAll();
        ddlEstado.DataTextField = "DsUF";
        ddlEstado.DataValueField = "CdUF";
        ddlEstado.DataBind();
        ddlEstado.Items.Insert(0, new ListItem("Selecione um estado", ""));
    }

    public void PopulaCidades(string CdUF)
    {
        ddlCidade.Items.Clear();
        ddlCidade.DataSource = new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(CdUF);
        ddlCidade.DataTextField = "DsNome";
        ddlCidade.DataValueField = "IdCidade";
        ddlCidade.DataBind();
        ddlCidade.Items.Insert(0, new ListItem("Selecione uma cidade", ""));
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    //public static int SalvarCadastro(int idNoticia, string titulo, string urlexterna, string dataNoticia, string dataCadastro, string release, string autor, int idCidade, string noticia, Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.Solicitacao_Anexo[] Anexos)public static int SalvarCadastro(int idNoticia, string titulo, string urlexterna, string dataNoticia, string dataCadastro, string release, string autor, int idCidade, string noticia, Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.Solicitacao_Anexo[] Anexos)
    public static int SalvarCadastro(int idNoticia, string titulo, string urlexterna, string dataNoticia, string release, string autor, int idCidade, string noticia, Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.Solicitacao_Anexo[] Anexos)
    {
        try
        {
            DateTime dtNoticia = DateTime.MinValue;

            //string[] releaseImagensArr = releaseImagens.Split(';');
            //string[] ordemImagensArr = ordemImagens.Split(';');

            if (string.IsNullOrEmpty(titulo))
                return 0;//Problema nos dados informados

            if (string.IsNullOrEmpty(release))
                return 0;//Problema nos dados informados

            if (string.IsNullOrEmpty(autor))
                return 0;

            if (string.IsNullOrEmpty(noticia))
                return 0;

            if (string.IsNullOrWhiteSpace(dataNoticia) || (!DateTime.TryParse(dataNoticia, out dtNoticia)))
                return 0;

            Turba.BLL.Cadastro.BLLNoticia bllNoticia = new Turba.BLL.Cadastro.BLLNoticia();
            Turba.DAO.Noticia_Tb noticiaTb;


            if (idNoticia > 0)
            {
                noticiaTb = bllNoticia.GetById(Convert.ToInt32(idNoticia));
            }
            else
            {
                noticiaTb = new Turba.DAO.Noticia_Tb();
                //noticiaTb.DtCadastro = DateTime.Now;
                noticiaTb.IdUsuarioCadastro = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
            }

            noticiaTb.DtCadastro = DateTime.Now;
            noticiaTb.IdCidade = idCidade;
            noticiaTb.DsTituloNoticia = titulo;
            noticiaTb.DsAutor = autor;
            noticiaTb.DsNoticia = noticia;
            noticiaTb.DsRelease = release;
            noticiaTb.DtNoticia = dtNoticia;
            noticiaTb.DsUrlExterna = string.IsNullOrWhiteSpace(urlexterna) ? null : urlexterna;//Se não veio nada guardo null, caso contrário guar

            bllNoticia.Inserir(noticiaTb, Anexos);

            return noticiaTb.IdNoticia; //Sucesso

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

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static int ExcluirImagem(string nomeImagem, int idImagem)
    {
        try
        {
            string[] extensao = nomeImagem.Split('.');

            //Caso ainda seja um arquivo temporario
            if (idImagem <= 0)
            {
                FileInfo imgGrande = new FileInfo(HttpContext.Current.Server.MapPath(nomeImagem));
                FileInfo imgThumb = new FileInfo(imgGrande.Directory + "/thumb_" + imgGrande.Name);
                if (imgGrande.Exists)
                    imgGrande.Delete();

                if (imgThumb.Exists)
                    imgThumb.Delete();
            }
            else if (idImagem > 0)
            {
                Turba.BLL.Cadastro.BLLImagemNoticia bllImagem = new Turba.BLL.Cadastro.BLLImagemNoticia();
                Turba.DAO.ImagemNoticia_Tb imagem;

                imagem = bllImagem.GetById(idImagem);
                bllImagem.Delete(imagem);

                FileInfo arquivo = new FileInfo(HttpContext.Current.Server.MapPath(nomeImagem));
                FileInfo arquivoThumb = new FileInfo(arquivo.Directory + "/thumb_" + arquivo.Name);
                if (arquivo.Exists)
                    arquivo.Delete();
                if (arquivoThumb.Exists)
                    arquivoThumb.Delete();

            }
            return 0; //Sucesso
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1; //Exceção
        }
    }

    protected void rptImagens_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Image imgAnexo = (Image)e.Item.FindControl("imgAnexo");
            HyperLink lnkAnexo = (HyperLink)e.Item.FindControl("lnkAnexo");
            Turba.DAO.ImagemNoticia_Tb imagem = (Turba.DAO.ImagemNoticia_Tb)e.Item.DataItem;

            imgAnexo.ImageUrl = this.Page.ResolveUrl(Turba.BLL.Constantes.AppSettings.DiretorioImagensNoticia + imagem.IdNoticia.ToString() + "/thumb_" + imagem.DsPathImagem);
            lnkAnexo.NavigateUrl = imgAnexo.ImageUrl.Replace("thumb_", "");
            lnkAnexo.ToolTip = "Excluir imagem";
            lnkAnexo.Attributes.Add("style", "font-size: 10px !important");
            lnkAnexo.Attributes.Add("data-imagemid", imagem.IdImagemNoticia.ToString());
            lnkAnexo.Text = "Remover";
            lnkAnexo.CssClass = "removeThisImage";

        }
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

}
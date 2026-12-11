using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Turba.DAO;

public partial class ResponderSolicitacao : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrResponderSolicitacaoJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/ResponderSolicitacao.js")).LastWriteTime.Ticks.ToString();

        if (!IsPostBack)
        {
            int idSolicitacao = 0;

            if (Page.Request.QueryString["id"] != null)
                Int32.TryParse(Page.Request.QueryString["id"].ToString(), out idSolicitacao);

            string codigoresposta = (Page.Request.QueryString["codigo_resposta"] != null) ? Page.Request.QueryString["codigo_resposta"].ToString() : "";



            dataResolucao.Value = DateTime.Now.ToString("dd/MM/yyyy");

            if (idSolicitacao > 0)
            {

                Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao();
                Turba.DAO.Solicitacao_Tb solicitacao = bllSolicitacao.GetById(idSolicitacao);

                if (!string.IsNullOrEmpty(solicitacao.DsRespostaSolicitacao))
                {
                    Response.Redirect(Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.DsUrlAmigavel);
                }

                if ((Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null) &&
                    (codigoresposta != "") &&
                    (solicitacao.DsHashRespostaPrefeitura.Equals(codigoresposta)))
                {
                    new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().LoginByEmailPrefeituraSolicitacao(idSolicitacao, codigoresposta);
                }


                //Verifico se o usuário está logado / prefeitura / admin
                if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null ||
                    (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura &&
                    Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master))
                {
                    Response.Redirect("~/Default.aspx");
                }




                if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdCidadePrefeitura == null && Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
                {
                    Response.Redirect("~/Default.aspx");//Não tenho um usuário de prefeitura vínculado ao meu usuário
                }

                //Verifico se a cidade do usuário da prefeitura é a mesma cidade da reclamação
                if (solicitacao.IdCidade != Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdCidadePrefeitura && Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
                {
                    Response.Redirect("~/Default.aspx");//A cidade da prefeitura a qual estou vínculado não é a mesma cidade da solicitação
                }

                //Mudo o Status para lida
                if (solicitacao.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta)
                {
                    solicitacao.IdStatusSolicitacao = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Visualizada;
                    bllSolicitacao.Gravar(solicitacao);
                }

                //Verifico se essa solicitação já não está atendida
                if ((solicitacao.DsRespostaSolicitacao != null) || (!solicitacao.DsHashRespostaPrefeitura.Equals(codigoresposta)))
                {
                    if (!string.IsNullOrEmpty(solicitacao.DsUrlAmigavel))
                    {
                        Response.Redirect("~/" + solicitacao.DsUrlAmigavel);
                    }
                    Response.Redirect("~/DetalheSolicitacao.aspx/id=" + idSolicitacao);
                }

                h3TipoSolicitacao.InnerHtml = solicitacao.Cidade_Tb.DsNome + " > " + solicitacao.TipoSolicitacao_Tb.Segmento_Tb.DsSegmento + " > " + solicitacao.TipoSolicitacao_Tb.DsTipoSolicitacao;

                Turba.DAO.Usuario_Tb usuarioTb = solicitacao.Usuario_Tb;

                lblTituloSolicitacao.InnerText = solicitacao.DsTituloSolicitacao;
                lblSolicitacao.InnerText = solicitacao.DsSolicitacao;
                lnkUsuario.HRef = "PerfilUsuario.aspx?id=" + solicitacao.IdUsuarioSolicitante;
                lnkUsuario.InnerHtml = usuarioTb.DsNome;
                ltrDataSolicitacao.Text = solicitacao.DtCadastro.ToString("dd.MM.yy");

                if (usuarioTb.FlTipoLogin == (short)Turba.BLL.Autenticacao.TipoLogin.Turba)
                    ltrArquivo.Text = ("<img src=\"" + (string.IsNullOrEmpty(usuarioTb.DsPathImagem) ? "images/img-solicitante.png" : this.ResolveClientUrl(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensUsuario, usuarioTb.IdUsuario))) + "thumb_50x50_user_" + usuarioTb.IdUsuario.ToString() + System.IO.Path.GetExtension(usuarioTb.DsPathImagem) + "\" alt=\"\">");
                else
                    ltrArquivo.Text = ("<img src=\"" + (string.IsNullOrEmpty(usuarioTb.DsPathImagem) ? "images/img-solicitante.png" : usuarioTb.DsPathImagem) + "\" alt=\"\">");


                hdfDetalheSolicitacao.Value = solicitacao.DsUrlAmigavel;
                lblTituloSolicitacao.InnerText = solicitacao.DsTituloSolicitacao;
                lblSolicitacao.InnerText = solicitacao.DsSolicitacao;
                lblLocalizacaoSolicitacao.InnerHtml = solicitacao.DsLogradouro + ", " + solicitacao.NrLogradouro + ", " + (solicitacao.IdBairro != null ? solicitacao.Bairro_Tb.DsNome : "") + ", <strong>" + solicitacao.Cidade_Tb.DsNome + " / " + solicitacao.Cidade_Tb.UF_Tb.DsUF + "</strong>";

                //Define as coordenadas do mapa
                ltrLatitude.Text = solicitacao.VrLatitude;
                ltrLongitude.Text = solicitacao.VrLongitude;
                ltrTituloMarcador.Text = solicitacao.DsTituloSolicitacao;

                ltrInfoWindow.Text = solicitacao.DsLogradouro + ", " + solicitacao.DsComplemento;

                //Documentos
                IList<Turba.DAO.SolicitacaoAnexo_Tb> anexos = solicitacao.SolicitacaoInteracao_Tb.First().SolicitacaoAnexo_Tb.Where(p => p.FlTipoAnexo == "D").ToList();
                rptAnexosDocumentos.DataSource = anexos;
                rptAnexosDocumentos.DataBind();

                if (anexos.Count == 0)
                    hrArquivosAnexados.Visible = h2ArquivosAnexados.Visible = false;

                //Imagens
                anexos = solicitacao.SolicitacaoInteracao_Tb.First().SolicitacaoAnexo_Tb.Where(p => p.FlTipoAnexo == "I").ToList();
                rptAnexosImagens.DataSource = anexos;
                rptAnexosImagens.DataBind();
                if (anexos.Count == 0)
                    divAnexosImagens.Visible = false;

                //Videos
                anexos = solicitacao.SolicitacaoInteracao_Tb.First().SolicitacaoAnexo_Tb.Where(p => p.FlTipoAnexo == "V").ToList();
                rptAnexosVideos.DataSource = anexos;
                rptAnexosVideos.DataBind();
                if (anexos.Count == 0)
                    divAnexoVideos.Visible = false;
            }
            else
            {
                Context.Response.Redirect("~/Default.aspx");
            }
        }
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DefinicoesFileUpload", "var tamanhoMaximoArquivo = " + Turba.BLL.Constantes.AppSettings.TamanhoMaximoEmBytesArquivoUpload + "; var extensoesPermitidas = [" + string.Join(", ", Turba.BLL.Constantes.AppSettings.ExtensaoImagem.Concat(Turba.BLL.Constantes.AppSettings.ExtensaoDocumento).Concat(Turba.BLL.Constantes.AppSettings.ExtensaoVideo).Select(p => "\"" + p.Substring(1) + "\"")) + "];", true);
    }

    protected void rptAnexosImagens_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.SolicitacaoAnexo_Tb anexo = (Turba.DAO.SolicitacaoAnexo_Tb)e.Item.DataItem;
            HyperLink lnkAnexoImagem = (HyperLink)e.Item.FindControl("lnkAnexoImagem");
            Image imgAnexoImagem = (Image)e.Item.FindControl("imgAnexoImagem");

            lnkAnexoImagem.NavigateUrl = string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, anexo.SolicitacaoInteracao_Tb.IdSolicitacao) + anexo.DsPath;
            lnkAnexoImagem.CssClass = "lightbox";
            imgAnexoImagem.ImageUrl = string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, anexo.SolicitacaoInteracao_Tb.IdSolicitacao) + "thumb_136x103_" + anexo.DsPath;

        }
    }

    protected void rptAnexosDocumentos_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.SolicitacaoAnexo_Tb anexoTb = (Turba.DAO.SolicitacaoAnexo_Tb)e.Item.DataItem;
            System.Web.UI.HtmlControls.HtmlContainerControl liTipoArquivo = (System.Web.UI.HtmlControls.HtmlContainerControl)e.Item.FindControl("liTipoArquivo");
            HyperLink lnkArquivo = (HyperLink)e.Item.FindControl("lnkArquivo");
            Literal ltrArquivo = (Literal)e.Item.FindControl("ltrArquivo");

            if (anexoTb.FlTipoAnexo != null)
            {
                lnkArquivo.NavigateUrl = "Download.aspx?id=" + anexoTb.IdSolicitacaoAnexo.ToString();
                Label lbl = new Label();
                lbl.Text = anexoTb.DsTitulo + " (" + Turba.BLL.Utilitarios.Formatar.FormatarTamanhoArquivo((long)anexoTb.VrTamanhoArquivo.Value) + ")";
                lnkArquivo.Controls.Add(lbl);

                liTipoArquivo.Attributes.Add("class", Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.GetCssClass(anexoTb));
            }
        }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string SalvarRespostaPrefeitura(int idSolicitacao, string dataResolucao, string respostaPrefeitura, Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.Solicitacao_Anexo[] anexos)
    {

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            return "Você deve estar logado para realizar esta ação.";
        DateTime? dtResolucao = string.IsNullOrWhiteSpace(dataResolucao) ? null : (DateTime?)Convert.ToDateTime(dataResolucao);
        return new Turba.BLL.Solicitacao.BLLSolicitacao().Responder(idSolicitacao, Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario, dtResolucao, respostaPrefeitura, anexos, HttpContext.Current.Request.UserHostAddress);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string ExcluirArquivo(string FileName)
    {
        Turba.BLL.Solicitacao.BLLSolicitacao NovaSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao();
        return NovaSolicitacao.ExcluirArquivo(FileName);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<Turba.BLL.Cadastro.DDLSegmento> CarregarSeguimento()
    {
        return new Turba.BLL.Cadastro.BLLSegmento().GetAllDDL();
    }
}
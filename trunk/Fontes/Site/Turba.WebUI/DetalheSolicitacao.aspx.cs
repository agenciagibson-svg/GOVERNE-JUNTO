using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class DetalheSolicitacao : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrDetalheSolicitacaoJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/DetalheSolicitacao.js")).LastWriteTime.Ticks.ToString();

        if (!Page.IsPostBack)
        {
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DefinicoesFileUpload", "var tamanhoMaximoArquivo = " + Turba.BLL.Constantes.AppSettings.TamanhoMaximoEmBytesArquivoUpload + "; var extensoesPermitidas = [" + string.Join(", ", Turba.BLL.Constantes.AppSettings.ExtensaoImagem.Concat(Turba.BLL.Constantes.AppSettings.ExtensaoDocumento).Concat(Turba.BLL.Constantes.AppSettings.ExtensaoVideo).Select(p => "\"" + p.Substring(1) + "\"")) + "];", true);
            int idSolicitacao = 0;

            if (Page.Request.QueryString["id"] != null && Int32.TryParse(Page.Request.QueryString["id"].ToString(), out idSolicitacao))
            {
                Turba.DAO.Solicitacao_Tb solicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao().GetById(idSolicitacao);

                if (!string.IsNullOrWhiteSpace(Request.QueryString["chave_avaliacao"]))
                    new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().LoginByEmailRespostaPrefeitura(idSolicitacao, Request.QueryString["chave_avaliacao"]);

                if (!string.IsNullOrWhiteSpace(Request.QueryString["hashPolitico"]))
                    new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().LoginByEmailApoioPolitico(idSolicitacao, Request.QueryString["hashPolitico"].ToString());

                if (solicitacao.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Cancelada)
                {
                    Response.Redirect("~/SolicitacaoCancelada.aspx?id=" + solicitacao.IdSolicitacao.ToString());
                }

                //Define a cidade do usuário como sendo a cidade da solicitação
                Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada = solicitacao.IdCidade.Value;

                //Insiro as urls de compartilhamento
                ltrUrlTwitter.Text = ltrUrlFacebook.Text = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.DsUrlAmigavel;
                ltrHashTag.Text = "OSUberlandia";
                ltrDataText.Text = solicitacao.DsTituloSolicitacao;

                //Opengraph conf to share

                if (solicitacao.SolicitacaoInteracao_Tb.First().SolicitacaoAnexo_Tb.Where(p => p.FlTipoAnexo == "I").Count() > 0)
                {
                    ltrOgImage.Text = Turba.BLL.Constantes.AppSettings.URLAcessoSite + "Upload/Solicitacao/" + solicitacao.IdSolicitacao.ToString() + "/Imagens/thumb_300x300_" + solicitacao.SolicitacaoInteracao_Tb.First().SolicitacaoAnexo_Tb.Where(p => p.FlTipoAnexo == "I").First().DsPath;
                }
                else
                {
                    ltrOgImage.Text = Turba.BLL.Constantes.AppSettings.URLAcessoSite + "Images/GoverneLogo250x250.png";
                }
                ltrOgDescription.Text = string.Format("{0} no {1} em {2}/{3} - {4}", solicitacao.DsTituloSolicitacao, (solicitacao.IdBairro != null ? solicitacao.Bairro_Tb.DsNome : ""), solicitacao.Cidade_Tb.DsNome, solicitacao.Cidade_Tb.UF_Tb.DsUF, solicitacao.DsSolicitacao);
                ltrOgUrl.Text = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.DsUrlAmigavel;
                ltrOgTitle.Text = solicitacao.DsTituloSolicitacao;

                //Recupero as interações dessa página
                IList<Turba.DAO.SolicitacaoInteracao_Tb> interacoes = solicitacao.SolicitacaoInteracao_Tb.OrderBy(p => p.DtCadastro).ToList();
                int? idSolicitacaoInteracaoCliente = null;
                int? idSolicitacaoInteracaoPrefeitura = null;
                int idUsuarioDaPrefeitura = new Turba.BLL.Cadastro.BLLPrefeitura().GetPrefeituraByIdCidade(solicitacao.IdCidade.Value).UsuarioPrefeitura_Tb.FirstOrDefault().Usuario_Tb.IdUsuario;
                using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
                {
                    idSolicitacaoInteracaoCliente = interacoes[0].IdSolicitacaoInteracao;
                    if (interacoes.Count > 1) //Existe resposta da prefeitura
                    {
                        idSolicitacaoInteracaoPrefeitura = interacoes.Where(p=>p.IdUsuarioInteracao == idUsuarioDaPrefeitura).Select(p=> p.IdSolicitacaoInteracao).FirstOrDefault();
                    }
                }

                List<string> tipoSolicitacao = new List<string>();

                tipoSolicitacao.Add(string.Format("<a href='Default.aspx?id={0}'>{1}</a>", solicitacao.IdCidade.Value, solicitacao.Cidade_Tb.DsNome));
                tipoSolicitacao.Add(string.Format("<a href='Default.aspx#idSegmento={0}'>{1}</a>", solicitacao.TipoSolicitacao_Tb.IdSegmento.Value, solicitacao.TipoSolicitacao_Tb.Segmento_Tb.DsSegmento));
                tipoSolicitacao.Add(string.Format("<a href='Default.aspx#idSegmento={0}&idTipoSolicitacao={1}'>{2}</a>", solicitacao.TipoSolicitacao_Tb.IdSegmento.Value, solicitacao.IdTipoSolicitacao, solicitacao.TipoSolicitacao_Tb.DsTipoSolicitacao));

                h3TipoSolicitacao.InnerHtml = string.Join(" > ", tipoSolicitacao.ToArray());

                Turba.DAO.Usuario_Tb usuarioTb = solicitacao.Usuario_Tb;

                lblTituloSolicitacao.InnerText = solicitacao.DsTituloSolicitacao;
                lblSolicitacao.InnerText = solicitacao.DsSolicitacao;
                lnkUsuario.HRef = solicitacao.Usuario_Tb.DsUrlAmigavel;
                lnkUsuario.InnerHtml = usuarioTb.DsNome;
                ltrDataSolicitacao.Text = solicitacao.DtCadastro.ToString("dd.MM.yy");
                
                if(solicitacao.IdUsuarioPolitico != null)
                    ltrNomeVereador.Text = solicitacao.UsuarioPolitico_Tb.Usuario_Tb.DsNome;

                //Alteração da solicitação de apoio do vereador!
                modalPerguntaVereador.Visible = false;
                if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null && Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico)
                {
                    if (solicitacao.IdUsuarioPolitico != null && solicitacao.IdUsuarioPolitico.Value == Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico.Value)
                    {

                        if (solicitacao.FlApoioPolitico == null)
                        {
                            modalPerguntaVereador.Visible = true;
                            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "ExibicacaoDoPopup", "$(document).ready(function(){ $.fancybox.open($('#modalPerguntaVereador')); });", true);
                        }
                    }
                }

                if (usuarioTb.FlTipoLogin == (short)Turba.BLL.Autenticacao.TipoLogin.Turba)
                    ltrArquivo.Text = ("<img src=\"" + (string.IsNullOrEmpty(usuarioTb.DsPathImagem) ? "images/img-solicitante.png" : this.ResolveClientUrl(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensUsuario, usuarioTb.IdUsuario)) + "thumb_50x50_user_" + usuarioTb.IdUsuario.ToString() + System.IO.Path.GetExtension(usuarioTb.DsPathImagem)) + "\" alt=\"\">");
                else
                    ltrArquivo.Text = ("<img src=\"" + (string.IsNullOrEmpty(usuarioTb.DsPathImagem) ? "images/img-solicitante.png" : usuarioTb.DsPathImagem) + "\" alt=\"\">");

                string enderecoSolicitacao = "";
                if (!string.IsNullOrWhiteSpace(solicitacao.DsLogradouro))
                    enderecoSolicitacao += solicitacao.DsLogradouro + ", ";
                if (!string.IsNullOrWhiteSpace(solicitacao.DsLogradouro))
                    enderecoSolicitacao += (string.IsNullOrEmpty(solicitacao.NrLogradouro) ? "S/N" : solicitacao.NrLogradouro) + ", ";
                if (solicitacao.Bairro_Tb != null)
                    enderecoSolicitacao += solicitacao.Bairro_Tb.DsNome + ", ";
                enderecoSolicitacao += "<strong>" + solicitacao.Cidade_Tb.DsNome + " / " + solicitacao.Cidade_Tb.UF_Tb.DsUF + "</strong>";

                lblLocalizacaoSolicitacao.InnerHtml = enderecoSolicitacao.Trim(',').Trim();

                int zoom = 16;
                if (!string.IsNullOrWhiteSpace(solicitacao.DsLogradouro))
                {
                    zoom = 16;
                }
                else
                {
                    if (solicitacao.Bairro_Tb != null)
                    {
                        zoom = 13;
                    }
                    else
                    {
                        zoom = 11;
                    }
                }

                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DadosMapa", "$(window).load(function(){ mapaSolicitacao.setZoom(" + zoom.ToString() + ") });", true);

                apoioPolitico.Visible = false;
                if (solicitacao.FlApoioPolitico != null && solicitacao.FlApoioPolitico.Value && solicitacao.UsuarioPolitico_Tb != null)
                {
                    apoioPolitico.Visible = true;
                    ltrTipoPolitico.Text = "vereador"; //TODO: fazer a triagem de tipo de político
                    ltrNomePolitico.Text = solicitacao.UsuarioPolitico_Tb.Usuario_Tb.DsNome;
                    ltrDtApoio.Text = solicitacao.DtApoioPolitico.Value.ToString("dd.MM.yy");
                    lnkPerfilPolitico.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.UsuarioPolitico_Tb.DsUrlAmigavel;
                    if (string.IsNullOrEmpty(solicitacao.UsuarioPolitico_Tb.Usuario_Tb.DsPathImagem))
                    {
                        imgFotoPolitico.ImageUrl = "images/img-solicitante.png";
                    }
                    else
                    {
                        if (solicitacao.UsuarioPolitico_Tb.Usuario_Tb.DsPathImagem.Contains("http"))
                        {
                            imgFotoPolitico.ImageUrl = solicitacao.UsuarioPolitico_Tb.Usuario_Tb.DsPathImagem;
                        }
                        else
                        {
                            imgFotoPolitico.ImageUrl = string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensUsuario, solicitacao.UsuarioPolitico_Tb.Usuario_Tb.IdUsuario.ToString()) + solicitacao.UsuarioPolitico_Tb.Usuario_Tb.DsPathImagem;
                        }
                    }
                }

                //Literais de apoiadores
                ltrQtdApoia.Text = solicitacao.QtApoioPositivo.ToString();
                ltrQtdNaoApoia.Text = solicitacao.QtApoioNegativo.ToString();
                ltrApoiam.Text = "Apoia" + (solicitacao.QtApoioPositivo > 1 ? "m" : "");
                ltrNaoApoiam.Text = "Não Apoia" + (solicitacao.QtApoioNegativo > 1 ? "m" : "");

                //Documentos
                IList<Turba.DAO.SolicitacaoAnexo_Tb> anexos = null;

                //Recupero todos os anexos
                Turba.BLL.Solicitacao.BLLSolicitacaoAnexo bllAnexo = new Turba.BLL.Solicitacao.BLLSolicitacaoAnexo();
                anexos = bllAnexo.GetAllPorSolicitacao(solicitacao.IdSolicitacao);

                rptAnexosDocumentos.DataSource = bllAnexo.FiltraAnexos(anexos, idSolicitacaoInteracaoCliente.Value, "D");
                rptAnexosDocumentos.DataBind();
                if (rptAnexosDocumentos.Items.Count == 0)
                    rptAnexosDocumentos.Visible = h2ArquivosAnexados.Visible = hrArquivosAnexados.Visible = false;

                //Imagens
                rptAnexosImagens.DataSource = bllAnexo.FiltraAnexos(anexos, idSolicitacaoInteracaoCliente.Value, "I");
                rptAnexosImagens.DataBind();
                if (rptAnexosImagens.Items.Count == 0)
                    divAnexosImagens.Visible = false;

                //Videos
                rptAnexosVideos.DataSource = bllAnexo.FiltraAnexos(anexos, idSolicitacaoInteracaoCliente.Value, "V");
                rptAnexosVideos.DataBind();
                if (rptAnexosVideos.Items.Count == 0)
                    divAnexoVideos.Visible = false;

                //Preenche dados de resposta da prefeitura, se houver
                if (!string.IsNullOrEmpty(solicitacao.DsRespostaSolicitacao))
                {
                    respostaPrefeitura.InnerHtml = solicitacao.DsRespostaSolicitacao;
                }
                else
                {
                    divRespostaPrefeitura.Visible = false;
                    respostaPrefeitura.Visible = false;
                }

                //Arquivos anexados da prefeitura
                rptAnexosPrefeituraDocumentos.DataSource = idSolicitacaoInteracaoPrefeitura == null ? null : bllAnexo.FiltraAnexos(anexos, idSolicitacaoInteracaoPrefeitura.Value, "D");
                rptAnexosPrefeituraDocumentos.DataBind();
                if (rptAnexosPrefeituraDocumentos.Items.Count == 0)
                    rptAnexosPrefeituraDocumentos.Visible = h1AnexadosPrefeitura.Visible = false;

                //Imagens
                rptAnexosImagensPrefeitura.DataSource = idSolicitacaoInteracaoPrefeitura == null ? null : bllAnexo.FiltraAnexos(anexos, idSolicitacaoInteracaoPrefeitura.Value, "I");
                rptAnexosImagensPrefeitura.DataBind();
                if (rptAnexosImagensPrefeitura.Items.Count == 0)
                    divAnexosImagensPrefeitura.Visible = false;

                //Videos
                rptAnexosVideosPrefeitura.DataSource = idSolicitacaoInteracaoPrefeitura == null ? null : bllAnexo.FiltraAnexos(anexos, idSolicitacaoInteracaoPrefeitura.Value, "V");
                rptAnexosVideosPrefeitura.DataBind();
                if (rptAnexosVideosPrefeitura.Items.Count == 0)
                    divAnexosVideosPrefeitura.Visible = false;

                //Avaliação
                if (solicitacao.VrNota != null)
                {
                    avaliacaoCampos.Visible = false;
                    DsComentarioNota.InnerHtml = solicitacao.DsComentarioNota;
                    avaliacaoNota.Attributes.Add("class", "notaAvaliacao estrelas" + solicitacao.VrNota.ToString());
                }
                else
                {
                    DsComentarioNota.Visible = false;
                    avaliacaoNota.Visible = false;

                    //Regra de exibição neste caso
                    /* 1 - Não estou logado - oculta
                     * 2 - Estou logado e não sou o solicitante ou administrador - oculta */
                    lblAvaliacaoNota.Visible = (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null && (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario == solicitacao.IdUsuarioSolicitante || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Administrador || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Master));

                    if (lblAvaliacaoNota.Visible == false)
                        lblAvaliacaoNota.Visible = (solicitacao.DsHashAvaliacaoUsuario != "") &&
                         (Page.Request.QueryString["chave_avaliacao"] != null) &&
                         (Page.Request.QueryString["chave_avaliacao"].ToString() != "") &&
                         (solicitacao.DsHashAvaliacaoUsuario.Equals(Page.Request.QueryString["chave_avaliacao"].ToString()));

                    if (Page.Request.QueryString["chave_avaliacao"] != null)
                        idCA.Value = Page.Request.QueryString["chave_avaliacao"].ToString();
                    else
                        idCA.Value = "";
                }

                //Comentarios facebook
                ltrUrlPagina.Text = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.DsUrlAmigavel;

                string clientScript = "";
                clientScript += "var idSolicitacao = " + idSolicitacao.ToString() + ";\n";
                clientScript += "var latitudeSolicitacao = " + solicitacao.VrLatitude.ToString() + ";\n";
                clientScript += "var longitudeSolicitacao = " + solicitacao.VrLongitude.ToString() + ";\n";
                clientScript += "var tituloMarcadorSolicitacao = '" + solicitacao.DsTituloSolicitacao + "';\n";
                clientScript += "var infoWindowSolicitacao = '" + lblLocalizacaoSolicitacao.InnerHtml + "';\n";
                this.ClientScript.RegisterClientScriptBlock(this.GetType(), "idSolicitacao", clientScript, true);
            }
            else
            {
                Response.Redirect("~/Default.aspx");
            }
        }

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
            imgAnexoImagem.ImageUrl = this.ResolveClientUrl(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, anexo.SolicitacaoInteracao_Tb.IdSolicitacao)) + "thumb_136x103_" + anexo.DsPath;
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

    protected void rptAnexosVideos_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.SolicitacaoAnexo_Tb anexo = (Turba.DAO.SolicitacaoAnexo_Tb)e.Item.DataItem;
            HyperLink lnkVideo = (HyperLink)e.Item.FindControl("lnkVideo");
            Image imgVideo = (Image)e.Item.FindControl("imgVideo");

            //Se a extensão for nula é porque já finalizou o upload para o youtube
            if (anexo.DsExtensaoArquivo == null)
            {
                lnkVideo.CssClass = "simple-modal";
                lnkVideo.Attributes.Add("data-video-id", anexo.DsPath);
                lnkVideo.NavigateUrl = "http://www.youtube.com/embed/" + anexo.DsPath;
                imgVideo.ImageUrl = "http://img.youtube.com/vi/" + anexo.DsPath + "/0.jpg";
            }
            else
            {

                lnkVideo.Attributes.Add("onclick", "return false;");
                lnkVideo.NavigateUrl = "javascript:;";
                lnkVideo.Style.Add("cursor", "default");
                imgVideo.ImageUrl = "~/Images/video_default-197x133.jpg";
            }
        }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string AlteraQtdApoio(int idSolicitacao, bool positivo)
    {
        //Verifica se tem usuário logado
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            return "Você precisa estar conectado para realizar esta ação.";

        return new Turba.BLL.Solicitacao.BLLSolicitacaoApoio().CadastrarApoio(idSolicitacao, Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario, positivo);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string BuscaDadosApoio(int idSolicitacao)
    {
        if (idSolicitacao <= 0)
            return "Não conseguimos localizar a solicitação, tente novamente.";
        Turba.DAO.Solicitacao_Tb solicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao().GetById(idSolicitacao);
        string json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new SolicitacaoApoio()
        {
            qtdPositivo = solicitacao.QtApoioPositivo.ToString(),
            qtdNegativo = solicitacao.QtApoioNegativo.ToString()
        });
        return json;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string SalvarNotaResposta(int idSolicitacao, int nota, string comentario, string codigo_resposta)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            return "Você precisa estar logado para realizar esta ação.";
        return new Turba.BLL.Solicitacao.BLLSolicitacao().DefinirNotaSolicitacao(idSolicitacao, Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario, nota, comentario, codigo_resposta, HttpContext.Current.Request.UserHostAddress);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string ApoioPolitico(int idSolicitacao, bool apoio, string dsMotivo)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            return "Você precisa estar logado para realizar esta ação.";
        return new Turba.BLL.Solicitacao.BLLSolicitacao().CadastrarApoio(idSolicitacao, apoio, dsMotivo);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string ReportarAbuso(int idSolicitacao)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            return "Você deve estar logado para reportar esta solicitação!";

        return new Turba.BLL.Solicitacao.BLLSolicitacao().ReportarAbuso(idSolicitacao);

    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string CadastrarLike(int idSolicitacao, bool like)
    {
        if (idSolicitacao <= 0)
            return "Erro ao selecionar solicitação.";
        using (Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao())
        {
            Turba.DAO.Solicitacao_Tb solicitacaoTb = bllSolicitacao.GetById(idSolicitacao);
            Turba.DAO.FacebookUrlData likeData = Turba.BLL.Utilitarios.Facebook.GetCountByUrl(Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacaoTb.DsUrlAmigavel);
            solicitacaoTb.QtLikes = Convert.ToInt32(likeData.total_count);
            bllSolicitacao.Gravar(solicitacaoTb);
        }
        return "";
    }

    /// <summary>
    /// Classe de apoio para a serialização do json
    /// </summary>
    class SolicitacaoApoio
    {
        public String qtdPositivo { get; set; }
        public String qtdNegativo { get; set; }
    }

}
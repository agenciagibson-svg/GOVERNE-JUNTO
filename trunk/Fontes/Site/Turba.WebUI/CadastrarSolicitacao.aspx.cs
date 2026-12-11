using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Turba.BLL.Utilitarios;
using System.Web.Script.Serialization;
using Turba.DAO;

public partial class _CadastrarSolicitacao : FormBase, IHttpHandler
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrMapaJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/mapa.js")).LastWriteTime.Ticks.ToString();
        ltrCadastrarSolicitacaoJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/CadastrarSolicitacao.js")).LastWriteTime.Ticks.ToString();
        ltrScriptsWizardjs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Wizard.js")).LastWriteTime.Ticks.ToString();
        ltrCssWizardcss.Text = new System.IO.FileInfo(Server.MapPath("~/Css/Wizard.css")).LastWriteTime.Ticks.ToString();
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "IdCidadeSelecionada", "var nomeCidadeSelecionadaStr = '" + new Turba.BLL.Cadastro.BLLCidade().GetById(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada).DsNome + "';", true);
        if (!IsPostBack)
        {
            /*
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico)
                spanVereador.InnerHtml = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.DsNome;
            else
            {
                if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Assessor ||
                    Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.ChefeGabinete)
                {
                    UsuarioPolitico_Tb up = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetById(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPoliticoAssessor.Value);
                    spanVereador.InnerHtml = up.Usuario_Tb.DsNome;
                }
                else
                {
                    spanVereador.InnerHtml = "Nenhum vereador foi selecionado.";
                }
            }
            */
            btnLocalizarViaGps.Visible = Turba.BLL.Utilitarios.Mobile.isMobileBrowser();
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            {
                Response.Redirect("~/Default.aspx");
            }
            else
                if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
            {
                Response.Redirect("~/Default.aspx");
            }
            
            /* Alteração do Cadastro de Dados do Usuário quando o usuário logado for vereador
            passoDadosUsuario.Visible = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico
                || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Assessor;
            passoVereador.Visible = !passoDadosUsuario.Visible;
            
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "IsVereador", "var IsVereador = " + (passoDadosUsuario.Visible ? "true" : "false") + ";", true);
            if (passoDadosUsuario.Visible)
                PopulaDadosPassoDadosUsuario();
            */
            bool isMobile = Turba.BLL.Utilitarios.Mobile.isMobileBrowser();
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "TipoCaixaFB", "var displayTipo = '" + (isMobile ? "touch" : "dialog") + "';", true);

            Turba.DAO.Usuario_Tb usuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);

            if (string.IsNullOrEmpty(usuario.DsNome) || (usuario.DtNascimento == null) || string.IsNullOrEmpty(usuario.DsEmail) || string.IsNullOrEmpty(usuario.CdUF) || (usuario.IdCidade == null) || (usuario.IdBairro == null))
            {
                Response.Redirect("~/ComplementarCadastro.aspx?msg=complemento");
            }

            //Carregar segmento
            rptSegmentos.DataSource = new Turba.BLL.Cadastro.BLLSegmento().GetAllComTipo(Turba.BLL.Solicitacao.TipoSegmento.Solicitacao);
            rptSegmentos.DataBind();


            Turba.DAO.Cidade_Tb cidadeTb;
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdCidade == Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada)
            {
                cidadeTb = new Turba.BLL.Cadastro.BLLCidade().GetById(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdCidade);
            }
            else
            {
                cidadeTb = new Turba.BLL.Cadastro.BLLCidade().GetById(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
            }
            Turba.DAO.Usuario_Tb usuarioTb = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);

            //Verifico se a cidade do usuário é igual a cidade selecionada
            //Caso contrário, preencho apenas o estado e a cidade

            /*
            //Preencho o drop com o nome dos políticos daquela cidade que estão cadastrados
            rptPoliticos.DataSource = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetPorCidade(cidadeTb.IdCidade);
            rptPoliticos.DataBind();
            */
            //Carregar os estados no ddl
            ddlEstado.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAll();
            ddlEstado.DataTextField = "DsUF";
            ddlEstado.DataValueField = "CdUF";
            ddlEstado.DataBind();
            ddlEstado.Items.Insert(0, new ListItem("Selecione um estado", ""));
            ddlEstado.Items.FindByValue(cidadeTb.CdUF).Selected = true;

            //Preenche as cidades no ddl
            ddlCidade.DataSource = new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(cidadeTb.UF_Tb.CdUF);
            ddlCidade.DataTextField = "DsNome";
            ddlCidade.DataValueField = "IdCidade";
            ddlCidade.DataBind();
            ddlCidade.Items.Insert(0, new ListItem("Selecione uma cidade", ""));
            ddlCidade.Items.FindByValue(cidadeTb.IdCidade.ToString()).Selected = true;
            /*
            ddlGrupos.Items.Clear();
            ddlGrupos.DataSource = new Turba.BLL.Eleitor.BLLGrupoEleitor().GetGrupos(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPoliticoAssessor, null, null, null, Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.NomeC);
            ddlGrupos.DataBind();
            ddlGrupos.Items.Insert(0, new ListItem("Selecione um grupo", ""));
            */
            string enderecoInicialJs;

            if (usuarioTb.IdCidade == Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada)
            {
                //Preenche bairros no ddl
                ddlBairro.DataSource = cidadeTb.Bairro_Tb.OrderBy(bairro => bairro.DsNome).ToList();
                ddlBairro.DataTextField = "DsNome";
                ddlBairro.DataValueField = "IdBairro";
                ddlBairro.DataBind();
                ddlBairro.Items.Insert(0, new ListItem("Selecione um bairro", ""));
                ddlBairro.Items.FindByValue(usuarioTb.IdBairro.ToString()).Selected = true;

                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Endereco", "var dsLogradouroCS = '" + usuarioTb.DsLogradouro + (string.IsNullOrWhiteSpace(usuarioTb.NrLogradouro) ? "" : ", " + usuarioTb.NrLogradouro) + "';", true);

                enderecoInicialJs = !string.IsNullOrWhiteSpace(usuarioTb.DsLogradouro) ? usuarioTb.DsLogradouro + ", " : "";
                enderecoInicialJs += string.Format("{0}, {1}", cidadeTb.DsNome, cidadeTb.UF_Tb.DsUF);

            }
            else
            {

                //Preenche bairros no ddl
                ddlBairro.DataSource = new Turba.BLL.Comparador.BLLBairro().GetAllAtivosPorCidade(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
                ddlBairro.DataTextField = "DsNome";
                ddlBairro.DataValueField = "IdBairro";
                ddlBairro.DataBind();
                ddlBairro.Items.Insert(0, new ListItem("Selecione um bairro", ""));

                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Endereco", "var dsLogradouroCS = '';", true);
                enderecoInicialJs = cidadeTb.DsNome + ", " + cidadeTb.UF_Tb.CdUF;
            }

            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "IsCidadeDiferente", "var boolIsDiferente = " + (usuarioTb.IdCidade != Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada ? "true" : "false") + ";", true);
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DefinicoesFileUpload", "var tamanhoMaximoArquivo = " + Turba.BLL.Constantes.AppSettings.TamanhoMaximoEmBytesArquivoUpload + "; var extensoesPermitidas = [" + string.Join(", ", Turba.BLL.Constantes.AppSettings.ExtensaoImagem.Concat(Turba.BLL.Constantes.AppSettings.ExtensaoDocumento).Concat(Turba.BLL.Constantes.AppSettings.ExtensaoVideo).Select(p => "\"" + p.Substring(1) + "\"")) + "];", true);

            //Seta no mapa o geocoder
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DefinicoesMaps", "var enderecoInicial = '" + enderecoInicialJs + "';", true);
        }
    }

    public void PopulaDadosPassoDadosUsuario()
    {/*
        ddlEstadoUsuario.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAll();
        ddlEstadoUsuario.DataBind();
        ddlEstadoUsuario.Items.Insert(0, new ListItem("Selecione um estado", ""));

        ddlCidadeUsuario.Items.Clear();
        ddlCidadeUsuario.Items.Insert(0, new ListItem("Selecione um estado primeiro", ""));

        ddlBairroUsuario.Items.Clear();
        ddlBairroUsuario.Items.Insert(0, new ListItem("Selecione uma cidade primeiro", ""));*/
    }

    public void rptPoliticos_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            UsuarioPolitico politico = (UsuarioPolitico)e.Item.DataItem;
            HtmlImage imgPolitico = (HtmlImage)e.Item.FindControl("imgPolitico");
            if (string.IsNullOrEmpty(politico.DsPathImagem))
            {
                imgPolitico.Src = "images/img-solicitante.png";
            }
            else
            {
                if (politico.DsPathImagem.Contains("http"))
                {
                    imgPolitico.Src = politico.DsPathImagem;
                }
                else
                {
                    //imgPolitico.Src = string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensUsuario, politico.IdUsuarioPolitico.ToString()) + politico.DsPathImagem;
                    imgPolitico.Src = Page.ResolveClientUrl(politico.DsPathImagem);
                }
            }
        }
    }

    public void rptSegmentos_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Image imgIconeSegmento = (Image)e.Item.FindControl("imgIconeSegmento");
            Segmento_Tb segmento = (Segmento_Tb)e.Item.DataItem;
            if (segmento != null && imgIconeSegmento != null)
            {
                imgIconeSegmento.ImageUrl = string.IsNullOrWhiteSpace(segmento.DsIcone) ? "Images/UserIconCadastrarSolicitacao.png" : segmento.DsIcone;
            }
        }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<Turba.BLL.Cadastro.DDLTipoSolicitacao> CarregarTipoSolicitacao(int IdSegmento)
    {
        List<Turba.BLL.Cadastro.DDLTipoSolicitacao> listTipoSolicitacao = new Turba.BLL.Cadastro.BLLTipoSolicitacao().GetAllBySegmento(IdSegmento).ToList();

        return listTipoSolicitacao;

    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static EnderecoTipo RetornaEndereco(string _Cep)
    {
        Turba.BLL.Utilitarios.EnderecoTipo retorno = new EnderecoTipo();
        string strEndereco = Turba.BLL.Utilitarios.Endereco.RetornaEndereco(_Cep);
        JavaScriptSerializer js = new JavaScriptSerializer();
        retorno = (EnderecoTipo)js.Deserialize<EnderecoTipo>(strEndereco);
        return retorno;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<Turba.BLL.Cadastro.DDLCidade> RetornaCidades(string _Estado)
    {
        return new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstadoDdl(_Estado);
    }


    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<Turba.BLL.Comparador.DDLBairro> RetornaBairros(int _IdCidade)
    {
        return new Turba.BLL.Comparador.BLLBairro().GetAllAtivosPorEstadoDdl(_IdCidade);

    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<string> GetLatitudeLongitude(int _IdCidade)
    {
        if (_IdCidade == -1)
        {
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null)
                _IdCidade = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdCidade;
        }
        return new Turba.BLL.Cadastro.BLLCidade().GetLatitudeLongitude(_IdCidade);
    }


    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string CadastrarSolicitacao(int idSegmento, int idTipoSolicitacao, int? idGrupo, int? idPolitico, int? idBairro, int? idCidade, string dsLogradouro, string vrNumeroLogradouro, string dsTituloSolicitacao, string dsDescricaoSolicitacao, string vrLatitude, string vrLongitude, Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.Solicitacao_Anexo[] arrayAnexos, Turba.DAO.EleitorCompleto dadosUsuario, string mensagemFacebook, string dtNascimentoEleitor)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            return "Você precisa estar logado para realizar esta ação!";
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico)
        {
            idPolitico = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico;
        }
        return new Turba.BLL.Solicitacao.BLLSolicitacao().Inserir(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario, idSegmento, idTipoSolicitacao, idGrupo, idPolitico, idBairro, idCidade, dsLogradouro, vrNumeroLogradouro, dsTituloSolicitacao, dsDescricaoSolicitacao, vrLatitude, vrLongitude, arrayAnexos, HttpContext.Current.Request.UserHostAddress, dadosUsuario, mensagemFacebook, dtNascimentoEleitor);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string Inserir(string IdCidade, string IdBairro, String CdUf, string IdTipoSolicitacao, string IdUsuarioSolicitante, String DsTituloSolicitacao, String DsSolicitacao, String CdCep, String DsLogradouro, string NrLogradouro, String DsComplemento, String VrLatitude, String VrLongitude, Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.Solicitacao_Anexo[] Anexos)
    {
        if (IdUsuarioSolicitante == "")
        {
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
                return "Favor logar no sistema ou efetuar o cadastro";
            IdUsuarioSolicitante = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario.ToString();
        }

        Turba.BLL.Solicitacao.BLLSolicitacao NovaSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao();
        return NovaSolicitacao.Inserir(Convert.ToInt32(IdCidade), (string.IsNullOrEmpty(IdBairro) ? null : (int?)Convert.ToInt32(IdBairro)), CdUf, Convert.ToInt32(IdTipoSolicitacao), Convert.ToInt32(IdUsuarioSolicitante), DsTituloSolicitacao, DsSolicitacao, CdCep, DsLogradouro, NrLogradouro, DsComplemento, VrLatitude, VrLongitude, Anexos, HttpContext.Current.Request.UserHostAddress);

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
    public static IList<Turba.DAO.UsuarioPolitico> AtualizaPoliticos(int idCidade)
    {
        IList<Turba.DAO.UsuarioPolitico> politicos = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetPorCidade(idCidade);
        foreach (UsuarioPolitico pol in politicos)
        {
            if (string.IsNullOrEmpty(pol.DsPathImagem))
            {
                pol.DsPathImagem = "images/img-solicitante.png";
            }
            else
            {
                if (!pol.DsPathImagem.Contains("http"))
                {
                    pol.DsPathImagem = string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensUsuario, pol.IdUsuarioPolitico.ToString()) + pol.DsPathImagem;
                }
            }
        }
        return politicos;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string GetReverseGeocode(string lat, string lng)
    {
        return Turba.BLL.Utilitarios.GoogleMaps.ReverseGeocode(lat, lng);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static JsonReturnObject RecuperaDadosEleitor(string email)
    {
        JsonReturnObject jro = new JsonReturnObject()
        {
            Status = 500,
            Data = null
        };

        if (!Turba.BLL.Utilitarios.Validacao.ValidarEmail(email))
        {
            jro.Status = 404;
            jro.Data = "E-mail inválido.";
            return jro;
        }

        try
        {
            EleitorCompleto eleitorTb = new Turba.BLL.Eleitor.BLLEleitor().GetEleitorByEmail(email);
            jro.Data = eleitorTb == null ? null : eleitorTb;
            jro.Status = 200;
        }
        catch (Exception ex)
        {
            jro.Status = 501;
            jro.Data = ex.Message;
        }

        return jro;
    }

    /*
    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<Turba.BLL.Cadastro.DDLSegmento> CarregarSeguimento()
    {
        return new Turba.BLL.Cadastro.BLLSegmento().GetAllDDL();
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<Turba.BLL.Cadastro.DDLEstado> CarregarEstado()
    {
        return new Turba.BLL.Cadastro.BLLEstado().GetEstadoDDl();
    }
     * */
}
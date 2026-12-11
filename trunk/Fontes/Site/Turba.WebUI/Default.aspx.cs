using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Turba.DAO;

public partial class _Default : FormBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SiteMaster master = (SiteMaster)this.Master;
        master.CanonicalUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + "Default.aspx";

        if (!Turba.BLL.Performance.Cache.FileCacheControler.DeveExecutarPageLoad(this))
            return;

        ltrDefaultJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Default.js")).LastWriteTime.Ticks.ToString();

        if (!Page.IsPostBack && !string.IsNullOrEmpty(Request.QueryString["id"]))
        {
            if (Request.QueryString["id"] != null)
                Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada = Convert.ToInt32(Request.QueryString["id"]);
        }


        if (!Page.IsPostBack)
        {

            rptUtilidadePublica.DataSource = new Turba.BLL.Cadastro.BLLDestaque().GetAll(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada, 3);
            rptUtilidadePublica.DataBind();
            rptUtilidadePublica.Visible = rptUtilidadePublica.Items.Count > 0;

            //Relacionados com cidade
            PopularSolicitacoesMapa();
            PopularEvolucaoSolicitacoes();
            popularSolicitacoesMaisApoio();
            //popularPrincipaisSolicitantesLike();
            popularSolicitacoesPorTipo();
            popularBairrosMaisAtendidos();
            popularUltimasFotosPublicadas();
            popularUltimasSolicitacoes();
            popularUltimosVideosPublicados();
            popularPrincipaisSolicitantes();
            PopularConhecimentos();
            popularUltimasRespondidasCidade();
            DefininePosicaoCidadeMapa();

            rptTopVereadores.DataSource = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetPoliticosMaisAtivosPorCidade(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada, 5);
            rptTopVereadores.DataBind();

            //Não está relacionado com cidade
            popularMelhoresCidades();
            int qtdSolicitacoesCadastradas, qtdSolicitacoesRespondidas, qtdSolicitacoesAvaliadas, maxEntreAsTres;
            qtdSolicitacoesCadastradas = new Turba.BLL.Solicitacao.BLLSolicitacao().GetQuantityCadastradasPorCidade(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
            qtdSolicitacoesRespondidas = new Turba.BLL.Solicitacao.BLLSolicitacao().GetQuantityRespondidasPorCidade(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
            qtdSolicitacoesAvaliadas = new Turba.BLL.Solicitacao.BLLSolicitacao().GetQuantityAvaliadasPorCidade(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
            maxEntreAsTres = (qtdSolicitacoesCadastradas > qtdSolicitacoesRespondidas ? (qtdSolicitacoesCadastradas > qtdSolicitacoesAvaliadas ? qtdSolicitacoesCadastradas : qtdSolicitacoesAvaliadas) : qtdSolicitacoesRespondidas > qtdSolicitacoesAvaliadas ? qtdSolicitacoesRespondidas : qtdSolicitacoesAvaliadas);
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "iQtdSolicitacoesCadastradas", "var iQtdSolicitacoesCadastradas = " + qtdSolicitacoesCadastradas.ToString() + ";", true);
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "iQtdSolicitacoesRespondidas", "var iQtdSolicitacoesRespondidas = " + qtdSolicitacoesRespondidas.ToString() + ";", true);
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "iQtdSolicitacoesAvaliadas", "var iQtdSolicitacoesAvaliadas = " + qtdSolicitacoesAvaliadas.ToString() + ";", true);
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "iMaxQtd", "var iMaxQtd = " + maxEntreAsTres.ToString() + ";", true);
        }

        Turba.BLL.Autenticacao.Usuario usuario = Turba.BLL.Autenticacao.Usuario.UsuarioAtual;
        int? idUsuarioPolitico = usuario == null ? null : usuario.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico ?
            usuario.IdUsuarioPolitico.Value : usuario.IdUsuarioPoliticoAssessor;
        divCalendario.Visible = idUsuarioPolitico != null;
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null && idUsuarioPolitico != null)
        {

            ltrIdUsuarioPolitico.Text = idUsuarioPolitico.ToString();
            int? idUsuarioAssessor = usuario.IdUsuarioPoliticoAssessor != null ? (int?)usuario.IdUsuario : null;
            ltrIdUsuarioAssessor.Text = idUsuarioAssessor == null ? "null" : idUsuarioAssessor.Value.ToString();

            DateTime dataInicio = new DateTime(2013, DateTime.Now.Month, 1, 0, 0, 0);
            DateTime dataFinal = dataInicio.AddMonths(1).AddSeconds(-1);
            IList<Solicitacao_Tb> atividades = new Turba.BLL
                                                    .Solicitacao
                                                    .BLLSolicitacao()
                                                    .RecuperaSolicitacoes(idUsuarioPolitico.Value,
                                                    idUsuarioAssessor,
                                                    dataInicio, dataFinal);

            string objDiasComEvento = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(
                    atividades
                        .Distinct()
                        .Select(p => p.DataInicio.Value.Day));

            dataInicio = Convert.ToDateTime((DateTime.Now.ToString("dd/MM/yyyy")));
            dataFinal = dataInicio.AddDays(1).AddSeconds(-1);

           /* ltrDiasComEvento.Text = objDiasComEvento;
            rptEventosDia.DataSource = atividades = new Turba.BLL
                                                    .Solicitacao
                                                    .BLLSolicitacao()
                                                    .RecuperaSolicitacoes(idUsuarioPolitico.Value,
                                                    idUsuarioAssessor,
                                                    dataInicio, dataFinal);
            rptEventosDia.DataBind();*/
        }
    }

    private void PopularConhecimentos()
    {
        rptConhecimentos.DataSource = new Turba.BLL.Cadastro.BLLNoticia().GetNoticiasFiltro(null, null, null, null, Turba.BLL.Cadastro.TipoOrdenacaoNoticia.CadastroD, 0, 5);
        rptConhecimentos.DataBind();
    }

    protected void rptUtilidadePublica_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            HtmlImage imgImagemDestaque = (HtmlImage)e.Item.FindControl("imgImagemDestaque");
            Turba.DAO.Destaque_Tb destaque = (Turba.DAO.Destaque_Tb)e.Item.DataItem;
            imgImagemDestaque.Src = this.Page.ResolveUrl(Turba.BLL.Constantes.AppSettings.DiretorioImagensDestaque + destaque.DsPathImagem);
        }
    }

    private void DefininePosicaoCidadeMapa()
    {
        Turba.DAO.Cidade_Tb cidadeAtualTb = new Turba.BLL.Cadastro.BLLCidade().GetById(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
        string vrLatitude = "-8.624472";
        string vrLongitude = "-53.195801";
        decimal vrZoom = 4m;

        if (!string.IsNullOrWhiteSpace(cidadeAtualTb.VrLatitude))
            vrLatitude = cidadeAtualTb.VrLatitude;
        if (!string.IsNullOrWhiteSpace(cidadeAtualTb.VrLongitude))
            vrLongitude = cidadeAtualTb.VrLongitude;
        if (cidadeAtualTb.VrZoom != null)
            vrZoom = cidadeAtualTb.VrZoom.Value;

        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DefininePosicaoCidadeMapa", "var cidadeVrLatitude = \"" + vrLatitude + "\"; var cidadeVrLongitude = \"" + vrLongitude + "\"; var cidadeVrZoom = " + vrZoom.ToString(System.Globalization.CultureInfo.InvariantCulture) + ";", true);
    }

    #region REPEATERS MELHORES/PIORES CIDADES

    public void popularMelhoresCidades()
    {
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DefinineRankingCidades", "var valoresRankingCidades = " + new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new Turba.BLL.Solicitacao.BLLSolicitacao().GetMelhoresAssessores()) + ";", true);
        //this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DefinineRankingCidades", "var valoresRankingCidades = " + new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new Turba.BLL.Solicitacao.BLLSolicitacao().GetMelhoresCidadesPorEstado(null, null, 0, 0)) + ";", true);
    }

    #endregion

    #region REPEATERS SOLICITACOES

    private void PopularSolicitacoesMapa()
    {
        int flTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
        IList<Turba.DAO.SolicitacaoHome> listaSolicitacoesHome = ObterSolicitacoesMapa(null, null, null, flTipoSolicitacao);
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "PopularSolicitacoesMapa", "var listaSolicitacoes = " + new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(listaSolicitacoesHome) + ";", true);

        PopularSegmentoSolicitacao(null, listaSolicitacoesHome);
        PopularStatusSolicitacao(null, listaSolicitacoesHome);

        PopularFiltrosSolicitacao(null, null, null, null, null, null, null);
    }

    private void PopularSegmentoSolicitacao(int? idSegmento, IList<Turba.DAO.SolicitacaoHome> listaSolicitacoesHome)
    {
        var listaSegmento = listaSolicitacoesHome.GroupBy(p => new { p.IdSegmento, p.DsSegmento }).Select(p => new ItemSegmentoAuxiliar() { Id = (int?)p.Key.IdSegmento, DsNome = p.Key.DsSegmento, QtdSolicitacao = p.Count(), FlSelecionado = p.Key.IdSegmento == idSegmento }).ToList();
        listaSegmento.Insert(0, new ItemSegmentoAuxiliar() { Id = null, DsNome = "Todas Solicitações", QtdSolicitacao = listaSolicitacoesHome.Count, FlSelecionado = idSegmento == null });

        rptSegmentoSolicitacao.DataSource = listaSegmento;
        rptSegmentoSolicitacao.DataBind();

        rptSegmentoSolicitacaoSelect.DataSource = listaSegmento; // lourenço
        rptSegmentoSolicitacaoSelect.DataBind();    //lourenço
    }

    private void PopularStatusSolicitacao(int? idStatus, IList<Turba.DAO.SolicitacaoHome> listaSolicitacoesHome)
    {
        var listaStatus = listaSolicitacoesHome.GroupBy(p => new { p.IdStatusSolicitacao, p.DsStatusSolicitacao }).Select(p => new ItemSegmentoAuxiliar() { Id = (int?)p.Key.IdStatusSolicitacao, DsNome = p.Key.DsStatusSolicitacao, QtdSolicitacao = p.Count(), FlSelecionado = p.Key.IdStatusSolicitacao == idStatus }).ToList();
        listaStatus.Insert(0, new ItemSegmentoAuxiliar() { Id = null, DsNome = "Todas", QtdSolicitacao = listaSolicitacoesHome.Count, FlSelecionado = idStatus == null });

        rptStatusSolicitacao.DataSource = listaStatus;
        rptStatusSolicitacao.DataBind();
    }

    private void PopularFiltrosSolicitacao(string valorBusca, int? idUsuario, int? idSegmento, int? idTipoSolicitacao, int? idStatus, int? idBairro, int? flTipoSolicitacao)
    {
        List<ItemFiltroSolicitacao> listaItemFiltro = new List<ItemFiltroSolicitacao>();

        if (!string.IsNullOrWhiteSpace(valorBusca))
            listaItemFiltro.Add(new ItemFiltroSolicitacao() { DsCampo = "valorBusca", DsNome = "Busca por: " + valorBusca });

        if (idUsuario != null)
            listaItemFiltro.Add(new ItemFiltroSolicitacao() { DsCampo = "idUsuario", DsNome = "Solicitante: " + new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(idUsuario.Value).DsNome });

        if (idBairro != null)
            listaItemFiltro.Add(new ItemFiltroSolicitacao() { DsCampo = "idBairro", DsNome = "Bairro: " + new Turba.BLL.Comparador.BLLBairro().GetById(idBairro.Value).DsNome });

        if (idSegmento != null)
            listaItemFiltro.Add(new ItemFiltroSolicitacao() { DsCampo = "idTipoSolicitacao=&idSegmento", DsNome = "Segmento: " + new Turba.BLL.Cadastro.BLLSegmento().GetById(idSegmento.Value).DsSegmento });

        if (idTipoSolicitacao != null)
            listaItemFiltro.Add(new ItemFiltroSolicitacao() { DsCampo = "idTipoSolicitacao", DsNome = "Tipo de Solicitação: " + new Turba.BLL.Cadastro.BLLTipoSolicitacao().GetById(idTipoSolicitacao.Value).DsTipoSolicitacao });

        if (idStatus != null)
            listaItemFiltro.Add(new ItemFiltroSolicitacao() { DsCampo = "idStatus", DsNome = "Situação: " + new Turba.BLL.Solicitacao.BLLStatusSolicitacao().GetById(idStatus.Value).DsStatusSolicitacao });
        /*
        if (flTipoSolicitacao != null)
            listaItemFiltro.Add(new ItemFiltroSolicitacao() { DsCampo = "flTipoSolicitacao", DsNome = "Visão: " + (flTipoSolicitacao.Value == 1 ? "Solicitações" : "Atividades") });
        else
            listaItemFiltro.Add(new ItemFiltroSolicitacao() { DsCampo = "flTipoSolicitacao", DsNome = "Visão: " + "Solicitações" });
        */
        rptFiltrosSolicitacao.DataSource = listaItemFiltro;
        rptFiltrosSolicitacao.DataBind();

        if (rptFiltrosSolicitacao.Items.Count == 0)
            divFiltrosSolicitacao.Attributes.Add("style", "display: none");
    }

    private IList<Turba.DAO.SolicitacaoHome> ObterSolicitacoesMapa(string valorBusca, int? idUsuarioSolicitante, int? idBairro)
    {
        int flTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
        return ObterSolicitacoesMapa(valorBusca, idUsuarioSolicitante, idBairro, flTipoSolicitacao);
        //return ObterSolicitacoesMapa(valorBusca, idUsuarioSolicitante, idBairro, null);
    }

    private IList<Turba.DAO.SolicitacaoHome> ObterSolicitacoesMapa(string valorBusca, int? idUsuarioSolicitante, int? idBairro, int? flTipoSolicitacao)
    {
        Turba.BLL.Solicitacao.FlTipoSolicitacao? tipoSolicitacao = (flTipoSolicitacao == null ? Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao : (Turba.BLL.Solicitacao.FlTipoSolicitacao?)Enum.Parse(typeof(Turba.BLL.Solicitacao.FlTipoSolicitacao), flTipoSolicitacao.ToString()));
        IList<Turba.DAO.SolicitacaoHome> listaSolicitacoesHome = new Turba.BLL.Solicitacao.BLLSolicitacao().GetSolicitacoesHome(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada, valorBusca, valorBusca, valorBusca, valorBusca, idUsuarioSolicitante, idBairro, 0, 5000, tipoSolicitacao);

        for (int i = 0; i < listaSolicitacoesHome.Count; i++)
        {
            listaSolicitacoesHome[i].DsIconeMapa = Turba.BLL.Constantes.AppSettings.URLAcessoSite + new Turba.BLL.Cadastro.BLLSegmento().GetById(listaSolicitacoesHome[i].IdSegmento).DsIconeMapa;
            if (!string.IsNullOrWhiteSpace(listaSolicitacoesHome[i].DsPathImagem))
            {
                if (System.IO.File.Exists(Server.MapPath(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, listaSolicitacoesHome[i].IdSolicitacao) + "thumb_67x50_" + listaSolicitacoesHome[i].DsPathImagem)))
                {
                    listaSolicitacoesHome[i].DsPathImagemPequena = this.ResolveUrl(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, listaSolicitacoesHome[i].IdSolicitacao) + "thumb_67x50_" + listaSolicitacoesHome[i].DsPathImagem);
                    listaSolicitacoesHome[i].DsPathImagem = this.ResolveUrl(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, listaSolicitacoesHome[i].IdSolicitacao) + "thumb_95x67_" + listaSolicitacoesHome[i].DsPathImagem);
                }
                else
                {
                    listaSolicitacoesHome[i].DsPathImagem = "Images/sample/articleHome.jpg";
                }
            }
            else
              listaSolicitacoesHome[i].DsPathImagem = "Images/sample/articleHome.jpg";
        }

        return listaSolicitacoesHome;
    }

    private void PopularEvolucaoSolicitacoes()
    {
        ltrCidade.Text = new Turba.BLL.Cadastro.BLLCidade().GetById(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada).DsNome;

        IList<Turba.DAO.EvolucaoSolicitacaoCidade> listaEvolucao = new Turba.BLL.Solicitacao.BLLSolicitacao().GetEvolucaoSolicitacoesCidade(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
        Turba.DAO.EvolucaoSolicitacaoCidade ultimoResultado = listaEvolucao.Last();

        ltrResultadoCidade.Text = ((ultimoResultado.QtdSolicitacaoAvaliadas == 0 || ultimoResultado.PercSolicitacaoBemAvaliada >= 0.6m) ? "Aprovado" : "Reprovado");

        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DefinineEvolucaoSolicitacoes", "var valoresEvolucaoSolicitacoes = " + new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(listaEvolucao) + ";", true);
    }

    /*
    private void popularPrincipaisSolicitantesLike()
    {
        rptPrincipaisSolicitantesPorLike.DataSource = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetUsuarioAtivoPorLike(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
        rptPrincipaisSolicitantesPorLike.DataBind();
    }
    */

    private void popularUltimasRespondidasCidade()
    {
        rptUltimasRespondidas.DataSource = new Turba.BLL.Solicitacao.BLLSolicitacao().GetSolicitacoesRespondidasByCidade(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada,0,5);
        rptUltimasRespondidas.DataBind();
    }

    private void popularSolicitacoesMaisApoio()
    {
        rptSolicitacoesMaisApoio.DataSource = new Turba.BLL.Solicitacao.BLLSolicitacao().GetSolicitacoesMaisApoio(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
        rptSolicitacoesMaisApoio.DataBind();
    }

    protected void rptConhecimentos_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Noticia_Tb noticiaTb = (Noticia_Tb)e.Item.DataItem;
            HtmlAnchor lnkConhecimento1 = (HtmlAnchor)e.Item.FindControl("lnkConhecimento1");
            HtmlAnchor lnkConhecimento2 = (HtmlAnchor)e.Item.FindControl("lnkConhecimento2");
            HtmlAnchor lnkConhecimento3 = (HtmlAnchor)e.Item.FindControl("lnkConhecimento3");
            string link = !string.IsNullOrWhiteSpace(noticiaTb.DsUrlExterna) ? noticiaTb.DsUrlExterna : noticiaTb.DsUrlAmigavel;
            string track = "track('" + noticiaTb.DsTituloNoticia + "', 'Acesso', 'UltimosConhecimentos');";
            if (lnkConhecimento1 != null)
            {
                lnkConhecimento1.HRef = link;
                lnkConhecimento1.Attributes.Add("onclick", track);
            }
            if (lnkConhecimento2 != null)
            {
                lnkConhecimento2.HRef = link;
                lnkConhecimento2.Attributes.Add("onclick", track);
            }
            if (lnkConhecimento3 != null)
            {
                lnkConhecimento3.HRef = link;
                lnkConhecimento3.Attributes.Add("onclick", track);
            }
        }
    }

    protected void rptSolicitacoes_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.Solicitacao_Tb solicitacaoTb = (Turba.DAO.Solicitacao_Tb)e.Item.DataItem;

            Literal ltrArquivo = (Literal)e.Item.FindControl("lnkImagem");
            Literal ltrQtCurtidas = (Literal)e.Item.FindControl("ltrQtCurtidas");
            Literal ltrTextoCurtida = (Literal)e.Item.FindControl("ltrTextoCurtida");
            Literal ltrDataHora = (Literal)e.Item.FindControl("ltrDataHora");

            if (ltrQtCurtidas != null)
                ltrQtCurtidas.Text = solicitacaoTb.QtLikes.ToString();

            if (ltrTextoCurtida != null)
                ltrTextoCurtida.Text = "Curtida" + (solicitacaoTb.QtLikes == 1 ? "" : "s");

            if (ltrDataHora != null)
                ltrDataHora.Text = solicitacaoTb.DtCadastro.ToString("dd/MM/yyyy - HH:mm tt");

            //var anexo = solicitacaoInteracao.SolicitacaoAnexo_Tb.Where(p => p.FlTipoAnexo == "I").Take(1).ToList();
            var anexos = new Turba.BLL.Solicitacao.BLLSolicitacaoAnexo().GetAllPorSolicitacao(solicitacaoTb.IdSolicitacao).Where(p => p.FlTipoAnexo == "I").ToList();

            if (anexos.Count > 0)
            {
                bool imagemExistente = false;
                Turba.DAO.SolicitacaoAnexo_Tb anexoThumb = null;
                foreach (Turba.DAO.SolicitacaoAnexo_Tb anexo in anexos)
                {
                    if (System.IO.File.Exists(Server.MapPath(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, solicitacaoTb.IdSolicitacao) + "thumb_67x50_" + anexo.DsPath)))
                    {
                        imagemExistente = true;
                        anexoThumb = anexo;
                        break;
                    }
                }

                if (imagemExistente)
                {
                    ltrArquivo.Text = ("<img src=\"" + this.ResolveUrl(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, solicitacaoTb.IdSolicitacao) + "thumb_67x50_" + anexoThumb.DsPath) + "\" alt=\"\">");
                }
                else
                {
                    ltrArquivo.Text = "<img src=\"Images/sample/articleHome.jpg\" alt=\"\">";
                }
            }
            else
            {
                ltrArquivo.Text = "<img src=\"Images/sample/articleHome.jpg\" alt=\"\">";
            }
        }
    }

    protected void rptSolicitacoesMapa_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.SolicitacaoHome solicitacaoHome = (Turba.DAO.SolicitacaoHome)e.Item.DataItem;
            Image imgSolicitacao = (Image)e.Item.FindControl("imgSolicitacao");
            Literal ltrLocal = (Literal)e.Item.FindControl("ltrLocal");

            if (!string.IsNullOrWhiteSpace(solicitacaoHome.DsPathImagem))
                imgSolicitacao.ImageUrl = string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, solicitacaoHome.IdSolicitacao) + "thumb_95x67_" + solicitacaoHome.DsPathImagem;
            ltrLocal.Text = solicitacaoHome.DsNomeCidade;
            if (!string.IsNullOrWhiteSpace(solicitacaoHome.DsNomeBairro))
                ltrLocal.Text = solicitacaoHome.DsNomeBairro + " - " + ltrLocal.Text;
        }
    }

    #endregion

    #region REPEATERS BAIRROS

    private void popularBairrosMaisAtendidos()
    {
        rptBairrosMaisAtendidos.DataSource = new Turba.BLL.Solicitacao.BLLSolicitacao().GetBairrosMaisSolicitacoes(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
        rptBairrosMaisAtendidos.DataBind();
    }

    private void popularSolicitacoesPorTipo()
    {
        rptSolicitacoesPorTipo.DataSource = new Turba.BLL.Solicitacao.BLLSolicitacao().GetSolicitacoesPorTipo(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
        rptSolicitacoesPorTipo.DataBind();
    }

    protected void rptPosicao_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Literal ltrPosicao = (Literal)e.Item.FindControl("ltrPosicao");
            ltrPosicao.Text = (e.Item.ItemIndex + 1).ToString();
        }
    }

    #endregion

    #region BANNERS DESTAQUES

    protected void rptBannersPublicidade_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.Destaque_Tb destaqueTb = (Turba.DAO.Destaque_Tb)e.Item.DataItem;
            HyperLink lnkImagem = (HyperLink)e.Item.FindControl("lnkImagem");
            Image imgImagem = (Image)e.Item.FindControl("imgImagem");
            Literal ltrDescricaoDestaque = (Literal)e.Item.FindControl("ltrDescricaoDestaque");

            ltrDescricaoDestaque.Text = destaqueTb.DsTitulo;
            imgImagem.ImageUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + Turba.BLL.Constantes.AppSettings.DiretorioBaseUpload.Substring(2) + "Destaques/" + destaqueTb.DsPathImagem;
            lnkImagem.NavigateUrl = destaqueTb.DsLink;
            lnkImagem.Attributes.Add("target", "_blank");
            /*Literal ltrArquivo = (Literal)e.Item.FindControl("ltrImagemBanner");
            ltrArquivo.Text = ("<img src=\"" + this.ResolveUrl(Turba.BLL.Constantes.AppSettings.DiretorioImagensDestaque) + destaqueTb.DsPathImagem + "\" alt=\"" + destaqueTb.DsTitulo + " \">"); //*/
        }
    }

    #endregion

    #region ÚLTIMAS FOTOS PUBLICADAS

    //Todo: Ver se a query está fudendo o banco.
    private void popularUltimasFotosPublicadas()
    {
        rptUltimasFotosPublicadas.DataSource = new Turba.BLL.Solicitacao.BLLSolicitacaoAnexo().GetAnexosOrdenados("I", Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.TipoOrdenacaoSolicitacaoAnexo.DataCadastroDecrescente, 0, 6, Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada, false).ToList();
        rptUltimasFotosPublicadas.DataBind();
    }

    protected void rptUltimasFotosPublicadas_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.SolicitacaoAnexo_Tb solicitacaoAnexoTb = (Turba.DAO.SolicitacaoAnexo_Tb)e.Item.DataItem;

            Literal ltrArquivo = (Literal)e.Item.FindControl("lnkImagem");

            ltrArquivo.Text = ("<li onclick=\"track('" + solicitacaoAnexoTb.SolicitacaoInteracao_Tb.Solicitacao_Tb.DsUrlAmigavel + "', 'Acesso', 'UltimasFotosPublicadas');\"><a target='_blank' href='" + solicitacaoAnexoTb.SolicitacaoInteracao_Tb.Solicitacao_Tb.DsUrlAmigavel + "'><img src=\"" + this.ResolveUrl(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, solicitacaoAnexoTb.SolicitacaoInteracao_Tb.Solicitacao_Tb.IdSolicitacao)) + "thumb_197x133_" + solicitacaoAnexoTb.DsPath + "\" alt=\"\" width='197px' height='133px'></a></li>");
        }
    }

    #endregion

    #region ÚLTIMAS VÍDEOS PUBLICADOS

    //Todo: Ver se a query está fudendo o banco.
    private void popularUltimosVideosPublicados()
    {
        rptUltimosVideosPublicados.DataSource = new Turba.BLL.Solicitacao.BLLSolicitacaoAnexo().GetAnexosOrdenados("V", Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.TipoOrdenacaoSolicitacaoAnexo.DataCadastroDecrescente, 0, 6, Turba.BLL.Cadastro
            .BLLCidade.IdCidadeSelecionada, false);
        rptUltimosVideosPublicados.DataBind();
    }

    protected void rptUltimosVideosPublicados_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.SolicitacaoAnexo_Tb solicitacaoAnexoTb = (Turba.DAO.SolicitacaoAnexo_Tb)e.Item.DataItem;

            if (!(solicitacaoAnexoTb.DsPath.ToString().Contains('.')) &&
              String.IsNullOrEmpty(solicitacaoAnexoTb.DsExtensaoArquivo))
            {
                Literal ltrArquivo = (Literal)e.Item.FindControl("lnkImagem");

                ltrArquivo.Text = ("<li onclick=\"track('" + solicitacaoAnexoTb.SolicitacaoInteracao_Tb.Solicitacao_Tb.DsUrlAmigavel + "', 'Acesso', 'UltimosVideosPublicados');\"><a target='_blank' href='" + solicitacaoAnexoTb.SolicitacaoInteracao_Tb.Solicitacao_Tb.DsUrlAmigavel + "'><div class='hover'></div><img src='http://img.youtube.com/vi/" + solicitacaoAnexoTb.DsPath + "/0.jpg' alt='' width='197px' height='133px'></a></li>");
            }
        }
    }

    #endregion

    private void popularUltimasSolicitacoes()
    {
        rptUltimasSolicitacoes.DataSource = new Turba.BLL.Solicitacao.BLLSolicitacao().GetSolicitacoesOrdenadas(Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacao.DataCadastro, false, 0, 5, Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada, false).Take(5).OrderByDescending(p => p.DtCadastro).ToList();
        rptUltimasSolicitacoes.DataBind();
    }

    #region PRINCIPAIS SOLICITANTES

    //Todo: Ver se a query está fudendo o banco.
    private void popularPrincipaisSolicitantes()
    {
        rptPrincipaisSolicitantes.DataSource = new Turba.BLL.Solicitacao.BLLSolicitacao().GetPrincipaisSolicitantes(Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada);
        rptPrincipaisSolicitantes.DataBind();
    }

    protected void rptPrincipaisSolicitantesPorLike_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.UsuarioRankingHome usuario = (Turba.DAO.UsuarioRankingHome)e.Item.DataItem;

            Literal ltrArquivo = (Literal)e.Item.FindControl("lnkImagem");

            //ToDo: Abaixo do nome colocar Cidade e Bairro do usuário.
            if (!string.IsNullOrWhiteSpace(usuario.DsPathImagem) && !usuario.DsPathImagem.Contains("http"))
            {
                if (string.IsNullOrEmpty(usuario.DsPathImagem) || usuario.DsPathImagem == "")
                    ltrArquivo.Text = "<img class=\"homeUserImg\" src=\"" + "images/img-solicitante.png" + "\" alt=\"\">";
                else
                    ltrArquivo.Text = ("<img class=\"homeUserImg\" src=\"" + this.ResolveUrl(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensUsuario, usuario.IdUsuario)) + "thumb_50x50_user_" + usuario.IdUsuario.ToString() + System.IO.Path.GetExtension(usuario.DsPathImagem) + "\" alt=\"\">");
            }
            else
            {
                ltrArquivo.Text = ("<img class=\"homeUserImg\" src=\"" + (string.IsNullOrEmpty(usuario.DsPathImagem) ? "images/img-solicitante.png" : usuario.DsPathImagem) + "\" alt=\"\">");
            }

            Literal ltrQuantidadeLikesUsuario = (Literal)e.Item.FindControl("ltrQuantidadeLikesUsuario");

            //ltrQuantidadeSolicitacoesUsuario.Text = new Turba.BLL.Solicitacao.BLLSolicitacao().GetSolicitacoesBySolicitante(usuario.IdUsuario, null, null, null, Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.Nenhuma).Count.ToString();
            ltrQuantidadeLikesUsuario.Text = usuario.QtdCurtirSolicitacoes.ToString();

            Literal ltrBairroCidade = (Literal)e.Item.FindControl("ltrBairroCidade");

            if (!string.IsNullOrEmpty(usuario.DsBairro) && !string.IsNullOrEmpty(usuario.DsCidade))
            {
                ltrBairroCidade.Text = usuario.DsBairro + " / " + usuario.DsCidade;
            }
            else if (!string.IsNullOrEmpty(usuario.DsBairro))
            {
                ltrBairroCidade.Text = usuario.DsBairro;
            }
            else if (!string.IsNullOrEmpty(usuario.DsCidade))
            {
                ltrBairroCidade.Text = usuario.DsCidade;
            }
        }
    }

    protected void rptPrincipaisSolicitantes_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.UsuarioRankingHome usuario = (Turba.DAO.UsuarioRankingHome)e.Item.DataItem;

            Literal ltrArquivo = (Literal)e.Item.FindControl("lnkImagem");

            //ToDo: Abaixo do nome colocar Cidade e Bairro do usuário.
            if (usuario.FlTipoLogin == (short)Turba.BLL.Autenticacao.TipoLogin.Turba)
            {
                if (string.IsNullOrEmpty(usuario.DsPathImagem) || usuario.DsPathImagem == "")
                    ltrArquivo.Text = "<img class=\"homeUserImg\" src=\"" + "images/img-solicitante.png" + "\" alt=\"\">";
                else
                    ltrArquivo.Text = ("<img class=\"homeUserImg\" src=\"" + this.ResolveUrl(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensUsuario, usuario.IdUsuario)) + "thumb_50x50_user_" + usuario.IdUsuario.ToString() + System.IO.Path.GetExtension(usuario.DsPathImagem) + "\" alt=\"\">");
            }
            else
            {
                ltrArquivo.Text = ("<img class=\"homeUserImg\" src=\"" + (string.IsNullOrEmpty(usuario.DsPathImagem) ? "images/img-solicitante.png" : usuario.DsPathImagem) + "\" alt=\"\">");
            }

            Literal ltrQuantidadeSolicitacoesUsuario = (Literal)e.Item.FindControl("ltrQuantidadeSolicitacoesUsuario");

            //ltrQuantidadeSolicitacoesUsuario.Text = new Turba.BLL.Solicitacao.BLLSolicitacao().GetSolicitacoesBySolicitante(usuario.IdUsuario, null, null, null, Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta.Nenhuma).Count.ToString();
            ltrQuantidadeSolicitacoesUsuario.Text = usuario.QtdSolicitacoes.ToString();

            Literal ltrBairroCidade = (Literal)e.Item.FindControl("ltrBairroCidade");

            if (!string.IsNullOrEmpty(usuario.DsBairro) && !string.IsNullOrEmpty(usuario.DsCidade))
            {
                ltrBairroCidade.Text = usuario.DsBairro + " / " + usuario.DsCidade;
            }
            else if (!string.IsNullOrEmpty(usuario.DsBairro))
            {
                ltrBairroCidade.Text = usuario.DsBairro;
            }
            else if (!string.IsNullOrEmpty(usuario.DsCidade))
            {
                ltrBairroCidade.Text = usuario.DsCidade;
            }
        }
    }

    #endregion

    public void rptTopVereadores_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Turba.DAO.UsuarioPolitico usuarioPolitico = (Turba.DAO.UsuarioPolitico)e.Item.DataItem;
            Image imgThumb = (Image)e.Item.FindControl("imgThumb");
            if (string.IsNullOrWhiteSpace(usuarioPolitico.DsPathImagem))
            {
                imgThumb.ImageUrl = "images/img-solicitante.png";
            }
            else
            {
                if (usuarioPolitico.DsPathImagem.Contains("http"))
                {
                    imgThumb.ImageUrl = usuarioPolitico.DsPathImagem;
                }
                else
                {
                    imgThumb.ImageUrl = string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensUsuario, usuarioPolitico.IdUsuario.ToString()) + usuarioPolitico.DsPathImagem;
                }
            }
        }
    }

    protected override void Render(HtmlTextWriter writer)
    {
        Turba.BLL.Performance.Cache.FileCacheControler.VerificarFileCacheControlRender(this, writer, base.Render);
    }

    #region Ajax para preencher o mapa

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static MudancaFiltroListagemSolicitacao MudarFiltroListagemSolicitacao(string valorBusca, int? idUsuario, int? idSegmento, int? idTipoSolicitacao, int? idStatus, int? idBairro, int? flTipoSolicitacao)
    {
        MudancaFiltroListagemSolicitacao mudancaFiltro = new MudancaFiltroListagemSolicitacao();

        try
        {
            _Default page = (_Default)GetCurrentPage();

            mudancaFiltro.ListaSolicitacoesHome = page.ObterSolicitacoesMapa(valorBusca, idUsuario, idBairro, flTipoSolicitacao);

            page.PopularSegmentoSolicitacao(idSegmento, mudancaFiltro.ListaSolicitacoesHome);
            mudancaFiltro.RptSegmentoSolicitacao = RenderControl(page.rptSegmentoSolicitacao);

            if (idSegmento != null)
                mudancaFiltro.ListaSolicitacoesHome = mudancaFiltro.ListaSolicitacoesHome.Where(p => p.IdSegmento == idSegmento.Value).ToList();

            if (idTipoSolicitacao != null)
                mudancaFiltro.ListaSolicitacoesHome = mudancaFiltro.ListaSolicitacoesHome.Where(p => p.IdTipoSolicitacao == idTipoSolicitacao.Value).ToList();

            page.PopularStatusSolicitacao(idStatus, mudancaFiltro.ListaSolicitacoesHome);
            mudancaFiltro.RptStatusSolicitacao = RenderControl(page.rptStatusSolicitacao);

            mudancaFiltro.FlTipoSolicitacao = "";
            //mudancaFiltro.FlTipoSolicitacao += "<li class=\"" + (flTipoSolicitacao == null ? "btOrange" : "btWhite") + " mudar-filtro filtro-adicional fake-link\"><a href=\"#flTipoSolicitacao=null\">Todos</a></li>";
            //mudancaFiltro.FlTipoSolicitacao += "<li class=\"" + (flTipoSolicitacao == null || (flTipoSolicitacao != null && flTipoSolicitacao.Value == 1) ? "btOrange" : "btWhite") + " mudar-filtro filtro-adicional fake-link\"><a href=\"#flTipoSolicitacao=1\">Solicitações</a></li>";
            //mudancaFiltro.FlTipoSolicitacao += "<li class=\"" + (flTipoSolicitacao != null && flTipoSolicitacao.Value == 2 ? "btOrange" : "btWhite") + " mudar-filtro filtro-adicional fake-link\"><a href=\"#flTipoSolicitacao=2\">Atividades</a></li>";

            if (idStatus != null)
                mudancaFiltro.ListaSolicitacoesHome = mudancaFiltro.ListaSolicitacoesHome.Where(p => p.IdStatusSolicitacao == idStatus.Value).ToList();

            page.PopularFiltrosSolicitacao(valorBusca, idUsuario, idSegmento, idTipoSolicitacao, idStatus, idBairro, flTipoSolicitacao);
            mudancaFiltro.RptFiltrosSolicitacao = RenderControl(page.rptFiltrosSolicitacao);
            if (string.IsNullOrWhiteSpace(mudancaFiltro.RptFiltrosSolicitacao) || mudancaFiltro.RptFiltrosSolicitacao.Trim() == "")
                mudancaFiltro.RptFiltrosSolicitacao = null;
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            mudancaFiltro.Erro = ex.Message;
        }
        return mudancaFiltro;
    }

    protected void rptUltimasRespondidasItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.Solicitacao_Tb solicitacaoTb = (Turba.DAO.Solicitacao_Tb)e.Item.DataItem;

            Literal ltrArquivo = (Literal)e.Item.FindControl("lnkImagem");
            Literal ltrQtCurtidas = (Literal)e.Item.FindControl("ltrQtCurtidas");
            Literal ltrTextoCurtida = (Literal)e.Item.FindControl("ltrTextoCurtida");
            Literal ltrDataHora = (Literal)e.Item.FindControl("ltrDataHora");

            if (ltrQtCurtidas != null)
                ltrQtCurtidas.Text = solicitacaoTb.QtLikes.ToString();

            if (ltrTextoCurtida != null)
                ltrTextoCurtida.Text = "Curtida" + (solicitacaoTb.QtLikes == 1 ? "" : "s");

            if (ltrDataHora != null)
                ltrDataHora.Text = solicitacaoTb.DtCadastro.ToString("dd/MM/yyyy - HH:mm tt");

            //var anexo = solicitacaoInteracao.SolicitacaoAnexo_Tb.Where(p => p.FlTipoAnexo == "I").Take(1).ToList();
            var anexos = new Turba.BLL.Solicitacao.BLLSolicitacaoAnexo().GetAllPorSolicitacao(solicitacaoTb.IdSolicitacao).Where(p => p.FlTipoAnexo == "I").ToList();

            if (anexos.Count > 0)
            {
                bool imagemExistente = false;
                Turba.DAO.SolicitacaoAnexo_Tb anexoThumb = null;
                foreach (Turba.DAO.SolicitacaoAnexo_Tb anexo in anexos)
                {
                    if (System.IO.File.Exists(Server.MapPath(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, solicitacaoTb.IdSolicitacao) + "thumb_67x50_" + anexo.DsPath)))
                    {
                        imagemExistente = true;
                        anexoThumb = anexo;
                        break;
                    }
                }

                if (imagemExistente)
                {
                    ltrArquivo.Text = ("<img src=\"" + this.ResolveUrl(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, solicitacaoTb.IdSolicitacao) + "thumb_67x50_" + anexoThumb.DsPath) + "\" alt=\"\">");
                }
                else
                {
                    ltrArquivo.Text = "<img src=\"Images/sample/articleHome.jpg\" alt=\"\">";
                }
            }
            else
            {
                ltrArquivo.Text = "<img src=\"Images/sample/articleHome.jpg\" alt=\"\">";
            }
        }
    }

    #endregion

    #region Classes auxiliares de objetos

    public class ItemFiltroSolicitacao
    {
        public string DsCampo { get; set; }
        public string DsNome { get; set; }
    }

    public class ItemSegmentoAuxiliar
    {
        public int? Id { get; set; }
        public string DsNome { get; set; }
        public int QtdSolicitacao { get; set; }
        public bool FlSelecionado { get; set; }
    }

    public class MudancaFiltroListagemSolicitacao
    {
        public IList<Turba.DAO.SolicitacaoHome> ListaSolicitacoesHome { get; set; }
        public string RptSegmentoSolicitacao { get; set; }
        public string RptSegmentoSolicitacaoSelect { get; set; } //lourenço
        public string RptStatusSolicitacao { get; set; }
        public string RptFiltrosSolicitacao { get; set; }
        public string FlTipoSolicitacao { get; set; }
        public string Erro { get; set; }
    }

    #endregion
}
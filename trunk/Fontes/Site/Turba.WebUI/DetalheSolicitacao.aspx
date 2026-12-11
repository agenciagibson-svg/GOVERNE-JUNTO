<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="DetalheSolicitacao.aspx.cs" Inherits="DetalheSolicitacao" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <meta property="og:image" content='<asp:Literal ID="ltrOgImage" runat="server" />' />
    <meta property="og:description" content='<asp:Literal ID="ltrOgDescription" runat="server" />' />
    <meta property="og:url" content='<asp:Literal ID="ltrOgUrl" runat="server" />' />
    <meta property="og:title" content='<asp:Literal ID="ltrOgTitle" runat="server" />' />
    <meta property="og:type" content="article" />

    <script type="text/javascript" src="Scripts/fineuploader/header.js"></script>
    <script type="text/javascript" src="Scripts/fineuploader/util.js"></script>
    <script type="text/javascript" src="Scripts/fineuploader/button.js"></script>
    <script type="text/javascript" src="Scripts/fineuploader/ajax.requester.js"></script>
    <script type="text/javascript" src="Scripts/fineuploader/deletefile.ajax.requester.js"></script>
    <script type="text/javascript" src="Scripts/fineuploader/handler.base.js"></script>
    <script type="text/javascript" src="Scripts/fineuploader/window.receive.message.js"></script>
    <script type="text/javascript" src="Scripts/fineuploader/handler.form.js"></script>
    <script type="text/javascript" src="Scripts/fineuploader/handler.xhr.js"></script>
    <script type="text/javascript" src="Scripts/fineuploader/uploader.basic.js"></script>
    <script type="text/javascript" src="Scripts/fineuploader/dnd.js"></script>
    <script type="text/javascript" src="Scripts/fineuploader/uploader.js"></script>
    <script type="text/javascript" src="Scripts/fineuploader/jquery-plugin.js"></script>

    <link rel="stylesheet" href="Css/jquery.fancybox.css" type="text/css" media="screen" />
    <link rel="stylesheet" href="Css/simplemodal.css" type="text/css" media="screen" />
    <script type="text/javascript" src="Scripts/jquery.fancybox.js"></script>
    <script type="text/javascript" src="Scripts/jquery.flexslider-min.js"></script>
    <link rel="Stylesheet"  href="Css/jquery-ui-1.10.1.custom.css" />
    <script type="text/javascript" src="Scripts/jquery-ui-1.10.1.custom.js"></script>

    <script type="text/javascript" src="Scripts/jquery.simplemodal.1.4.4.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(".lightbox").fancybox();
        });
    </script>
    <script type="text/javascript" src="https://maps.googleapis.com/maps/api/js?v=3.exp&sensor=false"></script>
    <script type="text/javascript" src='Scripts/DetalheSolicitacao.js?v=<asp:literal runat="server" ID="ltrDetalheSolicitacaoJs" />'></script>
    <div id="fb-root">
    </div>
    <script>
        (function (d, s, id) {
            var js, fjs = d.getElementsByTagName(s)[0];
            if (d.getElementById(id)) return;
            js = d.createElement(s); js.id = id;
            js.src = "//connect.facebook.net/pt_BR/all.js#xfbml=1&appId=1119979264699585";
            fjs.parentNode.insertBefore(js, fjs);
        } (document, 'script', 'facebook-jssdk'));
    </script>
    <script>        !function (d, s, id) { var js, fjs = d.getElementsByTagName(s)[0]; if (!d.getElementById(id)) { js = d.createElement(s); js.id = id; js.src = "https://platform.twitter.com/widgets.js"; fjs.parentNode.insertBefore(js, fjs); } } (document, "script", "twitter-wjs");</script>
    <script type="text/javascript">

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div id="modalPerguntaVereador" runat="server" style="display: block; width: 400px;">
        Olá <strong>
            <asp:Literal ID="ltrNomeVereador" runat="server" /></strong>, você deseja apoiar
        esta solicitação?<br />
        <br />
        <div id="parteApoio">
            <button class="orange" onclick="return apoiar(true);">
                Apoiar</button>
            <button class="orange" onclick="exibeJanelaPerguntaMotivo();">
                Não Apoiar</button><br />
        </div>
        <br />
        <div id="parteNaoApoio" style="display: none;">
            Utilize o campo abaixo para comentar seu não apoio a esta solicitação.<br />
            <br />
            <textarea rows="1" cols="1" class="txtFieldPolitico" id="txtMotivoApoio" style="float: none;"></textarea><br />
            <button class="orange" onclick="return apoiar(false);">
                Salvar</button>
            <button class="orange" onclick="exibeJanelaPerguntaApoio();">
                Cancelar</button><br /><br />
        </div>
        <p style="font-size: 10px !important">
            *A informação de apoio só será exibida ao usuário após sua confirmação.<br />
            Caso esta solicitação não seja apoiada por você esta informação não será exibida.</p>
    </div>
    <div class="contentHeader wrapContent">
        <!--section class="content hasColumn"-->
        <input type="hidden" id="idCA" runat="server" />
        <section class="content">
            <article>
                <ul class="breadcrumb">
                    <li><a href="/">Página Inicial</a> > </li>
                    <li><strong>Como Funciona</strong> </li>
                </ul>
                <header class="headerSolicitacao">
                    <h5 class="segmento_tipo" id="h3TipoSolicitacao" runat="server">
                        Tipo Solicitação</h5>
                    <h1 runat="server" id="lblTituloSolicitacao" class="tituloSolicitacao">
                        Titulo da solicitação</h1>
                    <div class="autor-solicitacao">
                        <asp:Literal runat="server" ID="ltrArquivo"></asp:Literal>
                        <a href="#" id="lnkUsuario" runat="server">Vanessa Costa</a><br />
                        <span>Publicou em
                            <asp:Literal runat="server" ID="ltrDataSolicitacao"></asp:Literal></span>
                    </div>
                </header>
                <!--/.sharebar-->
                <div class="requestDetails">
                    <p runat="server" id="lblSolicitacao">
                        Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed
                        quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.Nemo enim
                        ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur
                        magni dolores eos qui ratione voluptatem sequi nesciunt.Nemo enim ipsam voluptatem
                        quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores
                        eos qui ratione voluptatem sequi nesciunt.Nemo enim ipsam voluptatem quia voluptas
                        sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione
                        voluptatem sequi nesciunt.Nemo enim ipsam voluptatem quia voluptas sit aspernatur
                        aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem
                        sequi
                    </p>
                    <div class="sharebar">
                        <div class="wrapAddThis">
                            <p>
                                Compartilhe:</p>
                            <!-- www.addthis.com <- É Preciso Gerar Novamente Este Código e Substituir Aqui na Versão Final :) -->
                            <div class="addthis_toolbox addthis_default_style">
                                <div class="fb-like" data-href='<asp:Literal id="ltrUrlFacebook" runat="server" />'
                                    data-send="true" data-layout="button_count" data-width="95" data-show-faces="false"
                                    data-font="arial">
                                </div>
                                <a href="https://twitter.com/share" class="twitter-share-button" data-url='<asp:Literal id="ltrUrlTwitter" runat="server" />'
                                    data-text='<asp:Literal ID="ltrDataText" runat="server" />' data-hashtags='<asp:Literal ID="ltrHashTag" runat="server" />'
                                    data-lang="pt-br">Tweet</a>
                            </div>
                            <span class="divisoria">|</span><img class="imgReportar" runat="server" src="~/Images/reportar_icon.png"
                                onclick="reportarAbuso(); return false;" />
                            <!-- www.addthis.com :) -->
                        </div>
                    </div>
                    <% // TODO: posicionar essa caixinha no local correto %>
                    <div class="autor-solicitacao apoio-politico" id="apoioPolitico" runat="server">
                        <asp:Image ID="imgFotoPolitico" runat="server" />
                        <span>O
                            <asp:HyperLink ID="lnkPerfilPolitico" runat="server">
                                <asp:Literal ID="ltrTipoPolitico" runat="server" />
                                <strong>
                                    <asp:Literal ID="ltrNomePolitico" runat="server" /></strong></asp:HyperLink></span><br />
                        <span>apoiou esta solicitação em
                            <asp:Literal ID="ltrDtApoio" runat="server" /></span>
                    </div>
                    <h2 id="h2ArquivosAnexados" runat="server">
                        Arquivos Anexados:</h2>
                    <asp:Repeater ID="rptAnexosDocumentos" runat="server" OnItemDataBound="rptAnexosDocumentos_ItemDataBound">
                        <HeaderTemplate>
                            <ul class="downloads">
                        </HeaderTemplate>
                        <ItemTemplate>
                            <li id="liTipoArquivo" runat="server">
                                <asp:HyperLink ID="lnkArquivo" runat="server">
                                </asp:HyperLink>
                            </li>
                        </ItemTemplate>
                        <FooterTemplate>
                            </ul>
                        </FooterTemplate>
                    </asp:Repeater>
                    <hr id="hrArquivosAnexados" runat="server" />
                    <div class="request">
                        <div class="local box-resposta">
                            <h2>
                                Mapa da Solicitação</h2>
                            <p runat="server" id="lblLocalizacaoSolicitacao">
                            </p>
                            <div id="mapaSolicitacao" style="width: 590px; height: 260px;">
                            </div>
                        </div>
                        <!--/.local-->
                        <div class="media">
                            <div class="thumbs" runat="server" id="divAnexosImagens">
                                <asp:Repeater ID="rptAnexosImagens" runat="server" OnItemDataBound="rptAnexosImagens_ItemDataBound">
                                    <HeaderTemplate>
                                        <h2>
                                            Imagens</h2>
                                        <ul class="images">
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <li>
                                            <asp:HyperLink ID="lnkAnexoImagem" runat="server" rel="group1">
                                                <asp:Image ID="imgAnexoImagem" runat="server" />
                                            </asp:HyperLink></li>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </ul>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </div>
                            <div class="thumbs" id="divAnexoVideos" runat="server">
                                <asp:Repeater ID="rptAnexosVideos" runat="server" OnItemDataBound="rptAnexosVideos_ItemDataBound">
                                    <HeaderTemplate>
                                        <h2>
                                            Videos</h2>
                                        <ul class="images">
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <li>
                                            <asp:HyperLink ID="lnkVideo" runat="server">
                                                <asp:Image ID="imgVideo" runat="server" />
                                            </asp:HyperLink>
                                        </li>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </ul>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                        <!--
                        <ul class="userInteraction">
                            <li class="support yes"><a href="javascript:void(0);" onclick="CadastraApoio(true); return false;">
                                Apoio <span>(<asp:Literal ID="ltrQtdApoia" runat="server" />
                                    <asp:Literal ID="ltrApoiam" runat="server" />)</span> </a></li>
                            <li class="notSupport no"><a href="javascript:void(0);" onclick="CadastraApoio(false); return false;">
                                Não Apoio <span>(<asp:Literal ID="ltrQtdNaoApoia" runat="server" />
                                    <asp:Literal ID="ltrNaoApoiam" runat="server" />)</span> </a></li>
                        </ul>
                        -->
                    </div>
                    <!--/.requestDeatails-->
                    <div class="requestDetails" id="divRespostaPrefeitura" runat="server">
                        <div class="box-reposta">
                            <h2>
                                Resultado da Solicitação:</h2>
                            <p id="respostaPrefeitura" runat="server">
                            </p>
                        </div>
                        <div id="lblAvaliacaoNota" runat="server">
                            <div class="box-reposta">
                                <h2>
                                    Avaliação</h2>
                                <span id="DsComentarioNota" runat="server"></span>
                                <div id="avaliacaoNota" runat="server">
                                </div>
                                <fieldset id="avaliacaoCampos" runat="server" class="simpleForm create criarSolicitacao">
                                    <ul class="fullsize">
                                        <li class="halfMiddleClear"><span class="block letters2 spanSenha">
                                            <label>
                                                Nota do Resultado da Solicitação <span id="spanNotaSelecionada">0</span> (arraste
                                                para alterar)</label><br />
                                            <div style="margin-left: 10px; width: 140px;" id="slider">
                                            </div>
                                            <br />
                                            <div id="divNotaImg" class="notaAvaliacao estrelas0">
                                            </div>
                                        </span></li>
                                        <li class="">
                                            <label>
                                                Comentário da Nota</label>
                                            <textarea id="txtComentario" class="txtField"></textarea>
                                        </li>
                                    </ul>
                                    <button id="btnSalvarAvaliacao" class="orange no-margin-left">
                                        Salvar</button>
                                </fieldset>
                            </div>
                        </div>
                        <div class="box-reposta anexos-pref">
                            <h2 id="h1AnexadosPrefeitura" runat="server">
                                Arquivos Anexados:</h2>
                            <asp:Repeater ID="rptAnexosPrefeituraDocumentos" runat="server" OnItemDataBound="rptAnexosDocumentos_ItemDataBound">
                                <HeaderTemplate>
                                    <ul class="downloads">
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <li id="liTipoArquivo" runat="server">
                                        <asp:HyperLink ID="lnkArquivo" runat="server" NavigateUrl="#">
                                        </asp:HyperLink>
                                    </li>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </ul>
                                </FooterTemplate>
                            </asp:Repeater>
                            <div class="request">
                                <div class="media">
                                    <div class="thumbs" runat="server" id="divAnexosImagensPrefeitura">
                                        <asp:Repeater ID="rptAnexosImagensPrefeitura" runat="server" OnItemDataBound="rptAnexosImagens_ItemDataBound">
                                            <HeaderTemplate>
                                                <h2>
                                                    Imagens</h2>
                                                <ul class="images">
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <li>
                                                    <asp:HyperLink ID="lnkAnexoImagem" runat="server" rel="group2">
                                                        <asp:Image ID="imgAnexoImagem" runat="server" />
                                                    </asp:HyperLink>
                                                </li>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                </ul>
                                            </FooterTemplate>
                                        </asp:Repeater>
                                    </div>
                                    <div class="thumbs" id="divAnexosVideosPrefeitura" runat="server">
                                        <asp:Repeater ID="rptAnexosVideosPrefeitura" runat="server" OnItemDataBound="rptAnexosVideos_ItemDataBound">
                                            <HeaderTemplate>
                                                <h2>
                                                    Videos</h2>
                                                <ul class="images">
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <li>
                                                    <asp:HyperLink ID="lnkVideo" runat="server">
                                                        <asp:Image ID="imgVideo" runat="server" />
                                                    </asp:HyperLink>
                                                </li>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                </ul>
                                            </FooterTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                                <!--/.media-->
                            </div>
                        </div>
                        <!--/.downloads-->
                        <!--/.request-->
                        <!--/.requestDetails-->
                    </div>
                    <!--/.requestDetails-->
                </div>
                <div class="coment-facebook">
                    <h2>
                        Comentários</h2>
                    <div class="fb-comments" data-href='<asp:Literal ID="ltrUrlPagina" runat="server" />'
                        data-width="1000" data-num-posts="10">
                    </div>
                </div>
            </article>
        </section>
        <!--/.content-->
    </div>
    <!--/.contentHeader-->
    <div id="youtube-modal-container" style="display: none;">
        <iframe id="youtube-video" width="560" height="315" src="http://www.youtube.com/embed/ehX8g5rnnLY"
            frameborder="0" allowfullscreen></iframe>
    </div>
</asp:Content>

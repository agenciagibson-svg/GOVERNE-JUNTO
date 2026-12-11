<%@ Page MasterPageFile="~/Site.master" Language="C#" AutoEventWireup="true" CodeFile="ResponderSolicitacao.aspx.cs"
    Inherits="ResponderSolicitacao" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script type="text/javascript" src="https://maps.googleapis.com/maps/api/js?v=3.exp&sensor=false"></script>
    <script src="Scripts/jquery.maskedinput-1.1.4.pack.js" type="text/javascript"></script>
    <script type="text/javascript" src='Scripts/ResponderSolicitacao.js?v=<asp:literal runat="server" ID="ltrResponderSolicitacaoJs" />'></script>
    <link rel="stylesheet" href="Css/jquery.fileupload-ui.css" />
    <link href="http://fonts.googleapis.com/css?family=Open+Sans:600" type="text/css"
        rel="stylesheet" />
    <script type="text/javascript" src="Scripts/ajaxupload.js"></script>
    <script type="text/javascript" src="Scripts/jquery-ui-1.10.1.custom.js"></script>
    <link rel="Stylesheet" href="Css/jquery-ui-1.10.1.custom.css" />
    <script type="text/javascript">
        var mapaSolicitacao, marcadorSolicitacao, infoWindowSolicitacao;

        function inicializaMapa() {
            var latLng = new google.maps.LatLng(parseFloat('<asp:Literal id="ltrLatitude" runat="server" />'), parseFloat('<asp:Literal id="ltrLongitude" runat="server" />'))
            var opcoesMapa = {
                zoom: 16,
                center: latLng,
                mapTypeId: google.maps.MapTypeId.ROADMAP
            };

            infoWindowSolicitacao = new google.maps.InfoWindow({
                content: '<asp:Literal ID="ltrInfoWindow" runat="server" />'
            });

            mapaSolicitacao = new google.maps.Map($("#mapaSolicitacao")[0], opcoesMapa);

            marcadorSolicitacao = new google.maps.Marker({
                position: latLng,
                map: mapaSolicitacao,
                title: '<asp:Literal runat="server" ID="ltrTituloMarcador" />'
            });

        }

        function setVideoEmbed(idIframe, idVideo) {
            $("#" + idIframe).attr("src", "http://www.youtube.com/embed/" + idVideo + "");
        }

        $(document).ready(function () {

            //Inicializa mapa
            inicializaMapa();
            google.maps.event.addListener(marcadorSolicitacao, 'click', function () {
                infoWindowSolicitacao.open(mapaSolicitacao, marcadorSolicitacao);
            });
            $(".simple-modal").click(function (evt) {
                evt.preventDefault();
                setVideoEmbed("youtube-video", $(this).attr("data-video-id"));
                $("#youtube-modal-container").modal({
                    onClose: function (dialog) {
                        $("#youtube-video").attr("href", "");
                        $.modal.close();
                    }
                });
            });
        });
    </script>
    <link rel="stylesheet" href="Css/jquery.fancybox.css" type="text/css" media="screen" />
    <script type="text/javascript" src="Scripts/jquery.fancybox.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(".lightbox").fancybox();
        });
    </script>
    <link rel="Stylesheet" href="Css/fineuploader.css" />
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <!--section class="content hasColumn"-->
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
                    <input type="hidden" id="hdfDetalheSolicitacao" runat="server" />
                </header>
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
                            <span class="divisoria">|</span><img id="Img1" class="imgReportar" runat="server" src="~/Images/reportar_icon.png"
                                onclick="reportarAbuso(); return false;" />
                            <!-- www.addthis.com :) -->
                        </div>
                    </div>
                    <h2 id="h2ArquivosAnexados" runat="server">
                        Arquivos Anexados:</h2>
                    <asp:Repeater ID="rptAnexosDocumentos" runat="server" OnItemDataBound="rptAnexosDocumentos_ItemDataBound">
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
                                <asp:Repeater ID="rptAnexosVideos" runat="server">
                                    <HeaderTemplate>
                                        <h2>
                                            Videos</h2>
                                        <ul class="images">
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <li><a class="simple-modal" data-video-id="<%# Eval("DsPath") %>" href='http://www.youtube.com/embed/<%# Eval("DsPath") %>'>
                                            <img src='http://img.youtube.com/vi/<%# Eval("DsPath") %>/0.jpg' />
                                        </a></li>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </ul>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                        <!--/.media-->
                    </div>
                    <!--/.requestDeatails-->
                </div>
                <fieldset class="simpleForm create criarSolicitacao">
                    <ul>
                        <li>
                            <label>
                                Caso deseje, indique eventual data para a resolução da solicitação:</label>
                            <input class="txtField size6em" type="text" id="dataResolucao" runat="server" />
                        </li>
                        <li>
                            <label>
                                Resposta da Prefeitura(*):</label>
                            <textarea class="txtField" cols="" id="respostaPrefeitura"></textarea>
                        </li>
                    </ul>
                    <div class="headerFields anexo">
                        <h3>
                            Deseja inserir um anexo?</h3>
                        <p>
                            Você tem a opção de enviar documentos de texto, fotos e vídeos. Permitido somente
                            arquivos word, excel, pdf, txt, imagens com até 5 MB e<br />
                            vídeos com até 20 MB nos formatos aceitos pelo Youtube.</p>
                    </div>
                    <ul>
                        <li><span class="block">
                            <%--<label>
                                Descrição do arquivo:</label>
                            <input class="txtField" type="text" id="txtTituloArquivos" />--%>
                        </span></li>
                        <li><span class="block" id="lblUploadArquivo">
                            <%--<input class="txtField" type="file" id="btInserirArquivo" name="btInserirArquivo" />--%>
                        </span></li>
                    </ul>
                    <div id="lblImagensInseridas">
                        <h4>
                            Imagens Inserida(s):</h4>
                        <ul class="downloads upload images" id="tbImagensAnexos">
                        </ul>
                    </div>
                    <div id="lblDocumentosInseridos">
                        <h4>
                            Documentos Inserido(s):</h4>
                        <ul class="downloads upload images" id="tbDocumentosAnexos">
                        </ul>
                    </div>
                    <div id="lblVideosInseridos">
                        <h4>
                            Videos Inserido(s):</h4>
                        <ul class="downloads upload images" id="tbVideosAnexos">
                        </ul>
                    </div>
                    <button class="orange" id="btCadastrar">
                        Responder
                    </button>
                </fieldset>
            </article>
        </section>
    </div>
    <div id="youtube-modal-container" style="display: none;">
        <iframe id="youtube-video" width="560" height="315" src="http://www.youtube.com/embed/SAn-aPHS1nw"
            frameborder="0" allowfullscreen></iframe>
    </div>
</asp:Content>

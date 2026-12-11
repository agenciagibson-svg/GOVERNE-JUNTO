<%@ Page Title="OSUberlandia" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="Default.aspx.cs" Inherits="_Default" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeaderContent">
    <meta property="og:image" content='http://http://governe.precisatecnologia.net.br/Images/GoverneLogo250x250.png' />
    <meta property="og:description" content='O Portal Cidadania é um projeto de Governança Pública Eletrônica inovador, que pretende traduzir o conceito de democracia participativa, posicionando-se um passo adiante dos tradicionais modelos de Governo Público Eletrônico. O projeto apresenta à sociedade brasileira um jeito absolutamente novo de relacionar tecnologia e democracia participativa.' />
    <meta property="og:url" content='http://http://governe.precisatecnologia.net.br/' />
    <meta property="og:title" content='Portal Cidadania' />
    <meta property="og:type" content="website" />
    <script type="text/javascript" src="https://www.google.com/jsapi"></script>
    <script src="Scripts/markerclusterer_packed.js" type="text/javascript"></script>
    <script src='Scripts/Default.js?v=<asp:literal runat="server" ID="ltrDefaultJs" />'
        type="text/javascript"></script>
    <script type="text/javascript">
        var diasComEvento = eval('<asp:Literal ID="ltrDiasComEvento" runat="server" />');
        var idUsuarioPolitico = eval('<asp:Literal ID="ltrIdUsuarioPolitico" runat="server" />');
        var idUsuarioAssessor = eval('<asp:Literal ID="ltrIdUsuarioAssessor" runat="server" />');
    </script>
    <link rel="Stylesheet" href="Css/cal/main.css" media="screen" />
    <script type="text/javascript" src="Scripts/cal/main.js"></script>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <section class="contentHeader">
        <uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" />
        <!--
        <div class="boxEvolucao greyBox">
            <h2>
                Desempenho das Solicitações de
                <asp:Literal ID="ltrCidade" runat="server"></asp:Literal></h2>
            <div id="divChartEvolucao" style="width: 100%; height: 315px;">
            </div>
            <p style="display: none">
                Resultado:
                <asp:Literal ID="ltrResultadoCidade" runat="server"></asp:Literal>*
            </p>
            <p style="font-size: smaller !important">
                *Classificação calculada segundo critérios quantitativos e qualitativos baseados
                em modelos estatísticos. Para mais informações entre em contato conosco.</p>
        </div>
        <div class="boxRanking greyBox">
            <h2>
                Solicitação por Assessor</h2>
            <div id="divChartRanking" style="width: 100%; height: 300px;">
            </div>
            <!--
            <button type="button" id='prevButton'>Anterior</button>&nbsp; 
            <button type="button" id='nextButton'>Próximo</button>
            <p>&nbsp;</p>
            -->
        <!--
        </div>
        -->
        <!--
        <div class="boxRanking greyBox">
            <h2>Ranking Cidades</h2>
            <div id="divChartRanking" style="width: 100%; height: 300px;">
            </div>

            <p>&nbsp</p>
            <p style="display: none !important">*Clique na barra da cidade desejada para entender como é calculado o indice.</p>
            <p style="font-size: smaller !important">*Índice calculado segundo critérios quantitativos e qualitativos baseados em modelos estatísticos. Para mais informações entre em contato conosco.</p>
        </div>
        -->
        <div class="calendario" id="divCalendario" runat="server">
            <div class="agenda">
                <h2>Agenda</h2>
                <div id="calendario_1" class="box_calendario" data-selecionavelcallbackfunction="Callback_Cal1_Dia_Click"
                    data-btnanterior="Callback_Cal1_Voltar_Click" data-btnproximo="Callback_Cal1_Avancar_Click">
                    <div class="header">
                        <p class="nome-mes-ano">
                            Março - 2013
                        </p>
                        <span class="btn-voltar"><a href="#"><<</a></span> <span class="btn-avancar"><a href="#">>></a></span>
                    </div>
                    <ul class="nome-dia">
                        <li>Dom</li>
                        <li>Seg</li>
                        <li>Ter</li>
                        <li>Qua</li>
                        <li>Qui</li>
                        <li>Sex</li>
                        <li>Sab</li>
                    </ul>
                    <div style="clear: both;">
                    </div>
                </div>
            </div>
<%--            <div class="atividades">
                <h2>Atividades</h2>
                <ul id="eventosDia">
                    <asp:Repeater ID="rptEventosDia" runat="server">
                        <ItemTemplate>
                            <li>
                                <%# Eval("DataInicio", "{0:dd/MM/yyyy 'às' HH:mm}") %>
                                -
                                <a href="<%# Eval("DsUrlAmigavel") %>" target="_blank"><%# Eval("DsTituloSolicitacao") %></a></li>
                        </ItemTemplate>
                    </asp:Repeater>
                </ul>
            </div>--%>
            <div class="clearfix clear"></div>
        </div>
    </section>
    <section class="panel">
        <nav class="primary">
            <ul class="segmentoSolicitacao">
                <asp:Repeater ID="rptSegmentoSolicitacao" runat="server">
                    <ItemTemplate>
                        <li class="<%# (((bool)Eval("FlSelecionado"))? "active " : "") %>mudar-filtro filtro-adicional fakeLink">
                            <a onclick="track('<%# Eval("DsNome")%>', 'Filtro', 'Mapa');" href="#idTipoSolicitacao=&idSegmento=<%# Eval("Id") %>">
                                <%# Eval("DsNome")%>
                                <span>(<%# Eval("QtdSolicitacao")%>)</span> </a></li>
                    </ItemTemplate>
                </asp:Repeater>
            </ul>
        </nav>
        <!--/.primary-->
        <select class="filterDefault">
            <asp:Repeater ID="rptSegmentoSolicitacaoSelect" runat="server">
                <ItemTemplate>
                    <option class="<%# (((bool)Eval("FlSelecionado"))? "active " : "") %>mudar-filtro filtro-adicional fakeLink"
                        onclick="track('<%# Eval("DsNome")%>', 'Filtro', 'Mapa');" value="#idTipoSolicitacao=&idSegmento=<%# Eval("Id") %>">
                        <%# Eval("DsNome")%>
                        <span>(<%# Eval("QtdSolicitacao")%>)</span></option>
                </ItemTemplate>
            </asp:Repeater>
        </select>
        <div class="wrapContent">
            <article>
                <header>
                    <fieldset class="miniSearch">
                        <label for="solicitacao">
                            Buscar Solicitação</label>
                        <input type="text" id="txtValorBusca" class="txtField" placeholder="Buscar Solicitação">
                        <button class="orange filtro-adicional" id="btnBuscar">
                            Buscar</button>
                    </fieldset>
                    <div class="filtrosSolicitacaoHome" id="divFiltrosSolicitacao" runat="server">
                        <h2>Filtros aplicados:</h2>
                        <ul>
                            <asp:Repeater ID="rptFiltrosSolicitacao" runat="server">
                                <ItemTemplate>
                                    <li class="btWhite mudar-filtro filtro-adicional fakeLink"><a href="#<%# Eval("DsCampo") %>=">
                                        <%# Eval("DsNome")%>
                                    </a></li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ul>
                    </div>
                </header>
                <div class="mapa-solicitacao-home">
                    <div class="mapa-solicitacao-home-div" id="divMapaSolicitacaoHome">
                    </div>
                </div>
                <div class="requests">
                    <ul class="requests">
                    </ul>
                </div>
                <nav class="filter">
                    <h2>Filtrar:</h2>
                    <ul class="statusSolicitacao">
                        <asp:Repeater ID="rptStatusSolicitacao" runat="server">
                            <ItemTemplate>
                                <li class="<%# (((bool)Eval("FlSelecionado"))? "btOrange " : "btWhite ") %>mudar-filtro filtro-adicional fakeLink">
                                    <a href="#idStatus=<%# Eval("Id") %>">
                                        <%# Eval("DsNome")%>
                                        (<%# Eval("QtdSolicitacao")%>) </a></li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                </nav>
                <nav class="filter fLeft">
                    <ul id="flTipoSolicitacao" runat="server">
                        <!--
                        <li class="btOrange mudar-filtro filtro-adicional fake-link"><a href="#flTipoSolicitacao=null">
                            Todos </a></li>
                        -->
                      <%--  <li class="btOrange mudar-filtro filtro-adicional fake-link"><a href="#flTipoSolicitacao=1">Solicitações </a></li>
                        <li class="btWhite mudar-filtro filtro-adicional fake-link"><a href="#flTipoSolicitacao=2">Atividades </a></li>--%>
                    </ul>
                </nav>
            </article>
        </div>
        <!--/.wrapContent-->
    </section>
    <!--/.panel-->
    <section class="blockBoxes">
        <div class="blockBox">
            <article class="box greyBox">
                <h2>
                    <span>Quantidade de solicitações</span> por Bairros
                </h2>
                <span class="legend">N&ordm; de Solicitações &nbsp;&nbsp;&nbsp;&nbsp; Bairro</span>
                <asp:Repeater ID="rptBairrosMaisAtendidos" runat="server" OnItemDataBound="rptPosicao_ItemDataBound">
                    <HeaderTemplate>
                        <ul class="classificated">
                            <li>
                                <ul>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <li class="mudar-filtro fakeLink" onclick="track('<%# Eval("DsNome") %>', 'Filtro', 'SolicitacoesPorBairro');">
                            <a href="#idBairro=<%# Eval("IdBairro") %>"><span class="pos">
                                <asp:Literal ID="ltrPosicao" runat="server"></asp:Literal>°</span> <span class="points">
                                    <%# Eval("Diferenca").ToString().PadRight(5).Substring(0, 5)%></span> <span class="city">
                                        <%# Eval("DsNome").ToString().PadRight(40).Substring(0, 40)%></span>
                            </a></li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul> </li> </ul>
                    </FooterTemplate>
                </asp:Repeater>
                <!--/.classificated-->
            </article>
            <!--/.box-->
            <article class="box greyBox">
                <h2>
                    <span>Quantidade de solicitações</span> por Tipos
                </h2>
                <span class="legend">N&ordm; de Solicitações &nbsp;&nbsp;&nbsp;&nbsp; Tipo</span>
                <asp:Repeater ID="rptSolicitacoesPorTipo" runat="server" OnItemDataBound="rptPosicao_ItemDataBound">
                    <HeaderTemplate>
                        <ul class="classificated">
                            <li>
                                <ul>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <li onclick="track('<%# Eval("DsTipoSolicitacao") %>', 'Filtro', 'SolicitacoesPorTipo');"
                            class="mudar-filtro fakeLink"><a href="#idTipoSolicitacao=<%# Eval("IdTipoSolicitacao") %>&idSegmento=<%# Eval("IdSegmento") %>">
                                <span class="pos">
                                    <asp:Literal ID="ltrPosicao" runat="server"></asp:Literal>°</span> <span class="points">
                                        <%# Eval("Valor", "{0:0}") %></span> <span class="city">
                                            <%# Eval("DsTipoSolicitacao").ToString().PadRight(40).Substring(0, 40)%></span>
                            </a></li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul> </li> </ul>
                    </FooterTemplate>
                </asp:Repeater>
            </article>
            <!--/.box-->
            <!--
            <article class="box greyBox">
                <h2>
                    <span>Vereadores</span> Mais Solicitados
                </h2>
                <asp:Repeater ID="rptTopVereadores" runat="server" OnItemDataBound="rptTopVereadores_ItemDataBound">
                    <HeaderTemplate>
                        <ul class="requestFull solicitantes">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <li><span class="thumb"><a onclick="track('<%# Eval("DsNome") %>', 'Acesso', 'TopVereadores');"
                            href="<%# Eval("DsUrlAmigavel")%>">
                            <asp:Image ID="imgThumb" CssClass="homeUserImg" runat="server" /></a> </span>
                            <h2>
                                <a onclick="track('<%# Eval("DsNome") %>', 'Acesso', 'TopVereadores');" href="<%# Eval("DsUrlAmigavel")%>">
                                    <%# Eval("DsNome").ToString().PadRight(80).Substring(0, 80)%></a>
                            </h2>
                            <span class="text"><a onclick="track('<%# Eval("DsNome") %>', 'Acesso', 'TopVereadores');"
                                href="<%# Eval("DsUrlAmigavel")%>">
                                <asp:Literal ID="ltrBairroCidade" runat="server"></asp:Literal></a> </span><span
                                    class="likes fakeLink"><a onclick="track('<%# Eval("DsNome") %>', 'Filtro', 'TopVereadores');"
                                        href="<%# Eval("DsUrlAmigavel")%>"><strong>
                                            <%# Eval("QtSolicitacoesApoio")%></strong> Solicitações </a></span>
                        </li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul>
                    </FooterTemplate>
                </asp:Repeater>
            </article>
           -->
            <article class="box greyBox">
                <h2>Últimas Solicitações</h2>
                <asp:Repeater ID="rptUltimasSolicitacoes" runat="server" OnItemDataBound="rptSolicitacoes_ItemDataBound">
                    <HeaderTemplate>
                        <ul class="requestFull">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <li onclick="track('<%# Eval("DsUrlAmigavel") %>', 'Acesso', 'UltimasSolicitacoes');">
                            <span class="thumb"><a href="<%# Eval("DsUrlAmigavel")%>">
                                <asp:Literal ID="lnkImagem" runat="server"></asp:Literal></a></span>
                            <h2>
                                <a href="<%# Eval("DsUrlAmigavel")%>">
                                    <%# Eval("DsTituloSolicitacao").ToString().PadRight(80).Substring(0, 80)%></a>
                            </h2>
                            <span class="data">
                                <asp:Literal ID="ltrDataHora" runat="server"></asp:Literal></span> <span class="text">
                                    <a href="<%# Eval("DsUrlAmigavel")%>">
                                        <%# Eval("DsSolicitacao").ToString().PadRight(90).Substring(0, 90)%></a></span>
                        </li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul>
                    </FooterTemplate>
                </asp:Repeater>
            </article>
            <article class="box greyBox">
                <h2>Solicitações Com Mais Apoio</h2>
                <asp:Repeater ID="rptSolicitacoesMaisApoio" runat="server" OnItemDataBound="rptSolicitacoes_ItemDataBound">
                    <HeaderTemplate>
                        <ul class="requestFull">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <li onclick="track('<%# Eval("DsUrlAmigavel") %>', 'Acesso', 'SolicitacoesMaisCurtidas');">
                            <span class="thumb"><a href="<%# Eval("DsUrlAmigavel")%>">
                                <asp:Literal ID="lnkImagem" runat="server"></asp:Literal></a> </span>
                            <h2>
                                <a href="<%# Eval("DsUrlAmigavel")%>">
                                    <%# Eval("DsTituloSolicitacao").ToString().PadRight(80).Substring(0, 80)%></a>
                            </h2>
                            <span class="text"><a href="<%# Eval("DsUrlAmigavel")%>">
                                <%# Eval("DsSolicitacao").ToString().PadRight(90).Substring(0, 90)%></a></span>
                            <span class="likes"><strong>
                                <asp:Literal ID="ltrQtCurtidas" runat="server" /></strong>
                                <asp:Literal ID="ltrTextoCurtida" runat="server" /></span> </li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul>
                    </FooterTemplate>
                </asp:Repeater>
            </article>
            <!--/.box-->
          <!--   <article class="box greyBox">
                <h2>Curtidas por Assessores</h2>
                <asp:Repeater ID="rptPrincipaisSolicitantesPorLike" runat="server" OnItemDataBound="rptPrincipaisSolicitantesPorLike_ItemDataBound">
                    <HeaderTemplate>
                        <ul class="requestFull solicitantes">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <li><span class="thumb"><a onclick="track('<%# Eval("DsNome") %>', 'Acesso', 'TopUsuariosLike');"
                            href="<%# Eval("DsUrlAmigavel")%>">
                            <asp:Literal ID="lnkImagem" runat="server"></asp:Literal></a> </span>
                            <h2>
                                <a onclick="track('<%# Eval("DsNome") %>', 'Acesso', 'TopUsuariosLike');" href="<%# Eval("DsUrlAmigavel")%>">
                                    <%# Eval("DsNome").ToString().PadRight(80).Substring(0, 80)%></a>
                            </h2>
                            <span class="text"><a onclick="track('<%# Eval("DsNome") %>', 'Acesso', 'TopUsuariosLike');"
                                href="<%# Eval("DsUrlAmigavel")%>">
                                <asp:Literal ID="ltrBairroCidade" runat="server"></asp:Literal></a> </span><span
                                    class="likes mudar-filtro fakeLink"><a onclick="track('<%# Eval("DsNome") %>', 'Filtro', 'TopUsuariosLike');"
                                        href="#idUsuario=<%# Eval("IdUsuario")%>"><strong>
                                            <asp:Literal ID="ltrQuantidadeLikesUsuario" runat="server"></asp:Literal></strong>
                                        Curtidas </a></span></li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul>
                    </FooterTemplate>
                </asp:Repeater>
            </article>
            -->
            <article class="box greyBox">
                <h2>Ultimas Respondidas</h2>
                <asp:Repeater ID="rptUltimasRespondidas" runat="server" OnItemDataBound="rptUltimasRespondidasItemDataBound">
                    <HeaderTemplate>
                        <ul class="requestFull">
                    </HeaderTemplate>
                    <ItemTemplate>
                           <li onclick="track('<%# Eval("DsUrlAmigavel") %>', 'Acesso', 'UltimasSolicitacoes');">
                            <span class="thumb"><a href="<%# Eval("DsUrlAmigavel")%>">
                                <asp:Literal ID="lnkImagem" runat="server"></asp:Literal></a></span>
                            <h2>
                                <a href="<%# Eval("DsUrlAmigavel")%>">
                                    <%# Eval("DsTituloSolicitacao").ToString().PadRight(80).Substring(0, 80)%></a>
                            </h2>
                            <span class="data">
                                <asp:Literal ID="ltrDataHora" runat="server"></asp:Literal></span> <span class="text">
                                    <a href="<%# Eval("DsUrlAmigavel")%>">
                                        <%# Eval("DsSolicitacao").ToString().PadRight(90).Substring(0, 90)%></a></span>
                        </li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul>
                    </FooterTemplate>
                </asp:Repeater>
            </article>

            <article class="box greyBox">
                <h2>Últimos Conhecimentos</h2>
                <asp:Repeater ID="rptConhecimentos" runat="server" OnItemDataBound="rptConhecimentos_ItemDataBound">
                    <HeaderTemplate>
                        <ul class="requestFull solicitantes">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <li><span class="thumb">
                                <a href="#" id="lnkConhecimento1" runat="server">
                            <asp:Literal ID="lnkImagem" runat="server"></asp:Literal></a> </span>
                            <h2 style="width:100%;">
                                <a href="#" runat="server" id="lnkConhecimento2">
                                    <%# Eval("DsTituloNoticia").ToString().PadRight(80).Substring(0, 80)%></a>
                            </h2>
                            <span class="data"><%# Eval("DtNoticia", "{0:dd/MM/yyyy '-' hh:mm}") %></span>
                            <span class="text">
                                <a href="#" runat="server" id="lnkConhecimento3">
                                    <%# Eval("DsRelease").ToString().PadRight(80).Substring(0, 80) %>
                                </a>
                            </span>
                        </li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul>
                    </FooterTemplate>
                </asp:Repeater>
            </article>
            <!--
            <article class="box greyBox">
                <h2>
                    Top Usuários</h2>
                <asp:Repeater ID="rptPrincipaisSolicitantes" runat="server" OnItemDataBound="rptPrincipaisSolicitantes_ItemDataBound">
                    <HeaderTemplate>
                        <ul class="requestFull solicitantes">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <li><span class="thumb"><a onclick="track('<%# Eval("DsNome") %>', 'Acesso', 'TopUsuarios');"
                            href="<%# Eval("DsUrlAmigavel")%>">
                            <asp:Literal ID="lnkImagem" runat="server"></asp:Literal></a> </span>
                            <h2>
                                <a onclick="track('<%# Eval("DsNome") %>', 'Acesso', 'TopUsuarios');" href="<%# Eval("DsUrlAmigavel")%>">
                                    <%# Eval("DsNome").ToString().PadRight(80).Substring(0, 80)%></a>
                            </h2>
                            <span class="text"><a onclick="track('<%# Eval("DsNome") %>', 'Acesso', 'TopUsuarios');"
                                href="<%# Eval("DsUrlAmigavel")%>">
                                <asp:Literal ID="ltrBairroCidade" runat="server"></asp:Literal></a> </span><span
                                    class="likes mudar-filtro fakeLink"><a onclick="track('<%# Eval("DsNome") %>', 'Filtro', 'TopUsuarios');"
                                        href="#idUsuario=<%# Eval("IdUsuario")%>"><strong>
                                            <asp:Literal ID="ltrQuantidadeSolicitacoesUsuario" runat="server"></asp:Literal></strong>
                                        Solicitações </a></span></li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul>
                    </FooterTemplate>
                </asp:Repeater>
            </article>
            -->
            <!--/.box-->
        </div>
        <!--/.blockbox-->
    </section>
    <!--/.blockboxes-->
    <asp:Repeater ID="rptUtilidadePublica" runat="server" OnItemDataBound="rptUtilidadePublica_ItemDataBound">
        <HeaderTemplate>
            <h2 style="font-size: 1.35em;">Utilidade Pública</h2>
            <ul class="utilidadePublica">
        </HeaderTemplate>
        <ItemTemplate>
            <li>
                <div>
                    <a href="<%# Eval("DsLink") %>">
                        <%# Eval("DsTitulo") %>. <span>
                            <%# Eval("DsLink") %></span></a>
                </div>
                <img id="imgImagemDestaque" runat="server" alt="" src="#" />
            </li>
        </ItemTemplate>
        <FooterTemplate>
            </ul>
        </FooterTemplate>
    </asp:Repeater>
    <!--
    <div class="greyBox wrapSlider">
        <h2>
            Últimas Fotos Publicadas</h2>
        <div class="flexslider">
            <asp:Repeater ID="rptUltimasFotosPublicadas" runat="server" OnItemDataBound="rptUltimasFotosPublicadas_ItemDataBound">
                <HeaderTemplate>
                    <ul class="slides">
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Literal ID="lnkImagem" runat="server"></asp:Literal></ItemTemplate>
                <FooterTemplate>
                    </ul>
                </FooterTemplate>
            </asp:Repeater>
        </div>
        <ul class="flex-direction-nav">
            <li><a class="flex-prev" href="#">Previous</a></li>
            <li><a class="flex-next" href="#">Next</a></li>
        </ul>
    </div>
    //-->
    <!--/.greyBox-->
    <!--
    <div class="greyBox wrapSlider right">
        <h2>
            Últimos Vídeos Publicados</h2>
        <div class="flexslider">
            <asp:Repeater ID="rptUltimosVideosPublicados" runat="server" OnItemDataBound="rptUltimosVideosPublicados_ItemDataBound">
                <HeaderTemplate>
                    <ul class="slides">
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Literal ID="lnkImagem" runat="server"></asp:Literal></ItemTemplate>
                <FooterTemplate>
                    </ul>
                </FooterTemplate>
            </asp:Repeater>
        </div>
        <ul class="flex-direction-nav">
            <li><a class="flex-prev" href="#">Previous</a></li>
            <li><a class="flex-next" href="#">Next</a></li>
        </ul>
    </div>
    //-->
    <!--/.greyBox-->
    <div style="clear: both; display: block; margin: 100px 0 0 0; padding: 0.8em 0; width: 100%;">
    </div>
    <%--<div class="newsletterPanel">
        <h2>
            Deseja ficar por dento das solicitações da sua cidade?</h2>
        <fieldset>
            <label>
                Assine a Newsletter de Uberlândia/MG</label>
            <input type="text" value="" placeholder="Digite seu e-mail" class="txtField">
            <button class="orange">
                Cadastrar</button>
        </fieldset>
        <ul class="social">
            <li class="rss"><a href="#" rel="external"><span>RSS/Feed</span> Uberlândia </a>
            </li>
            <li class="twitter"><a href="#" rel="external"><span>Twitter</span> Uberlândia </a>
            </li>
        </ul>
        <!--/.social-->
    </div>--%>
    <!--/.newsletterPanel-->
    <div id="divRankingExplicacao" class="modal-termos popupGrafico">
        <p>
            <span class="spanDsNomeCidade"></span>tem <span class="spanQtdSolicitacoesCidade"></span>solicitações, sendo dessas <span class="spanQtdSolicitacoesRespondidasCidade"></span>respondidas pela prefeitura, gerando um percentual de <span class="spanPercSolicitacoesRespondidasCidade"></span>% respondidas.
        </p>
        <p>
            <span class="spanDsNomeCidade"></span>tem também uma média de notas dadas pelos
            solicitantes de <span class="spanMediaNotasCidade"></span>.
        </p>
        <p>
            A média geral das notas das solicitações do site é de: <span class="spanMediaNotas"></span>.
        </p>
        <p>
            O OSUberlandia tem <span class="spanQtdTotalSolicitacoes"></span>solicitações cadastradas,
            sendo dessas <span class="spanQtdTotalSolicitacoesRespondidas"></span>respondidas
            pelas prefeituras, gerando um percentual de <span class="spanPercTotalSolicitacoesRespondidas"></span>% respondidas.
        </p>
        <p>
            A média geral de notas das prefeituras é de: <span class="spanMediaNotas"></span>
            .
        </p>
        <p>
            Ao dividirmos a média das notas das solicitações de <span class="spanDsNomeCidade"></span>pela média geral das notas obtemos uma relação da média das notas de <span
                class="spanDsNomeCidade"></span>com a média geral, com um valor <span class="spanRelMedias"></span>.
        </p>
        <p>
            Ao dividirmos o percentual de solicitações respondidas pela prefeitura de <span class="spanDsNomeCidade"></span>pelo percentual de solicitações respondias obtemos uma relação do percentual
            de solicitações respondidas por <span class="spanDsNomeCidade"></span>com o percentual
            geral, com um valor de <span class="spanRelPercentuais"></span>.
        </p>
        <p>
            Ao multiplicarmos a relação da média, com a relação dos percentuais e com um valor
            de 10.000, temos a pontuação dada a cidade de <span class="spanDsNomeCidade"></span>
            pelo Indice OSUberlandia de Cidades.
        </p>
        <p>
            Então, de acordo com essa pontuação o site OSUberlandia, em conjunto com a nota
            atribuída pelos nossos solicitantes, definimos que a cidade de <span class="spanDsNomeCidade"></span>se encontra na posição <span class="spanNrPosicao"></span>do Indice OSUberlandia de Cidades de Melhores Cidades com <span class="spanVrPontuacao"></span>pontos.
        </p>
    </div>
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="CadastrarSolicitacao.aspx.cs" Inherits="_CadastrarSolicitacao" EnableEventValidation="true" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script src="Scripts/jquery.maskedinput-1.1.4.pack.js" type="text/javascript"></script>
    <script type="text/javascript" src="Scripts/jsapi.js"></script>
    <link rel="stylesheet" href="Css/jquery.fileupload-ui.css" />
    <link href="http://fonts.googleapis.com/css?family=Open+Sans:600" type="text/css"
        rel="stylesheet" />
    <link href="Css/jquery.jscrollpane.css" type="text/css" rel="stylesheet" />
    <script type="text/javascript" src="http://maps.googleapis.com/maps/api/js?sensor=false"></script>
    <script src="Scripts/Utilitario.js" type="text/javascript"></script>
    <script src='Scripts/CadastrarSolicitacao.js?v=<asp:Literal ID="ltrScriptsWizardjs" runat="server" />'
        type="text/javascript"></script>
    <link rel="Stylesheet" href='Css/CadastrarSolicitacao.css?v=<asp:Literal ID="ltrCssWizardcss" runat="server" />' />
    <script type="text/javascript" src='Scripts/mapa.js?v=<asp:literal runat="server" ID="ltrMapaJs" />'></script>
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
    <link rel="Stylesheet" href="Css/jquery.mCustomScrollbar.css" />
    <script type="text/javascript" src="Scripts/jquery.mCustomScrollbar.js"></script>
    <link rel="Stylesheet" href="Css/jquery-ui-1.10.1.custom.css" />
    <script type="text/javascript" src="Scripts/jquery-ui-1.10.1.custom.js"></script>
    <script type="text/javascript">
        
        $(document).ready(function () {

        });
        function AbreJanelaPublicarFacebook() {
            $("#divPerguntaPublicarFacebook").slideUp();
            $("#divPublicarFacebook").slideDown();
        }
    </script>
    <!--<script src='Scripts/CadastrarSolicitacao.js?v=<asp:literal runat="server" ID="ltrCadastrarSolicitacaoJs" />'
        type="text/javascript"></script>-->
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div id="CadastrarSolicitacao" class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <ul class="breadcrumb">
                    <li><a href="/">Página Inicial</a></li>
                    <li><strong>Como Funciona</strong></li>
                </ul>
                <div>
                    <h1>Nova Solicitação
                    </h1>
                </div>
                <p>
                    Este é o espaço onde você, usuário, cadastrará sua solicitação que será direcionada
                    ao Poder Executivo. Envie aqui requerimentos, sugestões, pedidos de informação,
                    críticas e denúncias à Prefeitura, preenchendo os dados abaixo.
                </p>
                <div class="menu-passos-cadastro-solicitacao passo1 semTransition">
                    &nbsp;
                </div>
                <div id="wizard" class="semTransition">
                    <div class="wizard-underlay">
                        <div class="internal-wizard active-step" data-passo="1">
                            <h2>
                                <span>1</span>Selecione o Segmento</h2>
                            <div class="cadastrar-solicitacao external-box">
                                <asp:Repeater ID="rptSegmentos" runat="server" OnItemDataBound="rptSegmentos_ItemDataBound">
                                    <HeaderTemplate>
                                        <ul>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <li data-tipo="avancar" data-nomesegmento="<%# Eval("DsSegmento") %>" data-idsegmento="<%# Eval("IdSegmento") %>"
                                            class="cadastrar-solicitacao internal-option opcao-segmento">
                                            <asp:Image ID="imgIconeSegmento" runat="server" />
                                            <%# Eval("DsSegmento") %></li>
                                        <%# ((Container.ItemIndex % 3 == 0) ? "</ul><ul>" : "")%>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </ul>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </div>
                            <div class="wizard-control">
                                <img alt="" class="internal-wizard-button" data-tipo="voltar" src="Images/SetaAnteriorDesativado.png"
                                    onclick="Turba.alerta('Botão voltar é ativado apenas para os próximos passos.');" />
                                <img alt="" class="right" src="Images/SetaProximoDesativado.png" onclick="Turba.alerta('Selecione um segmento.');" />
                            </div>
                        </div>
                        <div class="internal-wizard" data-passo="2">
                            <h2>
                                <span>2</span>Marque o assunto da solicitação</h2>
                            <ul id="tipoSolicitacao">
                            </ul>
                            <div class="wizard-control">
                                <img alt="" class="internal-wizard-button" data-tipo="voltar" src="Images/SetaAnterior.png" />
                                <img alt="" class="right" src="Images/SetaProximoDesativado.png" onclick="Turba.alerta('Selecione o tipo de solicitação.');" />
                            </div>
                        </div>
                        <div class="internal-wizard" data-passo="3">
                            <h2>
                                <span>3</span>Registre a Solicitação</h2>
                            <fieldset class="simpleForm create criarSolicitacao">
                                <ul>
                                    <li>
                                        <label>
                                            Título da Solicitação(*):</label>
                                        <input class="txtField" type="text" id="txtTituloSolicitacao" maxlength="100" />
                                    </li>
                                    <li>
                                        <label>
                                            Descrição da Solicitação(*):</label>
                                        <textarea class="txtField" cols="" rows="1" id="txtDescricao"></textarea>
                                    </li>
                                </ul>
                                <div class="headerFields anexo">
                                    <h3>Deseja inserir um anexo?</h3>
                                    <p>
                                        Você tem a opção de enviar documentos de texto, fotos e vídeos. Permitido somente
                                        arquivos word, excel, pdf, txt, imagens com até 5 MB e vídeos com até 20 MB nos
                                        formatos aceitos pelo Youtube.
                                    </p>
                                </div>
                                <ul>
                                    <li><span class="block" id="lblUploadArquivo"></span></li>
                                </ul>
                                <div id="lblImagensInseridas">
                                    <h4>Imagens Inserida(s):</h4>
                                    <ul class="downloads upload images" id="tbImagensAnexos">
                                    </ul>
                                </div>
                                <div id="lblDocumentosInseridos">
                                    <h4>Documentos Inserido(s):</h4>
                                    <ul class="downloads upload images" id="tbDocumentosAnexos">
                                    </ul>
                                </div>
                                <div id="lblVideosInseridos">
                                    <h4>Videos Inserido(s):</h4>
                                    <ul class="downloads upload images" id="tbVideosAnexos">
                                    </ul>
                                </div>
                            </fieldset>
                            <div class="wizard-control">
                                <img alt="" class="internal-wizard-button" data-tipo="voltar" src="Images/SetaAnterior.png" />
                                <img alt="" class="right" src="Images/SetaProximo.png" onclick="validaPasso3();" />
                            </div>
                            <!--<button class="orange" onclick="validaPasso3();">
                                Avançar</button>-->
                        </div>
                        <div class="internal-wizard" data-passo="4">
                            <h2>
                                <span>4</span>Deseja indicar a localização?</h2>
                            <div id="divBotoesLocalizacao">
                                <a href="javascript:void(0);">
                                    <img src="Images/bt_sim.png" alt="Sim" onclick="ExibirFormEndereco(); return false;" /></a>&nbsp;&nbsp;
                                <a href="#" onclick="return gotoPassoFinal2();">
                                    <img src="Images/bt_nao.png" alt="Não" /></a>
                            </div>
                            <fieldset class="simpleForm create criarSolicitacao">
                                <ul id="fsetEnderecoSolicitacao">
                                    <li>
                                        <button class="orange" runat="server" id="btnLocalizarViaGps" onclick="PosicionaMapaViaGeolocation();">
                                            Tentar localizar via GPS</button></li>
                                    <li class="multiLines"><span class="block letters3">
                                        <label>
                                            Estado(*):</label>
                                        <asp:DropDownList CssClass="txtField" ID="ddlEstado" DataValueField="cdUF" DataTextField="dsUf"
                                            runat="server">
                                        </asp:DropDownList>
                                    </span><span class="block letters3">
                                        <label>
                                            Cidade(*):</label>
                                        <asp:DropDownList CssClass="txtField" ID="ddlCidade" runat="server">
                                        </asp:DropDownList>
                                    </span><span class="block letters3">
                                        <label id="lbBairro">
                                            Bairro:</label>
                                        <asp:DropDownList CssClass="txtField" ID="ddlBairro" runat="server">
                                        </asp:DropDownList>
                                    </span></li>
                                    <li class="multiLines"><span class="block letters2">
                                        <label>
                                            Endereço:</label>
                                        <input class="txtField" type="text" id="txtEndereco" runat="server" />
                                    </span><span class="block letters2">
                                        <label>
                                            Número do Endereço:</label>
                                        <input class="txtField halfField" type="text" id="txtNumero" runat="server" />
                                    </span></li>
                                    <li class="multiLines"><span class="block letters2">
                                        <label>
                                            Ponto de Referência da Solicitação:</label>
                                        <input class="txtField" type="text" id="txtComplemento" runat="server" />
                                    </span></li>
                                </ul>
                            </fieldset>
                            <!--
                            <div id="consegueindicar">
                                <button onclick="mostraMapa();">
                                    Sim</button>
                                <button onclick="vaiPassoCincoEscondeMapa();">
                                    Não</button>
                            </div>
                            -->
                            <div id="mapaparte4">
                                <div style="padding: 15px 10px; background: #D3D3D3; border-radius: 5px;">
                                    <div id="mapa" style="width: 100%; height: 300px;">
                                    </div>
                                    <input type="hidden" id="txtLatitude" name="txtLatitude" />
                                    <input type="hidden" id="txtLongitude" name="txtLongitude" />
                                </div>
                            </div>
                            <div class="wizard-control">
                                <img alt="" class="internal-wizard-button" data-tipo="voltar" src="Images/SetaAnterior.png" />
                                <img alt="" class="right" src="Images/SetaProximo.png" onclick="gotoPassoFinal();" />
                            </div>
                            <!--<button class="orange" onclick="gotoPassoFinal();">
                                Avançar</button>-->
                            <!--button class="internal-wizard-button" data-tipo="avancar"
                                Avançar</button-->
                        </div>
                        <%--<div class="internal-wizard" data-passo="5" id="passoDadosUsuario" runat="server">
                            <h2>
                                <span>5</span>Dados do Usuário</h2>
                            <fieldset class="simpleForm create criarSolicitacao">
                                <ul id="Ul2">
                                    <li class="multiLines"><span class="block letters3">
                                        <label>
                                            E-mail: (*)</label>
                                        <input type="text" class="txtField" id="txtEmailUsuario" />
                                    </span><span class="block letters3">
                                        <label>
                                            Nome: (*)</label>
                                        <input type="text" class="txtField" id="txtNomeUsuario" />
                                    </span><span class="block letters3">
                                        <label>
                                            Data de Nascimento:</label>
                                        <input type="text" class="txtField" id="txtDtNascimentoUsuario" />
                                    </span></li>
                                    <li class="multiLines"><span class="block letters3">
                                        <label>
                                            Telefone:</label>
                                        <input type="text" class="txtField" id="txtTelefoneUsuario" />
                                    </span><span class="block letters3">
                                        <label>
                                            Sexo:</label>
                                        <input type="radio" name="sexo" value="M" id="radSexoM" />&nbsp;Masculino&nbsp;<input
                                            type="radio" name="sexo" value="F" id="radSexoF" />&nbsp;Feminino </span><span class="block letters3">
                                                <label>
                                                    CEP:</label>
                                                <input type="text" class="txtField" id="txtCepUsuario" />
                                            </span></li>
                                    <li class="multiLines"><span class="block letters3">
                                        <label>
                                            Estado:</label>
                                        <asp:DropDownList CssClass="txtField" ID="ddlEstadoUsuario" DataValueField="CdUF"
                                            DataTextField="DsUF" runat="server">
                                        </asp:DropDownList>
                                    </span><span class="block letters3">
                                        <label>
                                            Cidade:</label>
                                        <asp:DropDownList CssClass="txtField" ID="ddlCidadeUsuario" runat="server" DataValueField="IdCidade"
                                            DataTextField="DsNome">
                                        </asp:DropDownList>
                                    </span><span class="block letters3">
                                        <label id="Label1">
                                            Bairro:</label>
                                        <asp:DropDownList CssClass="txtField" ID="ddlBairroUsuario" runat="server">
                                        </asp:DropDownList>
                                    </span></li>
                                    <li class="multiLines"><span class="block letters2">
                                        <label>
                                            Endereço:</label>
                                        <input class="txtField" type="text" id="txtEnderecoUsuario" runat="server" />
                                    </span><span class="block letters2">
                                        <label>
                                            Número do Endereço:</label>
                                        <input class="txtField halfField" type="text" id="txtNumeroEnderecoUsuario" runat="server" />
                                    </span></li>
                                    <li class="multiLines"><span class="block letters2">
                                        <label>
                                            Ponto de Referência da Solicitação:</label>
                                        <input class="txtField" type="text" id="txtComplementoUsuario" runat="server" />
                                    </span><span class="block letters2">
                                        <label>
                                            Grupo: (*)</label>
                                        <asp:DropDownList ID="ddlGrupos" runat="server" DataTextField="DsNome" DataValueField="IdGrupoEleitor"
                                            CssClass="txtField" />
                                    </span></li>
                                </ul>
                            </fieldset>
                            <div class="wizard-control">
                                <img alt="" class="internal-wizard-button" onclick="Wizard.moveTo(4); return false;"
                                    src="Images/SetaAnterior.png" />
                                <img alt="" class="right internal-wizard-button" src="Images/SetaProximo.png" onclick="return ValidadaPassoDadosUsuario();" />
                            </div>
                        </div>--%>
                        <%--<div class="internal-wizard" data-passo="5" id="passoVereador" runat="server">
                            <h2>
                                <span>5</span>Escolha um vereador(a) para apoiar sua solicitação</h2>
                            <div id="divAreaVereador">
                                <a href="javascript:void(0);">
                                    <img src="Images/bt_sim.png" alt="Sim" onclick="ExibirAreaVereador();" /></a>&nbsp;&nbsp;
                                <a href="#" onclick="Wizard.moveTo(Wizard.active+1); return false;">
                                    <img src="Images/bt_nao.png" alt="Não" /></a>
                            </div>
                            <div id="areaVereadorSelecao" style="display: none;">
                                <fieldset class="simpleForm create criarSolicitacao">
                                    <ul id="Ul1">
                                        <li class="multiLines"><span class="block letters3">
                                            <label>
                                                Buscar por nome:</label>
                                            <input class="txtField" type="text" id="txtFiltroVereador" runat="server" />
                                        </span></li>
                                </fieldset>
                                <div id="container">
                                    <div id="div-scroll-pane">
                                        <ul id="selecao-vereador">
                                            <asp:Repeater ID="rptPoliticos" runat="server" OnItemDataBound="rptPoliticos_ItemDataBound">
                                                <ItemTemplate>
                                                    <li style="cursor: pointer;">
                                                        <div>
                                                            <input type="checkbox" data-idpolitico="<%# Eval("IdUsuarioPolitico") %>" name="vereador"
                                                                class="radio-politico-select" />
                                                        </div>
                                                        <img id="imgPolitico" runat="server" src="Images/sample/ft-usuario.jpg" width="50"
                                                            height="50" alt="" class="img-politico" />
                                                        <div class="nome nome-politico">
                                                            <%# Eval("DsNome") %>
                                                        </div>
                                                    </li>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </ul>
                                    </div>
                                </div>
                            </div>
                            <div class="wizard-control">
                                <img alt="" class="internal-wizard-button" onclick="Wizard.moveTo(4); return false;"
                                    src="Images/SetaAnterior.png" />
                                <img alt="" class="right internal-wizard-button" src="Images/SetaProximo.png" data-tipo="avancar" />
                            </div>
                        </div>
                        <div class="internal-wizard" data-passo="5">
                            <h2>
                                <span>5</span>Convide seus amigos(a) do facebook para apoiar sua solicitação</h2>
                            <div id="divConvidaAmigosPergunta">
                                <a href="javascript:void(0);">
                                    <img src="Images/bt_sim.png" alt="Sim" onclick="AbreJanelaConviteFacebook();" /></a>&nbsp;&nbsp;
                                <a href="#" onclick="Wizard.moveTo(Wizard.active+1); return false;">
                                    <img src="Images/bt_nao.png" alt="Não" /></a>
                            </div>
                            <div class="wizard-control">
                                <img alt="" class="internal-wizard-button" onclick="Wizard.moveTo(4); return false;"
                                    src="Images/SetaAnterior.png" />
                                <img alt="" class="right internal-wizard-button" src="Images/SetaProximo.png" data-tipo="avancar" />
                            </div>
                        </div>
                        <div class="internal-wizard" data-passo="6">
                            <h2>
                                <span>6</span>Publicar no facebook?</h2>
                            <div id="divPerguntaPublicarFacebook">
                                <a href="javascript:void(0);">
                                    <img src="Images/bt_sim.png" alt="Sim" onclick="AbreJanelaPublicarFacebook();" /></a>&nbsp;&nbsp;
                                <a href="#" onclick="Wizard.moveTo(Wizard.active+1); return false;">
                                    <img src="Images/bt_nao.png" alt="Não" /></a>
                            </div>
                            <div id="divPublicarFacebook" style="display: none;">
                                <fieldset class="simpleForm create criarSolicitacao">
                                    <ul>
                                        <li>
                                            <label>Mensagem:</label>
                                            <textarea class="txtField" id="txtMensagemFacebook"></textarea>
                                        </li>
                                    </ul>
                                </fieldset>
                            </div>
                            <div class="wizard-control">
                                <img alt="" class="internal-wizard-button" data-tipo="voltar" src="Images/SetaAnterior.png" />
                                <img alt="" class="right internal-wizard-button" src="Images/SetaProximo.png" data-tipo="avancar" />
                            </div>
                        </div>--%>
                        <div class="internal-wizard" data-passo="5">
                            <h2>
                                <span>5</span>Confirmar solicitação</h2>
                            <div class="previsualizacao">
                                <ul>
                                    <li><strong>Segmento:</strong><br />
                                        <span id="spanSegmento"></span></li>
                                    <li><strong>Tipo:</strong><br />
                                        <span id="spanTipo"></span></li>
                                    <li><strong>Título:</strong><br />
                                        <span id="spanTitulo"></span></li>
                                    <li><strong>Descrição:</strong><br />
                                        <span id="spanDescricao"></span></li>
                 <%--                   <li><strong>Vereador(a) selecionado(a) para apoiar sua solicitação:</strong><br />
                                        <span id="spanVereador" runat="server">Não foi selecionado um vereador</span></li>--%>
                                    <li id="liAnexosParte5" style="display: none;"><strong>Anexos:</strong><br />
                                        <ul id="spanAnexos">
                                        </ul>
                                    </li>
                                    <li id="liMapaParte5" class="clearfix"><strong>Localização:</strong><br />
                                        <br />
                                        <div id="mapaLocalizacao" style="width: 813px; height: 350px;">
                                        </div>
                                    </li>
                                </ul>
                            </div>
                            <div class="wizard-control final">
                                <img alt="" class="internal-wizard-button" data-tipo="voltar" src="Images/SetaAnterior.png" />
                                <button type="button" class="confirmar-cadastro" onclick="sendCadastro(this);">
                                    Confirmar solicitação</button>
                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

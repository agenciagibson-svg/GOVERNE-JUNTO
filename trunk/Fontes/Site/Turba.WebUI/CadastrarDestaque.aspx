<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="CadastrarDestaque.aspx.cs" Inherits="_CadastrarDestaque" ValidateRequest="false" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <link rel="stylesheet" href="Css/jquery.fileupload-ui.css" />
    <link rel="stylesheet" href="Css/redactor.css" />
    <script type="text/javascript" src="Scripts/redactor.min.js"></script>
    <script type="text/javascript" src="Scripts/ajaxupload.js"></script>
    <script src="Scripts/jquery.maskedinput-1.1.4.pack.js" type="text/javascript"></script>
    <script src='Scripts/CadastrarDestaque.js?v=<asp:literal runat="server" ID="ltrCadastrarDestaqueJs" />'
        type="text/javascript"></script>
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
        <section class="content hasColumn">
            <article>
                <header>
                    <h1>
                        Cadastro de Destaque</h1>
                </header>
                <p>
                    Aqui é aonde se cadastra os destaques da HOME</p>
                <fieldset class="simpleForm create criarSolicitacao criarDestaque">
                    <ul id="tbImagens">
                        <li class="halfMidle">
                            <label>
                                Título:</label>
                            <input id="txtTitulo" class="txtField" type="text" maxlength="200" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Link (ex.: http://www.google.com):</label>
                            <input id="txtLink" class="txtField" type="text" maxlength="100" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Estado(*):</label>
                            <select ID="ddlEstado" runat="server" class="txtField"></select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Cidade(*):</label>
                            <select ID="ddlCidade" runat="server" class="txtField">
                                <option value="">Selecione um estado primeiro</option>
                            </select>
                        </li>
                        <li class="halfMiddleClear">
                            <label>
                                Data de Entrada(*):</label>
                            <input id="txtDataEntrada" class="txtField" type="text" maxlength="10" runat="server" />
                        </li>
                        <li class="halfMiddleClear">
                            <label>
                                Data de Saída(*):</label>
                            <input id="txtDataSaida" class="txtField" type="text" maxlength="10" runat="server" />
                        </li>
                        <li><span class="block" id="lblUploadArquivo" runat="server"></span></li>
                        <li id="liExcluirImagem" runat="server">
                            <img id="imgDestaque" runat="server" src="" width="365" height="192" />
                            <button type="button" id="btnExcluirImagem" runat="server" class="orange">Excluir</button></li>
                        </li>
                    </ul>
                    <ul>
                        <li>
                            <button id="btnSalvar" class="orange noMarginLeft">
                                Salvar</button>
                        </li>
                    </ul>
                </fieldset>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

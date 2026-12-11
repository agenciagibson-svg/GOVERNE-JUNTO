<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="CadastrarNoticia.aspx.cs" Inherits="_CadastrarNoticia" ValidateRequest="false" %>

<%@ Register Src="Includes/PainelAdmin.ascx" TagName="PainelAdminUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <link rel="stylesheet" href="Css/jquery.fileupload-ui.css" />
    
    <link rel="stylesheet" href="Css/redactor.css" />
    <script type="text/javascript" src="Scripts/redactor.min.js"></script>
    <script type="text/javascript" src="Scripts/ajaxupload.js"></script>
    <script src="Scripts/jquery.maskedinput-1.1.4.pack.js" type="text/javascript"></script>
    <script src="Scripts/NoticiaCadastro.js?v=<asp:literal runat="server" ID="ltrNoticiaCadastroJs" />" type="text/javascript"></script>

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
                        Cadastro de Noticia</h1>
                </header>
                <p>
                    O proje to tramita em regime de prioridade e será analisado em caráter conclusivo
                    pelas comissões de Ciência e Tecnologia, Comunicação e Informática; de Minas e Energia;
                    de Finanças e Tributação; e de Constituição e Justiça e de Cidadania. Nemo enim
                    ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur
                    magni dolores eos qui ratione voluptatem sequi nesciunt.</p>
                <fieldset class="simpleForm criarSolicitacao criarDestaque create">
                    <ul>
                        <li class="halfMidle">
                            <label>
                                Título(*):</label>
                            <input id="txtTitulo" class="txtField" type="text" maxlength="200" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Release(*):</label>
                            <input id="txtRelease" class="txtField" type="text" maxlength="500" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                URL Externa(*):</label>
                            <input id="txtUrlExterna" class="txtField" type="text" maxlength="500" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Autor(*):</label>
                            <input id="txtAutor" class="txtField" type="text" maxlength="50" runat="server" />
                        </li>
                        <li>
                            <label>
                                Estado</label>
                            <select id="ddlEstado" class="txtField" size="1" runat="server">
                            </select>
                        </li>
                        <li>
                            <label>
                                Cidade</label>
                            <select id="ddlCidade" class="txtField" size="1" runat="server">
                                <option value="">Escolha um estado primeiro</option>
                            </select>
                        </li>
                        <li class="halfMiddleClear">
                            <label>
                                Data da Noticia(*):</label>
                            <input id="txtDataNoticia" class="txtField" type="text" maxlength="10" runat="server" />
                        </li>
                        <li class="halfMiddleClear">
                            <label>
                                Data de Cadastro:</label>
                            <input id="txtDataCadastro" class="txtField" type="text" maxlength="10" runat="server" />
                        </li>
                        <li class="halfMidleClear">
                            <h2>
                                Inserir Imagens
                            </h2>
                        </li>
                        <ul>
                            <li><span class="block"></span></li>
                        <li><span class="block" id="lblUploadArquivo">
                                <%--<input class="txtField" type="file" id="btInserirArquivo" name="btInserirArquivo" />--%>
                            </span></li>
                        </ul>
                        <div id="lblImagensInseridas">
                            <h4>
                                Imagens Inserida(s):</h4>
                            <ul class="downloads upload images" id="tbImagensAnexos">
                            <asp:Repeater ID="rptImagens" runat="server" OnItemDataBound="rptImagens_ItemDataBound">
                                <ItemTemplate>
                                    <li>
                                        <a href="javascript:void(0);">
                                            <asp:Image ID="imgAnexo" runat="server" />
                                        </a>
                                        <span>
                                            <asp:HyperLink ID="lnkAnexo" runat="server"></asp:HyperLink>
                                        </span>
                                    </li>
                                </ItemTemplate>
                            </asp:Repeater>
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
                        <li class="halfMidle" id="liTextEditor">
                            <label>
                                Noticia(*):</label>
                            <div>
                                <textarea id="txtNoticia" name="content" runat="server"></textarea>
                            </div>
                        </li>
                    </ul>
                    <button id="btnSalvar" class="orange noMarginLeft">
                        Salvar</button>
                </fieldset>
            </article>
        </section>
        <uc1:PainelAdminUC ID="PainelAdminUC1" runat="server" />
    </div>
</asp:Content>

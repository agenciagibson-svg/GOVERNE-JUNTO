<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="ComplementarCadastro.aspx.cs" Inherits="ComplementarCadastro" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <link rel="stylesheet" href="Css/jquery.fileupload-ui.css" />
    <link rel="stylesheet" href="Css/jquery.Jcrop.css">
    <script src="Scripts/jquery.Jcrop.js" type="text/javascript"></script>
    <script src="Scripts/jquery.color.js" type="text/javascript"></script>
    <script src="Scripts/jquery.maskedinput-1.1.4.pack.js" type="text/javascript"></script>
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
    <script src='Scripts/ComplementarCadastro.js?v=<asp:literal runat="server" ID="ltrComplementarCadastroJs" />'
        type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <ul class="breadcrumb">
                    <li><a id="A1" runat="server" href="~/Default.aspx">Página Inicial</a></li>
                    <li><strong>Como Funciona</strong></li>
                </ul>
                <header>
                    <h1>
                        Dados do Perfil</h1>
                </header>
                <p>
                    Complete seus dados de cadastro para nos ajudar a direcionar melhor a sua solicitação
                    junto ao orgão responsável.</p>
                <fieldset class="simpleForm create criarSolicitacao">
                    <ul class="fullsize">
                        <li class="multiLines"><span class="block letters2">
                            <label>
                                Nome Completo(*):</label>
                            <input id="txtNome" class="txtField" type="text" maxlength="200" runat="server" />
                        </span><span class="block letters2">
                            <label>
                                Imagem/Foto:</label>
                            <img class="fotoUsuario" src="images/img-solicitante.png" id="imgFotoUsuario" runat="server" />
                            <a id="lnkRemoverFoto" runat="server" style="position: absolute; margin: 124px 0 0 150px;"
                                href="javascript:void(0);" onclick="deletaFotoUsuario();">
                                <img style="display: inline; margin: -2px 6px 0 0; float: left;" src="Images/btnRemoverImagemComplemento.png" />Excluir
                                imagem/foto </a></span></li>
                        <li id="liDtNascimento" runat="server" class="multiLines"><span class="block letters2">
                            <label>
                                Nascimento(*):</label>
                            <input id="txtNascimento" class="txtField" type="text" maxlength="10" runat="server" />
                        </span></li>
                        <li id="lilBlocoEmail" runat="server" class="multiLines"><span class="block letters2">
                            <label>
                                E-mail(*):</label>
                            <input id="txtEmail" class="txtField" type="text" maxlength="200" runat="server" />
                        </span></li>
                        <li class="multiLines halfMidle" style="display: none"><span class="block letters2">
                            <label>
                                RG:</label>
                            <input id="txtRG" class="txtField" type="text" maxlength="10" runat="server" />
                        </span><span class="block letters2">
                            <label>
                                CPF:</label>
                            <input id="txtCpf" class="txtField halfField" type="text" maxlength="14" onkeyup="FormataCpf(this)"
                                runat="server" />
                            <span class="validate" id="validacaoCPF">CPF Válido</span> </span>
                            <label>
                                Apelido:</label>
                            <input id="txtApelido" class="txtField" type="text" maxlength="50" runat="server" />
                        </li>
                        <li class="multiLines"><span class="block letters2">
                            <label>
                                Telefone:</label>
                            <input id="txtTelefone" class="txtField" type="text" maxlength="14" runat="server" />
                        </span></li>
                        <li id="htmlLiSexo" runat="server">
                            <label>
                                Sexo (*):</label>
                            <label style="display: inline;">
                                <input type="radio" name="sexo" id="radMasc" runat="server" /><span style="position: relative;
                                    top: 3px;">Masculino</span></label>
                            <label style="display: inline;">
                                <input type="radio" name="sexo" id="radFem" runat="server" /><span style="position: relative;
                                    top: 3px;">Feminino</span></label>
                        </li>
                        <li id="liBlocoUploadFoto" runat="server">
                            <h3>
                                Deseja inserir uma foto?</h3>
                            <p>
                                Permitido somente arquivos nos formatos tradicionais de imagens<br />
                                como .jpg, .png, .gif.
                            </p>
                            <span class="block" id="lblUploadFoto"></span></li>
                    </ul>
                    <ul class="downloads upload images" id="tbImagens">
                    </ul>
                    <div id="divImgToCrop" class="semTransition" style="display: none;">
                        <div class="semTransition" style="float: left;">
                            <img class="semTransition" id="imgToCrop" height="250" />
                        </div>
                        <div class="semTransition" style="width: 50px; height: 50px; overflow: hidden; float: left;
                            margin-left: 20px;">
                            <img class="semTransition" id="imgToCropMiniatura" />
                        </div>
                        <div class="clear" style="clear: both;">
                        </div>
                    </div>
                    <div id="divDadosSolicitante" runat="server" class='headerFields fullsize'>
                        <h2>
                            Dados do endereço do solicitante:</h2>
                        <p>
                            Aqui você vai informar os seus dados de contato.</p>
                    </div>
                    <ul class="fullsize" id="ulDadosSolicitante" runat="server">
                        <li class="halfMiddleClear">
                            <label>
                                CEP:</label>
                            <input id="txtCep" class="txtField" type="text" maxlength="9" runat="server" />
                            <button class="orange" id="btBuscarEndereco">
                                Verificar</button>
                        </li>
                        <li class="multiLines"><span class="block letters3">
                            <label>
                                Estado(*):</label>
                            <select class="txtField" id="estado" runat="server">
                                <option value="">Selecione seu Estado:</option>
                            </select>
                        </span><span class="block letters3">
                            <label>
                                Cidade(*):</label>
                            <select class="txtField" id="cidade" runat="server">
                                <option selected="">Selecione sua Cidade:</option>
                            </select>
                        </span><span class="block letters3">
                            <label>
                                Bairro(*):</label>
                            <select class="txtField" id="bairro" runat="server">
                                <option selected="">Selecione seu Bairro:</option>
                            </select>
                        </span></li>
                        <li class="multiLines"><span class="block letters2">
                            <label>
                                Endereço:</label>
                            <input id="txtEndereco" class="txtField" type="text" maxlength="200" runat="server" />
                        </span><span class="block letters2">
                            <label>
                                Número:</label>
                            <input id="txtNumero" class="txtField" type="text" maxlength="20" runat="server" />
                        </span></li>
                        <li class="halfMidle">
                            <label>
                                Complemento:</label>
                            <input id="txtComplemento" class="txtField" type="text" maxlength="50" runat="server" />
                        </li>
                    </ul>
                    <input id="txtSenha" value="" type="hidden" />
                    <input id="txtConfirmaSenha" value="" type="hidden" />
                    <button id="btnSalvar" class="orange no-margin-left">
                        Salvar</button>
                </fieldset>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

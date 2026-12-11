<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="EnviarSMS.aspx.cs"
    Inherits="EnviarSMS" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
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
    <style type="text/css">
        #wizard {
            overflow: hidden;
            padding: 0;
            position: relative;
            width: 100%;
        }

            #wizard .wizard-underlay {
                position: relative;
                width: 2000px;
            }

            #wizard .internal-wizard {
                display: block;
                float: left;
                margin: 0;
            }

        #tblMaster tr td {
            background-color: #e3e3e6;
        }
    </style>
    <script type="text/javascript" src="Scripts/EnviarSMS.js"></script>
    <script type="text/javascript" src="Scripts/jquery.maskedinput-1.1.4.pack.js"></script>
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
                    <h1 id="elemRepos">Disparo de SMS
                    </h1>
                </div>
                <p>
                    Este espaço é onde você pode enviar seus SMS's.
                </p>
                <div id="wizard" class="semTransition">
                    <div class="wizard-underlay">
                        <div class="internal-wizard active-step" data-passo="1">
                            <h2>
                                <span>1</span>Números de arquivo</h2>
                            <div class="conteudo-wizard">
                                O arquivo a ser enviado deve estar no formato <a href="http://pt.wikipedia.org/wiki/Comma-separated_values">CSV</a> com a seguinte formatação:<br />
                                Número de telefone contendo apenas ddd e o número, Nome do destinatário<br />
                                Exemplo:<br /><br />
                                <ul>
                                    <li style="list-style:none;">3491915523,Fulano de tal</li>
                                    <li style="list-style:none;">16990102910,Cicrano de tal</li>
                                    <li style="list-style:none;">11992019201,Beltrano de tal</li>
                                    <li style="list-style:none;">6192929292,Maria Lúcia</li>
                                </ul>
                                <br /><br />
                                <fieldset class="simpleForm create criarSolicitacao">
                                    <ul>
                                        <li><span class="block" id="lblUploadArquivo"></span></li>
                                    </ul>
                                    <select class="txtField" id="telefonesInput" runat="server" size="10">
                                    </select>
                                    <button type="button" class="btOrange" id="btnRemoverPasso1">
                                        Remover</button>
                                </fieldset>
                            </div>
                            <div class="wizard-control">
                                <img alt="" class="internal-wizard-button" src="Images/SetaAnteriorDesativado.png" />
                                <img alt="" class="internal-wizard-button right" data-tipo="avancar" src="Images/SetaProximo.png" />
                            </div>
                        </div>
                        <div class="internal-wizard" data-passo="2">
                            <h2>
                                <span>2</span>Números de banco</h2>
                            <div class="conteudo-wizard">
                                <fieldset class="simpleForm create criarSolicitacao">
                                    <ul>
                                        <li>
                                            <asp:DropDownList ID="ddlGruposEleitor" runat="server" DataTextField="DsNome" DataValueField="IdGrupoEleitor"
                                                CssClass="txtField" />
                                        </li>
                                        <li>
                                            <table id="tblMaster">
                                                <tr>
                                                    <td>
                                                        <select id="passo2Input" multiple="multiple" size="10">
                                                        </select>
                                                    </td>
                                                    <td>
                                                        <button id="btnPasso2AddAll" type="button" class="btOrange">
                                                            &gt;&gt;</button>
                                                        <button id="btnPasso2Add" type="button" class="btOrange">
                                                            &gt;</button>
                                                        <button id="btnPasso2Remove" type="button" class="btOrange">
                                                            &lt;</button>
                                                        <button id="btnPasso2RemoveAll" type="button" class="btOrange">
                                                            &lt;&lt;</button>
                                                    </td>
                                                    <td>
                                                        <select id="passo2Output" multiple="multiple" size="10">
                                                        </select>
                                                    </td>
                                                </tr>
                                            </table>
                                        </li>
                                    </ul>
                                </fieldset>
                            </div>
                            <div class="wizard-control">
                                <img alt="" class="internal-wizard-button" data-tipo="voltar" src="Images/SetaAnterior.png" />
                                <img alt="" class="internal-wizard-button right" data-tipo="avancar" src="Images/SetaProximo.png" />
                            </div>
                        </div>
                        <div class="internal-wizard" data-passo="3">
                            <h2>
                                <span>3</span>Números manual</h2>
                            <div class="conteudo-wizard">
                            </div>
                            <div class="conteudo-wizard">
                                <fieldset class="simpleForm create criarSolicitacao">
                                    <ul>
                                        <li class="multiLines">
                                            <span class="block letters3">
                                                <label>Nome:</label>
                                                <input data-nexttab="txtTelefone" class="txtField" type="text" id="txtNome" name="txtNome" />
                                            </span>
                                            <span class="block letters3">
                                                <label>Telefone:</label>
                                                <input data-nexttab="txtTelefone" class="txtField" type="text" id="txtTelefone" name="txtTelefone" />
                                            </span>
                                            <span class="block letters3">
                                                <label>&nbsp;</label>
                                                <button data-nexttab="txtNome" type="button" class="button orange" id="btnAdicionar">Adicionar</button>
                                            </span>
                                        </li>
                                    </ul>
                                    <select name="ddlPasso3Input" id="ddlPasso3Input" multiple="multiple" size="10" class="txtField"></select>
                                    <button type="button" id="btnPasso3Remover">Remover</button>
                                </fieldset>
                            </div>
                            <div class="wizard-control">
                                <img alt="" class="internal-wizard-button" data-tipo="voltar" src="Images/SetaAnterior.png" />
                                <img alt="" class="internal-wizard-button right" data-tipo="avancar" src="Images/SetaProximo.png" />
                            </div>
                        </div>
                        <div class="internal-wizard" data-passo="4">
                            <h2>
                                <span>4</span>Enviar</h2>
                            <p>Preencha o campo abaixo com a mensagem a ser enviada.</p>
                            <p>A mensagem pode conter no máximo 160 caracteres.</p>
                            <p>Utilize a TAG {NOME} para trocar pelo nome do destinatário (caso haja).</p>
                            <div class="conteudo-wizard">
                                <fieldset class="simpleForm create criarSolicitacao">
                                    <ul>
                                        <li>
                                            <span>
                                                <label>Mensagem</label>
                                                <textarea rows="6" cols="60" class="txtField" id="txtMensagem"></textarea>
                                            </span>
                                        </li>
                                    </ul>
                                </fieldset>
                            </div>
                            <div class="wizard-control final">
                                <img alt="" class="internal-wizard-button" data-tipo="voltar" src="Images/SetaAnterior.png" />
                                <button type="button" class="confirmar-cadastro" id="btnEnviar">
                                    Disparar SMS's</button>
                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

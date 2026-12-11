<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CadastrarSolicitacaoMobile.aspx.cs"
    Inherits="CadastrarSolicitacaoMobile" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html>
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="initial-scale=1.0, user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <meta name="apple-mobile-web-app-status-bar-style" content="black" />
    <title></title>
    <script type="text/javascript" src="../Scripts/jquery-1.7.2.min.js"></script>
    <script type="text/javascript" src="../Scripts/jquery.flexslider-min.js"></script>
    <script type="text/javascript" src="../Scripts/Utilitario.js?v=1" />
    <script type="text/javascript" src="../Scripts/main.js?v=1"></script>
    <script type="text/javascript" src="../Scripts/Json2.js"></script>
    <script type="text/javascript" src="../Scripts/jquery.simplemodal.1.4.4.min.js"></script>
    <script type="text/javascript" src="../Scripts/jquery.alerts.js"></script>
    <script type="text/javascript" src="../Scripts/jquery-ui-1.10.1.custom.js"></script>
    <script type="text/javascript" src="Scripts/Login.js"></script>
    <script type="text/javascript" src="Scripts/jquery.mobile-1.2.1.min.js"></script>
    <link rel="Stylesheet" href="../Css/jquery.alerts.css" />
    <link rel="Stylesheet" href="../Css/jquery-ui-1.10.1.custom.css" />
    <link rel="stylesheet" href="Scripts/jquery.mobile-1.2.1.min.css" />
    <!-- User-generated css -->
    <style>
        
    </style>
    <!-- User-generated js -->
    <script>
        try {

            $(function () {

            });

        } catch (error) {
            console.error("Your javascript has an error: " + error);
        }
    </script>
</head>
<body>
    <!-- Home -->
    <div data-role="page" id="page1">
        <div data-theme="e" data-role="header">
            <h3>
                Cadastrar
            </h3>
        </div>
        <div data-role="content">
            <div style="text-align: center">
                <img style="width: 288px; height: 100px" src="http://http://governe.precisatecnologia.net.br/images/logo_governe.jpg" />
            </div>
            <div data-role="fieldcontain">
                <label for="ddlSegmento">
                    Segmento(*):</label>
                <select id="ddlSegmento" runat="server">
                </select>
            </div>
            <div data-role="fieldcontain">
                <label>
                    Tipo(*):</label>
                <select id="ddlTipoSolicitacao">
                </select>
            </div>
            <div data-role="fieldcontain">
                <label>
                    Título da Solicitação(*):</label>
                <input type="text" id="txtTituloSolicitacao" />
            </div>
            <div data-role="fieldcontain">
                <label>
                    Descrição da Solicitação(*):</label>
                <textarea cols="" id="txtDescricao"></textarea>
            </div>
            <div data-role="collapsible-set" data-theme="e" data-content-theme="d">
                <div data-role="collapsible">
                    <h3>
                        Informar Endereco
                    </h3>
                    <div data-role="fieldcontain">
                        <div data-role="fieldcontain">
                            <label>
                                CEP para localização:</label>
                            <input type="text" id="txtCep" />
                            <button id="btVerificarCep">
                                Verificar</button>
                        </div>
                    </div>
                    <div data-role="fieldcontain">
                        <label>
                            Estado(*):</label>
                        <select id="ddlEstado">
                        </select>
                        </asp:DropDownList>
                    </div>
                </div>
            </div>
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
            <a data-role="button" id="btCadastrar" data-theme="e">Cadastrar</a>
        </div>
    </div>
</body>
</html>

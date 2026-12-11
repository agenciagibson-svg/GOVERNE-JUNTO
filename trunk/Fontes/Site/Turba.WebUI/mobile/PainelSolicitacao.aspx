<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PainelSolicitacao.aspx.cs"
    Inherits="PainelSolicitacaoMobile" %>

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
                Painel Solicitação
            </h3>
        </div>
        <div style="text-align: center">
            <img style="width: 288px; height: 100px" src="http://http://governe.precisatecnologia.net.br/images/logo_governe.jpg" />
        </div>
        <div data-role="content">
            <ul data-role="listview" data-divider-theme="e" data-inset="true">
                <li data-role="list-divider" role="heading">Divider </li>
                <li data-theme="c"><a href="#page1" data-transition="slide">Solicitacao 1 </a></li>
                <li data-theme="d"><a href="#page1" data-transition="slide">Solicitacao 2 </a></li>
                <li data-theme="c"><a href="#page1" data-transition="slide">Solicitacao 3 </a></li>
                <li data-theme="d"><a href="#page1" data-transition="slide">Solicitacao 4 </a></li>
                <li data-theme="c"><a href="#page1" data-transition="slide">Solicitacao 5 </a></li>
            </ul>
            <a data-role="button" data-theme="e" href="CadastrarSolicitacaoMobile.aspx">Cadastrar
                Solicitação</a>
        </div>
    </div>
</body>
</html>

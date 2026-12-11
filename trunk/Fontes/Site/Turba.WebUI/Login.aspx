<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.master" CodeFile="Login.aspx.cs"
    Inherits="Login" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeaderContent">
<script type="text/javascript">
    $(document).ready(function () {
        $("#btnLogarInterno").bind('click', function (event) {
            if ($("#txtEmailLoginInterno").val() == "") {
                Turba.alerta("Por favor, informe o seu e-mail.");
                $("#txtEmailLoginInterno").focus();
            }
            else if (!ValidarEmail($("#txtEmailLoginInterno").val())) {
                Turba.alerta("O e-mail informado está incorreto. Por favor, verifique.");
                $("#txtEmailLoginInterno").focus();
            }
            else if ($("#txtSenhaLoginInterno").val() == "") {
                Turba.alerta("Por favor, informe a sua senha.");
                $("#txtSenhaLoginInterno").focus();
            }
            else {
                ExecutaFuncao("ApiLoginWS.asmx" + "/Logar", { "email": $("#txtEmailLoginInterno").val(), "senha": $("#txtSenhaLoginInterno").val() }, function (retorno) {
                    if (retorno == 1) {
                        Turba.alerta("E-mail ou senha incorreto.");
                        $("#txtEmailLoginInterno").focus();
                    }
                    else if (retorno == 5) {
                        Turba.alerta("Seu e-mail ainda não foi verificado.");
                        location.href = "../ConfirmarEmail.aspx?email=" + $("#txtEmailLoginInterno").val();
                    }
                    else if (retorno != 0)
                        Turba.alerta("Ocorreu um erro. Por favor, tente novamente mais tarde.");
                    else
                        location.href = "Default.aspx";
                });
            }

            event.preventDefault();
            return false;
        });
    });
</script>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <div class="contentHeader wrapContent">
        <section class="content">
            <article>
                <header>
                    <h1>
                        Login</h1>
                </header>
                <p>
                    Para poder acessar aos recursos do OSUberlandia, faça o login ou realize seu cadastro.</p>
                <fieldset class="simpleForm">
                    <div class="boxRanking greyBox other">
                        <h2>
                            Outras formas de acesso:</h2>
                        <p>
                            Caso você tenha cadastro em algum dos serviços abaixo, utilize-os para acesso ao
                            sistema.</p>
                        <ul class="openSocial">
                            <li class="gplus"><a href="javascript:;">Google</a></li>
                            <li class="facebook"><a href="javascript:;">Facebook</a></li>
                        </ul>
                    </div>
                    <ul>
                        <li>
                            <label>
                                E-mail(*):</label>
                            <input id="txtEmailLoginInterno" runat="server" class="txtField" type="text" maxlength="200" />
                        </li>
                        <li>
                            <label>
                                Senha:</label>
                            <input id="txtSenhaLoginInterno" runat="server" class="txtField" type="password" maxlength="12" />
                        </li>
                    </ul>
                    <a href="RecuperarSenha.aspx">Esqueceu sua senha?</a>&nbsp;|&nbsp;<a href="ReenviarEmail.aspx">Reenviar e-mail de confirmação</a>
                    
                    <br /><br /><button class="orange" id="btnLogarInterno">
                        Entrar</button>
                </fieldset>
            </article>
        </section>
    </div>
</asp:Content>

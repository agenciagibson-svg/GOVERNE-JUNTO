<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReenviarEmail.aspx.cs" Inherits="ReenviarEmail"
    MasterPageFile="~/Site.master" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeaderContent">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#btnReenviar").bind('click', function (evento) {
                evento.preventDefault();
                var emailVal = $("#txtEmail").val();
                if (emailVal.length == 0) {
                    $("#txtEmail").focus();
                    Turba.alerta("Por favor, preencha o campo E-mail.");
                    return false;
                }

                if (emailVal.length > 0 && !ValidarEmail(emailVal)) {
                    $("#txtEmail").focus();
                    Turba.alerta("E-mail fornecido não é válido, preencha o campo corretamente.");
                    return false;
                }

                var obj = { 'email': emailVal };
                ExecutaFuncao(PegarEnderecoPagina() + "/ReenviarEmailConfirmacao", obj, function (retorno) {
                    if (retorno == "") {
                        Turba.alerta("E-mail de confirmação de conta reenviado com sucesso!");
                        location.href = "ConfirmarEmail.aspx?email=" + emailVal;
                    } else {
                        Turba.alerta(retorno);
                    }
                });
            });
        });
    </script>
</asp:Content>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content">
            <article>
                <header>
                    <h1>
                        Reenviar E-mail de Confirmação</h1>
                </header>
                <p>
                    Por favor, informe seu e-mail para reenviarmos seu e-mail de confirmação.</p>
                <fieldset class="simpleForm">
                    <ul>
                        <li>
                            <label>
                                E-mail (*):</label>
                            <input id="txtEmail" runat="server" class="txtField" type="text" maxlength="200" />
                        </li>
                    </ul>
                    <button class="orange" id="btnReenviar">
                        Reenviar E-mail</button>
                </fieldset>
            </article>
        </section>
    </div>
</asp:Content>

<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BoxLoginUC.ascx.cs" Inherits="Includes_BoxLoginUC" %>
<div class="login" id="divLogin" runat="server">
    <p class="button mobileIcon">
        <a href="Login.aspx" id="lnkBlocoEntrar">Entrar <span>/</span> Cadastrar</a></p>
    <fieldset>
        <span class="arrow"></span>
        <label for="user">
            E-mail:</label>
        <input class="txtField" id="txtEmailLogin" type="text" />
        <label for="password">
            Senha:</label>
        <input class="txtField" id="txtSenhaLogin" type="password" />
        <button class="sign orange" id="btnLogar">
            Entrar</button>
        <div class="join">
            <h3>
                Entrar com Sua Conta</h3>
            <ul>
                <li class="gmail"><a href="javascript:;">Google</a></li>
                <li class="facebook"><a href="javascript:;">Facebook</a></li>
            </ul>
        </div>
        <p class="forgot">
            <a href="RecuperarSenha.aspx" class="bt-esqueceu">Esqueceu sua Senha?</a>
            <a href="ReenviarEmail.aspx" class="bt-esqueceu bt-reenviar">Reenviar e-mail Confirmação</a></p>
        <p class="create orange">
            <a href="Cadastrar.aspx">Crie Sua Conta</a></p>
    </fieldset>
</div>
<div class="logado" id="divLogado" runat="server" visible="false">
    <span style="font-weight: normal; color: #FFD8BF">Você está conectado como:</span> <asp:Literal ID="ltrLoginUsuario" runat="server"></asp:Literal> <span>&nbsp;</span>
    <a style="position: relative;" href="~/ListarAtividadesPendentes.aspx" id="lnkNotificacoes" runat="server">Notificações<span class="notification_bubble"><asp:Literal ID="ltrQtdNotificacoes" runat="server" /></span></a>
    <asp:HyperLink runat="server" ID="lnkPainel" NavigateUrl="~/PainelUsuario.aspx" CssClass="painel">Painel Usuário</asp:HyperLink> <span id="spanPainelUsuario" runat="server">|</span>
    <asp:HyperLink runat="server" ID="lnkPainelPrefeitura" NavigateUrl="~/PainelPrefeitura.aspx" CssClass="painel">Painel Prefeitura</asp:HyperLink> <span id="spanPainelPrefeitura" runat="server">|</span>
    <a runat="server" id="lnkPainelAdmin" href="~/PainelAdmin.aspx" class="painel">Painel Admin</a> <span id="spanPainelAdmin" runat="server">|</span>
    <a id="A1" runat="server" href="~/Sair.aspx" class="sair">Sair</a>
</div>

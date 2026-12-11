<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="AlterarSenha.aspx.cs" Inherits="AlterarSenha" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:content id="Content1" contentplaceholderid="HeaderContent" runat="Server">

    <script src="Scripts/AlterarSenha.js?v=<asp:literal runat="server" ID="ltrAlterarSenhaJs" />" type="text/javascript"></script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <ul class="breadcrumb">
                    <li><a id="A1" runat="server" href="~/Default.aspx">Página Inicial</a></li>
                    <li><strong>Alterar Senha</strong></li>
                </ul>
                <header>
                    <h1>
                        Alterar Senha</h1>
                </header>
                <p>
                   Para garantir a segurança dos seus dados, altere sua senha com regularidade. A senha criada deve possuir no mínimo 6 caracteres. Uma senha segura é constituída de uma combinação de palavras e números.</p>
                <fieldset class="simpleForm create criarSolicitacao">
                    <ul class="fullsize">
                        <li class="halfMiddleClear>
                            <span class="block letters2 spanSenha">
                                <label>Senha atual</label>
                                <input id="txtSenha" class="txtField pwdField" type="password" style="width:20%;" />
                            </span>
                        </li>
                        <li class="halfMiddleClear">
                            <span class="block letters2 spanSenha">
                                <label>Nova senha (6 até 12 caracteres):</label>
                                <input id="txtNovaSenha" class="txtField pwdField" type="password" />
                            </span>
                            <span class="block letters2 spanSenha">
                                <label>Repita sua nova senha:</label>
                                <input id="txtConfirmaSenha" class="txtField pwdField" type="password" />
                            </span>
                        </li>
                    </ul>
                    
                    <button id="btnSalvar" class="orange no-margin-left">Salvar</button>
                </fieldset>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:content>

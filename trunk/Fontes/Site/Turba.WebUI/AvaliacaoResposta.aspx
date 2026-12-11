<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="AvaliacaoResposta.aspx.cs"
    Inherits="AvaliacaoResposta" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <ul class="breadcrumb">
                    <li><a id="A1" runat="server" href="~/Default.aspx">Página Inicial</a></li>
                    <li><strong></strong></li>
                </ul>
                <header>
                    <h1>
                        Avaliar resposta da prefeitura</h1>
                </header>
                <p>
                    Olá <asp:Literal ID="ltrNomeUsuarioLogado" runat="server"></asp:Literal>, por favor avalie a resposta da prefeitura.</p>
                <fieldset class="simpleForm create criarSolicitacao">
                    <ul class="fullsize">
                        <li class="halfMiddleClear"><span class="block letters2 spanSenha">
                            <label>
                                Nota da Resposta da Prefeitura <span id="spanNotaSelecionada">0</span> (arraste para alterar)</label>
                            <div style="margin-left:10px;" id="slider"></div>
                        </span></li>
                        <li class="">
                            <label>Comentário da Nota</label>
                            <textarea id="txtComentario" class="txtField"></textarea>
                        </li>
                    </ul>
                    <button id="btnSalvar" class="orange no-margin-left">
                        Salvar</button>
                </fieldset>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

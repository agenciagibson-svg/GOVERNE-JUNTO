<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="PainelAdmin.aspx.cs" Inherits="PainelUsuario" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <ul class="breadcrumb">
                    <li><a runat="server" href="~/Default.aspx">Página Inicial</a> > </li>
                    <li><strong>Como Funciona</strong></li>
                </ul>
                <header>
                    <h1>
                        Painel Administrativo</h1>
                </header>
                <table>
                    <tr>
                        <td colspan="2">
                            <div style="text-align: center;">
                                Resumo básico de administração
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Solicitações a serem moderadas:
                        </td>
                        <td>
                            <asp:Literal ID="ltrSolicitacoesNaoAprovadas" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>Quantidade de Usuários:</td>
                        <td><asp:Literal ID="ltrQuantidadeUsuarios" runat="server" /></td>
                    </tr>
                    <tr>
                        <td>Quantidade de Usuários de Prefeitura:</td>
                        <td><asp:Literal ID="ltrQuantidadeUsuariosPrefeitura" runat="server" /></td>
                    </tr>
                    <tr>
                        <td>Quantidade de Prefeituras cadastradas:</td>
                        <td><asp:Literal ID="ltrQuantidadePrefeituras" runat="server" /></td>
                    </tr>
                </table>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

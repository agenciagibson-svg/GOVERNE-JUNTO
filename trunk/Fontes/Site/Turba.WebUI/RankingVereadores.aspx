<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="RankingVereadores.aspx.cs"
    Inherits="RankingVereadores" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeaderContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <div class="contentHeader wrapContent">
        <section class="content">
            <article>
                <uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" />
                <header>
                    <h1>
                        Ranking Vereadores</h1>
                </header>
                <p>
                    Página listando os vereadores mais ativos</p>
                <asp:Repeater ID="rptVereadores" runat="server" OnItemDataBound="rptVereadores_ItemDataBound">
                    <HeaderTemplate>
                        <ul>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <li>
                            <asp:HyperLink ID="lnkPerfilVereador" runat="server">
                                <asp:Image ID="imgFotoVereador" runat="server" Width="50" Height="50" /><br />
                                <div>
                                    <asp:Literal ID="ltrNomeVereador" runat="server" /><br />
                                    Solicitado em <asp:Literal ID="ltrSolicitacoesApoio" runat="server" /> solicitações.<br />
                                    Apoiei <asp:Literal ID="ltrSolicitacoesApoiadas" runat="server" /> solicitações.<br />
                                    Não apoiei <asp:Literal ID="ltrSolicitacoesNaoApoiadas" runat="server" /> solicitações<br />
                                    <!--Falta(m) apoiar <asp:Literal ID="ltrSolicitacoesPendente" runat="server" /> solicitações-->
                                </div>
                            </asp:HyperLink>
                        </li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul></FooterTemplate>
                </asp:Repeater>
            </article>
        </section>
    </div>
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="PerfilUsuario.aspx.cs" Inherits="PerfilUsuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script src="Scripts/PerfilUsuario.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content">
        	<div class="perfilUsuario">
                <img id="imgFotoUsuario" runat="server" src="Images/sample/ft-usuario.jpg" class="alingleft" width="55" height="55" />
                <h1 id="lblNomeUsuario" runat="server">Andressa Costa</h1>
                <h5 class="segmento_tipo" id="lblCidadeBairro" runat="server">Uberlândia > Martins</h5>
                <asp:Repeater ID="rptMinhasAreasInteresse" runat="server">
                    <HeaderTemplate>
                        <strong class="titDefault">Minhas áreas de interesse:</strong>
                        <ul>
                    </HeaderTemplate>
                    <ItemTemplate>
                         <li><a><%# Eval("name")%></a></li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul>
                    </FooterTemplate>
               </asp:Repeater>
               <strong runat="server" id="strongAreaInteresse">Usuário não tem nenhum grupo de interesse cadastrado.</strong>
            </div>
        </section>
    </div>
    <div class="perfilSolicitacoes">
        <h2 id="lblMinhasSolicitacoes" runat="server">
            Minhas solicitações (3)</h2>
        <ul id="ulSolicitacao">
        </ul>
    </div>
</asp:Content>

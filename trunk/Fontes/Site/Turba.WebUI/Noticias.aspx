<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="Noticias.aspx.cs" Inherits="Noticias" %>
<%@ Register src="Includes/BarraPaginacaoUC.ascx" tagname="BarraPaginacaoUC" tagprefix="uc1" %>
<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
<script language="javascript" type="text/javascript">
    $(function () {
        $("#btnBuscar").bind("click", function (event) {
            window.location = "<%= Request.Url.Segments.Last() %>?nome=" + $("#txtNome").val();
            event.preventDefault();
            return false;
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content">
			<article>
				<% //<uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" /> %>
				<header>
					<h1 class="titulo_setor">Conhecimentos</h1>
				</header>
            <div id="resultadoBusca">
            Foram encontrados <strong><asp:Literal runat="server" ID="ltrQtdRegistros"></asp:Literal></strong> resultados<asp:Literal runat="server" ID="ltrTextoBusca"></asp:Literal>
            </div>

				<div class="orderTable subscribe">
					<fieldset class="simpleForm">
						<input type="text" class="txtField" id="txtNome" />
						<button class="orange" id="btnBuscar">Buscar</button>
					</fieldset>
				</div>
            <asp:Repeater ID="rptGrid" runat="server">
                    <HeaderTemplate>
                        <uc1:BarraPaginacaoUC ID="BarraPaginacaoUC" runat="server" />
                    </HeaderTemplate>
                    <ItemTemplate>
					    <div class="loop_conteudos">
                <div class="img_loop">
                    <a href="DetalheNoticia.aspx?id=<%# Eval("IdNoticia")%>"
                        title="<%# Eval("DsTituloNoticia")%>">
                        <img src="<%# Eval("DsPathImagem")%>" alt="<%# Eval("DsTituloNoticia")%>">
                    </a>
                </div>
                <h1>
                    <a href="DetalheNoticia.aspx?id=<%# Eval("IdNoticia")%>"
                        title="<%# Eval("DsTituloNoticia")%>">
                        <span><%# string.Format("{0:dd/MM/yyyy}", Eval("DtNoticia"))%> </span>
                        <br>
                        <%# Eval("DsTituloNoticia")%>
                    </a>
                </h1>
                <p>
                    <a href="DetalheNoticia.aspx?id=<%# Eval("IdNoticia")%>"
                        title="<%# Eval("DsTituloNoticia")%>">
                        <%# Eval("DsRelease")%> </a>
                </p>
            </div>
                    </ItemTemplate>
                    <FooterTemplate>
                        <uc1:BarraPaginacaoUC ID="BarraPaginacaoUC1" runat="server" />
                    </FooterTemplate>
                </asp:Repeater>
        </article>
		</section>
    </div>
</asp:Content>

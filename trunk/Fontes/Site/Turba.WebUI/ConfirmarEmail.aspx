<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ConfirmarEmail.aspx.cs" Inherits="ConfirmarEmail" MasterPageFile="~/Site.master" %>
<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeaderContent">
    <script src="Scripts/ConfirmarEmail.js?v=<asp:literal runat="server" ID="ltrConfirmarEmailJs" />" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content">
			<article>
				<% //<uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" /> %>
				<header>
					<h1>Confirmar E-mail</h1>
				</header>

				<p>Por favor, informe seu e-mail e o código de confirmação enviado.</p>

				<fieldset class="simpleForm">					
					<ul>
						<li>
							<label>E-mail (*):</label>
							<input id="txtEmail" runat="server" class="txtField" type="text" maxlength="200" />
						</li>
						<li>
							<label>Código (*):</label>
							<input id="txtCodigo" runat="server" class="txtField" type="text" maxlength="50" />
						</li>
                    </ul>
					<button class="orange" id="btnConfirmar">Confirmar</button>
					<p class='reenviar-email'><strong>Caso não tenha recebido o e-mail de confirmação, <a href="ReenviarEmail.aspx" id="">clique aqui para Reenviar E-mail</a></strong></p>
                </fieldset>

			</article>
		</section>
    </div>
</asp:Content>

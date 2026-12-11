<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RecuperarSenha.aspx.cs" Inherits="RecuperarSenha" MasterPageFile="~/Site.master" %>
<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeaderContent">
    <script src="Scripts/RecuperarSenha.js?v=<asp:literal runat="server" ID="ltrRecuperarSenhaJs" />" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content">
			<article>
				<header>
					<h1>Recuperar Senha</h1>
				</header>

				<p>Por favor, informe seu e-mail.</p>

				<fieldset class="simpleForm">					
					<ul>
						<li>
							<label>E-mail (*):</label>
							<input id="txtEmail" runat="server" class="txtField" type="text" maxlength="200" />
						</li>
                    </ul>
					<button class="orange" id="btnConfirmar">Confirmar</button>
                </fieldset>

			</article>
		</section>
    </div>
</asp:Content>

<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Contato.aspx.cs"
    Inherits="Contato" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeaderContent">
    <script src="Scripts/jquery.maskedinput-1.1.4.pack.js" type="text/javascript"></script>
    <script src="Scripts/Contato.js?v=<asp:literal runat="server" ID="ltrContatoJs" />" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content">
            <article>
            <% //<uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" /> %>

				<header>
					<h1>Contato</h1>
				</header>

				<p>O OSUberlandia tem o diálogo como meio para se chegar a uma sociedade efetivamente democrática, e por isso seu contato é muito importante para nós. Fale conosco enviando aqui suas dúvidas, sugestões e elogios. Os campos marcados com (*) são obrigatórios.</p>

				<%--<div class="boxRanking greyBox other touch">						
					<h2>Contato</h2>
						
					<p class="phone">Ligue: <strong>(34) 3239-5000</strong></p>
                    
					<iframe frameborder="0" scrolling="no" marginheight="0" marginwidth="0" src="https://maps.google.com/maps?f=q&amp;source=s_q&amp;hl=en&amp;geocode=&amp;q=uberlandia&amp;aq=&amp;sll=37.0625,-95.677068&amp;sspn=40.409448,86.572266&amp;t=m&amp;ie=UTF8&amp;hq=&amp;hnear=Uberl%C3%A2ndia+-+Minas+Gerais,+Brazil&amp;ll=-18.911305,-48.262192&amp;spn=0.011814,0.021136&amp;z=14&amp;output=embed"></iframe>
					
					<p class="position"> <strong>Escritório:</strong> Avenida Rondon Pacheco, n° 1157 Bairro: Altamira Uberlândia-MG</p>

				</div>--%>

				<fieldset class="simpleForm touch">					
					<ul>
						<li>
							<label>Nome Completo(*):</label>
							<input id="txtNome" runat="server" class="txtField" type="text" maxlength="200"/>                            
						</li>

						<li>
							<label>E-mail(*):</label>
							<input id="txtEmail" runat="server" class="txtField" type="text" maxlength="200"/>
						</li>

						<li>
                            <span class="doubleLine">
							    <label>Assunto(*):</label>
							    <select id="assunto-select" class="txtField">
								    <option value="">Selecione um Assunto:</option>
                                    <option value="Dúvidas">Dúvidas</option>
                                    <option value="Sugestões">Sugestões</option>
                                    <option value="Comercial">Comercial</option>
                                    <option value="Financeiro">Financeiro</option>
                                    <option value="Suporte Técnico">Suporte Técnico</option>
							    </select>	
                             </span>
						</li>

						<li>
							<span class="doubleLine">
								<label>Estado(*):</label>
								<select id="state-select" class="txtField">
                                    <option value="">Selecione seu Estado</option>
								</select>	
							</span>
                        </li>

                        <li id="citySelect">
							<span class="doubleLine">
								<label>Cidade(*):</label>
								<select id="city-select" class="txtField">
								    <option value="">Selecione sua Cidade</option>
							    </select>	
							</span>
						</li>

						<li>
							<label>Telefone(*):</label>
							<input id="txtTelefone" class="txtField" type="text" />
						</li>

						<li>
							<label>Mensagem(*):</label>
							<textarea rows="2" cols="20" id="txtMensagem"class="txtField"></textarea>
						</li>
					</ul>
                    
					<button class="orange" id="btnCadastrar">Cadastrar</button>
                </fieldset>

			</article>
		</section>
    </div>
</asp:Content>

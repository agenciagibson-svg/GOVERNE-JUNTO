<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="AreaInteresse.aspx.cs" Inherits="AreaInteresse" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script src='Scripts/AreaInteresse.js?v=<asp:literal runat="server" ID="ltrAreaInteresseJs" />' type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
			<article>
				<% //<uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" /> %>

				<header>
					<h1>Áreas de Interesse</h1>
				</header>

				<p>O OSUberlandia te proporciona à busca de solicitações que mais lhe dizem respeito referentes ao bairro aonde você reside. Para isso, preencha os campos abaixo e informe-se sobre as melhorias que estão sendo requeridas.</p>

				<fieldset class="simpleForm create criarSolicitacao">					
					<ul>
						<li class="multiLines">
							<span class="block letters3">
								<label>Estado:</label>

								<select class="txtField" id="estado" runat="server">
									<option value="">Selecione o Estado:</option>
								</select>	
							</span>							

							<span class="block letters3">
								<label>Cidade:</label>

								<select class="txtField" id="cidade" runat="server">
									<option selected="" value="0">Selecione a Cidade:</option>
								</select>	
							</span>			

							<span class="block letters3">
								<label>Bairro:</label>

								<select class="txtField" id="bairro" runat="server">
									<option selected="" value="0">Selecione o Bairro:</option>
								</select>	
							</span>
                            </li>
                            	<li class="multiLines">
                             <span class="block letters3">
								<label>Segmento:</label>

								<select class="txtField" id="segmento" runat="server">
									<option selected="">Selecione o Segmento:</option>
								</select>	
							</span>

							<span class="block letters3">
								<label>Tipo de Solicitação:</label>

								<select class="txtField" id="tipoSolicitacao" runat="server">
									<option selected="" value="0">Selecione o Tipo de Solicitação:</option>
								</select>	
							</span>													
						</li>					

						<li class="rightButton"><button class="orange" id="btnInserir">Inserir</button></li>						
					</ul>
					

					<h4 id="lblMinhaAreaInteresse">Minhas Áreas de Interesse</h4>

					<ul class="downloads upload" id="areasInteresse" runat="server">					
					</ul>

					<ul style="display:none">
						<li class="checkBox"><input type="checkbox" runat="server" id="chkReceberEmail"> <label>Receber email quando tiver nova solicitação cadastrada em meus interesses.</label></li>

						<li class="multiLines">
							<span class="block letters3">
								<label>Periodicidade de email:</label>

								<select class="txtField" runat="server" id="periodicidade">
									<option value="D">Diariamente</option>
									<option value="S">Semanalmente</option>
                                    <option value="Q">Quinzenalmente</option>
								</select>	
							</span>													
						</li>
    					<button class="orange" id="btnCadastrar">Cadastrar</button>
                    </ul>
                </fieldset>
			</article>
		</section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

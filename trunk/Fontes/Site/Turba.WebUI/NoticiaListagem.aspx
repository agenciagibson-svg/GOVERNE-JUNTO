<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="NoticiaListagem.aspx.cs" Inherits="NoticiaListagem" %>
<%@ Register src="Includes/BarraPaginacaoUC.ascx" tagname="BarraPaginacaoUC" tagprefix="uc1" %>
<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" Runat="Server">
<script src="Scripts/Utilitario.js?v=<asp:literal runat="server" ID="ltrUtilitarioJs" />" type="text/javascript"></script>
<script src="Scripts/NoticiaListagem.js?v=<asp:literal runat="server" ID="ltrNoticiaListagemJs" />" type="text/javascript"></script>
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
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
			<article>
				<% //<uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" /> %>		

				<header>
					<h1>Cadastro de Noticias</h1>
				</header>

				<p>Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.</p>

				<p class="found">Foram encontrados <strong><asp:Literal runat="server" ID="ltrQtdRegistros"></asp:Literal></strong> resultados</p>

				<div class="orderTable subscribe">
					<p class="orange"><a href="NoticiaCadastro.aspx">Cadastrar</a></p>
				
					<fieldset class="simpleForm">
						<input type="text" class="txtField" id="txtNome" />
						<button class="orange" id="btnBuscar">Buscar</button>
					</fieldset>
				</div>	

                <asp:Repeater ID="rptGrid" runat="server">
                    <HeaderTemplate>
                        <uc1:BarraPaginacaoUC ID="BarraPaginacaoUC" runat="server" />
				        <table>	
					        <tr>
                                <th>Ações</th>
						        <th>Código</th>
						        <th>Título</th>
                                <th>Autor</th>
                                <th>Data</th>
					        </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
					    <tr>
                            <td><a href="NoticiaCadastro.aspx?id=<%# Eval("IdNoticia")%>"><img id="imgEditar" src="Images/bt_edit.png" class="hand" alt="Editar" title="Editar" /></a> <img id="<%# Eval("IdNoticia")%>" class="hand" src="Images/bg_closeColumn.gif" onclick="Excluir(this);" alt="Excluir" title="Excluir" /></td>
						    <td><%# Eval("IdNoticia")%></td>
						    <td><%# Eval("DsTituloNoticia")%></td>
                            <td><%# Eval("DsAutor")%></td>
                            <td><%# Eval("DtNoticia")%></td>
					    </tr>
                    </ItemTemplate>
                    <AlternatingItemTemplate>
					    <tr class="odd">
                            <td><a href="NoticiaCadastro.aspx?id=<%# Eval("IdNoticia")%>"><img id="imgEditar" src="Images/bt_edit.png" class="hand" alt="Editar" title="Editar" /></a> <img id="<%# Eval("IdNoticia")%>" class="hand" src="Images/bg_closeColumn.gif" onclick="Excluir(this);" alt="Excluir" title="Excluir" /></td>
						    <td><%# Eval("IdNoticia")%></td>
						    <td><%# Eval("DsTituloNoticia")%></td>
                            <td><%# Eval("DsAutor")%></td>
                            <td><%# Eval("DtNoticia")%></td>
					    </tr>
                    </AlternatingItemTemplate>
                    <FooterTemplate>
				        </table>
                        <uc1:BarraPaginacaoUC ID="BarraPaginacaoUC1" runat="server" />
                    </FooterTemplate>
                </asp:Repeater>

			</article>
		</section>
        <section class="filter">
			<article>
				<h1>Filtros</h1>

				 <h2>Titulo:</h2>

				 <ul class="allow">
				 	<li><a href="javascript:;">Buraco <span>(456)</span></a></li>
				 </ul>	

				 <fieldset>
				 	<label for="title">Título ou código:</label>
				 	<input type="text" id="title" class="txtField" />
				 
				 	<button class="orange insert">Inserir</button>
				 </fieldset>

			 	<h2>Situação:</h2>

				 <fieldset>
				 	<ul>
						<li><input type="checkbox" id="opcao1" /><label for="opcao1">Resolvido <span>(2)</span></label></li>
						<li><input type="checkbox" id="opcao2" /><label for="opcao2">Aguardando resposta <span>(2)</span></label></li>
						<li><input type="checkbox" id="opcao3" /><label for="opcao3">Resolvido <span>(2)</span></label></li>
						<li><input type="checkbox" id="opcao4" /><label for="opcao4">Cancelado <span>(2)</span></label></li>
						<li><input type="checkbox" id="opcao5" /><label for="opcao5">Não respondido<span>(2)</span></label></li>
				 	</ul>
				 </fieldset>

			 	<h2>Segmento:</h2>

				 <fieldset>
				 	<ul>
						<li><input type="checkbox" id="opcao6" /><label for="opcao6">Iluminação <span>(2)</span></label></li>
						<li><input type="checkbox" id="opcao7" /><label for="opcao7">Aguardando resposta <span>(2)</span></label></li>
						<li><input type="checkbox" id="opcao8" /><label for="opcao8">Esgoto <span>(2)</span></label></li>
						<li><input type="checkbox" id="opcao9" /><label for="opcao9">Pavimentação <span>(2)</span></label></li>
						<li><input type="checkbox" id="opcao10" /><label for="opcao10">Escola<span>(2)</span></label></li>
				 	</ul>
				 </fieldset>

			 	<h2>Localização por:</h2>

				 <ul class="allow">
				 	<li><a href="javascript:;">Alvorada - Uberlândia / MG <span>(2)</span></a></li>
				 	<li><a href="javascript:;">Alvorada - Uberlândia / MG <span>(2)</span></a></li>
				 	<li><a href="javascript:;">Alvorada - Uberlândia / MG <span>(2)</span></a></li>
				 	<li><a href="javascript:;">Alvorada - Uberlândia / MG <span>(2)</span></a></li>
				 </ul>	

				 <fieldset>
				 	<ul>
						<li>
							<label>Localização por:</label>
							<select>	
								<option>Cidade</option>
								<option>Uberlândia</option>
								<option>Uberaba</option>
								<option>Araguari</option>
							</select>		
						</li>
						<li>
							<label>Estado:</label>
							<select>	
								<option>Estado</option>
								<option>Minas Gerais</option>
								<option>Rio de Janeiro</option>
								<option>São Paulo</option>
							</select>		
						</li>
						<li>
							<label>Cidade:</label>
							<select>
								<option>Cidade</option>	
								<option>Uberlândia</option>
								<option>Uberaba</option>
								<option>Araguari</option>
							</select>		
						</li>						
				 	</ul>

					<button class="orange insert">Inserir</button>
				 </fieldset>
			</article>
		</section>
    </div>
</asp:Content>


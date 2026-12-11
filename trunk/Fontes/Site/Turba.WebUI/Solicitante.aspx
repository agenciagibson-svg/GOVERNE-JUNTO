<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Solicitante.aspx.cs" Inherits="Solicitante" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
	
	<div class="contentHeader wrapContent">	
		<section class="content hasColumn">
			<article>
				<fieldset class="city">
                <% //<uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" /> %>
				
				<ul class="breadcrumb">
					<li><a href="/">Página Inicial</a> > </li>
					<li><strong>Como Funciona</strong></li>
				</ul>

				<header>
					<h1>Painel do usuario</h1>
				</header>

				<p>Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.</p>

				<h2>Minhas últimas solicitações:</h2>

				<div class="orderTable">
					<div class="order">
						<label>Ordernar por:</label>
						<select>
							<option selected="" value="Titulo (crescente)">Titulo (crescente)</option>
							<option value="Titulo (decrescente)">Titulo (decrescente)</option>
							<option value="Mais novos">Mais novos</option>
							<option value="Mais antigos">Mais antigos</option>
							<option value="Local (crescente)">Local (crescente)</option>
							<option value="Local (decrescente)">Local (decrescente)</option>
							<option value="Segmento (crescente)">Segmento (crescente)</option>
							<option value="Segmento (decrescente)">Segmento (decrescente)</option>
						</select>	
					</div>

					<ul class="pagination">
						<li class="prev"><a href="#">< Anterior</a></li>
						<li><a href="#">1</a></li>
						<li class="active"><a href="#">2</a></li>
						<li><a href="#">3</a></li>
						<li><a href="#">4</a></li>
						<li class="next"><a href="#">Próximo ></a></li>
					</ul>

					<div class="perPage">
						<label>Exibição:</label>
						<select id="u223" class="u223">
							<option value="20">20</option>
							<option value="40">40</option>
							<option selected="" value="60">60</option>
							<option value="80">80</option>
							<option value="100">100</option>
							<option value="160">160</option>
							<option value="200">200</option>
						</select>
					</div>	
				</div>

				<table>	
					<tr>
						<th>ID</th>
						<th>Título</th>
						<th>Segmento</th>
						<th>Local</th>
						<th>Cadastro</th>
						<th>Última Interação</th>
						<th>Situação</th>
					</tr>
					<tr>
						<td>1230</td>
						<td>Lorem Ipsum is simply dummy text of the printing and typesetting industry.</td>
						<td>Esgoto</td>
						<td>Alvorada <span>Uberlândia / MG</span></td>
						<td>16/05/2012 <span>15:01</span></td>
						<td>16/05/2012 <span>15:01</span></td>
						<td>Aguardando Resposta</td>
					</tr>
					<tr class="odd">
						<td>1230</td>
						<td>Lorem Ipsum is simply dummy text of the printing and typesetting industry.</td>
						<td>Esgoto</td>
						<td>Alvorada <span>Uberlândia / MG</span></td>
						<td>16/05/2012 <span>15:01</span></td>
						<td>16/05/2012 <span>15:01</span></td>
						<td>Aguardando Resposta</td>
					</tr>
					<tr>
						<td>1230</td>
						<td>Lorem Ipsum is simply dummy text of the printing and typesetting industry.</td>
						<td>Esgoto</td>
						<td>Alvorada <span>Uberlândia / MG</span></td>
						<td>16/05/2012 <span>15:01</span></td>
						<td>16/05/2012 <span>15:01</span></td>
						<td>Aguardando Resposta</td>
					</tr>
					<tr class="odd">
						<td>1230</td>
						<td>Lorem Ipsum is simply dummy text of the printing and typesetting industry.</td>
						<td>Esgoto</td>
						<td>Alvorada <span>Uberlândia / MG</span></td>
						<td>16/05/2012 <span>15:01</span></td>
						<td>16/05/2012 <span>15:01</span></td>
						<td>Aguardando Resposta</td>
					</tr>
					<tr>
						<td>1230</td>
						<td>Lorem Ipsum is simply dummy text of the printing and typesetting industry.</td>
						<td>Esgoto</td>
						<td>Alvorada <span>Uberlândia / MG</span></td>
						<td>16/05/2012 <span>15:01</span></td>
						<td>16/05/2012 <span>15:01</span></td>
						<td>Aguardando Resposta</td>
					</tr>
					<tr class="odd">
						<td>1230</td>
						<td>Lorem Ipsum is simply dummy text of the printing and typesetting industry.</td>
						<td>Esgoto</td>
						<td>Alvorada <span>Uberlândia / MG</span></td>
						<td>16/05/2012 <span>15:01</span></td>
						<td>16/05/2012 <span>15:01</span></td>
						<td>Aguardando Resposta</td>
					</tr>
				</table>

				<div class="orderTable">
					<div class="order">
						<label>Ordernar por:</label>
						<select>
							<option selected="" value="Titulo (crescente)">Titulo (crescente)</option>
							<option value="Titulo (decrescente)">Titulo (decrescente)</option>
							<option value="Mais novos">Mais novos</option>
							<option value="Mais antigos">Mais antigos</option>
							<option value="Local (crescente)">Local (crescente)</option>
							<option value="Local (decrescente)">Local (decrescente)</option>
							<option value="Segmento (crescente)">Segmento (crescente)</option>
							<option value="Segmento (decrescente)">Segmento (decrescente)</option>
						</select>	
					</div>

					<ul class="pagination">
						<li class="prev"><a href="#">< Anterior</a></li>
						<li><a href="#">1</a></li>
						<li class="active"><a href="#">2</a></li>
						<li><a href="#">3</a></li>
						<li><a href="#">4</a></li>
						<li class="next"><a href="#">Próximo ></a></li>
					</ul>

					<div class="perPage">
						<label>Exibição:</label>
						<select id="u223" class="u223">
							<option value="20">20</option>
							<option value="40">40</option>
							<option selected="" value="60">60</option>
							<option value="80">80</option>
							<option value="100">100</option>
							<option value="160">160</option>
							<option value="200">200</option>
						</select>
					</div>	
				</div>				

			</article>
		</section>

		<section class="filter">
			<article>
				<h2>Painel do usuario</h2>

				<ul class="nav">
					<li><a href="#">Minhas solicitações</a></li>
					<li><a href="Regulamento.aspx">Regulamento</a></li>
					<li><a href="#">Dados cadastrais</a></li>
					<li><a href="#">Áreas de interesse</a></li>
					<li><a href="#">Sair</a></li>
				</ul>

			</article>
		</section>		
	</div>
    </asp:Content>


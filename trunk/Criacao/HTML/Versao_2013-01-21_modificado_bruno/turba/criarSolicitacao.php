<?php include('includes/meta.php'); ?>

<body>
    
    <form><!-- apenas para simular o form do .NET -->
        
        <div class="wrap">
            
            <?php include('includes/header.php'); ?>
               	
        	<div class="contentHeader wrapContent">
                
        		<section class="content hasColumn">
                    
        			<article>
                        
        				<fieldset class="city">
        					<label for="city">Você está em:</label>
        					<select class="borderGray" id="city">
        						<option>Uberlândia</option>
        						<option>Uberaba</option>
        						<option>Araguari</option>
        						<option>Goiânia</option>
        						<option>São Paulo</option>
        					</select>
        				</fieldset>
                        <!--/.city-->
                        
        				<ul class="breadcrumb">
        					<li><a href="/">Página Inicial</a> > </li>
        					<li><strong>Como Funciona</strong></li>
        				</ul>

        				<header>
        					<h1>Criar Solicitação</h1>
        				</header>

        				<p>Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.</p>

        				<fieldset class="simpleForm create criarSolicitacao">					
        					<ul>
        						<li>
        							<label>Tipo:</label>
        							<select class="txtField">
        								<option>Selecione o Tipo:</option>
        								<option>Bairro</option>
        								<option>Cidade</option>
        								<option>Segmento</option>
        							</select>	
        						</li>

        						<li>
        							<label>Título da Solicitação:</label>
        							<input class="txtField" type="text" />
        						</li>

        						<li>
        							<label>Descrição da Solicitação:</label>
        							<textarea class="txtField"></textarea>
        						</li>

        						<li class="halfMiddleClear">
        							<label>CEP:</label>
        							<input class="txtField" type="text">
        							<button class="orange">Verificar</button>
        						</li>

        						<li class="multiLines">
        							<span class="block letters3">
        								<label>Estado:</label>

        								<select class="txtField">
        									<option selected="">Selecione seu Bairro:</option>
        									<option>Tabajaras</option>
        									<option>Centro</option>
        									<option>Planalto</option>
        								</select>	
        							</span>							

        							<span class="block letters3">
        								<label>Cidade:</label>

        								<select class="txtField">
        									<option selected="">Selecione sua Cidade:</option>
        									<option>Tabajaras</option>
        									<option>Centro</option>
        									<option>Planalto</option>
        								</select>	
        							</span>			

        							<span class="block letters3">
        								<label>Bairo:</label>

        								<select class="txtField">
        									<option selected="">Selecione seu Bairro:</option>
        									<option>Tabajaras</option>
        									<option>Centro</option>
        									<option>Planalto</option>
        								</select>	
        							</span>														
        						</li>

        						<li class="multiLines">
        							<span class="block letters2">
        								<label>Endereço(*):</label>
        								<input class="txtField" type="text" />
        							</span>

        							<span class="block letters2">
        								<label>Número(*):</label>
        								<input class="txtField halfField" type="text" />
        							</span>							
        						</li>

        						<li class="multiLines">
        							<span class="block letters2">
        								<label>Complemento(*):</label>
        								<input class="txtField halfField" type="text" />
        							</span>							
        						</li>						
        					</ul>
                            <!--/.simpleForm-->
        					
        					<div class="headerFields">
        						<h2>Confira possicionamento no mapa:</h2>
        						<p>Para mudar, basta clicar no ponteiro e arrastar para o endereço correto.</p>
        					</div>
                            <!--/.headerFields-->

        					<ul>
        						<li>
        							<iframe frameborder="0" scrolling="no" marginheight="0" marginwidth="0" src="https://maps.google.com/maps?f=q&amp;source=s_q&amp;hl=en&amp;geocode=&amp;q=uberlandia&amp;aq=&amp;sll=37.0625,-95.677068&amp;sspn=40.409448,86.572266&amp;t=m&amp;ie=UTF8&amp;hq=&amp;hnear=Uberl%C3%A2ndia+-+Minas+Gerais,+Brazil&amp;ll=-18.911305,-48.262192&amp;spn=0.011814,0.021136&amp;z=14&amp;output=embed"></iframe>
                                </li>
        					</ul>
                            
        					<div class="headerFields">
        						<h2>Documentos e arquivos (anexar)</h2>
        						<p>Permitido somente arquivos word, excell, pdf com até 500kb.</p>
        					</div>
                            <!--/.headerFields-->

        					<ul>
        						<li>
        							<span class="block">
        								<input class="txtField" type="file" />
        							</span>							
        						</li>		

        						<li>
        							<span class="block">
        								<label>Titulo do arquivo:</label>
        								<input class="txtField" type="text" />
        							</span>							
        						</li>		

        						<li class="rightButton"><button class="orange">Inserir Mais Arquivos</button></li>
        					</ul>

        					<h4>Arquivos Inseridos:</h4>

        					<ul class="downloads upload">
        						<li><a href="#">Planilha de pesquisa.xls</a></li>
        						<li><a href="#">Planilha de pesquisa.xls</a></li>
        						<li><a href="#">Planilha de pesquisa.xls</a></li>
        						<li><a href="#">Planilha de pesquisa.xls</a></li>
        					</ul>
                            <!--/.downloads.upload-->
                            
        					<div class="headerFields">
        						<h2>Imagens</h2>
        						<p>Permitido somente imagens jpg ou png com até 500kb.</p>
        					</div>
                            <!--/.headerFields-->

        					<ul>
        						<li>
        							<span class="block">
        								<input class="txtField" type="file" />
        							</span>							
        						</li>		

        						<li>
        							<span class="block">
        								<label>Titulo do arquivo:</label>
        								<input class="txtField" type="text" />
        							</span>							
        						</li>		
        						<li class="rightButton"><button class="orange">Inserir Mais Imagens</button></li>
        					</ul>					

        					<h4>Imagens Inseridas:</h4>

        					<ul class="downloads upload images">					
        						<li><a href="#"><img src="images/sample/articleHome.jpg" /></a><span><a href="javascript:;">Excluir</a></span></li>
        						<li><a href="#"><img src="images/sample/articleHome.jpg" /></a><span><a href="javascript:;">Excluir</a></span></li>
        						<li><a href="#"><img src="images/sample/articleHome.jpg" /></a><span><a href="javascript:;">Excluir</a></span></li>
        						<li><a href="#"><img src="images/sample/articleHome.jpg" /></a><span><a href="javascript:;">Excluir</a></span></li>
        						<li><a href="#"><img src="images/sample/articleHome.jpg" /></a><span><a href="javascript:;">Excluir</a></span></li>
        						<li><a href="#"><img src="images/sample/articleHome.jpg" /></a><span><a href="javascript:;">Excluir</a></span></li>
        					</ul>
                            
        					<div class='headerFields'>
        						<h2>Videos</h2>
        						<p>Permitido somente videos do <a href="http://youtube.com">youtube.com.br</a></p>
        					</div>

        					<ul>
        						<li>
        							<span class="block">
        								<input class="txtField" type="file" />
        							</span>							
        						</li>		
        						<li class="rightButton"><button class="orange">Inserir Mais Videos</button></li>
        					</ul>					

        					<h4>Imagens Inseridas:</h4>

        					<ul class="downloads upload images">					
        						<li><a href="#"><img src="images/sample/articleHome.jpg" /></a><span><a href="javascript:;">Excluir</a></span></li>
        						<li><a href="#"><img src="images/sample/articleHome.jpg" /></a><span><a href="javascript:;">Excluir</a></span></li>
        						<li><a href="#"><img src="images/sample/articleHome.jpg" /></a><span><a href="javascript:;">Excluir</a></span></li>
        						<li><a href="#"><img src="images/sample/articleHome.jpg" /></a><span><a href="javascript:;">Excluir</a></span></li>
        						<li><a href="#"><img src="images/sample/articleHome.jpg" /></a><span><a href="javascript:;">Excluir</a></span></li>
        						<li><a href="#"><img src="images/sample/articleHome.jpg" /></a><span><a href="javascript:;">Excluir</a></span></li>
        					</ul>					

        					<ul>
        						<li class="checkBox"><input type="checkbox"> <label>eu li e aceito os <a href="#">termos e regras de uso.</a></label></li>
        					</ul>

        					<button class="orange">Cadastrar</button>
                        </fieldset>
                        <!--/.simpleForm-->
                        
        			</article>
                    
        		</section>
                <!--/.content-->

        		<section class="filter">
        			<article>
        				<h2>Painel do usuario</h2>
        				<ul class="nav">
        					<li><a href="#">Minhas solicitações</a></li>
        					<li><a href="#">Regulamento</a></li>
        					<li><a href="#">Dados cadastrais</a></li>
        					<li><a href="#">Áreas de interesse</a></li>
        					<li><a href="#">Sair</a></li>
        				</ul>
        			</article>
        		</section>
                
        	</div>
            <!--/.contentHeader-->
            
        </div>
        <!--/.wrap-->

        <?php include('includes/footer.php'); ?>

    </form>

</body>
</html>
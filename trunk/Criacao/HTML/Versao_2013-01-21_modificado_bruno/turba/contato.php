<?php include('includes/meta.php'); ?>

<body>
    
    <form><!-- apenas para simular o form do .NET -->
        
        <div class="wrap">
            
            <?php include('includes/header.php'); ?>
                
            	<div class="contentHeader wrapContent">
                    
            		<section class="content">
                        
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

            				<header>
            					<h1>Contato</h1>
            				</header>

            				<p>
                                O proje to tramita em regime de prioridade e será analisado em caráter conclusivo pelas comissões de Ciência e Tecnologia, Comunicação e Informática; de Minas e Energia; de Finanças e Tributação; e de Constituição e Justiça e de Cidadania. Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.
                            </p>

            				<div class="boxRanking greyBox other touch">						
            					<h2>Contato</h2>
            						
            					<p class="phone">Ligue: <strong>(34) 3239-5000</strong></p>

            					<iframe frameborder="0" scrolling="no" marginheight="0" marginwidth="0" src="https://maps.google.com/maps?f=q&amp;source=s_q&amp;hl=en&amp;geocode=&amp;q=uberlandia&amp;aq=&amp;sll=37.0625,-95.677068&amp;sspn=40.409448,86.572266&amp;t=m&amp;ie=UTF8&amp;hq=&amp;hnear=Uberl%C3%A2ndia+-+Minas+Gerais,+Brazil&amp;ll=-18.911305,-48.262192&amp;spn=0.011814,0.021136&amp;z=14&amp;output=embed"></iframe>
            					
            					<p class="position"> <strong>Escritório:</strong> Avenida Rondon Pacheco, n° 1157 Bairro: Altamira Uberlândia-MG</p>

            				</div>


            				<fieldset class="simpleForm touch">
                                
            					<ul>
            						<li>
            							<label>Nome Completo:</label>
            							<input class="txtField" type="text" />
            						</li>
            						<li>
            							<label>E-mail(*):</label>
            							<input class="txtField" type="text" />
            						</li>
            						<li>
            							<label>Assunto:</label>
            							<select class="txtField">
            								<option>Selecione um Assunto:</option>
            								<option>Assunto</option>
            								<option>Assunto</option>
            								<option>Assunto</option>
            							</select>	
            						</li>
            						<li>
            							<span class="doubleLine">
            								<label>Estado:</label>
            								<select class="txtField uf">
            									<option>UF</option>
            									<option>MG</option>
            									<option>GO</option>
            									<option>SP</option>
            								</select>	
            							</span>
            							<span class="doubleLine">
            								<label>Cidade:</label>
            								<select class="txtField">
            									<option>Selecione sua Cidade</option>
            									<option>MG</option>
            									<option>GO</option>
            									<option>SP</option>
            								</select>	
            							</span>
            						</li>
            						<li>
            							<label>Telefone:</label>
            							<input class="txtField" type="text" />
            						</li>
            						<li>
            							<label>Mensagem:</label>
            							<textarea class="txtField"></textarea>
            						</li>
            					</ul>

            					<button class="orange">Cadastrar</button>
                                
                            </fieldset>
                            <!--/.simpleForm-->

            			</article>
                        
            		</section>
                    <!--/.content-->      
                    
            	</div>
                <!--/.contentHeader-->   
                
            </div>
            <!--/.wrap-->

        <?php include('includes/footer.php'); ?>

    </form>

</body>
</html>
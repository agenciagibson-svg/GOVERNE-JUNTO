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
        					<h1>Acessar Minha Conta</h1>
        				</header>

        				<p>
                            O proje to tramita em regime de prioridade e será analisado em caráter conclusivo pelas comissões de Ciência e Tecnologia, Comunicação e Informática; de Minas e Energia; de Finanças e Tributação; e de Constituição e Justiça e de Cidadania. Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.
                        </p>

        				<div class="boxes wrapLogin">
        					<fieldset class="box greyBox signin">
        						<h2>Já sou Cadastrado</h2>

        						<label>Login:</label>
        						<input class="txtField" type="text" />

        						<label>Senha:</label>
        						<input class="txtField" type="password" />
        						<p class="info"><a href="#">Esqueci minha senha</a></p>
        						<button class="orange">Entrar</button>
        					</fieldset>
                            <!--/.box-->

                            <div class="box greyBox other middle">
                                <h2>Outras formas de acesso</h2>
                                <p>Se você for cadastrado em algum dos serviços abaixo, utilize-os para se logar no COREO:</p>

                                <ul class="openSocial">
                                    <li class="twitter"><a href="javascript:;">Twitter</a></li>
                                    <li class="gplus"><a href="javascript:;">Google Plus</a></li>
                                    <li class="facebook"><a href="javascript:;">Facebook</a></li>
                                    <li class="openID"><a href="javascript:;">openID</a></li>
                                </ul>
                            </div>
                            <!--/.box-->

                            <div class="box greyBox other middle">
                                <h2>Ainda não sou cadastrado</h2>
                                <p>Ainda não esta cadastrado? Cadastre agora mesmo e crie seus aplicativos.</p>

                                <p class="orange"><a href="#">Quero me Cadastrar</a></p>
                            </div>
                            <!--/.box-->
                            
        				</div>
                        <!--/.boxes-->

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
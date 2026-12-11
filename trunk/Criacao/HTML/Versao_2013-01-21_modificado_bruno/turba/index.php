<?php include('includes/meta.php'); ?>

<body>

    <form><!-- apenas para simular o form do .NET -->
        
        <div class="wrap">
            
            <header class="main-header">
                <hgroup>
                    <h1>
                        <a href="/">Turba</a>
                    </h1>
                    <p class="description">
                        Um Espaço para dar Voz ao Cidadão nas Decisões da Sua Cidade.
                    </p>
                </hgroup>
            </header>

            <div class="contentHeader wrapContent">
                
                <section class="content">
                    
                    <article>
                        
                        <header>
                            
                            <h1>Relação de páginas e fluxos</h1>

                            <div class="boxes wrapLogin">
                                
                                <fieldset class="box greyBox signin">
                                    <h2>Fluxo Usuário (Solicitante)</h2>
                                    <ul class="nav">
                                        <li>
                                            <a href="home.php">Home do Site</a>
                                        </li>
                                        <li>
                                            <a href="cadastro-basico.php">Cadastro do usuário</a>
                                        </li>
                                        <li>
                                            <a href="login.php">Login</a>
                                        </li>
                                        <li>
                                            <a href="painel-usuario.php">Painel do Usuário</a>
                                        </li>
                                        <li>
                                            <a href="cadastrar-usuario-complemento.php">Cadastro do usuário complemento</a>
                                        </li>
                                        <li>
                                            <a href="area-interesse.php">Àrea de Interesse</a>
                                        </li>
                                        <li>
                                            <a href="minhas-solicitacoes-usuario.php">Minhas Solicitações</a>
                                        </li>
                                        <li>
                                            <a href="regulamento.php">Regulamento</a>
                                        </li>
                                        <li>
                                            <a href="#">Sair</a>
                                        </li>
                                    </ul>
                                </fieldset>
                                <!--/.box-->

                                <div class="box greyBox other">
                                    <h2>Fluxo Prefeitura</h2>
                                    <ul class="nav">
                                        <li>
                                            <a href="home.php">Home do Site</a>
                                        </li>
                                        <li>
                                            <a href="login.php">Login</a>
                                        </li>
                                        <li>
                                            <a href="painel-usuario-prefeitura.php">Painel do Usuário (Prefeitura)</a>
                                        </li>
                                        <li>
                                            <a href="cadastrar-usuario-complemento-prefeitura.php">Cadastro do usuário complemento (Prefeitura)</a>
                                        </li>
                                        <li>
                                            <a href="minhas-solicitacoes-prefeitura.php">Minhas Solicitações (Prefeitura)</a>
                                        </li>
                                        <li>
                                            <a href="regulamento-prefeitura.php">Regulamento (Prefeitura)</a>
                                        </li>
                                        <li>
                                            <a href="#">Sair</a>
                                        </li>
                                    </ul>
                                </div>
                                <!--/.box-->

                                <!--div class="box greyBox other">
                                    <h2>Ainda não sou cadastrado</h2>
                                    <ul class="nav">
                                        <li>
                                            <a href="#">Minhas solicitações</a>
                                        </li>
                                        <li>
                                            <a href="#">Regulamento</a>
                                        </li>
                                        <li>
                                            <a href="#">Dados cadastrais</a>
                                        </li>
                                        <li>
                                            <a href="#">Áreas de interesse</a>
                                        </li>
                                        <li>
                                            <a href="#">Sair</a>
                                        </li>
                                    </ul>
                                </div-->
                                <!--/.box-->
                                
                            </div>
                            <!--/.boxes-->
                            
                        </header>
                        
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
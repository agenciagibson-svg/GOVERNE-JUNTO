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
                            <h1>Áreas de Interesse</h1>
                        </header>

                        <p>
                            Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.
                        </p>

                        <fieldset class="simpleForm create criarSolicitacao">
                            
                            <ul>
                                <li class="multiLines">
                                    <span class="block letters3">
                                        <label>Interesse por:</label>

                                        <select class="txtField">
                                            <option selected="">Selecione seu Bairro:</option>
                                            <option>Tabajaras</option>
                                            <option>Centro</option>
                                            <option>Planalto</option>
                                        </select>
                                    </span>
                                </li>
                                <li class="multiLines">
                                    <span class="block letters3">
                                        <label>Estado:</label>

                                        <select class="txtField">
                                            <option selected="">Interesse por:</option>
                                            <option>Cidade</option>
                                            <option>Bairro</option>
                                            <option>Segmento</option>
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
                                        <label>Bairro:</label>

                                        <select class="txtField">
                                            <option selected="">Selecione seu Bairro:</option>
                                            <option>Tabajaras</option>
                                            <option>Centro</option>
                                            <option>Planalto</option>
                                        </select>
                                    </span>
                                </li>

                                <li class="rightButton">
                                    <button class="orange">Inserir</button>
                                </li>
                            </ul>

                            <h4>Minhas Áreas de Interesse</h4>

                            <ul class="downloads upload">
                                <li>
                                    <a href="#">Planilha de pesquisa.xls</a>
                                </li>
                                <li>
                                    <a href="#">Planilha de pesquisa.xls</a>
                                </li>
                                <li>
                                    <a href="#">Planilha de pesquisa.xls</a>
                                </li>
                                <li>
                                    <a href="#">Planilha de pesquisa.xls</a>
                                </li>
                            </ul>

                            <div class="headerFields">
                                <h2>Configurações:</h2>
                            </div>

                            <ul>
                                <li class="checkBox">
                                    <input type="checkbox">
                                    <label>
                                        Receber email quando tiver nova solicitação cadastrada em meus interesses.
                                    </label>
                                </li>

                                <li class="multiLines">
                                    <span class="block letters3">
                                        <label>Periodicidade de email:</label>

                                        <select class="txtField">
                                            <option selected>Uma Vez por semana:</option>
                                            <option>Uma vez por dia</option>
                                        </select>
                                    </span>
                                </li>
                            </ul>

                            <button class="orange">Cadastrar</button>
                            
                        </fieldset>
                        <!--/.criarSolicitacao-->
                        
                    </article>
                    
                </section>
                <!--/.content-->

                <section class="filter">
                    
                    <article>
                        <h2>Painel do usuario</h2>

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

                    </article>
                    
                </section>
                <!--/.filter-->
                
            </div>
            <!--/.contentHeader-->

        </div>
        <!--/.wrap-->

        <?php include('includes/footer.php'); ?>
        
    </form>
    
</body>
</html>
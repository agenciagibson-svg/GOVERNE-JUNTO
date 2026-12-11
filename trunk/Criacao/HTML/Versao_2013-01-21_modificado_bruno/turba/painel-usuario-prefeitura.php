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
                            <li> <strong>Como Funciona</strong>
                            </li>
                        </ul>

                        <header>
                            <h1>Painel do Usuário (Prefeitura)</h1>
                        </header>

                        <p>
                            Texto de boas vindas, falando um pouco sobre o que é o Turba, e como utilizar O proje to tramita em regime de prioridade e será analisado em caráter conclusivo pelas comissões de Ciência e Tecnologia, Comunicação e Informática; de Minas e Energia; de Finanças e Tributação; e de Constituição e Justiça e de Cidadania. Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.
                        </p>

                        <p>
                            Neque porro quisquam est, qui dolorem ipsum quia dolor sit amet, consectetur, adipisci velit, sed quia non numquam eius modi tempora incidunt ut labore et dolore magnam aliquamNeque porro quisquam est, qui dolorem ipsum quia dolor sit amet, consectetur, adipisci velit, sed quia non numquam eius modi tempora incidunt ut labore et dolore magnam aliquam
                        </p>

                        <div class="pendency">
                            <h3>Pendências</h3>
                            <ul class="userInteraction">
                                <li class="support">
                                    <a href="#">
                                        Seu cadastro não está completo!
                                        <span>Clique aqui!</span>
                                    </a>
                                </li>
                                <li class="notSupport">
                                    <a href="#">
                                        Escolha suas áreas de interesse.
                                        <span>Clique aqui!</span>
                                    </a>
                                </li>
                            </ul>
                        </div>
                        <!--/.pendency-->
                        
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
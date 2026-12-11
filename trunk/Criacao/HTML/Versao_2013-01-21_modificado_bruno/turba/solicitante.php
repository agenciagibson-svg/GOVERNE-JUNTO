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

                        <ul class="breadcrumb">
                            <li>
                                <a href="/">Página Inicial</a>
                                >
                            </li>
                            <li> <strong>Como Funciona</strong>
                            </li>
                        </ul>

                        <h1>Minhas Solicitações</h1>

                        <p>
                            Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt. Clique aqui para criar nova solicitação
                        </p>

                        <fieldset class="simpleForm orderTable">
                            <ul>
                                <li>
                                    <label>Título ou Código</label>
                                    <input type="text" class="txtField" />
                                </li>
                                <li>
                                    <label>Situação</label>
                                    <select class="txtField">
                                        <option selected>Todas</option>
                                        <option>Goiânia</option>
                                        <option>São Paulo</option>
                                    </select>
                                </li>
                                <li>
                                    <label>Segmento</label>
                                    <select class="txtField">
                                        <option selected>Todas</option>
                                        <option>Goiânia</option>
                                        <option>São Paulo</option>
                                    </select>
                                </li>
                            </ul>
                            <button class="orange">Filtrar</button>
                        </fieldset>
                        <!--/.simpleForm-->

                        <?php include('includes/orderTable.php'); ?>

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
                                <td>
                                    Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                </td>
                                <td>Esgoto</td>
                                <td>
                                    Alvorada
                                    <span>Uberlândia / MG</span>
                                </td>
                                <td>
                                    16/05/2012
                                    <span>15:01</span>
                                </td>
                                <td>
                                    16/05/2012
                                    <span>15:01</span>
                                </td>
                                <td>Aguardando Resposta</td>
                            </tr>
                            <tr class="odd">
                                <td>1230</td>
                                <td>
                                    Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                </td>
                                <td>Esgoto</td>
                                <td>
                                    Alvorada
                                    <span>Uberlândia / MG</span>
                                </td>
                                <td>
                                    16/05/2012
                                    <span>15:01</span>
                                </td>
                                <td>
                                    16/05/2012
                                    <span>15:01</span>
                                </td>
                                <td>Aguardando Resposta</td>
                            </tr>
                            <tr>
                                <td>1230</td>
                                <td>
                                    Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                </td>
                                <td>Esgoto</td>
                                <td>
                                    Alvorada
                                    <span>Uberlândia / MG</span>
                                </td>
                                <td>
                                    16/05/2012
                                    <span>15:01</span>
                                </td>
                                <td>
                                    16/05/2012
                                    <span>15:01</span>
                                </td>
                                <td>Aguardando Resposta</td>
                            </tr>
                            <tr class="odd">
                                <td>1230</td>
                                <td>
                                    Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                </td>
                                <td>Esgoto</td>
                                <td>
                                    Alvorada
                                    <span>Uberlândia / MG</span>
                                </td>
                                <td>
                                    16/05/2012
                                    <span>15:01</span>
                                </td>
                                <td>
                                    16/05/2012
                                    <span>15:01</span>
                                </td>
                                <td>Aguardando Resposta</td>
                            </tr>
                            <tr>
                                <td>1230</td>
                                <td>
                                    Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                </td>
                                <td>Esgoto</td>
                                <td>
                                    Alvorada
                                    <span>Uberlândia / MG</span>
                                </td>
                                <td>
                                    16/05/2012
                                    <span>15:01</span>
                                </td>
                                <td>
                                    16/05/2012
                                    <span>15:01</span>
                                </td>
                                <td>Aguardando Resposta</td>
                            </tr>
                            <tr class="odd">
                                <td>1230</td>
                                <td>
                                    Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                </td>
                                <td>Esgoto</td>
                                <td>
                                    Alvorada
                                    <span>Uberlândia / MG</span>
                                </td>
                                <td>
                                    16/05/2012
                                    <span>15:01</span>
                                </td>
                                <td>
                                    16/05/2012
                                    <span>15:01</span>
                                </td>
                                <td>Aguardando Resposta</td>
                            </tr>
                        </table>

                        <?php include('includes/orderTable.php'); ?>

                    </article>
                    
                </section>
                <!--/.content-->

                <section class="filter">
                    <article>
                        <h2>Painel do usuário</h2>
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
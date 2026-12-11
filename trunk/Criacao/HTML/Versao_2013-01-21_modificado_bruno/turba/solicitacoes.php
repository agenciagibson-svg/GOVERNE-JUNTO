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
                            <h1>Solicitações</h1>
                        </header>

                        <p>
                            Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.
                        </p>

                        <p class="found">
                            Foram encontrados <strong>99</strong>
                            resultados
                        </p>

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
                        
                        <h1>Filtros</h1>

                        <h2>Titulo:</h2>

                        <ul class="allow">
                            <li>
                                <a href="javascript:;">
                                    Buraco
                                    <span>(456)</span>
                                </a>
                            </li>
                        </ul>
                        <!--/.allow-->

                        <fieldset>
                            <label for="title">Título ou código:</label>
                            <input type="text" id="title" class="txtField" />
                            <button class="orange insert">Inserir</button>
                        </fieldset>

                        <h2>Situação:</h2>

                        <fieldset>
                            <ul>
                                <li>
                                    <input type="checkbox" id="opcao1" />
                                    <label for="opcao1">
                                        Resolvido
                                        <span>(2)</span>
                                    </label>
                                </li>
                                <li>
                                    <input type="checkbox" id="opcao2" />
                                    <label for="opcao2">
                                        Aguardando resposta
                                        <span>(2)</span>
                                    </label>
                                </li>
                                <li>
                                    <input type="checkbox" id="opcao3" />
                                    <label for="opcao3">
                                        Resolvido
                                        <span>(2)</span>
                                    </label>
                                </li>
                                <li>
                                    <input type="checkbox" id="opcao4" />
                                    <label for="opcao4">
                                        Cancelado
                                        <span>(2)</span>
                                    </label>
                                </li>
                                <li>
                                    <input type="checkbox" id="opcao5" />
                                    <label for="opcao5">
                                        Não respondido
                                        <span>(2)</span>
                                    </label>
                                </li>
                            </ul>
                        </fieldset>

                        <h2>Segmento:</h2>

                        <fieldset>
                            <ul>
                                <li>
                                    <input type="checkbox" id="opcao6" />
                                    <label for="opcao6">
                                        Iluminação
                                        <span>(2)</span>
                                    </label>
                                </li>
                                <li>
                                    <input type="checkbox" id="opcao7" />
                                    <label for="opcao7">
                                        Aguardando resposta
                                        <span>(2)</span>
                                    </label>
                                </li>
                                <li>
                                    <input type="checkbox" id="opcao8" />
                                    <label for="opcao8">
                                        Esgoto
                                        <span>(2)</span>
                                    </label>
                                </li>
                                <li>
                                    <input type="checkbox" id="opcao9" />
                                    <label for="opcao9">
                                        Pavimentação
                                        <span>(2)</span>
                                    </label>
                                </li>
                                <li>
                                    <input type="checkbox" id="opcao10" />
                                    <label for="opcao10">
                                        Escola
                                        <span>(2)</span>
                                    </label>
                                </li>
                            </ul>
                        </fieldset>

                        <h2>Localização por:</h2>

                        <ul class="allow">
                            <li>
                                <a href="javascript:;">
                                    Alvorada - Uberlândia / MG
                                    <span>(2)</span>
                                </a>
                            </li>
                            <li>
                                <a href="javascript:;">
                                    Alvorada - Uberlândia / MG
                                    <span>(2)</span>
                                </a>
                            </li>
                            <li>
                                <a href="javascript:;">
                                    Alvorada - Uberlândia / MG
                                    <span>(2)</span>
                                </a>
                            </li>
                            <li>
                                <a href="javascript:;">
                                    Alvorada - Uberlândia / MG
                                    <span>(2)</span>
                                </a>
                            </li>
                        </ul>
                        <!--/.allow-->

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
                <!--/.filter-->
                
            </div>
            <!--/.contentHeader-->

        </div>
        <!--/.wrap-->
        
        <?php include('includes/footer.php'); ?>
        
    </form>

</body>
</html>
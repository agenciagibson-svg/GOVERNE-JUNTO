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
                            <h1>Dados Cadastrais (Prefeitura)</h1>
                        </header>

                        <p>
                            O proje to tramita em regime de prioridade e será analisado em caráter conclusivo pelas comissões de Ciência e Tecnologia, Comunicação e Informática; de Minas e Energia; de Finanças e Tributação; e de Constituição e Justiça e de Cidadania. Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.
                        </p>

                        <fieldset class="simpleForm create">
                            <ul>
                                <li class="multiLines">
                                    <span class="block letters2">
                                        <label>Nome Complemento(*):</label>
                                        <input class="txtField" type="text" />
                                    </span>

                                    <span class="block letters2">
                                        <label>Apelido:</label>
                                        <input class="txtField" type="text" />
                                    </span>
                                </li>

                                <li class="halfMiddleClear">
                                    <label>CEP:</label>
                                    <input class="txtField" type="text" />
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
                                        <input class="txtField" type="text" />
                                    </span>
                                </li>

                                <li class="halfMidle">
                                    <label>Complemento(*):</label>
                                    <input class="txtField" type="text" />
                                </li>

                                <li class="multiLines halfMidle">
                                    <span class="block letters2">
                                        <label>Nascimento(*):</label>
                                        <input class="txtField" type="text" />
                                    </span>

                                    <span class="block letters2">
                                        <label>CPF(*):</label>
                                        <input class="txtField halfField" type="text" />
                                        <span class="validate">CPF Válido</span>
                                    </span>
                                </li>

                                <li>
                                    <label>Email(*):</label>
                                    <input class="txtField" type="text" />
                                </li>

                                <li>
                                    <label>Repita seu e-mail(*):</label>
                                    <input class="txtField" type="text" />
                                </li>

                                <li class="halfMiddleClear">
                                    <label>Senha(*):</label>
                                    <input class="txtField" type="text" />
                                </li>

                                <li class="halfMiddleClear">
                                    <label>Repita sua senha (*):</label>
                                    <input class="txtField" type="text" />
                                </li>
                            </ul>

                            <button class="orange">Salvar</button>
                            
                        </fieldset>
                        <!--/.simpleForm-->
                        
                    </article>
                    
                </section>
                <!--/.content-->
                
            </div>
            <!--/.contentHeader-->
            
        </div>

        <?php include('includes/meta.php'); ?>
        
    </form>
    
</body>
</html>
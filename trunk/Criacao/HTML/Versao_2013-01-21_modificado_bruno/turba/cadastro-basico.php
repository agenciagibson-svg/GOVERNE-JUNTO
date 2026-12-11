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

                        <header>
                            <h1>Cadastrar</h1>
                        </header>

                        <p>
                            O proje to tramita em regime de prioridade e será analisado em caráter conclusivo pelas comissões de Ciência e Tecnologia, Comunicação e Informática; de Minas e Energia; de Finanças e Tributação; e de Constituição e Justiça e de Cidadania. Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.
                        </p>

                        <fieldset class="simpleForm">
                            
                            <div class="boxRanking greyBox other">
                                <h2>Outras formas de cadastro:</h2>

                                <p>
                                    Se você for cadastrado em algum dos serviços abaixo, utilize-os para se logar.
                                </p>

                                <ul class="openSocial">
                                    <li class="twitter">
                                        <a href="javascript:;">Twitter</a>
                                    </li>
                                    <li class="gplus">
                                        <a href="javascript:;">Google Plus</a>
                                    </li>
                                    <li class="facebook">
                                        <a href="javascript:;">Facebook</a>
                                    </li>
                                    <li class="openID">
                                        <a href="javascript:;">openID</a>
                                    </li>
                                </ul>
                            </div>
                            <!--/.boxRanking-->

                            <ul>
                                <li>
                                    <label>E-mail (*):</label>
                                    <input class="txtField" type="text" />
                                </li>
                                <li>
                                    <label>Repita seu E-mail (*):</label>
                                    <input class="txtField" type="text" />
                                </li>

                                <li>
                                    <label>Senha (*):</label>
                                    <input class="txtField" type="password" />

                                    <span class="infoPassword">
                                        <ol class="points">
                                            <li class="one active">1</li>
                                            <li class="two active">2</li>
                                            <li class="three">3</li>
                                            <li class="four">4</li>
                                        </ol>

                                        <span class="text">
                                            Senha de simples combinação! Use letra, números e caracteres especiais.
                                        </span>
                                    </span>

                                    <span class="info">6 até 12 caracteres.</span>
                                </li>

                                <li>
                                    <label>Repita sua senha (*):</label>
                                    <input class="txtField" type="password" />
                                </li>

                                <li>
                                    <h3>Validação anti-spam (*):</h3>
                                    <img src="/images/sample/combinacao.gif" alt="" />
                                    <label>Digite abaixo:</label>
                                    <input class="txtField mini" type="text" />
                                </li>

                                <li class="checkBox">
                                    <input type="checkbox" />
                                    <label>
                                        eu li e aceito os
                                        <a href="#">termos e regras de uso.</a>
                                    </label>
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
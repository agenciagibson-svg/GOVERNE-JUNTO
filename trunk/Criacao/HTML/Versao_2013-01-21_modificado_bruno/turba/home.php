<?php include('includes/meta.php'); ?>

<body>

    <form><!-- apenas para simular o form do .NET -->
        
        <div class="wrap">
            
            <?php include('includes/header-logado.php'); ?>

            <section class="contentHeader">
                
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

                <article class="resumeArticle notForMobile">
                    <span class="thumb">
                        <a href="/article">
                            <img src="images/sample/articleHome.jpg" alt="">
                        </a>
                    </span>
                    <h1><a href="/article">Lorem Ipsum is simply dummy text the printing and typesetting industry. Lorem Ipsum been the industry's</a></h1>

                    <p>In hac habitasse platea dictumst. Curabitur ut nisi mauris.</p>
                    <p>Class aptent taciti sociosqu ad litora torquent per conubia nostra, per inceptos himenaeos. Mauris malesuada platea</p>
                    <p>Cum sociis natoque penatibus et magnis dis parturient montes, nascetu</p>
                    <p>In hac habitasse platea dictumst. Curabitur ut nisi mauris.</p>
                    <p>Class aptent taciti sociosqu ad litora torquent per conubia nostra, per inceptos himenaeos.  Mauris malesuada</p>
                    <div class="sharebar">
                        <div class="wrapAddThis">
                            <p>Compartilhe:</p>
                            <!-- www.addthis.com <- É Preciso Gerar Novamente Este Código e Substituir Aqui na Versão Final :) -->
                            <div class="addthis_toolbox addthis_default_style">
                                <a class="addthis_button_facebook_like" fb:like:layout="button_count"></a>
                                <a class="addthis_button_tweet"></a>
                                <a class="addthis_button_pinterest_pinit"></a>
                                <a class="addthis_counter addthis_pill_style"></a>
                            </div>
                            <script type="text/javascript">var addthis_config = {"data_track_addressbar":true};</script>
                            <script type="text/javascript" src="http://s7.addthis.com/js/250/addthis_widget.js#pubid=ra-4ff3de801efc5330"></script>
                        </div>
                        <!--/.wrapAddThis-->
                    </div>
                    <!--/.sharebar-->
                </article>
                <!--/.resumeArticle-->

                <div class="boxRanking greyBox">
                    <h2>Ranking Cidades</h2>

                    <ul class="classificated">
                        <li>
                            <h3>Melhores Cidades do Estado</h3>
                            <ul>
                                <li>
                                    <a href="#">
                                        <span class="pos">1°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Morumbi</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#">
                                        <span class="pos">2°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Santa Mônica</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#">
                                        <span class="pos">3°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Tabajaras</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#">
                                        <span class="pos">4°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Tibery</span>
                                    </a>
                                </li>
                            </ul>
                        </li>
                        <li>
                            <h3>Piores Cidades do Estado</h3>
                            <ul>
                                <li>
                                    <a href="#">
                                        <span class="pos">1°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Morumbi</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#">
                                        <span class="pos">2°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Santa Mônica</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#">
                                        <span class="pos">3°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Tabajaras</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#">
                                        <span class="pos">4°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Tibery</span>
                                    </a>
                                </li>
                            </ul>
                        </li>
                        <li>
                            <h3>Melhores Cidades do Estado</h3>
                            <ul>
                                <li>
                                    <a href="#">
                                        <span class="pos">1°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Morumbi</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#">
                                        <span class="pos">2°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Santa Mônica</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#">
                                        <span class="pos">3°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Tabajaras</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#">
                                        <span class="pos">4°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Tibery</span>
                                    </a>
                                </li>
                            </ul>
                        </li>
                        <li>
                            <h3>Piores Cidades do Estado</h3>
                            <ul>
                                <li>
                                    <a href="#">
                                        <span class="pos">1°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Morumbi</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#">
                                        <span class="pos">2°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Santa Mônica</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#">
                                        <span class="pos">3°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Tabajaras</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#">
                                        <span class="pos">4°</span>
                                        <span class="points">5.480</span>
                                        <span class="city">Tibery</span>
                                    </a>
                                </li>
                            </ul>
                        </li>
                    </ul>
                </div>
            </section>
            <!--/.contentHeader-->

            <section class="panel">
                <nav class="primary">
                    <ul>
                        <li class="active">
                            <a href="javacript;;">
                                Todas Solicitações
                                <span>(5)</span>
                            </a>
                        </li>
                        <li>
                            <a href="javacript;;">
                                Cultura e Educação
                                <span>(10)</span>
                            </a>
                        </li>
                        <li>
                            <a href="javacript;;">
                                Esporte e Lazer
                                <span>(9)</span>
                            </a>
                        </li>
                        <li>
                            <a href="javacript;;">
                                Meio Ambiente
                                <span>(5)</span>
                            </a>
                        </li>
                        <li>
                            <a href="javacript;;">
                                Transporte
                                <span>(10)</span>
                            </a>
                        </li>
                        <li>
                            <a href="javacript;;">
                                Saúde
                                <span>(5)</span>
                            </a>
                        </li>
                        <li>
                            <a href="javacript;;">
                                Segurança
                                <span>(7)</span>
                            </a>
                        </li>
                        <li>
                            <a href="javacript;;">
                                Urbanismo
                                <span>(9)</span>
                            </a>
                        </li>
                    </ul>
                </nav>
                <!--/.primary-->

                <div class="wrapContent">
                    <article>
                        <header>
                            <fieldset class="miniSearch">
                                <label for="solicitacao">Buscar Solicitação</label>
                                <input type="text" id="solicitacao" class="txtField">

                                <button class="orange">Buscar</button>
                            </fieldset>

                            <nav class="filter">
                                <h2>Filtrar:</h2>
                                <ul>
                                    <li class="btOrange">
                                        <a href="#">Todas</a>
                                    </li>
                                    <li class="btWhite">
                                        <a href="#">Solicitações Abertas</a>
                                    </li>
                                    <li class="btWhite">
                                        <a href="#">Solicitações Finalizadas</a>
                                    </li>
                                </ul>
                            </nav>
                        </header>

                        <iframe frameborder="0" scrolling="no" marginheight="0" marginwidth="0" src="https://maps.google.com/maps?f=q&amp;source=s_q&amp;hl=en&amp;geocode=&amp;q=uberlandia&amp;aq=&amp;sll=37.0625,-95.677068&amp;sspn=40.409448,86.572266&amp;t=m&amp;ie=UTF8&amp;hq=&amp;hnear=Uberl%C3%A2ndia+-+Minas+Gerais,+Brazil&amp;ll=-18.911305,-48.262192&amp;spn=0.011814,0.021136&amp;z=14&amp;output=embed"></iframe>

                        <ul class="requests">
                            <li>
                                <span class="category">
                                    <span class="pos">01</span>
                                    <a href="/categoriaDetalhe">
                                        Categoria: <strong>Meio Ambiente</strong>
                                    </a>
                                </span>
                                <span class="thumb">
                                    <a href="/categoriaDetalhe">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <span class="text">
                                    <a href="/categoriaDetalhe">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                    </a>
                                </span>
                                <span class="footer">
                                    <a href="/categoriaDetalhe">Bairro Morumbi - Uberlândia</a>
                                    <span class="btOrange">
                                        <a href="/categoriaDetalhe">Finalizado</a>
                                    </span>
                                </span>
                            </li>
                            <li>
                                <span class="category">
                                    <span class="pos">01</span>
                                    <a href="/categoriaDetalhe">
                                        Categoria: <strong>Meio Ambiente</strong>
                                    </a>
                                </span>
                                <span class="thumb">
                                    <a href="/categoriaDetalhe">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <span class="text">
                                    <a href="/categoriaDetalhe">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                    </a>
                                </span>
                                <span class="footer">
                                    <a href="/categoriaDetalhe">Bairro Morumbi - Uberlândia</a>
                                    <span class="btOrange">
                                        <a href="/categoriaDetalhe">Finalizado</a>
                                    </span>
                                </span>
                            </li>
                            <li>
                                <span class="category">
                                    <span class="pos">01</span>
                                    <a href="/categoriaDetalhe">
                                        Categoria:
                                        <strong>Meio Ambiente</strong>
                                    </a>
                                </span>
                                <span class="thumb">
                                    <a href="/categoriaDetalhe">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <span class="text">
                                    <a href="/categoriaDetalhe">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                    </a>
                                </span>
                                <span class="footer">
                                    <a href="/categoriaDetalhe">Bairro Morumbi - Uberlândia</a>
                                    <span class="btOrange">
                                        <a href="/categoriaDetalhe">Finalizado</a>
                                    </span>
                                </span>
                            </li>
                            <li>
                                <span class="category">
                                    <span class="pos">01</span>
                                    <a href="/categoriaDetalhe">
                                        Categoria:
                                        <strong>Meio Ambiente</strong>
                                    </a>
                                </span>
                                <span class="thumb">
                                    <a href="/categoriaDetalhe">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <span class="text">
                                    <a href="/categoriaDetalhe">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                    </a>
                                </span>
                                <span class="footer">
                                    <a href="/categoriaDetalhe">Bairro Morumbi - Uberlândia</a>
                                    <span class="btOrange">
                                        <a href="/categoriaDetalhe">Finalizado</a>
                                    </span>
                                </span>
                            </li>
                            <li>
                                <span class="category">
                                    <span class="pos">01</span>
                                    <a href="/categoriaDetalhe">
                                        Categoria:
                                        <strong>Meio Ambiente</strong>
                                    </a>
                                </span>
                                <span class="thumb">
                                    <a href="/categoriaDetalhe">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <span class="text">
                                    <a href="/categoriaDetalhe">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                    </a>
                                </span>
                                <span class="footer">
                                    <a href="/categoriaDetalhe">Bairro Morumbi - Uberlândia</a>
                                    <span class="btOrange">
                                        <a href="/categoriaDetalhe">Finalizado</a>
                                    </span>
                                </span>
                            </li>
                            <li>
                                <span class="category">
                                    <span class="pos">01</span>
                                    <a href="/categoriaDetalhe">
                                        Categoria:
                                        <strong>Meio Ambiente</strong>
                                    </a>
                                </span>
                                <span class="thumb">
                                    <a href="/categoriaDetalhe">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <span class="text">
                                    <a href="/categoriaDetalhe">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                    </a>
                                </span>
                                <span class="footer">
                                    <a href="/categoriaDetalhe">Bairro Morumbi - Uberlândia</a>
                                    <span class="btOrange">
                                        <a href="/categoriaDetalhe">Finalizado</a>
                                    </span>
                                </span>
                            </li>
                            <li>
                                <span class="category">
                                    <span class="pos">01</span>
                                    <a href="/categoriaDetalhe">
                                        Categoria:
                                        <strong>Meio Ambiente</strong>
                                    </a>
                                </span>
                                <span class="thumb">
                                    <a href="/categoriaDetalhe">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <span class="text">
                                    <a href="/categoriaDetalhe">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                    </a>
                                </span>
                                <span class="footer">
                                    <a href="/categoriaDetalhe">Bairro Morumbi - Uberlândia</a>
                                    <span class="btOrange">
                                        <a href="/categoriaDetalhe">Finalizado</a>
                                    </span>
                                </span>
                            </li>
                            <li>
                                <span class="category">
                                    <span class="pos">01</span>
                                    <a href="/categoriaDetalhe">
                                        Categoria:
                                        <strong>Meio Ambiente</strong>
                                    </a>
                                </span>
                                <span class="thumb">
                                    <a href="/categoriaDetalhe">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <span class="text">
                                    <a href="/categoriaDetalhe">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                    </a>
                                </span>
                                <span class="footer">
                                    <a href="/categoriaDetalhe">Bairro Morumbi - Uberlândia</a>
                                    <span class="btOrange">
                                        <a href="/categoriaDetalhe">Finalizado</a>
                                    </span>
                                </span>
                            </li>
                            <li>
                                <span class="category">
                                    <span class="pos">01</span>
                                    <a href="/categoriaDetalhe">
                                        Categoria:
                                        <strong>Meio Ambiente</strong>
                                    </a>
                                </span>
                                <span class="thumb">
                                    <a href="/categoriaDetalhe">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <span class="text">
                                    <a href="/categoriaDetalhe">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                                    </a>
                                </span>
                                <span class="footer">
                                    <a href="/categoriaDetalhe">Bairro Morumbi - Uberlândia</a>
                                    <span class="btOrange">
                                        <a href="/categoriaDetalhe">Finalizado</a>
                                    </span>
                                </span>
                            </li>
                        </ul>
                    </article>
                </div>
                <!--/.wrapContent-->
            </section>
            <!--/.panel-->

            <section class="blockBoxes">
                
                <div class="blockBox">
                    
                    <article class="box greyBox">
                        <h2>
                            <span>Bairros com Solicitações:</span>
                            Menos Atendidas pela Prefeitura
                        </h2>

                        <ul class="classificated">
                            <li>
                                <ul>
                                    <li>
                                        <a href="#">
                                            <span class="pos">1°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Morumbi</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">2°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Santa Mônica</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">3°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Tabajaras</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">4°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Tibery</span>
                                        </a>
                                    </li>
                                </ul>
                            </li>
                            <li>
                                <ul>
                                    <li>
                                        <a href="#">
                                            <span class="pos">1°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Morumbi</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">2°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Santa Mônica</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">3°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Tabajaras</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">4°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Tibery</span>
                                        </a>
                                    </li>
                                </ul>
                            </li>
                        </ul>
                        <!--/.classificated-->
                    </article>
                    <!--/.box-->

                    <article class="box greyBox">
                        <h2>
                            <span>Bairros com Solicitações:</span>
                            Menos Atendidas pela Prefeitura
                        </h2>

                        <ul class="classificated">
                            <li>
                                <ul>
                                    <li>
                                        <a href="#">
                                            <span class="pos">1°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Morumbi</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">2°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Santa Mônica</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">3°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Tabajaras</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">4°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Tibery</span>
                                        </a>
                                    </li>
                                </ul>
                            </li>
                            <li>
                                <ul>
                                    <li>
                                        <a href="#">
                                            <span class="pos">1°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Morumbi</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">2°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Santa Mônica</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">3°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Tabajaras</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">4°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Tibery</span>
                                        </a>
                                    </li>
                                </ul>
                            </li>
                        </ul>
                    </article>
                    <!--/.box-->

                    <article class="box greyBox">
                        <h2>
                            <span>Bairros com Solicitações:</span>
                            Menos Atendidas pela Prefeitura
                        </h2>

                        <ul class="classificated">
                            <li>
                                <ul>
                                    <li>
                                        <a href="#">
                                            <span class="pos">1°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Morumbi</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">2°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Santa Mônica</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">3°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Tabajaras</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">4°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Tibery</span>
                                        </a>
                                    </li>
                                </ul>
                            </li>
                            <li>
                                <ul>
                                    <li>
                                        <a href="#">
                                            <span class="pos">1°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Morumbi</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">2°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Santa Mônica</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">3°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Tabajaras</span>
                                        </a>
                                    </li>
                                    <li>
                                        <a href="#">
                                            <span class="pos">4°</span>
                                            <span class="points">5.480</span>
                                            <span class="city">Tibery</span>
                                        </a>
                                    </li>
                                </ul>
                            </li>
                        </ul>
                    </article>
                    <!--/.box-->

                    <article class="box greyBox">
                        <h2>Solicitações com Mais Apoio</h2>

                        <ul class="requestFull">
                            <li>
                                <span class="thumb">
                                    <a href="#">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <h2>
                                    <a href="#">Título da Solicitação Enviada</a>
                                </h2>
                                <span class="text">
                                    <a href="#">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry
                                    </a>
                                </span>
                            </li>
                            <li>
                                <span class="thumb">
                                    <a href="#">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <h2>
                                    <a href="#">Título da Solicitação Enviada</a>
                                </h2>
                                <span class="text">
                                    <a href="#">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry
                                    </a>
                                </span>
                            </li>
                            <li>
                                <span class="thumb">
                                    <a href="#">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <h2>
                                    <a href="#">Título da Solicitação Enviada</a>
                                </h2>
                                <span class="text">
                                    <a href="#">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry
                                    </a>
                                </span>
                            </li>
                        </ul>
                    </article>
                    <!--/.box-->

                    <article class="box greyBox">
                        <h2>Últimas Solicitações</h2>

                        <ul class="requestFull">
                            <li>
                                <span class="thumb">
                                    <a href="#">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <h2>
                                    <a href="#">Título da Solicitação Enviada</a>
                                </h2>
                                <span class="text">
                                    <a href="#">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry
                                    </a>
                                </span>
                            </li>
                            <li>
                                <span class="thumb">
                                    <a href="#">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <h2>
                                    <a href="#">Título da Solicitação Enviada</a>
                                </h2>
                                <span class="text">
                                    <a href="#">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry
                                    </a>
                                </span>
                            </li>
                            <li>
                                <span class="thumb">
                                    <a href="#">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <h2>
                                    <a href="#">Título da Solicitação Enviada</a>
                                </h2>
                                <span class="text">
                                    <a href="#">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry
                                    </a>
                                </span>
                            </li>
                        </ul>
                    </article>
                    <!--/.box-->

                    <article class="box greyBox">
                        <h2>Últimos Comentários</h2>

                        <ul class="requestFull">
                            <li>
                                <span class="thumb">
                                    <a href="#">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <h2>
                                    <a href="#">Título da Solicitação Enviada</a>
                                </h2>
                                <span class="text">
                                    <a href="#">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry
                                    </a>
                                </span>
                            </li>
                            <li>
                                <span class="thumb">
                                    <a href="#">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <h2>
                                    <a href="#">Título da Solicitação Enviada</a>
                                </h2>
                                <span class="text">
                                    <a href="#">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry
                                    </a>
                                </span>
                            </li>
                            <li>
                                <span class="thumb">
                                    <a href="#">
                                        <img src="images/sample/articleHome.jpg" alt="">
                                    </a>
                                </span>
                                <h2>
                                    <a href="#">Título da Solicitação Enviada</a>
                                </h2>
                                <span class="text">
                                    <a href="#">
                                        Lorem Ipsum is simply dummy text of the printing and typesetting industry
                                    </a>
                                </span>
                            </li>
                        </ul>
                    </article>
                    <!--/.box-->
                    
                </div>
                <!--/.blockbox-->
                
            </section>
            <!--/.blockboxes-->

            <ul class="banners list3">
                <li>
                    <a href="http://google.com.br">
                        <img src="images/sample/banner.jpg" alt="">
                    </a>
                </li>
                <li>
                    <a href="http://google.com.br">
                        <img src="images/sample/banner.jpg" alt="">
                    </a>
                </li>
                <li>
                    <a href="http://google.com.br">
                        <img src="images/sample/banner.jpg" alt="">
                    </a>
                </li>
            </ul>
            <!--/.banners-->

            <div class="greyBox wrapSlider">
                <h2>Últimas Fotos Publicadas</h2>
                <div class="flexslider">
                    <ul class="slides">
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                    </ul>
                </div>
                <!--/.flexslider-->
            </div>
            <!--/.greyBox-->

            <div class="greyBox wrapSlider right">
                <h2>Últimos Vídeos Publicados</h2>
                <div class="flexslider">
                    <ul class="slides">
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <img src="images/sample/articleHome.jpg" alt="">
                            </a>
                        </li>
                    </ul>
                </div>
                <!--/.flexslider-->
            </div>
            <!--/.greyBox-->

            <div class="newsletterPanel">
                <h2>Deseja ficar por dento das solicitações da sua cidade?</h2>

                <fieldset>
                    <label>Assine a Newsletter de Uberlândia/MG</label>
                    <input type="text" value="" placeholder="Digite seu e-mail" class="txtField">
                    <button class="orange">Cadastrar</button>
                </fieldset>

                <ul class="social">
                    <li class="rss">
                        <a href="#" rel="external">
                            <span>RSS/Feed</span> Uberlândia
                        </a>
                    </li>
                    <li class="twitter">
                        <a href="#" rel="external">
                            <span>Twitter</span> Uberlândia
                        </a>
                    </li>
                </ul>
                <!--/.social-->
            </div>
            <!--/.newsletterPanel-->
        
        </div>
        <!--/.wrap-->

        <?php include('includes/footer.php'); ?>
        
    </form>
    
    <script>
    $(window).load(function(){
        $('.flexslider').flexslider({
            animation: 'slide',
            animationLoop: false,
            controlNav: false,
            itemWidth: 211,
            itemMargin: 8, // ???
            minItems: 1
        });
    });
    </script>
    
</body>
</html>
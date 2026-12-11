<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="Comparador.aspx.cs" Inherits="Comparador" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <link rel="stylesheet" type="text/css" href="css/application.css" />
    <script type="text/javascript" language="javascript" src="Scripts/jquery.ui.datepicker-pt-BR.js"></script>
    <script type="text/javascript" language="javascript" src='Scripts/Comparador.js?v=<asp:literal runat="server" ID="ltrComparadorJs" />'></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content">
            <article>
                <% //<uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" /> %>
                <header>
                    <h1>
                        Comparador</h1>
                </header>
                <p>
                    O proje to tramita em regime de prioridade e será analisado em caráter conclusivo
                    pelas comissões de Ciência e Tecnologia, Comunicação e Informática; de Minas e Energia;
                    de Finanças e Tributação; e de Constituição e Justiça e de Cidadania. Nemo enim
                    ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur
                    magni dolores eos qui ratione voluptatem sequi nesciunt.</p>
                <fieldset class="simpleForm comparison">
                    <ul>
                        <li>
                            <label>
                                Comparação por:</label>
                            <select class="txtField" id="comparator">
                                <option value="estado">Estado</option>
                                <option value="cidade">Cidade</option>
                                <option value="bairro">Bairro</option>
                            </select>
                        </li>
                        <li>
                            <label>
                                Período:</label>
                            <input type="text" class="txtField" readonly="readonly" id="from" />
                            <input type="text" class="txtField" readonly="readonly" id="to" />
                        </li>
                        <li>
                            <label>
                                Estado:</label>
                            <select class="txtField" id="state-select">
                                <option>Minas Gerais</option>
                                <option>Goiânia</option>
                                <option>São Paulo</option>
                            </select>
                        </li>
                        <li id="citySelect">
                            <label>
                                Cidade:</label>
                            <select class="txtField" id="city-select">
                                <option value="">Selecione</option>
                            </select>
                        </li>
                        <li id="neighborhoodSelect">
                            <label>
                                Bairro:</label>
                            <select class="txtField" id="neighborhood-select">
                                <option value="">Selecione</option>
                            </select>
                        </li>
                        <li>
                            <button class="orange" id="addComparison">
                                Inserir</button>
                        </li>
                    </ul>
                </fieldset>
                <div class="blockBox singleLine comparison" id="tabs">
                </div>
            </article>
        </section>
        <br />
        <br />
        <br />
        <br />
        <br />
    </div>
</asp:Content>

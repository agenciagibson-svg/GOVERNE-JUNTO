<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="PainelPrefeitura.aspx.cs" Inherits="PainelUsuario" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <% //<uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" /> %>
                <!--/.city-->
                <ul class="breadcrumb">
                    <li><a runat="server" href="~/Default.aspx">Página Inicial</a> > </li>
                    <li><strong>Como Funciona</strong></li>
                </ul>
                <header>
                    <h1>
                        Painel da Prefeitura</h1>
                </header>
                <p>
                   Caro órgão público, bem-vindo. Este é um espaço exclusivo onde o Poder Executivo terá a oportunidade de se aproximar da população de seu município, suprindo suas necessidades de informação.
                   Aqui é o lugar onde o órgão irá encontrar e ter a oportunidade de responder as solicitações abertas, como: denúncias, críticas, sugestões e requerimentos, dando mais credibilidade ao seu Governo e assim conquistar a aprovação constante do seu eleitorado.</p>
                <p>
                    Nas respostas a serem enviadas, o OSUberlandia proporciona a possibilidade do envio de arquivos, como a anexagem de imagens e vídeos complementares à resposta. 
                    Após o envio da resposta o usuário receberá, de imediato, um e-mail informando sobre o retorno da Prefeitura. 
                </p>
                <p>
                Ressaltamos a importância da Prefeitura retornar a solicitação da população, sendo que a ausência de resposta poderá, a critério dos usuários, implicar no comprometimento da imagem do órgão público.
                </p>
                <div class="pendency">
                    <h3>
                        Pendências</h3>
                    <ul class="userInteraction">
                        <li class="support"><a runat="server" href="~/ComplementarCadastro.aspx">Seu cadastro
                            não está completo! <span>Clique aqui!</span></a></li>
                    </ul>
                </div>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

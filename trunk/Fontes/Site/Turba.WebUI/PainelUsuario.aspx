<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="PainelUsuario.aspx.cs" Inherits="PainelUsuario" %>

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
                        Painel do Usuário</h1>
                </header>
                <p>
                    Bem-vindo ao lugar onde você, cidadão, tem voz ativa nas decisões de sua cidade.
                    Este é o ambiente no portal em que você irá interagir com o Poder Executivo do seu
                    município, podendo registrar e acompanhar suas solicitações, sejam elas requerimentos,
                    críticas, denúncias, sugestões e pedidos de informação.
                </p>
                <p>
                    Em suas solicitações você poderá anexar arquivos, fotos e vídeos que julgar importantes
                    como complemento do seu contato. As solicitações enviadas serão encaminhadas imediatamente
                    à Prefeitura de sua cidade, sendo que a resposta da solicitação será enviada por
                    e-mail e poderá ser visualizada no menu “Minhas solicitações”.
                </p>
                <p>
                    Para abrir uma solicitação, <a id="A1" runat="server" href="~/CadastrarSolicitacao.aspx">
                        <span>Clique aqui!</span></a>
                </p>
                <div class="pendency">
                    <h3>
                        Pendências</h3>
                    <ul class="userInteraction">
                        <li class="support"><a runat="server" href="~/ComplementarCadastro.aspx" id="btnCadastro">Seu cadastro
                            não está completo! <span>Clique aqui!</span></a></li>
                        <li class="notSupport"><a runat="server" href="~/AreaInteresse.aspx" id ="btnAreaInteresse">Escolha suas áreas
                            de interesse. <span>Clique aqui!</span></a></li>
                        <li class="notSupport"><a id="btMinhasSolicicitacoes" runat="server" href="~/MinhasSolicitacoes.aspx">Minhas Solicitações <span>Clique aqui!</span></a></li>
                    </ul>
                </div>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

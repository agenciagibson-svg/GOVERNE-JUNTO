<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PainelUsuario.ascx.cs"
    Inherits="Includes_PainelUsuario" %>
<section class="filter">
    <article>
        <h2>
            Painel do usuário</h2>
        <ul class="nav">
            <li><a runat="server" href="~/CadastrarSolicitacao.aspx">Nova Solicitação</a></li>
            <li><a runat="server" href="~/MinhasSolicitacoes.aspx">Minhas Solicitações</a></li>
            <!--li><a runat="server" href="~/MinhasSolicitacoesInteresse.aspx">Solicitações do Meu Interesse</a></li-->
            <li><a runat="server" href="~/ComplementarCadastro.aspx">Editar Perfil</a></li>
            <li><a runat="server" id="lnkMinhaAgenda" href="~/Calendario.aspx">Minha Agenda</a></li>
            <li><a runat="server" href="~/AreaInteresse.aspx">Grupos de Interesse</a></li>
            <li runat="server" visible="false" id="liListarConhecimentos"><a runat="server" href="~/ListarConhecimentos.aspx">Base de Conhecimentos</a></li>
            <li><a runat="server" href="~/Termodeuso.aspx">Termo de Uso</a></li>
            <li runat="server" id="lnkAlterarSenha"><a runat="server" href="~/AlterarSenha.aspx">Alterar Senha</a></li>
            <li><a runat="server" href="~/Sair.aspx">Sair</a></li>
        </ul>
    </article>
</section>
<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PainelAdmin.ascx.cs" Inherits="Includes_PainelAdmin" %>
<section class="filter">
    <article>
        <h2>
            Painel Administrativo</h2>
        <ul class="nav">
            <li><a href="~/ListarSolicitacoesAdmin.aspx" runat="server" id="linkListaSolicitacao" >Listagem de Solicitações</a></li>
            <li><a href="~/SolicitacoesAprovacao.aspx" runat="server" id="linkSolicitacoesAprovacao">Solicitações Pendentes</a></li>
            <li><a href="~/ListarPoliticos.aspx" runat="server" id="linkListarPoliticos">Área de Políticos</a></li>
            <li><a href="~/ListarAssessores.aspx" runat="server" id="linkListarAssessores">Área de Assessores</a></li>
            <li><a href="~/ListarDestaques.aspx" runat="server" id="linkListarDestaques">Listar Destaques</a></li>
            <li><a href="~/ListarGrupos.aspx" runat="server" id="linkListarGrupos">Listar Grupos</a></li>
            <li><a href="~/CadastrarConhecimento.aspx" runat="server" id="linkCadastrarConhecimento">Cadastrar Conhecimentos</a></li>
            <li><a href="~/ListarUsuarios.aspx" runat="server" id="linkListarUsuarios">Listagem de Usuários</a></li>
            <li><a href="~/Sair.aspx">Sair</a></li>
        </ul>
    </article>
</section>
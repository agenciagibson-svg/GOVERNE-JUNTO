<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="CadastrarTreinamento.aspx.cs" Inherits="CadastrarTreinamento" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <link rel="stylesheet" href="Css/jquery-ui-1.10.1.custom.css" />

    <script type="text/javascript" src="Scripts/jquery.maskedinput-1.1.4.pack.js"></script>
    <script type="text/javascript" src="Scripts/jquery-ui-1.10.1.custom.js"></script>
    <script type="text/javascript" src="Scripts/jquery.ui.datepicker-pt-BR.js"></script>
    <style>
        #horarios label
        {
            display: inline;
        }

        #horarios span
        {
            vertical-align: middle;
        }

        .contentHeader.wrapContent section.content article table td
        {
            padding: 5px 0;
        }

        .contentHeader.wrapContent section.content article table th, .contentHeader.wrapContent section.content article table td
        {
            padding: 0.4em;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <ul class="breadcrumb">
                    <li><a id="A1" runat="server" href="~/Default.aspx">Página Inicial</a></li>
                    <li><strong>Cadastrar Treinamento</strong></li>
                </ul>
                <header>
                    <h1>Cadastrar Treinamento</h1>
                </header>

                <asp:Repeater ID="rptTreinamentos" runat="server">
                    <HeaderTemplate>
                        <table>
                            <tr>
                                <th>ID</th>
                                <th>Dt. Treinamento</th>
                                <th>Horário</th>
                                <th>&nbsp;</th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr class="<%# ((Container).ItemIndex%2==0?"":"odd") %>">
                            <td data-tid="<%# Eval("IdTreinamento") %>"><%# Eval("IdTreinamento") %></td>
                            <td><%# Eval("DtTreinamento", "{0:dd/MM/yyyy}") %></td>
                            <td><%# Eval("TreinamentoConfiguracaoHorario_Tb.DsHora") %></td>
                            <td>
                                <button type="button" class="orange btOrange btn-cancelar">Cancelar</button></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>

                <fieldset class="simpleForm criarSolicitacao criarDestaque create">
                    <legend>&nbsp;</legend>
                    <ul>
                        <li class="multiLines">
                            <span class="block letters3">
                                <label>
                                    Data do Treinamento(*):</label>
                                <input type="text" id="txtDtTreinamento" readonly="true" runat="server" class="txtField campo-data" />
                            </span>
                        </li>
                        <li class="multiLines horarios">
                            <label>
                                Horário do Treinamento (*):</label>
                            <div id="horarios">
                                <asp:Repeater ID="rptHorarios" runat="server">
                                    <ItemTemplate>
                                        <label>
                                            <input name="radIdHorario" <%# ((Turba.DAO.Treinamento.Horario)Container.DataItem).FlDisponivel ? "" : "disabled='disabled'" %> type="radio" value="<%# Eval("IdTreinamentoConfiguracaoHorario") %>" /><span>&nbsp;<%# Eval("DsHora") %></span>
                                        </label>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </li>
                        <li class="multiLines participantes">
                            <span class="block letters3">
                                <label>
                                    Nome (*):</label>
                                <input type="text" class="txtField participante-nome" id="txtNome" runat="server" maxlength="50" />
                            </span>
                            <span class="block letters3">
                                <label>
                                    E-mail (*):</label>
                                <input type="text" class="txtField participante-email" id="txtEmail" runat="server" maxlength="50" />
                            </span>
                            <span class="block letters3">
                                <label>
                                    Remover:</label>
                                <button type="button" class="orange btOrange participante-remover">Remover</button>
                            </span>
                        </li>
                        <li class="multiLines">
                            <span class="block letters3">
                                <button type="button" class="orange btOrange" id="btnAdicionarParticipante">Adicionar participante</button>
                            </span>
                        </li>
                    </ul>
                    <button id="btnSalvar" class="orange">Salvar</button>
                </fieldset>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
    <script type="text/javascript" src="Scripts/CadastrarTreinamento.js"></script>
</asp:Content>
<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ListarAtividadesPendentes.aspx.cs"
    Inherits="ListarAtividadesPendentes" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () { });
        function AtualizarAtividade(idAtividade, flStatusAtividade, el) {
            ExecutaFuncao("CalendarioEdit.aspx/AtualizarStatusAtividade",
            {
                "idAtividade": idAtividade,
                "flStatusSolicitacao": flStatusAtividade
            }, function (retorno) {
                if (retorno == "") {
                    alert((flStatusAtividade == 2 ? "Aceito" : "Recusado") + " com sucesso.");
                    $(el).parent().parent().remove();
                } else {
                    alert(retorno);
                }
            });
        }
    </script>
    <style type="text/css">
        .tblAtividades td button { float: left; }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <ul class="breadcrumb">
                    <li><a id="A1" runat="server" href="~/Default.aspx">Página Inicial</a> > </li>
                    <li><strong>Como Funciona</strong></li>
                </ul>
                <header>
                    <h1>
                        Atividades</h1>
                </header>
                <p>
                    Listagem das atividades para a qual você foi convidado.
                </p>
                <!--
                <fieldset class="simpleForm orderTable">
                    <ul>
                        <li>
                            <label>
                                ID/Nome</label>
                            <input type="text" class="txtField" id="txtNome" runat="server" />
                        </li>
                        <li>
                            <label>
                                Vereador
                            </label>
                            <input type="text" class="txtField" id="txtVereador" runat="server" />
                        </li>
                    </ul>
                    <button id="btnFiltrar" runat="server" type="button" class="orange">
                        Filtrar</button>
                </fieldset>
                -->
                <asp:Repeater ID="rptAtividades" runat="server" OnItemDataBound="rptAtividades_ItemDataBound">
                    <HeaderTemplate>
                        <uc1:BarraPaginacaoUC ID="BarraPaginacaoUC" runat="server" />
                        <table class="tblAtividades">
                            <tr>
                                <th>
                                    ID
                                </th>
                                <th>
                                    Título
                                </th>
                                <th>
                                    Data
                                </th>
                                <th>
                                    Ação
                                </th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr<%# ((Container.ItemIndex % 2 == 1)?"":" class=\"odd\"") %>>
                            <td><a href="Calendario.aspx"><%# Eval("IdUsuarioAtividade") %></a></td>
                            <td><%# Eval("Solicitacao_Tb.DsTituloSolicitacao") %></td>
                            <td><%# Eval("Solicitacao_Tb.DataInicio", "{0:dd/MM/yyyy}") %></td>
                            <td>
                                <button type="button" runat="server" id="btnAceitar" class="orange">Aceitar</button>
                                <button type="button" runat="server" id="btnRejeitar" class="orange">Recusar</button>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                        <uc1:BarraPaginacaoUC ID="BarraPaginacaoUC1" runat="server" />
                    </FooterTemplate>
                </asp:Repeater>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

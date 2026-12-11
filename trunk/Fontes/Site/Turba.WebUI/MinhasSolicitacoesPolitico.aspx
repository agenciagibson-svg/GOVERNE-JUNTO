<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="MinhasSolicitacoesPolitico.aspx.cs"
    Inherits="MinhasSolicitacoesPolitico" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <!--
    <script src="Scripts/Utilitario.js?v=<asp:literal runat="server" ID="ltrUtilitarioJs" />" type="text/javascript"></script>
    <script src="Scripts/MinhasSolicitacoes.js?v=<asp:literal runat="server" ID="ltrMinhasSolicitacoesJs" />" type="text/javascript"></script>
    -->
    <script type="text/javascript" src="Scripts/jquery.maskedinput-1.1.4.pack.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("input[mask]").each(function () { $(this).mask($(this).attr("mask")); });
            $("#btnFiltrar").click(function () {
                var codigo = $("#txtTitulo").val();
                var situacao = $("#ddlSituacao option:selected").val();
                var segmento = $("#ddlSegmento option:selected").val();
                var assessor = $("#ddlAssessores option:selected").val();
                var dtInicio = $("#txtDataInicio").val();
                var dtTermino = $("#txtDataTermino").val();
                RepopularGrid("titulo=" + codigo + "&situacao=" + situacao + "&segmento=" + segmento + "&assessor=" + assessor + "&dtInicio=" + dtInicio + "&dtTermino=" + dtTermino);
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <ul class="breadcrumb">
                    <li><a href="/">Página Inicial</a> > </li>
                    <li><strong>Como Funciona</strong></li>
                </ul>
                <asp:Image ID="imgFotoPolitico" runat="server" Width="150" Height="150" Style="float: left;
                    margin: 0 20px 20px 0;" />
                <div class="dados-politico" style="float: left;">
                    <h3>
                        <asp:Literal ID="ltrNomePolitico" runat="server" /></h3>
                    <strong>Vereador</strong> >
                    <asp:Literal ID="ltrNomeCidade" runat="server" /><br />
                    <!--Posição no Ranking: <asp:Literal ID="ltrPosicaoRanking" runat="server" /><br />-->
                    <!--Popularidade: 1000<br />-->
                    <!--Quantidade Solicitações com apoio: <asp:Literal ID="ltrQtSolicitacoesApoio" runat="server" />-->
                </div>
                <fieldset class="simpleForm orderTable">
                    <ul>
                        <li>
                            <label>
                                Título ou Código</label>
                            <input type="text" class="txtField" id="txtTitulo" runat="server" />
                        </li>
                        <li>
                            <label>
                                Situação
                            </label>
                            <select class="txtField" id="ddlSituacao" runat="server">
                                <option value="">Todas</option>
                                <option value="1">Aberta</option>
                                <option value="2">Encaminhada</option>
                                <option value="3">Visualizda</option>
                                <option value="4">Respondida</option>
                                <option value="5">Não respondida</option>
                                <option value="6">Cancelada</option>
                            </select>
                        </li>
                        <li>
                            <label>
                                Segmento</label>
                            <select class="txtField" id="ddlSegmento" runat="server">
                                <option selected="selected" value="">Todos</option>
                            </select>
                        </li>
                        <li>
                            <label>
                                Assessor</label>
                            <select class="txtField" id="ddlAssessores" runat="server">
                                <option selected="selected" value="">Todos</option>
                            </select>
                        </li>
                        <li>
                            <label>
                                Dt. Início</label>
                            <input type="text" class="txtField" id="txtDataInicio" mask="99/99/9999" runat="server" />
                        </li>
                        <li>
                            <label>
                                Dt. Término</label>
                            <input type="text" class="txtField" id="txtDataTermino" mask="99/99/9999" runat="server" />
                        </li>
                    </ul>
                    <button id="btnFiltrar" runat="server" type="button" class="orange">
                        Filtrar</button>
                </fieldset>
                <!--/.simpleForm-->
                <asp:Repeater ID="rptMinhasSolicitacoes" runat="server" OnItemDataBound="rptMinhasSolicitacoes_ItemDataBound">
                    <HeaderTemplate>
                        <uc1:BarraPaginacaoUC ID="BarraPaginacaoUC" runat="server" />
                        <table>
                            <tr>
                                <th>
                                    ID
                                </th>
                                <th>
                                    Título
                                </th>
                                <th>
                                    Tipo de Solicitação
                                </th>
                                <th>
                                    Assessor
                                </th>
                                <th>
                                    Dt. Abertura
                                </th>
                                <th>
                                    Dt. Encerramento
                                </th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr<%# ((Container.ItemIndex % 2 == 1)?"":" class=\"odd\"") %>>
                            <td>
                                <%# Eval("IdSolicitacao")%>
                            </td>
                            <td>
                                <asp:Literal ID="ltrLinkSolicitacao" runat="server"></asp:Literal>
                            </td>
                            <td>
                                <%# Eval("DsTipoSolicitacao")%>
                            </td>
                            <td>
                                <%# Eval("DsNomeSolicitante") %>
                            </td>
                            <td id="trDtCadastro" runat="server">
                                <%# Eval("DtCadastro", "{0:dd/MM/yyyy}")%>
                            </td>
                            <td>
                                <asp:Literal ID="ltrDtEncerramento" runat="server" />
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
        <!--/.content-->
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

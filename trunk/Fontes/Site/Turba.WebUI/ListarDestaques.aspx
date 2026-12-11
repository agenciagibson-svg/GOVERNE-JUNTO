<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.master" CodeFile="ListarDestaques.aspx.cs"
    Inherits="ListarDestaques" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script src='Scripts/Utilitario.js?v=<asp:literal runat="server" ID="ltrUtilitarioJs" />'
        type="text/javascript"></script>
        <script type="text/javascript" src="Scripts/jquery.maskedinput-1.1.4.pack.js"></script>
        <script type="text/javascript" src="Scripts/ListarDestaques.js"></script>
    <script type="text/javascript" src="Scripts/jquery-ui-1.10.1.custom.js"></script>
    <link rel="stylesheet" href="Css/jquery-ui-1.10.1.custom.css" media="screen" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <%--<uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" />--%>
                <ul class="breadcrumb">
                    <li><a href="/">Página Inicial</a> > </li>
                    <li><strong>Como Funciona</strong></li>
                </ul>
                <h1>
                    Listagem de Destaques</h1>
                    <a class="confirmar-cadastro" href="CadastrarDestaque.aspx" style="color: #FFF;">Cadastrar Destaque</a>
                <fieldset class="simpleForm orderTable">
                    <ul>
                        <li>
                            <label>
                                Código/Título/Link</label>
                            <input type="text" class="txtField" id="txtBusca" runat="server" />
                        </li>
                        <li>
                            <label>
                                Data Início</label>
                            <input type="text" class="txtField campo-data" id="txtDtEntrada" runat="server" />
                        </li>
                        <li>
                            <label>
                                Data Termino</label>
                            <input type="text" class="txtField campo-data" id="txtDtSaida" runat="server" />
                        </li>
                        <li>
                            <label>
                                Estado
                            </label>
                            <select class="txtField" id="ddlEstado" runat="server">
                            </select>
                        </li>
                        <li>
                            <label>
                                Cidade</label>
                            <select class="txtField" id="ddlCidade" runat="server">
                                <option selected="selected" value="">Selecione um estado primeiro</option>
                            </select>
                        </li>
                    </ul>
                    <button id="btnFiltrar" runat="server" type="button" class="orange">
                        Filtrar</button>
                </fieldset>
                <asp:Repeater ID="rptDestaques" runat="server">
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
                                    Dt. Entrada
                                </th>
                                <th>
                                    Dt. Saída
                                </th>
                                <th>
                                    Cidade
                                </th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr<%# ((Container.ItemIndex % 2 == 1)?"":" class=\"odd\"") %>>
                            <td>
                                <%# Eval("IdDestaque")%>
                            </td>
                            <td>
                                <a href='CadastrarDestaque.aspx?id=<%# Eval("IdDestaque") %>'><%# Eval("DsTitulo") %></a>
                            </td>
                            <td>
                                <%# Eval("DtEntrada")%>
                            </td>
                            <td>
                                <%# Eval("DtSaida")%>
                            </td>
                            <td>
                                <%# Eval("Cidade_Tb.DsNome")%>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                        <uc1:BarraPaginacaoUC ID="BarraPaginacaoUC" runat="server" />
                    </FooterTemplate>
                </asp:Repeater>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
        <!--/.content-->
    </div>
</asp:Content>

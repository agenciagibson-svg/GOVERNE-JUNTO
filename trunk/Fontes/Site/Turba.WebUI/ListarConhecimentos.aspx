<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ListarConhecimentos.aspx.cs"
    Inherits="ListarConhecimentos" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">


    <script src="Scripts/jquery.maskedinput-1.1.4.pack.js"></script>
    <script src='Scripts/ListarNoticias.js?v=<asp:literal runat="server" ID="ltrListarNoticiasJs" />'></script>
    <script type="text/javascript" src="Scripts/jquery-ui-1.10.1.custom.js"></script>
    <link rel="stylesheet" href="Css/jquery-ui-1.10.1.custom.css" media="screen" />
    <script type="text/javascript" src="Scripts/jquery.ui.datepicker-pt-BR.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" />
                <ul class="breadcrumb">
                    <li><a href="/">Página Inicial</a> > </li>
                    <li><strong>Como Funciona</strong></li>
                </ul>
                <h1>Conhecimentos</h1>
                <p>
                    Todas os conhecimentos cadastradas no site.
                </p>
                <a class="confirmar-cadastro" href="CadastrarConhecimento.aspx" style="color: #FFF;">Cadastrar
                    Conhecimento</a>
                <fieldset class="simpleForm orderTable formFilterNoticias">
                    <ul>
                        <li>
                            <label>
                                Título</label>
                            <input type="text" class="txtField" id="txtTitulo" runat="server" />
                        </li>
                        <li>
                            <label>
                                De
                            </label>
                            <input type="text" class="txtField txtCalenderField" id="txtDe" runat="server" />
                        </li>
                        <li>
                            <label>
                                Até</label>
                            <input type="text" class="txtField txtCalenderField" id="txtAte" runat="server" />
                        </li>
                        <li>
                            <label>
                                Cidade</label>
                            <select class="txtField" size="1" id="ddlCidade" runat="server">
                                <option value="">Selecione uma cidade</option>
                            </select>
                        </li>
                    </ul>
                    <button id="btnFiltrar" runat="server" type="button" class="orange">
                        Filtrar</button>
                </fieldset>
                <asp:Repeater ID="rptNoticias" runat="server">
                    <HeaderTemplate>
                        <uc1:BarraPaginacaoUC ID="BarraPaginacaoUC" runat="server" />
                        <table>
                            <tr>
                                <th>ID
                                </th>
                                <th>Título
                                </th>
                                <th>Cidade
                                </th>
                                <th>Cadastro
                                </th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr<%# ((Container.ItemIndex % 2 == 1)?"":" class=\"odd\"") %>>
                            <td>
                                <%# Eval("IdNoticia")%>
                            </td>
                            <td>
                                <a href='CadastrarConhecimento.aspx?id=<%# Eval("IdNoticia") %>'>
                                    <%# Eval("DsTituloNoticia")%>
                                </a>
                            </td>
                            <td>
                                <span>
                                    <%# Eval("Cidade_Tb.DsNome")%>
                                    /
                                    <%# Eval("Cidade_Tb.UF_Tb.CdUF") %>
                                </span>
                            </td>
                            <td>
                                <%# Eval("DtCadastro")%>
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

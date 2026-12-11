<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="SolicitacoesAprovacao.aspx.cs"
    Inherits="SolicitacoesAprovacao" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script src="Scripts/Utilitario.js?v=<asp:literal runat="server" ID="ltrUtilitarioJs" />" type="text/javascript"></script>
    <script type="text/javascript" src="Scripts/SolicitacoesAprovacao.js?v=<asp:literal runat="server" ID="ltrSolicitacoesAprovacaoJs" />"></script>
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
                <h1>
                    Solicitações Pendente de Aprovação</h1>
                <p>
                    Cadastros que foram realizados por usuário e que aguardam aprovação da administração
                    do site para que ele seja listado para a prefeitura correspondente.</p>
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
                    </ul>
                    <button id="btnFiltrar" runat="server" type="button" class="orange">
                        Filtrar</button>
                </fieldset>
                <asp:Repeater ID="rptMinhasSolicitacoes" runat="server">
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
                                    Segmento
                                </th>
                                <th>
                                    Local
                                </th>
                                <th>
                                    Cadastro
                                </th>
                                <th colspan=2>
                                    Ação
                                </th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr<%# ((Container.ItemIndex % 2 == 1)?"":" class=\"odd\"") %>>
                            <td>
                                <%# Eval("IdSolicitacao")%>
                            </td>
                            <td>
                                <a target="_blank" href="<%# Eval("DsUrlAmigavel") %>">
                                    <%# Eval("DsTituloSolicitacao")%>
                                </a>
                            </td>
                            <td>
                                <%# Eval("DsTipoSolicitacao")%>
                            </td>
                            <td>
                                <span>
                                    <%# Eval("DsNomeCidade")%>
                                    /
                                    <%# Eval("CdUF")%></span>
                            </td>
                            <td>
                                <%# Eval("DtCadastro")%>
                            </td>
                            <td>
                                <button type="button" class="orange" onclick="aprovarSolicitacao(<%# Eval("IdSolicitacao") %>, true, this); return false;">Aprovar</button>
                            </td>
                            <td>
                                <button type="button" class="orange" onclick="aprovarSolicitacao(<%# Eval("IdSolicitacao") %>, false, this); return false;">Reprovar</button>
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

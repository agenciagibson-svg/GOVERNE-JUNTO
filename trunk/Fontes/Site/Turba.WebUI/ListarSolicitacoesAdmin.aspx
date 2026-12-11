<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ListarSolicitacoesAdmin.aspx.cs"
    Inherits="ListarSolicitacoesAdmin" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script src='Scripts/Utilitario.js?v=<asp:literal runat="server" ID="ltrUtilitarioJs" />' type="text/javascript"></script>
    <script src='Scripts/ListarSolicitacoesAdmin.js?v=<asp:literal runat="server" ID="ltrSolicitacoesAdminJs" />' type="text/javascript"></script>
    <script type="text/javascript">
            
    </script>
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
                    Listagem de Solicitações</h1>
                <fieldset class="simpleForm orderTable">
                    <ul>
                        <li>
                            <label>
                                Título ou Código</label>
                            <input type="text" class="txtField" id="txtTitulo" runat="server"/>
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
                    <button id="btnFiltrar" runat="server" type="button" class="orange">Filtrar</button>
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
                                    Local
                                </th>
                                <th>
                                    Cadastro
                                </th>
                                <th>
                                    Última Interação
                                </th>
                                <th>
                                    Situação
                                </th>
                                <th>
                                    Ações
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
                                <span>
                                    <%# Eval("DsNomeCidade")%>
                                    /
                                    <%# Eval("CdUF")%></span>
                            </td>
                            <td>
                                <%# Eval("DtCadastro")%>
                            </td>
                            <td>
                                <%# Eval("DtUltimaInteracao")%>
                            </td>
                            <td>
                                <%# Eval("DsStatusSolicitacao")%>
                            </td>
                            <td>
                                <button id="btnCancelarSolicitacao" runat="server" class="orange" type="button">Cancelar Solicitação</button>
                                <button id="btnPublicarFacebook" runat="server" class="orange" type="button">Publicar Facebook</button>
<%--                                <button class="orange" type="button" onclick="location.href='EditarSolicitacao.aspx?id=<%# Eval("IdSolicitacao") %>';">Editar Solicitação</button>--%>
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
        <!--/.content-->
    </div>
</asp:Content>

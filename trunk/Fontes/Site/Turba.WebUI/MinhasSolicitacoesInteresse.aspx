<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="MinhasSolicitacoesInteresse.aspx.cs" Inherits="MinhasSolicitacoesInteresse" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" Runat="Server">
    <script src="Scripts/Utilitario.js?v=<asp:literal runat="server" ID="ltrUtilitarioJs" />" type="text/javascript"></script>
    <script src="Scripts/MinhasSolicitacoesInteresse.js?v=<asp:literal runat="server" ID="ltrMinhasSolicitacoesInteresseJs" />" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <%--<uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" />--%>
                <ul class="breadcrumb">
                    <li><a href="/">Página Inicial</a> > </li>
                    <li><strong>Solicitações do Meu Interesse</strong></li>
                </ul>
                <h1>
                    Solicitações do Meu Interesse
                </h1>
                <p>O OSUberlandia te proporciona à busca de solicitações que mais lhe dizem respeito referentes ao bairro aonde você reside. Para isso, preencha os campos abaixo e informe-se sobre as melhorias que estão sendo requeridas.</p>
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
                                Estado</label>
                                <select class="txtField" id="ddlEstado" runat="server">
									<option selected="selected" value="">Todos</option>
							    </select>	
                        </li>
                        <li>
                            <label>
                                Cidade</label>
                                <select class="txtField" id="ddlCidade" runat="server">
									<option selected="selected" value="">Todas</option>
							    </select>	
                        </li>
                        <li>
                            <label>
                                Bairro</label>
                                <select class="txtField" id="ddlBairro" runat="server">
									<option selected="selected" value="">Todos</option>
							    </select>	
                        </li>
                    </ul>
                    <button id="btnFiltrar" runat="server" type="button" class="orange">Filtrar</button>
                </fieldset>
                <!--/.simpleForm-->
                <asp:Repeater ID="rptMinhasSolicitacoesInteresse" runat="server">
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
                                <!--<th>
                                    Qtd. Apoio
                                </th>
                                <th>
                                    Qtd. Não Apoio
                                </th>-->
                                <th>
                                    Situação
                                </th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr<%# ((Container.ItemIndex % 2 == 1)?"":" class=\"odd\"") %>>
                            <td>
                                <%# Eval("IdSolicitacao")%>
                            </td>
                            <td>
                                <a target="_blank" href="<%# Eval("DsUrlAmigavel") %>"><%# Eval("DsTituloSolicitacao")%>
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
                            <!--<td>
                                <%# Eval("QtApoioPositivo")%>
                            </td>
                            <td>
                                <%# Eval("QtApoioNegativo")%>
                            </td>-->
                            <td>
                                <%# Eval("DsStatusSolicitacao")%>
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


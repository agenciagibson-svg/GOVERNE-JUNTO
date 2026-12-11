<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ListarUsuarios.aspx.cs"
    Inherits="ListarUsuarios" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <link rel="Stylesheet" href="Css/jquery-ui-1.10.1.custom.css" />
    <script type="text/javascript" src="Scripts/jquery-ui-1.10.1.custom.js"></script>
    <script src="Scripts/jquery.maskedinput-1.1.4.pack.js" type="text/javascript"></script>
    <script type="text/javascript" src="Scripts/ListarUsuarios.js"></script>
    <script src="Scripts/Utilitario.js" type="text/javascript"></script>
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
                <fieldset class="simpleForm orderTable listagemUsuarios">
                    <ul>
                        <li>
                            <label>
                                Login/CPF/Apelido/E-mail</label>
                            <input type="text" class="txtField" id="txtStrBusca" runat="server" />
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
                        <li>
                            <label>
                                Cadastro De</label>
                            <input type="text" class="datepicker txtField" id="txtDe" />
                        </li>
                        <li>
                            <label>
                                Cadastro Até</label>
                            <input type="text" class="datepicker txtField" id="txtAte" />
                        </li>
                        <li>
                            <label>
                                Tipo Usuário</label>
                            <select class="txtField" id="ddlTipoLogin" runat="server">
                                <option value="">Selecione um Tipo de Usuário</option>
                                <option value="A">Administrador</option>
                                <option value="C">Usuário Comum</option>
                                <option value="P">Usuário Prefeitura</option>
                            </select>
                        </li>
                    </ul>
                    <button id="btnFiltrar" runat="server" type="button" class="orange">
                        Filtrar</button>
                </fieldset>
                <asp:Repeater ID="rptUsuarios" runat="server" OnItemDataBound="rptUsuarios_ItemDataBound">
                    <HeaderTemplate>
                        <uc1:BarraPaginacaoUC ID="BarraPaginacaoUC" runat="server" />
                        <table>
                            <tr>
                                <th>
                                    ID
                                </th>
                                <th>
                                    Nome / Apelido
                                </th>
                                <th>
                                    E-mail
                                </th>
                                <th>
                                    Cidade / Estado
                                </th>
                                <th>
                                    Cadastro
                                </th>
                                <th>
                                    Tipo Usuário
                                </th>
                                <th>
                                    Ação
                                </th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr<%# ((Container.ItemIndex % 2 == 1)?"":" class=\"odd\"") %>>
                            <td>
                                <a href="<%# Eval("DsUrlAmigavel") %>">
                                    <%# Eval("IdUsuario")%>
                                </a>
                            </td>
                            <td>
                                <a href="PerfilUsuario.aspx?id=<%# Eval("IdUsuario") %>"><asp:Literal ID="ltrDsNome" runat="server" /></a>
                            </td>
                            <td>
                                <%# Eval("DsEmail") %>
                            </td>
                            <td>
                                <span>
                                    <%# Eval("Cidade_Tb3.DsNome") %>
                                    <br />
                                    <%# Eval("Cidade_Tb3.Uf_Tb.DsUf") %>
                            </td>
                            <td>
                                <%# Eval("DtCadastro") %>
                            </td>
                            <td>
                                <asp:Literal ID="ltrTipoUsuario" runat="server" />
                            </td>
                            <td>
                                <button class="orange desativarUsuario" ID="btnAtivarUsuario" runat="server"></button>
                                <%--<button type="button" class="orange" onclick="location.href='CadastrarAssessor.aspx?id=<%# Eval("IdUsuario") %>';">Assessor</button>--%>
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

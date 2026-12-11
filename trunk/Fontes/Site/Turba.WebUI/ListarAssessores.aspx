<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ListarAssessores.aspx.cs"
    Inherits="ListarAssessores" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
<script type="text/javascript" src="Scripts/ListarAssessores.js"></script>
    <script type="text/javascript">
        $(document).ready(function () { });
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
                <h1>
                    Listagem de Assessores</h1>
                <p>
                    Página que lista todos os assessores do usuário político.</p>
                <a class="confirmar-cadastro" href="CadastrarAssessor.aspx" style="color: #FFF;">Cadastrar
                    Assessor</a>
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
                <asp:Repeater ID="rptUsuarios" runat="server" OnItemDataBound="rptUsuarios_ItemDataBound">
                    <HeaderTemplate>
                        <uc1:BarraPaginacaoUC ID="BarraPaginacaoUC" runat="server" />
                        <table>
                            <tr>
                                <th>ID</th>
                                <th>Nome</th>
                                <th>E-mail</th>
                                <th>Vereador</th>
                                <th>Ação</th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr<%# ((Container.ItemIndex % 2 == 1)?"":" class=\"odd\"") %>>
                            <td><a href="<%# Eval("DsUrlAmigavel") %>"><%# Eval("IdUsuario") %></a></td>
                            <td><%# Eval("DsNome") %></td>
                            <td><%# Eval("DsEmail") %></td>
                            <td><%# Eval("UsuarioPolitico_Tb_Assessor.Usuario_Tb.DsNome")%></td>
                            <td><button type="button" onclick="location.href='CadastrarAssessor.aspx?id=<%# Eval("IdUsuario") %>';" class="orange">Editar</button></td>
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

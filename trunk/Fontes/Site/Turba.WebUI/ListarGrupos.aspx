<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ListarGrupos.aspx.cs"
    Inherits="ListarGrupos" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script type="text/javascript" src="Scripts/jquery.maskedinput-1.1.4.pack.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#txtDtCriacao").mask("99/99/9999");
            $("#btnFiltrar").click(function (evento) {
                evento.preventDefault();
                var dsNome = $("#txtNomeGrupo").val();
                var dtCriacao = $("#txtDtCriacao").val();
                var idUsuarioCriacao = $("#ddlUsuarioCriacao option:selected").val();
                var idUsuarioPolitico = $("#ddlUsuarioPolitico option:selected").val();
                RepopularGrid("nomegupor=" + dsNome + "&dtCriacao=" + dtCriacao + "&idUsuarioCriacao=" + idUsuarioCriacao + "&idUsuarioPolitico=" + idUsuarioPolitico);
            });
        });
    </script>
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
                    Grupos</h1>
                <p>
                    Todas os grupos cadastrados no site.</p>
                <a class="confirmar-cadastro" href="CadastrarGrupo.aspx" style="color: #FFF;">Cadastrar
                    Grupo</a>
                <fieldset class="simpleForm orderTable">
                    <ul>
                        <li>
                            <label>
                                Nome Grupo</label>
                            <input type="text" class="txtField" id="txtNomeGrupo" runat="server" />
                        </li>
                        <li>
                            <label>
                                Dt. Criação
                            </label>
                            <input type="text" class="txtField txtCalenderField" id="txtDtCriacao" runat="server" />
                        </li>
                        <li>
                            <label>
                                Criado Por:</label>
                            <select id="ddlUsuarioCriacao" runat="server" class="txtField">
                                <option value="">Selecione um Usuário</option>
                            </select>
                        </li>
                        <li>
                            <label>
                                Político:</label>
                            <select id="ddlUsuarioPolitico" runat="server" class="txtField">
                                <option value="">Selecione um Político</option>
                            </select>
                        </li>
                    </ul>
                    <button id="btnFiltrar" runat="server" type="button" class="orange">
                        Filtrar</button>
                </fieldset>
                <asp:Repeater ID="rptGrid" runat="server">
                    <HeaderTemplate>
                        <uc1:BarraPaginacaoUC ID="BarraPaginacaoUC" runat="server" />
                        <table>
                            <tr>
                                <!--th>
                                    <input class="mastercheck" type="checkbox" data-master="check" data-childclass="sub-check" />
                                </th-->
                                <th>
                                    ID
                                </th>
                                <th>
                                    Nome
                                </th>
                                <th>
                                    Criado Por
                                </th>
                                <th>
                                    Político
                                </th>
                                <th>
                                    Qtd. Pessoas
                                </th>
                                <th>
                                    Ações
                                </th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr<%# ((Container.ItemIndex % 2 == 1)?"":" class=\"odd\"") %>>
                            <!--td>
                                <input class="sub-check" data-masterclass="mastercheck" type="checkbox" data-id="<%# Eval("IdGrupoEleitor") %>" />
                            </td-->
                            <td><%# Eval("IdGrupoEleitor") %></td>
                            <td>
                                <a href='CadastrarGrupo.aspx?id=<%# Eval("IdGrupoEleitor") %>'>
                                    <%# Eval("DsNome") %>
                                </a>
                            </td>
                            <td><%# Eval("DsNomeCriador")%></td>
                            <td><%# Eval("DsNomeUsuarioPolitico")%></td>
                            <td><%# Eval("QtdEleitores")%></td>
                            <td><button class="orange" type="button" onclick="location.href='ListarEleitores.aspx?gid=<%# Eval("IdGrupoEleitor") %>';">Eleitores</button></td>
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

<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="MeusAssessores.aspx.cs"
    Inherits="MeusAssessores" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
<script type="text/javascript" src="Scripts/MeusAssessores.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(document).on("click", "#btnFiltrar", function (evt) {
                evt.preventDefault();
                var nomeAssessor = $("#txtNome").val();
                RepopularGrid("dsNome="+nomeAssessor);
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
                <h1>
                    Listagem de Assessores</h1>
                <p>
                    Página que lista todos os assessores do usuário político.</p>
                <a class="confirmar-cadastro" href="CadastroAssessor.aspx" style="color: #FFF;">Cadastrar
                    Assessor</a>
                <fieldset class="simpleForm orderTable">
                    <ul>
                        <li>
                            <label>
                                ID/Nome</label>
                            <input type="text" class="txtField" id="txtNome" runat="server" />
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
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr<%# ((Container.ItemIndex % 2 == 1)?"":" class=\"odd\"") %>>
                            <td><a href="<%# Eval("DsUrlAmigavel") %>"><%# Eval("IdUsuario") %></a></td>
                            <td><%# Eval("DsNome") %></td>
                            <td><%# Eval("DsEmail") %></td>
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

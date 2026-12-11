<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ListarEleitores.aspx.cs" Inherits="ListarEleitores" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $(document).on("click", "#btnFiltrar", function (evt) {
                evt.preventDefault();
                var id = $("#txtIdEleitor").val();
                var nome = $("#txtNome").val();
                var email = $("#txtEmail").val();
                RepopularGrid("idEleitor=" + id + "&nome=" + nome + "&email=" + email);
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
                <h1>Eleitores</h1>
                <p>
                    Todas os eleitores cadastrados no grupo
                    <asp:Literal ID="ltrNomeGrupo" runat="server">Arroz Doce</asp:Literal>
                </p>
                <a class="confirmar-cadastro" href='CadastrarEleitor.aspx?gid=<asp:Literal ID="ltrGid" runat="server"/>' style="color: #FFF;">Cadastrar
                    Eleitor</a>
                <fieldset class="simpleForm orderTable">
                    <ul>
                        <li>
                            <label>
                                ID</label>
                            <input type="text" class="txtField" id="txtIdEleitor" />
                        </li>
                        <li>
                            <label>
                                Nome</label>
                            <input type="text" class="txtField" id="txtNome" />
                        </li>
                        <li>
                            <label>
                                E-mail
                            </label>
                            <input type="text" class="txtField" id="txtEmail" />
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
                                <th>ID
                                </th>
                                <th>Nome
                                </th>
                                <th>E-mail
                                </th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr<%# ((Container.ItemIndex % 2 == 1)?"":" class=\"odd\"") %>>
                            <td><%# Eval("IdEleitor") %></td>
                            <td>
                                <a href='CadastrarEleitor.aspx?id=<%# Eval("IdEleitor") %>&gid=<%# Eval("IdGruposEleitor") %>'>
                                    <%# Eval("DsNome") %>
                                </a>
                            </td>
                            <td><%# Eval("DsEmail")%></td>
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

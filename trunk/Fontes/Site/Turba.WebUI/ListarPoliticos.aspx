<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ListarPoliticos.aspx.cs"
    Inherits="ListarPoliticos" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<%@ Register Src="Includes/BarraPaginacaoUC.ascx" TagName="BarraPaginacaoUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#btnFiltrar").bind("click", function (evt) {
                var strBusca = $("#txtStrBusca").val();
                var estado = $("#ddlEstado option:selected").val();
                var cidade = $("#ddlCidade option:selected").val();

                RepopularGrid("strBusca=" + strBusca + "&estado=" + estado + "&cidade=" + cidade);

            });

            $("#ddlEstado").change(function () {
                $("#ddlCidade option").remove();

                if ($.trim($(this).val()) != "") {
                    $("#ddlCidade").append($("<option/>").val("").text("Selecione uma cidade"));
                    exibeAjaxLoader();
                    ExecutaFuncao(PegarEnderecoPagina() + "/RecuperaCidades", { "CdUF": $(this).val() }, function (retorno) {
                        for (i in retorno) {
                            $("#ddlCidade").append(
                            $("<option/>").val(retorno[i].Id).text(retorno[i].Nome));
                        }
                        ocultaAjaxLoader();
                    });
                } else {
                    $("#ddlCidade").append($("<option/>").val("").text("Escolha um estado primeiro"));
                }

            });

        });
    </script>
    <link rel="canonical" href="" />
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
                    Listagem de Políticos</h1>
                <p>
                    Página que lista todos os usuários do tipo político.</p>
                <a class="confirmar-cadastro" href="CadastrarPolitico.aspx" style="color: #FFF;">Cadastrar
                    Político</a>
                <fieldset class="simpleForm orderTable listagemUsuarios">
                    <ul>
                        <li>
                            <label>
                                ID/Nome</label>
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
                                    E-mail / Tipo de Login
                                </th>
                                <th>
                                    Cidade / Estado
                                </th>
                                <th>
                                    Cadastro
                                </th>
                                <th>
                                    Partido
                                </th>
                                <!--th>
                                    Ação
                                </th-->
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr<%# ((Container.ItemIndex % 2 == 1)?"":" class=\"odd\"") %>>
                            <td>
                                <a href="<%# Eval("DsurlAmigavel") %>">
                                    <%# Eval("Usuario_Tb.IdUsuario") %>
                                </a>
                            </td>
                            <td>
                                <a href="CadastrarPolitico.aspx?id=<%# Eval("IdUsuarioPolitico") %>"><%# Eval("Usuario_Tb.DsNome") %></a>
                            </td>
                            <td>
                                <%# Eval("Usuario_Tb.DsEmail")%>
                                <br />
                                <asp:Literal ID="ltrTipoLogin" runat="server" />
                            </td>
                            <td>
                                <span>
                                    <%# Eval("Usuario_Tb.Cidade_Tb3.DsNome")%>
                                    <br />
                                    <%# Eval("Usuario_Tb.Cidade_Tb3.Uf_Tb.DsUf")%>
                                    </span>
                            </td>
                            <td>
                                <%# Eval("Usuario_Tb.DtCadastro")%>
                            </td>
                            <td>
                                <a href="javascript: void(0);" data-idpartido="<%# Eval("IdPartidoPolitico") %>">
                                    <%# Eval("PartidoPolitico_Tb.DsSigla") %>
                                </a>
                            </td>
                            <!--td>
                                <button class="orange desativarUsuario" ID="btnAtivarUsuario" runat="server"></button>

                            </td-->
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

<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="CadastrarGrupo.aspx.cs" Inherits="CadastrarGrupo" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
        <script type="text/javascript">
            $(document).ready(function () {
                $("#btnSalvar").click(function (evento) {
                    evento.preventDefault();
                    if ($("#txtNomeGrupo").val() == "") {
                        Turba.alerta("Nome do grupo não pode ser vazio.");
                        return;
                    }
                    ExecutaFuncao(PegarEnderecoPagina() + "/Salvar",
                    {
                        "idGrupo":idGrupo,
                        "dsNome":$("#txtNomeGrupo").val()
                    }, function (resposta) {
                        if (resposta == "") {
                            Turba.alerta("Salvo com sucesso.");
                            location.href = 'ListarGrupos.aspx';
                        } else {
                            Turba.alerta(resposta);
                        }
                    });
                });
            });
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <header>
                    <h1>
                        Cadastro de Grupos</h1>
                </header>
                <fieldset class="simpleForm create criarSolicitacao criarDestaque">
                    <ul>
                        <li class="halfMidle">
                            <label>
                                Nome:</label>
                            <input id="txtNomeGrupo" class="txtField" type="text" maxlength="200" runat="server" />
                        </li>
                    </ul>
                    <ul>
                        <li>
                            <button id="btnSalvar" class="orange noMarginLeft">
                                Salvar</button>
                        </li>
                    </ul>
                </fieldset>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>
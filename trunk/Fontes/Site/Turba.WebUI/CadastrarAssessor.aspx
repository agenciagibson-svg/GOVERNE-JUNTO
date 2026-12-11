<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="CadastrarAssessor.aspx.cs"
    Inherits="CadastrarAssessor" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
<script type="text/javascript" src="Scripts/CadastrarAssessor.js"></script>
<script type="text/javascript">
    $(document).ready(function () { });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <ul class="breadcrumb">
                    <li><a id="A1" runat="server" href="~/Default.aspx">Página Inicial</a></li>
                    <li><strong></strong></li>
                </ul>
                <header>
                    <h1>
                        Associar Assessores</h1>
                </header>
                <fieldset class="simpleForm criarSolicitacao criarDestaque create">
                    <ul>
                        <li class="halfMidle">
                            <label>
                                Estado (*):</label>
                            <asp:DropDownList ToolTip="O estado de onde o vereador atua" ID="ddlEstado" runat="server"
                                CssClass="txtField" DataTextField="DsUF" DataValueField="CdUF" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Cidade (*):</label>
                            <asp:DropDownList ToolTip="A cidade de onde o vereador atua" ID="ddlCidade" runat="server"
                            CssClass="txtField" DataTextField="DsNome" DataValueField="IdCidade">
                                    <asp:ListItem Value="">Selecione um estado primeiro</asp:ListItem>
                                </asp:DropDownList>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Vereador (*):</label>
                            <asp:DropDownList ToolTip=" O estado da cidade natal do político" ID="ddlVereador" runat="server"
                            CssClass="txtField" DataTextField="DsNome" DataValueField="IdUsuarioPolitico">
                                    <asp:ListItem Value="">Selecione uma cidade primeiro</asp:ListItem>
                                </asp:DropDownList> 
                        </li>
                    </ul>
                        <button id="btnSalvar" class="orange">Salvar</button>
                </fieldset>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

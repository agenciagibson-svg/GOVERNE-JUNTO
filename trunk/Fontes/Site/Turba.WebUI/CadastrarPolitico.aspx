<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="CadastrarPolitico.aspx.cs"
    Inherits="CadastrarPolitico" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <link rel="stylesheet" href="Css/jquery-ui-1.10.1.custom.css" />
    <script type="text/javascript" src="Scripts/jquery-ui-1.10.1.custom.js"></script>
    <script type="text/javascript" src='Scripts/CadastrarPolitico.js?v=<asp:Literal ID="ltrVCadastrarPoliticoJs" runat="server" />'></script>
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
                        Cadastro de Políticos</h1>
                </header>
                <fieldset class="simpleForm criarSolicitacao criarDestaque create">
                    <ul>
                        <li class="halfMidle">
                            <label>
                                Nome do Usuário (*):</label>
                            <input title="O nome do usuário já existente para transformar em político" id="txtNomeUsuario"
                                class="txtField" type="text" maxlength="200" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                E-mail (*):</label>
                            <input title="O e-mail do usuário selecionado" id="txtEmail" readonly="true" class="txtField"
                                type="text" maxlength="500" runat="server" />
                        </li>
                        <li class="halfMidle" style="display: none;">
                            <label>
                                ID (*):</label>
                            <input title="A id do usuário selecionado" id="txtId" readonly="true" class="txtField"
                                type="text" maxlength="10" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Partido Político (*):</label>
                            <input title='O nome e sigla do partido político ao qual este usuário será "afiliado"'
                                id="txtPartidoPolitico" class="txtField" type="text" maxlength="500" runat="server" />
                        </li>
                        <li class="halfMidle" style="display: none;">
                            <label>
                                ID Partido Político (*):</label>
                            <input title="O ID do partido político selecionado" id="txtIdPartidoPolitico" readonly="true"
                                class="txtField" type="text" maxlength="10" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Prefeitura (*):</label>
                            <input title="O nome da Prefeitura que o político atua" id="txtPrefeitura" class="txtField"
                                type="text" maxlength="500" runat="server" />
                        </li>
                        <li class="halfMidle" style="display: none;">
                            <label>
                                ID Prefeitura (*):</label>
                            <input title="O ID da prefeitura" id="txtIdPrefeitura" readonly="true" class="txtField"
                                type="text" maxlength="10" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Site Pessoal:</label>
                            <input title="O endereço do site pessoal do político" id="txtSitePessoal" class="txtField"
                                type="text" maxlength="250" runat="server" />
                        </li>
                    </ul>
                    <h2>
                        Naturalidade</h2>
                    <ul>
                        <li class="halfMidle">
                            <label>
                                Estado (*):</label>
                            <asp:DropDownList ToolTip="O estado da cidade natal do político" ID="ddlEstado" runat="server"
                                CssClass="txtField" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Cidade Natal (*):</label>
                            <asp:DropDownList ToolTip="A cidade natal do político" ID="ddlCidade" runat="server"
                                CssClass="txtField" />
                        </li>
                    </ul>
                    <h2>
                        Escritório(s) Político
                        <img alt="" title="Adicionar novo campo de telefone" class="com-tooltip" src="Images/Icons/Add-16.png"
                            style="cursor: pointer;" onclick="return addNewCampoEscritorio();" /></h2>
                    <ul id="ulEscritorioPolitico">
                        <asp:Repeater ID="rptEscritorioPolitico" runat="server">
                            <ItemTemplate>
                                <li class="halfMidle">
                                    <label>
                                        Endereço:</label>
                                    <input title="Endereço do Escritório Político" class="txtField escritorioField" value="<%# Eval("DsEndereco") %>"
                                        data-idescritorio="<%# Eval("IdEscritorioPolitico") %>" type="text" maxlength="250" />
                                    <img src="Images/Icons/Delete-16.png" class="imgRemoverTelefone" />
                                </li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                    <h2>
                        Gabinete(s)
                        <img alt="" title="Adicionar novo campo de telefone" class="com-tooltip" src="Images/Icons/Add-16.png"
                            style="cursor: pointer;" onclick="return addNewCampoGabinete();" /></h2>
                    <ul id="ulGabinete">
                        <asp:Repeater ID="rptGabinete" runat="server">
                            <ItemTemplate>
                                <li class="halfMidle">
                                    <label>
                                        Endereço:</label>
                                    <input title="Endereço do gabinete do político" class="txtField gabineteField" value="<%# Eval("DsEndereco") %>"
                                        data-idgabinete="<%# Eval("IdGabinetePolitico") %>" type="text" maxlength="250" />
                                    <img src="Images/Icons/Delete-16.png" class="imgRemoverTelefone" />
                                </li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                    <h2>
                        Telefones
                        <img alt="" title="Adicionar novo campo de telefone" class="com-tooltip" src="Images/Icons/Add-16.png"
                            style="cursor: pointer;" onclick="return addNewCampoTelefone();" /></h2>
                    <ul id="telefones">
                        <asp:Repeater ID="rptTelefones" runat="server">
                            <ItemTemplate>
                                <li class="halfMidle">
                                    <label>
                                        Telefone:</label>
                                    <input title="Telefone do político" class="txtField telefoneField" value="<%# Eval("NrTelefone") %>"
                                        data-idtel="<%# Eval("IdTelefonePolitico") %>" type="text" maxlength="25" />
                                    <img src="Images/Icons/Delete-16.png" class="imgRemoverTelefone" />
                                </li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                    <button id="btnSalvar" class="orange noMarginLeft">
                        Salvar</button>
                </fieldset>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

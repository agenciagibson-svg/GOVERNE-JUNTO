<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.master" CodeFile="CadastrarEleitor.aspx.cs" Inherits="CadastrarEleitor" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script type="text/javascript" src="Scripts/jquery.maskedinput-1.1.4.pack.js"></script>
    <script type="text/javascript">

        $(document).ready(function () {

            $("#txtCep").blur(function () {
                if ($(this).val() == "")
                    return;
                ExecutaFuncao("Utilitarios.asmx/RecuperaDadosCep", { cep: $(this).val() }, function (resposta) {
                    if (resposta.Status == 200) {
                        $("#txtEndereco").val(resposta.Data.TipoLogradouro + " " + resposta.Data.Logradouro);
                        $("#ddlEstado").val(resposta.Data.Uf);
                        var value = $("#ddlEstado").find("option:selected").val();
                        $("#ddlCidade option").remove();
                        if (value == "") {
                            $("#ddlCidade").append($("<option/>").val("").text("Selecione um estado primeiro"));
                        } else {
                            $("#ddlCidade").append($("<option/>").val("").text("Carregando..."));
                            ExecutaFuncao("Utilitarios.asmx/RecuperaCidades", { cdUf: value }, function (respostaDDLEstado) {
                                $("#ddlCidade option").remove();
                                $("#ddlCidade").append($("<option/>").val("").text("Selecione uma cidade"));
                                for (i in respostaDDLEstado)
                                    $("#ddlCidade").append($("<option/>").val(respostaDDLEstado[i].IdCidade).text(respostaDDLEstado[i].DsNome));
                                var idCidade = $("#ddlCidade option").filter(function () { return $(this).html() == resposta.Data.Cidade }).val();
                                $("#ddlCidade").val(idCidade);

                                $("#ddlBairro option").remove();
                                if (value == "") {
                                    $("#ddlBairro").append($("<option/>").val("").text("Selecione uma cidade"));
                                } else {
                                    $("#ddlBairro").append($("<option/>").val("").text("Carregando..."));
                                    ExecutaFuncao("Utilitarios.asmx/RecuperaBairros", { idCidade: idCidade }, function (respostaDLLCidade) {
                                        $("#ddlBairro option").remove();
                                        $("#ddlBairro").append($("<option/>").val("").text("Selecione um bairro"));
                                        for (i in respostaDLLCidade)
                                            $("#ddlBairro").append($("<option/>").val(respostaDLLCidade[i].IdBairro).text(respostaDLLCidade[i].DsNome));

                                        var idBairro = $("#ddlBairro option").filter(function () { return $(this).html() == resposta.Data.Bairro }).val();
                                        $("#ddlBairro").val(idBairro);
                                    });
                                }

                            });
                        }

                    }
                });
                $("#txtNumero").focus();
            });
            
            $(".campo-data").mask("99/99/9999");
            $(".campo-telefone").mask("(99) 9999-9999");
            $(".campo-cep").mask("99.999-999");

            BindCidades($("#ddlEstado"), $("#ddlCidade"));
            BindBairros($("#ddlCidade"), $("#ddlBairro"));

            $("#btnSalvar").click(function (evento) {
                evento.preventDefault();
                var obj = {
                    "idEleitor": idEleitor,
                    "idGrupo": $.QueryString()["gid"],
                    "dsNome": $("#txtNome").val(),
                    "dsEmail": $("#txtEmail").val(),
                    "dtNascimentoStr": ($("#txtDtNascimento").val() != "" ? $("#txtDtNascimento").val() : null),
                    "dsTelefone": ($("#txtTelefone").val() != "" ? $("#txtTelefone").val() : null),
                    "cdSexo": ($("#ddlSexo option:selected").val() != "" ? $("#ddlSexo option:selected").val() : null),
                    "dsCep": ($("#txtCep").val() != "" ? $("#txtCep").val() : null),
                    "cdUf": ($("#ddlEstado option:selected").val() != "" ? $("#ddlEstado option:selected").val() : null),
                    "idCidade": ($("#ddlCidade option:selected").val() != "" ? $("#ddlCidade option:selected").val() : null),
                    "idBairro": ($("#ddlBairro option:selected").val() != "" ? $("#ddlBairro option:selected").val() : null),
                    "dsEndereco": ($("#txtEndereco").val() != "" ? $("#txtEndereco").val() : null),
                    "dsNumero": ($("#txtNumero").val() != "" ? $("#txtNumero").val() : null),
                    "dsReferencia": ($("#txtReferencia").val() != "" ? $("#txtReferencia").val() : null)
                }

                if (obj.dsNome.length == 0) {
                    $("#txtNome").focus();
                    Turba.alerta("Preencha o campo nome.");
                    return;
                }

                if (obj.dsEmail.length == 0) {
                    $("#txtEmail").focus();
                    Turba.alerta("Preencha o campo e-mail");
                    return;
                }

                if (!ValidarEmail(obj.dsEmail)) {
                    $("#txtEmail").focus();
                    Turba.alerta("E-mail informado é inválido.");
                    return;
                }

                ExecutaFuncao(PegarEnderecoPagina() + "/Salvar", obj, function (resposta) {
                    if (resposta == "") {
                        Turba.alerta("Salvo com sucesso.");
                        location.href = 'ListarEleitores.aspx?gid='+$.QueryString()["gid"];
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
                        Cadastro de Eleitor</h1>
                </header>
                <fieldset class="simpleForm create criarSolicitacao criarDestaque">
                    <ul>
                        <li class="halfMidle">
                            <label>
                                Nome: (8)</label>
                            <input id="txtNome" class="txtField" type="text" maxlength="200" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                E-mail:</label>
                            <input id="txtEmail" class="txtField" type="text" maxlength="200" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Data Nascimento:</label>
                            <input id="txtDtNascimento" class="txtField campo-data" type="text" maxlength="200" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Telefone:</label>
                            <input id="txtTelefone" class="txtField campo-telefone" type="text" maxlength="200" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Sexo:</label>
                            <select id="ddlSexo" runat="server" class="txtField">
                                <option value="">Selecione</option>
                                <option value="M">Masculino</option>
                                <option value="F">Feminino</option>
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                CEP:</label>
                            <input id="txtCep" class="txtField campo-cep" type="text" maxlength="200" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Estado:</label>
                            <select id="ddlEstado" runat="server" class="txtField">
                                <option value="">Selecione um estado</option>
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Cidade:</label>
                            <select id="ddlCidade" runat="server" class="txtField">
                                <option value="">Selecione um estado primeiro</option>
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Bairro:</label>
                            <select id="ddlBairro" runat="server" class="txtField">
                                <option value="">Selecione uma cidade primeiro</option>
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Endereço:</label>
                            <input id="txtEndereco" class="txtField" type="text" maxlength="200" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Número:</label>
                            <input id="txtNumero" class="txtField" type="text" maxlength="200" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Referência:</label>
                            <input id="txtReferencia" class="txtField" type="text" maxlength="200" runat="server" />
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
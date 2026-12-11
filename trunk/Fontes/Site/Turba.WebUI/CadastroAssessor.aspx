<%@ Page MasterPageFile="~/Site.master" Language="C#" AutoEventWireup="true" CodeFile="CadastroAssessor.aspx.cs"
    Inherits="CadastroAssessor" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script type="text/javascript" src="Scripts/jquery.maskedinput-1.1.4.pack.js"></script>
    <script type="text/javascript" src="Scripts/CadastroAssessor.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#btnSalvar").click(Callback_BtnSalvar_Click);
        });

        function Callback_BtnSalvar_Click(evto) {
            evto.preventDefault();
            var nome = $("#txtNome").val();
            var email = $("#txtEmail").val();
            var senha = $("#txtSenha").val();
            var senhaConfirm = $("#txtSenhaConfirmacao").val();

            if (nome.length == 0) {
                $("#txtNome").focus();
                Turba.alerta("Preencha o campo nome.");
                return false;
            }
            if (email.length == 0) {
                $("#txtEmail").focus();
                Turba.alerta("Preencha o campo e-mail.");
                return false;
            }

            if (!ValidarEmail(email)) {
                $("#txtEmail").focus();
                Turba.alerta("Preencha o campo e-mail corretamente.");
                return false;
            }

            if (senha.length < 6) {
                $("#txtSenha").focus();
                Turba.alerta("Senha deve conter 6 caracteres.");
                return false;
            }

            if (senha != senhaConfirm) {
                $("#txtSenha").focus();
                Turba.alerta("Senhas digitadas não conferem.");
                return false;
            }

            if (ValidarForcaSenha(senha) < 2) {
                $("#txtSenha").focus();
                Turba.alerta("A senha deve conter pelo menos 6 caracteres sendo pelo menos 1 número e 1 letra.");
                return false;
            }

            if (!ValidarCPF($("#txtCpf").val())) {
                $("#txtCpf").focus();
                Turba.alerta("CPF inválido.\nCampo CPF é obrigatório!");
                return false;
            }

            var objGravar = {
                nome: $("#txtNome").val(),
                email: $("#txtEmail").val(),
                senha: $("#txtSenha").val(),
                senhaC: $("#txtSenhaConfirmacao").val(),
                rg: $("#txtRg").val(),
                cpf: $("#txtCpf").val(),
                dtNascimento: $("#txtDataNascimento").val(),
                telefone: $("#txtTelefone").val(),
                apelido: $("#txtApelido").val(),
                cep: $("#txtCep").val(),
                cdUf: ($("#ddlEstado option:selected").val() != "" ? $("#ddlEstado option:selected").val() : null),
                idCidade: ($("#ddlCidade option:selected").val() != "" ? $("#ddlCidade option:selected").val() : null),
                idBairro: ($("#ddlBairro option:selected").val() != "" ? $("#ddlBairro option:selected").val() : null),
                endereco: $("#txtEndereco").val(),
                numero: $("#txtNumero").val(),
                complemento: $("#txtComplemento").val()
            };

            ExecutaFuncao(PegarEnderecoPagina() + "/CadastrarAssessor", objGravar, function (resposta) {
                if (resposta.Status == 200) {
                    Turba.alerta("Assessor inserido com sucesso.");
                    $("form")[0].reset();
                } else {
                    Turba.alerta(resposta.Data);
                }
            });

        }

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
                <header>
                    <h1>Cadastrar Assessor</h1>
                </header>
                <fieldset class="simpleForm criarSolicitacao criarDestaque create">
                    <ul>
                        <li class="halfMidle multiLines"><span class="block letters2">
                            <label>
                                Nome: (*)</label>
                            <input id="txtNome" class="txtField" type="text" maxlength="200" runat="server" />
                        </span><span class="block letters2">
                            <label>
                                E-mail: (*)</label>
                            <input id="txtEmail" class="txtField" type="text" maxlength="200" runat="server" />
                        </span></li>
                        <li class="halfMidle multiLines"><span class="block letters2">
                            <label>
                                Senha:</label>
                            <input id="txtSenha" class="txtField" type="password" maxlength="200" runat="server" />
                        </span><span class="block letters2">
                            <label>
                                Confirmação de Senha</label>
                            <input id="txtSenhaConfirmacao" class="txtField" type="password" maxlength="200"
                                runat="server" />
                        </span></li>
                        <li class="halfMidle multiLines"><span class="block letters3">
                            <label>
                                RG:</label>
                            <input id="txtRg" class="txtField" type="text" maxlength="200" runat="server" />
                        </span><span class="block letters3">
                            <label>
                                CPF:</label>
                            <input id="txtCpf" class="txtField" type="text" maxlength="200" runat="server" />
                        </span><span class="block letters3">
                            <label>
                                Data de Nascimento:</label>
                            <input id="txtDataNascimento" class="txtField" type="text" maxlength="200" runat="server" />
                        </span></li>
                        <li class="multiLines"><span class="block letters3">
                            <label>
                                Telefone</label>
                            <input id="txtTelefone" class="txtField" type="text" maxlength="200" runat="server" />
                        </span><span class="block letters3">
                            <label>
                                Apelido</label>
                            <input id="txtApelido" class="txtField" type="text" maxlength="200" runat="server" />
                        </span><span class="block letters3">
                            <label>
                                Cep</label>
                            <input id="txtCep" class="txtField" type="text" maxlength="200" runat="server" />
                        </span></li>
                        <li class="multiLines"><span class="block letters3">
                            <label>
                                Estado</label>
                            <select name="ddlEstado" id="ddlEstado" runat="server" class="txtField">
                                <option value="">Selecione um estado</option>
                            </select>
                        </span><span class="block letters3">
                            <label>
                                Cidade</label>
                            <select name="ddlCidade" id="ddlCidade" runat="server" class="txtField">
                                <option value="">Selecione uma cidade</option>
                            </select>
                        </span><span class="block letters3">
                            <label>
                                Bairro</label>
                            <select name="ddlBairro" id="ddlBairro" runat="server" class="txtField">
                                <option value="">Selecione um bairro</option>
                            </select>
                        </span></li>
                        <li class="multiLines"><span class="block letters3">
                            <label>
                                Endereço</label>
                            <input id="txtEndereco" class="txtField" type="text" maxlength="200" runat="server" />
                        </span><span class="block letters3">
                            <label>
                                Número</label>
                            <input id="txtNumero" class="txtField" type="text" maxlength="200" runat="server" />
                        </span><span class="block letters3">
                            <label>
                                Complemento</label>
                            <input id="txtComplemento" class="txtField" type="text" maxlength="200" runat="server" />
                        </span></li>
                        <button id="btnSalvar" class="orange noMarginLeft">
                            Salvar</button>
                    </ul>
                </fieldset>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

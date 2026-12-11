$(document).ready(function () {
    $("#txtCep").mask("99.999-999");
    $("#txtDataNascimento").mask("99/99/9999");
    $("#txtCpf").mask("999.999.999-99");
    $("#txtTelefone").mask("(99) 9999-9999");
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
                            $("#ddlbairro").append($("<option/>").val("").text("Carregando..."));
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
    });
    $("#ddlEstado").change(Callback_DDLEstado_Change);
    $("#ddlCidade").change(Callback_DDLCidade_Change);
    $("#txtNumero").focus();
});

function Callback_DDLCidade_Change() {
    var value = $(this).find("option:selected").val();
    $("#ddlBairro option").remove();
    if (value == "") {
        $("#ddlBairro").append($("<option/>").val("").text("Selecione uma cidade"));
    } else {
        $("#ddlbairro").append($("<option/>").val("").text("Carregando..."));
        ExecutaFuncao("Utilitarios.asmx/RecuperaBairros", { idCidade: value }, function (resposta) {
            $("#ddlBairro option").remove();
            $("#ddlBairro").append($("<option/>").val("").text("Selecione um bairro"));
            for (i in resposta)
                $("#ddlBairro").append($("<option/>").val(resposta[i].IdBairro).text(resposta[i].DsNome));
        });
    }
}

function Callback_DDLEstado_Change() {
    var value = $(this).find("option:selected").val();
    $("#ddlCidade option").remove();
    if (value == "") {
        $("#ddlCidade").append($("<option/>").val("").text("Selecione um estado primeiro"));
    } else {
        $("#ddlCidade").append($("<option/>").val("").text("Carregando..."));
        ExecutaFuncao("Utilitarios.asmx/RecuperaCidades", { cdUf: value }, function (resposta) {
            $("#ddlCidade option").remove();
            $("#ddlCidade").append($("<option/>").val("").text("Selecione uma cidade"));
            for (i in resposta)
                $("#ddlCidade").append($("<option/>").val(resposta[i].IdCidade).text(resposta[i].DsNome));
        });
    }
}
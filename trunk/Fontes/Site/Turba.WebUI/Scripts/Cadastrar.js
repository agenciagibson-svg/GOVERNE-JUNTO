$(document).ready(function () {
    $("#ddlEstado").change(function () {
        var $selectedOption = $(this).find("option:selected");
        if ($selectedOption.val() != "") {
            var obj = {
                "CDUf": $selectedOption.val()
            };
            ExecutaFuncao(PegarEnderecoPagina() + "/RecuperaCidades", obj, function (retorno) {
                var json = eval("(" + retorno + ")");
                json.Data = eval("(" + json.Data + ")");
                if (json.StatusCode == 0) {
                    //Popula as cidades
                    var htmlOptCidade = "<option value=''>Escolha uma cidade</option>";
                    for (i in json.Data) {
                        htmlOptCidade += "<option value='" + json.Data[i].IdCidade + "'>" + json.Data[i].DsNome + "</option>";
                    }
                    $("#ddlCidade").html(htmlOptCidade);
                    $("#ddlCidade")[0].focus();
                } else {
                    Turba.alerta(json.Data);
                }
            });
        }
    });

    $("#ddlCidade").change(function () {
        var $selectedOption = $(this).find("option:selected");
        if ($selectedOption.val() != "") {
            $("#ddlBairro option").remove();
            $("#ddlBairro").append($('<option/>').val("").text("Selecione um bairro"));
            var obj = { "idCidade": $selectedOption.val() };
            ExecutaFuncao(PegarEnderecoPagina() + "/RecuperaBairros", obj, function (retorno) {
                var json = eval("(" + retorno + ")");
                json.Data = eval("(" + json.Data + ")");
                if (json.StatusCode == 0) {
                    //Popula os bairros
                    for (i in json.Data) {
                        $("#ddlBairro").append(
                        $('<option/>').val(json.Data[i].IdBairro).text(json.Data[i].DsBairro)
                    );
                    }
                }
            });
        } else {
            $("#ddlbairro").html("<option value=''>Selecione uma cidade</option>");
        }
    });

});

$(function () {
    $("#btnCadastrar").bind('click', function (event) { EnviarPagina(); event.preventDefault(); return false; });
    $("#txtSenha").keypress(function () { setTimeout(VerificarSenha, 0); });
    $("#txtSenha").keyup(function () { setTimeout(VerificarSenha, 0); });
    //    $("#lnkTermosUso").bind('click', function (event) { $("#divTermosUso").modal(); event.preventDefault(); return false; });
});

function EnviarPagina() {
    if ($("#txtNome").val() == "") {
        Turba.alerta("Por favor, informe o seu nome.");
        $("#txtNome").focus();
        return;
    }
    if ($("#txtEmail").val() == "") {
        Turba.alerta("Por favor, informe o seu e-mail.");
        $("#txtEmail").focus();
        return;
    }
    if (!ValidarEmail($("#txtEmail").val())) {
        Turba.alerta("O e-mail informado está incorreto. Por favor, verifique.");
        $("#txtEmail").focus();
        return;
    }
    if ($("#txtEmail").val() != $("#txtEmailConfirmacao").val()) {
        Turba.alerta("Por favor, verifique o e-mail e a confirmação de e-mail informado, os valores estão diferentes.");
        $("#txtEmail").focus();
        return;
    }

    if ($("#ddlEstado option:selected").val() == "") {
        Turba.alerta("Por favor, selecione um estado.");
        $("#ddlEstado").focus();
        return;
    }

    if ($("#ddlCidade option:selected").val() == "") {
        Turba.alerta("Por favor, selecione uma cidade.");
        $("#ddlCidade").focus();
        return;
    }

    if ($("#ddlBairro option:selected").val() == "") {
        Turba.alerta("Por favor, selecione o bairro.");
        $("#ddlBairro").focus();
        return;
    }

    if ($("#txtSenha").val() == "") {
        Turba.alerta("Por favor, informe a sua senha.");
        $("#txtSenha").focus();
        return;
    }

    if ($("#txtSenha").val() != $("#txtSenhaConfirmacao").val()) {
        Turba.alerta("Por favor, verifique a senha e a confirmação de senha informadas, os valores estão diferentes.");
        $("#txtSenha").focus();
        return;
    }

    if (VerificarSenha() < 2) {
        Turba.alerta("Senha muito fraca. Altere a senha para prosseguir");
        $("#txtSenha").focus();
        return;
    }

    if (!$("#radMasc").is(":checked") && !$("#radFem").is(":checked")) {
        Turba.alerta("Por favor, informe o campo sexo.");
        $("html,body").animate({ scrollTop: $("#htmlLiSexo").position().top });
        return;
    }

    if (!$("#chkTermoAceiteLido").is(':checked')) {
        Turba.alerta("Por favor, leia os termos e serviços e marque a opção antes de prosseguir.");
        $("#chkTermoAceiteLido").focus();
        return;
    }

    var obj =
    {
        "cidade": $("#ddlCidade option:selected").val(),
        "estado": $("#ddlCidade option:selected").val(),
        "bairro": $("#ddlBairro option:selected").val(),
        "nome": $("#txtNome").val(),
        "email": $("#txtEmail").val(),
        "emailConfirmacao": $("#txtEmailConfirmacao").val(),
        "senha": $("#txtSenha").val(),
        "senhaConfirmacao": $("#txtSenhaConfirmacao").val(),
        "termoAceiteLido": $("#chkTermoAceiteLido").is(':checked'),
        "sexo": ($("#radMasc").is(":checked") ? "M" : "F")
    };

    ExecutaFuncao(PegarEnderecoPagina() + "/EfetuarCadastro", obj, function (retorno) {
        if (retorno == "SUCESSO2") {
            Turba.alerta("Cadastro realizado com sucesso.\nVocê será conectado ao sistema automaticamente.");
            window.location = "Default.aspx";
            return;
        }
        if (retorno != "SUCESSO") {
            Turba.alerta(retorno);
            return;
        }
        else {
            Turba.alerta("Dados enviados com sucesso! Confirme seu cadastro através do e-mail enviado para seu endereço eletrônico.");
            window.location = "ConfirmarEmail.aspx?email=" + $("#txtEmail").val();
            return;
        }
    });
}

function VerificarSenha() {
    var forcaSenha = ValidarForcaSenha($("#txtNome").val(), $("#txtSenha").val(), $("#spanForcaSenha"));
    $(".points li").removeClass("active"); $(".points li:lt(" + forcaSenha + ")").addClass("active");
    return forcaSenha;
}

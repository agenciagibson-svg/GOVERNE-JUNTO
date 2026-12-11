$(document).ready(function () {
    $("form").submit(function () { return false; });
    $("#btnSalvar").click(function (evt) {
        evt.preventDefault();

        if ($("#txtSenha").val() == "") {
            $("#txtSenha")[0].focus();
            Turba.alerta("Preencha o campo com sua senha atual!");
            return;
        }

        if ($("#txtNovaSenha").val() == "") {
            $("#txtNovaSenha")[0].focus();
            Turba.alerta("Preencha o campo com sua nova senha!");
            return;
        }

        if ($("#txtConfirmaSenha").val() == "") {
            $("#txtConfirmaSenha")[0].focus();
            Turba.alerta("Preencha o campo confirmando sua nova senha!");
            return;
        }

        var obj = {
            "senha": $("#txtSenha").val(),
            "novaSenha": $("#txtNovaSenha").val(),
            "confirmaSenha": $("#txtConfirmaSenha").val()
        };
        ExecutaFuncao(PegarEnderecoPagina() + "/AlterarASenha", obj, function (retorno) {
            if (retorno == "") {
                Turba.alerta("Sua senha foi atualizada com sucesso!");
                $("#txtSenha").val("");
                $("#txtNovaSenha").val("");
                $("#txtConfirmaSenha").val("");
            } else {
                Turba.alerta(retorno);
            }
        });
    });
});
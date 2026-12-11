$(function () {
    $("#btnCadastrar").bind('click', function (event) { EnviarPagina(); event.preventDefault(); return false; });
    $("#txtTelefone").mask("(99) 9999-9999");
});

Comparador = {
    init: function () {
        Comparador.loadState();
        $('#state-select').change(Comparador.loadCity);
        $('#comparator').change(Comparador.showSelect);
        $("#addComparison").bind('click', function (event) { Comparador.addComparison(); event.preventDefault(); return false; });
    },

    loadState: function () {
        var data = ExecutaFuncao(PegarEnderecoPagina() + "/getState");
        if (data && data.length > 0) {
            var select = $('#state-select')
            select.find('option')
                .remove()
                .end()
                .append($('<option></option>').val("").html("Selecione"));
            for (var i = 0; i < data.length; i++) {
                select.append(
                        $('<option></option>').val(data[i].id).html(data[i].name));
            }

            $('#city-select').attr('disabled', 'disabled');            
        }
    },

    loadCity: function () {
        var value = $("#state-select").select().val();
        var selectCity = $('#city-select');
        $('#city-select').find('option')
            .remove()
            .end()
            .append($('<option></option>').val("").html("Selecione")).attr('disabled');

        if (value) {
            var obj = { "stateId": value };
            var data = ExecutaFuncao(PegarEnderecoPagina() + "/getCity", obj);
            if (data && data.length > 0) {
                selectCity.removeAttr('disabled');

                for (var i = 0; i < data.length; i++) {
                    selectCity.append(
                                    $('<option></option>').val(data[i].id).html(data[i].name));
                }
             }
        }
    },
};   
$(Comparador.init);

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
    if ($("#assunto-select option:selected").val() == "") {
        Turba.alerta("Por favor, informe o Assunto.");
        $("#assunto-select").focus();
        return;
    }
    if ($("#city option:selected").val() == "") {
        Turba.alerta("Por favor, selecione a sua Cidade.");
        $("#city-select").focus();
        return;
    }
    if ($("#txtTelefone").val() == "") {
        Turba.alerta("Por favor, informe o seu telefone.");
        $("#txtTelefone").focus();
        return;
    }
    if ($("#txtMensagem").val() == "") {
        Turba.alerta("Por favor, informe a Mensagem.");
        $("#txtMensagem").focus();
        return;
    }

    var obj =
    {
        "nome": $("#txtNome").val(),
        "email": $("#txtEmail").val(),
        "telefone": $("#txtTelefone").val(),
        "assunto": $("#assunto-select option:selected").val(),
        "cidade": $("#city-select option:selected").val(),
        "mensagem": $("#txtMensagem").val()
    };

    var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/EfetuarContato", obj);
    
    if (retorno == "ERRO") {
        Turba.alerta("Ocorreu um erro ao cadastrar seus dados. Por favor, tente mais tarde.");
        return;
    }
    else if (retorno == "SUCESSO") {
        Turba.alerta("Contato efetuado com sucesso!");
        window.location = "default.aspx"
        return;
    }
}
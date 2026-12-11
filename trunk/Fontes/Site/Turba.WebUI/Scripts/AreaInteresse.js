$(function () {
    $("#btnCadastrar").bind('click', function (event) { Cadastrar(); event.preventDefault(); return false; });
    $("#btnInserir").bind('click', function (event) { Inserir(); event.preventDefault(); return false; });

    var cidade = $('#cidade');
    var estado = $('#estado');
    var segmento = $('#segmento');

    estado.change(CarregarCidades);
    cidade.change(CarregarBairros);
    segmento.change(CarregarTipoSolicitacao);

    CarregarAreasInteresse();

});

function CarregarCidades() {

    if ($("#estado").select().val() == "")
        return;

    var value = $("#estado").select().val();

    var cidade = $('#cidade');
    cidade.find('option').remove().end();
    cidade.attr('disabled', 'disabled');

    var bairro = $('#bairro');
    bairro.find('option').remove().end().append($('<option></option>').val("0").html("Selecione o Bairro:"));
    bairro.attr('disabled', 'disabled');

    if (value && value != "0") {
        var obj = { "CdUF": value };
        ExecutaFuncao(PegarEnderecoPagina() + "/BuscarCidades", obj, function (data) {
            if (data && data.length > 0) {
                cidade.removeAttr('disabled');

                for (var i = 0; i < data.length; i++) {
                    cidade.append(
                        $('<option></option>').val(data[i].id).html(data[i].name));
                }
            }
            else {
                cidade.append(
                        $('<option></option>').val("0").html("Selecione a Cidade:"));
            }
        });
    }
}

function CarregarBairros() {

    if ($("#cidade").select().val() == "")
        return;

    var value = $("#cidade").select().val();

    var bairro = $('#bairro');

    bairro.find('option').remove().end();

    bairro.attr('disabled', 'disabled');

    if (value && value != "0") {
        var obj = { "IdCidade": value };
        ExecutaFuncao(PegarEnderecoPagina() + "/BuscarBairros", obj, function (data) {
            if (data && data.length > 0) {
                bairro.removeAttr('disabled');

                for (var i = 0; i < data.length; i++) {
                    bairro.append(
                        $('<option></option>').val(data[i].id).html(data[i].name));
                }
            }
            else {
                bairro.append(
                        $('<option></option>').val("0").html("Selecione o Bairro:"));
            }
        });
    }
}

function CarregarTipoSolicitacao() {
    var value = $("#segmento").select().val();

    var tipoSolicitacao = $('#tipoSolicitacao')
    tipoSolicitacao.find('option')
        .remove()
        .end();
    tipoSolicitacao.attr('disabled', 'disabled');

    if (value && value != "0") {
        $("#estado").removeAttr('disabled');

        var obj = { "IdSegmento": value };
        ExecutaFuncao(PegarEnderecoPagina() + "/BuscarTipoSolicitacao", obj, function (data) {
            if (data && data.length > 0) {
                tipoSolicitacao.removeAttr('disabled');

                for (var i = 0; i < data.length; i++) {
                    tipoSolicitacao.append(
                        $('<option></option>').val(data[i].id).html(data[i].name));
                }
            }
            else {
                tipoSolicitacao.append(
                        $('<option></option>').val("0").html("Selecione o Tipo de Solicitação:"));
            }
        });
    }
}

function Inserir() {
    if ($("#estado").val() == "0") {
        Turba.alerta("Por favor, selecione o estado.");
        $("#estado").focus();
        return;
    }

    if ($("#cidade").val() == "0") {
        Turba.alerta("Por favor, selecione a cidade.");
        $("#cidade").focus();
        return;
    }

    var obj =
    {
        "cdUF": $('#estado').val(),
        "idCidade": $('#cidade').val(),
        "idBairro": $('#bairro').val(),
        "idSegmento": $('#segmento').val(),
        "idTipoSolicitacao": $('#tipoSolicitacao').val()
    };

    ExecutaFuncao(PegarEnderecoPagina() + "/Inserir", obj, function (retorno) {

        if (retorno == "SUCESSO") {
            Turba.alerta("Alteração efetuada com sucesso!");
            CarregarAreasInteresse();
            return;
        }
        else if (retorno == "ERRO") {
            Turba.alerta("Ocorreu um erro no sistema. Favor tentar mais tarde.");
            return;
        }
        else {
            Turba.alerta(retorno);
            return;
        }
    });
}


function CarregarAreasInteresse() {
    ExecutaFuncao(PegarEnderecoPagina() + "/BuscarAreasInteresse",{}, function (data) {

        var areasInteresse = $('#areasInteresse');

        areasInteresse.find('li')
        .remove()
        .end();

        if (data && data.length > 0) {
            for (var i = 0; i < data.length; i++) {
                var newLI = document.createElement("li");

                newLI.id = data[i].id;
                newLI.innerHTML = "<a class='hand'>" + data[i].name + "</a>";

                areasInteresse.append(newLI);

                var li = $("#" + newLI.id);
                li.attr({ onclick: "Excluir(this)" });
                li.attr({ 'class': "area" });
            }
        }

        if ($('#areasInteresse').find('li').size() > 0) {
            $('#areasInteresse').show();
            $('#lblMinhaAreaInteresse').show();
        }
        else {
            $('#areasInteresse').hide();
            $('#lblMinhaAreaInteresse').hide();
        }
    });
}

function Excluir(li) {
    var confirma = confirm("Tem certeza que deseja excluir?");

    if (li && confirma) {
        var obj =
        {
            "idAreaInteresse": li.id
        };

        ExecutaFuncao(PegarEnderecoPagina() + "/ExcluirInteresse", obj, function (retorno) {

            if (retorno == 1) {
                Turba.alerta("Ocorreu um erro nos valores informados. Por favor, tente novamente.");
                return;
            }
            else if (retorno == -1) {
                Turba.alerta("Ocorreu um erro ao excluir os dados. Por favor, tente mais tarde.");
                return;
            }
            else if (retorno == 0) {
                CarregarAreasInteresse();
                return;
            }
        });
    }
}

function Cadastrar() {
    var obj =
    {
        "receberEmail": $("#chkReceberEmail").is(':checked'),
        "periodo": $("#periodicidade option:selected").val()
    };

    ExecutaFuncao(PegarEnderecoPagina() + "/AlterarCadastro", obj, function (retorno) {

        if (retorno == "SUCESSO") {
            Turba.alerta("Alteração efetuada com sucesso!");
            return;
        }
        else if (retorno == "ERRO") {
            Turba.alerta("Ocorreu um erro no sistema. Favor tentar mais tarde.");
            return;
        }
        else {
            Turba.alerta(retorno);
            return;
        }
    });
}
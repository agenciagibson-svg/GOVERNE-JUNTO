var idNomeSelecionado = null;
var idPartidoPolitico = null;

function getGabinetes() {
    var arrayGabinetes = new Array();

    $(".gabineteField").each(function () {
        if ($(this).val() != "") {
            arrayGabinetes.push({
                "IdGabinete": (typeof ($(this).data("idgabinete")) == "number" ? $(this).data("idgabinete") : null),
                "DsEndereco": $(this).val()
            });
        } else {
            $(this).parent().remove();
        }
    });

    return arrayGabinetes;

}

function getEscritorios() {
    var arrayEscritorios = new Array();

    $(".escritorioField").each(function () {
        if ($(this).val() != "") {
            arrayEscritorios.push({
                "IdEscritorio": (typeof ($(this).data("idescritorio")) == "number" ? $(this).data("idescritorio") : null),
                "DsEndereco": $(this).val()
            });
        } else {
            $(this).parent().remove();
        }
    });
    return arrayEscritorios;
}

function getTelefones() {
    var arrayTelefones = new Array();

    $(".telefoneField").each(function () {
        if ($(this).val() != "") {
            arrayTelefones.push({
                "IdTelefone": (typeof ($(this).data("idtel")) == "number" ? $(this).data("idtel") : null),
                "NrTelefone": $(this).val()
            });
        } else {
            $(this).parent().remove();
        }
    });

    return arrayTelefones;
}

function addNewCampoGabinete() {
    var elLi = $("<li/>").addClass("halfMidle").append($("<label/>").html("Endereço:"));
    var elBtnRemover = $("<img/>")
                        .attr("src", "Images/Icons/Delete-16.png")
                        .addClass("imgRemoverTelefone")
                        .bind('click', CallbackRemoverTelefone);
    var elInput = $("<input/>")
                    .attr("title", "Endereço do gabinete político")
                    .addClass("txtField")
                    .addClass("gabineteField")
                    .val("")
                    .attr("type", "text")
                    .attr("maxlength", "250");
    $(elInput).tooltip({
        track: true
    });
    elLi.append(elInput);
    elLi.append(elBtnRemover);
    $("#ulGabinete").append(elLi);

}

function addNewCampoTelefone() {
    var elLi = $("<li/>").addClass("halfMidle").append($("<label/>").html("Telefone:"));
    var elBtnRemover = $("<img/>")
                        .attr("src", "Images/Icons/Delete-16.png")
                        .addClass("imgRemoverTelefone")
                        .bind('click', CallbackRemoverTelefone);
    var elInput = $("<input/>")
                    .attr("title", "Telefone do político")
                    .addClass("txtField")
                    .addClass("telefoneField")
                    .val("")
                    .attr("type", "text")
                    .attr("maxlength", "25");
    $(elInput).tooltip({
        track: true
    });
    elLi.append(elInput);
    elLi.append(elBtnRemover);
    $("#telefones").append(elLi);

}

function addNewCampoEscritorio() {
    var elLi = $("<li/>").addClass("halfMidle").append($("<label/>").html("Endereço:"));
    var elBtnRemover = $("<img/>")
                        .attr("src", "Images/Icons/Delete-16.png")
                        .addClass("imgRemoverTelefone")
                        .bind('click', CallbackRemoverTelefone);
    var elInput = $("<input/>")
                    .attr("title", "Endereço do gabinete político do político")
                    .addClass("txtField")
                    .addClass("escritorioField")
                    .val("")
                    .attr("type", "text")
                    .attr("maxlength", "250");
    $(elInput).tooltip({
        track: true
    });
    elLi.append(elInput);
    elLi.append(elBtnRemover);
    $("#ulEscritorioPolitico").append(elLi);

}

function CallbackRemoverTelefone() {
    $(this).parent().remove();
}

$(document).ready(function () {

    $(".imgRemoverTelefone").bind('click', CallbackRemoverTelefone);

    $(".txtField, .com-tooltip").tooltip({
        track: true
    });

    $("#txtNomeUsuario").autocomplete({
        source: function (request, theResponse) {
            var palavra = request.term;
            ExecutaFuncao(PegarEnderecoPagina() + "/FiltrarUsuarios",
                        {
                            "nomeFiltro": palavra,
                            "take": 12
                        }, function (resposta) {
                            theResponse($.map(resposta, function (item) {
                                return {
                                    value: item.Id,
                                    label: item.Nome,
                                    email: item.Email
                                }
                            }));
                        });
        },
        minLength: 3,
        select: function (event, ui) {
            idNomeSelecionado = ui.item.value;
            $("#txtEmail").val(ui.item.email);
            $("#txtId").val(ui.item.value);
            return false;
        },
        focus: function (event, ui) {
            this.value = ui.item.label;
            return false;
        }
    });

    $("#txtPartidoPolitico").autocomplete({
        source: function (request, response) {
            ExecutaFuncao(PegarEnderecoPagina() + "/FiltroPartidoPolitico", { "busca": request.term, "take": 12 }, function (resposta) {
                response($.map(resposta, function (item) {
                    return {
                        value: item.Id,
                        label: item.Nome
                    }
                }));
            });
        },
        minLength: 2,
        select: function (event, ui) {
            $("#txtIdPartidoPolitico").val(ui.item.value);
            return false;
        },
        focus: function (event, ui) {
            this.value = ui.item.label;
            return false;
        }
    });

    $("#txtPrefeitura").autocomplete({
        source: function (request, response) {
            ExecutaFuncao(PegarEnderecoPagina() + "/FiltroPrefeitura", { "busca": request.term, "take": 12 }, function (resposta) {
                response($.map(resposta, function (item) {
                    return {
                        value: item.Id,
                        label: item.Nome
                    }
                }));
            });
        },
        minLength: 3,
        select: function (evento, ui) {
            $("#txtIdPrefeitura").val(ui.item.value);
            return false;
        },
        focus: function (evento, ui) {
            this.value = ui.item.label;
            return false;
        }
    });

    $("#ddlEstado").change(function () {
        $("#ddlCidade option").remove();
        if (this.value != "") {
            ExecutaFuncao(PegarEnderecoPagina() + "/BuscaCidades", { "CdUF": this.value }, function (resposta) {
                $("#ddlCidade").append($("<option/>").val("").text("Selecione uma cidade"));
                for (i in resposta) {
                    $("#ddlCidade").append($("<option/>").val(resposta[i].IdCidade).text(resposta[i].DsCidade));
                }
            });
        } else {
            $("#ddlCidade").append($("<option/>").val("").text("Selecione um estado primeiro"));
        }
    });

    $("#btnSalvar").bind("click", function (evt) {
        evt.preventDefault();

        if ($("#txtNomeUsuario").val() == "") {
            $("#txtNomeUsuario").focus();
            Turba.alerta("Por favor, selecione um usuário");
            return false;
        }

        if ($("#txtId").val() == "") {
            $("#txtId").focus();
            Turba.alerta("Por favor, selecione um usuário");
            return false;
        }

        if ($("#txtEmail").val() == "") {
            $("#txtEmail").focus();
            Turba.alerta("Por favor, selecione um usuário");
            return false;
        }

        if ($("#txtId").val() == "") {
            $("#txtId").focus();
            Turba.alerta("Por favor, selecione um usuário");
            return false;
        }

        if ($("#txtPartidoPolitico").val() == "") {
            $("#txtPartidoPolitico").focus();
            Turba.alerta("Por favor, selecione um partido político");
            return false;
        }

        if ($("#txtIdPartidoPolitico").val() == "") {
            $("#txtIdPartidoPolitico").focus();
            Turba.alerta("Por favor, selecione um partido político");
            return false;
        }

        if ($("#txtSitePessoal").val() != "" && !ValidarURL($("#txtSitePessoal"))) {
            $("#txtSitePessoal").focus();
            Turba.alerta("Por favor, informe um site válido");
            return false;
        }

        if ($("#ddlEstado option:selected").val() == "") {
            $("#ddlEstado").focus();
            Turba.alerta("Por favor, selecione um estado");
            return false;
        }

        if ($("#ddlCidade option:selected").val() == "") {
            $("#ddlCidade").focus();
            Turba.alerta("Por favor, selecione uma cidade");
            return false;
        }

        if ($("#txtPrefeitura").val() == "" || $("#txtIdPrefeitura").val() == "") {
            $("#txtPrefeitura").focus();
            Turba.alerta("Por favor, selecione uma prefeitura");
            return false;
        }

        var obj = {
            "idUsuarioPolitico": idUsuarioPoliticoAtual,
            "idUsuario": $("#txtId").val(),
            "idPartidoPolitico": $("#txtIdPartidoPolitico").val(),
            "tipoPolitico": $("#ddlTipoPolitico").val(),
            "sitePessoal": $("#txtSitePessoal").val(),
            "idCidadeNatal": $("#ddlCidade option:selected").val(),
            "flTipoPolitico": "V",
            "idPrefeitura": $("#txtIdPrefeitura").val(),
            "arrayTelefone": getTelefones(),
            "arrayEscritorio": getEscritorios(),
            "arrayGabinete": getGabinetes()
        }

        ExecutaFuncao(PegarEnderecoPagina() + "/Cadastrar", obj, function (retorno) {
            if (retorno == "") {
                Turba.alerta("Os dados foram atualizados com sucesso");
                location.href = "ListarPoliticos.aspx";
            } else {
                Turba.alerta(retorno);
            }
        });

    });

});
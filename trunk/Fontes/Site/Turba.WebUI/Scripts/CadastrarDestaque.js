$(function () {
    $("#btnSalvar").bind('click', function (event) { EnviarPagina(); event.preventDefault(); return false; });
    $("#txtDataEntrada").mask("99/99/9999");
    $("#txtDataSaida").mask("99/99/9999");
    $("#imagensInseridas").hide();
    $("#txtDataEntrada").bind('blur', function (event) { ValidarData(this); event.preventDefault(); return false; });
    $("#txtDataSaida").bind('blur', function (event) { ValidarData(this); event.preventDefault(); return false; });
    $("#txtLink").bind('blur', function (event) { if (!ValidarURL($(this))) { Turba.alerta("Por favor, informe o link correto."); } });
    $("#ddlEstado").bind('change', Callback_DDLEstado_OnChange);
});

function Callback_DDLEstado_OnChange() {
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
    } else {
        $("#ddlCidade option").remove();
        $("#ddlCidade").append($("<option/>").val("").text("Selecione um estado primeiro"));
    }
}

var stopSave = false;
function EnviarPagina() {

    if ($("#txtTitulo").val() == "") {
        Turba.alerta("Por favor, informe o título.");
        $("#txtTitulo").focus();
        return;
    }

    if ($("#txtLink").val() != "" && !ValidarURL($("#txtLink"))) {
        Turba.alerta("Por favor, informe o link correto.");
        $("#txtLink").focus();
        return;
    }

    if ($("#txtDataEntrada").val() == "") {
        Turba.alerta("Por favor, preencha a data de entrada.");
        $("#txtDataEntrada").focus();
        return;
    }

    if ($("#txtDataSaida").val() == "") {
        Turba.alerta("Por favor, preencha a data de saída.");
        $("#txtDataSaida").focus();
        return;
    }

    if (($("#txtDataEntrada").val() != "") && ($("#txtDataSaida").val() != "") && ($("#txtDataSaida").val() < $("#txtDataEntrada").val())) {
        Turba.alerta("A data de entrada é maior que a data de saída.");
        $("#txtDataEntrada").focus();
        return;
    }

    if (arrayArquivos.length == 0 && idDestaque == null || stopSave) {
        Turba.alerta("Por favor, selecione a imagem.");
        $("#btInserirArquivo").focus();
        return;
    }

    if ($("#ddlCidade option:selected").val() == "") {
        $("#ddlCidade").focus();
        Turba.alerta("Por favor, selecione uma cidade.");
        return;
    }

    var obj =
    {
        "idDestaque" : idDestaque,
        "dsTitulo": $("#txtTitulo").val(),
        "dsLink": $("#txtLink").val(),
        "dataEntrada": $("#txtDataEntrada").val(),
        "dataSaida": $("#txtDataSaida").val(),
        "dsPathImagem": (arrayArquivos.length > 0 ? arrayArquivos[0].nomeNovo : null),
        "idCidade" : $("#ddlCidade option:selected").val()
    };

    ExecutaFuncao("CadastrarDestaque.aspx/SalvarCadastro", obj, function (retorno) {

        if ((retorno == 0) || (retorno == null)) {
            Turba.alerta("Ocorreu um erro nos valores informados. Por favor, verifique os dados preenchidos e tente novamente.");
            $("#txtRelease").focus();
            return;
        }
        else if (retorno == -1) {
            Turba.alerta("Ocorreu um erro ao alterar seus dados cadastrais. Por favor, tente mais tarde.");
            return;
        }
        else if (retorno > 0) {
            Turba.alerta("Cadastro efetuado com sucesso!");
            location.href = "ListarDestaques.aspx";
            return;
        }
    });
}

var arrayArquivos = new Array();
var tempArquivo = null;
function CallbackUpload(objJavascript) {
    //var objJavascript = $(resposta).text();
    //eval("objJavascript = " + objJavascript);
    stopSave = false;
    $("#lblUploadArquivo").hide();
    indice = 0;
    arrayArquivos[indice] = objJavascript;
    arrayArquivos[indice].DsTitulo = "";

    if (objJavascript.erro != null) {
        Turba.alerta(objJavascript.erro);
        return 0;
    }
    componente = 'deletearquivo' + indice.toString();

    if (objJavascript.tipo == "I") {
        $("#tbImagens").append('<li><img src="' + objJavascript.nomeNovo + '" width="365px" height="192px"/><button id="' + componente.toString() + '" href="' + objJavascript.name + '" class="orange">Excluir</button></li>');
        $("#btInserirArquivo").attr("disabled", true);
        $("#imagensInseridas").show();
        tempArquivo = objJavascript.nomeNovo;
    }
    $(".qq-upload-list li.qq-upload-success").remove();
    $("#" + componente).click(function (event) {
        ExcluirArquivo(this);
        event.preventDefault();
        return false;
    });
}

$(document).ready(function () {
    AdicionarFileUpload($("#lblUploadArquivo"), CallbackUpload, false);
});


function ExcluirArquivoJaUpado(idDestaque, el) {
    var excluir = confirm("Deseja realmente excluir o arquivo?");

    if (!excluir)
        return 0;

    $(el).parent().remove();
    $("#lblUploadArquivo").show();
    stopSave = true;
}

function ExcluirArquivo(objeto) {
    var excluir = confirm("Deseja realmente excluir o arquivo?");

    if (!excluir)
        return 0;

    var obj = { "nomeImagem": tempArquivo,
        "idImagem": 0
    };
    ExecutaFuncao("CadastrarDestaque.aspx/ExcluirImagem", obj, function (retorno) {

        try {
            if (retorno == "") {

                var linha = $(objeto).parent();

                $(linha).remove();

                Turba.alerta("Arquivo excluido com sucesso!");

                //$("#btInserirArquivo").attr("disabled", false);
                $("#lblUploadArquivo").show();

                $("#imagensInseridas").hide();

                return false;
            }
            else {
                if (retorno == null) {
                    Turba.alerta("Erro nao tratado na exclusão do arquivo. Detalhe: " + window.location + "/ExcluirArquivo" + obj + FileName.toString());

                    return false;
                }
                else {
                    Turba.alerta(retorno);

                    return false;
                }
                return false;
            }

        } catch (e) {
            Turba.alerta(e.Message + window.location + "/ExcluirArquivo" + obj);

            return false;

        }
    });
}
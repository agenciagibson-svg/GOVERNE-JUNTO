function deletaFotoUsuario() {
    ExecutaFuncao(PegarEnderecoPagina() + "/ExcluirFoto", {});
    Turba.alerta("Sua foto foi excluída com sucesso!");
    $("#lnkRemoverFoto").remove();
    $("#imgFotoUsuario").attr("src", "images/img-solicitante.png");
}

$(document).ready(function () {
    $("#txtCep").blur(function () {
        if ($(this).val() == "")
            return;
        ExecutaFuncao("Utilitarios.asmx/RecuperaDadosCep", { cep: $(this).val() }, function (resposta) {
            if (resposta.Status == 200) {
                $("#txtEndereco").val(resposta.Data.TipoLogradouro + " " + resposta.Data.Logradouro);
                $("#estado").val(resposta.Data.Uf);
                var value = $("#estado").find("option:selected").val();
                $("#cidade option").remove();
                if (value == "") {
                    $("#cidade").append($("<option/>").val("").text("Selecione um estado primeiro"));
                } else {
                    $("#cidade").append($("<option/>").val("").text("Carregando..."));
                    ExecutaFuncao("Utilitarios.asmx/RecuperaCidades", { cdUf: value }, function (respostaDDLEstado) {
                        $("#cidade option").remove();
                        $("#cidade").append($("<option/>").val("").text("Selecione uma cidade"));
                        for (i in respostaDDLEstado)
                            $("#cidade").append($("<option/>").val(respostaDDLEstado[i].IdCidade).text(respostaDDLEstado[i].DsNome));
                        var idCidade = $("#cidade option").filter(function () { return $(this).html() == resposta.Data.Cidade }).val();
                        $("#cidade").val(idCidade);

                        $("#bairro option").remove();
                        if (value == "") {
                            $("#bairro").append($("<option/>").val("").text("Selecione uma cidade"));
                        } else {
                            $("#bairro").append($("<option/>").val("").text("Carregando..."));
                            ExecutaFuncao("Utilitarios.asmx/RecuperaBairros", { idCidade: idCidade }, function (respostaDLLCidade) {
                                $("#bairro option").remove();
                                $("#bairro").append($("<option/>").val("").text("Selecione um bairro"));
                                for (i in respostaDLLCidade)
                                    $("#bairro").append($("<option/>").val(respostaDLLCidade[i].IdBairro).text(respostaDLLCidade[i].DsNome));

                                var idBairro = $("#bairro option").filter(function () { return $(this).html() == resposta.Data.Bairro }).val();
                                $("#bairro").val(idBairro);
                            });
                        }

                    });
                }

            }
        });
        $("#txtNumero").focus();
    });
});

$(function () {
    AdicionarFileUpload($("#lblUploadFoto"), CallbackUploadFoto, false);
    $("form").submit(function () { return false; });
    $("#btnSalvar").bind('click', function (event) { EnviarPagina(); event.preventDefault(); return false; });
    $('#estado').change(CarregarCidades);
    $('#cidade').change(CarregarBairros);
    $("#txtSenha").keypress(function () { setTimeout(VerificarSenha, 0); });
    $("#txtSenha").keyup(function () { setTimeout(VerificarSenha, 0); });
    $("#btBuscarEndereco").bind('click', function (event) { RetornaEndereco(); event.preventDefault(); return false; });
    $("#txtCpf").blur(function () { VerificaCPF() });

    //$("#txtCep").blur(function () { if ($("#txtCep").val() != "") RetornaEndereco(); event.preventDefault(); return false; });

    $("#txtCep").mask("99999-999");
    $("#txtNascimento").mask("99/99/9999");
    $("#txtTelefone").mask("(99) 9999-9999");
    $("#txtNumero").keyup(function () { this.value = this.value.replace(/[^0-9\.]/g, ''); });

    $("#validacaoCPF").hide();

    if (($.QueryString().msg != null) && ($.QueryString().msg.toString() == "complemento")) {
        alert("Complemente os dados obrigatorios antes de continar!");
    }
});

function CarregarCidades() {
    var value = $("#estado").select().val();

    var cidade = $('#cidade')
    cidade.find('option')
        .remove()
        .end();
    cidade.attr('disabled', 'disabled');

    var bairro = $('#bairro')
    bairro.find('option')
        .remove()
        .end()
        .append($('<option></option>').val("").html("Selecione seu Bairro:"));
    bairro.attr('disabled', 'disabled');

    if (value) {
        var obj = { "CdUF": value };
        ExecutaFuncao(PegarEnderecoPagina() + "/BuscarCidades", obj, function (data) {
            if (data && data.length > 0) {
                cidade.removeAttr('disabled');

                for (var i = 0; i < data.length; i++) {
                    cidade.append(
                        $('<option></option>').val(data[i].id).html(data[i].name));
                }
            }
        });
    }

}

function CarregarBairros() {
    var value = $("#cidade").select().val();

    var bairro = $('#bairro')
    bairro.find('option')
        .remove()
        .end();
    bairro.attr('disabled', 'disabled');

    if (value) {
        var obj = { "IdCidade": value };
        var data = ExecutaFuncao(PegarEnderecoPagina() + "/BuscarBairros", obj);
        if (data && data.length > 0) {
            bairro.removeAttr('disabled');

            for (var i = 0; i < data.length; i++) {
                bairro.append(
                        $('<option></option>').val(data[i].id).html(data[i].name));
            }

        }
    }
}

function EnviarPagina() {

    if ($("#txtNome").val() == "") {
        Turba.alerta("Por favor, informe o seu nome.");
        $("#txtNome").focus();
        return;
    }

    if ($("#estado option:selected").val() == "0") {
        Turba.alerta("Por favor, informe o estado onde mora.");
        $("#estado").focus();
        return;
    }

    if ($("#cidade option:selected").val() == "0") {
        Turba.alerta("Por favor, informe a cidade onde mora.");
        $("#cidade").focus();
        return;
    }

    if ($("#bairro option:selected").val() == "0") {
        Turba.alerta("Por favor, informe o bairro onde mora.");
        $("#bairro").focus();
        return;
    }

    //    if ($("#txtEndereco").val() == "") {
    //        Turba.alerta("Por favor, informe o seu endereço.");
    //        $("#txtEndereco").focus();
    //        return;
    //    }

    //    if ($("#txtNumero").val() == "") {
    //        Turba.alerta("Por favor, informe o número do seu endereço.");
    //        $("#txtNumero").focus();
    //        return;
    //    }

    /*if ($("#txtNascimento").val() == "") {
    Turba.alerta("Por favor, informe sua data de nascimento.");
    $("#txtNascimento").focus();
    return;
    }*/

    //    if ($("#txtCpf").val() != "" && !ValidarCPF(FormataSomenteNumeros($("#txtCpf").val()))) {
    //        Turba.alerta("Por favor, informe um CPF válido.");
    //        $("#txtCpf").focus();
    //        return;
    //    }

    //    var obj = { "cpf": $("#txtCpf").val() };
    //    var data = ExecutaFuncao(PegarEnderecoPagina() + "/VerificarCpfCadastrado", obj);

    //    if (!data) {
    //        Turba.alerta("CPF já existente, utilize outro.");
    //        $("#txtCpf").focus();
    //        return;
    //    }

    if ($("#txtEmail").is(":visible")) {

        if (!ValidarEmail($("#txtEmail").val())) {
            Turba.alerta("O e-mail informado está incorreto. Por favor, verifique.");
            $("#txtEmail").focus();
            return;
        }

        obj = { "email": $("#txtEmail").val() };
        data = ExecutaFuncao(PegarEnderecoPagina() + "/VerificarEmailCadastrado", obj);

        if (!data) {
            Turba.alerta("Email já existente, utilize outro.");
            $("#txtEmail").focus();
            return;
        }

    }

    if ($("#txtSenha").val() != "") {
        if ($("#txtSenha").val() != $("#txtConfirmaSenha").val()) {
            Turba.alerta("Por favor, verifique o senha e a confirmação de senha informadas, os valores estão diferentes.");
            $("#txtSenha").focus();
            return;
        }
        if (VerificarSenha() < 2) {
            Turba.alerta("Senha muito fraca. Altere a senha para prosseguir");
            $("#txtSenha").focus();
            return;
        }
    }

    obj =
    {
        "sexo": ($("#radMasc").is(":checked") ? "M" : "F"),
        "nome": $("#txtNome").val(),
        "apelido": $("#txtApelido").val(),
        "cep": ($("#txtCep").size() > 0 ? $("#txtCep").val() : ""),
        "estado": ($("#estado").size() > 0 ? $("#estado option:selected").val() : ""),
        "cidade": ($("#cidade").size() > 0 ? $("#cidade option:selected").val() : ""),
        "bairro": ($("#bairro").size() > 0 ? $("#bairro option:selected").val() : ""),
        "endereco": ($("#txtEndereco").size() > 0 ? $("#txtEndereco").val() : ""),
        "numero": ($("#txtNumero").size() > 0 ? $("#txtNumero").val() : ""),
        "complemento": ($("#txtComplemento").size() > 0 ? $("#txtComplemento").val() : ""),
        "nascimento": ($("#txtNascimento").size() > 0 ? $("#txtNascimento").val() : "01/01/2013"),
        "cpf": $("#txtCpf").val(),
        "rg": $("#txtRG").val(),
        "telefone": $("#txtTelefone").val(),
        "email": $("#txtEmail").val(),
        "senha": $("#txtSenha").val(),
        "dsPathImagem": arrayArquivos.length > 0 ? arrayArquivos[0].nomeNovo : "",
        "dadosCrop": dadosCrop,
        "direcionarSolicitacao": (($.QueryString().msg != null) && ($.QueryString().msg.toString() == "complemento")) ? true : false
    };
    //console.log(obj);
    exibeAjaxLoader();
    ExecutaFuncao(PegarEnderecoPagina() + "/SalvarCadastro", obj, function (retorno) {

        if (retorno == "REDIRECIONAR") {
            window.location = "CadastrarSolicitacao.aspx";
        }
        else if (retorno == "SUCESSO") {
            Turba.alerta("Seus dados foram alterados com sucesso.");
            window.location = "MinhasSolicitacoes.aspx";
        } else if (retorno == "SUCESSO2") {
            Turba.alerta("Seus dados foram alterados com sucesso.\nPara confirmar a alteração do seu endereço e-mail, clique no link enviado para seu e-mail antigo.\nOs outros dados foram salvos com sucesso!");
            window.location.href = "MinhasSolicitacoes.aspx";
        }
        else {
            Turba.alerta(retorno);
        }
        ocultaAjaxLoader();
    });
}

function VerificarSenha() {
    var forcaSenha = ValidarForcaSenha($("#txtNome").val(), $("#txtSenha").val(), $("#spanForcaSenha"));
    $(".points li").removeClass("active"); $(".points li:lt(" + forcaSenha + ")").addClass("active");
    return forcaSenha;
}

function VerificaCPF() {

    if ($("#txtCpf").val() != "") {

        $("#validacaoCPF").show();

        if (ValidarCPF(FormataSomenteNumeros($("#txtCpf").val()))) {

            var obj = { "cpf": $("#txtCpf").val() };
            var data = ExecutaFuncao(PegarEnderecoPagina() + "/VerificarCpfCadastrado", obj);

            if (data) {
                $("#validacaoCPF").val("").html("CPF Válido.");
                $("#validacaoCPF").attr('class', 'validate');
            }
            else {
                $("#validacaoCPF").val("").html("CPF já existente, utilize outro.");
                $("#validacaoCPF").attr('class', 'invalidate');
            }
        }
        else {
            $("#validacaoCPF").val("").html("CPF Inválido.");
            $("#validacaoCPF").attr('class', 'invalidate');
        }
    }
    else {
        $("#validacaoCPF").hide();
    }
}

function RetornaEndereco() {

    if ($("#txtCep").val() == "") {
        Turba.alerta("Preencha o campo CEP.");
        return;
    }

    var cep = $("#txtCep").val();

    var obj = { "cep": cep };

    var cep_retorno = ExecutaFuncao(PegarEnderecoPagina() + "/RetornaEndereco", obj);
    if (cep_retorno) {
        if (cep_retorno.TipoEndereco < 0)
            Turba.alerta('Não foi possivel obter o CEP.');
        else {

            $("#estado").select().val(cep_retorno.Uf);

            CarregarCidades();

            IndexDdlText(cep_retorno.Cidade, $("#cidade"));

            CarregarBairros();

            IndexDdlText(cep_retorno.Bairro, $("#bairro"));

            $("#txtEndereco").val(cep_retorno.Logradouro);

        }
    }

}


var arrayArquivos = new Array();
var dadosCrop = {
    ImgWidth: '',
    ImgHeight: '',
    X1: '',
    X2: '',
    Y1: '',
    Y2: '',
    W: '',
    H: ''
};
var jcrop_api;
function showPreview(coords) {
    var rx = 50 / coords.w;
    var ry = 50 / coords.h;

    dadosCrop.x1 = coords.x;
    dadosCrop.x2 = coords.x2;
    dadosCrop.y1 = coords.y;
    dadosCrop.y2 = coords.y2;
    dadosCrop.h = coords.h;
    dadosCrop.w = coords.w;
    dadosCrop.imgWidth = $(".jcrop-holder > img").width();
    dadosCrop.imgHeight = $(".jcrop-holder > img").height();

    $('#imgToCropMiniatura').css({
        width: Math.round(rx * $(".jcrop-holder > img").width()) + 'px',
        height: Math.round(ry * $(".jcrop-holder > img").height()) + 'px',
        marginLeft: '-' + Math.round(rx * coords.x) + 'px',
        marginTop: '-' + Math.round(ry * coords.y) + 'px'
    });
}
function CallbackUploadFoto(objJavascript) {
    indice = 0;
    arrayArquivos[indice] = objJavascript;
    arrayArquivos[indice].DsTitulo = "";
    $(".qq-upload-list li.qq-upload-success").remove(); //Remove os espaços zicados
    $("#lblUploadFoto").hide(); //Oculta o campo para permitir apenas um upload por vez =D
    if (objJavascript.erro != null) {
        Turba.alerta(objJavascript.erro);
        return 0;
    }
    componente = 'deletearquivo' + indice.toString();

    if (objJavascript.tipo == "I") {

        $("#divImgToCrop").show();
        $("#imgToCrop").attr("src", objJavascript.nomeNovo);
        $("#imgToCropMiniatura").attr("src", objJavascript.nomeNovo);
        $("#imgToCrop").Jcrop({
            aspectRatio: 1,
            onChange: showPreview,
            onSelect: showPreview,
            setSelect: [0, 0, 168, 168]
        }, function () {
            jcrop_api = this;
        });
        setTimeout(function () {
            var startLeft = Math.floor(parseInt($(".jcrop-holder > img").width()) / 2, 10) - 25;
            var startTop = Math.floor(parseInt($(".jcrop-holder > img").height()) / 2, 10) - 25;
            jcrop_api.setSelect([startLeft, startTop, 168, 168]);
        }, 500);

    }

    $("#" + componente).click(function (event) {
        ExcluirArquivo(this);

        var removeItem = objJavascript;
        arrayArquivos = jQuery.grep(arrayArquivos, function (value) {
            return value != removeItem;
        });

        event.preventDefault();

        return false;
    });
}

function ExcluirArquivo(objeto) {
    var excluir = confirm("Deseja realmente excluir o arquivo?");

    if (!excluir)
        return 0;

    var obj = { "fileName": $(objeto).attr("href") };

    var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/ExcluirImagem", obj);

    try {
        if (retorno == "") {

            var linha = $(objeto).parent().parent();

            $(linha).remove();

            Turba.alerta("Arquivo excluído com sucesso!");

            $("#lblUploadFoto").fadeIn('slow');

            //Reseto os dados de CROP
            dadosCrop.x1 = "";
            dadosCrop.x2 = "";
            dadosCrop.y1 = "";
            dadosCrop.y2 = "";
            dadosCrop.h = "";
            dadosCrop.w = "";
            dadosCrop.imgWidth = "";
            dadosCrop.imgHeight = "";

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
}


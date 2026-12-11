$(window).load(function () {
    $('#txtNoticia').redactor({
        imageUpload: 'FileUpload.ashx'
    });
});
$(document).ready(function () {
    ExibirOcultarLabelsUpload();
    AdicionarFileUpload($("#lblUploadArquivo"), FileUploadCompleteCallback);
    $("form").submit(function () {
        return false;
    });

    $("#ddlEstado").change(function () {
        var $selectedOption = $(this).find("option:selected");
        if ($selectedOption.val() != "") {
            var obj = {
                "CDUf": $selectedOption.val()
            };
            var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/RecuperaCidades", obj);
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
        }
    });
});
$(function () {
    $("#btnSalvar").bind('click', function (event) { EnviarPagina(); event.preventDefault(); return false; });

});

jQuery(function ($) {
    //$("#txtDataCadastro").mask("99/99/9999");
});

function EnviarPagina() {

    if ($("#txtTitulo").val() == "") {
        Turba.alerta("Por favor, preencha o campo Título.");
        $("#txtTitulo").focus();
        return;
    }

    if ($("#txtRelease").val() == "") {
        Turba.alerta("Por favor, preencha o campo Release.");
        $("#txtRelease").focus();
        return;
    }

    if ($("#txtUrlExterna").val() != "" && !ValidarURL($("#txtUrlExterna"))) {
        Turba.alerta("A URL Externa informada é inválida.\nVerifique!");
        $("#txtUrlExterna").focus();
        return;
    }

    if ($("#ddlEstado option:selected").val() == "") {
        $("#ddlEstado")[0].focus();
        Turba.alerta("Por favor, selecione o estado.");
        return;
    }

    if ($("#ddlCidade option:selected").val() == "") {
        $("#ddlCidade")[0].focus();
        Turba.alerta("Por favor, selecione a cidade.");
        return;
    }

    if ($("#txtNoticia").val() == "") {
        Turba.alerta("Por favor, preencha o campo Noticia.");
        $("#txtNoticia").focus();
        return;
    }

    var idNoticia = 0;

    if ($.QueryString().id)
        idNoticia = $.QueryString().id;

    var dadosImagens = BuscarDadosImagens();

    var obj =
    {
        "idNoticia": idNoticia,
        "titulo": $("#txtTitulo").val(),
        "urlexterna": $("#txtUrlExterna").val(),
        "dataNoticia": $("#txtDataNoticia").val(),
        //"dataCadastro": $("#txtDataCadastro").val(),
        "release": $("#txtRelease").val(),
        "idCidade": $("#ddlCidade option:selected").val(),
        "autor": $("#txtAutor").val(),
        "noticia": $("#txtNoticia").val(),
        "Anexos": arrayArquivos

    };
    ExecutaFuncao(PegarEnderecoPagina() + "/SalvarCadastro", obj, function (retorno) {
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
            if (idNoticia == 0) {
                Turba.alerta("Noticia inserida com sucesso!");
            }
            else {
                Turba.alerta("Alteração efetuada com sucesso!");
            }
            window.location = "ListarConhecimentos.aspx"
            return;
        }
    });
}

function ExcluirImagem(nomeImagem, indexRow, idImagem) {
    var confirma = confirm("Tem certeza que deseja excluir?");

    if (confirma) {
        var obj =
        {
            "nomeImagem": nomeImagem,
            "idImagem": idImagem
        };
        var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/ExcluirImagem", obj);
        if (retorno != 0) {
            Turba.alerta("Ocorreu um erro ao excluir a imagem. Por favor, tente mais tarde.");
            return;
        }
        else if (retorno == 0) {
            //Turba.alerta("Imagem excluída com sucesso!");
            document.getElementById("files").deleteRow(indexRow);
            return;
        }
    }
}

function BuscarDadosImagens() {
    var existeImagem = true;
    var nomeImagens = '';
    var releaseImagens = '';
    var ordemImagens = '';
    var dadosImagem = new Array();

    for (i = 1; i < 50 && existeImagem; i++) {
        if ($('#fileName' + i) && $('#fileName' + i).val() != undefined) {
            nomeImagens += $('#fileName' + i).val() + ';';
            releaseImagens += $('#txtRelease' + i).val() + ';';
            ordemImagens += $('#txtOrdem' + i).val() + ';';
        }
        else {
            existeImagem = false;
        }
    }

    if (nomeImagens.length > 0) {
        nomeImagens = nomeImagens.substr(0, nomeImagens.length - 1);
        releaseImagens = releaseImagens.substr(0, releaseImagens.length - 1);
        ordemImagens = ordemImagens.substr(0, ordemImagens.length - 1);
    }

    dadosImagem[0] = nomeImagens;
    dadosImagem[1] = releaseImagens;
    dadosImagem[2] = ordemImagens;

    return dadosImagem;
}

function LimparCampos() {
    $('#txtRelease').val('');
    $('#txtAutor').val('');
    $('#txtDataCadastro').val('');
    $('#txtDataNoticia').val('');
    $('#txtNoticia').val('');
    $('#files').html('');
    $('#txtTitulo').val('');
}

function GetFilesCounter() {
    return $("#files > tbody > tr ").length
}

var indiceArrayArquivos = 0;
var arrayArquivos = new Array();
function FileUploadCompleteCallback(resposta) {

    //Remove o file upload complete (lixo) que sobra após o upload
    $(".qq-upload-list li.qq-upload-success").remove();

    var objJavascript = resposta;
    indice = indiceArrayArquivos++;
    arrayArquivos[indice] = objJavascript;
    arrayArquivos[indice].DsTitulo = "";

    componente = 'deletearquivo' + indice.toString();
    if (objJavascript.tipo == "I") {
        $("#tbImagensAnexos").append('<li><a href="#"><img src="' + objJavascript.nomeNovo + '" /></a><span><a id="' + componente.toString() + '" href="' + objJavascript.nomeNovo + '" title="Excluir arquivo: ' + objJavascript.name + '" style="font-size: 10px !important">' + objJavascript.name + '</a></span></li>');
    }
    else if (objJavascript.tipo == "D") {
        $("#tbDocumentosAnexos").append('<li><a href="#"><img src="Images/sample/documentos.jpg" /></a><span><a id="' + componente.toString() + '" href="' + objJavascript.nomeNovo + '" title="Excluir arquivo: ' + objJavascript.name + '" style="font-size: 10px !important">' + objJavascript.name + '</a></span></li>');
    }
    else {
        $("#tbVideosAnexos").append('<li><a href="#"><img src="Images/sample/video.jpg" /></a><span><a id="' + componente.toString() + '"  href="' + objJavascript.nomeNovo + '" title="Excluir arquivo: ' + objJavascript.name + '" style="font-size: 10px !important">' + objJavascript.name + '</a></span></li>');
    }

    $("#" + componente).click(function (event) {
        ExcluirArquivo(this);

        indiceArrayArquivos--;

        var removeItem = objJavascript;
        arrayArquivos = jQuery.grep(arrayArquivos, function (value) {
            return value != removeItem;
        });

        ExibirOcultarLabelsUpload();

        event.preventDefault();

        return false;
    });

    ExibirOcultarLabelsUpload();
}

//Método responsável por exibir e ocultar os labels de arquivos inseridos.
function ExibirOcultarLabelsUpload() {

    var flImagemInserido = false;
    var flVideoInserido = false;
    var flDocumentoInserido = false;

    $("#lblImagensInseridas").hide();
    $("#lblDocumentosInseridos").hide();
    $("#lblVideosInseridos").hide();

    for (var i = 0; i < arrayArquivos.length; i++) {

        if (arrayArquivos[i].tipo == "I") {
            flImagemInserido = true;
        }
        else if (arrayArquivos[i].tipo == "D") {
            flDocumentoInserido = true;
        }
        else if (arrayArquivos[i].tipo == "V") {
            flVideoInserido = true;
        }
    }

    if (flImagemInserido) $("#lblImagensInseridas").show();
    if (flVideoInserido) $("#lblVideosInseridos").show();
    if (flDocumentoInserido) $("#lblDocumentosInseridos").show();
}

$(document).ready(function () {
    $(".removeThisImage").bind('click', function (evento) {
        evento.preventDefault();
        ExcluirArquivo(this);
        return false;
    });
});

function ExcluirArquivo(objeto) {
    var excluir = confirm("Deseja realmente excluir o arquivo?");
    var idImagem = typeof ($(objeto).data("imagemid")) == "undefined" ? 0 : $(objeto).data("imagemid");
    if (!excluir)
        return 0;

    var obj = { "nomeImagem": $(objeto).attr("href"),
        "idImagem": idImagem
    };
    var retorno = ExecutaFuncao("CadastrarConhecimento.aspx" + "/ExcluirImagem", obj);

    try {
        if (retorno == "") {
            var linha = $(objeto).parent().parent();
            $(linha).remove();
            Turba.alerta("Arquivo excluido com sucesso!");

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
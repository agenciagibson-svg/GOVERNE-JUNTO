var mapaSolicitacao, marcadorSolicitacao, infoWindowSolicitacao;
$(window).load(function () {
    ExecutaFuncao("DetalheSolicitacao.aspx/CadastrarLike", { "idSolicitacao": idSolicitacao, "like": true });
    FB.Event.subscribe('edge.create', function (response) {
        setTimeout(function () {
            ExecutaFuncao("DetalheSolicitacao.aspx/CadastrarLike", { "idSolicitacao": idSolicitacao, "like": true });
        }, 1000);
    });
    FB.Event.subscribe('edge.remove', function (response) {
        setTimeout(function () {
            ExecutaFuncao("DetalheSolicitacao.aspx/CadastrarLike", { "idSolicitacao": idSolicitacao, "like": false });
        }, 1000);
    });
});

function exibeJanelaPerguntaApoio() {
    $("#parteNaoApoio").fadeOut('fast', function () {
        $("#parteApoio").fadeIn('fast', function () {
            $.fancybox.reposition();
        });
    });
}

function exibeJanelaPerguntaMotivo() {
    $("#parteApoio").fadeOut('fast', function () {
        $("#parteNaoApoio").fadeIn('fast', function () {
            $.fancybox.reposition();
        });
    });
}

function apoiar(apoio) {
    /*if ($("#txtMotivoApoio").val() == "") {
    $("#txtMotivoApoio").focus();
    Turba.alerta("Por favor, informe o motivo do apoio, ou de não apoiar, esta solicitação.");
    return;
    } //*/
    exibeAjaxLoader();
    ExecutaFuncao("DetalheSolicitacao.aspx/ApoioPolitico", { "idSolicitacao": idSolicitacao, "apoio": apoio, "dsMotivo": $("#txtMotivoApoio").val() }, function (retorno) {
        if (retorno == "") {
            Turba.alerta("Você " + (!apoio ? "não " : "") + "apoiou esta solicitação!");
            location.href = location.href;
            $.fancybox.close();
        } else {
            Turba.alerta(retorno);
        }
        ocultaAjaxLoader();
    });
}

function reportarAbuso() {
    var obj = { "idSolicitacao": idSolicitacao };
    ExecutaFuncao("DetalheSolicitacao.aspx" + "/ReportarAbuso", obj, function (retorno) {
        if (retorno == "") {
            Turba.alerta("Solicitação reportada com sucesso.");
        } else {
            Turba.alerta(retorno);
        }
    });
}

function CadastraApoio(positivo) {
    var obj = {
        "idSolicitacao": idSolicitacao,
        "positivo": positivo
    };
    var retorno = ExecutaFuncao("DetalheSolicitacao.aspx" + "/AlteraQtdApoio", obj);
    if (retorno == "") {
        Turba.alerta("Seu apoio foi contabilizado com sucesso.");
        AtualizaApoios();
    } else {
        Turba.alerta(retorno);
    }
}

function AtualizaApoios() {
    var obj = {
        "idSolicitacao": idSolicitacao
    };
    var retorno = ExecutaFuncao("DetalheSolicitacao.aspx/BuscaDadosApoio", obj);
    var json = eval("(" + retorno + ")");
    var $ul = $(".userInteraction");
    $ul.find(".support a:first").html("Apoio <span>(" + json.qtdPositivo + " Apoia" + (parseInt(json.qtdPositivo, 10) > 1 ? "m" : "") + ")</span>");
    $ul.find(".notSupport a:first").html("Não Apoio <span>(" + json.qtdNegativo + " Não Apoia" + (parseInt(json.qtdNegativo, 10) > 1 ? "m" : "") + ")</span>");
    return false;
}

function inicializaMapa() {
    var latLng = new google.maps.LatLng(latitudeSolicitacao, longitudeSolicitacao)
    var opcoesMapa = {
        zoom: 16,
        center: latLng,
        mapTypeId: google.maps.MapTypeId.ROADMAP
    };

    infoWindowSolicitacao = new google.maps.InfoWindow({
        content: infoWindowSolicitacao
    });

    mapaSolicitacao = new google.maps.Map($("#mapaSolicitacao")[0], opcoesMapa);

    marcadorSolicitacao = new google.maps.Marker({
        position: latLng,
        map: mapaSolicitacao,
        title: tituloMarcadorSolicitacao
    });

}

function setVideoEmbed(idIframe, idVideo) {
    $("#" + idIframe).attr("src", "http://www.youtube.com/embed/" + idVideo + "");
}

$(document).ready(function () {

    $("#resposta").maxlength({
        maxCharacters: 5000,
        status: true
    });

    ExibirOcultarLabelsUpload();
    AdicionarFileUpload($("#lblUploadArquivo"), FileUploadCompleteCallback);

    $("#btCadastrar").click(function (evt) {
        evt.preventDefault();
        //valida campos obrigatorios
        //var idSolicitacao = 0;
        if ($.QueryString().id)
            idSolicitacao = $.QueryString().id;
        if (ResponderSolicitacao.validaCampos()) {
            obj = {
                "idSolicitacao": idSolicitacao,
                "resposta": $("#resposta").val(),
                "anexos": arrayArquivos
            };
            var retorno = ExecutaFuncao("DetalheSolicitacao.aspx/SalvasResposta", obj);
            if (retorno == "") {
                Turba.alerta("Sua resposta foi salva com sucesso.");
                document.location = location.href;
            } else {
                Turba.alerta(retorno);
            }
        }
        return false;
    });

    $("form").submit(function () { return false; });

    /* ---- AVALIAÇÃO ---- */
    $("#btnSalvarAvaliacao").click(function () {

        var obj = {
            "idSolicitacao": idSolicitacao,
            "nota": parseInt($("#spanNotaSelecionada").html()),
            "comentario": $("#txtComentario").val(),
            "codigo_resposta": $("#idCA").val()
        };
        var retorno = ExecutaFuncao("DetalheSolicitacao.aspx/SalvarNotaResposta", obj);
        if (retorno == "") {
            Turba.alerta("Sua avaliação foi recebida com sucesso!\nObrigado por avaliar esta resposta!");
            location.href = location.href;
        } else {
            Turba.alerta(retorno);
        }
    });
    $("#slider").slider({
        min: 0,
        max: 5,
        slide: function (event, ui) {
            $("#spanNotaSelecionada").html(ui.value);
            $("#divNotaImg").attr("class", "notaAvaliacao estrelas" + ui.value.toString());
        }
    });
    /* ---- AVALIAÇÃO FIM ---- */

    //Inicializa mapa
    inicializaMapa();
    google.maps.event.addListener(marcadorSolicitacao, 'click', function () {
        infoWindowSolicitacao.open(mapaSolicitacao, marcadorSolicitacao);
    });
    $(".simple-modal").click(function (evt) {
        evt.preventDefault();
        setVideoEmbed("youtube-video", $(this).attr("data-video-id"));
        $("#youtube-modal-container").modal({
            maxWidth: 560,
            maxHeight: 315,
            onOpen: function (dialog) {
                dialog.overlay.fadeIn('fast', function () {
                    dialog.container.slideDown('fast', function () {
                        dialog.data.show();
                        $("#simplemodal-container").css("width", "560px").css("height", "315px").css("visibility", "hidden");
                        setTimeout(function () { $.modal.setPosition(); $("#simplemodal-container").css("visibility", "visible"); }, 500);
                    });
                });
            },
            onClose: function (dialog) {
                $("#youtube-video").attr("href", "");
                $.modal.close();
            }
        });
    });
});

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
        $("#tbImagensAnexos").append('<li><a href="#"><img src="' + objJavascript.nomeNovo + '" /></a><span><a id="' + componente.toString() + '" href="' + objJavascript.nomeNovo + '" title="Excluir arquivo: ' + objJavascript.name + '" class="delete-arquivo">' + objJavascript.name + '</a></span></li>');
    }
    else if (objJavascript.tipo == "D") {
        $("#tbDocumentosAnexos").append('<li><a href="#"><img src="Images/sample/documentos.jpg" /></a><span><a id="' + componente.toString() + '" href="' + objJavascript.nomeNovo + '" title="Excluir arquivo: ' + objJavascript.name + '" class="delete-arquivo">' + objJavascript.name + '</a></span></li>');
    }
    else {
        $("#tbVideosAnexos").append('<li><a href="#"><img src="Images/sample/video.jpg" /></a><span><a id="' + componente.toString() + '"  href="' + objJavascript.nomeNovo + '" title="Excluir arquivo: ' + objJavascript.name + '" class="delete-arquivo">' + objJavascript.name + '</a></span></li>');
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

function ExcluirArquivo(objeto) {
    var excluir = confirm("Deseja realmente excluir o arquivo?");

    if (!excluir)
        return 0;

    var obj = { "FileName": $(objeto).attr("href") };
    var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/ExcluirArquivo", obj);

    try {
        if (retorno == "") {
            var linha = $(objeto).parent().parent();
            var componente = $(objeto).attr("id");
            var componenteDemo = componente + "demo";
            $("#" + componenteDemo).remove();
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

var ResponderSolicitacao = function () { };
ResponderSolicitacao.validaCampos = function () {
    if ($("#resposta").val() == "") {
        $("#resposta")[0].focus();
        Turba.alerta("Preencha o campo resposta.");
        return false;
    }
    return true;
};
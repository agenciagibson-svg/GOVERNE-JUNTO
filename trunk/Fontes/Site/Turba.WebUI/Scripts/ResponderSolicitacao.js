var ResponderSolicitacao = function () { };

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

ResponderSolicitacao.validaCampos = function () {
    if ($("#respostaPrefeitura").val() == "") {
        $("#respostaPrefeitura")[0].focus();
        Turba.alerta("Preencha o campo da resposta da prefeitura.");
        return false;
    }
    return true;
};
$(document).ready(function () {

    $("#respostaPrefeitura").maxlength({
        maxCharacters: 2000,
        status: true
    });

    ExibirOcultarLabelsUpload();
    AdicionarFileUpload($("#lblUploadArquivo"), FileUploadCompleteCallback);
    $("#dataResolucao").mask("99/99/9999");
    $("#dataResolucao").datepicker();
    $("#btCadastrar").click(function (evt) {
        evt.preventDefault();
        //valida campos obrigatorios
        var idSolicitacao = 0;
        if ($.QueryString().id)
            idSolicitacao = $.QueryString().id;
        if (ResponderSolicitacao.validaCampos()) {
            obj = {
                "idSolicitacao": idSolicitacao,
                "dataResolucao": $("#dataResolucao").val(),
                "respostaPrefeitura": $("#respostaPrefeitura").val(),
                "anexos": arrayArquivos
            };
            var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/SalvarRespostaPrefeitura", obj);
            if (retorno == "") {
                Turba.alerta("Sua resposta foi salva com sucesso.");
                document.location = $("#hdfDetalheSolicitacao").val();
            } else {
                Turba.alerta(retorno);
            }
        }
        return false;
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

function ExibirOcultarLabelsUpload()
{

    var flImagemInserido = false;
    var flVideoInserido = false;
    var flDocumentoInserido = false;

    $("#lblImagensInseridas").hide();
    $("#lblDocumentosInseridos").hide();
    $("#lblVideosInseridos").hide();

    for (var i = 0; i < arrayArquivos.length; i++)
    {

        if (arrayArquivos[i].tipo == "I")
        {
            flImagemInserido = true;
        }
        else if (arrayArquivos[i].tipo == "D")
        {
            flDocumentoInserido = true;
        }
        else if (arrayArquivos[i].tipo == "V")
        {
            flVideoInserido = true;
        }
    }

    if (flImagemInserido) $("#lblImagensInseridas").show();
    if (flVideoInserido) $("#lblVideosInseridos").show();
    if (flDocumentoInserido) $("#lblDocumentosInseridos").show();
}

function ExcluirArquivo(objeto)
{
    var excluir = confirm("Deseja realmente excluir o arquivo?");

    if (!excluir)
        return 0;

    var obj = { "FileName": $(objeto).attr("href") };
    var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/ExcluirArquivo", obj);

    try
    {
        if (retorno == "")
        {
            var linha = $(objeto).parent().parent();
            var componente = $(objeto).attr("id");
            var componenteDemo = componente + "demo";
            $("#" + componenteDemo).remove();
            $(linha).remove();
            Turba.alerta("Arquivo excluido com sucesso!");
            return false;
        }
        else
        {
            if (retorno == null)
            {
                Turba.alerta("Erro nao tratado na exclusão do arquivo. Detalhe: " + window.location + "/ExcluirArquivo" + obj + FileName.toString());
                return false;
            }
            else
            {
                Turba.alerta(retorno);
                return false;
            }
            return false;
        }
    } catch (e)
    {
        Turba.alerta(e.Message + window.location + "/ExcluirArquivo" + obj);
        return false;
    }
}

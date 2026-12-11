$(function () {
    $("#btnFiltrar").bind('click', function (event) {
        exibeAjaxLoader();
        RepopularGrid("titulo=" + $("#txtTitulo").val() + "&" + "situacao=" + $("#ddlSituacao").val() + "&segmento=" + $("#ddlSegmento").val() + "&estado=" + $("#ddlEstado option:selected").val() + "&cidade=" + $("#ddlCidade option:selected").val());
        ocultaAjaxLoader();
        event.preventDefault();
        return false;
    });

    $("#ddlEstado").change(function () {
        $("#ddlCidade option").remove();
        if ($.trim($(this).val()) != "") {
            $("#ddlCidade").append($("<option/>").val("").text("Selecione uma cidade"));
            ExecutaFuncao(PegarEnderecoPagina() + "/RecuperaCidades", { "CdUF": $(this).val() }, function (retorno) {
                for (i in retorno) {
                    $("#ddlCidade").append(
                            $("<option/>").val(retorno[i].Id).text(retorno[i].Nome));
                }
            });
        } else {
            $("#ddlCidade").append($("<option/>").val("").text("Escolha um estado primeiro"));
        }

    });
});

function CancelarSolicitacao(idSolicitacao) {
    if (!confirm("Tem certeza que deseja cancelar essa solicitação?"))
        return;

    var obj = {
        "idSolicitacao": idSolicitacao
    };
    
    var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/CancelarSolicitacao", obj);
    
    if (retorno == "") {
        Turba.alerta("Solicitação cancelada com sucesso.");
        RepopularGrid("titulo=" + $("#txtTitulo").val() + "&" + "situacao=" + $("#ddlSituacao").val() + "&segmento=" + $("#ddlSegmento").val() + "&estado=" + $("#ddlEstado option:selected").val() + "&cidade=" + $("#ddlCidade option:selected").val());
    } else {
        Turba.alerta(retorno);
    }
}

function PublicarFacebook(idSolicitacao) {
    if (!confirm("Tem certeza que deseja publicar essa solicitação?"))
        return;

    var obj = {
        "idSolicitacao": idSolicitacao
    };
    
    var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/PublicarFacebook", obj);
    
    if (retorno == "SUCESSO") {
        Turba.alerta("Solicitação publicada no facebook com sucesso.");
        RepopularGrid("titulo=" + $("#txtTitulo").val() + "&" + "situacao=" + $("#ddlSituacao").val() + "&segmento=" + $("#ddlSegmento").val() + "&estado=" + $("#ddlEstado option:selected").val() + "&cidade=" + $("#ddlCidade option:selected").val());
    } else {
        Turba.alerta(retorno);
    }
}
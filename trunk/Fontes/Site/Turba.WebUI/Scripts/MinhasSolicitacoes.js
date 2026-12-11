$(function () {
    $("#btnFiltrar").bind('click', function (event)
    {
        RepopularGrid("titulo=" + $("#txtTitulo").val() + "&" + "situacao=" + $("#ddlSituacao").val() + "&segmento=" + $("#ddlSegmento").val());
        event.preventDefault();
        return false;
    });
});

function CancelarSolicitacao(idSolicitacao)
{
    if (!confirm("Tem certeza que deseja cancelar essa solicitação?"))
        return;
    
    var obj = {
        "idSolicitacao" : idSolicitacao
    };
    var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/CancelarSolicitacao", obj);
    if (retorno == "") {
        Turba.alerta("Solicitação cancelada com sucesso.");
        RepopularGrid("titulo=" + $("#txtTitulo").val() + "&" + "situacao=" + $("#ddlSituacao").val() + "&segmento=" + $("#ddlSegmento").val());
    } else {
        Turba.alerta(retorno);
    }
}
$(function ()
{
    $("#btnFiltrar").bind('click', function (event)
    {
        RepopularGrid("titulo=" + $("#txtTitulo").val() + "&" + "situacao=" + $("#ddlSituacao").val() + "&segmento=" + $("#ddlSegmento").val() + "&uf=" + $("#ddlEstado").val() + "&cidade=" + $("#ddlCidade").val() + "&bairro=" + $("#ddlBairro").val());
        event.preventDefault();
        return false;
    });

    $("#ddlEstado").change(function () { PopulaCidade($("#ddlEstado option:selected").val()); });
    $("#ddlCidade").change(function () { PopulaBairro($("#ddlCidade option:selected").val()); });
});

function PopulaCidade(Estado)
{

    obj = { "_Estado": Estado };

    var cidades = ExecutaFuncao(PegarEnderecoPagina() + "/RetornaCidades", obj);

    BindDdlCidade(cidades, $("#ddlCidade"));

}

function PopulaBairro(Cidade)
{

    obj = { "_IdCidade": Cidade };

    var bairros = ExecutaFuncao(PegarEnderecoPagina() + "/RetornaBairros", obj);

    BindDdlBairro(bairros, $("#ddlBairro"));
}

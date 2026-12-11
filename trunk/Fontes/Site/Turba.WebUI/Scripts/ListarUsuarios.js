$(document).ready(function ()
{
    $(".datepicker").mask("99/99/9999");
    $(".datepicker").datepicker();

    $(".desativarUsuario").bind('click', DesativarUsuario);

    $("#btnFiltrar").click(function (evento)
    {
        evento.preventDefault();

        RepopularGridUsuario();

        return false;
    });

    $("#ddlEstado").change(function ()
    {
        if ($(this).find("option:selected").val() != "")
        {

            var obj = { "CdUF": $(this).find("option:selected").val() };
            var cidade = $("#ddlCidade");
            var data = ExecutaFuncao(PegarEnderecoPagina() + "/BuscarCidades", obj);
            if (data && data.length > 0)
            {
                cidade.removeAttr('disabled').find("option").remove();

                for (var i = 0; i < data.length; i++)
                {
                    cidade.append(
                        $('<option></option>').val(data[i].id).html(data[i].name));
                }

            }
        } else
        {
            $("#ddlCidade").find("option").remove();
            $("#ddlCidade").append(
                        $('<option></option>').val('').html('Selecione um estado primeiro')
                    );
        }
    });

});

function RepopularGridUsuario()
{
    var strBusca = $("#txtStrBusca").val();
    var cdUf = $("#ddlEstado option:selected").val();
    var idCidade = $("#ddlCidade option:selected").val();
    var dataDe = $("#txtDe").val();
    var dataAte = $("#txtAte").val();
    var tipoUsuario = $("#ddlTipoLogin option:selected").val();

    RepopularGrid("strBusca=" + strBusca + "&cdUf=" + cdUf + "&idCidade=" + idCidade + "&dataDe=" + dataDe + "&dataAte=" + dataAte + "&tipoUsuario=" + tipoUsuario);

    $(".desativarUsuario").unbind('click', DesativarUsuario);
    $(".desativarUsuario").bind('click', DesativarUsuario);
}

function DesativarUsuario(event)
{
    event.preventDefault();

    var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/DesativarUsuario", { idUsuario: $(this).attr("idUsuario"), acao: $(this).attr("acao") });

    if (retorno == 0)
        RepopularGridUsuario();
    else if (retorno == -1)
        alert("Você deve estar logado com um administrador para executar essa ação.");
    else
        alert("Ocorreu um erro ao desativar o usuário. Por favor, tente novamente mais tarde.");

    return false;
}
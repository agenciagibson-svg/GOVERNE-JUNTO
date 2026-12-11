$(document).ready(function () {
    $("#ddlEstado").change(Callback_DDLEstado_OnChange);
    $('#btnFiltrar').click(Callback_BtnFiltrar_OnClick);
    $('.campo-data').datepicker().mask('99/99/9999');
});

function Callback_BtnFiltrar_OnClick(event) {
    RepopularGrid("strBusca=" + $("#txtBusca").val() + "&dtEntrada=" + $("#txtDtEntrada").val() + "&dtSaida=" + $("#txtDtSaida").val() + "&idCidade=" + $("#ddlCidade option:selected").val());
}

function Callback_DDLEstado_OnChange(event) {
    $("#ddlCidade option").remove();
    if ($(this).val() == "") {
        $("#ddlCidade").append($("<option/>").val("").text("Selecione um estado primeiro"));
    } else {
        $("#ddlCidade").append($("<option/>").val("").text("Selecione uma cidade"));
        ExecutaFuncao("ListarDestaques.aspx/RecuperaCidades", { "CDUf": $(this).val() }, function (response) {
            for (i in response.Data) {
                $("#ddlCidade").append(
                    $("<option/>").val(response.Data[i].IdCidade).text(response.Data[i].DsNome));
            }
        });
    }
}
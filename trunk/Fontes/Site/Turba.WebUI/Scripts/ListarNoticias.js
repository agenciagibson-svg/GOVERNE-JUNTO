$(document).ready(function () {
    $(".txtCalenderField").datepicker().mask("99/99/9999");
    $("#btnFiltrar").bind('click', function (evt) {
        evt.preventDefault();
        atualizaGridComFiltro();
    });
});
function atualizaGridComFiltro() {
    var titulo = $("#txtTitulo").val();
    var de = $("#txtDe").val();
    var ate = $("#txtAte").val();
    var cidade = $("#ddlCidade option:selected").val();
    var queryString = "";
    if (titulo.length > 0) queryString += "titulo=" + titulo + "&";
    if (de.length > 0) queryString += "de=" + de + "&";
    if (ate.length > 0) queryString += "ate=" + ate + "&";
    if (cidade.length > 0) queryString += "idCidade=" + cidade + "&";
    if (queryString.length > 0) {
        queryString = queryString.substr(0, queryString.length - 1);
    }
    RepopularGrid(queryString);
}
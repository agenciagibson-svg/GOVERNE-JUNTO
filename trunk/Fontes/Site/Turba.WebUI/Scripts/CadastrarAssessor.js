$(document).ready(function () {
    $("#btnSalvar").bind('click', Callback_BtnSalvar_Click);
    $("#ddlEstado").bind('click', Callback_DDLEstado_Change);
    $("#ddlCidade").bind('click', Callback_DDLCidade_Change);
});

function Callback_DDLEstado_Change(evento) {
    evento.preventDefault();
    var cdUf = $(this).find("option:selected").val();
    $("#ddlCidade option").remove();
    if (cdUf.length > 0) {
        $("#ddlCidade").append($("<option/>").val("").text("Selecione uma cidade"));
        ExecutaFuncao("CadastrarAssessor.aspx/RetornaCidades", { "cdUf": cdUf }, function (retorno) {
            for(i in retorno)
                $("#ddlCidade").append($("<option/>").val(retorno[i].IdCidade).text(retorno[i].DsNome));
        });
    } else {
        $("#ddlCidade").append($("<option/>").val("").text("Selecione um estado primeiro"));
    }
}

function Callback_DDLCidade_Change(evento) {
    evento.preventDefault();
    var idCidade = $(this).find("option:selected").val();
    $("#ddlVereador option").remove();
    if (idCidade.length > 0) {
        $("#ddlVereador").append($("<option/>").val("").text("Selecione um vereador"));
        ExecutaFuncao("CadastrarAssessor.aspx/RetornaVereadores", { "idCidade": idCidade }, function (retorno) {
            for (i in retorno)
                $("#ddlVereador").append($("<option/>").val(retorno[i].IdUsuarioPolitico).text(retorno[i].DsNome));
        });
    } else {
        $("#ddlVereador").append($("<option/>").val("").text("Selecione uma cidade primeiro"));
    }
}

function Callback_BtnSalvar_Click(evento) {
    evento.preventDefault();
    var idUsuarioPolitico = $("#ddlVereador option:selected").val();
    var idUsuario = $.QueryString()["id"];
    ExecutaFuncao("CadastrarAssessor.aspx/SalvarAssessor",
    {
        "idPolitico": (idUsuarioPolitico == "" ? null : idUsuarioPolitico),
        "idUsuario": idUsuario
    }, function (retorno) {
        if (retorno == "") {
            alert("Salvo com sucesso.");
            location.href = "ListarAssessores.aspx";
        } else {
            alert(retorno);
        }
    });
}
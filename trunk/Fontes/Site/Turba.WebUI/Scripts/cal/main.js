// Requires jQuery 1.7+
var nomesMeses = {
    "1": { "full": "Janeiro", "abr": "Jan" },
    "2": { "full": "Fevereiro", "abr": "Fev" },
    "3": { "full": "Março", "abr": "Mar" },
    "4": { "full": "Abril", "abr": "Abr" },
    "5": { "full": "Maio", "abr": "Mai" },
    "6": { "full": "Junho", "abr": "Jun" },
    "7": { "full": "Julho", "abr": "Jul" },
    "8": { "full": "Agosto", "abr": "Ago" },
    "9": { "full": "Setembro", "abr": "Set" },
    "10": { "full": "Outubro", "abr": "Out" },
    "11": { "full": "Novembro", "abr": "Nov" },
    "12": { "full": "Dezembro", "abr": "Dez" }
}
function preencheDiasCalendario(mes, ano, dados, idCalendario) {
    if (typeof (mes) != "number")
        mes = new Date().getMonth() + 1;
    if (typeof (ano) != "number")
        ano = new Date().getFullYear();

    //Corrige nome do mês e ano
    $("#" + idCalendario + " .nome-mes-ano").html(nomesMeses[mes].full + " - " + ano.toString());

    //Corrige os attr data
    if (typeof ($("#" + idCalendario).data("mes")) == "number")
        $("#" + idCalendario).data("mes", mes);
    else
        $("#" + idCalendario).attr("data-mes", mes);

    if (typeof ($("#" + idCalendario).data("ano")) == "number")
        $("#" + idCalendario).data("ano", ano);
    else
        $("#" + idCalendario).attr("data-ano", ano);

    var dataPrimeiroDia = new Date(ano, (mes - 1), 1, 1, 0, 0, 0);
    var diasVazio = parseInt(dataPrimeiroDia.getDay());
    var i = 0;

    //Remove todos os dias
    $("#" + idCalendario + " ul.nome-dia li.dia").remove();

    for (i = 0; i < diasVazio; i++)
        $("#" + idCalendario + " ul.nome-dia").append($("<li/>")
                                                        .addClass("dia")
                                                        .html("&nbsp;"));

    for (i = 1; i <= diasNoMes(mes, ano); i++) {
        var elLi = $("<li/>")
                    .addClass("dia")
                    .data("dia", i)
                    .html(i);
        if ($.inArray(i, dados) != -1)
            elLi.addClass("atividade")
                .addClass("selecionavel");
        $("#" + idCalendario + " ul.nome-dia").append(elLi);
    }
}

function diasNoMes(month, year) {
    return new Date(year, month, 0).getDate();
}
$(document).ready(function () {
    /*
    $(document).on("click", ".box_calendario .btn-voltar", Callback_Volta_Mes);
    $(document).on("click", ".box_calendario .btn-avancar", Callback_Avanca_Mes); //*/

    $(".box_calendario").each(function () {
        if (typeof ($(this).data("btnanterior")) == "string") {
            if (typeof (window[$(this).data("btnanterior")]) == "function") {
                //console.log("PREV BINDADO EM " + $(this).data("btnanterior"));
                $(this).find(".btn-voltar").bind("click", window[$(this).data("btnanterior")]);
            } else {
                console.warn($(this).data("btnanterior") + " function not found");
                $(this).find(".btn-voltar").bind("click", Callback_Volta_Mes);
            }
        } else {
            console.warn("Previous function not defined, using default function");
            $(this).find(".btn-voltar").bind("click", Callback_Volta_Mes);
        }

        if (typeof ($(this).data("btnproximo")) == "string") {
            if (typeof (window[$(this).data("btnproximo")]) == "function") {
                //console.log("NEXT BINDADO EM " + $(this).data("btnproximo"));
                $(this).find(".btn-avancar").bind("click", window[$(this).data("btnproximo")]);
            } else {
                console.warn($(this).data("btnproximo") + " function not found");
                $(this).find(".btn-avancar").bind("click", Callback_Volta_Mes);
            }
        } else {
            console.warn("Next function not defined, using default function");
            $(this).find(".btn-avancar").bind("click", Callback_Volta_Mes);
        }

    });

    $(document).on("click", ".box_calendario ul.nome-dia li.dia.selecionavel", function (evento) {
        evento.preventDefault();
        var $elCal = $(this).parent().parent();
        var dia = $(this).data("dia");
        var mes = $elCal.data("mes");
        var ano = $elCal.data("ano");
        var data = new Date(ano, mes - 1, dia, 12, 0, 0);
        var callbackFuncName = $elCal.data("selecionavelcallbackfunction");
        if (typeof (window[callbackFuncName]) == "function")
            window[callbackFuncName].call(null, dia, mes, ano);
        else
            console.warn("Função " + callbackFuncName + "(dia, mes, ano) não foi detectada");
    });
});

function Callback_Volta_Mes (evento) {
    evento.preventDefault();
    var elCal = $(this).parent().parent();
    var novaData = new Date(elCal.data("ano"), parseInt(elCal.data("mes")) - 2, 1, 0, 0, 0);
    var idCal = elCal.attr("id");
    //console.log(elCal, novaData, idCal);
    preencheDiasCalendario(novaData.getMonth() + 1, novaData.getFullYear(), [], idCal);
}

function Callback_Avanca_Mes (evento) {
    evento.preventDefault();
    var elCal = $(this).parent().parent();
    var novaData = new Date(elCal.data("ano"), parseInt(elCal.data("mes")), 1, 0, 0, 0);
    var idCal = elCal.attr("id");
    //console.log(elCal, novaData, idCal);
    preencheDiasCalendario(novaData.getMonth() + 1, novaData.getFullYear(), [], idCal);
}

/*function Callback_DiaSelecionavel_Click(dia, mes, ano) {
    alert(dia);
    alert(mes);
    alert(ano);
}*/ 
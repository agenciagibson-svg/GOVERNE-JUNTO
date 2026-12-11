function GetParticipantesSize() {
    return $("li.participantes").size();
}
$(document).ready(function () {
    $(".campo-data").mask("99/99/9999");
    $("#btnAdicionarParticipante").click(btnAdicionarParticipante_Click);
    $(document).on('click', '.participante-remover', participanteRemover_Click);
    $(".campo-data").datepicker(configDatePicker);
    $(document).on('click', '#btnSalvar', btnSalvar_Click);
    $(document).on('click', '.btn-cancelar', btnCancelar_Click);
});

function btnCancelar_Click(evento) {
    evento.preventDefault();
    var tid = $(this).parent().parent().find("td[data-tid]").data("tid");
    if (tid != undefined) {
        Turba.confirmacao("Deseja cancelar este agendamento de treinamento?", function () {
            ExecutaFuncao(PegarEnderecoPagina() + "/CancelarTreinamento", { idTreinamento: tid }, function (response) {
                if (response.Status == 200) {
                    Turba.alerta("Treinamento cancelado.");
                    //GetHorarios($("#txtDtTreinamento").val());
                    //$(this).parent().parent().remove();
                    location.href = location.href;
                } else {
                    Turba.alerta(responda.Data);
                }
            });
        });
    }
}

var Page = {
    RemoverCamposParticipantesVazio: function () {
        if (GetParticipantesSize() > 0) {
            $("li.participantes").each(function () {
                if ($(this).find(".participante-nome").val() == "" &&
                    $(this).find(".participante-email").val() == "")
                    $(this).remove();
            });
        }
    },
    ValidaDadosParticipantes: function () {
        var validou = true;
        var $el = null;
        $("li.participantes").each(function () {
            if ($(this).find(".participante-nome").val() == "") {
                $(this).focus();
                validou = false;
                Turba.alerta("Campo nome do participante não pode ser vazio.");
                return false;
            }

            if (!ValidarEmail($(this).find(".participante-email").val())) {
                $(this).focus();
                validou = false;
                Turba.alerta("Campo e-mail fornecido não é válido.");
                return false;
            }

        });
        return validou;
    }
}

function btnSalvar_Click(evento) {
    evento.preventDefault();
    if (GetParticipantesSize() == 0) {
        Turba.alerta("O treinamento requer pelo menos um participante.");
        return;
    }
    Page.RemoverCamposParticipantesVazio();
    if (!Page.ValidaDadosParticipantes())
        return;
    if ($("input[type=radio][disabled!=disabled]:checked").size() == 0) {
        Turba.alerta("Selecione um horário para o treinamento.");
        $("body,html").animate({
            scrollTop: $("#horarios").parent().offset().top
        });
        return;
    }

    var obj = GeraObjetoPost();
    //Valida se o tempo já passou
    var dia, mes, ano, hora, minuto;
    dia = parseInt(obj.data.substring(0, 2));
    mes = parseInt(obj.data.substring(3, 5));
    ano = parseInt(obj.data.substring(6, 10));
    hora = parseInt(obj.horario.DsHora.substring(0, 2));
    minuto = parseInt(obj.horario.DsHora.substring(3, 5));

    var agora = new Date();
    var dtTre = new Date(ano, mes - 1, dia, hora, minuto, 0, 0);

    if (dtTre < agora) {
        Turba.alerta("O horário (ou a data) selecionada para treinamento é anterior a data atual.");
        return;
    }

    ExecutaFuncao(PegarEnderecoPagina() + "/Salvar", obj, function (response) {
        if (response.Status == 200) {
            Turba.alerta("Treinamento agendado com sucesso.");
            location.href = location.href;
        } else {
            Turba.alerta(response.Data);
        }
    });
}

function GetUsuariosTreinamento() {
    var usuarios = new Array();
    $("li.participantes").each(function () {
        usuarios.push({
            DsNome: $(this).find(".participante-nome").val(),
            DsEmail: $(this).find(".participante-email").val()
        });
    });
    return usuarios;
}

function GeraObjetoPost() {
    var idHorario = $("input[type=radio][disabled!=disabled]:checked").val();
    var horario = $("input[type=radio][disabled!=disabled]:checked").parent().find("span").html().replace(/&nbsp;/, '');
    return {
        data: $("#txtDtTreinamento").val(),
        horario: { IdTreinamentoConfiguracaoHorario: idHorario, DsHora: horario, FlDisponivel: true },
        participantes: GetUsuariosTreinamento()
    };
}

function participanteRemover_Click(evento) {
    evento.preventDefault();
    var $this = $(this);
    Turba.confirmacao("Deseja realmente remover este participante?", function () {
        $this.parent().parent().remove();
    });
}

function GetHorarios(data) {
    ExecutaFuncao(PegarEnderecoPagina() + "/RecuperaHorariosData", { data: data }, function (response) {
        if (response.Status == 200) {
            var horarios = response.Data;
            $("#horarios").html("");
            for (i in horarios) {
                var $input = $("<input/>")
                        .val(horarios[i].IdTreinamentoConfiguracaoHorario)
                        .attr("type", "radio")
                        .addClass("radio-horario")
                        .attr("name", "radIdHorario");
                if (!horarios[i].FlDisponivel)
                    $input.attr("disabled", "disabled");
                var $span = $("<span/>").html("&nbsp;" + horarios[i].DsHora);
                var $label = $("<label/>");

                $label.append($input).append($span);
                $("#horarios").append($label);
            }
        } else {
            Turba.alerta(response.Data);
        }
    });
}

function btnAdicionarParticipante_Click() {
    var $liParticipante = $("<li/>").addClass("multiLines").addClass("participantes");

    var $spanNome = $("<span/>")
        .addClass("block")
        .addClass("letters3")
        .append($("<label/>").html("Nome (*):"))
        .append($("<input/>").attr("type", "text").addClass("txtField").addClass("participante-nome").attr("maxlength", "50"));

    var $spanEmail = $("<span/>")
        .addClass("block")
        .addClass("letters3")
        .append($("<label/>").html("E-mail (*):"))
        .append($("<input/>").attr("type", "text").addClass("txtField").addClass("participante-email").attr("maxlength", "50"));

    var $spanRemover = $("<span/>")
        .addClass("block")
        .addClass("letters3")
        .append($("<label/>").html("Remover:"))
        .append($("<button/>").attr("type", "button").addClass("orange").addClass("btOrange").addClass("participante-remover").html("Remover"));

    $liParticipante
        .append($spanNome)
        .append($spanEmail)
        .append($spanRemover);
    if (GetParticipantesSize() == 0)
        $(".horarios").after($liParticipante);
    else
        $("li.participantes").last().after($liParticipante);
};

function getTomorrow(date) {
    return new Date(date.getFullYear(), date.getMonth(), date.getDate() + 1);
}
var configDatePicker = {
    minDate: (function () {
        var tmpDate = new Date();
        while (!IsDiaUtil(tmpDate)[0]) {
            tmpDate = getTomorrow(tmpDate);
        }
        return tmpDate;
    })(),
    beforeShowDay: IsDiaUtil,
    onSelect: function (dateText, inst) {
        GetHorarios(dateText);
    }
};

function IsDiaUtil(data) {
    var weekDay = data.getDay();
    var dia = data.getDate();
    var mes = data.getMonth();
    var ano = data.getFullYear();

    //verifica se já foi agendado
    var jaAgendado = false;
    var dtExcecao;
    for (i in agendados) {
        dtExcecao = eval("new " + agendados[i].DtFeriado.replace(/\//gi, ''));
        if (dia == dtExcecao.getDate() && mes == dtExcecao.getMonth() && ano == dtExcecao.getFullYear()) {
            jaAgendado = true;
            break;
        }
    }
    if (jaAgendado)
        return [false, ''];

    //Verifica se é sábado ou domingo
    if (weekDay == 0 || weekDay == 6) { //0 is sunday and 6 is saturday
        //Verifica se existe exceção a este dia
        var isComercial = false;
        for (i in diasComerciais) {
            dtExcecao = eval("new " + diasComerciais[i].DtFeriado.replace(/\//gi, ''));
            if (dia == dtExcecao.getDate() && mes == dtExcecao.getMonth() && ano == dtExcecao.getFullYear()) {
                isComercial = true;
            }
        }
        return [isComercial, ''];
    } else {
        var isComercial = true;
        for (i in feriados) {
            dtExcecao = eval("new " + feriados[i].DtFeriado.replace(/\//gi, ''));
            if (dia == dtExcecao.getDate() && mes == dtExcecao.getMonth() && ano == dtExcecao.getFullYear()) {
                isComercial = false;
            }
        }
        return [isComercial, ''];
    }
}
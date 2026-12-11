/* ---- CONFIGURAÇÕES ---- */

/*Configuração para tradução do componente datepicker do jquery-ui
var DP_configuracaoPTBR = {
dateFormat: 'dd/mm/yy',
dayNames: ['Domingo', 'Segunda', 'Terça', 'Quarta', 'Quinta', 'Sexta', 'Sábado'],
dayNamesMin: ['D', 'S', 'T', 'Q', 'Q', 'S', 'S'],
dayNamesShort: ['Dom', 'Seg', 'Ter', 'Qua', 'Qui', 'Sex', 'Sáb'],
monthNames: ['Janeiro', 'Fevereiro', 'Março', 'Abril', 'Maio', 'Junho', 'Julho', 'Agosto', 'Setembro', 'Outubro', 'Novembro', 'Dezembro'],
monthNamesShort: ['Jan', 'Fev', 'Mar', 'Abr', 'Mai', 'Jun', 'Jul', 'Ago', 'Set', 'Out', 'Nov', 'Dez'],
nextText: 'Próximo',
prevText: 'Anterior'
};
$(document).ready(function () {
$.datepicker.setDefaults(DP_configuracaoPTBR);
});
*/
/* ---- END OF CONFIGURAÇÕES ---- */

jQuery.fn.simulaTab = function () {
    return this.each(function () {
        $(this).keypress(function (theEvt) {
            if (theEvt.keyCode == 13)
                $("#" + $(this).data("nexttab")).focus();
        });
    });
};

Turba = {
    alerta: function (strMsg, title) {
        alert(strMsg);
    },
    confirmacao: function (strMsg, callbackTrue, callbackFalse) {
        if (confirm(strMsg)) {
            if (typeof (callbackTrue) == "function")
                callbackTrue();
        } else {
            if (typeof (callbackFalse) == "function")
                callbackFalse();
        }
    }
}

var nomeCidadeSelecionada = "";
$(window).load(function () {
    nomeCidadeSelecionada = $.trim($("#city option:selected").text());
});
function track(categoria, acao, rotulo) {
    categoria = nomeCidadeSelecionada + "_" + categoria;
    if (typeof (rotulo) == "undefined") {
        var trackEvtArray = ['_trackEvent', categoria.toUpperCase(), acao.toUpperCase()];
        //_gaq.push(['_trackEvent', categoria, acao]);
    } else {
        var trackEvtArray = ['_trackEvent', categoria.toUpperCase(), acao.toUpperCase(), rotulo.toUpperCase()];
        ///_gaq.push(['_trackEvent', categoria, acao, rotulo]);
    }
    _gaq.push(trackEvtArray);
    if (typeof (console) == "object" && typeof (console.log) == "function") {
        //console.log("Track => " + trackEvtArray);
    }
    return true;
}

function ExecutaFuncao(endereco, argumentos, funcRetorno) {
    var strUrl = endereco;
    var data = JSON.stringify(argumentos, null, 2);
    var bReturn = null;
   // exibeAjaxLoader();
    jQuery.ajax({
        type: "POST",
        url: strUrl,
        timeout:60000,
        async: funcRetorno != null,
        data: data,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: ((funcRetorno != null) ? function (result) { funcRetorno(result.d); } : function (result) { bReturn = result.d; }),
        error: function (x, t, m) {
            if (t === "timeout") {
                ((funcRetorno != null) ? function (result) { funcRetorno('Atingiu o tempo limite'); } : function (result) { bReturn = 'Atingiu o tempo limite'; });
            } else {
                ((funcRetorno != null) ? function (result) { funcRetorno(t); } : function (result) { bReturn = t; });
            }
        }
    });

    if (funcRetorno == null)
        return bReturn;
}

function PegarEnderecoPagina() {
    return window.location.pathname;

    if (window.location.href.indexOf('?') >= 0)
        return window.location.href.split('?')[0];
    else if (window.location.href.indexOf('#') >= 0)
        return window.location.href.split('#')[0];
    else
        return window.location.href;
}

function ValidarEmail(email) {
    var reg = /^([A-Za-z0-9_\-\.])+\@([A-Za-z0-9_\-\.])+\.([A-Za-z]{2,4})$/;
    return reg.test(email);
}

function ValidarForcaSenha(nome, senha, spanForcaSenha) {
    if (senha.length < 6) {
        spanForcaSenha.html("Senha muito curta! A senha deve ter pelo menos 6 caracteres.");
        return 0;
    }
    else if (senha.toLowerCase() == nome.toLowerCase()) {
        spanForcaSenha.html("Senha igual ao nome! Informe uma senha diferente.");
        return 1;
    }
    else if (!/[0-9]/.test(senha)) {
        spanForcaSenha.html("A senha deve conter pelo menos um número (0-9)!");
        return 1;
    }
    else if (!/[a-zA-Z]/.test(senha)) {
        spanForcaSenha.html("A senha deve conter pelo menos uma letra (a-z)!");
        return 1;
    }
    else if (!/[a-z]/.test(senha) || !/[A-Z]/.test(senha)) {
        spanForcaSenha.html("É recomendável que a senha contenha caracteres minúsculos e maiúsculos (a-z)!");
        return 2;
    }
    else {
        var iChars = "!@#$%^&*()+=-[]\\\';,./{}|\":<>?";

        for (var i = 0; i < senha.length; i++) {
            if (iChars.indexOf(senha.charAt(i)) != -1) {
                spanForcaSenha.html("&nbsp;");
                return 4;
            }
        }

        spanForcaSenha.html("É recomendável que a senha contenha caracteres especiais (!@#$%^&*()+=-[]\\\';,./{}|\":<>?)!");
        return 3;
    }
}

var Validacao = {
    Hora: function (valor) {
        var tempos = valor.split(":");
        if (tempos.length != 2)
            return false;
        var hora = tempos[0];
        var minuto = tempos[1];
        if (hora < 0 || hora > 23)
            return false;
        if (minuto < 0 || minuto > 59)
            return false;
        return true;
    },
    Data: function (valor) {
        var valores = valor.split("/");
        if (valores.length != 3)
            return false;
        var dia = parseInt(valores[0]);
        var mes = parseInt(valores[1]);
        var ano = parseInt(valores[2]);
        var qtdDiasMes = { 1: 31, 2: (this.AnoBissexto(ano) ? 29 : 28), 3: 31, 4: 30, 5: 31, 6: 30, 7: 31, 8: 31, 9: 30, 10: 31, 11: 30, 12: 31 };
        if (mes < 0 || mes > 12)
            return false;
        if (dia < 0 || dia > qtdDiasMes[mes])
            return false;
        return true;
    },
    AnoBissexto: function (ano) {
        return (ano % 4 == 0 && ano % 100 != 0) || ano % 400 == 0;
    }
}

function ValidarData(obj) {
    var data = /^((0?[1-9]|[12]\d)\/(0?[1-9]|1[0-2])|30\/(0?[13-9]|1[0-2])|31\/(0?[13578]|1[02]))\/(19|20)?\d{2}$/;
    var valor = obj.value;

    if (valor != null && valor != "") {
        if (!data.test(valor)) {
            obj.value = '';
            Turba.alerta("Por favor entre com a data válida! (dd/mm/yyyy)");
            obj.focus();
            return false;
        }
    }
    return true;
}


function ValidarURL(obj) {

    if (obj.val() == "")
        return true;

    if (!(/(ftp|http|https):\/\/(\w+:{0,1}\w*@)?(\S+)(:[0-9]+)?(\/|\/([\w#!:.?+=&%@!\-\/]))?/.test(obj.val()))) {
        return false;
    }

    return true;
}

function ValidarCPF(strCPF) {
    var Soma;
    var Resto;
    Soma = 0;
    if (strCPF == "00000000000") return false;

    var algUnico = true;
    for (i = 1; algUnico && i < strCPF.length; i++) {
        algUnico = (strCPF[i - 1] == strCPF[i]);
    }
    if (algUnico)
        return false;

    for (i = 1; i <= 9; i++) Soma = Soma + parseInt(strCPF.substring(i - 1, i)) * (11 - i);
    Resto = (Soma * 10) % 11;

    if ((Resto == 10) || (Resto == 11)) Resto = 0;
    if (Resto != parseInt(strCPF.substring(9, 10))) return false;

    Soma = 0;
    for (i = 1; i <= 10; i++) Soma = Soma + parseInt(strCPF.substring(i - 1, i)) * (12 - i);
    Resto = (Soma * 10) % 11;

    if ((Resto == 10) || (Resto == 11)) Resto = 0;
    if (Resto != parseInt(strCPF.substring(10, 11))) return false;
    return true;
}

function FormataSomenteNumeros(valor) {
    return valor.replace(/\D/g, "")
}
function MascaraSomenteNumeros(campo) {
    campo.value = campo.value.replace(/\D/g, "")
}

function FormataCpf(campo) {
    var v = campo.value;
    v = v.replace(/\D/g, "").substr(0, 11);                   //Remove tudo o que não é dígito  
    v = v.replace(/(\d{3})(\d)/, "$1.$2");       //Coloca um ponto entre o terceiro e o quarto dígitos  
    v = v.replace(/(\d{3})(\d)/, "$1.$2");      //Coloca um ponto entre o terceiro e o quarto dígitos  de novo (para o segundo bloco de números)  
    v = v.replace(/(\d{3})(\d{1,2})$/, "$1-$2"); //Coloca um hífen entre o terceiro e o quarto dígitos  
    campo.value = v;
}


function BindInicio(TextoInicial, ddlOrigem) {
    $("<option value=\"\" selected=\"true\" >" + TextoInicial.toString() + "</option>").prependTo(ddlOrigem);
    return 0;
}

function IndexDdlValue(Valor, ddlOrigem) {
    ddlOrigem.val(ddlOrigem.find("[value=" + Valor + "]").val());
    return 0;
}

function IndexDdlText(Valor, ddlOrigem) {

    ddlOrigem.find("option").each(function () {
        if ($(this).igual(Valor)) {
            $(this).attr("selected", "selected");
            return false;
        }
    });
    return 0;
}

function BindDdlCidade(Objeto, ddlOrigem) {
    var options = "";
    ddlOrigem.find("option").remove();

    BindInicio("Selecione a Cidade", ddlOrigem);
    if (Objeto != null)
        for (var i = 0; i < Objeto.length; i++) {
            ddlOrigem.append($('<option></option>').val(Objeto[i].idCidade).html(Objeto[i].dsNome));
        }
    return 0;
}

function BindDdlBairro(Objeto, ddlOrigem) {
    var options = "";
    ddlOrigem.find("option").remove();

    BindInicio("Selecione o Bairro", ddlOrigem);

    if (Objeto != null)
        for (var i = 0; i < Objeto.length; i++) {
            ddlOrigem.append($('<option></option>').val(Objeto[i].IdBairro).html(Objeto[i].DsNome));
        }
    return 0;
}

//Método utilizado para popular drops (selects) e dar um alerta de forma genérica
function BindDDLGenerico(Objeto, ddlOrigem, campoCodigo, campoDecricao, mensagem) {
    var options = "";
    ddlOrigem.find("option").remove();

    BindInicio(mensagem, ddlOrigem);

    if (Objeto != null)
        for (var i = 0; i < Objeto.length; i++) {
            ddlOrigem.append($('<option></option>').val(Objeto[i][campoCodigo]).html(Objeto[i][campoDecricao]));
        }
    return 0;
}

function RetiraAcento(strToReplace) {
    str_acento = "áàãâäéèêëíìîïóòõôöúùûüçÁÀÃÂÄÉÈÊËÍÌÎÏÓÒÕÖÔÚÙÛÜÇ";
    str_sem_acento = "aaaaaeeeeiiiiooooouuuucAAAAAEEEEIIIIOOOOOUUUUC";
    var nova = "";
    for (var i = 0; i < strToReplace.length; i++) {
        if (str_acento.indexOf(strToReplace.charAt(i)) != -1) {
            nova += str_sem_acento.substr(str_acento.search(strToReplace.substr(i, 1)), 1);
        }
        else {
            nova += strToReplace.substr(i, 1);
        }
    }
    return nova;
}

(function ($) {

    $.fn.maxlength = function (options) {
        var settings = jQuery.extend(
		{
		    events: [], // Array of events to be triggerd
		    maxCharacters: 10, // Characters limit
		    status: true, // True to show status indicator bewlow the element
		    statusClass: "status", // The class on the status div
		    statusText: "letras restantes", // The status text
		    notificationClass: "notification", // Will be added to the emement when maxlength is reached
		    showAlert: false, // True to show a regular alert message
		    alertText: "Número de letras já atingiu o limite.", // Text in the alert message
		    slider: false // Use counter slider
		}, options);

        // Add the default event
        $.merge(settings.events, ['keyup']);

        return this.each(function () {
            var item = $(this);
            var charactersLength = $(this).val().length;

            // Update the status text
            function updateStatus() {
                var charactersLeft = settings.maxCharacters - charactersLength;

                if (charactersLeft < 0) {
                    charactersLeft = 0;
                }

                item.next("div").html("  " + charactersLeft + " " + settings.statusText);
            }

            function checkChars() {
                var valid = true;

                // Too many chars?
                if (charactersLength >= settings.maxCharacters) {
                    // Too may chars, set the valid boolean to false
                    valid = false;
                    // Add the notifycation class when we have too many chars
                    item.addClass(settings.notificationClass);
                    // Cut down the string
                    item.val(item.val().substr(0, settings.maxCharacters));
                    // Show the alert dialog box, if its set to true
                    showAlert();
                }
                else {
                    // Remove the notification class
                    if (item.hasClass(settings.notificationClass)) {
                        item.removeClass(settings.notificationClass);
                    }
                }

                if (settings.status) {
                    updateStatus();
                }
            }

            // Shows an alert msg
            function showAlert() {
                if (settings.showAlert) {
                    alert(settings.alertText);
                }
            }

            // Check if the element is valid.
            function validateElement() {
                var ret = false;

                if (item.is('textarea')) {
                    ret = true;
                } else if (item.filter("input[type=text]")) {
                    ret = true;
                } else if (item.filter("input[type=password]")) {
                    ret = true;
                }

                return ret;
            }

            // Validate
            if (!validateElement()) {
                return false;
            }

            // Loop through the events and bind them to the element
            $.each(settings.events, function (i, n) {
                item.bind(n, function (e) {
                    charactersLength = item.val().length;
                    checkChars();
                });
            });

            // Insert the status div
            if (settings.status) {
                item.after($("<div/>").addClass(settings.statusClass).html('-'));
                updateStatus();
            }

            // Remove the status div
            if (!settings.status) {
                var removeThisDiv = item.next("div." + settings.statusClass);

                if (removeThisDiv) {
                    removeThisDiv.remove();
                }

            }

            // Slide counter
            if (settings.slider) {
                item.next().hide();

                item.focus(function () {
                    item.next().slideDown('fast');
                });

                item.blur(function () {
                    item.next().slideUp('fast');
                });
            }

        });
    };
})(jQuery);


jQuery.fn.extend({
    igual: function (strcomparacao) {
        if (($(this).text() == "") || ($(strcomparacao) == ""))
            return false;
        else if (($(this).text() == "") && ($(strcomparacao) == ""))
            return true;
        else
            return (RetiraAcento($(this).text().toUpperCase()) == RetiraAcento(strcomparacao.toString().toUpperCase()));
    }
});

(function ($) {
    $.QueryString = function () {
        var a = window.location.search.substr(1).split('&');
        if (a == "") return {};
        var b = {};
        for (var i = 0; i < a.length; i++) {
            var p = a[i].split('=');
            if (p.length != 2) continue;
            b[p[0]] = decodeURIComponent(p[1].replace(/\+/g, " "));
        }
        return b;
    };
})(jQuery);

if (typeof String.prototype.endsWith !== 'function') {
    String.prototype.endsWith = function (suffix) {
        return this.indexOf(suffix, this.length - suffix.length) !== -1;
    };
}

function AdicionarFileUpload(elementoJQuery, completeFunction, multi, _endPoint) {
    var multiUpload = true;
    var theEndPoint = "FileUpload.ashx?file=upfile";
    if (typeof (multi) == "boolean")
        multiUpload = multi;
    if (typeof (_endPoint) == "string" && _endPoint.length > 0)
        theEndPoint = _endPoint;

    elementoJQuery.fineUploader(
    {
        multiple: multiUpload,
        request: {
            endpoint: theEndPoint
        },
        chunking: {
            enabled: false
        },
        display: {
            fileSizeOnSubmit: true
        },
        text:
        {
            uploadButton: "Enviar Arquivo",
            dragZone: "Solte os arquivos aqui para enviar.",
            formatProgress: "{percent}% de {total_size}"
        },
        failedUploadTextDisplay: {
            mode: 'custom',
            maxChars: 200,
            responseProperty: 'error',
            enableTooltip: true
        },
        validation:
        {
            allowedExtensions: extensoesPermitidas,
            sizeLimit: tamanhoMaximoArquivo
        },
        messages:
        {
            typeError: "O arquivo \"{file}\" tem um formato não permitido. Formatos permitidos: {extensions}.",
            sizeError: "O arquivo \"{file}\" é muito grande escolha outro arquivo. Tamanho maximo permitido é de: {sizeLimit}"
        }
    }).on('complete', function (event, id, fileName, responseJSON) {
        if (responseJSON.success && completeFunction) {
            completeFunction(responseJSON);
        }
    });
}

//---------------------- Métodos relativos a telas de listagem ----------------------

function RepopularGrid(urlBase) {
    //Manter a última ordenação
    if (urlBase.indexOf("order=") == -1) {
        var objQuery = $.QueryString();
        for (prop in objQuery) {
            if (prop == "order") {
                if (urlBase != null && urlBase.length > 0 && !urlBase.endsWith("&"))
                    urlBase += "&";
                urlBase += prop + "=" + objQuery[prop];
            }
        }
    }

    var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/" + "PopularGridAjax?" + urlBase);

    $(".pagination a").unbind('click');
    $(".perPage select").unbind('change');
    $(".order select").bind('change');

    $("#divGrid").html(retorno);

    BindControlesPaginacao();

    window.history.pushState({ htmlGrid: retorno }, null, PegarEnderecoPagina() + "?" + urlBase);
}

$(function () {
    BindControlesPaginacao();
});

function BindControlesPaginacao() {
    $(".pagination a").bind('click', function (event) {
        var urlLink = $(this).attr("href");
        if (urlLink.indexOf("?") >= 0)
            urlLink = urlLink.substring(urlLink.indexOf("?") + 1);
        RepopularGrid(urlLink);
        event.preventDefault();
        return false;
    });

    $(".perPage select").bind('change', function (event) {
        var objQuery = $.QueryString();
        var possuiQtd = false;
        var urlBase = "";
        for (prop in objQuery) {
            if (prop == "qtd") {
                urlBase += "qtd=" + $(event.target).find("option:selected").val() + "&";
                possuiQtd = true;
            }
            else
                urlBase += prop + "=" + objQuery[prop] + "&";
        }

        if (!possuiQtd)
            urlBase += "qtd=" + $(event.target).find("option:selected").val();
        else
            urlBase = urlBase.substring(0, urlBase.length - 1);

        RepopularGrid(urlBase);
    });


    $(".order select").bind('change', function (event) {
        var objQuery = $.QueryString();
        var possuiQtd = false;
        var urlBase = "";
        for (prop in objQuery) {
            if (prop == "order") {
                urlBase += "order=" + $(event.target).find("option:selected").val() + "&";
                possuiQtd = true;
            }
            else
                urlBase += prop + "=" + objQuery[prop] + "&";
        }

        if (!possuiQtd)
            urlBase += "order=" + $(event.target).find("option:selected").val();
        else
            urlBase = urlBase.substring(0, urlBase.length - 1);

        RepopularGrid(urlBase);
    });
}

window.onpopstate = function (event) {
    if (event.state != null && event.state.htmlGrid) {
        $(".pagination a").unbind('click');
        $(".perPage select").unbind('change');
        $(".order select").bind('change');

        $("#divGrid").html(event.state.htmlGrid);

        BindControlesPaginacao();
    }
};



//---------------------- Métodos relativos a telas de listagem (FIM) ----------------------

function BindCidades(DDLEstado, DDLCidade) {
    $(DDLEstado).change(function (evento) {
        evento.preventDefault();
        var valor = $(DDLEstado).find("option:selected").val();
        //console.log(valor);
        $("#ddlCidade option").remove();
        if (valor == "") {
            $(DDLCidade).append($("<option/>").val("").text("Selecione um estado primeiro"));
        } else {
            $(DDLCidade).append($("<option/>").val("").text("Carregando..."));
            ExecutaFuncao("Utilitarios.asmx/RecuperaCidades", { "cdUf": valor }, function (resposta) {
                $(DDLCidade).find("option").remove();
                $(DDLCidade).append($("<option/>").val("").text("Selecione uma cidade"));
                for (i in resposta) {
                    $(DDLCidade).append($("<option/>").val(resposta[i].IdCidade).text(resposta[i].DsNome));
                }
            });
        }
    });
}

function BindBairros(DDLCidade, DDLBairros) {
    $(DDLCidade).change(function (evento) {
        evento.preventDefault();
        var valor = $(DDLCidade).find("option:selected").val();
        //console.log("IDCIdade: " + valor.toString());
        $(DDLBairros).find("option").remove();
        if (valor == "") {
            $(DDLBairros).append($("<option/>").val("").text("Selecione uma cidade primeiro"));
        } else {
            $(DDLBairros).append($("<option/>").val("<option/>").text("Carregando..."));
            ExecutaFuncao("Utilitarios.asmx/RecuperaBairros", { "idCidade": valor }, function (resposta) {
                $(DDLBairros).find("option").remove();
                $(DDLBairros).append($("<option/>").val("").text("Selecione um bairro"));
                for (i in resposta) {
                    $(DDLBairros).append($("<option/>").val(resposta[i].IdBairro).text(resposta[i].DsNome));
                }
            });
        }
    });
}

String.prototype.rpad = function (character, size) {
    var l = this.length;
    var paddedText = this.toString();
    if (l < size) {
        for (i = l - 1; i < size - 1; i++) {
            paddedText = paddedText + character;
        }
    }
    return paddedText;
}

String.prototype.lpad = function (character, size) {
    var l = this.length;
    var paddedText = this.toString();
    if (l < size) {
        for (i = l - 1; i < size - 1; i++) {
            paddedText = character + paddedText;
        }
    }
    return paddedText;
}

function dateBrToEua(data) {
    var t1 = data.split(" ");
    t1[0] = t1[0].split("/").reverse().join("-");
    return t1.join(" ");
}
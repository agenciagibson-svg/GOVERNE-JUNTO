var largura;
var altura;
var exibindoMascaraSolzinho = false;
var tempoAtualizacaoChat = 3 * 1000; //5 segundos
$(window).resize(function () {
    atualizaDivLoading();
});

function exibeAjaxLoader() {
    $("#loading").fadeIn('fast');
}

function ocultaAjaxLoader(Funcao) {
    if (typeof (Funcao) == "undefined") {
        $("#loading").fadeOut('slow');
    } else {
        $("#loading").fadeOut('slow', Funcao);
    }
}

function atualizaDivLoading() {
    largura = parseInt($(window).innerWidth());
    altura = parseInt($(window).innerHeight());
    $("#loading").css("width", largura + "px");
    $("#loading").css("height", altura + "px");
    $("#loading .fundoBranco").css("left", (largura / 2) - 33 + "px");
    $("#loading .fundoBranco").css("top", (altura / 2) - 33 + "px");
}

function createChatElement(idUserDestino, strNomeUserDestino) {
    if ($(".chat-window[data-userid=" + idUserDestino + "]").size() == 0) {
        var elChat = $("<div/>")
        .addClass("chat-window showing")
        .attr("data-userid", idUserDestino)
        .append(
            $("<div/>")
                .addClass("chat-title")
                .html(strNomeUserDestino)
                .click(Callback_ChatTitle_Click))
        .append(
            $("<span/>")
                .addClass("chat-btnclose")
                .html("X")
                .click(Callback_ChatBTNClose_Click))
        .append(
            $("<div/>")
                .addClass("chat-content")
                .append($("<ul/>")))
        .append(
            $("<input/>")
                .attr("type", "text")
                .attr("placeholder", "Digite sua mensagem...")
                .addClass("chat-input")
                .keypress(Callback_ChatInput_Keypress));
        $("#divChats").append(elChat);
    }
}

function Callback_ChatBTNClose_Click() {
    $(this).parent().remove();
}

function Callback_ChatTitle_Click() {
    if ($(this).parent().hasClass("showing"))
        $(this).parent().removeClass("showing").animate({ bottom: "-227px" });
    else
        $(this).parent().addClass("showing").animate({ bottom: "0px" });
}

function Callback_ChatInput_Keypress(evento) {
    var keyCode = (evento.keyCode ? evento.keyCode : evento.which);
    if (keyCode == 13) { //13 == enter
        var idUsuarioChat = parseInt($(this).parent().data("userid"));
        var mensagem = $(this).val();
        var msgArea = $(this).parent().find(".chat-content")[0];
        if (mensagem.length > 0) {
            $(this).val(""); //Apaga o valor
            $(this).parent().find("ul").append(
                $("<li/>").append(
                    $("<span/>").addClass("username").html("Eu")
                )
                .append(
                    $("<br/>")
                )
                .append(mensagem)
            );
            ExecutaFuncao("ApiChat.asmx/EnviarMensagem",
            {
                idUsuarioPara: idUsuarioChat,
                mensagem: mensagem
            }, function (resposta) {

            });
            //console.log(msgArea);
            if (typeof (msgArea) != "undefined")
                msgArea.scrollTop = msgArea.scrollHeight;
        }
    }
}

function AdicionaMensagemChat(idUsuario, nomeSender, mensagem) {
    if ($(".chat-window[data-userid=" + idUsuario + "]").size() > 0) {
        $(".chat-window[data-userid=" + idUsuario + "] .chat-content ul").append(
                $("<li/>").append(
                    $("<span/>").addClass("username").html(nomeSender)
                )
                .append(
                    $("<br/>")
                )
                .append(mensagem)
            );
        var el = $(".chat-window[data-userid=" + idUsuario + "] .chat-content");
        if (el.size() > 0) {
            var msgArea = el[0];
            if (typeof (msgArea) != "undefined")
                msgArea.scrollTop = msgArea.scrollHeight;
        }
    }
}

function AtualizacaoChat() {
    ExecutaFuncao("ApiChat.asmx/GetMensagensUsuarioLogado", {}, function (response) {
        if (response.Status == 200) {
            var chats = response.Data; //Chats
            if (chats.length > 0) {
                for (i in chats) {
                    if ($(".chat-window[data-userid=" + chats[i].IdSender + "]").size() == 0) //Não existe essa janela de chat ainda, cria ela
                        createChatElement(chats[i].IdSender, chats[i].NomeSender);

                    //Appenda as mensagens no chat
                    var mensagens = chats[i].Messages;
                    if (mensagens.length > 0)
                        for (j in mensagens)
                            AdicionaMensagemChat(chats[i].IdSender, mensagens[j].Nome, mensagens[j].Message);
                }
            }
        }
    });
    setTimeout(AtualizacaoChat, tempoAtualizacaoChat);
}

$(document).ready(function () {
    $(document).on("click", "input[data-master=check]", function (evento) {
        if ($(this).data("sub-check") != "undefined") {
            var classeSubCheck = "." + $(this).data("childclass");
            var thisCheckStatus = $(this).is(":checked");
            if (thisCheckStatus) {
                $(classeSubCheck).attr("checked", "checked");
            } else {
                $(classeSubCheck).removeAttr("checked");
            }
            $(document).on("click", classeSubCheck, function (evento) {
                alert($(this).is(":checked"));
            });
        }
    });

    $("#txtNomeUsuarioBuscaChat").keyup(function () {
        var strNome = $(this).val();
        if (strNome.length > 0) {
            $("#ulUsuarios li").each(function () {
                var nome = $.trim($(this).html()).toString();
                //console.log(nome, strNome);
                if (!nome.match(new RegExp(strNome, 'gi'))) {
                    $(this).hide();
                } else {
                    $(this).show();
                }
            });
        } else {
            $("#ulUsuarios li").show();
        }
    });

    $("#ulUsuarios li").click(function () {

        var idTo = $(this).data("userid");

        //Tenta recuperar as 5 últimas mensagens enviadas
        /*
        ExecutaFuncao("ApiChat.asmx/RecuperaMensagensLidasNovoChat", {}, function (resposta) {
            if (resposta.Status == 200) {
                var mensagens = resposta.Data;
                if (mensagens.length > 0)
                    for (j in mensagens)
                        AdicionaMensagemChat(idTo, mensagens[j].Nome, mensagens[j].Message);
            }
        }); //*/

        createChatElement(idTo, $.trim($(this).html()));
        //Tenta setar o foco no elemento criado
        if ($(".chat-window[data-userid=" + idTo + "]").size() > 0) {
            $(".chat-window[data-userid=" + idTo + "] .chat-input").focus();
        }
    });

    if (typeof (HasUsuarioLogado) == "boolean" && HasUsuarioLogado)
        //AtualizacaoChat();

    $("form").submit(function () { return false; });
    $("#divChats .chat-btnclose").click(Callback_ChatBTNClose_Click);
    $("#divChats .chat-title").click(Callback_ChatTitle_Click);
    $("#divChats .chat-input").keypress(Callback_ChatInput_Keypress);

    //setAll chats on the bottom
    $("#divChats .chat-content").each(function () {
        //console.log(this);
        //console.log(this.scrollTop, this.scrollHeight);
        this.scrollTop = this.scrollHeight;
    });

    atualizaDivLoading();

    if ($('.flexslider').length > 0)
        flexslider();

    /*
    $("#loading").ajaxStart(function () {
    exibeAjaxLoader();
    });

    $("#loading").ajaxStop(function () {
    ocultaAjaxLoader();
    });
    //*/

    //    mobile();
    if (false){// (!IsMobile) {
        var timer;
        $(".main-header .login").mouseover(function () {
            if ($('.bkgLoginEvent').length == 0)
                $('<div class="bkgLoginEvent"></div>').appendTo('body')

            $('.bkgLoginEvent').unbind('click');
            $('.bkgLoginEvent').click(function () {
                $(".main-header .login fieldset:visible").fadeOut(500);
                $('.bkgLoginEvent').unbind('click');
                $('.bkgLoginEvent').remove();
            });

            $(".main-header .login fieldset").fadeIn(300);
            window.clearTimeout(timer);

            $(this).mouseout(function () {
                window.clearTimeout(timer);
                timer = window.setTimeout(function () {
                    $(".main-header .login fieldset:visible").fadeOut(500);
                    $(".main-header .login").unbind("mouseout")

                }, 500);
            });
        });
        boxSingleLine();
    } else {
        $("#lnkBlocoEntrar").toggle(function () {
            if ($('.bkgLoginEvent').length == 0)
                $('<div class="bkgLoginEvent"></div>').appendTo('body')
            $('.bkgLoginEvent').unbind('click');
            $('.bkgLoginEvent').click(function () {
                $(".main-header .login fieldset:visible").fadeOut(500);
                $('.bkgLoginEvent').unbind('click');
                $('.bkgLoginEvent').remove();
            });
            $(".main-header .login fieldset").fadeIn(300);
        }, function () {
            $(".main-header .login fieldset:visible").fadeOut(500);
        });
    }
});


function flexslider() {
    $('.flex-direction-nav:eq(0) li:first').addClass('flex-disabled')
    $('.flex-direction-nav:eq(1) li:first').addClass('flex-disabled')

    $('.flex-direction-nav li a').click(function () {
        var space = -96.798;
        var slides = $(this).parent('li').parent('ul').prev('div').children('ul');
        var slidesLiLength = $(slides).children('li').length;
        var operator = true;
        var time = 3;

        if (window.innerWidth <= 1024) {
            space = -92;
            time = 1;
        }

        if ($(this).hasClass('flex-prev'))
            operator = false;

        if (slidesLiLength < 3)
            return false;

        if ($(slides).attr('data-pos') === undefined)
            data_pos = 1;

        else {
            data_pos = parseInt($(slides).attr('data-pos')) + 1;

            if (!operator)
                data_pos = data_pos - 2
            if (data_pos < 0)
                data_pos = 0;
        }

        var calc = data_pos * 3;

        if (window.innerWidth <= 1024)
            calc = data_pos;

        if (!(calc >= slidesLiLength) || !(calc <= 0) && !operator) {
            $(slides).attr('data-pos', data_pos);

            var pos = space * data_pos;

            $(slides).children('li:first').animate({ marginLeft: pos + "%" }, 'slow')

            if (operator)
                $(this).parent('li').parent('ul').children('li').removeClass('flex-disabled');

            if (operator && (data_pos + time) >= slidesLiLength)
                $(this).parent('li').parent('ul').children('li:last-child').addClass('flex-disabled');
            if (data_pos == 0) {
                $(this).parent('li').parent('ul').children('li:first-child').addClass('flex-disabled');
            }
        }

        /*
        else
        {
        $(this).parent('li').parent('ul').children('li').removeClass('flex-disabled');
        $(this).parent('li').parent('ul').children('li:first').addClass('flex-disabled');
        }
        */
        return false;
    });
}


function boxSingleLine() {
    $(".blockBox.singleLine.comparison .nav li a").click(function () {
        if ($(this).parent("li").hasClass("active"))
            return false

        $(this).parent("li").parent("ul").children(".active").removeClass().parent("ul").parent("div").children(".classificated.active").hide();
        $(this).parent("li").addClass("active").parent("ul").parent("div").children(".classificated:not(.active)").fadeIn(500);

        $(this).parent("li").addClass("active").parent("ul").parent("div").children(".classificated:hidden").removeClass("active");
        $(this).parent("li").addClass("active").parent("ul").parent("div").children(".classificated:visible").addClass("active");
    });
}

function mobile() {
    $(".main-header nav h2 a").click(function () {
        var title = $(this).parent("h2").text();
        var _this = this;

        $(this).parent("h2").parent("nav").addClass("active").children("ul").show().addClass("slideTop in").prepend('<p class="close"><a href="javascript:;">Fechar</a><p><h2>' + title + '</h2>');
        $(this).parent("h2").parent("nav").children("ul").children("p.close").children("a").click(function () {
            $(_this).parent("h2").parent("nav").children("ul").removeClass("slideTop in").addClass("slideTop out");

            window.setInterval(function () {
                $(_this).parent("h2").parent("nav").removeClass("active").children("ul").removeClass("slideTop out").attr("style", "").children("h2").remove().next("p.close").remove();

            }, 1000);
        });
    });
}

function atualizaPosicaoGPS() {
    if (IsLoggedIn && IsMobile) {
        if (navigator.geolocation) {
            navigator.geolocation.getCurrentPosition(function (pos) {
                var lat = pos.coords.latitude;
                var lng = pos.coords.longitude;
                ExecutaFuncao("Utilitarios.asmx/AtualizaPosicaoGPS",
                        {
                            "idUsuario": IdUsuarioLogado,
                            "vrLatitudade": lat,
                            "vrLongitude": lng
                        }, function (resposta) { });
            },
                    function (error) {
                        switch (error.code) {
                            case error.PERMISSION_DENIED:
                                ExecutaFuncao("Utilitarios.asmx/AtualizaExibePosicao",
                                {
                                    "idUsuario": IdUsuarioLogado,
                                    "flExibePosicao": false
                                }, function (retorno) { });
                                break;
                            case error.POSITION_UNAVAILABLE:
                                console.warn("Não consegui localizar a posição.");
                                break;
                            case error.TIMEOUT:
                                console.warn("Timeout.");
                                break;
                            case error.UNKNOWN_ERROR:
                                console.warn("Erro desconhecido.");
                                break;
                        }
                    },
                    {
                        enableHighAccuracy: true
                    });
        } else {
            console.warn("Browser does not have geolocation support.");
        }
    }
}
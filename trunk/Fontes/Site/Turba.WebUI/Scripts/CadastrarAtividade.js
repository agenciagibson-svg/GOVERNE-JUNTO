var exibirFormularioEndereco = false;
var infoWindow;
var timer = 0;

$(window).load(function () {
    //Seta o mapa no local correto
    carregarNoMapa(enderecoInicial);
    objetoGravar.vrLatitude = marker.getPosition().jb;
    objetoGravar.vrLongitude = marker.getPosition().kb;
    objetoGravar.dsLogradouro = dsLogradouroCS;
    infoWindow = new google.maps.InfoWindow({ positionMiddleOfWindow: true });
    infoWindow.setContent("<br/>Você pode clicar e arrastar este ícone para<br/>posicionar o local correto de sua solicitação<br/><br/>");
    //infoWindow.open(map, marker);
    Wizard.max = 5;
});
var objDadosUsuario = null;
function ValidadaPassoDadosUsuario() {
    if (IsVereador) {
        objDadosUsuario = {
            "DsEmail": $("#txtEmailUsuario").val(),
            "DsNome": $("#txtNomeUsuario").val(),
            "DtNascimento": $("#txtDtNascimentoUsuario").val(),
            "DsTelefone": $("#txtTelefoneUsuario").val(),
            "CdSexo": ($("#radSexoM").is(":checked") ? "M" : "F"),
            "DsCep": $("#txtCepUsuario").val(),
            "CdUF": $("#ddlEstadoUsuario option:selected").val(),
            "IdCidade": $("#ddlCidadeUsuario option:selected").val(),
            "IdBairro": $("#ddlBairroUsuario option:selected").val(),
            "DsEndereco": $("#txtEnderecoUsuario").val(),
            "DsNumero": $("#txtNumeroEnderecoUsuario").val(),
            "DsComplemento": $("#txtComplementoUsuario").val()
        }
    } else {
        objDadosUsuario = null;
    }
    Wizard.moveTo(Wizard.active + 1);
    return false;
}
var arrayIdAssessores = new Array();
function CallbackSelecionaPolitico(evt) {
    arrayIdAssessores = new Array();
    $("#ulAssessores li").remove();
    if ($(".radio-politico-select:checked").length > 0) {
        $(".radio-politico-select:checked").each(function () {
            var id = $(this).data("idpolitico");
            arrayIdAssessores.push(id);
            $("#ulAssessores").append($("<li/>").html($.trim($(this).parent().parent().find(".nome-politico").html())));
        });
        objetoGravar.idsAssessores = arrayIdAssessores;
    } else {
        $("#ulAssessores").append($("<li/>").html("Nenhum assessor selecionado"));
        objetoGravar.idsAssessores = new Array();
    }

    /*//evt.preventDefault();
    var isChecked = $(this).attr("checked") == "checked";
    if (!isChecked) {
    objetoGravar.idPolitico = null;
    $("#spanVereador").html("Nenhum vereador foi selecionado");
    }else{
    objetoGravar.idPolitico = $(this).data("idpolitico");
    $("#spanVereador").html($(this).parent().parent().find(".nome").html());
    }*/

}
function AbreJanelaConviteFacebook() {
    FB.ui(
    {
        method: 'apprequests',
        message: 'Convide seus amigos para o OSUberlandia',
        filters: ['app_non_users'],
        title: "Convide seus amigos",
        display: displayTipo
    },
    function (resp) {
        //console.log(resp);
    });
}
function ExibirAreaVereador() {
    $("#divAreaVereador").slideUp('fast', function () {
        $("#areaVereadorSelecao").slideDown('fast', function () {
            Wizard.redefineAll();
            /*$("#div-scroll-pane").mCustomScrollbar({
            scrollButtons: {
            enable: true
            }
            });*/
        });
    });
}

function CallbackClickImagemNomePolitico() {
    $(this).parent().find(".radio-politico-select")[0].click();
}

$(document).ready(function () {

    $("#btnPasso2Add").click(function (evento) {
        evento.preventDefault();
        $("#passo2Output").append($("#passo2Input option:selected"));
        $("#passo2Input option:selected").remove();
    });

    $("#btnPasso2Remove").click(function (evento) {
        evento.preventDefault();
        var idGrupo = $("#ddlGruposEleitor option:selected").val();
        if ($("#passo2Output option:selected").data("idgrupo") == idGrupo)
            $("#passo2Input").append($("#passo2Output option:selected"));
        else
            $("#passo2Output option:selected").remove();
    });
    $("#btnPasso2AddAll").click(function (evento) {
        evento.preventDefault();
        var idGrupo = $("#ddlGruposEleitor option:selected").val();
        $("#passo2Input option").each(function () {
            $("#passo2Output").append($(this));
        });
        $("#passo2Input option").remove();
    });
    $("#btnPasso2RemoveAll").click(function (evento) {
        evento.preventDefault();
        var idGrupo = $("#ddlGruposEleitor option:selected").val();
        $("#passo2Output option").each(function () {
            if ($(this).data("idgrupo") == idGrupo) {
                //console.log($(this).data("idgrupo"));
                $("#passo2Input").append($(this));
            } else {
                $(this).remove();
            }
        });

    });

    $("#ddlGruposEleitor").change(function () {
        var value = $(this).find("option:selected").val();

        //Pego os valores que já está lá e que são do mesmo grupo que eu, para poder excluir
        var jaSelecionados = new Array();
        $("#passo2Output option[data-idgrupo=" + value + "]").each(function () {
            jaSelecionados.push($.trim($(this).val()));
        });
        //console.log('Já selecionados: ', jaSelecionados);

        $("#passo2Input option").remove();
        if (value != "") {
            ExecutaFuncao(PegarEnderecoPagina() + "/RecuperaEleitores",
                    {
                        idGrupoEleitor: value,
                        jaSelecionados: jaSelecionados
                    }, function (resposta) {
                        if (resposta.Status == 200) {
                            for (i in resposta.Data) {
                                $("#passo2Input").append(
                                    $("<option/>")
                                        .val(resposta.Data[i].IdEleitor)
                                        .text(resposta.Data[i].DsNome)
                                        .attr("data-idgrupo", value)
                                );
                            }
                        } else if (resposta.Status == 500) {
                            Turba.alerta("Tivemos um problema ao recuperar os eleitores!");
                            //console.log(resposta.Data);
                        }
                    });
        }
    });

    $("#checkAll").click(function () {
        var isChecked = $(this).is(":checked");
        $(".radio-politico-select").each(function () {
            if (isChecked)
                $(this).attr("checked", "checked");
            else
                $(this).removeAttr("checked");
        });
    });

    $(".radio-politico-select").click(function () {
        var allChecked = true;
        $(".radio-politico-select").each(function () {
            allChecked = allChecked && $(this).is(":checked");
        });
        if (allChecked)
            $("#checkAll").attr("checked", "checked");
        else
            $("#checkAll").removeAttr("checked");
    });

    /*$(".radio-politico-select").click(function () {
    var onClickIsChecked = $(this).attr("checked") == "checked";
    var $theCheck = this;
    $(".radio-politico-select").each(function () {
    if ($theCheck != this) {
    $(this).removeAttr("checked");
    }
    });
    });*/

    $("#txtDataInicioAtividade").mask("99/99/9999");
    $("#txtDataTerminoAtividade").mask("99/99/9999");
    $("#txtHoraInicioAtividade").mask("99:99");
    $("#txtHoraTerminoAtividade").mask("99:99");
    $("#txtDataInicioAtividade").datepicker();
    $("#txtDataTerminoAtividade").datepicker();

    $(".nome-politico, .img-politico").click(CallbackClickImagemNomePolitico);

    $("#txtFiltroVereador").bind('keyup', function (evento) {
        if ($.trim($(this).val()) == "") {
            $("#selecao-vereador > li").show();
        } else {
            var $txt = $(this);
            $("#selecao-vereador > li .nome").each(function () {
                var nome = $.trim($(this).html());
                var strBusca = $.trim($txt.val().toLowerCase());
                //console.log(nome + " - " + strBusca + " - " + nome.indexOf(strBusca)); Descomentar para debug
                if (nome.toLowerCase().indexOf(strBusca) >= 0) {
                    $(this).parent().show();
                    //$("#div-scroll-pane").mCustomScrollbar("update"); //update scrollbar according to newly loaded content
                    //$("#div-scroll-pane").mCustomScrollbar("scrollTo", "top", { scrollInertia: 200 }); //scroll to top
                } else {
                    $(this).parent().hide();
                }
            });
        }
    });

    $("#selecao-vereador > li input[type=checkbox]").click(CallbackSelecionaPolitico);

    $("#selecao-vereador > li #imgPolitico, #selecao-vereador > li .nome").bind('click', function () {

    });

    $(".radio-politico-select").bind('click', CallbackSelecionaPolitico);

    $("#ddlPolitico").bind('change', function (evt) {
        var conteudo = "";
        if ($(this).val() == "") {
            conteudo = "Não foi selecionado um vereador";
            objetoGravar.idPolitico = null;
        } else {
            conteudo = $(this).find("option:selected").text();
            objetoGravar.idPolitico = $(this).find("option:selected").val();
        }
        $("#spanVereador").html(conteudo);
    });

    $("#txtCep").mask("99999-999");
    $("#ddlEstado").change(function () { PopulaCidade($("#ddlEstado option:selected").val()); AtualizaEndereco(); });
    $("#ddlCidade").change(function () { PopulaBairro($("#ddlCidade option:selected").val()); AtualizaGoogle(2); AtualizaEndereco(); AtualizaVereadores(); });
    $("#ddlBairro").change(function () { AtualizaEndereco(); });
    $("#txtCep").blur(function () { PopulaCep($("#txtCep").val()); });
    $("#ddlEstado, #ddlCidade, #ddlBairro, #txtEndereco, #txtNumero").bind('blur', function () { AtualizaEndereco(); });

    $("#txtDtNascimentoUsuario").mask("99/99/9999");
    $("#txtTelefoneUsuario").mask("(99) 9999-9999");
    $("#txtCepUsuario").mask("99.999-999");
    $("#ddlEstadoUsuario").change(function () { PopulaCidadeUsuario($(this).find("option:selected").val()); });
    $("#ddlCidadeUsuario").change(function () { PopulaBairroUsuario($(this).find("option:selected").val()); });

    $("form").submit(function (evt) { evt.preventDefault(); return false; });
    var $wizard = $("#wizard");

    //Define wizard size
    //    $wizard.css("height", $wizard.find(".internal-wizard[data-passo=1]").height());

    //Redefine wizard internals size and underlay size
    Wizard.redefineUnderlay();
    Wizard.redefineInternals();

    $wizard.find(".internal-wizard-button").click(function (evento) {
        evento.preventDefault();
        var passoAtual = $wizard.find(".active-step").data("passo");
        var maxPassos = $wizard.find(".internal-wizard").last().data("passo");
        if ($(this).data("tipo") == "avancar") {
            if (passoAtual < maxPassos) {
                Wizard.moveTo(++passoAtual);
            }
        } else if ($(this).data("tipo") == "voltar") {
            if (passoAtual > 1) {

                if (passoAtual == 5 && !exibirFormularioEndereco) {
                    Wizard.moveTo(passoAtual - 2);
                }
                else
                    Wizard.moveTo(--passoAtual);
            }
        }
        return false;
    });
});

function AtualizaVereadores() {
    objetoGravar.idPolitico = null;
    $("#selecao-vereador li").remove();
    $("#spanVereador").html("Não foi selecionado um vereador");
    if ($("#ddlCidade option:selected").val() != "") {
        var idCidade = $("#ddlCidade option:selected").val();
        ExecutaFuncao(PegarEnderecoPagina() + "/AtualizaPoliticos", { "idCidade": idCidade }, function (resposta) {
            for (i in resposta) {
                var elLi = $("<li/>").css("cursor", "pointer");
                var elDiv = $("<div/>");
                var elRadio = $("<input/>").attr("type", "checkbox")
                                           .attr("data-idpolitico", resposta[i].IdUsuarioPolitico)
                                           .attr("name", "vereador")
                                           .addClass("radio-politico-select")
                                           .bind('click', CallbackSelecionaPolitico);
                elDiv.append(elRadio);
                var elImg = $("<img/>").attr("src", resposta[i].DsPathImagem)
                                       .attr("width", "50")
                                       .attr("height", "50")
                                       .bind('click', CallbackClickImagemNomePolitico);
                var elDivNome = $("<div/>")
                                .addClass("nome")
                                .html(resposta[i].DsNome)
                                .bind('click', CallbackClickImagemNomePolitico);
                elLi.append(elDiv);
                elLi.append(elImg);
                elLi.append(elDivNome);
                $("#selecao-vereador").append(elLi);
            }
        });
    }
}

function AtualizaEndereco() {
    var zoom;
    var endereco = "";

    if ($("#txtEndereco").val() != "")
        endereco += $("#txtEndereco").val() + ", ";

    if ($("#txtEndereco").val() != "" && $("#txtNumero").val() != "")
        endereco += $("#txtNumero").val() + ", ";

    if ($("#ddlBairro option:selected").val() != "")
        endereco += $("#ddlBairro option:selected").text() + ", ";

    if ($("#ddlCidade option:selected").val() != "")
        endereco += $("#ddlCidade option:selected").text() + ", ";

    if ($("#ddlEstado option:selected").val() != "")
        endereco += $("#ddlEstado option:selected").text() + ", ";


    //ZOOM DEFINITION

    if ($("#ddlEstado option:selected").val() != "")
        zoom = 5;
    if ($("#ddlCidade option:selected").val() != "")
        zoom = 11;
    if ($("#ddlBairro option:selected").val() != "")
        zoom = 14;
    if ($("#txtEndereco").val() != "")
        zoom = 16;

    endereco = endereco.substr(0, endereco.length - 2);
    objetoGravar.dsLogradouro = $("#txtEndereco").val();

    objetoGravar.vrNumeroLogradouro = $("#txtNumero").val();
    carregarNoMapa(endereco, zoom);
    objetoGravar.vrLatitude = marker.getPosition().jb;
    objetoGravar.vrLongitude = marker.getPosition().kb;
    //setTimeout(function () { infoWindow.open(map, marker); }, 500);
}

$(window).resize(function () {
    //Redefine wizard internals size and underlay size
    window.clearTimeout(timer);
    //console.log([$(window).width(), "in"]);
    timer = window.setTimeout(resizeTimer, 200);
});
var lastWidth = $(window).width();
function resizeTimer() {
    var atualWidth = $(window).width();
    //console.log([atualWidth, "out"]);
    if (lastWidth != atualWidth) {
        Wizard.redefineAll();
        lastWidth = atualWidth;
        //console.log("mudou largura");
    }
}

var Wizard = {
    active: 1,
    max: $("#wizard .internal-wizard").size(),
    lastRedefinePosition: null,
    milisecondsBeforeResize: 350,
    moveTo: function (passo, reposiciona) {
        var reposicionar = true;
        if (typeof (reposiciona) == "boolean")
            reposicionar = reposiciona;
        this.active = passo;
        var blockSize = $("#wizard").width();
        var left = (passo - 1) * blockSize;
        $("#wizard .internal-wizard.active-step").removeClass("active-step");
        $("#wizard .internal-wizard[data-passo=" + passo + "]").addClass("active-step");
        $("#wizard .wizard-underlay").animate({
            left: (left * -1) + "px"
        }, 350, 'linear');
        //        $("#wizard").animate({
        //            height: $("#wizard .internal-wizard.active-step").height()
        //       });

        if (reposicionar) {
            var toPos = 150;

            if (window.innerWidth >= 1024)
                toPos = 400 //$(".menu-passos-cadastro-solicitacao").offset().top

            $("html,body").animate({ scrollTop: toPos });
        }
        for (i = 1; i <= this.max; i++) {
            $(".menu-passos-cadastro-solicitacao").removeClass("passo" + i);
        }
        for (i = 1; i <= this.active; i++) {
            $(".menu-passos-cadastro-solicitacao").addClass("passo" + i);
        }

    },
    redefineUnderlay: function () {
        $("#wizard .wizard-underlay").css({ "width": ($("#wizard").width() * $("#wizard .internal-wizard").last().data("passo")) + "px" });
    },
    redefineInternals: function () {
        $("#wizard .internal-wizard").css({ "width": $("#wizard").width() + "px" });
    },
    redefinePositionActive: function () {
        this.moveTo(this.active);
    },
    redefineAll: function () {
        this.redefineUnderlay();
        this.redefineInternals();
        this.redefinePositionActive();
    },
    next: function () {
        Wizard.moveTo(this.active + 1);
    },
    prev: function () {
        Wizard.moveTo(this.active - 1);
    }
};

$(document).ready(function () {
    AdicionarFileUpload($("#lblUploadArquivo"), FileUploadCompleteCallback);
    ExibirOcultarLabelsUpload();
    $('#txtDescricao').maxlength({
        maxCharacters: 1000,
        status: true
    });

    $(".internal-option").click(function () {
        if (!$(this).hasClass("active")) {
            $(".internal-option.active").removeClass("active");
            $(this).addClass("active");
        }
    });

    $(".opcao-segmento").click(function () {
        idSegmentoSelecionado = $(this).data("idsegmento");
        objetoGravar.idSegmento = idSegmentoSelecionado;
        $("#spanSegmento").html($(this).data("nomesegmento"));
        var obj = { "IdSegmento": idSegmentoSelecionado };
        ExecutaFuncao(PegarEnderecoPagina() + "/CarregarTipoSolicitacao", obj, function (retorno) {
            $("#tipoSolicitacao li").remove(); //Destruo os anteriores
            for (i in retorno) {
                $("#tipoSolicitacao").append(
                    $('<li></li>').attr("data-idtiposolicitacao", retorno[i].IdTipoSolicitacao).append(
                        $('<div></div>').addClass('tipo-solicitacao-wizard').html("<span class='radio-check'></span>" + retorno[i].DsTipoSolicitacao)
                    )
                );
            }
            $("#tipoSolicitacao li").click(RealizaAcaoSegundoPassoCallback);
            $("#wizard .internal-wizard[data-passo=1] .wizard-control .right").attr("src", "Images/SetaProximo.png").removeAttr("onclick").unbind("click").bind("click", function () {
                Wizard.moveTo(2);
            });
            Wizard.moveTo(2);
        });
    });

});

function validaPasso3() {
    if ($("#txtTituloSolicitacao").val() == "") {
        $("#txtTituloSolicitacao").focus();
        alert("Por favor, preencha o título da solicitação.");
        return false;
    }

    //Valida datas e horas
    var dataInicio = $("#txtDataInicioAtividade").val();
    var dataTermino = $("#txtDataTerminoAtividade").val();
    var horaInicio = $("#txtHoraInicioAtividade").val();
    var horaTermino = $("#txtHoraTerminoAtividade").val();

    if (!Validacao.Data(dataInicio)) {
        $("#txtDataInicioAtividade").focus();
        Turba.alerta("Data fornecida é inválida.");
        return false;
    }

    if (!Validacao.Data(dataTermino)) {
        $("#txtDataTerminoAtividade").focus();
        Turba.alerta("Data fornecida é inválida.");
        return false;
    }

    var dtInicio = new Date(dataInicio.split("/")[2], dataInicio.split("/")[1], dataInicio.split("/")[0], 0, 0, 0, 0);
    var dtTermino = new Date(dataTermino.split("/")[2], dataTermino.split("/")[1], dataTermino.split("/")[0], 0, 0, 0, 0);

    if (dtInicio > dtTermino) {
        $("#txtDataTerminoAtividade").focus();
        Turba.alerta("Data de início não pode ser superior a data de término.");
        return false;
    }

    if (!Validacao.Hora(horaInicio)) {
        $("#txtHoraInicioAtividade").focus();
        Turba.alerta("Hora fornecida inválida.\nDeve estar no intervalo de 00:00 à 23:59");
        return false;
    }

    if (!Validacao.Hora(horaTermino)) {
        $("#txtHoraTerminoAtividade").focus();
        Turba.alerta("Hora fornecida inválida.\nDeve estar no intervalo de 00:00 à 23:59");
        return false;
    }

    try {
        var tHoraInicio = $("#txtHoraInicioAtividade").val().split(":")[0] * 60 + $("#txtHoraInicioAtividade").val().split(":")[1];
        var tHoraTermino = $("#txtHoraTerminoAtividade").val().split(":")[0] * 60 + $("#txtHoraTerminoAtividade").val().split(":")[1];
        if (tHoraInicio > tHoraTermino) {
            $("#txtHoraTerminoAtividade").focus();
            Turba.alerta("Hora de início da atividade não pode ser superior a hora de término.\nVerifique!");
            return false;
        }
    } catch (err) {
        Turba.alerta("Hora informada é inválida.\nVerifique!");
        return false;
    }

    if($("#txtLocal").val() == ""){
        $("#txtLocal").focus();
        alert("Por favor, preencha o local da atividade.");
        return false;
    }

    if ($("#txtDescricao").val() == "") {
        $("#txtDescricao").focus();
        alert("Por favor, preencha a descrição da atividade.");
        return false;
    }

    $("#spanTitulo").html($("#txtTituloSolicitacao").val());
    $("#spanDescricao").html($("#txtDescricao").val());
    objetoGravar.dsTituloSolicitacao = $("#txtTituloSolicitacao").val();
    objetoGravar.dsDescricaoSolicitacao = $("#txtDescricao").val();
    Wizard.moveTo(4);
    if (!boolIsDiferente) {
        exibirFormularioEndereco = false;
        OcultarFormEndereco();
    } else {
        ExibirFormEndereco();
    }
    return false;
}

function vaiPassoCincoEscondeMapa() {
    Wizard.moveTo(5);
    $("#liMapaParte5").hide();
}

function RealizaAcaoSegundoPassoCallback() {
    $("#tipoSolicitacao .tipo-solicitacao-wizard").removeClass("active");
    $(this).find(".tipo-solicitacao-wizard").addClass("active");
    idTipoSolicitacao = $(this).data("idtiposolicitacao");
    objetoGravar.idTipoSolicitacao = idTipoSolicitacao;
    $("#spanTipo").html($(this).find("div").html().match(/span\>(.*)$/i)[1]);

    $("#wizard .internal-wizard[data-passo=2] .wizard-control .right").unbind("click").removeAttr("onclick").attr("src", "Images/SetaProximo.png").bind("click", function () {
        Wizard.moveTo(3);
    });

    Wizard.moveTo(3);
}

var idSegmentoSelecionado = null;
var idTipoSolicitacao = null;

function mostraMapa() {
    $("#mapaparte4").css("visibility", "visible");
    $("#consegueindicar").hide();
    $("html,body").animate({
        scrollTop: $(".menu-passos-cadastro-solicitacao").offset().top
    });
}

var indiceArrayArquivos = 0;
var arrayArquivos = new Array();
function FileUploadCompleteCallback(resposta) {

    //Remove o file upload complete (lixo) que sobra após o upload
    $(".qq-upload-list li.qq-upload-success").remove();

    var objJavascript = resposta;
    indice = indiceArrayArquivos++;
    arrayArquivos[indice] = objJavascript;
    arrayArquivos[indice].DsTitulo = "";

    componente = 'deletearquivo' + indice.toString();
    componenteDemo = componente + "demo";
    if (objJavascript.tipo == "I") {
        $("#tbImagensAnexos").append('<li><a href="#"><img src="' + objJavascript.nomeNovo + '" /></a><span><a id="' + componente.toString() + '" href="' + objJavascript.nomeNovo + '" title="Excluir arquivo: ' + objJavascript.name + '" class="delete-arquivo">' + objJavascript.name + '</a></span></li>');
        $("#spanAnexos").append(
            $("<li/>").attr("id", componenteDemo).append(
                $("<img/>").attr("src", objJavascript.nomeNovo)
            )
        );
    }
    else if (objJavascript.tipo == "D") {
        $("#tbDocumentosAnexos").append('<li><a href="#"><img src="Images/sample/documentos.jpg" /></a><span><a id="' + componente.toString() + '" href="' + objJavascript.nomeNovo + '" title="Excluir arquivo: ' + objJavascript.name + '" class="delete-arquivo">' + objJavascript.name + '</a></span></li>');
        $("#spanAnexos").append(
            $("<li/>").attr("id", componenteDemo).append(
                $("<img/>").attr("src", "Images/sample/documentos.jpg")
            )
        );
    }
    else {
        $("#tbVideosAnexos").append('<li><a href="#"><img src="Images/sample/video.jpg" /></a><span><a id="' + componente.toString() + '"  href="' + objJavascript.nomeNovo + '" title="Excluir arquivo: ' + objJavascript.name + '" class="delete-arquivo">' + objJavascript.name + '</a></span></li>');
        $("#spanAnexos").append(
            $("<li/>").attr("id", componenteDemo).append(
                $("<img/>").attr("src", "Images/sample/documentos.jpg")
            )
        );
    }

    $("#" + componente).click(function (event) {
        ExcluirArquivo(this, componente, componenteDemo);

        indiceArrayArquivos--;

        var removeItem = objJavascript;
        arrayArquivos = jQuery.grep(arrayArquivos, function (value) {
            return value != removeItem;
        });

        ExibirOcultarLabelsUpload();

        event.preventDefault();

        return false;
    });

    ExibirOcultarLabelsUpload();
}

function ExibirOcultarLabelsUpload() {

    var flImagemInserido = false;
    var flVideoInserido = false;
    var flDocumentoInserido = false;

    $("#lblImagensInseridas").hide();
    $("#lblDocumentosInseridos").hide();
    $("#lblVideosInseridos").hide();

    for (var i = 0; i < arrayArquivos.length; i++) {

        if (arrayArquivos[i].tipo == "I") {
            flImagemInserido = true;
        }
        else if (arrayArquivos[i].tipo == "D") {
            flDocumentoInserido = true;
        }
        else if (arrayArquivos[i].tipo == "V") {
            flVideoInserido = true;
        }
    }

    if (flImagemInserido) $("#lblImagensInseridas").show();
    if (flVideoInserido) $("#lblVideosInseridos").show();
    if (flDocumentoInserido) $("#lblDocumentosInseridos").show();
    setTimeout(function () {
        Wizard.moveTo(Wizard.active, false);
    }, 850);
}

function ExcluirArquivo(objeto) {
    var excluir = confirm("Deseja realmente excluir o arquivo?");

    if (!excluir)
        return 0;

    var obj = { "FileName": $(objeto).attr("href") };
    ExecutaFuncao(PegarEnderecoPagina() + "/ExcluirArquivo", obj, function (retorno) {

        try {
            if (retorno == "") {
                var linha = $(objeto).parent().parent();
                var componente = $(objeto).attr("id");
                var componenteDemo = componente + "demo";
                $("#" + componenteDemo).remove();
                $(linha).remove();
                Turba.alerta("Arquivo excluido com sucesso!");
                Wizard.moveTo(Wizard.active);
                return false;
            }
            else {
                if (retorno == null) {
                    Turba.alerta("Erro nao tratado na exclusão do arquivo. Detalhe: " + window.location + "/ExcluirArquivo" + obj + FileName.toString());
                    return false;
                }
                else {
                    Turba.alerta(retorno);
                    return false;
                }
                return false;
            }
        } catch (e) {
            Turba.alerta(e.Message + window.location + "/ExcluirArquivo" + obj);
            return false;
        }
    });
}

var googleMap = {
    map: null,
    marker: null
}

function validaDdl(elementoDdl, nomeCampo) {
    if ($(elementoDdl).find("option:selected").val() == "") {
        Turba.alerta("Por favor, preencha o campo " + nomeCampo);
        $(elementoDdl).focus();
        return false;
    }
    return true;
}

function gotoPassoFinal2() {
    Wizard.moveTo(5);
    $(".wizard-control").show();
    $("#liMapaParte5").hide();
    return false;
}

function gotoPassoFinal() {

    if (!validaDdl($("#ddlEstado"), "Estado") || !validaDdl($("#ddlCidade"), "Cidade")) {
        return false;
    }

    CriaMapa($("#mapaLocalizacao")[0]);
    $("#liMapaParte5").show();
    objetoGravar.vrLatitude = marker.getPosition().lat();
    objetoGravar.vrLongitude = marker.getPosition().lng();
    //objetoGravar.dsLogradouro = $("#txtEnderecoG").val();
    objetoGravar.dsLogradouro = $("#txtEndereco").val();
    objetoGravar.vrNumeroLogradouro = $("#txtNumero").val();

    objetoGravar.idBairro = $("#ddlBairro option:selected").val();
    objetoGravar.idCidade = $("#ddlCidade option:selected").val();
    objetoGravar.idEstado = $("#ddlEstado option:selected").val();
    googleMap.map.setCenter(map.getCenter());
    googleMap.marker.position = marker.position;
    Wizard.moveTo(5);
    $(".wizard-control").show();
    return false;
}

function sendCadastro(el) {
    objetoGravar.arrayAnexos = arrayArquivos;
    objetoGravar["dadosUsuario"] = objDadosUsuario;
    Turba.confirmacao("Confirmar que os dados acima estão corretos?", function () {
        objetoGravar.vrLatitude = (objetoGravar.vrLatitude == null ? marker.getPosition().jb : objetoGravar.vrLatitude);
        objetoGravar.vrLongitude = (objetoGravar.vrLongitude == null ? marker.getPosition().kb : objetoGravar.vrLongitude);
        objetoGravar.idBairro = $("#ddlBairro option:selected").val();
        objetoGravar.idCidade = $("#ddlCidade option:selected").val();
        objetoGravar.idEstado = $("#ddlEstado option:selected").val();
        objetoGravar.dsLocal = $("#txtLocal").val();

        objetoGravar.dataInicio = $("#txtDataInicioAtividade").val() + " " + $("#txtHoraInicioAtividade").val();
        objetoGravar.dataTermino = $("#txtDataTerminoAtividade").val() + " " + $("#txtHoraTerminoAtividade").val();

        var arrayConvidados = new Array();
        $("#ddlPasso3Input option").each(function () {
            arrayConvidados.push($(this).val());
        });

        var arrayIdEleitoresConvidados = new Array();
        $("#passo2Output option").each(function () {
            arrayIdEleitoresConvidados.push($(this).val());
        });

        objetoGravar.convidadosExternos = arrayConvidados;
        objetoGravar.eleitoresConvidados = arrayIdEleitoresConvidados;
        //console.log("Caralho", objetoGravar);
        exibeAjaxLoader();
        $(this).attr("disabled", "disabled");
        ExecutaFuncao(PegarEnderecoPagina() + "/CadastrarSolicitacao", objetoGravar, function (retorno) {
            if (retorno == "") {
                Turba.alerta("Atividade inserida com sucesso!");
                location.href = "Default.aspx";
            } else {
                Turba.alerta(retorno);
                $(this).removeAttr("disabled");
                ocultaAjaxLoader();
            }
        });
    }, function () {
        Turba.alerta("Solicitação não foi gravada!");
    });
}

function CriaMapa(IdDivMapa) {
    var myOptions = {
        zoom: map.getZoom(),
        center: map.getCenter(),
        mapTypeId: map.getMapTypeId()
    };

    if (googleMap.map == null)
        googleMap.map = new google.maps.Map(IdDivMapa, myOptions);
    if (googleMap.marker == null) {
        googleMap.marker = new google.maps.Marker({
            map: googleMap.map,
            draggable: false,
            position: myOptions.center,
            clickable: false
        });
    } else {
        googleMap.marker.position = marker.position;
        //Refresh marker
        googleMap.marker.setMap(null);
        googleMap.marker.setMap(googleMap.map);
    }
}

function PopulaCidade(Estado) {

    obj = { "_Estado": Estado };

    ExecutaFuncao(PegarEnderecoPagina() + "/RetornaCidades", obj, function (cidades) {

        BindDdlCidade(cidades, $("#ddlCidade"));
    });

}

function PopulaCidadeUsuario(Estado) {
    if (Estado != "") {
        obj = { "_Estado": Estado };

        ExecutaFuncao(PegarEnderecoPagina() + "/RetornaCidades", obj, function (cidades) {

            BindDdlCidade(cidades, $("#ddlCidadeUsuario"));
        });
    } else {
        $("#ddlCidadeUsuario option").remove();
        $("#ddlCidadeUsuario").append($("<option/>").val("").text("Selecione um estado primeiro."));
    }

}

function PopulaBairro(Cidade) {

    obj = { "_IdCidade": Cidade };

    ExecutaFuncao(PegarEnderecoPagina() + "/RetornaBairros", obj, function (bairros) {

        BindDdlBairro(bairros, $("#ddlBairro"));

    });
}

function PopulaBairroUsuario(Cidade) {
    if (Cidade != "") {
        obj = { "_IdCidade": Cidade };

        ExecutaFuncao(PegarEnderecoPagina() + "/RetornaBairros", obj, function (bairros) {

            BindDdlBairro(bairros, $("#ddlBairroUsuario"));

        });
    } else {
        $("#ddlBairroUsuario option").remove();
        $("#ddlBairroUsuario").append($("<option/>").val("").text("Selecione uma cidade primeiro"));
    }
}


function PopulaCep(_Cep) {
    var obj = { "_Cep": _Cep };
    ExecutaFuncao(PegarEnderecoPagina() + "/RetornaEndereco", obj, function (cep_retorno) {
        if (cep_retorno) {
            if (cep_retorno.TipoEndereco < 0)
                Turba.alerta('Não foi possivel obter o CEP');
            else
                if (cep_retorno.TipoEndereco == 1) {
                    IndexDdlValue(cep_retorno.Uf, $("#ddlEstado"));
                    PopulaCidade(cep_retorno.Uf);
                    IndexDdlText(cep_retorno.Cidade, $("#ddlCidade"));
                    PopulaBairro($("#ddlCidade option:selected").val());
                    IndexDdlText(cep_retorno.Bairro, $("#ddlBairro"));
                    $("#txtEndereco").val(cep_retorno.Logradouro);
                    AtualizaGoogle(cep_retorno.TipoEndereco);
                }
                else if (cep_retorno.TipoEndereco == 2) {
                    IndexDdlText(cep_retorno.Cidade, $("#ddlCidade"));
                    AtualizaGoogle(cep_retorno.TipoEndereco);
                }
                else {
                    Turba.alerta('Cep não encontrado');
                }
        }
    });

}

function AtualizaGoogle(tipo) {

    endereco = $("#txtEndereco").val();
    numero = $("#txtNumero").val();
    cep = $("#txtCep").val();
    bairro = $("#ddlBairro option:selected").text();
    estado = $("#ddlEstado option:selected").text();
    cidade = $("#ddlCidade option:selected").text();
    busca = "";

    if (numero == null)
        numero = "";

    if (endereco == null)
        endereco = "";

    if (tipo == 1) {
        if (cep != "")
            busca = "cep  " + cep;
    }
    else if ((tipo == 2) && (cidade != ""))
        busca = cidade;

    if (busca != "") {
        $("#txtEnderecoG").val((busca));

        $("#btnEnderecoG").click();
    }
}

var objetoGravar = {
    idSegmento: null,
    idTipoSolicitacao: null,
    idBairro: null,
    idCidade: null,
    idEstado: null,
    idPolitico: null,
    dsLogradouro: null,
    vrNumeroLogradouro: null,
    dsTituloSolicitacao: null,
    dsDescricaoSolicitacao: null,
    vrLatitude: null,
    vrLongitude: null,
    arrayAnexos: null,
    idsAssessores: new Array()
};

function ExibirFormEndereco() {
    $("#divBotoesLocalizacao").hide();
    $("#fsetEnderecoSolicitacao").show();
    $("#wizard .internal-wizard[data-passo=4] .wizard-control").show();
    $("#mapaparte4").show();
    setTimeout(function () { infoWindow.open(map, marker); }, 500);
    exibirFormularioEndereco = true;
    $("#liMapaParte5").show();
    Wizard.redefineAll();
}
var retobj;

function PosicionaMapaViaGeolocation() {
    //Tenta geolocation
    if (navigator.geolocation) {
        //Tem geolocation, tento pegar a posição
        navigator.geolocation.getCurrentPosition(showPosition, showError, { enableHighAccuracy: true });
    }
}

function getDataReverseGeocoding(strObj, value) {
    var valueFinded = null;
    var obj;
    for (i in strObj.address_components) {
        var strResult = JSON.stringify(strObj.address_components[i]);
        if (strResult.indexOf(value) > -1) {
            obj = eval("(" + strResult + ")");
            valueFinded = obj.long_name;
            break;
        }
    }
    return valueFinded;
}

function showPosition(position) {
    var lat = position.coords.latitude;
    var lng = position.coords.longitude;
    marker.setPosition(new google.maps.LatLng(lat, lng));
    map.setCenter(marker.getPosition());

    ExecutaFuncao(PegarEnderecoPagina() + "/GetReverseGeocode", { "lat": lat, "lng": lng }, function (resposta) {
        var obj = eval("(" + resposta + ")");
        //console.log(obj);

        var estado;
        var cidade;
        var bairro;
        var endereco;
        var numero;
        retobj = obj;
        if (obj.status == "OK") {
            if (obj.results.length > 0) {
                if (obj.results[0].address_components.length > 0) {
                    estado = getDataReverseGeocoding(obj.results[0], "administrative_area_level_1");
                    cidade = getDataReverseGeocoding(obj.results[0], "\"locality\"");
                    bairro = getDataReverseGeocoding(obj.results[0], "sublocality");
                    endereco = getDataReverseGeocoding(obj.results[0], "route");
                    numero = getDataReverseGeocoding(obj.results[0], "street_number");
                    //console.log([estado, cidade, bairro, endereco, numero]);

                    //Preenche os campos
                    if (estado != null) {
                        if ($("#ddlEstado option").filter(function () { return $(this).html() == estado }).size() > 0) {
                            $("#ddlEstado option").removeAttr("selected");
                            $("#ddlEstado option").filter(function () { return $(this).html() == estado }).attr("selected", "selected");
                        }
                    }

                    if (cidade != null) {
                        if ($("#ddlCidade option").filter(function () { return $(this).html() == cidade }).size() > 0) {
                            $("#ddlCidade option").removeAttr("selected");
                            $("#ddlCidade option").filter(function () { return $(this).html() == cidade }).attr("selected", "selected");
                        }
                    }

                    if (bairro != null) {
                        if ($("#ddlBairro option").filter(function () { return $.trim($(this).html()) == $.trim(bairro) }).size() > 0) {
                            $("#ddlBairro option").removeAttr("selected");
                            $("#ddlBairro option").filter(function () { return $(this).html() == bairro }).attr("selected", "selected");
                        }
                    }

                    if (endereco != null) {
                        $("#txtEndereco").val(endereco);
                    }

                    if (numero != null) {
                        $("#txtNumero").val(numero);
                    }

                }
            }
        }

    });

}

function showError(error) {
    switch (error.code) {
        case error.POSITION_UNAVAILABLE:
            Turba.alerta("Não foi possível detectar sua posição via GPS, por favor, informe o endereço!");
            break;
        case error.TIMEOUT:
            Turba.alerta("Não foi possível detectar sua posição via GPS, por favor, informe o endereço!\nTente novamente em alguns instantes.");
            break;
        case error.UNKNOWN_ERROR:
            Turba.alerta("Devido a um problema será necessário digitar o endereço do local da solicitação.");
            break;
    }
}

function OcultarFormEndereco() {
    $("#divBotoesLocalizacao").show();
    $("#fsetEnderecoSolicitacao").hide();
    $("#mapaparte4").hide();
    $("#wizard .internal-wizard[data-passo=4] .wizard-control").hide();
}
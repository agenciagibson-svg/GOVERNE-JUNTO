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

        if ($("#ddlGrupos").size() > 0 && $("#ddlGrupos option:selected").val() == "") {
            $("#ddlGrupos").focus();
            Turba.alerta("Por favor, selecione um grupo.");
            return false;
        }

        if ($("#txtNomeUsuario").val() == "") {
            $("#txtNomeUsuario").focus();
            Turba.alerta("Por favor, preencha o campo nome.");
            return false;
        }

        if ($("#txtEmailUsuario").val() == "") {
            $("#txtEmailUsuario").focus();
            Turba.alerta("Por favor, preencha o campo e-mail.");
            return false;
        }

        if (!ValidarEmail($("#txtEmailUsuario").val())) {
            $("#txtEmailUsuario").focus();
            Turba.alerta("Por favor, preencha o campo e-mail corretamente.\nO E-mail fornecido é inválido.");
            return false;
        }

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
        };
    } else {
        objDadosUsuario = null;
    }
    Wizard.moveTo(Wizard.active + 1);
    return false;
}

function CallbackSelecionaPolitico(evt) {
    //evt.preventDefault();
    var isChecked = $(this).attr("checked") == "checked";
    if (!isChecked) {
        objetoGravar.idPolitico = null;
        $("#spanVereador").html("Nenhum vereador foi selecionado");
    } else {
        objetoGravar.idPolitico = $(this).data("idpolitico");
        $("#spanVereador").html($(this).parent().parent().find(".nome").html());
    }

}
function AbreJanelaConviteFacebook() {
    FB.ui(
    {
        method: 'apprequests',
        message: 'Convide seus amigos para o OSUberlandia'
        
    },
     function (response) {
         if (response && !response.error_message) {
             alert('Amigos convidados com sucesso.');
         } else {
             alert('Não foi possivel obter a lista de amigos.');
         }
     });
}
function ExibirAreaVereador() {
    $("#divAreaVereador").slideUp('fast', function () {
        $("#areaVereadorSelecao").slideDown('fast', function () {
            Wizard.redefineAll();
            $("#div-scroll-pane").mCustomScrollbar({
                scrollButtons: {
                    enable: true
                }
            });
        });
    });
}

function CallbackClickImagemNomePolitico() {
    $(this).parent().find(".radio-politico-select")[0].click();
}

$(document).ready(function () {

    $("#txtCepUsuario").blur(function () {
        if ($(this).val() == "")
            return;
        ExecutaFuncao("Utilitarios.asmx/RecuperaDadosCep", { cep: $(this).val() }, function (resposta) {
            if (resposta.Status == 200) {
                $("#txtEnderecoUsuario").val(resposta.Data.TipoLogradouro + " " + resposta.Data.Logradouro);
                $("#ddlEstadoUsuario").val(resposta.Data.Uf);
                var value = $("#ddlEstadoUsuario").find("option:selected").val();
                $("#ddlCidadeUsuario option").remove();
                if (value == "") {
                    $("#ddlCidadeUsuario").append($("<option/>").val("").text("Selecione um estado primeiro"));
                } else {
                    $("#ddlCidadeUsuario").append($("<option/>").val("").text("Carregando..."));
                    ExecutaFuncao("Utilitarios.asmx/RecuperaCidades", { cdUf: value }, function (respostaDDLEstado) {
                        $("#ddlCidadeUsuario option").remove();
                        $("#ddlCidadeUsuario").append($("<option/>").val("").text("Selecione uma cidade"));
                        for (i in respostaDDLEstado)
                            $("#ddlCidadeUsuario").append($("<option/>").val(respostaDDLEstado[i].IdCidade).text(respostaDDLEstado[i].DsNome));
                        var idCidade = $("#ddlCidadeUsuario option").filter(function () { return $(this).html() == resposta.Data.Cidade }).val();
                        $("#ddlCidadeUsuario").val(idCidade);

                        $("#ddlBairroUsuario option").remove();
                        if (value == "") {
                            $("#ddlBairroUsuario").append($("<option/>").val("").text("Selecione uma cidade"));
                        } else {
                            $("#ddlBairroUsuario").append($("<option/>").val("").text("Carregando..."));
                            ExecutaFuncao("Utilitarios.asmx/RecuperaBairros", { idCidade: idCidade }, function (respostaDLLCidade) {
                                $("#ddlBairroUsuario option").remove();
                                $("#ddlBairroUsuario").append($("<option/>").val("").text("Selecione um bairro"));
                                for (i in respostaDLLCidade)
                                    $("#ddlBairroUsuario").append($("<option/>").val(respostaDLLCidade[i].IdBairro).text(respostaDLLCidade[i].DsNome));

                                var idBairro = $("#ddlBairroUsuario option").filter(function () { return $(this).html() == resposta.Data.Bairro }).val();
                                $("#ddlBairroUsuario").val(idBairro);
                            });
                        }

                    });
                }

            }
        });
    });

    $(".radio-politico-select").click(function () {
        var onClickIsChecked = $(this).attr("checked") == "checked";
        var $theCheck = this;
        $(".radio-politico-select").each(function () {
            if ($theCheck != this) {
                $(this).removeAttr("checked");
            }
        });
    });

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
                    $("#div-scroll-pane").mCustomScrollbar("update"); //update scrollbar according to newly loaded content
                    $("#div-scroll-pane").mCustomScrollbar("scrollTo", "top", { scrollInertia: 200 }); //scroll to top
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

    $("form").submit(function () { return false; });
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

var idEleitor = null;

$(document).ready(function () {

    $("#txtEmailUsuario").blur(function () {
        idEleitor = null;
        ExecutaFuncao("CadastrarSolicitacao.aspx/RecuperaDadosEleitor",
            {
                email: $(this).val()
            }, function (resposta) {
                if (resposta.Status == 200) {
                    var dadosEleitor = resposta.Data;
                    $("#txtEmailUsuario").val(dadosEleitor.DsEmail);
                    $("#txtNomeUsuario").val(dadosEleitor.DsNome);
                    if (dadosEleitor.DtNascimento != null) {
                        var dtNascimento = eval("new " + "/Date(605934000000)/".replace(/\//gi, ''));
                        $("#txtDtNascimentoUsuario").val("" + (parseInt(dtNascimento.getDate())).toString().lpad("0", 2) + "/" + (parseInt(dtNascimento.getMonth()) + parseInt(1)).toString().lpad("0", 2) + "/" + dtNascimento.getFullYear() + "");
                    }
                    $("#txtTelefoneUsuario").val(dadosEleitor.DsTelefone);
                    if (dadosEleitor.CdSexo == "M")
                        $("#radSexoM").attr("checked", "checked");
                    if (dadosEleitor.CdSexo == "F")
                        $("#radSexoF").attr("checked", "checked");

                    $("#txtCepUsuario").val(dadosEleitor.DsCep);

                    if (dadosEleitor.CdUF != null) {
                        $("#ddlEstadoUsuario").val(dadosEleitor.CdUF);
                        if (dadosEleitor.IdCidade != null) {
                            ExecutaFuncao("Utilitarios.asmx/RecuperaCidades", { cdUf: dadosEleitor.CdUF }, function (respostaDDLEstado) {
                                $("#ddlCidadeUsuario option").remove();
                                $("#ddlCidadeUsuario").append($("<option/>").val("").text("Selecione uma cidade"));
                                for (i in respostaDDLEstado)
                                    $("#ddlCidadeUsuario").append($("<option/>").val(respostaDDLEstado[i].IdCidade).text(respostaDDLEstado[i].DsNome));

                                var idCidade = dadosEleitor.IdCidade;
                                $("#ddlCidadeUsuario").val(idCidade);

                                if ($("#ddlCidadeUsuario option").filter(function () { return $(this).val() == 1 }).size() > 0) {

                                    $("#ddlBairroUsuario option").remove();
                                    $("#ddlBairroUsuario").append($("<option/>").val("").text("Carregando..."));
                                    ExecutaFuncao("Utilitarios.asmx/RecuperaBairros", { idCidade: idCidade }, function (respostaDLLCidade) {
                                        $("#ddlBairroUsuario option").remove();
                                        $("#ddlBairroUsuario").append($("<option/>").val("").text("Selecione um bairro"));
                                        for (i in respostaDLLCidade)
                                            $("#ddlBairroUsuario").append($("<option/>").val(respostaDLLCidade[i].IdBairro).text(respostaDLLCidade[i].DsNome));

                                        $("#ddlBairroUsuario").val(dadosEleitor.IdBairro);
                                    });
                                }

                            });
                        }
                    }
                    //$("#ddlCidadeUsuario").val(dadosEleitor.);
                    //$("#ddlBairroUsuario").val(dadosEleitor.);
                    $("#txtEnderecoUsuario").val(dadosEleitor.DsEndereco);
                    $("#txtNumeroEnderecoUsuario").val(dadosEleitor.DsNumero);
                    $("#txtComplementoUsuario").val(dadosEleitor.DsReferencia);
                    $("#ddlGrupos").val(dadosEleitor.IdGrupoEleitor);
                    idEleitor = dadosEleitor.IdEleitor;
                }
            });
    });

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

    if ($("#txtDescricao").val() == "") {
        $("#txtDescricao").focus();
        alert("Por favor, preencha a descrição da solicitação.");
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
    if (objDadosUsuario != null) {
        objDadosUsuario["IdEleitor"] = idEleitor;
        objDadosUsuario.DtNascimento = null;
        objetoGravar["dtNascimentoEleitor"] = objDadosUsuario.DtNascimento;
    }
    else
        objetoGravar["dtNascimentoEleitor"] = null;
    
    objetoGravar.arrayAnexos = arrayArquivos;
    objetoGravar["dadosUsuario"] = objDadosUsuario;
    Turba.confirmacao("Confirmar que os dados acima estão corretos?", function () {
        objetoGravar.vrLatitude = (objetoGravar.vrLatitude == null ? marker.getPosition().jb : objetoGravar.vrLatitude);
        objetoGravar.vrLongitude = (objetoGravar.vrLongitude == null ? marker.getPosition().kb : objetoGravar.vrLongitude);
        objetoGravar.idBairro = ($("#ddlBairro option:selected").val() != "" ? $("#ddlBairro option:selected").val() : null);
        objetoGravar.idCidade = ($("#ddlCidade option:selected").val() != "" ? $("#ddlCidade option:selected").val() : null);
        objetoGravar.idEstado = ($("#ddlEstado option:selected").val() != "" ? $("#ddlEstado option:selected").val() : null);
        objetoGravar.idGrupo = ($("#ddlGrupos option:selected").length > 0 ? ($("#ddlGrupos option:selected").val() != "" ? $("#ddlGrupos option:selected").val() : null) : null);
        objetoGravar.mensagemFacebook = "";//($("#txtMensagemFacebook").val() == "" ? null : $("#txtMensagemFacebook").val());
        
        try {
            exibeAjaxLoader();
            $(this).attr("disabled", "disabled");

            //console.log(objetoGravar);

            ExecutaFuncao(PegarEnderecoPagina() + "/CadastrarSolicitacao", objetoGravar, function (retorno) {
                if (retorno == "") {
                    Turba.alerta("Solicitação inserida com sucesso!");
                    location.href = "MinhasSolicitacoes.aspx";
                } else {
                    Turba.alerta(retorno);
                    $(this).removeAttr("disabled");
                    ocultaAjaxLoader();
                }
            });
        }
        catch (err) {
            $(this).removeAttr("disabled");
            ocultaAjaxLoader();
            console.log(err.message);
        }

        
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
    arrayAnexos: null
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
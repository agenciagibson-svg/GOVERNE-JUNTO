var extensoesPermitidas = ["csv"];
var tamanhoMaximoArquivo = 2097152;
var telefonesJaAdicionados = new Array();
$(document).ready(function () {

    /*$("#txtMensagem").maxlength({
        maxCharacters: 160,
        status: true
    });*/

    $("#btnEnviar").click(function () {
        //Recupera os telefones
        var arrayTelefonesEnviar = new Array();

        //Telefones da lista CSV
        $("#telefonesInput option").each(function () {
            var telefone = $.trim($(this).val().split(",")[0]);
            var nome = $.trim($(this).val().split(",")[1]);
            arrayTelefonesEnviar.push(
            {
                DsNome: nome,
                DsNumero: telefone
            });
        });

        //Telefones do passo 2
        $("#passo2Output option").each(function () {
            var telefone = $.trim($(this).val().split(",")[0]);
            var nome = $.trim($(this).val().split(",")[1]);
            arrayTelefonesEnviar.push(
            {
                DsNome: nome,
                DsNumero: telefone
            });
        });

        //Telefones do passo 3
        $("#ddlPasso3Input option").each(function () {
            var telefone = $.trim($(this).val().split(",")[0]);
            var nome = $.trim($(this).val().split(",")[1]);
            arrayTelefonesEnviar.push(
            {
                DsNome: nome,
                DsNumero: telefone
            });
        });

        var mensagem = $("#txtMensagem").val();
        if (mensagem.length == 0) {
            $("#txtMensagem").focus();
            Turba.alerta("Por favor, preencha o campo mensagem!");
            return false;
        }
        //console.log(arrayTelefonesEnviar);
        ExecutaFuncao(PegarEnderecoPagina() + "/EnviarMensagens",
        {
            mensagem: mensagem,
            destinatarios: arrayTelefonesEnviar
        }, function (resposta) {
            if (resposta.Status == 200) {
                Turba.alerta("Mensagens enviadas com sucesso!");
                location.href = 'PainelPolitico.aspx';
            } else {
                Turba.alerta(resposta.Data);
            }
        });

    });

    $("form").submit(function (evt) { evt.preventDefault(); });

    //Simula tab nos 2 campos do passo 3
    $("[data-nexttab]").simulaTab();

    $("#txtTelefone").focusout(function () {
        var phone, element;
        element = $(this);
        element.unmask();
        phone = element.val().replace(/\D/g, '');
        if (phone.length > 10) {
            element.mask("(99) 99999-999?9");
        } else {
            element.mask("(99) 9999-9999?9");
        }
    }).trigger('focusout');

    $("#btnAdicionar").click(function () {
        var nome = $("#txtNome").val();
        var telefone = $("#txtTelefone").val().replace(/[\(\)\s-]/gi, '');
        if (nome.length == 0) {
            $("#txtNome").focus();
            Turba.alerta("Preencha o campo nome");
            return;
        }

        if (isNaN(telefone)) {
            $("#txtTelefone").focus();
            Turba.alerta("Preencha o campo telefone");
            return;
        }

        $("#ddlPasso3Input").append(
                $("<option/>")
                    .val(telefone + "," + nome)
                    .text(telefone + " - " + nome));
        $("#txtNome, #txtTelefone").val("");
        $("#txtNome").focus();
    });
    $("#btnPasso3Remover").click(function () {
        $("#ddlPasso3Input option:selected").remove();
    });

    $("#btnPasso2Add").click(function (evento) {
        evento.preventDefault();
        //$("#passo2Output").append($("#passo2Input option:selected"));
        //$("#passo2Input option:selected").remove();

        $("#passo2Input option:selected").each(function () {
            var value = $(this).val();
            var text = $(this).text();
            var telefone = value.split(",")[0];
            var nome = value.split(",")[1];
            var idGrupo = $(this).data("idgrupo");
            if (typeof (telefonesJaAdicionados[telefone]) == "undefined") {
                $("#passo2Output").append($("<option/>")
                    .val(value)
                    .text(text)
                    .data("idgrupo", idGrupo)
                    .attr("data-idgrupo", idGrupo));
                $(this).remove();
                telefonesJaAdicionados[telefone] = nome;
            }
        });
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
            //$("#passo2Output").append($(this));
            var value = $(this).val();
            var text = $(this).text();
            var telefone = value.split(",")[0];
            var nome = value.split(",")[1];
            var idGrupo = $(this).data("idgrupo");
            if (typeof (telefonesJaAdicionados[telefone]) == "undefined") {
                $("#passo2Output").append($("<option/>")
                    .val(value)
                    .text(text)
                    .data("idgrupo", idGrupo)
                    .attr("data-idgrupo", idGrupo));
                $(this).remove();
                telefonesJaAdicionados[telefone] = nome;
            }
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
        /*
        $("#passo2Output option[data-idgrupo=" + value + "]").each(function () {
            jaSelecionados.push($.trim($(this).val().split(",")[0]));
        });
        */
        for (i in telefonesJaAdicionados)
            jaSelecionados.push(i);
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
                                        .val(resposta.Data[i].DsTelefone + "," + resposta.Data[i].DsNome)
                                        .text(resposta.Data[i].DsTelefone + " - " + resposta.Data[i].DsNome)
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

    $("#btnRemoverPasso1").click(function () {
        $("#telefonesInput option:selected").remove();
    });

    AdicionarFileUpload($("#lblUploadArquivo"), FileUploadCompleteCallback, true, "FileUpload.ashx?file=csv");
    var $wizard = $("#wizard");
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

    Wizard.elemRepos = $("#elemRepos");
    Wizard.redefineUnderlay();
    Wizard.redefineInternals();

});

function FileUploadCompleteCallback(resposta) {
    $(".qq-upload-fail").remove();
    $(".qq-upload-success").remove();
    var telefone;
    var nome;
    if (resposta.success) {
        for (i in resposta.items) {
            telefone = resposta.items[i].numero;
            nome = resposta.items[i].nome;
            if (typeof (telefonesJaAdicionados[telefone]) == "undefined") {
                telefonesJaAdicionados[telefone] = nome;
                $("#telefonesInput").append(
                            $("<option/>")
                                .val(telefone + "," + nome)
                                .text(telefone + " - " + nome)
                        );
            } else {
                console.log(telefone, " já foi adicionado para ", nome);
            }
        }
    }
}

var Wizard = {
    active: 1,
    max: $("#wizard .internal-wizard").size(),
    elemRepos: $("#wizard"),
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

            /*if (window.innerWidth >= 1024)
            toPos = 400 //$(".menu-passos-cadastro-solicitacao").offset().top*/
            toPos = this.elemRepos.offset().top;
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
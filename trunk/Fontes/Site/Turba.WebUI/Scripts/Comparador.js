Comparador = {
    init: function () {
        Comparador.loadState();
        $('#state-select').change(Comparador.loadCity);
        $('#city-select').change(Comparador.loadNeighborhood);
        $('#comparator').change(Comparador.showSelect);
        $("#addComparison").bind('click', function (event) { Comparador.addComparison(); event.preventDefault(); return false; });
        Comparador.loadDatepicker();
    },

    loadDatepicker: function () {

        $("#to").datepicker({
            changeMonth: true,
            numberOfMonths: 1,
            minDate: "-1m",
            maxDate: 0
        });
        $("#from").datepicker({
            changeMonth: true,
            numberOfMonths: 1,
            minDate: "-1m",
            maxDate: 0,
            onSelect: function (selectedDate) {
                $("#to").val("");
                $("#to").datepicker("option", "minDate", selectedDate);
            }
        });

    },


    showSelect: function () {
        var value = $("#comparator").select().val();
        var select = $('#neighborhood-select, #city-select')
        select.find('option')
            .remove()
            .end()
            .append($('<option></option>').val("").html("Selecione"));
        $('#citySelect').hide();
        $('#neighborhoodSelect').hide();
        switch (value) {
            case "cidade":
                $('#citySelect').show();
                break;
            case "bairro":
                $('#citySelect').show();
                $('#neighborhoodSelect').show();
                break;
            default:
                $('#citySelect').hide();
                $('#neighborhoodSelect').hide();
                break;
        }
        Comparador.loadCity();
    },

    loadState: function () {
        ExecutaFuncao(PegarEnderecoPagina() + "/getState", function (data) {
            if (data && data.length > 0) {
                var select = $('#state-select,#neighborhood-select')
                select.find('option')
                .remove()
                .end()
                .append($('<option></option>').val("").html("Selecione"));
                for (var i = 0; i < data.length; i++) {
                    select.append(
                        $('<option></option>').val(data[i].id).html(data[i].name));
                }

                $('#city-select').attr('disabled', 'disabled');
                $('#neighborhood-select').attr('disabled', 'disabled');
                $('#citySelect').hide();
                $('#neighborhoodSelect').hide();
            }
        });
    },

    loadCity: function () {
        var value = $("#state-select").select().val();
        var selectCity = $('#city-select');
        $('#city-select,#neighborhood-select').find('option')
            .remove()
            .end()
            .append($('<option></option>').val("").html("Selecione")).attr('disabled', 'disabled');

        if (value) {
            var obj = { "stateId": value };
            ExecutaFuncao(PegarEnderecoPagina() + "/getCity", obj, function (data) {
                if (data && data.length > 0) {
                    selectCity.removeAttr('disabled');

                    for (var i = 0; i < data.length; i++) {
                        selectCity.append(
                            $('<option></option>').val(data[i].id).html(data[i].name));
                    }

                }
            });
        }

    },

    loadNeighborhood: function () {
        var value = $("#city-select").select().val();
        var selectNeighborhood = $('#neighborhood-select')
        selectNeighborhood.find('option')
            .remove()
            .end()
            .append($('<option></option>').val("").html("Selecione"));
        selectNeighborhood.attr('disabled', 'disabled');

        if (value) {
            var obj = { "cityId": value };
            ExecutaFuncao(PegarEnderecoPagina() + "/getNeighborhood", obj, function (data) {
                if (data && data.length > 0) {
                    selectNeighborhood.removeAttr('disabled');
                    for (var i = 0; i < data.length; i++) {
                        selectNeighborhood.append(
                            $('<option></option>').val(data[i].id).html(data[i].name));
                    }

                }
            });
        }
    },

    addComparison: function () {
        var valueState = "";
        var valueCity = "";
        var valueNeighborhood = "";

        var valueDateTo = $("#to").val();
        var valueDateFrom = $("#from").val();

        if (valueDateFrom == "") {
            Turba.alerta("Selecione a data inicial.");
            return false;
        }

        if (valueDateTo == "") {
            Turba.alerta("Selecione a data final.");
            return false;
        }

        var valueComparator = $("#comparator").select().val();
        var identify = 0;
        switch (valueComparator) {
            case "cidade":
                valueCity = $("#city-select").select().val();
                if (!valueCity) {
                    Turba.alerta("Selecione uma cidade");
                    return false;
                }
                identify = valueCity;
                break;
            case "bairro":
                valueNeighborhood = $("#neighborhood-select").select().val();
                if (!valueNeighborhood) {
                    Turba.alerta("Selecione um bairro");
                    return false;
                }
                identify = valueNeighborhood;
                break;
            default:
                valueState = $("#state-select").select().val();
                if (!valueState) {
                    Turba.alerta("Selecione um estado");
                    return false;
                }
                identify = valueState;
                break;
        }

        var existe = false;
        $("#tabs").find('.box').each(function () {
            if ($(this).data('identify') == identify) {
                existe = true;
                Turba.alerta("Comparador já existe.");
            }
        });

        if ((valueState || valueCity || valueNeighborhood) && !existe) {
            if ($(".box").length < 3) {
                var obj = { "stateId": valueState, "cityId": valueCity, "neighborhoodId": valueNeighborhood, "dateFrom": valueDateFrom, "dateTo": valueDateTo };
                ExecutaFuncao(PegarEnderecoPagina() + "/addComparison", obj, function (box) {
                    if (box.erro) {
                        Turba.alerta(box.erro);
                        return false;
                    }
                    if (box) {

                        var html_box = '<div class="box greyBox"> \
                                    <p class="close"><a href="#">Fechar</a></p> \
                                    <h2>{box_title}</h2> \
                                    <ul class="nav"> \
                                    </ul> \
                                    <p class="value"><span><label>{pos_aba}</label>º  {box_total}</span></p> \
                                </div>';

                        var html_aba = '<li class="aba"><a class="abaLink" href="#tab-{time}">{aba_title}</a></li>';
                        var html_aba_conteudo = '<li><a href="javascript:;"><span class="pos">{aba_id}°</span> <span class="points">{aba_total}</span> <span class="city">{aba_des}</span></a></li>';
                        var html_aba_vazia = '<li><a href="javascript:;"><span class="pos">{aba_count}°</span> <span class="city"></span></a></li>';
                        var html_aba_encontrado = '<li><span class="city">Nenhum registro encontrado.</span></li>';

                        html_box = $(html_box.replace('{box_title}', box.titulo).replace('{box_total}', box.valorTotal));

                        var categoria;
                        var item;
                        var ul;

                        for (x in box.categorias) {
                            var time = new Date().getTime();
                            ul = '<ul class="classificated" id="tab-{time}"><li><ul class="">{conteudo_aba}</ul></li></ul>';
                            categoria = box.categorias[x];
                            tmp_html_aba = html_aba.replace('{aba_title}', categoria.nome).replace('{time}', time + x);
                            html_box
                             .find('.nav').append(tmp_html_aba);

                            var tmp_html_aba_conteudo = "";
                            var idAba = 0;
                            if (categoria.itens.length > 0) {
                                for (y in categoria.itens) {
                                    item = categoria.itens[y]
                                    tmp_html_aba_conteudo += html_aba_conteudo.replace('{aba_des}', item.name).replace('{aba_id}', parseInt(idAba + 1, 10)).replace("{aba_total}", item.value);
                                    idAba++;
                                }

                                if (idAba < 8) {
                                    var restante = 8 - idAba;
                                    for (i = idAba; i < 8; i++) {
                                        tmp_html_aba_conteudo += html_aba_vazia.replace('{aba_count}', idAba + 1);
                                        idAba++;
                                    }

                                }

                            } else {
                                tmp_html_aba_conteudo += html_aba_encontrado;
                            }
                            ul = ul.replace("{conteudo_aba}", tmp_html_aba_conteudo).replace('{time}', time + x);
                            html_box.find(".nav").parent().append(ul);

                        }

                        html_box.find(".classificated:first").attr("class", "classificated active");
                        html_box.find(".nav").find(".aba:first").attr("class", "aba active");

                        sorted = false;

                        $("#tabs").find('.box').each(function (i) {
                            if (!sorted && $(this).data('score') < box.valorTotal) {
                                $(this).before(html_box);
                                sorted = true;
                            }
                        });

                        if (!sorted) {
                            if ($("#tabs").find('.box').size() > 0) {
                                $("#tabs").find('.box:last').after(html_box);
                            } else {
                                $("#tabs").append(html_box);
                            }
                        }

                        $("#tabs").find('.box').each(function (i) {
                            $(this).find('.value label').html(i + 1).attr("style", "display:inline");
                        });

                        $('.value').removeClass("first");
                        $('.value:first').addClass("first");

                        html_box.data('score', box.valorTotal);
                        html_box.data('identify', identify);

                        html_box.find(".abaLink").on("click", function (event) {
                            // exibe conteudo da aba selecionada
                            $(this.hash)
                            .addClass('active')
                            .show()
                            .siblings('ul')
                            .removeClass("active");

                            // Atualiza aba ativa
                            $(this)
                            .closest('li')
                                .addClass('active')
                                .siblings()
                                    .removeClass('active');

                            event.preventDefault(); return false;
                        });

                        html_box.find(".close").on("click", function (event) {
                            $(this).parent().remove();
                            $("#tabs").find('.box').each(function (i) {
                                $(this).find('.value label').html(i + 1).attr("style", "display:inline");
                            });
                            $('.value').removeClass("first");
                            $('.value:first').addClass("first");

                            event.preventDefault(); return false;
                        });
                    }
                });
            } else {
                Turba.alerta("Máximo de 3 comparações.");
            }
        }
    }
};

$(Comparador.init);
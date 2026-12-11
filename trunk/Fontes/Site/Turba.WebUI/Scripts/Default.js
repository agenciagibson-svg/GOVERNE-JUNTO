var QTD_SOLICITACOES_LISTAGEM = 10;

    if( window.innerWidth >= 1024 )
        google.load("visualization", "1", { packages: ["corechart"] });

$(function () {
    $(".flTipoSolicitacao li").click(function(){
        $(".flTipoSolicitacao li").removeClass("btOrange").removeClass("btWhite").addClass("btWhite");
        $(this).removeClass("btWhite").addClass("btOrange");
        //console.log($(this));
    });
    $("#btnBuscar").bind('click', MudarFiltroParam);
    $(".mudar-filtro").bind('click', MudarFiltro);
    $("div.requests").bind('scroll', RolagemListagemSolicitacao);
    $("ul .solicitantes li").bind('click', function (event) { MudarFiltro($(this).find(".thumb a").attr("href")); event.preventDefault(); return false; });
    $("#lkCadastrarSolicitacao").bind('click', function (event) { return AlertLogin(); });
        
    $('select.filterDefault').bind('change', MudarFiltro);    

    LoadScriptMaps();

/*
    $('.flexslider').flexslider({
        animation: 'slide',
        animationLoop: true,
        controlNav: false,
        itemWidth: 211,
        itemMargin: 8, // ???
        minItems: 1
    });
*/
    if( window.innerWidth >= 1024 )
        google.setOnLoadCallback(DrawCharts);
});

function AlertLogin()
{
    if ($("#divLogado").position() === null) {
        Turba.alerta("Antes de abrir uma solicitação por favor faça o seu cadastro.");
        location.href = "Cadastrar.aspx";
        return false;
    }
    else

        return true;
}

function LoadScriptMaps()
{
    var script = document.createElement("script");
    script.type = "text/javascript";
    script.src = "http://maps.googleapis.com/maps/api/js?key=" + googleSimpleAPIAccess + "&sensor=false&callback=InitializeMaps&language=pt-BR";
    document.body.appendChild(script);
}

function InitializeMaps()
{
    var mapOptions =
    {
        zoom: cidadeVrZoom,
        center: new google.maps.LatLng(cidadeVrLatitude, cidadeVrLongitude),
        mapTypeId: google.maps.MapTypeId.ROADMAP
    }

    mapControler.map = new google.maps.Map(document.getElementById("divMapaSolicitacaoHome"), mapOptions);

    google.maps.event.addListener(mapControler.map, 'zoom_changed', MapZoomChanged);

    mapControler.infoWindow = new google.maps.InfoWindow();

    if (window.location.hash.length <= 1) {
        mapControler.data = listaSolicitacoes;
        DefinirMarkers();
    }
    else
        ExecutarMudarFiltro(window.location.hash, null);
}

function DefinirMarkers() {
    $("ul.requests").html('');
    $("div.requests").scrollTop(0);
    $("ul.requests").css('min-height', '0px');


    if (mapControler.markerClusterer)
        mapControler.markerClusterer.clearMarkers();

    if (mapControler.markers)
    {
        for (var i = 0; i < mapControler.markers.length; i++)
            mapControler.markers[i].setMap(null);
    }

    mapControler.markers = [];
    mapControler.indiceListagem = 0;

    for (var i = 0; i < mapControler.data.length; i++) {
        var latLng = new google.maps.LatLng(mapControler.data[i].VrLatitude, mapControler.data[i].VrLongitude);

        //var imageUrl = 'http://chart.apis.google.com/chart?cht=mm&chs=24x32&chco=' + 'FFFFFF,008CFF,000000&ext=.png';
        var imageUrl = mapControler.data[i].DsIconeMapa;

        var markerImage = new google.maps.MarkerImage(imageUrl, new google.maps.Size(33, 32));
        var marker = new google.maps.Marker({ 'position': latLng, 'icon': markerImage });

        google.maps.event.addListener(marker, 'click', mapControler.markerClickFunction(mapControler.data[i]));
        mapControler.markers.push(marker);
    }

    mapControler.markerClusterer = new MarkerClusterer(mapControler.map, mapControler.markers);
    mapControler.markerClustererAtivo = true;

    PreencheListagem();

    mapControler.infoWindow.close();
    mapControler.map.setZoom(cidadeVrZoom);
    mapControler.map.setCenter(new google.maps.LatLng( cidadeVrLatitude, cidadeVrLongitude ) );
}

function PreencheListagem() {
    for (var i = 0; i + mapControler.indiceListagem < mapControler.data.length && i < QTD_SOLICITACOES_LISTAGEM; i++) {
        var solicitacao = mapControler.data[i + mapControler.indiceListagem];
        var fnClick = mapControler.markerClickFunction(solicitacao);

        var elemLi = $("<li class=\"positionRelative fakeLink\"></li>");
        $(elemLi).bind('click', function () { track(solicitacao.DsUrlAmigavel, 'Acesso', 'Mapa'); });
        $("ul.requests").append(elemLi);

        elemLi.append("<span class=\"category\"></span>");
        elemLi.find("span.category").append("<span class=\"pos\">" + solicitacao.NrPosicao + "</span> ");
        var elemA = $("<a href=\"#\">Categoria: <strong>" + solicitacao.DsSegmento + "</strong> </a>");
        elemLi.find("span.category").append(elemA);

        elemLi.append("<span class=\"thumb\"></span>");
        elemA = $("<a href=\"#\"><img src=\"" + solicitacao.DsPathImagem + "\" /></a>");
        elemLi.find("span.thumb").append(elemA);

        elemLi.append("<span class=\"text\"></span>");
        elemA = $("<a href=\"#\">" + solicitacao.DsTituloSolicitacao + "</a>");
        elemLi.find("span.text").append(elemA);

        var bairroRef = "";
        if (solicitacao.DsNomeBairro != null && solicitacao.DsNomeBairro != "")
            bairroRef += solicitacao.DsNomeBairro;

        if (solicitacao.DsNomeBairro != null && solicitacao.DsNomeBairro != "" && solicitacao.DsComplemento != null && solicitacao.DsComplemento != "")
            bairroRef += " - ";

        if (solicitacao.DsComplemento != null && solicitacao.DsComplemento != "")
            bairroRef += "Referência: " + solicitacao.DsComplemento;

        if (bairroRef != "")
        {
            elemLi.append("<span class=\"footer\"></span>");
            elemA = $("<a href=\"#\">" + bairroRef + "</a>");
            elemLi.find("span.footer").append(elemA);
        }

        elemLi.append("<span class=\"btOrange\"></span>");
        if (solicitacao.VrNota != null)
            elemLi.find("span.btOrange").append("<div class=\"boxEstrelasAvaliacaoHome nota" + solicitacao.VrNota + " semTransition\"></div>");
        elemA = $("<a href=\"#\">" + solicitacao.DsStatusSolicitacao + "</a>");
        elemLi.find("span.btOrange").append(elemA);

        elemLi.bind("click", fnClick);
    }

    if (mapControler.indiceListagem == 0) {
        var alturaBase = 0;
        $("ul.requests li").each(function () { alturaBase += $(this).height(); });
        alturaBase /= $("ul.requests li").length;
        alturaBase * 0.7; //Considerando 70% do heigth como base
        alturaBase *= mapControler.data.length;
        $("ul.requests").css('min-height', alturaBase + 'px');
    }

    mapControler.indiceListagem += QTD_SOLICITACOES_LISTAGEM;
}

var mapControler = {};
mapControler.map = null;
mapControler.markerClusterer = null;
mapControler.markers = [];
mapControler.infoWindow = null;
mapControler.data = null;
mapControler.indiceListagem = 0;
mapControler.markerClustererAtivo = false;

mapControler.markerClickFunction = function (solicitacao)
{
    //console.log(solicitacao);
    return function (e)
    {
        if( window.innerWidth < 1024 )
            $("html,body").animate({ scrollTop: 200 });


        e.cancelBubble = true;
        e.returnValue = false;
        if (e.stopPropagation)
        {
            e.stopPropagation();
            e.preventDefault();
        }

        var infoHtml = '<div class="infoBoxMapaHome">';
        infoHtml += '<div class="infoBoxMapaHomeBody">';

        if (solicitacao.DsPathImagemPequena != null && solicitacao.DsPathImagemPequena != "")
        {
            infoHtml += '<a href="' + solicitacao.DsUrlAmigavel + '">';
            infoHtml += '<img src="' + solicitacao.DsPathImagemPequena + '" class="info-img"/>';
            infoHtml += '</a>';
        }

        infoHtml += '<h3><a href="' + solicitacao.DsUrlAmigavel + '">' + solicitacao.DsTituloSolicitacao + '</a></h3>';

        infoHtml += '<a href="#seg=' + solicitacao.IdSegmento + '"><strong>Categoria:</strong> ' + solicitacao.DsSegmento + '</a>';
        infoHtml += '<a href="' + solicitacao.DsUrlAmigavel + '"><strong>Situação:</strong> ' + solicitacao.DsStatusSolicitacao + '</a>';

        var enderecoSolicitacao = solicitacao.DsLogradouro;
        if (solicitacao.NrLogradouro != null && solicitacao.NrLogradouro != "")
            enderecoSolicitacao += " - nº " + solicitacao.NrLogradouro;
        enderecoSolicitacao += "<br />";
        infoHtml += '<p class="primeiroP"><strong>Endereço:</strong> ' + enderecoSolicitacao + '</p>';

        infoHtml += '<p>';
        if (solicitacao.DsNomeBairro != null && solicitacao.DsNomeBairro != "")
            infoHtml += '<strong>Bairro:</strong> ' + solicitacao.DsNomeBairro;

        if (solicitacao.DsNomeBairro != null && solicitacao.DsNomeBairro != "" && solicitacao.DsComplemento != null && solicitacao.DsComplemento != "")
            infoHtml += " - ";

        if (solicitacao.DsComplemento != null && solicitacao.DsComplemento != "")
            infoHtml += "Referência: " + solicitacao.DsComplemento;

        infoHtml += '</p>';
        //        infoHtml += "<p class=\"infoBoxMapaHomeBodyPApoio\"><span class=\"infoBoxMapaHomeBodyApoio\"><strong>" + solicitacao.QtApoioPositivo + "</strong> Apoiam</span> - <span class=\"infoBoxMapaHomeBodyNaoApoio\"><strong>" + solicitacao.QtApoioNegativo + "</strong> Não Apoiam</span></p>";
        infoHtml += '<a href="' + solicitacao.DsUrlAmigavel + '" class="bt-detalhe-mapa">Mais detalhes</a>';
        infoHtml += '</div>';
        infoHtml += '</div>';

        mapControler.infoWindow.setContent(infoHtml);
        mapControler.infoWindow.setPosition(new google.maps.LatLng(solicitacao.VrLatitude, solicitacao.VrLongitude));
        mapControler.infoWindow.open(mapControler.map);
        mapControler.map.setZoom(16);
        mapControler.map.setCenter(new google.maps.LatLng(solicitacao.VrLatitude, solicitacao.VrLongitude));
    };
};

function RolagemListagemSolicitacao(event) {
    var indiceSolicitacao = (mapControler.indiceListagem - (QTD_SOLICITACOES_LISTAGEM / 2));
    if (indiceSolicitacao >= mapControler.data.length)
        indiceSolicitacao = mapControler.data.length - 1;
    if ($(this).scrollTop() >= $("ul.requests li:eq(" + indiceSolicitacao + ")").position().top)
        PreencheListagem();
}

function MudarFiltroParam(event) {
    event.preventDefault();


    if( window.innerWidth < 1024 )  
        $("html,body").animate({ scrollTop: 200 });


    if ($("#txtValorBusca").val().length < 3) {
        Turba.alerta("Informe pelo menos 3 caracteres para efetuar a busca de solicitações.");
        return;
    }
    ExecutarMudarFiltro("#valorBusca=" + $("#txtValorBusca").val(), event.target);
    track($("#txtValorBusca").val(), "Buscar", "Mapa");
    return false;
}

function MudarFiltro(event)
{
    event.preventDefault();
    var href = $(this).find("a:first").attr("href");

    if( href == undefined)
        href = $(this).attr('value'); 

    //console.log( href );

    if ($(this).parent().hasClass("statusSolicitacao")) {
        var str = $.trim($(this).text().split("(")[0]);
        track(str, "Filtrar", "Mapa");
    }

    ExecutarMudarFiltro(href, this);

    return false;
}

function ExecutarMudarFiltro(hrefBase, controle) {
    
    if( window.innerWidth < 1024 )
        $("html,body").animate({ scrollTop: 200 });

    else
        $("html,body").animate({ scrollTop: $(".panel").offset().top });       

    var obj =
    {
        valorBusca: null,
        idUsuario: null,
        idSegmento: null,
        idTipoSolicitacao: null,
        idStatus: null,
        idBairro: null,
        flTipoSolicitacao:null
    };

    if (controle != null) {
        if ($(controle).hasClass("filtro-adicional")) {
            if (window.location.hash.length > 1) {
                var a = window.location.hash.substr(1).split('&');
                if (a == "") return {};
                for (var i = 0; i < a.length; i++) {
                    var p = a[i].split('=');
                    if (p.length != 2) continue;
                    obj[p[0]] = decodeURIComponent(p[1].replace(/\+/g, " "));
                }
            }
        }
        else
            $("#txtValorBusca").val('');
    }

    if (hrefBase != null) {
        var hrefSplit = hrefBase.substr(1).split('&');
        if (hrefSplit == "") return {};
        for (var i = 0; i < hrefSplit.length; i++) {
            var p = hrefSplit[i].split('=');
            if (p.length != 2) continue;
            if (p[1] == "")
                obj[p[0]] = null;
            else if (p[0] == "valorBusca")
                obj[p[0]] = decodeURIComponent(p[1].replace(/\+/g, " "));
            else if (p[1] == null || p[1] == "null")
                obj[p[0]] = null;
            else
                obj[p[0]] = parseInt(decodeURIComponent(p[1].replace(/\+/g, " ")), 10);
        }
    }

    var hashString = "";
    for (var key in obj) {
        if (obj[key] != null) {
            if (hashString != "")
                hashString += "&";
            hashString += key + "=" + obj[key];
        }
    }

    hashString = "#" + hashString;
    if (hashString == "#")
        hashString = "";
    window.location.hash = hashString;

    var urlBase = PegarEnderecoPagina();
    if (urlBase.endsWith("/"))
        urlBase += "default.aspx";

    ExecutaFuncao(urlBase + "/MudarFiltroListagemSolicitacao", obj, MudarFiltroCallback);
}

function MudarFiltroCallback(objRetorno) {
    if (objRetorno.Erro != null) {
        Turba.alerta("Ocorreu um erro ao executar o filtro: " + objRetorno.Erro);
        return;
    }

    $(".segmentoSolicitacao").html(objRetorno.RptSegmentoSolicitacao);
    $(".statusSolicitacao").html(objRetorno.RptStatusSolicitacao);
    $(".filtrosSolicitacaoHome ul").html(objRetorno.RptFiltrosSolicitacao);
    $("#flTipoSolicitacao").html(objRetorno.FlTipoSolicitacao);

    if (objRetorno.RptFiltrosSolicitacao == null)
        $(".filtrosSolicitacaoHome").hide();
    else
        $(".filtrosSolicitacaoHome").show();

    $(".mudar-filtro").unbind('click');
    $(".mudar-filtro").bind('click', MudarFiltro);


    mapControler.data = objRetorno.ListaSolicitacoesHome;

    DefinirMarkers();
}

function MapZoomChanged()
{
    if (mapControler.map.getZoom() >= 16 && mapControler.markerClustererAtivo)
    {
        mapControler.markerClusterer.clearMarkers();
        for (var i = 0; i < mapControler.markers.length; i++)
            mapControler.markers[i].setMap(mapControler.map);
        mapControler.markerClustererAtivo = false;
    }
    else if(mapControler.map.getZoom() < 16 && !mapControler.markerClustererAtivo)
    {
        for (var i = 0; i < mapControler.markers.length; i++)
            mapControler.markers[i].setMap(null);
        mapControler.markerClusterer = new MarkerClusterer(mapControler.map, mapControler.markers);
        mapControler.markerClustererAtivo = true;
    }
}

function DrawCharts()
{
    //DrawChartRanking();
    //DrawChartAssessores();
    //DrawChartEvolucao();
}

function DrawChartAssessores()
{
    var arrayDados = [['Vereador', 'Solicitações']];
    for (var i = 0; i < valoresRankingCidades.length; i++)
    {
        arrayDados.push([valoresRankingCidades[i].Descricao, valoresRankingCidades[i].Valor]);
    }

    var data = google.visualization.arrayToDataTable(arrayDados);
    var options = {
        animation: { duration: 3000, easing: 'out' },
        title: 'Qtd. Solicitação por Assessor',
        vAxis: {
            title: 'Pontos',
            maxValue: 100,
            minValue: 0,
            format:"#"
        },
        legend: { position: 'none' },
        isStacked: true,
    };
    var chart = new google.visualization.ColumnChart(document.getElementById('divChartRanking'));
    chart.draw(data, options);

}

function DrawChartRanking()
{
    var data = new google.visualization.DataTable();
    data.addColumn('string', 'Cidade');
    data.addColumn('number', 'Pontuação');

    var arrayDataRanking = new Array();
    for (var i = 0; i < valoresRankingCidades.length; i++)
    {
        arrayDataRanking[i] = new Array();
        arrayDataRanking[i][0] = valoresRankingCidades[i].DsNomeCidade;
        arrayDataRanking[i][1] = 0;
    }

    data.addRows(arrayDataRanking);

    var configView = 
    [0, {
        type: 'number',
        label: 'Pontuação',
        calc: function (dt, row)
        {
            return row == 0 ? dt.getValue(row, 1) : null;
        }
    }, {
        type: 'number',
        label: 'Pontuação',
        calc: function (dt, row)
        {
            return row == 1 ? dt.getValue(row, 1) : null;
        }
    }, {
        type: 'number',
        label: 'Pontuação',
        calc: function (dt, row)
        {
            return row == 2 ? dt.getValue(row, 1) : null;
        }
    }, {
        type: 'number',
        label: 'Pontuação',
        calc: function (dt, row)
        {
            return row == 3 ? dt.getValue(row, 1) : null;
        }
    }, {
        type: 'number',
        label: 'Pontuação',
        calc: function (dt, row)
        {
            return row == 4 ? dt.getValue(row, 1) : null;
        }
    }, {
        type: 'number',
        label: 'Pontuação',
        calc: function (dt, row)
        {
            return row == 5 ? dt.getValue(row, 1) : null;
        }
    }, {
        type: 'number',
        label: 'Pontuação',
        calc: function (dt, row)
        {
            return row == 6 ? dt.getValue(row, 1) : null;
        }
    }, {
        type: 'number',
        label: 'Pontuação',
        calc: function (dt, row)
        {
            return row == 7 ? dt.getValue(row, 1) : null;
        }
    }, {
        type: 'number',
        label: 'Pontuação',
        calc: function (dt, row)
        {
            return row == 8 ? dt.getValue(row, 1) : null;
        }
    }, {
        type: 'number',
        label: 'Pontuação',
        calc: function (dt, row)
        {
            return row == 9 ? dt.getValue(row, 1) : null;
        }
    }, {
        type: 'number',
        label: 'Pontuação',
        calc: function (dt, row)
        {
            return row == 10 ? dt.getValue(row, 1) : null;
        }
    }];

    var view = new google.visualization.DataView(data);
    view.setColumns(configView);

    var options = {
        animation: { duration: 3000, easing: 'out' },
        title: 'Índice OSUberlandia de Cidades - Melhores Cidades',
        vAxis: { title: 'Pontos', maxValue: 100, minValue: 0, format:"#" },
        legend: { position: 'none' },
        isStacked: true,
    };

    var chart = new google.visualization.ColumnChart(document.getElementById('divChartRanking'));
    chart.draw(view, options);

    data = new google.visualization.DataTable();
    data.addColumn('string', 'Cidade');
    data.addColumn('number', 'Pontuação');

    arrayDataRanking = new Array();
    for (var i = 0; i < valoresRankingCidades.length; i++)
    {
        arrayDataRanking[i] = new Array();
        arrayDataRanking[i][0] = valoresRankingCidades[i].DsNomeCidade;
        arrayDataRanking[i][1] = valoresRankingCidades[i].VrPontuacao;
    }

    data.addRows(arrayDataRanking);

    view = new google.visualization.DataView(data);
    view.setColumns(configView);

    chart.draw(view, options);
    chartObjectRanking = chart;

    //google.visualization.events.addListener(chart, 'select', ChartRankingSelecionadoHandler);
}

var chartObjectRanking = null;

function ChartRankingSelecionadoHandler(e)
{
    if (chartObjectRanking && chartObjectRanking.getSelection && chartObjectRanking.getSelection() && chartObjectRanking.getSelection().length && chartObjectRanking.getSelection().length > 0 && chartObjectRanking.getSelection()[0].row != undefined)
    {
        var cidadeSelecionada = valoresRankingCidades[chartObjectRanking.getSelection()[0].row];

        for (prop in cidadeSelecionada)
        {
            var valorTexto = "";
            if (prop.indexOf("Perc") == 0)
                valorTexto = (cidadeSelecionada[prop] * 100).toLocaleString().replace(".", ",");
            else if (prop.indexOf("Media") == 0 || prop.indexOf("Rel") == 0)
                valorTexto = (cidadeSelecionada[prop]).toLocaleString().replace(".",",");
            else
                valorTexto = cidadeSelecionada[prop];

            $("#divRankingExplicacao .span" + prop).html(valorTexto);
        }

        $("#divRankingExplicacao").modal();
    }
}

var chartObjectEvolucao = null;

function DrawChartEvolucao()
{
    var data = new google.visualization.DataTable();
    data.addColumn('string', 'Dados');
    data.addColumn('number', 'Valor');

    data.addRows([
        ['Cadastradas', iQtdSolicitacoesCadastradas],
        ['Respondidas', iQtdSolicitacoesRespondidas],
        ['Avaliadas', iQtdSolicitacoesAvaliadas]
    ]);

    var configView = 
    [0, {
        type: 'number',
        label: 'Cadastradas',
        calc: function (dt, row)
        {
            return row == 0 ? dt.getValue(row, 1) : null;
        }
    }, {
        type: 'number',
        label: 'Respondidas',
        calc: function (dt, row)
        {
            return row == 1 ? dt.getValue(row, 1) : null;
        }
    }, {
        type: 'number',
        label: 'Avaliadas',
        calc: function (dt, row)
        {
            return row == 2 ? dt.getValue(row, 1) : null;
        }
    }];

    var options = {
        animation: { duration: 3000, easing: 'out' },
        'title' : $(".boxEvolucao h2").text(),
        vAxis: { title: 'Solicitações', maxValue: 30, minValue: 0 },
        legend: { position: 'none' },
        pointSize: 4,
        isStacked: true
    };
    var view = new google.visualization.DataView(data);
    view.setColumns(configView);
    var chart = new google.visualization.ColumnChart($("#divChartEvolucao")[0]);
    chart.draw(view, options);

    chartObjectEvolucao = chart;
    /*var data = new google.visualization.DataTable();
    data.addColumn('string', 'Período');
    data.addColumn('number', 'Cadastradas');
    data.addColumn('number', 'Respondidas');
    data.addColumn('number', 'Avaliadas');

    var arrayDataEvolucao = new Array();
    var maxQtdSolicitacoes = 0;
    for (var i = 0; i < valoresEvolucaoSolicitacoes.length; i++)
    {
        arrayDataEvolucao[i] = new Array();
        arrayDataEvolucao[i][0] = valoresEvolucaoSolicitacoes[i].DtPeriodo;
        arrayDataEvolucao[i][1] = 0;
        arrayDataEvolucao[i][2] = 0;
        arrayDataEvolucao[i][3] = 0;

        if (maxQtdSolicitacoes < valoresEvolucaoSolicitacoes[i].QtdSolicitacaoCadastrada)
            maxQtdSolicitacoes = valoresEvolucaoSolicitacoes[i].QtdSolicitacaoCadastrada;
        if (maxQtdSolicitacoes < valoresEvolucaoSolicitacoes[i].QtdSolicitacaoRespondida)
            maxQtdSolicitacoes = valoresEvolucaoSolicitacoes[i].QtdSolicitacaoRespondida;
        if (maxQtdSolicitacoes < valoresEvolucaoSolicitacoes[i].QtdSolicitacaoBemAvaliada)
            maxQtdSolicitacoes = valoresEvolucaoSolicitacoes[i].QtdSolicitacaoBemAvaliada;
    }

    data.addRows(arrayDataEvolucao);

    var view = new google.visualization.DataView(data);

    var options = {
        animation: { duration: 3000, easing: 'out' },
        title: $(".boxEvolucao h2").text(),
        vAxis: { title: 'Solicitações', maxValue: maxQtdSolicitacoes, minValue: 0 },
        legend: { position: 'bottom' },
        pointSize: 4
    };

    //var chart = new google.visualization.LineChart(document.getElementById('divChartEvolucao'));
    var chart = new google.visualization.ColumnChart(document.getElementById('divChartEvolucao'));
    chart.draw(view, options);

    data = new google.visualization.DataTable();
    data.addColumn('string', 'Período');
    data.addColumn('number', 'Cadastradas');
    data.addColumn('number', 'Respondidas');
    data.addColumn('number', 'Avaliadas');

    arrayDataEvolucao = new Array();
    for (var i = 0; i < valoresEvolucaoSolicitacoes.length; i++)
    {
        arrayDataEvolucao[i] = new Array();
        arrayDataEvolucao[i][0] = valoresEvolucaoSolicitacoes[i].DtPeriodo;
        arrayDataEvolucao[i][1] = valoresEvolucaoSolicitacoes[i].QtdSolicitacaoCadastrada;
        arrayDataEvolucao[i][2] = valoresEvolucaoSolicitacoes[i].QtdSolicitacaoRespondida;
        arrayDataEvolucao[i][3] = valoresEvolucaoSolicitacoes[i].QtdSolicitacaoBemAvaliada;
    }

    data.addRows(arrayDataEvolucao);

    view = new google.visualization.DataView(data);

    chart.draw(view, options);
    chartObjectEvolucao = chart; //*/
}

//window.onpopstate = function (event)
//{
//    ExecutarMudarFiltro(null, null);
//};

        $(document).ready(function () {
            preencheDiasCalendario(null, null, diasComEvento, "calendario_1");
        });
        function Callback_Cal1_Dia_Click(dia, mes, ano) {
            //console.log(dia, mes, ano);
            ExecutaFuncao("Utilitarios.asmx/GetSolicitacoesDia",
            {
                dia: dia,
                mes: mes,
                ano: ano,
                idUsuarioPolitico: idUsuarioPolitico,
                idUsuarioAssessor: idUsuarioAssessor
            }, function (resposta) {
                $("#eventosDia li").remove();
                for (i in resposta) {
                    var titulo = resposta[i].DsTituloSolicitacao;
                    var url_amigavel = resposta[i].DsUrlAmigavel;
                    var dtInicio = eval("new " + resposta[i].DtInicio.replace(/\//gi, ''));
                    var _dia = dtInicio.getDate().toString().lpad("0", 2);
                    var _mes = (dtInicio.getMonth() + 1).toString().lpad("0", 2);
                    var _ano = dtInicio.getFullYear();
                    var _hora = dtInicio.getUTCHours().toString().lpad("0", 2);
                    var _min = dtInicio.getUTCMinutes().toString().lpad("0", 2);
                    var elLi = $("<li/>").
                        html(_dia + "/" + _mes + "/" + _ano + " às " + _hora + ":" + _min + " - <a target='_blank' href='" + url_amigavel + "'>" + titulo + "</a>");
                    $("#eventosDia").append(elLi);
                }
            });
        }
        function Callback_Cal1_Voltar_Click(evento) {
            evento.preventDefault();
            var elCal = $(this).parent().parent();
            var novaData = new Date(elCal.data("ano"), parseInt(elCal.data("mes")) - 2, 1, 0, 0, 0);
            var idCal = elCal.attr("id");
            var mes = novaData.getMonth() + 1;
            var ano = novaData.getFullYear();
            ExecutaFuncao("Utilitarios.asmx/GetDiasComAtividade", {
                mes: mes,
                ano: ano,
                idUsuarioPolitico: idUsuarioPolitico,
                idUsuarioAssessor: idUsuarioAssessor
            }, function (resposta) {
                preencheDiasCalendario(mes, ano, resposta, "calendario_1");
            });
        }
        function Callback_Cal1_Avancar_Click(evento) {
            evento.preventDefault();
            var elCal = $(this).parent().parent();
            var novaData = new Date(elCal.data("ano"), parseInt(elCal.data("mes")), 1, 0, 0, 0);
            var idCal = elCal.attr("id");
            var mes = novaData.getMonth() + 1;
            var ano = novaData.getFullYear();
            ExecutaFuncao("Utilitarios.asmx/GetDiasComAtividade", {
                mes: mes,
                ano: ano,
                idUsuarioPolitico: idUsuarioPolitico,
                idUsuarioAssessor: idUsuarioAssessor
            }, function (resposta) {
                preencheDiasCalendario(mes, ano, resposta, "calendario_1");
            });
        }
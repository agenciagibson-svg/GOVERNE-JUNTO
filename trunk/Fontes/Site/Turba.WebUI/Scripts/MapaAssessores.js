setMarcadorUsuario = function (usuario)
{
    return function (e)
    {
        //console.log(usuario);

        e.cancelBubble = true;
        e.returnValue = false;
        if (e.stopPropagation)
        {
            e.stopPropagation();
            e.preventDefault();
        }

        var infoHtml = '<div class="infoBoxMapaHome">';
        infoHtml += '<div class="infoBoxMapaHomeBody">';

        if (usuario.DsPathImagem != null && usuario.DsPathImagem != "")
        {
            infoHtml += '<a href="' + usuario.DsUrlAmigavel + '">';
            infoHtml += '<img width="50" heigth="50" src="' + usuario.DsPathImagem + '" class="info-img"/>';
            infoHtml += '</a>';
        }


        infoHtml += '<h4><a href="' + usuario.DsUrlAmigavel + '">' + usuario.DsNome + '</a></h4>';

        /*infoHtml += '<a href="#seg=' + solicitacao.IdSegmento + '"><strong>Categoria:</strong> ' + solicitacao.DsSegmento + '</a>';
        infoHtml += '<a href="' + solicitacao.DsUrlAmigavel + '"><strong>Situação:</strong> ' + solicitacao.DsStatusSolicitacao + '</a>';*/
        
        /*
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

        */

        if(usuario.DsTelefone != null)
            infoHtml += '<a style="margin-top: 7px; width:130px; margin-left: 69px;" href="EnviarSMS.aspx?id=' + usuario.IdUsuario + '" class="bt-detalhe-mapa">Enviar SMS</a>';

        infoHtml += '</div>';
        infoHtml += '</div>';

        infoWindow.setContent(infoHtml);
        infoWindow.setPosition(new google.maps.LatLng(usuario.VrLatitude, usuario.VrLongitude));
        infoWindow.open(mapa);
        mapa.setZoom(16);
        mapa.setCenter(new google.maps.LatLng(usuario.VrLatitude, usuario.VrLongitude));

    }
}
/*
markerClickFunction = function (solicitacao)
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
*/
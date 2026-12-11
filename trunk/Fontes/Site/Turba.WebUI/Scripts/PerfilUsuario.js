var registroInicial = 0;
var quantidade = 10;

$(document).ready(function () {

    carregaSolicitacoes();

    $(window).scroll(function () {
        if ($(window).scrollTop() >= ($(document).height() - $(window).height()) * 0.85) {
            if ($("#ulSolicitacao > li").size() < QtdSolicitacoes) {
                carregaSolicitacoes();
            }
        }
    });

});

function carregaSolicitacoes() {

    var obj =
            {
                "idUsuario": idUsuarioAtual,
                "registroInicial": registroInicial,
                "quantidade": quantidade
            };
            //console.log(obj);
    var retorno = ExecutaFuncao("PerfilUsuario.aspx/BuscarSolicitacaoes", obj);

    for (var i = 0; i < retorno.length; i++) {
        adicionaSolicitacao(retorno[i]);
    }

    registroInicial = registroInicial + quantidade;

}

function adicionaSolicitacao(objSolicitacao) {
    var liPrincipal = $("<li/>");
    var aSolicitacao = $("<p/>").attr("href", objSolicitacao.DsUrlAmigavel);
    var imgSolicitacao = $("<img/>").attr("src", (objSolicitacao.DsPathImagem != null ? objSolicitacao.DsPathImagem : 'Images/sample/articleHome.jpg'))
                                    .attr("alt", "")
                                    .addClass("alingleft")
                                    .css("width", "197px")
                                    .css("heigth", "133px");
    var aInternoSolicitacao = $("<a/>").attr("href", objSolicitacao.DsUrlAmigavel)
                                        .attr("target", "_blank")
                                       .addClass("titDefault")
                                       .html(objSolicitacao.DsTituloSolicitacao);
    var h5TipoSegmento = $("<h5/>").addClass("segmento_tipo").html("<strong>" + objSolicitacao.DsNomeEstado + " > " + objSolicitacao.DsNomeCidade + "</strong> > " + objSolicitacao.DsSegmento + " > " + objSolicitacao.DsTipoSolicitacao);
    var paragrafo = $("<p/>").html(objSolicitacao.DsSolicitacao);

    liPrincipal.append(imgSolicitacao);
    liPrincipal.append(aInternoSolicitacao);
    liPrincipal.append(h5TipoSegmento);
    liPrincipal.append($("<p/>").html("Publicado em " + objSolicitacao.strDtCadastro).css("font-size", "11px").css("margin-bottom", "20px").css("margin-top", "-5px"));
    liPrincipal.append(paragrafo);
    //liPrincipal.append(aSolicitacao);
    $("#ulSolicitacao").append(liPrincipal);
    /*
    var html = "                                                                                                                                                                                        ";
    html += "   <li><a href='" + objSolicitacao.DsUrlAmigavel + "'>                                                                                                                                     ";
    
    if (objSolicitacao.DsPathImagem != null)
        html += "       <img src='" + objSolicitacao.DsPathImagem + "' alt='' class='alingleft' style='width: 197px;height: 133px;' />                                                                  ";
    else
        html += "       <img src='Images/sample/articleHome.jpg' alt='' class='alingleft' class='alingleft' style='width: 197px;height: 133px;' />                                                      ";

    html += "       <a href='" + objSolicitacao.DsUrlAmigavel + "' class='titDefault'>" + objSolicitacao.DsTituloSolicitacao + "</a>                                                                    ";
    html += "       <h5 class='segmento_tipo'>          '                                                                                                                                                ";
    html += "           <strong>" + objSolicitacao.DsNomeEstado + " > " + objSolicitacao.DsNomeCidade + "</strong> > " + objSolicitacao.DsSegmento + " > " + objSolicitacao.DsTipoSolicitacao + "</h5>  ";
    html += "       <p>" + objSolicitacao.DsSolicitacao + " </p>                                                                                                                                        ";
    html += "   <a></li>                                                                                                                                                                                ";

    $('#ulSolicitacao').append(html);
    //*/
}
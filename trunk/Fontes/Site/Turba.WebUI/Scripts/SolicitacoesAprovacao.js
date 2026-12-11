function aprovarSolicitacao(idSolicitacao, aprovar, el) {
    var obj = {
        "idSolicitacao": idSolicitacao,
        "aprovar": aprovar
    };
    var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/AprovarSolicitacao", obj);
    if (retorno == "") {
        RepopularGrid("");
        Turba.alerta("A solicitação foi " + (aprovar ? "aprovada" : "reprovada") + " com sucesso!");
    } else {
        Turba.alerta(retorno);
    }
}
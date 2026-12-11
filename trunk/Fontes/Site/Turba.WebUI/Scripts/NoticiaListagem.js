function Excluir(campo) {
    var confirma = confirm("Tem certeza que deseja excluir?");

    if (campo && confirma) {
        var obj =
        {
            "idNoticia": campo.id
        };
        var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/Excluir", obj);
        //var retorno = 0;
        if (retorno == 1) {
            Turba.alerta("Ocorreu um erro nos valores informados. Por favor, tente novamente.");
            return;
        }
        else if (retorno == -1) {
            Turba.alerta("Ocorreu um erro ao excluir os dados. Por favor, tente mais tarde.");
            return;
        }
        else if (retorno == 0) {
            location.reload();
            return;
        }
    }
}

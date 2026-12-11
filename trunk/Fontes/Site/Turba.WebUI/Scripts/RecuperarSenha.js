$(function ()
{
    $("#btnConfirmar").bind('click', function (event) { RecuperarSenha(); event.preventDefault(); return false; });
});

function RecuperarSenha()
{
    if ($("#txtEmail").val() == "")
    {
        Turba.alerta("Por favor, informe o seu e-mail.");
        $("#txtEmail").focus();
        return;
    }
    if (!ValidarEmail($("#txtEmail").val()))
    {
        Turba.alerta("O e-mail informado está incorreto. Por favor, verifique.");
        $("#txtEmail").focus();
        return;
    }

    var endereco = PegarEnderecoPagina().toString();
    if (endereco.indexOf("?") >= 0)
        endereco = endereco.substring(0, endereco.indexOf("?"));

    var obj =
    {
        "email": $("#txtEmail").val()
    };

    var retorno = ExecutaFuncao(endereco + "/EnviarNovaSenha", obj);
    if (retorno == 1)
    {
        Turba.alerta("O e-mail está digitado não foi encontrado. Por favor, tente novamente!");
        $("#txtEmail").focus();
        return;
    }
    else if (retorno == -1)
    {
        Turba.alerta("Ocorreu um erro ao verificar os dados. Por favor, tente mais tarde.");
        return;
    }
    else if (retorno == 0)
    {
        Turba.alerta("Foi enviada uma nova senha para o seu e-mail!");
        return;
    } 
}

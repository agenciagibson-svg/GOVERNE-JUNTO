$(function ()
{
    $("#btnConfirmar").bind('click', function (event) { ConfirmarEmail(); event.preventDefault(); return false; });
    $("#btnReenviar").bind('click', function (event) { ReenviarEmail(); event.preventDefault(); return false; });
});

function ConfirmarEmail()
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
    if ($("#txtCodigo").val() == "")
    {
        Turba.alerta("Por favor, informe o código de confirmação enviado para seu e-mail.");
        $("#txtCodigo").focus();
        return;
    }

    var endereco = PegarEnderecoPagina();

    var obj =
    {
        "email": $("#txtEmail").val(),
        "codigo": $("#txtCodigo").val()
    };

    var retorno = ExecutaFuncao(endereco + "/VerificarConfirmarEmail", obj);
    RetornoConfirmarEmail(retorno);
}

function RetornoConfirmarEmail(retorno)
{
    if (retorno == 1)
    {
        Turba.alerta("O código de confirmação informado não foi localizado ou o e-mail está digitado incorretamente. Por favor, tente novamente!");
        $("#txtCodigo").focus();
        return;
    }
    else if (retorno == -1)
    {
        Turba.alerta("Ocorreu um erro ao verificar os dados. Por favor, tente mais tarde.");
        return;
    }
    else if (retorno == 0)
    {
        Turba.alerta("Confirmação de e-mail efetuado com sucesso!");
        window.location = "ComplementarCadastro.aspx"
        return;
    }
}

function ReenviarEmail()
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

    var obj =
    {
        "email": $("#txtEmail").val()
    };
    var retorno = ExecutaFuncao(PegarEnderecoPagina() + "/ReenviarEmail", obj);
    if (retorno == 1)
    {
        Turba.alerta("O e-mail informado não foi localizado. Por favor, tente novamente!");
        $("#txtEmail").focus();
        return;
    }
    else if (retorno == -1)
    {
        Turba.alerta("Ocorreu um erro ao reenviar o e-mail. Por favor, tente mais tarde.");
        return;
    }
    else if (retorno == 0)
    {
        Turba.alerta("E-mail reenviado com sucesso!");
        return;
    }
}

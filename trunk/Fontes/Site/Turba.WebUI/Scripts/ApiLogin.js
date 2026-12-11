$(function () {
    var cidade = "0";
    if ($("#city option:selected").length > 0)
        cidade = $("#city option:selected").val();

    //Facebook
    $(".facebook a").attr("href", "https://www.facebook.com/dialog/oauth?client_id=" + facebookAppId + "&redirect_uri=" + urlSite + "AccountCallback.htm&scope=" + facebookPermissionScope + "&state=1," + cidade);
    //Facebook

    //Google Accounts
    $(".gplus a, .gmail a").attr("href", "https://accounts.google.com/o/oauth2/auth?scope=https://www.googleapis.com/auth/userinfo.profile https://www.googleapis.com/auth/userinfo.email&redirect_uri=" + urlSite + "AccountCallback.htm&response_type=token&client_id=" + googleClientID + "&state=2," + cidade);
    //Google Accounts

    //Turba

    $("#btnLogar").bind('click', function (event) {
        if ($("#txtEmailLogin").val() == "") {
            Turba.alerta("Por favor, informe o seu e-mail.");
            $("#txtEmailLogin").focus();
        }
        else if (!ValidarEmail($("#txtEmailLogin").val())) {
            Turba.alerta("O e-mail informado está incorreto. Por favor, verifique.");
            $("#txtEmailLogin").focus();
        }
        else if ($("#txtSenhaLogin").val() == "") {
            Turba.alerta("Por favor, informe a sua senha.");
            $("#txtSenhaLogin").focus();
        }
        else {
            ExecutaFuncao("ApiLoginWS.asmx" + "/Logar", { "email": $("#txtEmailLogin").val(), "senha": $("#txtSenhaLogin").val() }, function (retorno) {
                if (retorno == 1) {
                    Turba.alerta("E-mail ou senha incorreto.");
                    $("#txtEmailLogin").focus();
                }
                else if (retorno == 5) {
                    Turba.alerta("Seu e-mail ainda não foi verificado.");
                    location.href = "ConfirmarEmail.aspx?email=" + $("#txtEmailLogin").val();
                }
                else if (retorno == 55) {
                    Turba.alerta("Seu e-mail ainda não foi verificado e já se passaram os 10 dias de avaliação\nPara continuar utilizando, por favor valide seu e-mail.");
                    location.href = "ConfirmarEmail.aspx?email=" + $("#txtEmailLogin").val();
                }
                else if (retorno != 0)
                    Turba.alerta("Ocorreu um erro. Por favor, tente novamente mais tarde.");
                else
                    top.location = "Default.aspx";
            });
        }

        event.preventDefault();
        return false;
    });

    //Turba

    //Geral

    $("#lnkBlocoEntrar").bind('click', function (event) {
        event.preventDefault();
        return false;
    });

    $("#btnSair").bind('click', function (event) {
        ExecutaFuncao("ApiLoginWS.asmx" + "/Deslogar", {}, function (retorno) {
            if (retorno != 0)
                Turba.alerta("Ocorreu um erro. Por favor, tente novamente mais tarde.");
        });
        top.location = "Default.aspx";

        event.preventDefault();
        return false;
    });

    $('#city').change(function () {
        var retorno = ExecutaFuncao("ApiLoginWS.asmx" + "/MudarCidade", { "cidade": $("#city option:selected").val() });
        if (retorno != 0)
            Turba.alerta("Ocorreu um erro. Por favor, tente novamente mais tarde.");

        window.location.reload();
    });
    //Geral
});

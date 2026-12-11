jQuery(document).ready(function($) {

    if(loggedIn())
        location.href = "dashboard.html";

    $("#btnLogin").click(function(){
        var email = $("#txtEmail").val();
        var senha = $("#txtSenha").val();

        if(!Validacao.Email(email)) {
            alert("E-mail incorreto!");
            $("#txtEmail").focus();
            return;
        }

        if(senha.length < 6) {
            alert("Senha deve conter 6 caracteres!");
            $("#txtSenha").focus();
            return;
        }

        Webservice.Call("Login", {email: email, senha: senha}, function(response){
            if(response.Status == 200) {
                var hashLogin = response.Data;
                localStorage.setItem("hashLogin", hashLogin);
                location.href = "dashboard.html";
            }else{
                alert(response.Data);
            }
        });
    });
});
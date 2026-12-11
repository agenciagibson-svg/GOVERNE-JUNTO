var TURBA_URL = "http://apresentacao.governejunto.com.br";
//var TURBA_URL = "http://localhost:2550/Turba.WebUI";
var WEBSERVICE_URL = TURBA_URL + "/Mobile.asmx";

var Webservice = {
    Call: function(metodo, argumentos, funcRetorno, funcPosExec) {
        return ExecutaFuncao(WEBSERVICE_URL + "/" + metodo, argumentos, funcRetorno, funcPosExec);
    }
}

function ExecutaFuncao(endereco, argumentos, funcRetorno, funcPosExec) {
    var strUrl = endereco;
    var data = JSON.stringify(argumentos, null, 2);
    var bReturn = null;
    jQuery.ajax({
        type: "POST",
        url: strUrl,
        async: typeof(funcRetorno) == "function",
        data: data,
        cache: false,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: ((funcRetorno != null) ? function (result) { funcRetorno(result.d); } : function (result) { bReturn = result.d; }),
        complete: function () {
            if (funcPosExec != null && typeof (funcPosExec) == "function")
                funcPosExec();
        }
    });

    if (funcRetorno == null)
        return bReturn;
}

function loggedIn() {
    if(localStorage.getItem("hashLogin") == null)
        return false;
    var response = Webservice.Call("LoginActive", {hashMobile:localStorage.getItem("hashLogin")});
    if(typeof(response) == "boolean") {
        if(response == true) {
            return true;
        }else{
            localStorage.removeItem("hashLogin");
            return false;
        }
    }
}
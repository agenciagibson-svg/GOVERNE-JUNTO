<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Teste.aspx.cs" Inherits="Teste" %>

<!DOCTYPE html>
<html>
<head>
    <title>Teste calendário</title>
    <link rel="Stylesheet" href="Css/cal/main.css" media="screen" />
    <script type="text/javascript" src="Scripts/jquery-1.7.2.min.js"></script>
    <script type="text/javascript" src="Scripts/utilitario.js"></script>
    <script type="text/javascript" src="Scripts/cal/main.js"></script>
    <script type="text/javascript">
        var diasComEvento = eval('<asp:Literal ID="ltrDiasComEvento" runat="server" />');
        var idUsuarioPolitico = eval('<asp:Literal ID="ltrIdUsuarioPolitico" runat="server" />');
        var idUsuarioAssessor = eval('<asp:Literal ID="ltrIdUsuarioAssessor" runat="server" />');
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
                    var titulo = resposta[i].DsTituloSolicitacao
                    var dtInicio = eval("new " + resposta[i].DtInicio.replace(/\//gi, ''));
                    var _dia = dtInicio.getDate().toString().lpad("0", 2);
                    var _mes = (dtInicio.getMonth() + 1).toString().lpad("0", 2);
                    var _ano = dtInicio.getFullYear();
                    var _hora = dtInicio.getUTCHours().toString().lpad("0", 2);
                    var _min = dtInicio.getUTCMinutes().toString().lpad("0", 2);
                    var elLi = $("<li/>").
                        html(_dia + "/" + _mes + "/" + _ano + " às " + _hora + ":" + _min + " - " + titulo);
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
    </script>
</head>
<body>
    <asp:Image ID="imgTeste" runat="server" />
    <div id="calendario_1" class="box_calendario" data-selecionavelcallbackfunction="Callback_Cal1_Dia_Click"
        data-btnanterior="Callback_Cal1_Voltar_Click" data-btnproximo="Callback_Cal1_Avancar_Click">
        <div class="header">
            <p class="nome-mes-ano">
                Março - 2013</p>
            <span class="btn-voltar"><a href="#"><<</a></span> <span class="btn-avancar"><a href="#">
                >></a></span>
        </div>
        <ul class="nome-dia">
            <li>Dom</li>
            <li>Seg</li>
            <li>Ter</li>
            <li>Qua</li>
            <li>Qui</li>
            <li>Sex</li>
            <li>Sab</li>
        </ul>
        <div style="clear: both;">
        </div>
    </div>
    <h2>
        Eventos</h2>
    <ul id="eventosDia">
        <asp:Repeater ID="rptEventosDia" runat="server">
            <ItemTemplate>
                <li>
                    <%# Eval("DataInicio", "{0:dd/MM/yyyy 'às' HH:mm}") %>
                    -
                    <%# Eval("DsTituloSolicitacao") %></li>
            </ItemTemplate>
        </asp:Repeater>
    </ul>
</body>
</html>

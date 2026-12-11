<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="MapaAssessores.aspx.cs"
    Inherits="MapaAssessores" %>
<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
<script type="text/javascript" src="http://maps.google.com/maps/api/js?sensor=true"></script>
<script type="text/javascript" src="Scripts/MapaAssessores.js"></script>
<script type="text/javascript">
    var mapa;
    var marcadores = new Array();
    var infoWindow = new google.maps.InfoWindow();
    var latLngBounds = new google.maps.LatLngBounds();
    var caminhoPolyline = null;

    function inicializarMapa() {
        var mapOptions = {
            zoom: 8,
            center: new google.maps.LatLng(-18.911483, -48.271919),
            mapTypeId: google.maps.MapTypeId.ROADMAP
        };
        mapa = new google.maps.Map($("#mapa")[0], mapOptions);
    }
    //btnExibirCaminho
    var arrayPolylines = new Array();
    var arrayDadosPolyline = new Array();
    $(document).ready(function () {
        $("#btnExibirCaminho").click(function (evento) {
            var valor = $("#ddlAssessor option:selected").val();
            
            if (arrayPolylines.length > 0) {
                for (i in arrayPolylines)
                    arrayPolylines[i].setMap(null);
                arrayPolylines = new Array();
            }

            if (valor == "") {
                mapa.fitBounds(latLngBounds);
            } else {
                //busca dados da polyline
                ExecutaFuncao("Utilitarios.asmx/GetTrechos",
                    {
                        idUsuario: valor,
                        data: null
                    }, function (resposta) {
                        for (i in resposta) {
                            var dadosPolyline = new Array();
                            for (j in resposta[i].Caminho) {
                                dadosPolyline.push(new google.maps.LatLng(resposta[i].Caminho[j].VrLatitude, resposta[i].Caminho[j].VrLongitude));
                            }
                            console.log(dadosPolyline);

                            var polyline = new google.maps.Polyline({
                                path: dadosPolyline,
                                geodesic: true,
                                strokeColor: '#FF0000',
                                strokeOpacity: 1.0,
                                strokeWeight: 2
                            });

                            polyline.setMap(mapa);
                            arrayPolylines.push(polyline);

                        }
                    });
            }
        });

        inicializarMapa();
        for (i in usuario) {
            var markerLatLng = new google.maps.LatLng(parseFloat(usuario[i].VrLatitude), parseFloat(usuario[i].VrLongitude));
            latLngBounds.extend(markerLatLng);
            var foto = usuario[i].DsPathImagem;
            var foto50x50 = "";

            if (foto.match(/140x140/gi))
                foto50x50 = foto.replace(/140x140/gi, "50x50");

            var marker = new google.maps.Marker(
            {
                position: markerLatLng,
                map: mapa,
                title: usuario[i].DsNome,
                icon: foto50x50
            });
            google.maps.event.addListener(marker, 'click', setMarcadorUsuario(usuario[i]));
        }
        mapa.fitBounds(latLngBounds);
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <ul class="breadcrumb">
                    <li><a href="~/Default.aspx">Página Inicial</a></li>
                    <li><strong></strong></li>
                </ul>
                <header>
                    <h1>
                        Localização dos Assessores</h1>
                </header>
                <p>
                    Nesta área você pode verificar onde seus assessores, que utilizem o sistema, se
                    encontra.</p>
                <div id="mapa" style="width:100%; height: 300px;"></div>
                <br />
                <p>Selecione no campo abaixo o assessor que você deseja verificar qual foi o caminho percorrido, no dia, por ele.</p>
                <p>Caso nenhum caminho seja exibido, significa que o assessor não acessou o sistema ou optou por não compartilhar sua localização.</p>
                <fieldset class="simpleForm create criarSolicitacao">
                    <ul class="fullsize">
                        <li class="multiLines">
                            <span class="block letters3">
                                <label for="ddlAssessor">Assessor</label>
                                <select id="ddlAssessor" runat="server" class="txtField">
                                    <option value="">Nenhum</option>
                                </select>
                            </span>
                            <span class="block letters3">
                                <label>&nbsp;</label>
                                <button class="orange" type="button" id="btnExibirCaminho">Exibir</button>
                            </span>
                        </li>
                    </ul>
                </fieldset>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>

<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="PerfilPolitico.aspx.cs"
    Inherits="PerfilPolitico" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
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
            var retorno = ExecutaFuncao("PerfilPolitico.aspx/BuscarSolicitacaoes", obj);
            //console.log(retorno);
            for (var i = 0; i < retorno.length; i++) {
                adicionaSolicitacao(retorno[i]);
            }

            registroInicial = registroInicial + quantidade;

        }

        function adicionaSolicitacao(objSolicitacao) {

            var html = "                                                                                                                                                                                        ";
            html += "   <li><a href='" + objSolicitacao.DsUrlAmigavel + "' target='_blank'>                                                                                                                     ";

            if (objSolicitacao.DsPathImagem != null)
                html += "       <img src='" + objSolicitacao.DsPathImagem + "' alt='' class='alingleft' style='width: 197px;height: 133px;' />                                                                  ";
            else
                html += "       <img src='Images/sample/articleHome.jpg' alt='' class='alingleft' class='alingleft' style='width: 197px;height: 133px;' />                                                      ";

            html += "       <a href='" + objSolicitacao.DsUrlAmigavel + "' class='titDefault' target='_blank'>" + objSolicitacao.DsTituloSolicitacao + "</a>                                                    ";
            html += "       <h5 class='segmento_tipo'>                                                                                                                                                          ";
            html += "           <strong>" + objSolicitacao.DsNomeEstado + " > " + objSolicitacao.DsNomeCidade + "</strong> > " + objSolicitacao.DsSegmento + " > " + objSolicitacao.DsTipoSolicitacao + "</h5>  ";
            html += "<p class='data-abertura'>Aberta em <span class='data'>" + objSolicitacao.strDtCadastro + "</span> por " + (objSolicitacao.Eleitor != null ? objSolicitacao.Eleitor.DsNome : objSolicitacao.DsNomeSolicitante) + "</p>";
            html += "       <p>" + objSolicitacao.DsSolicitacao + " </p>                                                                                                                                        ";
            html += "   <a></li>                                                                                                                                                                                ";

            $('#ulSolicitacao').append(html);
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content">
            <div class="perfilUsuario">
                <img id="imgFotoUsuario" runat="server" src="Images/sample/ft-usuario.jpg" class="alingleft" width="140" height="140" />

                <h1 id="lblNomeUsuario" runat="server">Andressa Costa</h1>
                <h5 class="segmento_tipo" id="lblCidadeBairro" runat="server">Uberlândia > Martins</h5>

                <ul class='info-vereadores-resumido'>
                    <li><strong>E-mail:</strong><asp:Literal ID="ltrEmail" runat="server" /></li>
                    <li id="pWebsite" runat="server"><strong>Website:</strong><asp:Literal ID="ltrWebsite" runat="server" /></li>
                    <li><strong>Naturalidade:</strong><asp:Literal ID="ltrEstadoCidadeNaturalidade" runat="server" /></li>
                    <li id="pDtNascimento" runat="server"><strong>Data de Nascimento:</strong><asp:Literal ID="ltrDtNascimento" runat="server" /></li>
                </ul>

                <div class='info-vereador-total'>
                    <asp:Repeater ID="rptEscritorioPolitico" runat="server">
                        <HeaderTemplate>
                            <h2>Escritório Político</h2>
                            <ul>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <li>
                                <%# Eval("DsEndereco") %></li>
                        </ItemTemplate>
                        <FooterTemplate>
                            </ul>
                        </FooterTemplate>
                    </asp:Repeater>
                    <asp:Repeater ID="rptGabinete" runat="server">
                        <HeaderTemplate>
                            <h2>Gabinete</h2>
                            <ul>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <li>
                                <%# Eval("DsEndereco") %></li>
                        </ItemTemplate>
                        <FooterTemplate>
                            </ul>
                        </FooterTemplate>
                    </asp:Repeater>

                    <asp:Repeater ID="rptTelefone" runat="server" OnItemDataBound="rptTelefone_ItemDataBound">
                        <HeaderTemplate>
                            <h2>Telefone(s)</h2>
                            <ul>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <li>
                                <asp:Literal ID="ltrFoneFax" runat="server" /><%# Eval("NrTelefone") %></li>
                        </ItemTemplate>
                        <FooterTemplate>
                            </ul>
                        </FooterTemplate>
                    </asp:Repeater>
                    <asp:Repeater ID="rptMinhasAreasInteresse" runat="server">
                        <HeaderTemplate>
                            <strong class="titDefault">Minhas áreas de interesse:</strong>
                            <ul>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <li><a>
                                <%# Eval("name")%></a></li>
                        </ItemTemplate>
                        <FooterTemplate>
                            </ul>
                        </FooterTemplate>
                    </asp:Repeater>
                    <asp:Repeater ID="rptRedesSociais" runat="server">
                        <HeaderTemplate>
                            <h2>Redes Sociais</h2>
                            <ul>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <li><a href="<%# Eval("UrlPerfil") %>" title="<%# Eval("Nome") %>">
                                <img src="Images/Icons/<%# Eval("Icone") %>" alt="<%# Eval("Nome") %>" />
                            </a></li>
                        </ItemTemplate>
                        <FooterTemplate>
                            </ul>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </section>

    </div>
    <div class="perfilSolicitacoes">
        <h2 id="lblMinhasSolicitacoes" runat="server">Minhas solicitações (3)</h2>
        <asp:Repeater ID="rptSolicitacoes" runat="server" OnItemDataBound="rptSolicitacoes_ItemDataBound">
            <HeaderTemplate>
                <ul id="ulSolicitacao">
            </HeaderTemplate>
            <ItemTemplate>
                <li><a href="" id="lnkUrl" runat="server" target="_blank">
                    <img src="" id="imgThumb" runat="server" alt="" class="alingleft" style="width: 197px; height: 133px;" />
                    <a id="lnkUrl2" runat="server" href="" class="titDefault" target="_blank">
                        <asp:Literal ID="ltrTitulo" runat="server" /></a>
                    <h5 class="segmento_tipo perfil-politico">
                        <strong>
                            <asp:Literal ID="ltrEstadoCidade" runat="server" /></strong> >
                        <asp:Literal ID="ltrSegmentoTipo" runat="server" /></h5>
                    <p class="data-abertura">Aberta em <span class="data"><%# Eval("DtCadastro", "{0:dd/MM/yyyy 'às' hh:mm}") %></span> por <asp:Literal ID="ltrNomeUsuario" runat="server" /></p>
                    <p>
                        <asp:Literal ID="ltrDescricao" runat="server" />
                    </p>
                </a></li>
            </ItemTemplate>
            <FooterTemplate>
                </ul>
            </FooterTemplate>
        </asp:Repeater>
    </div>
</asp:Content>

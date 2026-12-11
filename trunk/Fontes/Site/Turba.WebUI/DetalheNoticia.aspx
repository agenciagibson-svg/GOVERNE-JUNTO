<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="DetalheNoticia.aspx.cs" Inherits="DetalheNoticia" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    
    <meta property="og:image" content='<asp:Literal ID="ltrOgImage" runat="server" />' />
    <meta property="og:description" content='<asp:Literal ID="ltrOgDescription" runat="server" />' />
    <meta property="og:url" content='<asp:Literal ID="ltrOgUrl" runat="server" />' />
    <meta property="og:title" content='<asp:Literal ID="ltrOgTitle" runat="server" />' />
    <meta property="og:type" content="article" />

    <link rel="stylesheet" href="Css/jquery.fancybox.css" type="text/css" media="screen" />
    <script type="text/javascript" src="Scripts/jquery.fancybox.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(".lightboxGallery").fancybox();
        });
    </script>
    <script>
        (function (d, s, id) {
            var js, fjs = d.getElementsByTagName(s)[0];
            if (d.getElementById(id)) return;
            js = d.createElement(s); js.id = id;
            js.src = "//connect.facebook.net/pt_BR/all.js#xfbml=1&appId=1119979264699585";
            fjs.parentNode.insertBefore(js, fjs);
        } (document, 'script', 'facebook-jssdk'));
    </script>
    <script>        !function (d, s, id) { var js, fjs = d.getElementsByTagName(s)[0]; if (!d.getElementById(id)) { js = d.createElement(s); js.id = id; js.src = "https://platform.twitter.com/widgets.js"; fjs.parentNode.insertBefore(js, fjs); } } (document, "script", "twitter-wjs");</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content">
            <article class="semPaddingBottom">
                <% //<uc1:CidadeUsuarioUC ID="CidadeUsuarioUC" runat="server" /> %>
                
                <p>
                    <span class="dataAutor">
                        Publicado em <asp:Literal ID="ltrData" runat="server"></asp:Literal>
                         | Autor: <asp:Literal ID="ltrAutor" runat="server"></asp:Literal>
                    </span>
                </p>
                
                <h2 class="titulo_principal_interna  ">
                    <asp:Literal ID="ltrTitulo" runat="server"></asp:Literal>
                </h2>
                <h3 class="subtitulo_detalhada">
                    <asp:Literal ID="ltrRelease" runat="server"></asp:Literal>
                </h3>
                
                
                <div id="texto_conteudo_box">
                    <div>
                        <asp:Literal ID="ltrNoticia" runat="server"></asp:Literal>
                    </div>
                    
                    <div id="galeria" style="margin-top: 20px;" runat="server">
                        <h2>Galeria de fotos</h2>
                        
                        <asp:Repeater ID="rptGaleria" runat="server" OnItemDataBound="rptGaleria_ItemDataBound">
                            <ItemTemplate>
                                <a href="" id="lnkImgGaleria" runat="server" class="lightboxGallery" rel="grupo">
                                    <img src="" id="imgGaleria" runat="server" alt="" />
                                </a>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
                
               <%-- <div class="outrasNoticias2">
                	<h2>Outras notícias</h2>
                    
                    <ul>
                        <li><a href="#">Proin rhoncus urna sed turpis eleifend.</a></li>
                        <li><a href="#">Proin rhoncus urna sed turpis eleifend.</a></li>
                        <li><a href="#">Proin rhoncus urna sed turpis eleifend.</a></li>
                    </ul>
                </div>--%>
            </article>
        </section>
    </div>
</asp:Content>

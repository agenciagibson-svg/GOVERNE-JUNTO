<%@ Application Language="C#" %>
<script RunAt="server">

    void Application_Start(object sender, EventArgs e)
    {
        
        AppDomain.CurrentDomain.SetupInformation.PrivateBinPath = Server.MapPath("~/bin");
        
        if (Turba.BLL.Constantes.AppSettings.UtilizarCache)
            Turba.BLL.Performance.Cache.FileCacheControler.IniciarProcessoGeracaoCache();
        //Turba.BLL.Servicos.SolicitacoesMeuInteresse.IniciarProcessoEnvio();
        //Turba.BLL.Busca.ExecuteCacheSearcharoo.IniciarProcessoGeracaoCache();
        Turba.BLL.Servicos.ServicosSiteMap.IniciarProcessoGeracaoSiteMap();
        //Turba.BLL.Servicos.ServicoDisparoSMS.IniciarProcessoDisparoSMS();
        //Turba.BLL.Servicos.ServicoFacebook.IniciarProcessoServicoFacebook();
    }

    void Application_End(object sender, EventArgs e)
    {
        //  Code that runs on application shutdown

    }

    protected void Application_Error(object sender, EventArgs e)
    {
        // Code that runs when an unhandled error occurs

        Turba.BLL.Utilitarios.LogException.GravaLogException(Server.GetLastError());
    }

    void Session_Start(object sender, EventArgs e)
    {
        // Code that runs when a new session is started

    }

    protected void Session_End(object sender, EventArgs e)
    {
    }

    void Application_BeginRequest(object sender, EventArgs e)
    {

        if (!Request.Url.AbsoluteUri.StartsWith(Turba.BLL.Constantes.AppSettings.URLAcessoSite))
            Response.Redirect(Turba.BLL.Constantes.AppSettings.URLAcessoSite);
        System.IO.FileInfo fileInfo = new System.IO.FileInfo(Request.PhysicalPath);
        if (fileInfo.Exists)
            return;
        string diretorioArquivo = fileInfo.Directory.FullName.ToLower();
        if (!diretorioArquivo.EndsWith("\\"))
            diretorioArquivo += "\\";
        string diretorioAplicacao = new System.IO.DirectoryInfo(HttpRuntime.AppDomainAppPath).FullName.ToLower();
        if (!diretorioAplicacao.EndsWith("\\"))
            diretorioAplicacao += "\\";

        //Somente arquivos na raiz do site poderão ter URL amigável
        if (diretorioArquivo != diretorioAplicacao)
            return;

        //Serão tratadas urls amigáveis para notícias (n) e solicitações (s)
        Regex exp = new Regex("^[0-9]{1,9}[nsup]\\-?.+\\.aspx");
        MatchCollection match = exp.Matches(fileInfo.Name);
        if (match.Count > 0)
        {
            string primeiraParte = match[0].Value.Split('-')[0];
            char tipo = primeiraParte.Last();
            int codigo = Convert.ToInt32(primeiraParte.Remove(primeiraParte.Length - 1));

            string queryString = Request.QueryString.ToString().Trim();
            if (queryString != "")
                queryString = "&" + queryString;

            Turba.DAO.Noticia_Tb noticiaTb = null;
            Turba.DAO.Solicitacao_Tb solicitacaoTb = null;
            Turba.DAO.Usuario_Tb usuarioTb = null;
            Turba.DAO.UsuarioPolitico_Tb usuarioPolitico = null;
            try
            {
                switch (tipo)
                {
                    case 'n':
                        if ((noticiaTb = new Turba.BLL.Cadastro.BLLNoticia().GetById(codigo)) != null && noticiaTb.DsUrlAmigavel == match[0].Value)
                            Context.RewritePath("DetalheNoticia.aspx?id=" + codigo + queryString);
                        break;
                    case 's':
                        if ((solicitacaoTb = new Turba.BLL.Solicitacao.BLLSolicitacao().GetById(codigo)) != null && solicitacaoTb.DsUrlAmigavel == match[0].Value)
                            Context.RewritePath("DetalheSolicitacao.aspx?id=" + codigo + queryString);
                        break;
                    case 'u':
                        if ((usuarioTb = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(codigo)) != null && usuarioTb.DsUrlAmigavel == match[0].Value)
                            Context.RewritePath("PerfilUsuario.aspx?id=" + codigo + queryString); //*/
                        break;
                    case 'p':
                        if ((usuarioPolitico = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetById(codigo)) != null && usuarioPolitico.DsUrlAmigavel == match[0].Value)
                            Context.RewritePath("PerfilPolitico.aspx?id=" + codigo + queryString);
                        break;
                }

            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            }
        }
    }
    
    void Application_PostAcquireRequestState(object sender, EventArgs e)
    {
        if (new string[] { "default.aspx" }.Where(p => this.Request.ServerVariables["SCRIPT_NAME"].ToLower().EndsWith(p)).Count() > 0)
        {
            if (Request.QueryString["id"] == null)
            {
                Context.RewritePath("default.aspx?id=" + Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada.ToString());
            }
        }
    }

    private void Application_PostReleaseRequestState(object sender, EventArgs e)
    {
        if (!Turba.BLL.Constantes.AppSettings.UtilizarCompressaoArquivos)
            return;
            
        string contentType = Response.ContentType;
        if (contentType == "text/html" || contentType == "text/css" || contentType == "application/x-javascript" || contentType == "text/javascript")
        {
            Response.Cache.VaryByHeaders["Accept-Encoding"] = true;

            string acceptEncoding = Request.Headers["Accept-Encoding"];

            if (acceptEncoding != null)
            {
                if (acceptEncoding.Contains("gzip"))
                {
                    Response.Filter = new System.IO.Compression.GZipStream(Response.Filter, System.IO.Compression.CompressionMode.Compress);
                    Response.AppendHeader("Content-Encoding", "gzip");
                }
                else if (acceptEncoding.Contains("deflate"))
                {
                    Response.Filter = new System.IO.Compression.DeflateStream(Response.Filter, System.IO.Compression.CompressionMode.Compress);
                    Response.AppendHeader("Content-Encoding", "deflate");
                }
            }

            if (contentType == "text/css")
                Response.Filter = new Turba.BLL.Performance.ContentMinifyStream(Response.Filter, Turba.BLL.Performance.ContentMinifyStream.ContentMinifyStreamContentType.Css);
            else if(contentType == "application/x-javascript" || contentType == "text/javascript")
                Response.Filter = new Turba.BLL.Performance.ContentMinifyStream(Response.Filter, Turba.BLL.Performance.ContentMinifyStream.ContentMinifyStreamContentType.Javascript);
            else if(contentType == "text/html" && !Turba.BLL.Constantes.AppSettings.UtilizarCache)
                Response.Filter = new Turba.BLL.Performance.ContentMinifyStream(Response.Filter, Turba.BLL.Performance.ContentMinifyStream.ContentMinifyStreamContentType.Html);
        }
    } 
       
</script>

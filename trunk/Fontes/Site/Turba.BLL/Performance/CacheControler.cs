using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.SessionState;

namespace Turba.BLL.Performance.Cache
{
    public static class FileCacheControler
    {
        private const string FORMATO_NO_CACHE_CONTROL = "<!-- <%= NoCacheControl: {0} ({1}) %> -->";
        private const string ASP_SESSION = "AspSession";

        private static volatile bool executandoGeracao = false;
        private static volatile bool abortarGeracao = false;
        private static volatile int registroAtual = 0;
        private static volatile int qtdTotalRegistro = 0;

        private static System.Timers.Timer timer;
        private static System.IO.StreamWriter streamWriter;

        static FileCacheControler()
        {
            timer = new System.Timers.Timer();
            timer.AutoReset = false;
            timer.Interval = Constantes.AppSettings.TempoRegeracaoCacheMinutos * 60 * 1000 / 5;
            timer.Elapsed += new System.Timers.ElapsedEventHandler(timer_Elapsed);
        }

        static void timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            timer.Stop();

            try
            {
                RegerarCache();
            }
            catch (Exception ex)
            {
                Utilitarios.LogException.GravaLogException(ex);
            }

            timer.Start();
        }

        public static void IniciarProcessoGeracaoCache()
        {
            timer.Start();
        }

        public static void GerarCacheCompleto()
        {
            BLLCachePaginaQuerystringPersistencia bllPersistencia = new BLLCachePaginaQuerystringPersistencia();
            GerarCache(bllPersistencia.GetCacheCompleto(), bllPersistencia);
        }

        public static void RegerarCache()
        {
            BLLCachePaginaQuerystringPersistencia bllPersistencia = new BLLCachePaginaQuerystringPersistencia();
            GerarCache(bllPersistencia.GetCacheExpirado(), bllPersistencia);
        }

        public static void RegerarCacheEspecifico(IList<DAO.CachePaginaQuerystring_Tb> cachePaginaQuerystring, BLLCachePaginaQuerystringPersistencia bllPersistencia)
        {
            GerarCache(cachePaginaQuerystring, bllPersistencia);
        }

        private static void GerarCache(IList<DAO.CachePaginaQuerystring_Tb> cachePaginaQuerystring, BLLCachePaginaQuerystringPersistencia bllPersistencia)
        {
            if (executandoGeracao)
                throw new Exception("O processo de geração do cache já está sendo executado. Aguarde até que seja finalizado antes de executar novamente.");

            executandoGeracao = true;

            if (Constantes.AppSettings.GravarLog)
            {
                System.IO.DirectoryInfo infoDir = new System.IO.DirectoryInfo(System.IO.Path.Combine(System.Web.HttpRuntime.AppDomainAppPath, Constantes.AppSettings.DiretorioBaseLog));
                if (!infoDir.Exists)
                    infoDir.Create();

                streamWriter = new System.IO.StreamWriter(infoDir.FullName + "\\CacheControlerLog-" + DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
            }

            try
            {
                if (Constantes.AppSettings.GravarLog)
                    streamWriter.WriteLine("============================= Iniciando geração do cache (" + DateTime.Now.ToString("dd/MM/yyyy HH:MM") + ") =============================");

                #region Adicinando cache para as novas cidades

                DAO.CachePaginaQuerystring_Tb paginaDefaultQueryString = cachePaginaQuerystring.Where(p => p.CachePagina_Tb.DsPathVirtualRelativo.ToLower() == "default.aspx" && p.DsQuerystring == "").FirstOrDefault();
                //Se for ser regerado o cache da default, regerar uma para cada cidade.
                if (paginaDefaultQueryString != null)
                {
                    IList<DAO.Cidade_Tb> listaCidades = new BLL.Cadastro.BLLCidade().GetAll();
                    for (int i = 0; i < listaCidades.Count; i++)
                    {
                        //Se não existir o cache criado para a cidade atual, criar com as propriedades do cache da querystring vazia
                        if (paginaDefaultQueryString.CachePagina_Tb.CachePaginaQuerystring_Tb.Where(p => p.DsQuerystring == "id=" + listaCidades[i].IdCidade).Count() == 0)
                        {
                            DAO.CachePaginaQuerystring_Tb novaPaginaQueryString = new DAO.CachePaginaQuerystring_Tb();
                            novaPaginaQueryString.IdCachePagina = paginaDefaultQueryString.IdCachePagina;
                            novaPaginaQueryString.CachePagina_Tb = paginaDefaultQueryString.CachePagina_Tb;
                            novaPaginaQueryString.DsQuerystring = "id=" + listaCidades[i].IdCidade;
                            novaPaginaQueryString.DtUltimaCriacao = paginaDefaultQueryString.DtUltimaCriacao;
                            novaPaginaQueryString.FlGerar = paginaDefaultQueryString.FlGerar;
                            novaPaginaQueryString.CachePagina_Tb.CachePaginaQuerystring_Tb.Add(novaPaginaQueryString);
                            cachePaginaQuerystring.Add(novaPaginaQueryString);
                        }
                    }
                }

                #endregion

                cachePaginaQuerystring = cachePaginaQuerystring.OrderBy(p => p.CachePagina_Tb.IdCachePagina).ToList();

                qtdTotalRegistro = cachePaginaQuerystring.Count;

                for (int i = 0; i < cachePaginaQuerystring.Count; i++)
                {
                    if (abortarGeracao)
                        break;
                    else
                        registroAtual = i;

                    DAO.CachePaginaQuerystring_Tb paginaQuerystring = cachePaginaQuerystring[i];

                    if (Constantes.AppSettings.GravarLog)
                        streamWriter.WriteLine("~/"+paginaQuerystring.CachePagina_Tb.DsPathVirtualRelativo + "?" + paginaQuerystring.DsQuerystring);

                    string enderecoFisico = System.Web.HttpRuntime.AppDomainAppPath + paginaQuerystring.CachePagina_Tb.DsPathVirtualRelativo.Replace("/", "\\");
                    string enderecoVirtualCompleto = Constantes.AppSettings.URLAcessoSite + paginaQuerystring.CachePagina_Tb.DsPathVirtualRelativo;

                    System.IO.DirectoryInfo infoDir = new System.IO.DirectoryInfo(System.IO.Path.Combine(System.Web.HttpRuntime.AppDomainAppPath, string.Format(Constantes.Cache.DiretorioCachePagina, paginaQuerystring.CachePagina_Tb.DsPathVirtualRelativo.Split('/').Last())));
                    if (!infoDir.Exists)
                        infoDir.Create();

                    System.Text.StringBuilder sb = new StringBuilder();
                    System.IO.StringWriter strWriter = new System.IO.StringWriter(sb);
                    System.Web.Hosting.SimpleWorkerRequest simpleWorker = new System.Web.Hosting.SimpleWorkerRequest(paginaQuerystring.CachePagina_Tb.DsPathVirtualRelativo, paginaQuerystring.DsQuerystring, strWriter);
                    System.Web.HttpContext novoContext = new System.Web.HttpContext(simpleWorker);
                    System.Web.HttpContext.Current = novoContext;

                    novoContext.Items.Add("GerarCacheLocalArquivo", true);

                    System.Web.IHttpHandler page = System.Web.UI.PageParser.GetCompiledPageInstance(paginaQuerystring.CachePagina_Tb.DsPathVirtualRelativo, enderecoFisico, novoContext);
                    page.ProcessRequest(novoContext);
                    strWriter.Close();

                    paginaQuerystring.DtUltimaCriacao = DateTime.Now;
                    bllPersistencia.Gravar(paginaQuerystring);
                }
            }
            catch (Exception ex)
            {
                Utilitarios.LogException.GravaLogException(ex);

                if (Constantes.AppSettings.GravarLog)
                {
                    streamWriter.WriteLine();
                    streamWriter.WriteLine("============================= Exception =============================");

                    streamWriter.WriteLine(ex.GetType().FullName + " - " + ex.Message);
                    streamWriter.WriteLine(ex.StackTrace);
                    streamWriter.WriteLine();

                    ex = ex.InnerException;

                    while (ex != null)
                    {
                        streamWriter.WriteLine(ex.GetType().FullName + " - " + ex.Message + " (InnerException)");
                        streamWriter.WriteLine(ex.StackTrace);
                        streamWriter.WriteLine();

                        ex = ex.InnerException;
                    }
                }
            }
            finally
            {
                if (Constantes.AppSettings.GravarLog)
                {
                    streamWriter.WriteLine("============================= Finalizando geração do cache =============================");
                    streamWriter.Close();
                    streamWriter = null;
                }
            }

            registroAtual = 0;
            qtdTotalRegistro = 0;
            abortarGeracao = false;
            executandoGeracao = false;
        }

        public static void VerificarFileCacheControlRender(System.Web.UI.Control controle, System.Web.UI.HtmlTextWriter writer, Render renderMethod)
        {
            try
            {
                System.Web.HttpContext current = GetContext(controle);
                if (current.Items["GerarCacheLocalArquivo"] != null && (bool)current.Items["GerarCacheLocalArquivo"])
                {
                    if (controle.GetType().GetCustomAttributes(typeof(NoCacheControlAttribute), true).FirstOrDefault() != null)
                    {
                        writer.Write(string.Format(FORMATO_NO_CACHE_CONTROL, controle.ID, controle.GetType().FullName));
                        return;
                    }
                    else if (current.Items["ArquivoCacheLocalGerado"] == null || !(bool)current.Items["ArquivoCacheLocalGerado"])
                    {
                        current.Items["ArquivoCacheLocalGerado"] = true;

                        System.Text.StringBuilder sb = new StringBuilder();
                        System.IO.StringWriter strWriter = new System.IO.StringWriter(sb);
                        System.Web.UI.Html32TextWriter htmlWriter = new System.Web.UI.Html32TextWriter(strWriter);
                        renderMethod(htmlWriter);

                        string nomeArquivo = GetNomeArquivo(current, controle);
                        string conteudo = sb.ToString();

                        if (Constantes.AppSettings.UtilizarCompressaoArquivos)
                        {
                            ContentMinifyStream contentMinifyStreamWriter = new ContentMinifyStream(nomeArquivo, Turba.BLL.Performance.ContentMinifyStream.ContentMinifyStreamContentType.Html);
                            contentMinifyStreamWriter.Write(conteudo);
                            contentMinifyStreamWriter.Close();

                            System.IO.StreamReader reader = new System.IO.StreamReader(nomeArquivo);
                            conteudo = reader.ReadToEnd();
                            reader.Close();
                        }
                        else
                        {
                            System.IO.StreamWriter streamWriter = new System.IO.StreamWriter(nomeArquivo, false);
                            streamWriter.Write(conteudo);
                            streamWriter.Close();
                        }

                        writer.Write(conteudo);

                        current.Items.Remove("ArquivoCacheLocalGerado");

                        return;
                    }
                }
                else if(!DeveExecutarRender(current, controle))
                {
                    string nomeArquivo = GetNomeArquivo(current, controle);
                    if (System.IO.File.Exists(nomeArquivo))
                    {
                        System.IO.StreamReader reader = new System.IO.StreamReader(nomeArquivo);
                        string html = reader.ReadToEnd();
                        reader.Close();

                        Stack<System.Web.UI.Control> stackControls = new Stack<System.Web.UI.Control>();
                        List<System.Web.UI.Control> listNoCacheControls = new List<System.Web.UI.Control>();

                        for(int i=controle.Controls.Count-1; i>=0; i--)
                            stackControls.Push(controle.Controls[i]);
                        while (stackControls.Count > 0)
                        {
                            System.Web.UI.Control controleFilho = stackControls.Pop();
                            if (controleFilho.GetType().GetCustomAttributes(typeof(NoCacheControlAttribute), true).FirstOrDefault() != null)
                                listNoCacheControls.Add(controleFilho);
                            else
                                for (int i = controleFilho.Controls.Count - 1; i >= 0; i--)
                                    stackControls.Push(controleFilho.Controls[i]);
                        }

                        for(int i=0; i<listNoCacheControls.Count; i++)
                        {
                            string stringReplace = string.Format(FORMATO_NO_CACHE_CONTROL, listNoCacheControls[i].ID, listNoCacheControls[i].GetType().FullName);
                            int indice = html.IndexOf(stringReplace);
                            if(indice >= 0)
                            {
                                html = html.Remove(indice, stringReplace.Length);

                                System.Text.StringBuilder sb = new StringBuilder();
                                System.IO.StringWriter strWriter = new System.IO.StringWriter(sb);
                                System.Web.UI.Html32TextWriter htmlWriter = new System.Web.UI.Html32TextWriter(strWriter);
                                listNoCacheControls[i].RenderControl(htmlWriter);

                                html = html.Insert(indice, ContentMinifyStream.ExecuteMinifier(sb.ToString(), ContentMinifyStream.ContentMinifyStreamContentType.Html));
                            }
                        }

                        writer.Write(html);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilitarios.LogException.GravaLogException(ex);
            }
            renderMethod(writer);
        }

        public static bool DeveExecutarPageLoad(System.Web.UI.Control controle)
        {
            try
            {
                System.Web.HttpContext current = GetContext(controle);
                if (current.Items["GerarCacheLocalArquivo"] != null && (bool)current.Items["GerarCacheLocalArquivo"])
                    return true;
                else if (DeveExecutarRender(current, controle))
                    return true;
                else
                {
                    NoCacheControlAttribute noCache = (NoCacheControlAttribute)controle.GetType().GetCustomAttributes(typeof(NoCacheControlAttribute), true).FirstOrDefault();
                    if (noCache != null)
                        return true;
                    else
                        return DependenciaPageLoad(controle);
                }
            }
            catch (Exception ex)
            {
                Utilitarios.LogException.GravaLogException(ex);
                return true;
            }
        }

        private static bool DependenciaPageLoad(System.Web.UI.Control controle)
        {
            NoCacheControlAttribute noCache = (NoCacheControlAttribute)controle.GetType().GetCustomAttributes(typeof(NoCacheControlAttribute), true).FirstOrDefault();
            if (noCache != null && noCache.DependenciaPageLoadPai)
                return true;
            else
            {
                for (int i = 0; i < controle.Controls.Count; i++)
                {
                    if (DependenciaPageLoad(controle.Controls[i]))
                        return true;
                }
                return false;
            }
        }

        private static bool DeveExecutarRender(System.Web.HttpContext current, System.Web.UI.Control controle)
        {
            if (controle.Page.IsPostBack || !Constantes.AppSettings.UtilizarCache)
                return true;
            else
            {
                NoCacheControlAttribute noCache = (NoCacheControlAttribute)controle.GetType().GetCustomAttributes(typeof(NoCacheControlAttribute), true).FirstOrDefault();
                if (noCache != null)
                    return true;

                string nomeArquivo = GetNomeArquivo(current, controle);
                if (!System.IO.File.Exists(nomeArquivo))
                    return true;
                else
                    return false;
            }
        }

        private static System.Web.HttpContext GetContext(System.Web.UI.Control controle)
        {
            return (System.Web.HttpContext)controle.GetType().GetProperty("Context", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.GetProperty).GetValue(controle, null);
        }

        private static string GetNomeArquivo(System.Web.HttpContext current, System.Web.UI.Control controle)
        {
            return current.Server.MapPath(string.Format(Constantes.Cache.NomeCacheControle, current.Request.Url.AbsolutePath.Split('/').Last(), RemoveIllegalCharacters(current.Request.Url.Query), RemoveIllegalCharacters(controle.GetType().Name), RemoveIllegalCharacters(controle.ID)));
        }

        private static string RemoveIllegalCharacters(string original)
        {
            return new string(original.ToCharArray().Where(p => "abcdefghijlklmnopqrstuvwxyzABCDEFGHIJLKLMNOPQRSTUVWXYZ01234567890-._".Contains(p)).ToArray());
        }

        public delegate void Render(System.Web.UI.HtmlTextWriter writer);
    }
}

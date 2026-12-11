using System;
using System.Collections.Generic;
using System.Text;
using Searcharoo.Indexer;
using Searcharoo.Common;

namespace Turba.BLL.Busca
{
    public class ExecuteCacheSearcharoo
    {
        private static System.Timers.Timer timer;
        private static System.IO.StreamWriter streamWriter;

        static ExecuteCacheSearcharoo()
        {
            timer = new System.Timers.Timer();
            timer.AutoReset = false;
            timer.Interval = Constantes.AppSettings.TempoRegeracaoCacheSearcharooMinutos * 60 * 1000;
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


        private static void RegerarCache()
        {
            if (Constantes.AppSettings.GravarLog)
            {
                System.IO.DirectoryInfo infoDir = new System.IO.DirectoryInfo(System.IO.Path.Combine(System.Web.HttpRuntime.AppDomainAppPath, Constantes.AppSettings.DiretorioBaseLog));
                if (!infoDir.Exists)
                    infoDir.Create();

                streamWriter = new System.IO.StreamWriter(infoDir.FullName + "\\SearcharooLog-" + DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
            }

            try
            {
                if (Constantes.AppSettings.GravarLog)
                    streamWriter.WriteLine("============================= Iniciando geração do cache (" + DateTime.Now.ToString("dd/MM/yyyy HH:MM") + ") =============================");

                Spider spider = new Spider();
                spider.SpiderProgressEvent += new SpiderProgressEventHandler(OnProgressEvent);

                string[] startPages = Preferences.StartPage.Split(new char[] { ',', ';' });

                Uri[] uris = new Uri[startPages.Length];
                for (int i = 0; i < startPages.Length; i++)
                {
                    uris[i] = new Uri(startPages[i]);
                }
                Catalog catalog = null;
                if (uris.Length == 1)
                {   // legacy behaviour, just for testing/comparison
                    catalog = spider.BuildCatalog(new Uri(Preferences.StartPage));
                }
                else
                {   // multiple start Uris allowed
                    catalog = spider.BuildCatalog(uris);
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
        }

        public static void OnProgressEvent(object source, ProgressEventArgs pea)
        {
            if (Constantes.AppSettings.GravarLog)
                streamWriter.WriteLine(">{0} :: {1}", pea.Level, pea.Message);
        }
    }
}
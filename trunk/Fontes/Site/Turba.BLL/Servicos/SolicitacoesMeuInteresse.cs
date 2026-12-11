using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Servicos
{
    public class SolicitacoesMeuInteresse
    {
        private static System.Timers.Timer timer;
        private static System.IO.StreamWriter streamWriter;
        private static TimeSpan[] horasExecucao;

        static SolicitacoesMeuInteresse()
        {
            timer = new System.Timers.Timer();
            timer.AutoReset = false;
            timer.Interval = 15 * 1000; // A cada 15 segundos
            timer.Elapsed += new System.Timers.ElapsedEventHandler(timer_Elapsed);

            horasExecucao = Constantes.AppSettings.HoraEnvioSolicitacoesMeuInteresse;
        }

        public static void IniciarProcessoEnvio()
        {
            timer.Start();
        }

        static void timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            timer.Stop();

            try
            {
                TimeSpan horaMinuto = TimeSpan.Parse(DateTime.Now.TimeOfDay.ToString("hh\\:mm"));
                if (horasExecucao != null && horasExecucao.Contains(horaMinuto))
                {
                    ExecutaEnvio();
                }
            }
            catch (Exception ex)
            {
                Utilitarios.LogException.GravaLogException(ex);
            }

            timer.Start();
        }

        private static void ExecutaEnvio()
        {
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
    }
}

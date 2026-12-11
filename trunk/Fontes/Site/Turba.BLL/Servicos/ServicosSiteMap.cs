using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Servicos
{
    public class ServicosSiteMap
    {

        public static System.Timers.Timer timer;

        static ServicosSiteMap()
        {
            timer = new System.Timers.Timer();
            timer.AutoReset = false;
            timer.Interval = 24 * 60 * 60 * 1000; //24 horas
            //timer.Interval = 15 * 1000; //15 segundos
            timer.Elapsed += new System.Timers.ElapsedEventHandler(timer_Elapsed);
        }

        public static void IniciarProcessoGeracaoSiteMap()
        {
            //timer.Start();
            timer_Elapsed(null, null);
        }

        static void timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            timer.Stop();
            //Gera o sitemap
            Turba.BLL.Utilitarios.SiteMap siteMap = new Turba.BLL.Utilitarios.SiteMap();
            siteMap.Add(new Turba.BLL.Solicitacao.BLLSolicitacao().GetAllAbertas());
            //siteMap.Add(new Turba.BLL.Cadastro.BLLNoticia().GetAll());
            siteMap.Add(new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetAll());
            siteMap.Generate(System.Web.HttpRuntime.AppDomainAppPath + "/sitemap.xml");
            timer.Start();
        }

    }
}

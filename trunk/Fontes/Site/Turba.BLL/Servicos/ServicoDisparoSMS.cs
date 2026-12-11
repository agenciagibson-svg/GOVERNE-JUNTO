using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Servicos
{
    public class ServicoDisparoSMS
    {
        public static System.Timers.Timer timer;
        static ServicoDisparoSMS()
        {
            timer = new System.Timers.Timer();
            timer.AutoReset = false;
            timer.Interval = 1 * 60 * 1000; //1 minutos
            timer.Elapsed += new System.Timers.ElapsedEventHandler(timer_Elapsed);
        }

        public static void IniciarProcessoDisparoSMS()
        {
            //timer.Start();
            timer_Elapsed(null, null);
        }

        static void timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            timer.Stop();
            try
            {
                new Turba.BLL.Sms.BLLSms().EnviarSmsPendentes();
            }
            finally
            {
                timer.Start();
            }
        }

    }
}

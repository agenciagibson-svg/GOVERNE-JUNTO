using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Servicos
{
    public class ServicoFacebook
    {

        public static System.Timers.Timer timer;

        static ServicoFacebook()
        {
            timer = new System.Timers.Timer();
            timer.AutoReset = false;
            timer.Interval = 10 * 60 * 1000; //10 minutos
            timer.Elapsed += new System.Timers.ElapsedEventHandler(timer_Elapsed);
        }

        public static void IniciarProcessoServicoFacebook()
        {
            timer_Elapsed(null, null);
        }

        static void timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            timer.Stop();
            //Executo o método de publicação e atualização
            new Turba.BLL.Cadastro.BLLFacebookPost().PublicarMensagensFacebook();
            timer.Start();
        }

    }
}

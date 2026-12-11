using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;

namespace GoverneJuntoService
{

    public partial class GoverneJunto : ServiceBase
    {
        private SolicitacaoServico Serv;

        private Timer TimerSolicitacao;
        private Timer TimerGeral;
        private Timer TimerVideos;
        private TimerCallback DelegateSolicitacao;
        private TimerCallback DelegateGeral;
        private TimerCallback DelegateVideos;

        public GoverneJunto()
        {

            InitializeComponent();
            if (!System.Diagnostics.EventLog.SourceExists("GoverneJuntoServiceSource"))
            {
                System.Diagnostics.EventLog.CreateEventSource("GoverneJuntoServiceSource", "GoverneJuntoServiceLog");
            }
            this.AutoLog = false;
            gvjLog.Source = "GoverneJuntoServiceSource";
            gvjLog.Log = "GoverneJuntoServiceLog";
        }

        protected override void OnStart(string[] args)
        {
            System.Threading.Thread.Sleep(10000);

            gvjLog.WriteEntry("Serviço Iniciado com Sucesso", EventLogEntryType.Information);
            Serv = new SolicitacaoServico(gvjLog);

            DelegateVideos = new TimerCallback(Serv.ReenviarVideoYoutube);
            TimerVideos = new Timer(DelegateVideos, null, 0, Serv.TickVideos);

            //DelegateSolicitacao = new TimerCallback(Serv.GerenciarSolicitacao);
            //TimerSolicitacao = new Timer(DelegateSolicitacao, null, 0, Serv.TickFinalizaSolicitacao);

            DelegateGeral = new TimerCallback(AcoesGerais);
            TimerGeral = new Timer(DelegateGeral, null, 0, Serv.TickGeral);
        }

        public void AcoesGerais(Object stateinfo)
        {
            SolicitacaoServico solicita = new SolicitacaoServico(gvjLog);

            //Verifica Erro Finalizar Solicitacao

            solicita.VerificaErroSolicitacao();

            //solicita.EnviaEmailPrefeitrua(); //Foi desativado

            //solicita.EnviaEmailPolitico();
            
        }

        protected override void OnStop()
        {

            TimerSolicitacao.Dispose();
            gvjLog.WriteEntry("Serviço parou");

        }

        protected override void OnShutdown()
        {
            TimerSolicitacao.Dispose();
            gvjLog.WriteEntry("Serviço caiu");
        }


    }
}

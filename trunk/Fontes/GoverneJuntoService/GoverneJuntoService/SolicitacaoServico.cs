using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GoverneJuntoService
{
    public class SolicitacaoServico
    {
        public System.Diagnostics.EventLog log;

        public SolicitacaoServico(System.Diagnostics.EventLog _log)
        {
            log = _log;
        }

        public long TickFinalizaSolicitacao
        {
            get { return GoverneJuntoService.Properties.Settings.Default.TickFinalizarSolicitacao; }

        }

        public long TickGeral
        {
            get { return GoverneJuntoService.Properties.Settings.Default.TickGeral; }
        }

        public void ReenviarVideoYoutube(Object stateInfo)
        {
            log.WriteEntry("Reenviando vídeos do youtube");
            try
            {
                System.Net.WebClient WebRequest = new System.Net.WebClient();

                string ret = UTF8Encoding.UTF8.GetString(WebRequest.DownloadData(GoverneJuntoService.Properties.Settings.Default.PathServicoSolicitacao +
                                                                                 GoverneJuntoService.Properties.Settings.Default.MetodoReenviarVideosYoutube)).ToString();
                if (ret=="{}")
                    log.WriteEntry("Método de reenvio de vídeos finalizado com sucesso.");
            }
            catch (Exception ex)
            {
                log.WriteEntry("Erro reenvio de vídeos. Detalhe: " + ex.Message);
            }
        }

        public long TickVideos
        {
            get { return Convert.ToInt64(GoverneJuntoService.Properties.Settings.Default.TickReenviarVideosYoutube); }
        }

        public void FinalizarSolicitacao()
        {

            log.WriteEntry("Finalizando Solicitacoes");
            try
            {
                System.Net.WebClient WebRequest = new System.Net.WebClient();

                string ret = UTF8Encoding.UTF8.GetString(WebRequest.DownloadData(GoverneJuntoService.Properties.Settings.Default.PathServicoSolicitacao +
                                                                                 GoverneJuntoService.Properties.Settings.Default.MetodoFinalizaSolicitacao +
                                                                                 GoverneJuntoService.Properties.Settings.Default.TempoLimiteFinalizarSolicitacao)).ToString().Replace("}", "").Replace("{", "");
                if (ret.Split(':').Length > 1)
                    log.WriteEntry("Solicitacoes Finalizadas. Detalhe: " + ret.Split(':')[1]);
            }
            catch (Exception ex)
            {
                log.WriteEntry("Erro Finalizando Solicitacao Detalhe: " + ex.Message);
            }

        }

        public void ContarCurtirSolicitacao()
        {

            log.WriteEntry("Contando Curtir Solicitacao");
        }

        public void GerenciarSolicitacao(Object stateInfo)
        {
            FinalizarSolicitacao();

        }

        public void VerificaErroSolicitacao()
        {
            log.WriteEntry("Verifica Erro Finalizar Solicitacoes");
            try
            {
                System.Net.WebClient WebRequest = new System.Net.WebClient();
                string ret = UTF8Encoding.UTF8.GetString(WebRequest.DownloadData(GoverneJuntoService.Properties.Settings.Default.PathServicoSolicitacao +
                                                                                 GoverneJuntoService.Properties.Settings.Default.MetodoVerificaErroFinalizarSolicitacao)).ToString().Replace("}", "").Replace("{", "");
                if (ret.Split(':').Length > 1)
                    log.WriteEntry("Verificacao executada com sucesso. Detalhe: " + ret.Split(':')[1]);
            }
            catch (Exception ex)
            {
                log.WriteEntry("Erro Verificando Finalizacao Solicitacao Detalhe: " + ex.Message);
            }
        }

        public void EnviaEmailPolitico()
        {
            log.WriteEntry("Enviando Email Politico");
            try
            {
                System.Net.WebClient WebRequest = new System.Net.WebClient();
                string ret = UTF8Encoding.UTF8.GetString(WebRequest.DownloadData(GoverneJuntoService.Properties.Settings.Default.PathServicoSolicitacao +
                                                                                 GoverneJuntoService.Properties.Settings.Default.MetodoReenviarEmailPolitico)).ToString().Replace("}", "").Replace("{", "");
                if (ret.Split(':').Length > 1)
                    log.WriteEntry("Enviando Email Político executada com sucesso. Detalhe: " + ret.Split(':')[1]);
            }
            catch (Exception ex)
            {
                log.WriteEntry("Erro Enviando Email Político Detalhe: " + ex.Message);
            }
        }

        public void EnviaEmailPrefeitrua()
        {
            log.WriteEntry("Enviando Email Prefeitura");
            try
            {
                System.Net.WebClient WebRequest = new System.Net.WebClient();
                string ret = UTF8Encoding.UTF8.GetString(WebRequest.DownloadData(GoverneJuntoService.Properties.Settings.Default.PathServicoSolicitacao +
                                                                                 GoverneJuntoService.Properties.Settings.Default.MetodoEnviarEmailPrefeitura)).ToString().Replace("}", "").Replace("{", "");
                if (ret.Split(':').Length > 1)
                    log.WriteEntry("Enviando Email executada com sucesso. Detalhe: " + ret.Split(':')[1]);
            }
            catch (Exception ex)
            {
                log.WriteEntry("Erro Enviando Email Solicitacao Detalhe: " + ex.Message);
            }
        }

    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Sms
{
    public class BLLSms : AbstractBLLTurbaModel<Turba.DAO.LogSms_Tb>
    {

        public void CadastrarEnvioSms(int idUsuarioEnvio, string mensagem, Turba.DAO.DestinatarioSms[] destinatarios)
        {
            foreach (DestinatarioSms destinatario in destinatarios)
            {
                string mensagemIndividual = mensagem
                    .Replace("{NOME}", destinatario.DsNome)
                    .Replace("{NUMERO}", destinatario.DsNumero)
                    .Replace("{HOJE}", DateTime.Now.ToString("dd/MM/yyyy"));

                foreach (string mensagemChunk in Turba.BLL.Utilitarios.Utilitario.TruncarMensagem(mensagemIndividual, " ", 160))
                {
                    Turba.DAO.LogSms_Tb mensagemTb = new LogSms_Tb();

                    mensagemTb.DsMensagem = mensagemChunk;
                    mensagemTb.DsNomeDestinatario = destinatario.DsNome;
                    mensagemTb.DsNumeroDestino = destinatario.DsNumero;
                    mensagemTb.DtCriacao = DateTime.Now;
                    mensagemTb.FlSmsEnviado = false;
                    mensagemTb.IdUsuario = idUsuarioEnvio;

                    Gravar(mensagemTb);
                }
            }
        }

        public void EnviarSmsPendentes()
        {
            IList<LogSms_Tb> listaSms = this.Context.LogSms_Tb
                .Where(p => !p.FlSmsEnviado)
                .ToList();
            foreach (LogSms_Tb sms in listaSms)
            {
                try
                {
                    br.com.crocservices.sms.resposta respostaWs = Turba.BLL.Utilitarios.Utilitario.EnviarSmsCroc(sms.DsMensagem, sms.DsNumeroDestino);
                    switch (respostaWs.codigo)
                    {
                        case 0:
                            sms.FlSmsEnviado = true;
                            sms.DtEnvio = DateTime.Now;
                            Gravar(sms);
                            break;
                        case 1:
                        case 2:
                        case 3:
                        case 4:
                        case 5:
                        case 6:
                        case 7:
                        case 8:
                        case 9:
                            //Tratar estes casos!
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                }
            }
        }

        public void CadastrarEnvioSms(int idUsuarioEnvio, string mensagem, Turba.DAO.DestinatarioSms destinatario)
        {
            CadastrarEnvioSms(idUsuarioEnvio, mensagem, new DestinatarioSms[] { destinatario });
        }
    }
}

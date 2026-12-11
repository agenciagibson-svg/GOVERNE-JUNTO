using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.Servicos.BLL
{
    public class Solicitacao
    {

        public string FinalizaSolicitacaoTimeOut(int Periodo, int EnviaEmail)
        {
            System.Threading.Thread executaFinalizaSolicitacao = null;
            try
            {
                Int32[] dados = { Periodo, EnviaEmail };
                executaFinalizaSolicitacao = new System.Threading.Thread(FinalizaSolicitacaoTimeOut);
                executaFinalizaSolicitacao.Start(dados);
                return "Processo de Finalizar Solicitacao Iniciado.";
            }
            catch (Exception e)
            {
                executaFinalizaSolicitacao.Abort();
                return e.Message;
            }

        }

        public void FinalizaSolicitacaoTimeOut(object dados)
        {
            string retorno = "";
            string CaminhoAplicacao = (string)new System.Configuration.AppSettingsReader().GetValue("CaminhoAplicacao", typeof(string));
            try
            {
                int idUsuario = (int)new System.Configuration.AppSettingsReader().GetValue("UsuarioSistema", typeof(int));
                string RespostaPadraoPrefeitura = (string)new System.Configuration.AppSettingsReader().GetValue("RespostaPadraoPrefeitura", typeof(string));
                string BodyEmail = System.IO.File.ReadAllText(CaminhoAplicacao + (string)new System.Configuration.AppSettingsReader().GetValue("BodyEmail", typeof(string)));

                retorno = new Turba.BLL.Solicitacao.BLLSolicitacao().FinalizaSolicitacaoTimeOut(Convert.ToInt32(((Int32[])dados)[0]), idUsuario, RespostaPadraoPrefeitura, ((Int32[])dados)[1] == 1, BodyEmail);

            }
            catch (Exception ex)
            {
                retorno = ex.Message;
            }

            if (retorno != "")
            {
                System.IO.File.WriteAllText(CaminhoAplicacao + "erro" + DateTime.Now.Date.ToString("MMddyyyy") + ".log", retorno);
            }

        }

        public string VerificaErroFinalizarSolicitacaoTimeOut()
        {
            try
            {
                string CaminhoAplicacao = (string)new System.Configuration.AppSettingsReader().GetValue("CaminhoAplicacao", typeof(string));
                string f = CaminhoAplicacao + "erro" + DateTime.Now.Date.ToString("MMddyyyy") + ".log";
                if (System.IO.File.Exists(f))
                    return System.IO.File.ReadAllText(f);
                else
                    return "Finalizando Solicitaçoes";

            }
            catch (Exception ex)
            {

                return ex.Message;
            }
            
        }

        public int ContaCurtirSolicitacao(int Periodo)
        {
            return 1;
        }

        public string EnviarEmailPrefeitura()
        {
            try
            {
                List<string> bcc;

                string email = (string)new System.Configuration.AppSettingsReader().GetValue("CopiaOculta", typeof(string));
                if (email.Split('$').Length > 0)
                    bcc = email.Split('$').ToList();
                else
                    bcc = new List<string>() { email };

                string retorno = new Turba.BLL.Solicitacao.BLLSolicitacao().EnviarEmailPrefeitura((int)new System.Configuration.AppSettingsReader().GetValue("UsuarioSistema", typeof(int)), bcc);

                return retorno;
            }
            catch (Exception ex)
            {
                
                return ex.Message;
            }
            
            
        }
    }

}

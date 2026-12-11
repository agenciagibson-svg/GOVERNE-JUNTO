using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Net.Mail;
using System.Net.Configuration;


namespace Turba.Servicos.Wscorreios
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Correios" in code, svc and config file together.
    public class Correios : ICorreios
    {
        public Turba.Servicos.DTO.Cep jsonRetornaEndereco(string Cep)
        {
            try
            {
                Turba.Servicos.BLL.Cep aux = new Turba.Servicos.BLL.Cep();


                return aux.RetornaEndereco(Cep);
            }
            catch (Exception e)
            {
                throw new FaultException(e.Message);
            }

        }

        public string FinalizaSolicitacaoTimeOut(int Periodo, int EnviaEmail)
        {
            try
            {
                Turba.Servicos.BLL.Solicitacao aux = new Turba.Servicos.BLL.Solicitacao();


                return aux.FinalizaSolicitacaoTimeOut(Periodo, EnviaEmail);
            }
            catch (Exception e)
            {
                throw new FaultException(e.Message);
            }

        }

        public string VerificaErroFinalizarSolicitacaoTimeOut()
        {
            try
            {
                Turba.Servicos.BLL.Solicitacao aux = new Turba.Servicos.BLL.Solicitacao();

                return aux.VerificaErroFinalizarSolicitacaoTimeOut();
            }
            catch (Exception e)
            {
                throw new FaultException(e.Message);
            }

        }

        public string EnviarEmailPolitico()
        {
            try
            {
                //return Turba.BLL.Solicitacao.BLLSolicitacao.NovaTentativaEnviarEmailsPolitico();
                return "Método desativado.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public void ReenvioVideosYoutube()
        {
            try
            {
                new Turba.BLL.Solicitacao.BLLSolicitacao().NovaTentativaUploadVideoYoutube();
            }
            catch (Exception e)
            {
                throw new FaultException(e.Message);
            }
        }

        public string EnviarEmailPrefeitura()
        {
            try
            {
                //Turba.Servicos.BLL.Solicitacao aux = new Turba.Servicos.BLL.Solicitacao();

                //return aux.EnviarEmailPrefeitura();
                return "Serviço desabilitado.";
            }
            catch (Exception e)
            {
                throw new FaultException(e.Message);
            }

        }

        public string LoginNormal(string Usuario, string senha)
        {
            try
            {
                return Turba.BLL.Autenticacao.BLLUsuarioPersistencia.Login(Usuario, senha).ToString();
             
            }
            catch (Exception e)
            {
                return "ERRO";
            }

        }

    }
}

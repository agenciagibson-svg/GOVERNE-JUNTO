using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.ServiceModel.Web;

namespace Turba.Servicos.Wscorreios
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "ICorreios" in both code and config file together.
    [ServiceContract]
    public interface ICorreios
    {
        [OperationContract]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "jsonRetornaEndereco?Cep={Cep}")]
        Turba.Servicos.DTO.Cep jsonRetornaEndereco(string Cep);

        [OperationContract]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "FinalizaSolicitacaoTimeOut?Periodo={Periodo}&EnviaEmail={EnviaEmail}")]
        string FinalizaSolicitacaoTimeOut(int Periodo, int EnviaEmail);

        [OperationContract]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "VerificaErroFinalizarSolicitacaoTimeOut")]
        string VerificaErroFinalizarSolicitacaoTimeOut();

        [OperationContract]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "EnviarEmailPrefeitura")]
        string EnviarEmailPrefeitura();

        [OperationContract]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "ReenvioVideosYoutube")]
        void ReenvioVideosYoutube();

        [OperationContract]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "EnviarEmailPolitico")]
        string EnviarEmailPolitico();

        [OperationContract]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "LoginNormal?Usuario={Usuario}&Senha={Senha}")]
        string LoginNormal(string Usuario, string Senha);

    }
}

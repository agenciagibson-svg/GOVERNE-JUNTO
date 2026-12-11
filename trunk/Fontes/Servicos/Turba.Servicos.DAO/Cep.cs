using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.IO;

namespace Turba.Servicos.DAO
{
    public class webservicecep
    {
        public string resultado;
        public string resultado_txt;
        public string uf;
        public string cidade;
        public string bairro;
        public string tipo_logradouro;
        public string logradouro;

    }

    public class Cep
    {
        public Turba.Servicos.DTO.Cep RetornaEndereco(string Cep)
        {
            Turba.Servicos.DTO.Cep CepRetorno = new Turba.Servicos.DTO.Cep();
            try
            {
                WebClient WebRequest = new WebClient();
                System.Xml.Serialization.XmlSerializer Xs = new System.Xml.Serialization.XmlSerializer(typeof(webservicecep));
                
                //antigo 
                //System.IO.Stream srm = WebRequest.OpenRead("http://webservice.kinghost.net/web_cep.php?auth=b83c06b717af7ec322043d2fde6e9868&formato=xml&cep=" + Cep);
                //atual
                System.IO.Stream srm = WebRequest.OpenRead("http://webservice.kinghost.net/web_cep.php?auth=f958750636f39ce5a908c4bf1b5849d4&formato=xml&cep=" + Cep);
                webservicecep CepExt = (webservicecep)Xs.Deserialize(srm);

                CepRetorno.Uf = CepExt.uf;
                CepRetorno.Cidade = CepExt.cidade;
                CepRetorno.Bairro = CepExt.bairro;
                CepRetorno.TipoLogradouro = CepExt.tipo_logradouro;
                CepRetorno.Logradouro = CepExt.logradouro;
                CepRetorno.NrCep = Cep;
                CepRetorno.TipoEndereco = Convert.ToInt16(CepExt.resultado);


                return CepRetorno;
            }
            catch (Exception)
            {
                return CepRetorno;
                throw;
            }



        }
    }
}

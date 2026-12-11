using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Web;
using System.Runtime.Serialization;

namespace Turba.BLL.Utilitarios
{

    public class EnderecoTipo
    {
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Logradouro { get; set; }
        public string NrCep { get; set; }
        public int TipoEndereco { get; set; }
        public string TipoLogradouro { get; set; }
        public string Uf { get; set; }
    }

    public class Endereco
    {

        public static EnderecoTipo RetornaDadosCep(string Cep)
        {
            WebClient WebRequest = new WebClient();
            string ret = UTF8Encoding.UTF8.GetString(WebRequest.DownloadData(Turba.BLL.Constantes.AppSettings.HostWCFSite + Turba.BLL.Constantes.AppSettings.ServicoCEP + Cep)).ToString();
            ret = ret.Substring(ret.IndexOf(":") + 1);
            ret = ret.Substring(0, ret.Length - 1);
            return new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<EnderecoTipo>(ret);
        }

        public static string RetornaEndereco(string Cep)
        {

            try
            {
                WebClient WebRequest = new WebClient();
                string ret = UTF8Encoding.UTF8.GetString(WebRequest.DownloadData(Turba.BLL.Constantes.AppSettings.HostWCFSite + Turba.BLL.Constantes.AppSettings.ServicoCEP + Cep)).ToString().Replace("jsonRetornaEnderecoResult", "EnderecoTipo");
                return ret.Substring(16, ret.Length - 17);
            }
            catch (Exception)
            {
                return string.Empty;
                throw;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GoverneJuntoService
{

    public class WebClientTimeOut : System.Net.WebClient
    {
        private int timeout;
        public int Timeout
        {
            get
            {
                return timeout;
            }
            set
            {
                timeout = value;
            }
        }
        public WebClientTimeOut(Uri address,int milisegundos)
        {
            this.timeout = milisegundos;
            var objWebClient = GetWebRequest(address);
        }

        protected override System.Net.WebRequest GetWebRequest(Uri address)
        {
            var objWebRequest = base.GetWebRequest(address);
            objWebRequest.Timeout = this.timeout;
            return objWebRequest;
        }
    }
}

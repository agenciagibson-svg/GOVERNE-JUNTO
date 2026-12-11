using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.SessionController
{
    public class SolicitacaoSession : SessionController<SolicitacaoSession>
    {

        int idSolicitacao;
        string tituloSolicitacao;

        public static int IdSolicitacao
        {
            get
            {
                return CurrentSession.idSolicitacao;
            }
            set
            {
                CurrentSession.idSolicitacao = value;
            }
        }
        public static string TituloSolicitacao {
            get {
                return CurrentSession.tituloSolicitacao;
            }
            set
            {
                CurrentSession.tituloSolicitacao = value;
            }
        }
    }
}

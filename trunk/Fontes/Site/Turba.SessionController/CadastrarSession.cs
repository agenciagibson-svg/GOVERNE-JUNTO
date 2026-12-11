using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.SessionController
{
    public class CadastrarSession : SessionController<CadastrarSession>
    {
        string nomeUsuario = "";
        string hashValidacaoEmail = "";
        string emailEnvio = "";

        public static string NomeUsuario
        {
            get
            {
                return CurrentSession.nomeUsuario;
            }
            set
            {
                CurrentSession.nomeUsuario = value;
            }
        }

        public static string HashValidacaoEmail
        {
            get
            {
                return CurrentSession.hashValidacaoEmail;
            }
            set
            {
                CurrentSession.hashValidacaoEmail = value;
            }
        }

        public static string EmailEnvio
        {
            get
            {
                return CurrentSession.emailEnvio;
            }
            set
            {
                CurrentSession.emailEnvio = value;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.SessionController
{
    public class ContatoSession : SessionController<ContatoSession>
    {
        string nomeUsuario = "";
        string emailEnvio = "";
        string mensagem = "";
        string assunto = "";
        string nomeCidade = "";
        string telefone = "";
        string cdUF = "";

        public static string NomeCidade
        {
            get { return CurrentSession.nomeCidade; }
            set { CurrentSession.nomeCidade = value; }
        }

        public static string CdUF
        {
            get { return CurrentSession.cdUF; }
            set { CurrentSession.cdUF = value; }
        }

        public static string Telefone
        {
            get { return CurrentSession.telefone; }
            set { CurrentSession.telefone = value; }
        }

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

        public static string Mensagem
        {
            get
            {
                return CurrentSession.mensagem;
            }
            set
            {
                CurrentSession.mensagem = value;
            }
        }

        public static string Assunto
        {
            get
            {
                return CurrentSession.assunto;
            }
            set
            {
                CurrentSession.assunto = value;
            }
        }

        public static void ClearSessionEmail()
        {
            System.Web.HttpContext.Current.Application.Remove(typeof(ContatoSession).FullName);
        }
    }
}

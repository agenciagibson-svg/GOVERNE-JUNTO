using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.SessionController
{
    public class UsuarioSession : SessionController<UsuarioSession>
    {
        int idUsuario = 0;
        string senha = "";


        public static int IdUsuario
        {
            get
            {
                return CurrentSession.idUsuario;
            }
            set
            {
                CurrentSession.idUsuario = value;
            }
        }

        public static string Senha
        {
            get
            {
                return CurrentSession.senha;
            }
            set
            {
                CurrentSession.senha = value;
            }
        }
    }
}

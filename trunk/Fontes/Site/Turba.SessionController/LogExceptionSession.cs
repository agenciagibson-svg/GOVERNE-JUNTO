using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.SessionController
{
    public class LogExceptionSession:SessionController<LogExceptionSession>
    {
        int? idLogException = null;
        int filtroPesquisaCodigo = -1;
        string filtroPesquisaMensagem = "";
        string filtroPesquisaTipoException = "";
        DateTime? filtroPesquisaDataInicial = null;
        DateTime? filtroPesquisaDataFinal = null;

        bool pesquisaRealizada = false;
        int paginaAtual = 0;

        /// <summary>
        /// Valor que indica se a pesquisa foi realizada ou não.
        /// </summary>
        /// Criado por Alan Lopes Melo em 07/06/2011
        public static bool PesquisaRealizada
        {
            get
            {
                return CurrentSession.pesquisaRealizada;
            }
            set
            {
                CurrentSession.pesquisaRealizada = value;
            }
        }

        /// <summary>
        /// Valor que contêm o código do Log de Excessão que será editado.
        /// </summary>
        /// Criado por Alan Lopes Melo em 07/06/2011
        public static int? IdLogException
        {
            get
            {
                return CurrentSession.idLogException;
            }
            set
            {
                CurrentSession.idLogException = value;
            }
        }

        /// <summary>
        /// Valor que contêm o código do Log de Excessão do filtro da pesquisa.
        /// </summary>
        /// Criado por Alan Lopes Melo em 07/06/2011
        public static int FiltroPesquisaCodigo
        {
            get
            {
                return CurrentSession.filtroPesquisaCodigo;
            }
            set
            {
                CurrentSession.filtroPesquisaCodigo = value;
            }
        }

        /// <summary>
        /// Valor utilizado na pesquisa por mensagem de erro.
        /// </summary>
        /// Criado por Alan Lopes Melo em 07/06/2011
        public static string FiltroPesquisaMensagem
        {
            get
            {
                return CurrentSession.filtroPesquisaMensagem;
            }
            set
            {
                CurrentSession.filtroPesquisaMensagem = value;
            }
        }

        /// <summary>
        /// Valor utilizado na pesquisa por tipo de mensagem de erro.
        /// </summary>
        /// Criado por Alan Lopes Melo em 07/06/2011
        public static string FiltroPesquisaTipoException
        {
            get
            {
                return CurrentSession.filtroPesquisaTipoException;
            }
            set
            {
                CurrentSession.filtroPesquisaTipoException = value;
            }
        }

        /// <summary>
        /// Valor que indica se deve ser pesquisado pela data inicial da ocorrência do erro.
        /// </summary>
        /// Criado por Alan Lopes Melo em 07/06/2011
        public static DateTime? FiltroPesquisaDataInicial
        {
            get
            {
                return CurrentSession.filtroPesquisaDataInicial;
            }
            set
            {
                CurrentSession.filtroPesquisaDataInicial = value;
            }
        }

        /// <summary>
        /// Valor que indica se deve ser pesquisado pela data final da ocorrência do erro.
        /// </summary>
        /// Criado por Alan Lopes Melo em 07/06/2011
        public static DateTime? FiltroPesquisaDataFinal
        {
            get
            {
                return CurrentSession.filtroPesquisaDataFinal;
            }
            set
            {
                CurrentSession.filtroPesquisaDataFinal = value;
            }
        }

        /// <summary>
        /// Valor contendo a página atual da última pesquisa realizada pelo usuário.
        /// </summary>
        /// Criado por Alan Lopes Melo em 07/06/2011
        public static int PaginaAtual
        {
            get
            {
                return CurrentSession.paginaAtual;
            }
            set
            {
                CurrentSession.paginaAtual = value;
            }
        }

        private DAO.LogException_Tb logException;

        public static DAO.LogException_Tb LogException
        {
            get { return CurrentSessionEmail.logException; }
            set { CurrentSessionEmail.logException = value; }
        }

        protected static LogExceptionSession CurrentSessionEmail
        {
            get
            {
                LogExceptionSession obj = System.Web.HttpContext.Current.Application[typeof(LogExceptionSession).FullName] as LogExceptionSession;
                if (obj == null)
                {
                    obj = new LogExceptionSession();
                    System.Web.HttpContext.Current.Application.Add(typeof(LogExceptionSession).FullName, obj);
                }
                return obj;
            }
        }

        public static void ClearSessionEmail()
        {
            System.Web.HttpContext.Current.Application.Remove(typeof(LogExceptionSession).FullName);
        }
    }
}

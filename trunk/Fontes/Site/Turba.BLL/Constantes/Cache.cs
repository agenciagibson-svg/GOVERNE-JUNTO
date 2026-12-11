using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Constantes
{
    public static class Cache
    {
        /// <summary>
        /// {0} = Diretório com o nome da página
        /// </summary>
        public static string DiretorioCachePagina
        {
            get
            {
                return AppSettings.DiretorioBaseCache+"/{0}";
            }
        }

        /// <summary>
        /// {0} = Diretório com o nome da página
        /// {1} = QueryString utilizada para se gerar a página
        /// {2} = Tipo do controle relativo ao cache
        /// {3} = ID do controle relativo ao cache
        /// </summary>
        public static string NomeCacheControle
        {
            get
            {
                return DiretorioCachePagina + "/{1}_{2}_{3}.html";
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Constantes
{
    class ErrorCode
    {
        /// <summary>
        /// Lista de codigos de exceptions
        /// </summary>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public enum ExceptionCode
        {
            //Erro ao deletar uma registro usado por outra entidade
            errorForeingKey = 547
        };
        public enum ExceptionCodeExtern
        {
            erroDuplicateForeignKey = 2601
        };
    }
}

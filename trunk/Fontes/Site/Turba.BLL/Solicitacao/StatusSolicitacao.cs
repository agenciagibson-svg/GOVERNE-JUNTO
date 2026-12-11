using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Solicitacao
{
    public enum StatusSolicitacao
    {
        Aberta = 1,
        Encaminhada = 2,
        Visualizada = 3,
        Respondida = 4,
        Cancelada = 5,
        NaoRespondida = 6
    }
}

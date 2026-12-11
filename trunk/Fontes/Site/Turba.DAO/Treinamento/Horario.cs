using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO.Treinamento
{
    public class Horario
    {
        public int IdTreinamentoConfiguracaoHorario { get; set; }
        public string DsHora { get; set; }
        public bool FlDisponivel { get; set; }
        public int? IdUsuario { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Feriado
{
    public class BLLFeriado: AbstractBLLTurbaModel<Turba.DAO.Feriado_Tb>
    {
        public IList<Turba.DAO.Feriado_Tb> GetFeriadosMes(int mes, int ano)
        {
            if (mes < 1 || mes > 12)
                throw new Exception("Mês inválido.");
            if (ano < 1)
                throw new Exception("Ano inválido.");

            return this.Context.Feriado_Tb
                .Where(p => p.DtFeriado.Month == mes && p.DtFeriado.Year == ano)
                .ToList();
        }
        public IList<Turba.DAO.Feriado_Tb> GetFeriadosMes()
        {
            return this.Context.Feriado_Tb
                .Where(p => p.DtFeriado >= DateTime.Now)
                .ToList();
        }
    }
}

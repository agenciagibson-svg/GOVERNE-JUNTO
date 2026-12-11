using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Solicitacao
{
    public class BLLAtividadeConvite : AbstractBLLTurbaModel<Turba.DAO.AtividadeConviteExterno_Tb>
    {
        public IList<Turba.DAO.AtividadeConviteExterno_Tb> GetAll(int? idAtividade)
        {
            var query = Context.AtividadeConviteExterno_Tb.AsQueryable();

            if (idAtividade != null)
                query = query.Where(p => p.IdSolicitacao == idAtividade.Value);

            return query.OrderBy(p=>p.DsNome).ToList();
        }
    }
}

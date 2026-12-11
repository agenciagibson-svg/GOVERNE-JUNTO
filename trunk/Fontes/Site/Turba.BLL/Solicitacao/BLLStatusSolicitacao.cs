using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Solicitacao
{
    public class BLLStatusSolicitacao : AbstractBLLTurbaModel<StatusSolicitacao_Tb>
    {
        public IList<StatusSolicitacao_Tb> GetAll()
        {
            return Context.StatusSolicitacao_Tb.OrderBy(p => p.DsStatusSolicitacao).ToList();
        }
    }
}

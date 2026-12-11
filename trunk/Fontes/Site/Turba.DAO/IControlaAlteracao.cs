using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO
{
    public interface IControlaAlteracao
    {
        DateTime DtCadastro { get; set; }
        int? IdUsuarioCadastro { get; set; }

        DateTime? DtAlteracao { get; set; }
        int? IdUsuarioAlteracao { get; set; }

        DateTime? DtDesativacao { get; set; }
        int? IdUsuarioDesativacao { get; set; }
    }
}

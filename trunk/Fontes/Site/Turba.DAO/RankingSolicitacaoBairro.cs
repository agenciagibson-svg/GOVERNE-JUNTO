using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.EntityClient;
using System.Data.Common;

namespace Turba.DAO
{
    public class RankingSolicitacaoBairro
    {
        int idBairro = 0;
        int diferenca = 0;
        string dsNome = null;

        public int IdBairro
        {
            get { return idBairro; }
            set { idBairro = value; }
        }

        public string DsNome
        {
            get { return dsNome; }
            set { dsNome = value; }
        }

        public int Diferenca
        {
            get { return diferenca < 0 ? 0 : diferenca; }
            set { diferenca = value; }
        }

        public RankingSolicitacaoBairro()
        { }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.EntityClient;
using System.Data.Common;

namespace Turba.DAO
{
    public class RankingCidades
    {
        public int NrPosicao { get; set; }
        public int VrPontuacao { get; set; }
        public int IdCidade { get; set; }
        public string CdUF { get; set; }
        public string DsNomeCidade { get; set; }
        public int QtdSolicitacoesCidade { get; set; }
        public int QtdSolicitacoesRespondidasCidade { get; set; }
        public decimal MediaNotasCidade { get; set; }
        public decimal PercSolicitacoesRespondidasCidade { get; set; }
        public int QtdTotalSolicitacoes { get; set; }
        public int QtdTotalSolicitacoesRespondidas { get; set; }
        public decimal MediaNotas { get; set; }
        public decimal PercTotalSolicitacoesRespondidas { get; set; }
        public decimal RelMedias { get; set; }
        public decimal RelPercentuais { get; set; }
    }
}

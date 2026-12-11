using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO
{
    public class EvolucaoSolicitacaoCidade
    {
        public int NrAno {get;set;}
        //public int NrSemana {get;set;}
        public int NrDia { get; set; }
        public int QtdSolicitacaoCadastrada {get;set;}
        public int QtdSolicitacaoRespondida {get;set;}
        public int QtdSolicitacaoAvaliadas {get;set;}
        public int QtdSolicitacaoBemAvaliada {get;set;}
        public decimal PercSolicitacaoBemAvaliada {get;set;}
        public string DtPeriodo {get;set;}
    }
}

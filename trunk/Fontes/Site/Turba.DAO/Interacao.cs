using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO
{
    public class Interacao
    {
        public int IdSolicitacaoInteracao { get; set; }
        public int IdSolicitacao { get; set; }
        public int IdUsuarioInteracao { get; set; }
        public int? IdStatusSolicitacaoAnterior { get; set; }
        public int IdStatusSolicitacaoAtual { get; set; }
        public string DsHistorico { get; set; }
        public DateTime DtCadastro { get; set; }
        public string DsIP { get; set; }
        public string DsInteracao { get; set; }
        public IList<InteracaoAnexo> Anexos { get; set; }
    }
}

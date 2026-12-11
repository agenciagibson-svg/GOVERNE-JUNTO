using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.DAO
{
    public class InteracaoAnexo
    {
        public int IdSolicitacaoAnexo { get; set; }
        public int IdSolicitacaoInteracao { get; set; }
        public int IdSolicitacao { get; set; }
        public string DsTitulo { get; set; }
        public string DsPath { get; set; }
        public string FlTipoAnexo { get; set; }
        public string DsExtensaoArquivo { get; set; }
        public decimal VrTamanhoArquivo { get; set; }
    }
}

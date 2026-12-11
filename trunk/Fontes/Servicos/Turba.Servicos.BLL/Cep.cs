using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.Servicos.BLL
{
    public class Cep
    {

        public Turba.Servicos.DTO.Cep RetornaEndereco(string Cep)
        {
            Turba.Servicos.DTO.Cep endereco = new Turba.Servicos.DAO.Cep().RetornaEndereco(Cep);

            return FormatarRetorno(endereco);
        }

        private Turba.Servicos.DTO.Cep FormatarRetorno(Turba.Servicos.DTO.Cep retorno)
        {
            return retorno;
        }


    }
}

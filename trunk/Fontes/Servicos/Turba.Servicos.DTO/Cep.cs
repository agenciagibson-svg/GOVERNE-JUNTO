using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.Servicos.DTO
{
    public class Cep
    {

        public string Uf;
        public string Cidade;
        public string Bairro;
        public string TipoLogradouro;
        public string Logradouro;
        public string NrCep;
        public Int16 TipoEndereco;// 0 nao encontrado 1 completo 2 unico

        public Cep()
        {
            Uf = "";
            Cidade = "";
            Bairro = "";
            TipoLogradouro = "";
            Logradouro = "";
            NrCep = "";
            TipoEndereco = -1;

        }

    }
}

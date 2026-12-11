using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Cadastro
{
    public class BLLTelefonePolitico : AbstractBLLTurbaModel<TelefonePolitico_Tb>
    {
        public IList<TelefonePolitico_Tb> AtualizarListaTelefones(int idUsuarioPolitico, BLL.Cadastro.BLLUsuarioPolitico.TelefonePoliticoPost[] arrayTelefones)
        {
            IList<TelefonePolitico_Tb> telefones = this.Context.TelefonePolitico_Tb.Where(p => p.IdUsuarioPolitico == idUsuarioPolitico).ToList();
            IList<TelefonePolitico_Tb> telefonesNovos = new List<TelefonePolitico_Tb>();
            Dictionary<int, TelefonePolitico_Tb> delecoes = new Dictionary<int, TelefonePolitico_Tb>();
            foreach (TelefonePolitico_Tb tel in telefones)
            {
                delecoes.Add(tel.IdTelefonePolitico, tel);
            }

            foreach (BLLUsuarioPolitico.TelefonePoliticoPost tel in arrayTelefones)
            {
                TelefonePolitico_Tb telefone;
                if (tel.IdTelefone == null)
                {
                    telefone = new TelefonePolitico_Tb();
                    telefone.NrTelefone = tel.NrTelefone;
                    telefone.FlTipoTelefone = "T";
                    telefonesNovos.Add(telefone);
                }
                else
                {
                    delecoes.Remove(tel.IdTelefone.Value);
                    telefone = GetById(tel.IdTelefone.Value);
                    telefone.NrTelefone = tel.NrTelefone;
                    Gravar(telefone);
                }

            }
            foreach (TelefonePolitico_Tb tel in delecoes.Values)
            {
                Delete(tel);
            }
            return telefonesNovos;
        }
    }
}

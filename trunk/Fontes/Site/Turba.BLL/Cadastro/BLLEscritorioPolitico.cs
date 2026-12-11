using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Cadastro
{
    public class BLLEscritorioPolitico : AbstractBLLTurbaModel<EscritorioPolitico_Tb>
    {
        public IList<EscritorioPolitico_Tb> AtualizaEscritorio(int idUsuarioPolitico, BLLUsuarioPolitico.EscritorioPoliticoPost[] arrayEscritorios)
        {
            IList<EscritorioPolitico_Tb> escritorios = this.Context.EscritorioPolitico_Tb.Where(p => p.IdUsuarioPolitico == idUsuarioPolitico).ToList();
            IList<EscritorioPolitico_Tb> escritoriosNovos = new List<EscritorioPolitico_Tb>();
            Dictionary<int, EscritorioPolitico_Tb> delecoes = new Dictionary<int, EscritorioPolitico_Tb>();

            foreach (EscritorioPolitico_Tb esc in escritorios)
            {
                delecoes.Add(esc.IdEscritorioPolitico, esc);
            }

            foreach (BLLUsuarioPolitico.EscritorioPoliticoPost esc in arrayEscritorios)
            {
                EscritorioPolitico_Tb escritorio;
                if (esc.IdEscritorio == null)
                {
                    escritorio = new EscritorioPolitico_Tb();
                    escritorio.DsEndereco = esc.DsEndereco;
                    escritoriosNovos.Add(escritorio);
                }
                else
                {
                    escritorio = GetById(esc.IdEscritorio.Value);
                    escritorio.DsEndereco = esc.DsEndereco;
                    Gravar(escritorio);
                    delecoes.Remove(escritorio.IdEscritorioPolitico);
                }
            }

            foreach (EscritorioPolitico_Tb esc in delecoes.Values)
            {
                Delete(esc);
            }

            return escritoriosNovos;

        }
    }
}

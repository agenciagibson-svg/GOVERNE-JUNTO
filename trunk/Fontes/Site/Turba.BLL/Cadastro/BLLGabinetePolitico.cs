using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Cadastro
{
    public class BLLGabinetePolitico : AbstractBLLTurbaModel<GabinetePolitico_Tb>
    {
        public IList<GabinetePolitico_Tb> AtualizaGabinetes(int idUsuarioPolitico, BLLUsuarioPolitico.GabinetePoliticoPost[] arrayGabinete)
        {
            IList<GabinetePolitico_Tb> gabinetes = this.Context.GabinetePolitico_Tb.Where(p => p.IdUsuarioPolitico == idUsuarioPolitico).ToList();
            IList<GabinetePolitico_Tb> gabinetesNovos = new List<GabinetePolitico_Tb>();
            Dictionary<int, GabinetePolitico_Tb> delecoes = new Dictionary<int, GabinetePolitico_Tb>();
            foreach (GabinetePolitico_Tb gabinete in gabinetes)
            {
                delecoes.Add(gabinete.IdGabinetePolitico, gabinete);
            }

            foreach (BLLUsuarioPolitico.GabinetePoliticoPost gabinete in arrayGabinete)
            {
                GabinetePolitico_Tb gTemp;
                if (gabinete.IdGabinete == null)
                {
                    gTemp = new GabinetePolitico_Tb();
                    gTemp.DsEndereco = gabinete.DsEndereco;
                    gabinetesNovos.Add(gTemp);
                }
                else
                {
                    gTemp = GetById(gabinete.IdGabinete.Value);
                    gTemp.DsEndereco = gabinete.DsEndereco;
                    Gravar(gTemp);
                    delecoes.Remove(gTemp.IdGabinetePolitico);
                }
            }

            foreach (GabinetePolitico_Tb g in delecoes.Values)
            {
                Delete(g);
            }

            return gabinetesNovos;
        }
    }
}

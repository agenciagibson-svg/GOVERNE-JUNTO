using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Autenticacao
{
    public class BLLLocalizacaoUsuario : AbstractBLLTurbaModel<Turba.DAO.LocalizacaoUsuario_Tb>
    {
        public void Inserir(string vrLatitude, string vrLongitude, int idUsuario)
        {
            Turba.DAO.LocalizacaoUsuario_Tb loc = new DAO.LocalizacaoUsuario_Tb();
            loc.DtCriacao = DateTime.Now;
            loc.IdUsuario = idUsuario;
            loc.VrLatitude = vrLatitude;
            loc.VrLongitude = vrLongitude;
            Gravar(loc);
        }
        public IList<Turba.DAO.LocalizacaoUsuario_Tb> GetPontosLocalizacaoUsuario(int idUsuario, DateTime? from = null)
        {
            DateTime inicio = DateTime.Now.Date;
            if (from != null)
                inicio = from.Value;

            return this.Context.LocalizacaoUsuario_Tb
                .Where(p => p.IdUsuario == idUsuario && p.DtCriacao >= inicio)
                .OrderBy(p => p.DtCriacao)
                .ToList();
        }
    }
}

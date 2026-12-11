using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Cadastro
{
    public class BLLAreaInteresse : AbstractBLLTurbaModel<AreaInteresse_Tb>
    {
        /// <summary>
        /// Método para obter as áreas de interesse do usuário
        /// </summary>
        /// <returns>Lista com as áreas de interesse</returns>
        /// Criado por Nadson Luiz em 15/08/2012
        public IList<AreaInteresse_Tb> GetAllporUsuario(int idUsuario)
        {
            return Context.AreaInteresse_Tb
                .Where(p => p.IdUsuario == idUsuario).ToList();
        }


        public IList<AreaInteresse_Tb> GetAreaInteresse(int idUsuario, int idAreaInteresse, string codUF, int? idBairro, int? idCidade, int? idSegmento, int? idTipoSolicitacao)
        {
            var query = Context.AreaInteresse_Tb.AsQueryable();

            if (idUsuario != 0)
            {
                query = query.Where(p => p.IdUsuario == idUsuario);
            }
            if (idAreaInteresse != 0)
            {
                query = query.Where(p => p.IdAreaInteresse == idAreaInteresse);
            }
            if (string.IsNullOrEmpty(codUF))
            {
                query = query.Where(p => p.CdUF == codUF);
            }
            if (idBairro != null)
            {
                query = query.Where(p => p.IdBairro == idBairro);
            }
            if (idCidade != null)
            {
                query = query.Where(p => p.IdCidade == idCidade);
            }
            if (idSegmento != null)
            {
                query = query.Where(p => p.IdSegmento == idSegmento);
            }
            if (idTipoSolicitacao != null)
            {
                query = query.Where(p => p.IdTipoSolicitacao == idTipoSolicitacao);
            }

            return query.ToList();
        }
    }
}

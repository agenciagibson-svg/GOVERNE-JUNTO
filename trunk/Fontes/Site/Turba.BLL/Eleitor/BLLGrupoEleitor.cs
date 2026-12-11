using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Eleitor
{
    public class BLLGrupoEleitor : AbstractBLLTurbaModel<GruposEleitor_Tb>
    {

        public enum GrupoOrdem
        {
            IdC,
            IdD,
            NomeC,
            NomeD,
            DataC,
            DataD,
            CriadorC,
            CriadorD,
            PoliticoC,
            PoliticoD,
            Nenhum
        }

        public int GetQuantityGrupos(int? idUsuarioPolitico, int? idUsuarioCriacao, DateTime? dtCriacao, string dsNome, GrupoOrdem ordem)
        {
            return GetQueryGrupos(idUsuarioPolitico, idUsuarioCriacao, dtCriacao, dsNome, ordem).Count();
        }

        public IList<GrupoEleitor> GetGrupos(int? idUsuarioPolitico, int? idUsuarioCriacao, DateTime? dtCriacao, string dsNome, GrupoOrdem ordem)
        {
            return GetQueryGrupos(idUsuarioPolitico, idUsuarioCriacao, dtCriacao, dsNome, ordem)
                .Select(p => new GrupoEleitor()
                {
                    DsNome = p.DsNome,
                    DtCriacao = p.DtCriacao,
                    IdGrupoEleitor = p.IdGruposEleitor,
                    IdUsuarioCriacao = p.IdUsuarioCriacao,
                    DsNomeCriador = p.Usuario_Tb.DsNome,
                    IdUsuarioPolitico = p.IdUsuarioPolitico,
                    DsNomeUsuarioPolitico = p.UsuarioPolitico_Tb.Usuario_Tb.DsNome,
                    QtdEleitores = p.Eleitor_Tb.Count()
                }).ToList();
        }

        public IList<GrupoEleitor> GetGrupos(int? idUsuarioPolitico, int? idUsuarioCriacao, DateTime? dtCriacao, string dsNome, GrupoOrdem ordem, int skip, int take)
        {
            return GetQueryGrupos(idUsuarioPolitico, idUsuarioCriacao, dtCriacao, dsNome, ordem)
                .Skip(skip)
                .Take(take)
                .Select(p => new GrupoEleitor()
                {
                    DsNome = p.DsNome,
                    DtCriacao = p.DtCriacao,
                    IdGrupoEleitor = p.IdGruposEleitor,
                    IdUsuarioCriacao = p.IdUsuarioCriacao,
                    DsNomeCriador = p.Usuario_Tb.DsNome,
                    IdUsuarioPolitico = p.IdUsuarioPolitico,
                    DsNomeUsuarioPolitico = p.UsuarioPolitico_Tb.Usuario_Tb.DsNome,
                    QtdEleitores = p.Eleitor_Tb.Count()
                }).ToList();
        }

        private IEnumerable<GruposEleitor_Tb> GetQueryGrupos(int? idUsuarioPolitico, int? idUsuarioCriacao, DateTime? dtCriacao, string dsNome, GrupoOrdem ordem)
        {
            var query = this.Context.GruposEleitor_Tb.AsQueryable();

            if (idUsuarioPolitico != null)
                query = query.Where(p => p.IdUsuarioPolitico == idUsuarioPolitico.Value);

            if (idUsuarioCriacao != null)
                query = query.Where(p => p.IdUsuarioCriacao == idUsuarioCriacao.Value);

            if (dtCriacao != null)
                query = query.Where(p => p.DtCriacao == dtCriacao.Value);

            if(!string.IsNullOrEmpty(dsNome))
                query = query.Where(p => p.DsNome.Trim().ToLower().Contains(dsNome.Trim().ToLower()));

            if(ordem == GrupoOrdem.Nenhum)
                return query.OrderBy(p => p.IdGruposEleitor);
            Func<GruposEleitor_Tb, object> paramOrdenacao = null;
            switch(ordem)
            {
                case GrupoOrdem.CriadorC:
                case GrupoOrdem.CriadorD:
                    paramOrdenacao = p => p.Usuario_Tb.DsNome;
                    break;
                case GrupoOrdem.DataC:
                case GrupoOrdem.DataD:
                    paramOrdenacao = p => p.DtCriacao;
                    break;
                case GrupoOrdem.IdC:
                case GrupoOrdem.IdD:
                    paramOrdenacao = p => p.IdGruposEleitor;
                    break;
                case GrupoOrdem.NomeC:
                case GrupoOrdem.NomeD:
                    paramOrdenacao = p => p.DsNome;
                    break;
                case GrupoOrdem.PoliticoC:
                case GrupoOrdem.PoliticoD:
                    paramOrdenacao = p => p.UsuarioPolitico_Tb.Usuario_Tb.DsNome;
                    break;
            }
            if (new GrupoOrdem[] { GrupoOrdem.CriadorC, GrupoOrdem.DataC, GrupoOrdem.IdC, GrupoOrdem.NomeC, GrupoOrdem.PoliticoC }.Contains(ordem))
                return query.OrderBy(paramOrdenacao);
            return query.OrderByDescending(paramOrdenacao);
        }
    }
}

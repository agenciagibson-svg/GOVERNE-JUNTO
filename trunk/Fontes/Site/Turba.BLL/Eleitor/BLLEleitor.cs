using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Eleitor
{
    public class BLLEleitor : AbstractBLLTurbaModel<Eleitor_Tb>
    {

        public enum OrdemEleitores
        {
            IdC,
            IdD,
            NomeC,
            NomeD,
            EmailC,
            EmailD,
            Nenhum
        }

        public IList<EleitorCompleto> GetEleitoresComEmail(int? idGrupoEleitor, int[] selecionados)
        {
            var query = this.Context.Eleitor_Tb.AsQueryable();

            query = query.Where(p => p.DsEmail != null);
            if (idGrupoEleitor != null)
                query = query.Where(p => p.IdGruposEleitor == idGrupoEleitor.Value);

            if (selecionados.Length > 0)
                query = query.Where(p => !selecionados.Contains(p.IdEleitor));

            return query.Select(p => new EleitorCompleto()
            {
                IdEleitor = p.IdEleitor,
                CdSexo = p.CdSexo,
                CdUF = p.CdUF,
                DsCep = p.DsCep,
                DsEmail = p.DsEmail,
                DsEndereco = p.DsEndereco,
                DsNome = p.DsNome,
                DsNumero = p.DsNumero,
                DsReferencia = p.DsReferencia,
                DsTelefone = p.DsTelefone,
                DtNascimento = p.DtNascimento,
                IdBairro = p.IdBairro,
                IdCidade = p.IdCidade,
                IdGrupoEleitor = p.IdGruposEleitor.Value
            }).ToList();
        }

        public EleitorCompleto GetEleitorByEmail(string email)
        {
            var Eleitortb = this.Context.Eleitor_Tb.Where(p => p.DsEmail == email).FirstOrDefault();
            if (Eleitortb == null)
                return null;
            return new EleitorCompleto()
            {
                CdSexo = Eleitortb.CdSexo,
                CdUF = Eleitortb.CdUF,
                DsCep = Eleitortb.DsCep,
                DsEmail = Eleitortb.DsEmail,
                DsEndereco = Eleitortb.DsEndereco,
                DsNome = Eleitortb.DsNome,
                DsNumero = Eleitortb.DsNumero,
                DsReferencia = Eleitortb.DsReferencia,
                DsTelefone = Eleitortb.DsTelefone,
                DtNascimento = Eleitortb.DtNascimento,
                IdBairro = Eleitortb.IdBairro,
                IdCidade = Eleitortb.IdCidade,
                IdEleitor = Eleitortb.IdEleitor,
                IdGrupoEleitor = Eleitortb.IdGruposEleitor.Value
            };
        }

        public IList<EleitorCompleto> GetEleitoresComTelefone(int? idGrupoEleitor, string[] selecionados)
        {
            var query = this.Context.Eleitor_Tb.AsQueryable();

            query = query.Where(p => p.DsTelefone != null && p.DsTelefone != "");
            if (idGrupoEleitor != null)
                query = query.Where(p => p.IdGruposEleitor == idGrupoEleitor.Value);

            if (selecionados.Length > 0)
                query = query.Where(p => !selecionados.Contains(p.DsTelefone.Replace("(", "").Replace(")", "").Replace(" ", "").Replace("-", "")));

            return query.Select(p => new EleitorCompleto()
            {
                CdSexo = p.CdSexo,
                CdUF = p.CdUF,
                DsCep = p.DsCep,
                DsEmail = p.DsEmail,
                DsEndereco = p.DsEndereco,
                DsNome = p.DsNome,
                DsNumero = p.DsNumero,
                DsReferencia = p.DsReferencia,
                DsTelefone = p.DsTelefone,
                DtNascimento = p.DtNascimento,
                IdBairro = p.IdBairro,
                IdCidade = p.IdCidade,
                IdEleitor = p.IdEleitor,
                IdGrupoEleitor = p.IdGruposEleitor.Value
            }).ToList();
        }

        public IList<EleitorCompleto> GetEleitoresComTelefone(int? idGrupoEleitor)
        {
            var query = this.Context.Eleitor_Tb.AsQueryable();

            query = query.Where(p => p.DsTelefone != null);
            if (idGrupoEleitor != null)
                query = query.Where(p => p.IdGruposEleitor == idGrupoEleitor.Value);

            return query.Select(p => new EleitorCompleto()
                {
                    CdSexo = p.CdSexo,
                    CdUF = p.CdUF,
                    DsCep = p.DsCep,
                    DsEmail = p.DsEmail,
                    DsEndereco = p.DsEndereco,
                    DsNome = p.DsNome,
                    DsNumero = p.DsNumero,
                    DsReferencia = p.DsReferencia,
                    DsTelefone = p.DsTelefone,
                    DtNascimento = p.DtNascimento,
                    IdBairro = p.IdBairro,
                    IdCidade = p.IdCidade,
                    IdEleitor = p.IdEleitor,
                    IdGrupoEleitor = p.IdGruposEleitor.Value
                }).ToList();
        }

        public int GetQuantityListagemEleitor(int? idEleitor, string dsNome, string dsEmail, DateTime? dtNascimento, OrdemEleitores ordem)
        {
            return GetQueryListagemEleitor(idEleitor, dsNome, dsEmail, dtNascimento, ordem).Count();
        }

        public IList<Eleitor_Tb> GetListagemEleitor(int? idEleitor, string dsNome, string dsEmail, DateTime? dtNascimento, OrdemEleitores ordem, int skip, int take)
        {
            return GetQueryListagemEleitor(idEleitor, dsNome, dsEmail, dtNascimento, ordem).Skip(skip).Take(take).ToList();
        }

        private IEnumerable<Eleitor_Tb> GetQueryListagemEleitor(int? idEleitor, string dsNome, string dsEmail, DateTime? dtNascimento, OrdemEleitores ordem)
        {
            var query = this.Context.Eleitor_Tb.AsQueryable();

            if (idEleitor != null)
                query = query.Where(p => p.IdEleitor == idEleitor.Value);

            if (!string.IsNullOrWhiteSpace(dsNome))
                query = query.Where(p => p.DsNome.Trim().ToLower().Contains(dsNome.Trim()));

            if (dtNascimento != null)
                query = query.Where(p => p.DtNascimento.Value == dtNascimento);

            Func<Eleitor_Tb, object> paramOrdenacao = p => p.DsNome;
            if (ordem == OrdemEleitores.Nenhum)
                return query;

            switch (ordem)
            {
                case OrdemEleitores.EmailC:
                case OrdemEleitores.EmailD:
                    paramOrdenacao = p => p.DsEmail;
                    break;
                case OrdemEleitores.IdC:
                case OrdemEleitores.IdD:
                    paramOrdenacao = p => p.IdEleitor;
                    break;
                case OrdemEleitores.NomeC:
                case OrdemEleitores.NomeD:
                    paramOrdenacao = p => p.DsNome;
                    break;
            }

            if (new OrdemEleitores[] { OrdemEleitores.EmailC, OrdemEleitores.IdC, OrdemEleitores.NomeC }.Contains(ordem))
                return query.OrderBy(paramOrdenacao);
            return query.OrderByDescending(paramOrdenacao);
        }
    }
}

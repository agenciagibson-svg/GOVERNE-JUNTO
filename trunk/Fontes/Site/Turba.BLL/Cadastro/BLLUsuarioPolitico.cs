using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;
using System.Data;
using System.Data.Common;
using System.Data.EntityClient;

namespace Turba.BLL.Cadastro
{

    public enum TipoPolitico
    {
        Vereador = 1,
        Prefeito = 2,
        DeputadoEstadual = 3,
        DeputadoFederal = 4
    }

    public class BLLUsuarioPolitico : AbstractBLLTurbaModel<Turba.DAO.UsuarioPolitico_Tb>
    {

        public class TelefonePoliticoPost
        {
            public int? IdTelefone { get; set; }
            public string NrTelefone { get; set; }
        }

        public class GabinetePoliticoPost
        {
            public int? IdGabinete { get; set; }
            public string DsEndereco { get; set; }
        }

        public class EscritorioPoliticoPost
        {
            public int? IdEscritorio { get; set; }
            public string DsEndereco { get; set; }
        }

        public IList<UsuarioPolitico_Tb> GetAll()
        {
            return this.Context.UsuarioPolitico_Tb.OrderBy(p => p.Usuario_Tb.DsNome).ToList();
        }

        public IList<UsuarioPolitico> GetAllDAO()
        {
            return this.Context.UsuarioPolitico_Tb.OrderBy(p => p.Usuario_Tb.DsNome).Select(p => new Turba.DAO.UsuarioPolitico()
            {
                DsNome = p.Usuario_Tb.DsNome,
                DsNomePrefeitura = p.Prefeitura_Tb.DsNome,
                DsPathImagem = p.Usuario_Tb.DsPathImagem,
                DsUrlAmigavel = p.DsUrlAmigavel,
                IdPrefeitura = p.IdPrefeitura,
                IdUsuario = p.IdUsuario,
                IdUsuarioPolitico = p.IdUsuarioPolitico
            }).ToList();
        }

        public UsuarioPolitico GetByIdDAO(int id)
        {
            return this.Context.UsuarioPolitico_Tb.Where(p => p.IdUsuarioPolitico == id)
                .Select(p => new UsuarioPolitico()
                {
                    DsNome = p.Usuario_Tb.DsNome,
                    DsNomePrefeitura = p.Prefeitura_Tb.DsNome,
                    DsPathImagem = p.Usuario_Tb.DsPathImagem,
                    DsUrlAmigavel = p.DsUrlAmigavel,
                    IdPrefeitura = p.IdPrefeitura,
                    IdUsuario = p.IdUsuario,
                    IdUsuarioPolitico = p.IdUsuarioPolitico
                }).FirstOrDefault();
        }

        public IList<UsuarioPolitico_Tb> GetAllPorCidade(int idCidade)
        {
            return Context.UsuarioPolitico_Tb
                .Where(p => p.Prefeitura_Tb.IdCidade == idCidade)
                .OrderBy(p => p.Usuario_Tb.DsNome)
                .ToList();
        }

        public IList<UsuarioPolitico> GetUsuarioPoliticoPorCidade(int idCidade)
        {
            return Context.UsuarioPolitico_Tb
                .Where(p => p.Prefeitura_Tb.IdCidade == idCidade)
                .OrderBy(p => p.Usuario_Tb.DsNome)
                .Select(p => new UsuarioPolitico()
                {
                    DsNome = p.Usuario_Tb.DsNome,
                    DsNomePrefeitura = p.Prefeitura_Tb.DsNome,
                    DsPathImagem = p.Usuario_Tb.DsPathImagem,
                    DsUrlAmigavel = p.DsUrlAmigavel,
                    IdPrefeitura = p.IdPrefeitura,
                    IdUsuario = p.IdUsuario,
                    IdUsuarioPolitico = p.IdUsuarioPolitico
                })
                .ToList();
        }

        public UsuarioPolitico_Tb GetByIdUsuario(int idUsuario)
        {
            return this.Context.UsuarioPolitico_Tb.Where(p => p.IdUsuario == idUsuario).FirstOrDefault();
        }

        public UsuarioPolitico GetUsuarioRankingByIdPolitico(int idPolitico)
        {
            BLL.Cadastro.BLLUsuarioPolitico bllPolicito = CriarObjetoNoMesmoContexto<BLL.Cadastro.BLLUsuarioPolitico>();
            UsuarioPolitico_Tb usuarioP = bllPolicito.GetById(idPolitico);
            int idCidade = usuarioP.Prefeitura_Tb.IdCidade;

            string query = @"SELECT * FROM (
                            SELECT 
                               u.DsNome,
                               up.IdUsuario,
                               up.IdUsuarioPolitico, 
                               u.DsPathImagem, 
                               up.DsUrlAmigavel, 
                               p.IdPrefeitura, 
                               cid.DsNome AS DsNomePrefeitura, 
                               ISNULL(SUM(case when s.FlApoioPolitico is null then 1 else 0 end), 0) as QtSolicitacoesApoioPendente, 
                               ISNULL(SUM(case when s.FlApoioPolitico = 0 then 1 else 0 end), 0) as QtSolicitacoesNaoApoiada, 
                               ISNULL(SUM(case when s.FlApoioPolitico = 1 then 1 else 0 end), 0) as QtSolicitacoesApoiada, 
                               Count(s.IdSolicitacao) QtSolicitacoesApoio, 
                               convert(int, ROW_NUMBER() OVER (ORDER BY Count(*) Desc)) as PosicaoRanking 
                           FROM UsuarioPolitico_Tb up
                           INNER JOIN Usuario_Tb u on u.IdUsuario = up.IdUsuario 
                           INNER JOIN Prefeitura_Tb p ON p.IdPrefeitura = up.IdPrefeitura 
                           INNER JOIN Cidade_Tb cid ON cid.IdCidade = p.IdCidade 
                           LEFT JOIN Solicitacao_Tb s on up.IdUsuarioPolitico = s.IdUsuarioPolitico AND s.IdUsuarioPolitico IS NOT NULL 
                           AND s.IdCidade = @IdCidade
                           AND s.IdStatusSolicitacao != 5
                           GROUP BY u.DsNome, up.IdUsuarioPolitico, up.IdUsuario, u.DsPathImagem, up.DsUrlAmigavel, p.IdPrefeitura, cid.DsNome 
                           ) AS tb 
                           WHERE IdUsuarioPolitico = @IdUsuarioPolitico 
                           order by tb.PosicaoRanking ASC";

            IDbConnection conn = (this.Context.Connection as EntityConnection).StoreConnection;
            conn.Open();

            using (IDbCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = query;

                System.Data.SqlClient.SqlParameter idCidadeParam = new System.Data.SqlClient.SqlParameter("@IdCidade", SqlDbType.Int);
                idCidadeParam.Direction = ParameterDirection.Input;
                idCidadeParam.Value = idCidade;
                cmd.Parameters.Add(idCidadeParam);

                System.Data.SqlClient.SqlParameter idUsuarioPoliticoParam = new System.Data.SqlClient.SqlParameter("@IdUsuarioPolitico", SqlDbType.Int);
                idUsuarioPoliticoParam.Direction = ParameterDirection.Input;
                idUsuarioPoliticoParam.Value = idPolitico;
                cmd.Parameters.Add(idUsuarioPoliticoParam);

                DbDataReader readerConcorrenteAtual = (DbDataReader)cmd.ExecuteReader();

                UsuarioPolitico usuarioRanking = this.Context.Translate<UsuarioPolitico>(readerConcorrenteAtual).First();

                return usuarioRanking;

            }

        }

        public IList<UsuarioPolitico> GetPoliticosMaisAtivosPorCidade(int idCidade)
        {
            string query = "SELECT " +
                           "    u.DsNome, " +
                           "    up.IdUsuario, " +
                           "    up.IdUsuarioPolitico, " +
                           "    u.DsPathImagem, " +
                           "    up.DsUrlAmigavel, " +
                           "    ISNULL(SUM(case when s.FlApoioPolitico is null then 1 else 0 end), 0) as QtSolicitacoesApoioPendente, " +
                           "    ISNULL(SUM(case when s.FlApoioPolitico = 0 then 1 else 0 end), 0) as QtSolicitacoesNaoApoiada, " +
                           "    ISNULL(SUM(case when s.FlApoioPolitico = 1 then 1 else 0 end), 0) as QtSolicitacoesApoiada, " +
                           "    Count(*) QtSolicitacoesApoio " +
                           "FROM Solicitacao_Tb s " +
                           "INNER JOIN UsuarioPolitico_Tb up on up.IdUsuarioPolitico = s.IdUsuarioPolitico " +
                           "INNER JOIN Usuario_Tb u on u.IdUsuario = up.IdUsuario " +
                           "WHERE s.IdUsuarioPolitico IS NOT NULL " +
                           "AND s.IdStatusSolicitacao != 5 " +
                           "AND s.IdCidade = @IdCidade " +
                           "GROUP BY u.DsNome, up.IdUsuarioPolitico, up.IdUsuario, u.DsPathImagem, up.DsUrlAmigavel " +
                           "ORDER BY Count(*) DESC";

            IDbConnection conn = (this.Context.Connection as EntityConnection).StoreConnection;
            conn.Open();

            using (IDbCommand cmd = conn.CreateCommand())
            {
                System.Data.SqlClient.SqlParameter sqlParam = null;
                cmd.CommandText = query;

                sqlParam = new System.Data.SqlClient.SqlParameter("@IdCidade", SqlDbType.Int);
                sqlParam.Value = idCidade;
                cmd.Parameters.Add(sqlParam);

                DbDataReader readerConcorrenteAtual = (DbDataReader)cmd.ExecuteReader();

                IList<DAO.UsuarioPolitico> lista = this.Context.Translate<DAO.UsuarioPolitico>(readerConcorrenteAtual).ToList();

                conn.Close();

                return lista;
            }

        }

        public IList<UsuarioPolitico> GetPoliticosMaisAtivosPorCidade(int idCidade, int? take)
        {
            var query = this.Context.Solicitacao_Tb.AsQueryable()
                        .Join(this.Context.UsuarioPolitico_Tb, sol => sol.IdUsuarioPolitico.Value, user => user.IdUsuarioPolitico, (sol, user) => new { Solicitacao_Tb = sol, UsuarioPolitico_Tb = user })
                        .Where(p => p.Solicitacao_Tb.IdCidade == idCidade && p.Solicitacao_Tb.DtApoioPolitico != null && p.Solicitacao_Tb.FlApoioPolitico == true && p.Solicitacao_Tb.IdStatusSolicitacao != 5) //5 é cancelada
                        .GroupBy(p => p.UsuarioPolitico_Tb)
                        .OrderByDescending(p => p.Count())
                        .Select(p => new UsuarioPolitico() { DsNome = p.Key.Usuario_Tb.DsNome, DsPathImagem = p.Key.Usuario_Tb.DsPathImagem, IdUsuarioPolitico = p.Key.IdUsuarioPolitico, QtSolicitacoesApoio = p.Count(), DsUrlAmigavel = p.Key.DsUrlAmigavel, IdUsuario = p.Key.Usuario_Tb.IdUsuario });

            if (take != null)
            {
                query = query.Take(take.Value);
            }

            return query.ToList();
        }

        public string Salvar(Turba.DAO.UsuarioPolitico_Tb pEntity, TelefonePoliticoPost[] arrayTelefone, GabinetePoliticoPost[] arrayGabinete, EscritorioPoliticoPost[] arrayEscritorio)
        {
            if (pEntity.Usuario_Tb == null)
            {
                BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = CriarObjetoNoMesmoContexto<BLL.Autenticacao.BLLUsuarioPersistencia>();
                Turba.DAO.Usuario_Tb usuarioTb = bllUsuario.GetById(pEntity.IdUsuario);
                usuarioTb.FlTipoUsuario = "V"; //V = Político
                bllUsuario.Gravar(usuarioTb);
            }

            if (pEntity.EntityState != System.Data.EntityState.Added)
            {
                BLLTelefonePolitico bllTelefone = CriarObjetoNoMesmoContexto<BLLTelefonePolitico>();
                foreach (TelefonePolitico_Tb tel in bllTelefone.AtualizarListaTelefones(pEntity.IdUsuarioPolitico, arrayTelefone))
                {
                    pEntity.TelefonePolitico_Tb.Add(tel);
                }

                BLLGabinetePolitico bllGabinete = CriarObjetoNoMesmoContexto<BLLGabinetePolitico>();
                foreach (GabinetePolitico_Tb gab in bllGabinete.AtualizaGabinetes(pEntity.IdUsuarioPolitico, arrayGabinete))
                {
                    pEntity.GabinetePolitico_Tb.Add(gab);
                }

                BLLEscritorioPolitico bllEscritorio = CriarObjetoNoMesmoContexto<BLLEscritorioPolitico>();
                foreach (EscritorioPolitico_Tb esc in bllEscritorio.AtualizaEscritorio(pEntity.IdUsuarioPolitico, arrayEscritorio))
                {
                    pEntity.EscritorioPolitico_Tb.Add(esc);
                }

            }
            else
            {
                foreach (TelefonePolitico_Tb tel in arrayTelefone.Select(p => new TelefonePolitico_Tb() { NrTelefone = p.NrTelefone }).ToList())
                {
                    pEntity.TelefonePolitico_Tb.Add(tel);
                }

                foreach (GabinetePolitico_Tb gab in arrayGabinete.Select(p => new GabinetePolitico_Tb() { DsEndereco = p.DsEndereco }).ToList())
                {
                    pEntity.GabinetePolitico_Tb.Add(gab);
                }

                foreach (EscritorioPolitico_Tb esc in arrayEscritorio.Select(p => new EscritorioPolitico_Tb() { DsEndereco = p.DsEndereco }).ToList())
                {
                    pEntity.EscritorioPolitico_Tb.Add(esc);
                }

            }

            Gravar(pEntity);
            return "";
        }

        public override void Gravar(UsuarioPolitico_Tb pEntity)
        {
            bool gerarURLAmigavel = false;
            if (pEntity.EntityState == System.Data.EntityState.Added || pEntity.EntityState == System.Data.EntityState.Detached)
                gerarURLAmigavel = true;

            else if (pEntity.EntityState == System.Data.EntityState.Modified)
                pEntity.DsUrlAmigavel = Turba.BLL.Utilitarios.Formatar.GerarUrlAmigavel(pEntity);

            base.Gravar(pEntity);

            if (gerarURLAmigavel)
            {
                pEntity.DsUrlAmigavel = Turba.BLL.Utilitarios.Formatar.GerarUrlAmigavel(pEntity);
                base.Gravar(pEntity);
            }

        }

        public int GetQuantitySolicitacoesApoio(int idPolitico)
        {
            var query = Context.Solicitacao_Tb.Where(p => p.IdUsuarioPolitico == idPolitico && p.FlApoioPolitico == true && p.DtApoioPolitico != null);
            return query.Count();
        }

        public IList<UsuarioPolitico> GetPorCidade(int idCidade)
        {
            return Context.UsuarioPolitico_Tb.Where(p => p.Prefeitura_Tb.IdCidade == idCidade).OrderBy(p => p.Usuario_Tb.DsNome).Select(p => new UsuarioPolitico() { DsNome = p.Usuario_Tb.DsNome, IdUsuarioPolitico = p.IdUsuarioPolitico, DsPathImagem = p.Usuario_Tb.DsPathImagem }).ToList();
        }

        public static string GetTipoPolitico(TipoPolitico tipo)
        {
            switch (tipo)
            {
                case TipoPolitico.DeputadoEstadual: return "E";
                case TipoPolitico.DeputadoFederal: return "F";
                case TipoPolitico.Prefeito: return "P";
                case TipoPolitico.Vereador: return "V";
                default: throw new Exception("Tipo de politico não reconhecido"); ;
            }
        }
    }
}

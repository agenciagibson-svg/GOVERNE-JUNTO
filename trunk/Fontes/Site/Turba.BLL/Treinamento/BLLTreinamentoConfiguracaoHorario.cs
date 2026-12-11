using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.EntityClient;
using System.Linq;
using System.Text;

namespace Turba.BLL.Treinamento
{
    public class BLLTreinamentoConfiguracaoHorario : AbstractBLLTurbaModel<Turba.DAO.TreinamentoConfiguracaoHorario_Tb>
    {
        public IList<Turba.DAO.Treinamento.Horario> GetHorarios(DateTime data, int? idSolicitante = null)
        {
            IDbConnection conn = (this.Context.Connection as EntityConnection).StoreConnection;
            conn.Open();
            string query = @"SELECT
	                           h.IdTreinamentoConfiguracaoHorario,
	                           h.DsHora,
	                           CONVERT(BIT, CASE WHEN t.IdTreinamento IS NULL THEN 1 ELSE 0 END) AS FlDisponivel,
                               t.IdUsuarioCriacao AS IdUsuario
                           FROM TreinamentoConfiguracaoHorario_Tb h
                           LEFT JOIN Treinamento_Tb t
	                           ON h.IdTreinamentoConfiguracaoHorario = t.IdTreinamentoConfiguracaoHorario
                               AND t.DtTreinamento = @DtTreinamento
                           WHERE h.FlAtivo = 1;";
            using (IDbCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = query;

                System.Data.SqlClient.SqlParameter dtTreinamentoParameter = new System.Data.SqlClient.SqlParameter("@DtTreinamento", SqlDbType.DateTime);
                dtTreinamentoParameter.Direction = ParameterDirection.Input;
                dtTreinamentoParameter.Value = data.Date;
                cmd.Parameters.Add(dtTreinamentoParameter);

                DbDataReader readerConcorrenteAtual = (DbDataReader)cmd.ExecuteReader();
                IList<Turba.DAO.Treinamento.Horario> lista = this.Context.Translate<DAO.Treinamento.Horario>(readerConcorrenteAtual).ToList();
                conn.Close();

                if (data.Date == DateTime.Now.Date)
                {
                    foreach (Turba.DAO.Treinamento.Horario horario in lista)
                    {
                        int horas = Convert.ToInt32(horario.DsHora.Substring(0, 2));
                        int minutos = Convert.ToInt32(horario.DsHora.Substring(3, 2));

                        int horaNow = DateTime.Now.Hour;
                        int minutoNow = DateTime.Now.Minute;

                        TimeSpan tsHorario = new TimeSpan(0, horas, minutos, 0, 0);
                        TimeSpan tsNow = new TimeSpan(0, horaNow, minutoNow, 0, 0);
                        if (tsHorario < tsNow)
                            horario.FlDisponivel = false;
                    }
                }
                if (idSolicitante != null)
                    if (lista.Where(p => p.IdUsuario != null && p.IdUsuario.Value == idSolicitante.Value).Count() > 0)
                        return lista.Select(p => new Turba.DAO.Treinamento.Horario()
                        {
                            DsHora = p.DsHora,
                            FlDisponivel = false,
                            IdTreinamentoConfiguracaoHorario = p.IdTreinamentoConfiguracaoHorario,
                            IdUsuario = p.IdUsuario
                        }).ToList();
                return lista;
            }
        }
    }
}

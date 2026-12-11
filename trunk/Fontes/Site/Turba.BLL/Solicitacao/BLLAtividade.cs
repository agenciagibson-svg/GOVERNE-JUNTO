using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;
using WdCalendar;

namespace Turba.BLL.Solicitacao
{

    public class BLLUsuarioAtividade : AbstractBLLTurbaModel<UsuarioAtividade_Tb>
    {
        public UsuarioAtividade_Tb GetByHash(string hash)
        {
            return this.Context.UsuarioAtividade_Tb.Where(p => p.DsHashAtualizacao == hash).FirstOrDefault();
        }

        /// <summary>
        /// Recupera a quantidade de atividades que o assessor ainda não aceitou nem recusou
        /// </summary>
        /// <param name="idUsuarioAssessor">Id do Usuário</param>
        /// <returns>Inteiro contendo a quantidade de atividades pendentes de resposta</returns>
        public int GetQuantityAtividadesPendenteResposta(int idUsuarioAssessor)
        {
            int flStatusAtividade = (int)Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade.Convidado;
            return this.Context.UsuarioAtividade_Tb.Where(p => p.IdUsuario == idUsuarioAssessor && p.FlStatusAtividade == flStatusAtividade).Count();
        }

        public IList<UsuarioAtividade_Tb> GetAtividadesPendenteResposta(int idUsuarioAssessor)
        {
            int flStatusAtividade = (int)Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade.Convidado;
            return this.Context.UsuarioAtividade_Tb.Where(p => p.IdUsuario == idUsuarioAssessor && p.FlStatusAtividade == flStatusAtividade).ToList();
        }

    }

    public class BLLAtividade : AbstractBLLTurbaModel<Solicitacao_Tb>
    {
        public IList<WdCalendar.Event> GetAtividadesPorData(DateTime startTime, DateTime endTime, int? idPolitico)
        {
            var query = this.Context.Solicitacao_Tb.Where(p => p.DataInicio >= startTime && p.DataInicio <= endTime);

            if (idPolitico != null)
                query = query.Where(p => p.IdUsuarioSolicitante == idPolitico.Value);

            return query.ToList().Select(p => new WdCalendar.Event()
            {
                Color = "10",
                Description = p.DsSolicitacao,
                EndTime = p.DataTermino.Value,
                Id = p.IdSolicitacao,
                IsAllDayEvent = 0,
                Location = p.DsLogradouro + " " + p.NrLogradouro,
                StartTime = p.DataInicio.Value,
                Subject = p.DsTituloSolicitacao
            }
            ).ToList();
        }
        public IList<WdCalendar.Event> RecuperaEventosPoliticoPorRange(DateTime startTime, DateTime endTime, int idPolitico)
        {
            return this.Context.Solicitacao_Tb.AsQueryable()
                .Where(p => p.FlTipoSolicitacao == 2 && p.DataInicio >= startTime && p.DataTermino <= endTime && p.IdUsuarioPolitico == idPolitico)
                .Select(p => new WdCalendar.Event()
                {
                    Color = "10",
                    Description = p.DsSolicitacao,
                    EndTime = p.DataTermino.Value,
                    Id = p.IdSolicitacao,
                    IsAllDayEvent = 0,
                    Location = p.DsLogradouro,
                    StartTime = p.DataInicio.Value,
                    Subject = p.DsTituloSolicitacao,
                    DsUrlAmigavel = p.DsUrlAmigavel
                })
                .Distinct()
                .ToList();
        }
        public IList<WdCalendar.Event> RecuperaEventosAssessorPorRange(DateTime startTime, DateTime endTime, int idUsuario)
        {
            return this.Context.UsuarioAtividade_Tb.AsQueryable()
                .Join(this.Context.Solicitacao_Tb, p => p.IdSolicitacao, p => p.IdSolicitacao, (tb1, tb2) => new { UsuarioAtividade_Tb = tb1, Solicitacao_Tb = tb2 })
                .Where(p => p.UsuarioAtividade_Tb.IdUsuario == idUsuario)
                .GroupBy(p => p.Solicitacao_Tb)
                .Select(p => new WdCalendar.Event()
                {
                    Color = "10",
                    Description = p.Key.DsSolicitacao,
                    EndTime = p.Key.DataTermino.Value,
                    Id = p.Key.IdSolicitacao,
                    IsAllDayEvent = 0,
                    Location = p.Key.DsLogradouro,
                    StartTime = p.Key.DataInicio.Value,
                    Subject = p.Key.DsTituloSolicitacao
                }).ToList();
        }
        public void RemoveAtividade(int idAtividade)
        {
            try
            {
                Turba.DAO.Solicitacao_Tb sol = GetById(idAtividade);
                Delete(sol);
            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                throw ex;
            }
        }
        public void AtualizarAtividade(int idAtividade, DateTime startTime, DateTime endTime)
        {
            try
            {
                Solicitacao_Tb sol = GetById(idAtividade);
                sol.DataInicio = startTime;
                sol.DataTermino = endTime;
                Gravar(sol);
            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                throw ex;
            }
        }
        public void AtualizarAtividade(int idAtividade, DateTime startTime, DateTime endTime, string Subject, string description, string location)
        {
            try
            {
                Solicitacao_Tb sol = GetById(idAtividade);
                sol.DataInicio = startTime;
                sol.DataTermino = endTime;
                sol.DsTituloSolicitacao = Subject;
                sol.DsSolicitacao = description;
                sol.DsLogradouro = location;
                sol.NrLogradouro = string.Empty;
                Gravar(sol);
            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                throw ex;
            }
        }
        public IList<UsuarioAtividade_Tb> GetAllUsuariosAtividade(int idAtividade)
        {
            return this.Context.UsuarioAtividade_Tb
                .Where(p => p.IdSolicitacao == idAtividade)
                .ToList();
        }
    }

    public class Calendario : WdCalendar.WdCalendar
    {
        
        private BLLAtividade bllAtividade;

        public Calendario()
        {
            this.bllAtividade = new BLLAtividade();
        }
        public override ReturnObject AddCalendar(DateTime startTime, DateTime endTime, string Subject, int isAllDayEvent)
        {
            throw new Exception("Utilize a BLL de Atividade para cadastros de atividades.");
        }
        public override ReturnObject AddDetailedCalendar(string subject, DateTime startTime, DateTime endTime, int isAllDayEvent, string description, string localization, string color, string tz)
        {
            throw new Exception("Utilize a BLL de Atividade para cadastros de atividades.");
        }
        public override Event GetCalendarByRange(int id)
        {
            try
            {
                Turba.DAO.Solicitacao_Tb sol = new Turba.BLL.Solicitacao.BLLSolicitacao().GetById(id);
                Event evento = new Event()
                {
                    Color = "10",
                    Description = sol.DsSolicitacao,
                    EndTime = sol.DataTermino.Value,
                    Id = id,
                    IsAllDayEvent = 0,
                    Location = sol.DsLogradouro + " " + sol.NrLogradouro,
                    StartTime = sol.DataInicio.Value,
                    Subject = sol.DsTituloSolicitacao,
                    DsUrlAmigavel = sol.DsUrlAmigavel
                };
                return evento;
            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                return null;
            }
        }
        public override EventReturnObject ListCalendarByRange(DateTime startTime, DateTime endTime)
        {
            EventReturnObject evtRetObj = new EventReturnObject();
            evtRetObj.events = bllAtividade.GetAtividadesPorData(startTime, endTime, null);
            evtRetObj.end = WdCalendar.Functions.Dotnet2JsTime(endTime);
            evtRetObj.start = WdCalendar.Functions.Dotnet2JsTime(startTime);
            evtRetObj.issort = true;
            return evtRetObj;
        }
        public override ReturnObject RemoverCalendar(int id)
        {
            ReturnObject returnObject = new ReturnObject();
            try
            {
                bllAtividade.RemoveAtividade(id);
                returnObject.IsSuccess = true;
                returnObject.Msg = "Succefully";
            }
            catch (Exception ex)
            {
                returnObject.IsSuccess = false;
                returnObject.Msg = ex.InnerException.Message;
            }
            return returnObject;
        }
        public override ReturnObject UpdateCalendar(int Id, DateTime startTime, DateTime endTime)
        {
            ReturnObject returnObject = new ReturnObject();
            try
            {
                bllAtividade.AtualizarAtividade(Id, startTime, endTime);
                returnObject.IsSuccess = true;
                returnObject.Msg = "Succefully";
            }
            catch (Exception ex)
            {
                returnObject.IsSuccess = false;
                returnObject.Msg = ex.InnerException.Message;
            }

            return returnObject;
        }
        public override ReturnObject UpdateDetailedCalendar(int Id, DateTime startTime, DateTime endTime, string Subject, int isAllDayEvent, string description, string location, string color, string tz)
        {
            ReturnObject returnObject = new ReturnObject();
            try
            {
                bllAtividade.AtualizarAtividade(Id, startTime, endTime, Subject, description, location);
                returnObject.IsSuccess = true;
                returnObject.Msg = "Succefully";
            }
            catch (Exception ex)
            {
                returnObject.IsSuccess = false;
                returnObject.Msg = ex.InnerException.Message;
            }

            return returnObject;
        }

        public EventReturnObject RecuperaEventosAssessores(DateTime data, WdCalendar.ListCalendarType tipo, int idPolitico)
        {
            DateTime startTime = DateTime.Now.Date;
            DateTime endTime = DateTime.Now.Date.AddDays(2).AddMilliseconds(-1);
            switch (tipo)
            {
                case ListCalendarType.day:
                    startTime = DateTime.Now.Date;
                    endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
                    break;
                case ListCalendarType.month:
                    startTime = Convert.ToDateTime("01/" + data.Date.ToString("MM/yyyy"));
                    endTime = startTime.AddMonths(1).AddSeconds(-1);
                    break;
                case ListCalendarType.week:
                    startTime = data.Date.AddDays(-(int)data.DayOfWeek);
                    endTime = startTime.AddDays(7).AddSeconds(-1);
                    break;
                default:
                    throw new Exception("Type not implemented");
            }
            return RecuperaEventosAssessoresPorRange(startTime, endTime, idPolitico);
        }
        public EventReturnObject RecuperaEventosAssessoresPorRange(DateTime startTime, DateTime endTime, int idPolitico)
        {
            EventReturnObject evt = new EventReturnObject();
            evt.events = bllAtividade.RecuperaEventosPoliticoPorRange(startTime, endTime, idPolitico);
            evt.end = WdCalendar.Functions.Dotnet2JsTime(endTime);
            evt.issort = true;
            evt.start = WdCalendar.Functions.Dotnet2JsTime(startTime);
            return evt;
        }

        public EventReturnObject RecuperaEventosAssessor(DateTime data, WdCalendar.ListCalendarType tipo, int idUsuario)
        {
            DateTime startTime = DateTime.Now.Date;
            DateTime endTime = DateTime.Now.Date.AddDays(2).AddMilliseconds(-1);
            switch (tipo)
            {
                case ListCalendarType.day:
                    startTime = DateTime.Now.Date;
                    endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
                    break;
                case ListCalendarType.month:
                    startTime = Convert.ToDateTime("01/" + data.Date.ToString("MM/yyyy"));
                    endTime = startTime.AddMonths(1).AddSeconds(-1);
                    break;
                case ListCalendarType.week:
                    startTime = data.Date.AddDays(-(int)data.DayOfWeek);
                    endTime = startTime.AddDays(7).AddSeconds(-1);
                    break;
                default:
                    throw new Exception("Type not implemented");
            }
            return RecuperaEventosAssessorRange(startTime, endTime, idUsuario);
        }
        public EventReturnObject RecuperaEventosAssessorRange(DateTime startTime, DateTime endTime, int idUsuario)
        {
            EventReturnObject evt = new EventReturnObject();
            try
            {
                evt.events = bllAtividade.RecuperaEventosAssessorPorRange(startTime, endTime, idUsuario);
                evt.end = WdCalendar.Functions.Dotnet2JsTime(endTime);
                evt.issort = true;
                evt.start = WdCalendar.Functions.Dotnet2JsTime(startTime);
            }
            catch (Exception ex)
            {
                evt.error = ex.InnerException.Message;
            }
            return evt;
        }
    }

}

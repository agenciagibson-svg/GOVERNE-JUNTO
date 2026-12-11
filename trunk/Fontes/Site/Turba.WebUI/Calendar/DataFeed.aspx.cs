using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Calendar_DataFeed : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["method"] != null)
        {
            Turba.BLL.Solicitacao.Calendario wdCalendar = new Turba.BLL.Solicitacao.Calendario();
            string method = Request.QueryString["method"].ToString();
            string response = string.Empty;
            WdCalendar.Event evento = wdCalendar.GetCalendarByRange(12);
            switch (method)
            {
                case "add":
                    response = wdCalendar.SerializeReturn(wdCalendar.AddCalendar(WdCalendar.Functions.Js2DotNetTime(Request["CalendarStartTime"]), WdCalendar.Functions.Js2DotNetTime(Request["CalendarEndTime"]), Request["CalendarTitle"], Convert.ToInt32(Request["IsAllDayEvent"])));
                    break;
                case "list":
                    if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico)
                    {
                        response = wdCalendar.SerializeReturn(wdCalendar.RecuperaEventosAssessores(
                            WdCalendar.Functions.Js2DotNetTime(Request["showdate"]),
                            (WdCalendar.ListCalendarType)Enum.Parse(typeof(WdCalendar.ListCalendarType), Request["viewtype"]),
                            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico.Value));
                    }
                    else
                    {
                        response = wdCalendar.SerializeReturn(
                            wdCalendar.RecuperaEventosAssessor(
                                WdCalendar.Functions.Js2DotNetTime(Request["showdate"]),
                                (WdCalendar.ListCalendarType)Enum.Parse(typeof(WdCalendar.ListCalendarType), Request["viewtype"]),
                                Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario
                            )
                        );
                    }
                    break;
                case "update":
                    response = wdCalendar.SerializeReturn(wdCalendar.UpdateCalendar(Convert.ToInt32(Request["calendarId"]), WdCalendar.Functions.Js2DotNetTime(Request["CalendarStartTime"]), WdCalendar.Functions.Js2DotNetTime(Request["CalendarEndTime"])));
                    break;
                case "remove":
                    response = wdCalendar.SerializeReturn(wdCalendar.RemoverCalendar(Convert.ToInt32(Request["calendarId"])));
                    break;
                case "adddetails":
                    string startTimeJs = Request["stpartdate"] + " " + Request["stparttime"];
                    string endTimeJs = Request["etpartdate"] + " " + Request["etparttime"];
                    if (Request["id"] != null)
                        response = wdCalendar.SerializeReturn(wdCalendar.UpdateDetailedCalendar(Convert.ToInt32(Request["id"]), WdCalendar.Functions.Js2DotNetTime(startTimeJs), WdCalendar.Functions.Js2DotNetTime(endTimeJs), Request["Subject"], Request["IsAllDayEvent"] != null ? 1 : 0, Request["Description"], Request["Location"], Request["colorvalue"], Request["timezone"]));
                    else
                        response = wdCalendar.SerializeReturn(wdCalendar.AddDetailedCalendar(Request["Subject"], WdCalendar.Functions.Js2DotNetTime(startTimeJs), WdCalendar.Functions.Js2DotNetTime(endTimeJs), Request["IsAllDayEvent"] != null ? 1 : 0, Request["Description"], Request["Location"], Request["colorvalue"], Request["timezone"]));
                    break;
            }

            Response.Write(response);
        }
    }
}
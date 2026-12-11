using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace WdCalendar
{

    public enum ListCalendarType
    {
        month,
        week,
        day
    }

    public class WdCalendar
    {
        private SqlConnection connection;
        private SqlCommand command;
        private string ConnectionString = "Server=.\\SQLEXPRESS;Database=jqcalendar;Trusted_Connection=True;";

        public WdCalendar()
        {
            this.connection = new SqlConnection(ConnectionString);
        }
        public virtual ReturnObject AddCalendar(DateTime startTime, DateTime endTime, string Subject, int isAllDayEvent)
        {
            string sql = @"INSERT INTO jqcalendar (subject, starttime, endtime, isalldayevent)
                           VALUES ('" + Subject + "', " + Functions.DotNet2SqlServerTime(startTime) + ", " + Functions.DotNet2SqlServerTime(endTime) + ", " + isAllDayEvent.ToString() + "); SELECT @@identity;";

            ReturnObject returnObject = new ReturnObject();
            try
            {
                connection.Open();
                command = new SqlCommand(sql, connection);
                int insertedId = Convert.ToInt32(command.ExecuteScalar());
                returnObject.IsSuccess = true;
                returnObject.Msg = "Success";
                returnObject.Data = insertedId;
            }
            catch (Exception ex)
            {
                returnObject.IsSuccess = false;
                returnObject.Msg = ex.Message;
                returnObject.Data = null;
            }
            finally
            {
                try
                {
                    connection.Close();
                }
                catch { }
            }
            return returnObject;
        }
        public virtual ReturnObject AddDetailedCalendar(string subject, DateTime startTime, DateTime endTime, int isAllDayEvent, string description, string localization, string color, string tz)
        {
            ReturnObject returnObject = new ReturnObject();
            string sql = @"INSERT INTO jqcalendar (subject, starttime, endtime, isalldayevent, description, location, color)
                          VALUES ('" + subject + "', " + Functions.DotNet2SqlServerTime(startTime) + ", " + Functions.DotNet2SqlServerTime(endTime) + ", " + isAllDayEvent.ToString() + ", '" + description + "', '" + localization + "', '" + color + "'); SELECT @@identity;";
            try
            {
                connection.Open();
                command = new SqlCommand(sql, connection);
                int insertedId = Convert.ToInt32(command.ExecuteScalar());
                returnObject.IsSuccess = true;
                returnObject.Msg = "Success";
                returnObject.Data = insertedId;
            }
            catch (Exception ex)
            {
                returnObject.IsSuccess = false;
                returnObject.Msg = ex.Message;
                returnObject.Data = null;
            }
            finally
            {
                try
                {
                    connection.Close();
                }
                catch { }
            }
            return returnObject;
        }
        public virtual ReturnObject UpdateCalendar(int Id, DateTime startTime, DateTime endTime)
        {
            ReturnObject returnObject = new ReturnObject();
            string sql = "UPDATE jqcalendar SET starttime = {0}, endtime = {1} WHERE id = {2};";
            try
            {
                connection.Open();
                command = new SqlCommand(string.Format(sql, Functions.DotNet2SqlServerTime(startTime), Functions.DotNet2SqlServerTime(endTime), Id), connection);
                command.ExecuteNonQuery();
                returnObject.IsSuccess = true;
                returnObject.Msg = "Succefully";
            }
            catch (Exception ex)
            {
                returnObject.IsSuccess = false;
                returnObject.Msg = ex.Message;
            }
            finally
            {
                try
                {
                    connection.Close();
                }
                catch { }
            }
            return returnObject;
        }
        public virtual ReturnObject UpdateDetailedCalendar(int Id, DateTime startTime, DateTime endTime, string Subject, int isAllDayEvent, string description, string location, string color, string tz)
        {
            string SQL = @"UPDATE jqcalendar SET
                           starttime = @startTime,
                           endtime = @endTime,
                           subject = @subject,
                           isalldayevent = @isAllDayEvent,
                           description = @description,
                           location = @location,
                           color = @color
                           WHERE id = @id;";
            command = new SqlCommand(SQL, connection);
            SqlParameter paramStartTime = new SqlParameter("@startTime", SqlDbType.DateTime) { Value = startTime };
            command.Parameters.Add(paramStartTime);

            SqlParameter paramEndTime = new SqlParameter("@endTime", SqlDbType.DateTime) { Value = endTime };
            command.Parameters.Add(paramEndTime);

            SqlParameter paramSubject = new SqlParameter("@subject", SqlDbType.VarChar) { Value = Subject };
            command.Parameters.Add(paramSubject);

            SqlParameter paramIsAllDayEvent = new SqlParameter("@isAllDayEvent", SqlDbType.Int) { Value = isAllDayEvent };
            command.Parameters.Add(paramIsAllDayEvent);

            SqlParameter paramDescription = new SqlParameter("@description", SqlDbType.VarChar) { Value = description };
            command.Parameters.Add(paramDescription);

            SqlParameter paramLocation = new SqlParameter("@location", SqlDbType.VarChar) { Value = location };
            command.Parameters.Add(paramLocation);

            SqlParameter paramColor = new SqlParameter("@color", SqlDbType.VarChar) { Value = color };
            command.Parameters.Add(paramColor);

            SqlParameter paramId = new SqlParameter("@id", SqlDbType.Int) { Value = Id };
            command.Parameters.Add(paramId);

            ReturnObject returnObject = new ReturnObject();

            try
            {
                connection.Open();
                command.ExecuteNonQuery();
                returnObject.IsSuccess = true;
                returnObject.Msg = "Succefully";
            }
            catch (Exception ex)
            {
                returnObject.Msg = ex.Message;
                returnObject.IsSuccess = false;
            }
            finally
            {
                try
                {
                    connection.Close();
                }
                catch { }
            }

            return returnObject;
        }
        public virtual ReturnObject RemoverCalendar(int id)
        {
            string SQL = "DELETE FROM jqcalendar WHERE id = @id;";
            SqlParameter paramId = new SqlParameter("@id", SqlDbType.Int) { Value = id };
            command = new SqlCommand(SQL, connection);
            command.Parameters.Add(paramId);
            ReturnObject returnObject = new ReturnObject();
            try
            {
                connection.Open();
                command.ExecuteNonQuery();
                returnObject.IsSuccess = true;
                returnObject.Msg = "Succefully";
            }
            catch (Exception ex)
            {
                returnObject.IsSuccess = false;
                returnObject.Msg = ex.Message;
            }
            finally
            {
                try
                {
                    connection.Close();
                }
                catch { }
            }
            return returnObject;
        }
        public virtual Event GetCalendarByRange(int id)
        {
            string SQL = "SELECT * FROM jqcalendar WHERE id = @id;";
            command = new SqlCommand(SQL, connection);
            command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int) { Value = id });
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataSet ds = new DataSet();
            try
            {
                connection.Open();
                adapter.Fill(ds, "Events");
                if (ds.Tables["Events"].Rows.Count == 0)
                    return null;
                Event evt = new Event()
                {
                    Color = (string)(ds.Tables["Events"].Rows[0]["Color"] != DBNull.Value ? ds.Tables["Events"].Rows[0]["Color"] : string.Empty),
                    Description = (string)(ds.Tables["Events"].Rows[0]["Description"] != DBNull.Value ? ds.Tables["Events"].Rows[0]["Description"] : string.Empty),
                    EndTime = (DateTime)ds.Tables["Events"].Rows[0]["EndTime"],
                    Id = (int)ds.Tables["Events"].Rows[0]["Id"],
                    IsAllDayEvent = (int)ds.Tables["Events"].Rows[0]["IsAllDayEvent"],
                    Location = (string)(ds.Tables["Events"].Rows[0]["Location"] != DBNull.Value ? ds.Tables["Events"].Rows[0]["Location"] : string.Empty),
                    StartTime = (DateTime)ds.Tables["Events"].Rows[0]["StartTime"],
                    Subject = (string)(ds.Tables["Events"].Rows[0]["Subject"] != DBNull.Value ? ds.Tables["Events"].Rows[0]["Subject"] : string.Empty),
                };
                return evt;
            }
            catch
            {
                return null;
            }
            finally
            {
                try
                {
                    connection.Close();
                }
                catch { }
            }
        }
        public virtual EventReturnObject ListCalendarByRange(DateTime startTime, DateTime endTime)
        {
            string sql = @"SELECT * FROM jqcalendar WHERE startTime BETWEEN " + Functions.DotNet2SqlServerTime(startTime) + " AND " + Functions.DotNet2SqlServerTime(endTime) + ";";
            DataSet ds = new DataSet();
            EventReturnObject ero = new EventReturnObject();
            try
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                adapter.Fill(ds, "Events");
            }
            catch (Exception ex)
            {
                ero.error = ex.Message;
            }
            finally
            {
                try
                {
                    connection.Close();
                }
                catch { }
            }

            for (int i = 0; i < ds.Tables["Events"].Rows.Count; i++)
            {
                Event evento = new Event();
                evento.Id = (int)ds.Tables["Events"].Rows[i]["Id"];
                evento.Subject = (string)(ds.Tables["Events"].Rows[i]["Id"] == DBNull.Value ? null : ds.Tables["Events"].Rows[i]["Subject"]);
                evento.Color = (string)(ds.Tables["Events"].Rows[i]["Color"] == DBNull.Value ? null : ds.Tables["Events"].Rows[i]["Color"]);
                evento.Description = (string)(ds.Tables["Events"].Rows[i]["Description"] == DBNull.Value ? null : ds.Tables["Events"].Rows[i]["Description"]);
                evento.EndTime = (DateTime)ds.Tables["Events"].Rows[i]["EndTime"];
                evento.StartTime = (DateTime)ds.Tables["Events"].Rows[i]["StartTime"];
                evento.IsAllDayEvent = (int)ds.Tables["Events"].Rows[i]["IsAllDayEvent"];
                evento.Location = (string)(ds.Tables["Events"].Rows[i]["Location"] == DBNull.Value ? null : ds.Tables["Events"].Rows[i]["Location"]);
                ero.events.Add(evento);
            }
            ero.start = Functions.Dotnet2JsTime(startTime);
            ero.end = Functions.Dotnet2JsTime(endTime);
            return ero;
        }
        public virtual EventReturnObject ListCalendar(DateTime day, ListCalendarType type)
        {
            DateTime startTime = DateTime.Now.Date;
            DateTime endTime = DateTime.Now.Date.AddDays(2).AddMilliseconds(-1);
            switch (type)
            {
                case ListCalendarType.day:
                    startTime = DateTime.Now.Date;
                    endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
                    break;
                case ListCalendarType.month:
                    startTime = Convert.ToDateTime("01/" + day.Date.ToString("MM/yyyy"));
                    endTime = startTime.AddMonths(1).AddSeconds(-1);
                    break;
                case ListCalendarType.week:
                    startTime = day.Date.AddDays(-(int)day.DayOfWeek);
                    endTime = startTime.AddDays(7).AddSeconds(-1);
                    break;
                default:
                    throw new Exception("Type not implemented");
            }
            return ListCalendarByRange(startTime, endTime);
        }
        public virtual string EventReturnObjectSerialized(EventReturnObject obj)
        {
            List<string> eventsJSTextArray = new List<string>();

            foreach (Event evento in obj.events)
            {
                eventsJSTextArray.Add(evento.ToArrayObject());
            }

            return "{\"events\":[" + string.Join(", ", eventsJSTextArray.ToArray()) + "], \"issort\":" + obj.issort.ToString().ToLower() + ", \"start\":\"" + obj.start + "\", \"end\":\"" + obj.end + "\", \"error\":" + (obj.error == null ? "null" : obj.error) + "}";
        }
        public virtual string SerializeReturn(ReturnObject objeto)
        {
            return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(objeto);
        }
        public virtual string SerializeReturn(EventReturnObject objeto)
        {
            return EventReturnObjectSerialized(objeto);
        }
    }

    public class EventReturnObject
    {
        public IList<Event> events = (IList<Event>)new List<Event>();
        public bool issort = true;
        public string start;
        public string end;
        public string error;
    }

    public class ReturnObject
    {
        public bool IsSuccess { get; set; }
        public string Msg { get; set; }
        public object Data { get; set; }
    }

}

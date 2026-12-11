using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WdCalendar
{
    public class Event
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int IsAllDayEvent { get; set; }
        public string Color { get; set; }
        public string RecurringRule { get; set; }
        public string DsUrlAmigavel { get; set; }
        public string ToArrayObject()
        {
            return "[" + Id.ToString() + ", \"" + Subject + "\", \"" + Functions.Dotnet2JsTime(StartTime) + "\", \"" + Functions.Dotnet2JsTime(EndTime) + "\", " + IsAllDayEvent.ToString() + ", 0, 0, " + (string.IsNullOrWhiteSpace(Color) ? "0" : Color.ToString()) + ", 1, \"" + Location + "\", \"\"]";
        }
    }
}

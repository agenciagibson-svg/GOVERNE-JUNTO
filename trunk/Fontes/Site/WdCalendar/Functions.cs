using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace WdCalendar
{
    public class Functions
    {
        public static DateTime Js2DotNetTime(string jsDate)
        {
            Regex r = new Regex("(\\d+)/(\\d+)/(\\d+)\\s+(\\d+):(\\d+)");
            Regex r2 = new Regex("(\\d+)/(\\d+)/(\\d+)");
            if (r.IsMatch(jsDate))
            {
                //$ret = mktime($matches[4], $matches[5], 0, $matches[1], $matches[2], $matches[3]);
                //$ret = mktime(hour, minute, second, month, day, year);
                MatchCollection matches = r.Matches(jsDate);
                Match match = matches[0];

                int dia, mes, ano, hora, minuto, segundo;
                dia = Convert.ToInt32(match.Groups[2].Value);
                mes = Convert.ToInt32(match.Groups[1].Value);
                ano = Convert.ToInt32(match.Groups[3].Value);
                hora = Convert.ToInt32(match.Groups[4].Value);
                minuto = Convert.ToInt32(match.Groups[5].Value);
                segundo = 0;
                return new DateTime(ano, mes, dia, hora, minuto, segundo, 0);
            }
            else if (r2.IsMatch(jsDate))
            {
                //$ret = mktime(0, 0, 0, $matches[1], $matches[2], $matches[3]);
                //$ret = mktime(hour, minute, second, month, day, year);
                MatchCollection mc = r2.Matches(jsDate);
                Match m = mc[0];
                int dia, mes, ano;
                dia = Convert.ToInt32(m.Groups[2].Value);
                mes = Convert.ToInt32(m.Groups[1].Value);
                ano = Convert.ToInt32(m.Groups[3].Value);
                return new DateTime(ano, mes, dia);
            }
            throw new Exception("Formato de data não reconhecido.");
        }
        public static string Dotnet2JsTime(DateTime dateTime)
        {
            return dateTime.ToString("MM/dd/yyyy HH:mm").Replace("/", "\\/");
        }
        public static string DotNet2SqlServerTime(DateTime dateTime)
        {
            return "convert(datetime, '" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "', 102)";
        }
        public static DateTime SqlServer2DotNetTime(DateTime dateTime)
        {
            return dateTime;
        }
    }
}

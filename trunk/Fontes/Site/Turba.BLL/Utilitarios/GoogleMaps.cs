using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Utilitarios
{
    public class GoogleMaps
    {
        public static string ReverseGeocode(string latitude, string longitude)
        {
            string urlGeocode = string.Format("http://maps.googleapis.com/maps/api/geocode/json?latlng={0},{1}&sensor=false", latitude, longitude);
            try
            {
                System.Net.WebRequest webRequest = System.Net.WebRequest.Create(urlGeocode);
                System.IO.Stream streamRequest = webRequest.GetResponse().GetResponseStream();
                System.IO.StreamReader requestStreamReader = new System.IO.StreamReader(streamRequest);
                string response = requestStreamReader.ReadToEnd();
                return response;
            }
            catch (Exception ex)
            {
                LogException.GravaLogException(ex);
                return "";
            }
        }
    }
}

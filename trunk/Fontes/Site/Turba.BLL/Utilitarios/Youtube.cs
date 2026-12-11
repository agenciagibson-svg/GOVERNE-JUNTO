using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;

namespace Turba.BLL.Utilitarios
{
    public class Youtube
    {
        const string lineTerm = "\r\n";
        const string boundaryheader = "--trailsinthesand98238973287";
        const string boundary = "--" + boundaryheader;
        private string access_code = null;
        private string refresh_token = null;
        private string access_token = null;
        private DateTime? data_ultimo_acesso = null;

        private int timeOut = 0;

        private static Youtube youtubeSingleton = null;

        static Youtube()
        {
            youtubeSingleton = new Youtube();
            youtubeSingleton.timeOut = 1000 * 60 * 1000;
        }

        private Youtube()
        {
            YoutubePersistencia youtubePersistencia = new YoutubePersistencia();
            Turba.DAO.ConfigYoutube_Tb config = youtubePersistencia.GetFirst();
            if (config != null)
            {
                this.access_code = config.DsAccessCode;
                this.refresh_token = config.DsRefreshToken;
                this.access_token = config.DsRefreshToken;
                this.data_ultimo_acesso = config.DtUltimoAcesso;
            }
        }

        public static int TimeOut
        {
            get { return youtubeSingleton.timeOut; }
            set { youtubeSingleton.timeOut = value; }
        }

        public static void SetAccessCode(string access_code)
        {
            lock (youtubeSingleton)
            {
                youtubeSingleton.access_code = access_code;
                youtubeSingleton.Gravar();
                GetRefreshToken();
            }
        }

        private static string GetHeader(string title, string description, YoutubeCategory category, string keywords)
        {
            StringBuilder xml = new StringBuilder();
            xml.Append(boundary + lineTerm + "Content-Type: application/atom+xml; charset=UTF-8" + lineTerm + lineTerm);
            xml.Append("<?xml version=\"1.0\"?><entry xmlns=\"http://www.w3.org/2005/Atom\" ");
            xml.Append("xmlns:media=\"http://search.yahoo.com/mrss/\" xmlns:yt=\"http://gdata.youtube.com/schemas/2007\">");
            xml.AppendFormat("<media:group><media:title type=\"plain\">{0}</media:title>", title);
            xml.AppendFormat("<media:description type=\"plain\">{0}</media:description>", description);
            xml.AppendFormat("<media:category scheme=\"http://gdata.youtube.com/schemas/2007/categories.cat\">{0}</media:category>", category);
            xml.AppendFormat("<media:keywords>{0}</media:keywords>", keywords);
            xml.AppendFormat("<media:private>true</media:private>");
            xml.Append("</media:group></entry>" + lineTerm);
            xml.Append(boundary + lineTerm + "Content-Type: video/*" + lineTerm + "Content-Transfer-Encoding: binary" + lineTerm + lineTerm);
            return xml.ToString();
        }

        public static string UploadVideo(string title, string description, List<string> keyWords, Stream videoFile, string fileName)
        {
            System.Net.ServicePointManager.Expect100Continue = false;
            YoutubeCategory category = BLL.Constantes.AppSettings.YoutubeCategory;
            string channel = BLL.Constantes.AppSettings.YoutubeChannel;
            string clientCode = BLL.Constantes.AppSettings.GoogleClientID;
            string devCode = BLL.Constantes.AppSettings.YoutubeDeveloperKey;

            string codigo = null;
            string accessToken = null;
            string error = null;

            if (title.Length > 100)
                title = title.Substring(0, 100);
            if (description.Length > 500)
                description = description.Substring(0, 500);

            string keyWordsMontadas = "";

            for (int i = keyWords.Count-1; i>=0; i--)
            {
                if(keyWords[i] != null && (keyWords[i].Length > 30 || (keyWords[i].Length > 28 && keyWords[i].IndexOf(" ") >= 0)))
                {
                    string[] splitKeyWords = keyWords[i].Split(' ');
                    keyWords.RemoveAt(i);
                    for (int j = 0; j < splitKeyWords.Length; j++)
                    {
                        if (splitKeyWords[j].Length > 28)
                            keyWords.Add(splitKeyWords[j].Substring(0, 28));
                        else if (!string.IsNullOrEmpty(splitKeyWords[j]) && splitKeyWords[j].Trim().Length > 2)
                            keyWords.Add(splitKeyWords[j]);
                    }
                }
            }

            for (int i = 0; i < keyWords.Count; i++)
            {
                if (keyWords[i] != null && keyWords[i].Trim().Length > 2)
                {
                    if ((keyWordsMontadas + keyWords[i]).Length < 500 - 2)
                    {
                        if (keyWordsMontadas.Length > 0)
                            keyWordsMontadas += ", ";
                        keyWordsMontadas += keyWords[i];
                    }
                    else
                        break;
                }
            }

            if (keyWordsMontadas.EndsWith(", "))
                keyWordsMontadas = keyWordsMontadas.Substring(0, keyWordsMontadas.Length - 2);

            accessToken = GetAccessToken(true);

            // Build byte arrays for the header file and footer
            byte[] header = Encoding.UTF8.GetBytes(GetHeader(title, description, category, keyWordsMontadas));
            byte[] footer = Encoding.UTF8.GetBytes(lineTerm + boundary + "--");

            // Using a HttpWebRequest here because it allows us to control the timeout
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create("http://uploads.gdata.youtube.com/feeds/api/users/default/uploads");
            req.Method = "POST";
            req.ContentType = string.Format("multipart/related; boundary=\"{0}\"", boundaryheader);
            req.ContentLength = header.Length + videoFile.Length + footer.Length;
            req.Timeout = TimeOut;
            req.Headers.Add("Authorization", "Bearer " + accessToken);
            req.Headers.Add("GData-Version", "2"); // supposed to be optional
            req.Headers.Add("X-GData-Key", "key=" + devCode);
            req.Headers.Add("Slug", Path.GetFileName(fileName));

            using (Stream postStream = req.GetRequestStream())
            {
                // Send the data to the server
                postStream.WriteTimeout = TimeOut;
                postStream.Write(header, 0, header.Length);
                int totalLidos = 0;
                byte[] b = new byte[1024];
                do
                {
                    totalLidos = videoFile.Read(b, 0, b.Length);
                    postStream.Write(b, 0, totalLidos);
                } while (totalLidos != 0);

                postStream.Write(footer, 0, footer.Length);
                postStream.Close();

                try
                {
                    // Get the response back from the server
                    WebResponse webResponse = req.GetResponse();
                    using (Stream responseStream = webResponse.GetResponseStream())
                    {
                        using (StreamReader reader = new StreamReader(responseStream))
                        {
                            // Should check the response here
                            reader.Close();
                            codigo = webResponse.ResponseUri.AbsolutePath.Substring(webResponse.ResponseUri.AbsolutePath.LastIndexOf("/") + 1);
                        }
                        responseStream.Close();
                    }
                    webResponse.Close();
                }
                catch (WebException ex)
                {
                    // Got a bad response
                    using (StreamReader sr = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        error = sr.ReadToEnd();
                    }
                    throw new Exception(error, ex);
                }
            }

            return codigo;
        }

        private static string GetAccessToken(bool force)
        {
            string refreshToken = GetRefreshToken();
            if (force || string.IsNullOrWhiteSpace(youtubeSingleton.access_token) || (youtubeSingleton.data_ultimo_acesso == null || (DateTime.Now.AddHours(-1) >= youtubeSingleton.data_ultimo_acesso.Value)))
            {
                lock (youtubeSingleton)
                {
                    Dictionary<string, string> dict = new Dictionary<string, string>();
                    dict.Add("refresh_token", refreshToken);
                    dict.Add("client_id", Constantes.AppSettings.GoogleClientID);
                    dict.Add("client_secret", Constantes.AppSettings.GoogleClientSecret);
                    dict.Add("grant_type", "refresh_token");
                    GoogleAccountAccessToken gaAccessToken = ExecutaURL<GoogleAccountAccessToken>("https://accounts.google.com/o/oauth2/token", "POST", dict);
                    youtubeSingleton.access_token = gaAccessToken.access_token;
                    youtubeSingleton.data_ultimo_acesso = DateTime.Now;
                    youtubeSingleton.Gravar();
                }
            }
            return youtubeSingleton.access_token;
        }

        private static string GetRefreshToken()
        {
            string accessCode = GetAccessCode(false);
            if (string.IsNullOrWhiteSpace(youtubeSingleton.refresh_token) || youtubeSingleton.data_ultimo_acesso == null)
            {
                lock (youtubeSingleton)
                {
                    Dictionary<string, string> dict = new Dictionary<string, string>();
                    dict.Add("code", accessCode);
                    dict.Add("client_id", Constantes.AppSettings.GoogleClientID);
                    dict.Add("client_secret", Constantes.AppSettings.GoogleClientSecret);
                    dict.Add("redirect_uri", Constantes.AppSettings.URLAcessoSite + Constantes.Pagina.ACCOUNT_CALLBACK_YOUTUBE);
                    dict.Add("grant_type", "authorization_code");

                    try
                    {
                        GoogleAccountAccessToken gaAccessToken = ExecutaURL<GoogleAccountAccessToken>("https://accounts.google.com/o/oauth2/token", "POST", dict);
                        youtubeSingleton.refresh_token = gaAccessToken.refresh_token;
                        youtubeSingleton.access_token = gaAccessToken.access_token;
                        youtubeSingleton.data_ultimo_acesso = DateTime.Now;
                        youtubeSingleton.Gravar();
                    }
                    catch (System.Net.WebException ex)
                    {
                        if (ex.Message == "The remote server returned an error: (400) Bad Request.")
                            GetAccessCode(true);
                        throw;
                    }
                }
            }
            return youtubeSingleton.refresh_token;
        }

        private static string GetAccessCode(bool force)
        {
            if (string.IsNullOrWhiteSpace(youtubeSingleton.access_code) || force)
            {
                lock (youtubeSingleton)
                {
                    youtubeSingleton.access_code = null;
                    youtubeSingleton.refresh_token = null;
                    youtubeSingleton.access_token = null;
                    youtubeSingleton.data_ultimo_acesso = null;
                    youtubeSingleton.Gravar();

                    string link = "https://accounts.google.com/o/oauth2/auth?scope=https://www.googleapis.com/auth/youtube&redirect_uri=" + Constantes.AppSettings.URLAcessoSite + Constantes.Pagina.ACCOUNT_CALLBACK_YOUTUBE + "&response_type=code&client_id=" + Constantes.AppSettings.GoogleClientID + "&access_type=offline&approval_prompt=force";
                    string texto = "Para que o sistema de upload de vídeos diretamente para o Youtube ser executado é necessário que seja acessado o link <a href=\"" + link + "\">" + link + "</a>.<br><br>Grato,<br>Att,<br>Suporte OSUberlandia.";
                    Utilitarios.Email email = new Utilitarios.Email();
                    email.Subject = "Autorização para upload de vídeos no Youtube";
                    email.To.Add(Constantes.AppSettings.GoogleEmail);
                    email.Body = texto;
                    email.EnviaEmail();

                    throw new Exception("Ocorreu um erro ao efetuar o upload do vídeo. Por favor, entre em contato com o suporte.");
                }
            }
            return youtubeSingleton.access_code;
        }

        private static T ExecutaURL<T>(string url, string metodo, Dictionary<string, string> parametros)
        {
            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            string retorno = ExecutaURL(url, metodo, parametros);
            T objRetorno = (T)serializer.Deserialize<T>(retorno);
            return objRetorno;
        }

        private static string ExecutaURL(string url, string metodo, Dictionary<string, string> parametros)
        {
            System.IO.Stream stream = ExecutaURLStream(url, metodo, parametros);
            string webRetorno = new System.IO.StreamReader(stream).ReadToEnd();
            stream.Close();
            return webRetorno;
        }

        private static System.IO.Stream ExecutaURLStream(string url, string metodo, Dictionary<string, string> parametros)
        {
            int qtdTentativas = 3;
            bool sucesso = false;

            while (!sucesso && qtdTentativas > 0)
            {
                try
                {
                    System.Net.HttpWebRequest webReq = null;

                    if (metodo.ToUpper() == "GET")
                    {
                        if (parametros.Count > 0)
                            url += "?" + string.Join("&", parametros.Select(p => p.Key + "=" + Uri.EscapeDataString(p.Value)).ToArray());
                        webReq = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);
                    }
                    else if (metodo.ToUpper() == "POST")
                    {
                        webReq = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);
                        webReq.Method = "POST";
                        webReq.Host = new Uri(url).Host;
                        webReq.ContentType = "application/x-www-form-urlencoded";
                        System.IO.Stream streamPost = webReq.GetRequestStream();
                        string join = string.Join("&", parametros.Select(p => p.Key + "=" + p.Value).ToArray());
                        byte[] b = System.Text.Encoding.ASCII.GetBytes(join);
                        streamPost.Write(b, 0, b.Length);
                        streamPost.Close();
                    }
                    ServicePointManager.ServerCertificateValidationCallback += EmailSSLPolicy;
                    System.Net.HttpWebResponse webResp = (System.Net.HttpWebResponse)webReq.GetResponse();
                    ServicePointManager.ServerCertificateValidationCallback -= EmailSSLPolicy;
                    if (!webReq.HaveResponse)
                        throw new Exception("Falha de comunicação: nenhum retorno foi dado pela URL \"" + url + "\".");
                    sucesso = true;
                    return webResp.GetResponseStream();
                }
                catch (System.Net.WebException ex)
                {
                    if (ex.Message == "The remote server returned an error: (500) Internal Server Error.")
                        System.Threading.Thread.Sleep(1000); // Aguarda 1 segundo e tenta novamente (por até 3X)
                    else
                        throw;
                }
            }
            throw new Exception("Não foi possível buscar os dados.");
        }

        private static bool EmailSSLPolicy(object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            if (certificate.Subject.Contains(".google.com"))
                return true;
            else
                return false;
        }

        private void Gravar()
        {
            YoutubePersistencia youtubePersistencia = new YoutubePersistencia();
            Turba.DAO.ConfigYoutube_Tb config = youtubePersistencia.GetFirst();
            if (config == null)
                config = new DAO.ConfigYoutube_Tb();

            config.DsAccessCode = this.access_code;
            config.DsRefreshToken = this.refresh_token;
            config.DsAccessToken = this.access_token;
            config.DtUltimoAcesso = this.data_ultimo_acesso;

            youtubePersistencia.Gravar(config);
        }

        private class YoutubePersistencia : AbstractBLLTurbaModel<Turba.DAO.ConfigYoutube_Tb>
        {
            public Turba.DAO.ConfigYoutube_Tb GetFirst()
            {
                return this.Context.ConfigYoutube_Tb.FirstOrDefault();
            }
        }

        private class GoogleAccountAccessToken
        {
            public string access_token = null;
            public string token_type = null;
            public int expires_in = 0;
            public string refresh_token = null;
        }

        public enum YoutubeCategory
        {
            Film,
            Autos,
            Music,
            Animals,
            Sports,
            Travel,
            Shortmov,
            Videoblog,
            Games,
            Comedy,
            People,
            News,
            Entertainment,
            Education,
            Howto,
            Nonprofit,
            Tech
        }
    }
}

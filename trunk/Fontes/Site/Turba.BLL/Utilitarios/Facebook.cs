using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Web;
using System.Net;
using System.Text.RegularExpressions;
using Facebook;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;

namespace Turba.BLL.Utilitarios
{

    public class BLLConfigFacebook : AbstractBLLTurbaModel<Turba.DAO.ConfigFacebook_Tb>
    {
        public Turba.DAO.ConfigFacebook_Tb GetConfigAtual(bool forceUpdate)
        {
            Turba.DAO.ConfigFacebook_Tb configFace = GetById(1);
            if (configFace.DtValidade < DateTime.Now) //Verifica quanto tempo falta
            {
                /*string fbCode = Facebook.GetCodeStateFacebook();
                Dictionary<string, string> accessTokenData = Facebook.GetAccessToken(fbCode);
                configFace.DtValidade = DateTime.Now.AddSeconds(Convert.ToInt32(accessTokenData["expires"]) - 360);
                configFace.DsAccessToken = accessTokenData["access_token"];
                configFace.DsCodeLogin = fbCode;
                Gravar(configFace);
                */
            }
            return configFace;
        }
    }

    public class Facebook
    {

        private string Access_Token { get; set; }
        private bool Debug_Active { get; set; }
        private FacebookClient fb = null;

        public Facebook()
        {
            Debug_Active = false;
            this.Access_Token = GetConfigAtual(false).DsAccessToken;
            this.fb = new FacebookClient(this.Access_Token);
        }

        public Facebook(string access_token)
        {
            this.Access_Token = access_token;
        }

        public Facebook SetDebug(bool flDebug)
        {
            this.Debug_Active = flDebug;
            this.fb = new FacebookClient(this.Access_Token);
            return this;
        }

        internal void Dump(string path, string msg)
        {
            if (Debug_Active)
            {
                if (string.IsNullOrEmpty(path))
                    path = System.Web.HttpContext.Current.Server.MapPath("~/FaceDump");
                string name = DateTime.Now.ToString("yyyyMMdd'-'") + Guid.NewGuid().ToString("N") + ".html";
                path += "/" + name;
                FileInfo pathInfo = new FileInfo(path);
                if (!pathInfo.Directory.Exists)
                    pathInfo.Directory.Create();
                StreamWriter sw = new StreamWriter(path);
                sw.Write(msg);
                sw.Close();
            }
        }

        public Turba.DAO.Facebook.Me.Accounts GetAccountsList()
        {
            Turba.DAO.Facebook.Me.Accounts accounts = fb.Get<Turba.DAO.Facebook.Me.Accounts>("me/accounts");
            return accounts;
        }

        public string ExecApi(string api, string metodo, List<Tuple<string, string>> parametros)
        {
            System.Net.HttpWebRequest webReq = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create("https://graph.facebook.com/" + api + "?access_token=" + Access_Token);
            webReq.Method = metodo == "POST" ? "POST" : "GET";

            if (parametros != null && parametros.Count > 0)
            {
                string strParam = string.Empty;
                foreach (Tuple<string, string> parametro in parametros)
                {
                    strParam += HttpUtility.UrlEncode(parametro.Item1) + "=" + HttpUtility.UrlEncode(parametro.Item2) + "&";
                }
                if (strParam.EndsWith("&"))
                    strParam = strParam.Substring(0, strParam.Length - 1);
                byte[] strParamSerialized = System.Text.Encoding.ASCII.GetBytes(strParam);
                webReq.ContentType = "application/x-www-form-urlencoded";
                webReq.ContentLength = strParamSerialized.Length;
                Stream dataStream = webReq.GetRequestStream();
                dataStream.Write(strParamSerialized, 0, strParamSerialized.Length);
                dataStream.Close();
            }
            try
            {
                System.Net.HttpWebResponse webResp = (System.Net.HttpWebResponse)webReq.GetResponse();
                if (webReq.HaveResponse && webResp.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    System.IO.Stream stream = webResp.GetResponseStream();
                    string webRetorno = new System.IO.StreamReader(stream).ReadToEnd();
                    stream.Close();
                    Dump(null, webRetorno);
                    return System.Web.HttpUtility.UrlDecode(webRetorno);
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                return ex.Message + (ex.InnerException != null ? " " + ex.InnerException.Message : "");
            }
        }

        public string PublicarMural(string userNamespace, string mensagem, string link = "")
        {
            /*
            List<Tuple<string, string>> parametros = new List<Tuple<string, string>>();
            parametros.Add(new Tuple<string, string>("message", mensagem));
            if (!string.IsNullOrEmpty(link))
                parametros.Add(new Tuple<string, string>("link", link));
            string retornoPublicacao = ExecApi(string.Format("{0}/feed", userNamespace), "POST", parametros);
            Dump(null, retornoPublicacao);
            */
            dynamic parameters = new ExpandoObject();
            parameters.message = mensagem;

            if (!string.IsNullOrWhiteSpace(link))
                parameters.link = link;
            string postWhere = string.Format("{0}/feed", userNamespace);
            try
            {
                dynamic ret = fb.Post(postWhere, parameters);
                return ret.id;
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("url") && ex.Message.Contains("invalid"))
                    return "";
                else
                    throw ex;
            }
        }

        public string PublicarSolicitacaoMural(Turba.DAO.Solicitacao_Tb solicitacao, string pageNamespace, string mensagem)
        {
            Turba.DAO.Facebook.Me.Data pageData = this.GetAccountPage(GetAccountsList(), pageNamespace);
            if (pageData == null)
                throw new Exception("Você não é administrador da página " + pageNamespace);

            string link = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.DsUrlAmigavel;

            string imagemPost = string.Empty;

            try
            {
                imagemPost = Turba.BLL.Constantes.AppSettings.URLAcessoSite +
                    Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao.Substring(0, 2) +
                    solicitacao.SolicitacaoInteracao_Tb.FirstOrDefault().SolicitacaoAnexo_Tb.FirstOrDefault().DsPath;
            }
            catch
            {
                imagemPost = Turba.BLL.Constantes.AppSettings.URLAcessoSite + "Images/sample/articleHome.jpg";
            }


            try
            {
                dynamic parametros = new ExpandoObject();
                parametros.message = mensagem;
                if (link.Contains("localhost"))
                    return "";
                parametros.link = link;
                parametros.picture = imagemPost;
                parametros.name = solicitacao.DsTituloSolicitacao;
                parametros.caption = solicitacao.DsTituloSolicitacao;
                parametros.name = solicitacao.DsTituloSolicitacao;
                parametros.description = solicitacao.SolicitacaoInteracao_Tb.FirstOrDefault().DsInteracao;

                FacebookClient fb = new FacebookClient(pageData.access_token);
                dynamic retorno = fb.Post(pageNamespace + "/feed", parametros);
                return ((string)retorno.id);
            }
            catch(Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(new Exception("Erro ao publicar no facebook", ex));
                return "";
            }
        }

        public string PublicaMensagemMuralPagina(string pageNamespace, string mensagem, string link = "")
        {
            /*
            Turba.DAO.Facebook.Me.Data pageData = this.GetAccountPage(GetAccountsList(), pageNamespace);
            if (pageData == null)
                return "Você não é administrador da página " + pageNamespace + "!";
            Facebook FacebookPagina = new Facebook(pageData.access_token).SetDebug(Debug_Active);
            return FacebookPagina.PublicarMural(pageNamespace, mensagem, link);
            */
            Turba.DAO.Facebook.Me.Data pageData = this.GetAccountPage(GetAccountsList(), pageNamespace);
            if (pageData == null)
                throw new Exception("Você não é administrador da página " + pageNamespace);
            Facebook FacebookPagina = new Facebook(pageData.access_token).SetDebug(Debug_Active);
            return FacebookPagina.PublicarMural(pageNamespace, mensagem, link);
        }

        public Turba.DAO.Facebook.Me.Data GetAccountPage(Turba.DAO.Facebook.Me.Accounts accounts, string pageNamespace)
        {
            if (accounts == null)
                throw new Exception("Objeto accounts não preenchido.");
            List<Turba.DAO.Facebook.Me.Data> dataArray = accounts.data;
            if (dataArray == null || dataArray.Count == 0)
                throw new Exception("Você não gerencia nenhuma página.");
            Turba.DAO.Facebook.Me.Data accountsObj = dataArray.Where(p => p.name.ToLower() == pageNamespace).FirstOrDefault();
            if (accountsObj == null)
                throw new Exception(string.Format("Página {0} não encontrada para ser gerenciada por você!", pageNamespace));
            return accountsObj;
        }

        public static string Api(string api, string metodo, List<Tuple<string, string>> parametros, bool recursao = true)
        {
            Turba.DAO.ConfigFacebook_Tb cf = GetConfigAtual(!recursao);
            System.Net.HttpWebRequest webReq = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create("https://graph.facebook.com/" + api + "?access_token=" + cf.DsAccessToken);
            webReq.Method = metodo == "POST" ? "POST" : "GET";

            if (parametros != null && parametros.Count > 0)
            {
                string strParam = string.Empty;
                foreach (Tuple<string, string> parametro in parametros)
                {
                    strParam += HttpUtility.UrlEncode(parametro.Item1) + "=" + HttpUtility.UrlEncode(parametro.Item2) + "&";
                }
                if (strParam.EndsWith("&"))
                    strParam = strParam.Substring(0, strParam.Length - 1);
                byte[] strParamSerialized = System.Text.Encoding.ASCII.GetBytes(strParam);
                webReq.ContentType = "application/x-www-form-urlencoded";
                webReq.ContentLength = strParamSerialized.Length;
                Stream dataStream = webReq.GetRequestStream();
                dataStream.Write(strParamSerialized, 0, strParamSerialized.Length);
                dataStream.Close();
            }
            try
            {
                System.Net.HttpWebResponse webResp = (System.Net.HttpWebResponse)webReq.GetResponse();
                if (webReq.HaveResponse && webResp.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    System.IO.Stream stream = webResp.GetResponseStream();
                    string webRetorno = new System.IO.StreamReader(stream).ReadToEnd();
                    stream.Close();
                    return System.Web.HttpUtility.UrlDecode(webRetorno);
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                if (recursao)
                {
                    return Api(api, metodo, parametros, false);
                }
                return ex.Message + (ex.InnerException != null ? " " + ex.InnerException.Message : "");
            }
        }

        public static void PublicarMensagemMural(string mensagem, string idUsuario, string link = null)
        {
            List<Tuple<string, string>> parametros = new List<Tuple<string, string>>()
            {
                new Tuple<string, string>("message",mensagem)
            };

            if (!string.IsNullOrWhiteSpace(link))
                parametros.Add(new Tuple<string, string>("link", link));

            Facebook.Api(idUsuario + "/feed", "POST", parametros);
        }

        private static Turba.DAO.ConfigFacebook_Tb GetConfigAtual(bool forceUpdate = false)
        {
            return new Turba.BLL.Utilitarios.BLLConfigFacebook().GetConfigAtual(forceUpdate);
        }

        public static string GetCodeStateFacebook()
        {
            string login = Turba.BLL.Constantes.AppSettings.BotFacebookLogin;
            string senha = Turba.BLL.Constantes.AppSettings.BotFacebookSenha;
            string fbUrlApp = Turba.BLL.Constantes.AppSettings.BotFacebookAppUrl;

            Dictionary<string, string> responseQS = GetCodeStateFacebook(login, senha, fbUrlApp);
            return responseQS["code"];
        }

        public static Dictionary<string, string> GetAccessToken(string code)
        {
            Dictionary<string, string> responseQuerystring = new Dictionary<string, string>();
            System.Net.HttpWebRequest webReq = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create("https://graph.facebook.com/oauth/access_token?client_id=" + Constantes.AppSettings.FacebookAppId + "&redirect_uri=" + Constantes.AppSettings.URLAcessoSite + "AccountCallback.htm&client_secret=" + Constantes.AppSettings.FacebookAppSecret + "&code=" + code);
            System.Net.HttpWebResponse webResp = (System.Net.HttpWebResponse)webReq.GetResponse();
            if (!webReq.HaveResponse || webResp.StatusCode != System.Net.HttpStatusCode.OK)
                return null;
            System.IO.Stream stream = webResp.GetResponseStream();
            string webRetorno = new System.IO.StreamReader(stream).ReadToEnd();
            stream.Close();

            webRetorno = System.Web.HttpUtility.UrlDecode(webRetorno);
            string access_token = webRetorno.Split('&').Where(p => p.ToLower().StartsWith("access_token")).Select(p => p.Split('=')[1]).First();

            int expires = 10080;
            if (webRetorno.Split('&').Where(p => p.ToLower().StartsWith("expires")).Count() > 0)
                expires = webRetorno.Split('&').Where(p => p.ToLower().StartsWith("expires")).Select(p => Convert.ToInt32(p.Split('=')[1])).First();

            responseQuerystring["access_token"] = access_token;
            responseQuerystring["expires"] = expires.ToString();
            return responseQuerystring;
        }

        public static bool CertificateValidationCallBack(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        public static Dictionary<string, string> GetCodeStateFacebook(string login, string senha, string UrlLoginApp)
        {
            ServicePointManager.ServerCertificateValidationCallback += new RemoteCertificateValidationCallback(CertificateValidationCallBack);
            bool debug = true;
            string debugFilePath = System.Web.HttpContext.Current.Server.MapPath("~") + "\\FaceDump\\{0}";

            string domain = "https://www.facebook.com";
            string formPage = "/login.php";
            string urlLogin = string.Format("{0}{1}", domain, formPage);
            string Response = string.Empty;

            WebRequest initialRequest = WebRequest.Create(urlLogin);
            ((HttpWebRequest)initialRequest).UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64; rv:22.0) Gecko/20100101 Firefox/22.0";
            initialRequest.Method = "GET";
            CookieContainer cookieJar = new CookieContainer();
            ((HttpWebRequest)initialRequest).CookieContainer = cookieJar;

            try
            {
                HttpWebResponse initialResponse = (HttpWebResponse)initialRequest.GetResponse();
                using (System.IO.StreamReader sr = new System.IO.StreamReader(initialResponse.GetResponseStream()))
                    Response = sr.ReadToEnd();
                //Console.WriteLine("Cookies: {0}", cookieJar.Count);
                if (debug)
                    GeraArquivo(string.Format(debugFilePath, "req1.html"), Response);
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.Message);
                if (ex.InnerException != null)
                    System.Console.WriteLine(ex.InnerException.Message);
                throw ex;
            }
            Regex regexInputs = new Regex("<input[^>]+>");
            Regex regexName = new Regex("name=[\"'](\\S+)[\"']");
            Regex regexValue = new Regex("value=[\"'](\\S+)[\"']");
            MatchCollection mcInputs = regexInputs.Matches(Response);

            Regex isInputHidden = new Regex("hidden");
            Regex regexFormAction = new Regex("<form .+ action=\"(\\S+)\"");
            string strFormAction = "https://www.facebook.com/login.php";
            //Console.WriteLine(string.Format("Form action: {0}", strFormAction));

            string paramInput = string.Empty;
            List<string> paramsPost = new List<string>();
            paramsPost.Add("email=" + System.Web.HttpUtility.UrlEncode(login));
            paramsPost.Add("pass=" + System.Web.HttpUtility.UrlEncode(senha));

            foreach (Match match in mcInputs)
            {
                string strMatch = match.Groups[0].Value.ToString();
                if (isInputHidden.IsMatch(strMatch))
                {
                    string paramName = regexName.Match(strMatch).Groups[1].Value.Replace("\"", "").Replace("'", "");
                    string paramValue = regexValue.Match(strMatch).Groups[1].Value.Replace("\"", "").Replace("'", "");
                    paramsPost.Add(string.Format("{0}={1}", paramName, System.Web.HttpUtility.UrlEncode(paramValue)));
                    //Console.WriteLine(string.Format("{0}:{1}\n-------", paramName, paramValue));
                }
            }

            paramInput = string.Join("&", paramsPost.ToArray());
            //Console.WriteLine(paramInput);

            HttpWebRequest requestPostLogin = (HttpWebRequest)HttpWebRequest.Create(strFormAction);
            requestPostLogin.UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64; rv:22.0) Gecko/20100101 Firefox/22.0";
            requestPostLogin.CookieContainer = cookieJar;
            requestPostLogin.Method = "POST";
            byte[] byteArrayPost = System.Text.Encoding.ASCII.GetBytes(paramInput);
            requestPostLogin.ContentType = "application/x-www-form-urlencoded";
            requestPostLogin.ContentLength = byteArrayPost.Length;
            Stream dataStream = requestPostLogin.GetRequestStream();
            dataStream.Write(byteArrayPost, 0, byteArrayPost.Length);
            dataStream.Close();
            HttpWebResponse loginResponse = (HttpWebResponse)requestPostLogin.GetResponse();
            string strRetornoPost = string.Empty;
            using (StreamReader sr = new StreamReader(loginResponse.GetResponseStream()))
                strRetornoPost = sr.ReadToEnd();

            if (debug)
                GeraArquivo(string.Format(debugFilePath, "req2.html"), strRetornoPost);

            HttpWebRequest requestApp = (HttpWebRequest)HttpWebRequest.Create(UrlLoginApp);
            requestApp.UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64; rv:22.0) Gecko/20100101 Firefox/22.0"; ;
            requestApp.CookieContainer = cookieJar;
            HttpWebResponse responseApp = (HttpWebResponse)requestApp.GetResponse();

            string appResponseHtml = new System.IO.StreamReader(responseApp.GetResponseStream()).ReadToEnd();
            if (debug)
                GeraArquivo(string.Format(debugFilePath, "req3.html"), appResponseHtml);

            if (new Regex("permissions\\.request").Match(appResponseHtml).Length > 0)
            {
                //Console.WriteLine("Requer permissão ainda");
                strFormAction = regexFormAction.Match(appResponseHtml).Groups[1].Value;
                //Console.WriteLine(string.Format("Form action: {0}", strFormAction));
                mcInputs = regexInputs.Matches(appResponseHtml);
                List<string> paramsPostAceiteApp = new List<string>();

                foreach (Match match in mcInputs)
                {
                    string strMatch = match.Groups[0].Value.ToString();
                    if (isInputHidden.IsMatch(strMatch))
                    {
                        string paramName = regexName.Match(strMatch).Groups[1].Value.Replace("\"", "").Replace("'", "");
                        if (paramName.Length > 0)
                        {
                            string paramValue = regexValue.Match(strMatch).Groups[1].Value.Replace("\"", "").Replace("'", "");
                            //Console.WriteLine(string.Format("{0}:{1}\n-------", paramName, paramValue));
                            paramsPostAceiteApp.Add(string.Format("{0}={1}", paramName, System.Web.HttpUtility.UrlEncode(paramValue)));
                        }
                    }
                }

                byte[] postAceiteAppSerialized = System.Text.Encoding.ASCII.GetBytes(string.Join("&amp;", paramsPostAceiteApp.ToArray()));

                HttpWebRequest requestAceiteApp = (HttpWebRequest)HttpWebRequest.Create(strFormAction);
                requestAceiteApp.UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64; rv:22.0) Gecko/20100101 Firefox/22.0"; ;
                requestAceiteApp.CookieContainer = cookieJar;
                requestAceiteApp.Method = "POST";
                requestAceiteApp.ContentType = "application/x-www-form-urlencoded";
                requestAceiteApp.ContentLength = postAceiteAppSerialized.Length;
                dataStream = requestAceiteApp.GetRequestStream();
                dataStream.Write(postAceiteAppSerialized, 0, postAceiteAppSerialized.Length);
                dataStream.Close();
                HttpWebResponse responseAceiteApp = (HttpWebResponse)requestAceiteApp.GetResponse();
                string appAceiteResponseHtml = new System.IO.StreamReader(responseApp.GetResponseStream()).ReadToEnd();
                if (debug)
                    GeraArquivo(string.Format(debugFilePath, "req4.html"), appAceiteResponseHtml);
                if (debug)
                    GeraArquivo(string.Format(debugFilePath, "req5.html"), responseApp.ResponseUri.AbsoluteUri);
                return null;
            }
            else
            {
                //Console.WriteLine("Aplicação permitada, recuperando code token");
                //Console.WriteLine(responseApp.ResponseUri.AbsoluteUri);
                string facebookReturnParams = responseApp.ResponseUri.AbsoluteUri.Split('?')[1];
                string facebookTokenPermission = facebookReturnParams;
                //Console.WriteLine("The facebook token: {0}", facebookTokenPermission);
                if (debug)
                    GeraArquivo(string.Format(debugFilePath, "token.html"), facebookTokenPermission);

                Dictionary<string, string> querystring = new Dictionary<string, string>();
                foreach (string fragment in facebookTokenPermission.Split('#')[0].Split('&'))
                {
                    string[] param = fragment.Split('=');
                    querystring.Add(param[0], param[1]);
                }
                return querystring;
            }


        }

        private static void GeraArquivo(string path, string content)
        {
            FileInfo finfo = new FileInfo(path);
            if (!finfo.Directory.Exists)
                finfo.Directory.Create();
            using (System.IO.StreamWriter sw = new StreamWriter(path))
            {
                sw.Write(content);
            }
        }

        public static Turba.DAO.FacebookUrlData GetCountByUrl(string url)
        {
            string jsonRet = Turba.BLL.Utilitarios.Utilitario.MakeGetRequest("https://graph.facebook.com/fql?q=SELECT%20url,%20normalized_url,%20share_count,%20like_count,%20comment_count,%20total_count,commentsbox_count,%20comments_fbid,%20click_count%20FROM%20link_stat%20WHERE%20url='" + url + "'").Substring(9);
            jsonRet = jsonRet.Substring(0, jsonRet.Length - 2);
            return new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Turba.DAO.FacebookUrlData>(jsonRet);
        }
    }
}

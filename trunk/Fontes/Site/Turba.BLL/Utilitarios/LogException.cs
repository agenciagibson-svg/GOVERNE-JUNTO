using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Utilitarios
{
    public class LogException : AbstractBLLTurbaModel<DAO.LogException_Tb>
    {
        #region Construtores

        /// <summary>
        /// Contrutor padrão da classe
        /// </summary>
        /// Criado por Alan Lopes Melo em 20/07/2012
        private LogException() { }

        #endregion

        #region Métodos de Consulta

        public static IList<DAO.LogException_Tb> GetLogByParameter(int idLogException, string mensagem, string tipoException, DateTime? dtInicial, DateTime? dtFinal)
        {
            LogException log = new LogException();
            IQueryable<DAO.LogException_Tb> query = log.Context.LogException_Tb.AsQueryable();

            if (idLogException != -1)
                query = query.Where(param => param.IdLogException == idLogException);

            if (!string.IsNullOrWhiteSpace(mensagem))
                query = query.Where(param => param.DsMensagem.ToUpper().Contains(mensagem.ToUpper()));

            if (!string.IsNullOrWhiteSpace(tipoException))
                query = query.Where(param => param.DsTipoException.ToUpper().Contains(tipoException.ToUpper()));

            if (dtInicial != null)
                query = query.Where(param => param.DtException >= dtInicial.Value);

            if (dtFinal != null)
            {
                dtFinal = dtFinal.Value.AddDays(1).AddTicks(-1);
                query = query.Where(param => param.DtException <= dtFinal.Value);
            }

            query = query.OrderByDescending(param => param.DtException);

            query = query.Select(param => new { IdLogException = param.IdLogException, DsMensagem = param.DsMensagem, DsTipoException = param.DsTipoException, DtException = param.DtException })
                    .ToList()
                    .AsQueryable().Select(param => new DAO.LogException_Tb() { IdLogException = param.IdLogException, DsMensagem = param.DsMensagem, DsTipoException = param.DsTipoException, DtException = param.DtException });

            return query.ToList();
        }

        #endregion

        #region GravaLogException

        public static void GravaLogException(Exception ex)
        {
            if (Constantes.AppSettings.Desenvolvimento)
            {
                throw ex;

            }

            if (!Constantes.AppSettings.LogarTodosErros)
            {
                Type[] tiposException = new Type[] { typeof(System.Web.HttpException), typeof(System.Web.HttpRequestValidationException) };
                for (int i = 0; i < tiposException.Length; i++)
                    if (ex.GetType() == tiposException[i])
                        return;
            }

            DAO.LogException_Tb logException = new DAO.LogException_Tb();
            System.Text.StringBuilder strBuilderInner = new System.Text.StringBuilder();
            System.Text.StringBuilder strBuilderServerVariables = new System.Text.StringBuilder();
            System.Text.StringBuilder strBuilderSessionState = new System.Text.StringBuilder();
            System.Text.StringBuilder strBuilderCache = new System.Text.StringBuilder();
            System.Text.StringBuilder strBuilderQueryString = new System.Text.StringBuilder();
            System.Text.StringBuilder strBuilderForms = new System.Text.StringBuilder();

            logException.DtException = DateTime.Now;
            logException.DsMensagem = ex.Message;
            logException.DsTipoException = ex.GetType().FullName;
            logException.DsSouce = ex.Source;
            logException.DsTarget = ex.TargetSite.ReflectedType.FullName + "." + ex.TargetSite.Name;
            logException.DsStackTrace = ex.StackTrace;

            Exception inner = ex.InnerException;
            string predecessor = "";
            while (inner != null)
            {
                predecessor += "\t";
                strBuilderInner.AppendLine("--------------------------------------------------------------------------------------");
                PreencherDadosBasicosExcessao(ex, predecessor, strBuilderInner);
                strBuilderInner.AppendLine("--------------------------------------------------------------------------------------");
                inner = inner.InnerException;
                strBuilderInner.AppendLine();

                //Loga o inner tbm
                GravaLogException(ex.InnerException);
            }
            logException.DsInnerException = strBuilderInner.ToString();

            PreencherServerVariables(ex, strBuilderServerVariables);
            logException.DsServerVariables = strBuilderServerVariables.ToString();
            PreencherSessionState(ex, strBuilderSessionState);
            logException.DsSessionState = strBuilderSessionState.ToString();
            PreencherCache(ex, strBuilderCache);
            logException.DsCache = strBuilderCache.ToString();
            PreencherQueryString(ex, strBuilderQueryString);
            logException.DsQueryString = strBuilderQueryString.ToString();
            PreencherForms(ex, strBuilderForms);
            logException.DsForms = strBuilderForms.ToString();

            if (logException.DsMensagem.Length > 200)
                logException.DsMensagem = logException.DsMensagem.Substring(0, 200);
            if (logException.DsTipoException.Length > 200)
                logException.DsTipoException = logException.DsTipoException.Substring(0, 200);
            if (logException.DsSouce.Length > 200)
                logException.DsSouce = logException.DsSouce.Substring(0, 200);
            if (logException.DsTarget.Length > 200)
                logException.DsTarget = logException.DsTarget.Substring(0, 200);
            if (logException.DsStackTrace.Length > 2000)
                logException.DsStackTrace = logException.DsStackTrace.Substring(0, 2000);
            if (logException.DsServerVariables.Length > 500)
                logException.DsServerVariables = logException.DsServerVariables.Substring(0, 500);
            if (logException.DsQueryString.Length > 500)
                logException.DsQueryString = logException.DsQueryString.Substring(0, 500);

            try
            {
                LogException log = new LogException();
                log.Add(logException);

                if (!string.IsNullOrWhiteSpace(logException.DsMensagem))
                    EnviarEmail(Constantes.AppSettings.EmailErro, logException);
            }
            catch(Exception ex2)
            {
                System.IO.StreamWriter streamWriter;

                if (Constantes.AppSettings.GravarLog)
                {
                    try
                    {

                        System.IO.DirectoryInfo infoDir = new System.IO.DirectoryInfo(System.IO.Path.Combine(System.Web.HttpRuntime.AppDomainAppPath, Constantes.AppSettings.DiretorioBaseLog));
                        if (!infoDir.Exists)
                            infoDir.Create();

                        streamWriter = new System.IO.StreamWriter(infoDir.FullName + "\\LogErro-" + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".txt");
                        streamWriter.WriteLine(ex2.Message);
                        streamWriter.WriteLine(ex2.StackTrace);
                        streamWriter.WriteLine(ex2.Source);
                        streamWriter.Close();
                        streamWriter = null;
                    }
                    catch
                    { }
                }
            }
        }

        public static void EnviarEmail(string destinatario, DAO.LogException_Tb logException)
        {
            if (destinatario != "" && Constantes.AppSettings.TituloEmailErro != "")
            {
                BLL.Utilitarios.Email email = new Utilitarios.Email();
                email.To.Add(destinatario);
                email.TemplateBody = Resources.ConstantesResource.PathArquivoEmailLogErro;
                email.Subject = string.Format(Constantes.AppSettings.TituloEmailErro, logException.DsMensagem);
                SessionController.LogExceptionSession.LogException = logException;
                email.EnviaEmail();
                SessionController.LogExceptionSession.ClearSessionEmail();
            }
        }

        private static void PreencherDadosBasicosExcessao(Exception ex, string predecessor, System.Text.StringBuilder strBuilder)
        {
            strBuilder.AppendLine(predecessor + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " - " + ex.GetType().FullName + ": " + ex.Message);
            strBuilder.AppendLine();
            strBuilder.AppendLine(predecessor + "Source:");
            strBuilder.AppendLine(predecessor + ex.Source);
            strBuilder.AppendLine();
            strBuilder.AppendLine(predecessor + "TargetSite:");
            strBuilder.AppendLine(predecessor + ex.TargetSite.ReflectedType.FullName + "." + ex.TargetSite.Name);
            strBuilder.AppendLine();
            strBuilder.AppendLine(predecessor + "StackTrace:");
            strBuilder.AppendLine(predecessor + ex.StackTrace);
        }

        private static void PreencherSessionState(Exception ex, System.Text.StringBuilder strBuilder)
        {
            if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Session != null)
            {
                System.Web.SessionState.HttpSessionState sessionState = System.Web.HttpContext.Current.Session;
                foreach (string key in sessionState.Keys)
                    strBuilder.AppendLine(key + ": " + TransfomarParaString(sessionState[key], (key + ": ").Length, "", 0));
            }
        }

        private static void PreencherCache(Exception ex, System.Text.StringBuilder strBuilder)
        {
            if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Cache != null && System.Web.HttpContext.Current.Session != null)
            {
                string sessionID = System.Web.HttpContext.Current.Session.SessionID;
                System.Web.Caching.Cache cache = System.Web.HttpContext.Current.Cache;
                foreach (System.Collections.DictionaryEntry entry in cache)
                    if (entry.Key.ToString().StartsWith(sessionID + "_"))
                        strBuilder.AppendLine(entry.Key.ToString() + ": " + TransfomarParaString(entry.Value, (entry.ToString() + ": ").Length, "", 0));
            }
        }

        private static void PreencherQueryString(Exception ex, StringBuilder strBuilder)
        {
            if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Request != null && System.Web.HttpContext.Current.Request.QueryString != null)
            {
                System.Collections.Specialized.NameValueCollection queryString = System.Web.HttpContext.Current.Request.QueryString;
                foreach (string key in queryString.AllKeys)
                    strBuilder.AppendLine(key + ": " + queryString[key]);
            }
        }

        private static void PreencherForms(Exception ex, StringBuilder strBuilder)
        {
            if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Request != null && System.Web.HttpContext.Current.Request.Form != null)
            {
                System.Collections.Specialized.NameValueCollection form = System.Web.HttpContext.Current.Request.Form;
                string[] chavesNaoColocar = new string[] { "__VIEWSTATE", "__VIEWSTATEENCRYPTED", "__EVENTVALIDATION" };
                foreach (string key in form.AllKeys)
                    if (!chavesNaoColocar.Contains(key))
                        strBuilder.AppendLine(key + ": " + form[key]);
            }
            if (strBuilder.Length == 0 && System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Request != null)
            {
                System.Web.HttpContext.Current.Request.InputStream.Seek(0, System.IO.SeekOrigin.Begin);
                System.IO.StreamReader reader = new System.IO.StreamReader(System.Web.HttpContext.Current.Request.InputStream);
                strBuilder.Append(reader.ReadToEnd());
                reader.Close();
            }
        }

        private static void PreencherServerVariables(Exception ex, StringBuilder strBuilder)
        {
            if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Request != null && System.Web.HttpContext.Current.Request.ServerVariables != null)
            {
                System.Collections.Specialized.NameValueCollection serverVariables = System.Web.HttpContext.Current.Request.ServerVariables;
                string[] chaves = new string[] { "AUTH_USER", "SERVER_NAME", "URL" };
                foreach (string key in serverVariables.AllKeys)
                    if (chaves.Contains(key))
                        strBuilder.AppendLine(key + ": " + serverVariables[key]);
            }
        }

        private static string TransfomarParaString(object obj, int caractersVazios, string predecessor, int profundidade)
        {
            string result = "";

            if (profundidade > 5)
                return result;

            if (obj == null)
                result = "null";
            else if (obj.GetType().IsValueType)
                result = obj.ToString() + " (" + obj.GetType().Name + ")";
            else if (obj is string)
                result = "\"" + obj.ToString() + "\" (" + obj.GetType().Name + ")";
            else if (obj.GetType().IsArray)
            {
                Array array = (Array)obj;
                result = obj.GetType().Name + "[" + array.Length + "]\n";
                result += new String(' ', caractersVazios) + predecessor + "{\n";
                for (int i = 0; i < array.Length; i++)
                    result += TransfomarParaString(array.GetValue(i), caractersVazios, predecessor + "\t", profundidade + 1) + "\n";
                result += new String(' ', caractersVazios) + predecessor + "}\n";
            }
            else
            {
                result = obj.GetType().FullName + "\n";
                System.Reflection.FieldInfo[] fields = obj.GetType().GetFields();
                for (int i = 0; i < fields.Length; i++)
                    if (!fields[i].IsStatic || obj is Turba.SessionController.ISessionController)
                        result += new String(' ', caractersVazios) + predecessor + "\t" + fields[i].Name + "(" + fields[i].FieldType.Name + "): " + TransfomarParaString(fields[i].GetValue(obj), caractersVazios, predecessor + "\t", profundidade + 1) + "\n";
                System.Reflection.PropertyInfo[] properties = obj.GetType().GetProperties();
                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].GetGetMethod() != null && (!properties[i].GetGetMethod().IsStatic || obj is Turba.SessionController.ISessionController))
                    {
                        if (properties[i].GetGetMethod().GetParameters().Length == 0)
                            result += new String(' ', caractersVazios) + predecessor + "\t" + properties[i].Name + " (" + properties[i].PropertyType.Name + "): " + TransfomarParaString(properties[i].GetValue(obj, null), caractersVazios, predecessor + "\t", profundidade + 1) + "\n";
                        else
                            result += new String(' ', caractersVazios) + predecessor + "\t" + properties[i].Name + "[] (" + properties[i].PropertyType.Name + ")" + "\n";
                    }
                }
            }

            if (profundidade > 5)
                result = obj.ToString() + "....\n";

            return result;
        }

        #endregion

        #region Métodos de Limpeza

        public static void LimparTodosLogException()
        {
            //LimparLogException(0);
        }

        public static void LimparLogExceptionAntigos()
        {

        }

        #endregion
    }
}

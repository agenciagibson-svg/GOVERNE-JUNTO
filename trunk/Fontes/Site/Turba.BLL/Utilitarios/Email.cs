using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;

namespace Turba.BLL.Utilitarios
{
    /// <summary>
    /// Classe para tratamento de envio de email
    /// </summary>
    /// Criado por Alan Lopes Melo em 20/07/2012
    public class Email
    {
        private bool enviarAssyncrono = false;
        public string Subject { get; set; }
        /// <summary>
        /// Nesta propriedade é necessário informar apenas nome do Template. E, consequentemente, deve existir a sessão para o mesmo.
        /// </summary>
        public string TemplateBody { get; set; }
        public string Body { get; set; }
        public List<string> To
        {
            get { return fTo; }
            set { fTo = value; }
        }
        private List<string> fTo = new List<string>();

        public List<string> Bcc
        {
            get { return _Bcc; }
            set { _Bcc = value; }
        }
        private List<string> _Bcc = new List<string>();

        IList<System.Net.Mail.Attachment> attachment = null;
        public IList<System.Net.Mail.Attachment> Attachment
        {
            get
            {
                if (attachment == null)
                    attachment = new List<System.Net.Mail.Attachment>();
                return attachment;
            }
        }

        public string EmailRemetente { get; set; }

        public string NomeRemetente { get; set; }

        /// <summary>
        /// Método para enviar email
        /// </summary>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public void EnviaEmail()
        {
            try
            {
                System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient();
                System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

                     
                if (Attachment != null)
                {
                    foreach (System.Net.Mail.Attachment itemAttach in attachment)
                        message.Attachments.Add(itemAttach);
                }

                if (string.IsNullOrWhiteSpace(Body))
                    if (string.IsNullOrWhiteSpace(TemplateBody) ) 
                      message.Body = "Não exite template para o erro " + SessionController.LogExceptionSession.LogException.DsInnerException;  
                    else
                      message.Body = TransformarStyleParaInline(Utilitario.GerarHTMLPagina(TemplateBody));
                else
                    message.Body = Body;

                for (int i = 0; i < fTo.Count; i++)
                    message.To.Add(fTo[i]);

                for (int i = 0; i < _Bcc.Count; i++)
                    message.Bcc.Add(_Bcc[i]);

                message.IsBodyHtml = true;

                message.Subject = Subject;

                if (!string.IsNullOrEmpty(EmailRemetente))
                {
                    message.ReplyToList.Add(new System.Net.Mail.MailAddress(EmailRemetente, NomeRemetente));
                }

                ServicePointManager.ServerCertificateValidationCallback += EmailSSLPolicy;
                smtp.Send(message);
                ServicePointManager.ServerCertificateValidationCallback -= EmailSSLPolicy;

                enviarAssyncrono = false;
            }
            catch (Exception ex)
            {
                //if (enviarAssyncrono)
                    //LogException.GravaLogException(ex);
                //else
                    throw ex;
            }
        }

        public void EnviaEmailAssyncrono()
        {
            enviarAssyncrono = true;
            System.Threading.Thread th = new System.Threading.Thread(new System.Threading.ThreadStart(this.EnviaEmail));
            th.Start();
        }

        public static string TransformarStyleParaInline(string html)
        {
            ///Remove as tags de form
            System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(@"((\<)|(\<\/))form.*((\>)|(\/\>))");
            foreach (System.Text.RegularExpressions.Match match in regex.Matches(html))
                html = html.Replace(match.Value, "");
            ///Remove as tags de input hidden
            regex = new System.Text.RegularExpressions.Regex("\\<input.+type=\\\"hidden\\\".*\\/\\>");
            foreach (System.Text.RegularExpressions.Match match in regex.Matches(html))
                html = html.Replace(match.Value, "");

            //tag com class
            regex = new System.Text.RegularExpressions.Regex("<.+ class[ ]*=[ ]*\"(.+)\"");
            foreach (System.Text.RegularExpressions.Match match in regex.Matches(html))
            {
                string className = new System.Text.RegularExpressions.Regex("class=((\"[^\"]*\")|('[^']*'))").Match(match.Value).Value.Replace("class=\"", "").Replace("\"", "");
                string classValue = new System.Text.RegularExpressions.Regex(@"\." + className + @"((\n|\n\n)|.)([^\}])+\}").Match(html).Value;
                classValue = new System.Text.RegularExpressions.Regex(@"\{([^\}])+\}").Match(classValue).Value.Replace("{", "").Replace("}", "").Replace("\r", "").Replace("\n", "");

                System.Text.RegularExpressions.Match matchStyle = new System.Text.RegularExpressions.Regex("style=((\"[^\"]*\")|('[^']*'))").Match(match.Value);
                if (matchStyle != null && matchStyle.Success)
                {
                    string tagStyle = matchStyle.Value;
                    tagStyle = tagStyle.Substring(0, tagStyle.Length - 1);
                    tagStyle += classValue + "\"";
                    html = html.Replace(match.Value, match.Value.Replace(matchStyle.Value, tagStyle));
                    html = html.Replace(match.Value, match.Value.Replace(new System.Text.RegularExpressions.Regex("class=((\"[^\"]*\")|('[^']*'))").Match(match.Value).Value, ""));
                }
                else
                    html = html.Replace(new System.Text.RegularExpressions.Regex("class=((\"[^\"]*\")|('[^']*'))").Match(match.Value).Value, "style=\"" + classValue + "\"");
            }

            //remove tag de estilo
            regex = new System.Text.RegularExpressions.Regex(@"\<style(\n|.)+\<\/style\>");
            foreach (System.Text.RegularExpressions.Match match in regex.Matches(html))
                html = html.Replace(match.Value, "");

            return html;
        }

        private bool EmailSSLPolicy(object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            if (certificate.Subject.Contains(".kinghost.net"))
                return true;
            else
                return false;
        }
    }
}

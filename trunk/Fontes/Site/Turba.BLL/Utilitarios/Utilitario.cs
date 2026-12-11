using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

namespace Turba.BLL.Utilitarios
{
    /// <summary>
    /// Classe de métodos utilitários em todo o sistema
    /// </summary>
    /// Criado por Alan Lopes Melo em 20/07/2012
    public class Utilitario
    {

        /// <summary>
        /// Método para computar o MD5
        /// </summary>
        /// <param name="input">array de bytes</param>
        /// <returns>string contendo o MD5 gerado</returns>
        public static string GetMD5(byte[] input)
        {
            System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] data = md5.ComputeHash(input);
            System.Text.StringBuilder sbString = new System.Text.StringBuilder();
            for (int i = 0; i < data.Length; i++)
                sbString.Append(data[i].ToString("x2"));
            return sbString.ToString();
        }

        /// <summary>
        /// Método para computar o MD5
        /// </summary>
        /// <param name="input">uma string a ser computada</param>
        /// <returns>string contendo o MD5 gerado</returns>
        public static string GetMD5(string input)
        {
            return GetMD5(System.Text.Encoding.Default.GetBytes(input));
        }

        /// <summary>
        /// Faz uma requisição http em GET na url informada
        /// </summary>
        /// <param name="url">URL a ser acessada</param>
        /// <returns>Resposta do HTTP Request</returns>
        public static string MakeGetRequest(string url)
        {
            System.Net.HttpWebRequest webReq = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);
            System.Net.HttpWebResponse webResp = (System.Net.HttpWebResponse)webReq.GetResponse();
            if (webReq.HaveResponse && webResp.StatusCode == System.Net.HttpStatusCode.OK)
            {
                string webRetorno;
                using (System.IO.Stream stream = webResp.GetResponseStream())
                {
                    webRetorno = new System.IO.StreamReader(stream).ReadToEnd();
                }
                webRetorno = System.Web.HttpUtility.UrlDecode(webRetorno);
                return webRetorno;
            }
            else
            {
                return String.Empty;
            }
        }

        /// <summary>
        /// Método que quebra o texto em vários pedaços de tamanho limitado de acordo com o padrão informado a ser quebrado
        /// </summary>
        /// <param name="texto">a string muito grande que você quer quebrar em textos menores</param>
        /// <param name="patternTrunc">o padrão que será utilizado como delimitador para quebrar o texto. Por exemplo, um espaço!</param>
        /// <param name="chunkSize">o tamanho máximo que o pedaço gerado poderá ter (nem sempre será utilizado o tamanho total)</param>
        /// <returns>Uma lista de string contendo todos os pedaços devidamente picotados</returns>
        public static List<string> TruncarMensagem(string texto, string patternTrunc, int chunkSize)
        {
            if (texto.Length > chunkSize)
            {
                string chunk = texto.IndexOf(patternTrunc) >= 0 ? texto.Substring(0, texto.Substring(0, chunkSize).LastIndexOf(patternTrunc)) : chunk = texto.Substring(0, 160);
                List<string> retorno = new List<string>() { chunk };
                retorno.AddRange(TruncarMensagem(texto.Substring(chunk.Length).Trim(), patternTrunc, chunkSize));
                return retorno;
            }
            else
            {
                return new List<string>() { texto };
            }
        }

        public static br.com.crocservices.sms.resposta EnviarSmsCroc(string mensagem, string numero)
        {
            try
            {
                br.com.crocservices.sms.smswebservices sms = new br.com.crocservices.sms.smswebservices();
                br.com.crocservices.sms.entrada entrada = new br.com.crocservices.sms.entrada()
                {
                    login = Turba.BLL.Constantes.AppSettings.UsuarioCroc,
                    mensagem = mensagem,
                    senha = Turba.BLL.Utilitarios.Utilitario.GetMD5(Turba.BLL.Constantes.AppSettings.SenhaCroc),
                    telefone = long.Parse(numero)
                };
                return sms.enviarSMS(entrada);
            }
            catch (Exception ex)
            {
                LogException.GravaLogException(ex);
                throw ex;
            }
        }

        /// <summary>
        /// Método que gera a criptografia do valor passado pelo modelo SHA256 (Não reversível)
        /// </summary>
        /// <param name="valor">Valor a ser criptografado</param>
        /// <returns>Valor criptografado</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public static string GerarCriptografiaNaoReversivel(string valor)
        {
            byte[] valorBytes = System.Text.Encoding.Unicode.GetBytes(valor);

            SHA256Managed sha = new SHA256Managed();
            valorBytes = sha.ComputeHash(valorBytes, 0, valorBytes.Length);

            return System.Text.Encoding.ASCII.GetString(valorBytes);
        }

        public static string GerarCriptografiaReversivel(string valor)
        {
            byte[] valorBytes = System.Text.Encoding.Unicode.GetBytes(valor);

            RijndaelManaged rijndael = new RijndaelManaged();
            rijndael.Key = new byte[32] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32 };
            rijndael.IV = new byte[16] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 };
            valorBytes = rijndael.CreateEncryptor().TransformFinalBlock(valorBytes, 0, valorBytes.Length);

            return Convert.ToBase64String(valorBytes);
        }

        public static string Descriptografar(string valor)
        {
            byte[] valorBytes = Convert.FromBase64String(valor);
            RijndaelManaged rijndael = new RijndaelManaged();
            rijndael.Key = new byte[32] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32 };
            rijndael.IV = new byte[16] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 };
            valorBytes = rijndael.CreateDecryptor().TransformFinalBlock(valorBytes, 0, valorBytes.Length);

            return System.Text.Encoding.Unicode.GetString(valorBytes);
        }

        /// <summary>
        /// Método para gerar o código HTML de uma página
        /// </summary>
        /// <param name="enderecoVirtualPagina">Endereço Virtual da página a ser gerado o código HTML</param>
        /// <returns>Código HTML da página</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public static string GerarHTMLPagina(string enderecoVirtualPagina)
        {
            return GerarHTMLPagina(enderecoVirtualPagina, "");
        }

        /// <summary>
        /// Sobrecarga para se houver uma querystring para a página
        /// </summary>
        /// <param name="enderecoVirtualPagina">Endereço Virtual da página a ser gerado o código HTML</param>
        /// <param name="queryString">QueryString da página</param>
        /// <returns>Código HTML da página</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public static string GerarHTMLPagina(string enderecoVirtualPagina, string queryString)
        {
            try
            {
                System.Web.HttpContext current = System.Web.HttpContext.Current;
                string enderecoFisico = current.Server.MapPath("~/") + enderecoVirtualPagina.Replace("/", "\\");

                string enderecoVirtualCompleto = Constantes.AppSettings.URLAcessoSite + enderecoVirtualPagina;

                System.Web.HttpRequest novoRequest = new System.Web.HttpRequest(enderecoFisico, enderecoVirtualCompleto, queryString);
                System.Text.StringBuilder sb = new StringBuilder();
                System.IO.StringWriter strWriter = new System.IO.StringWriter(sb);
                System.Web.HttpResponse novoResponse = new System.Web.HttpResponse(strWriter);
                System.Web.HttpContext novoContext = new System.Web.HttpContext(novoRequest, novoResponse);

                foreach (object key in current.Items.Keys)
                    novoContext.Items.Add(key, current.Items[key]);

                System.Web.IHttpHandler page = System.Web.UI.PageParser.GetCompiledPageInstance("~/" + enderecoVirtualPagina, enderecoFisico, novoContext);
                page.ProcessRequest(novoContext);

                strWriter.Close();

                return sb.ToString();
            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                return null;
            }
        }

        /// <summary>
        /// Redimensiona imagem
        /// scrPath = path da imagem original
        /// destPath = path para a nova imagem
        /// caso o destPath seja igual ao scrPath, a nova imagem substitui a anterior
        /// </summary>
        public static void RedimensionarImagem(string srcPath, string destPath, int nWidth, int nHeight)
        {

            string temp;
            // abre arquivo original
            System.Drawing.Image img = System.Drawing.Image.FromFile(srcPath);
            int oWidth = img.Width; // largura original
            int oHeight = img.Height; // altura original

            // redimensiona se necessario
            if (oWidth > nWidth || oHeight > nHeight)
            {

                if (oWidth > oHeight)
                {
                    // imagem horizontal
                    nHeight = (oHeight * nWidth) / oWidth;
                }
                else
                {
                    // imagem vertical
                    nWidth = (oWidth * nHeight) / oHeight;
                }
            }

            // cria a copia da imagem
            System.Drawing.Image imgThumb = img.GetThumbnailImage(nWidth, nHeight, null, new System.IntPtr(0));

            if (srcPath == destPath)
            {
                temp = destPath + ".tmp";
                imgThumb.Save(temp, ImageFormat.Jpeg);
                img.Dispose();
                imgThumb.Dispose();
                File.Delete(srcPath); // deleta arquivo original
                File.Copy(temp, srcPath); // copia a nova imagem
                File.Delete(temp); // deleta temporário
            }
            else
            {
                imgThumb.Save(destPath, ImageFormat.Jpeg); // salva nova imagem no destino
                imgThumb.Dispose(); // libera memoria
                img.Dispose(); // libera memória 
            }
        }
    }
}

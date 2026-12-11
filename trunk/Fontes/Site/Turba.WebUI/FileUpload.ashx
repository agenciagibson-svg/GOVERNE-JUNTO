<%@ WebHandler Language="C#" Class="FileUpload" %>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Web.SessionState;

/// <summary>
/// File Upload httphandler to receive files and save them to the server.
/// </summary>
public class FileUpload : IHttpHandler
{
    private static string[] extensaoImagem = null;
    private static string[] extensaoDocumento = null;
    private static string[] extensaoVideo = null;

    private static bool contemNumero(string str)
    {
        return str.Where(c => char.IsNumber(c)).Count() > 0;
    }

    private static bool contemLetras(string str)
    {
        return str.Where(c => char.IsLetter(c)).Count() > 0;
    }

    private static bool soNumeros(string str)
    {
        return contemNumero(str) && !contemLetras(str);
    }

    private static bool soLetras(string str)
    {
        return contemLetras(str) && !contemNumero(str);
    }
    
    static FileUpload()
    {
        extensaoImagem = Turba.BLL.Constantes.AppSettings.ExtensaoImagem;
        extensaoDocumento = Turba.BLL.Constantes.AppSettings.ExtensaoDocumento;
        extensaoVideo = Turba.BLL.Constantes.AppSettings.ExtensaoVideo;
    }

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        try
        {
            if (context.Request.Files.Count == 0)
            {
                throw new Exception("Erro ao fazer o upload do arquivo.");
            }
            else
            {
                HttpPostedFile uploadedfile = context.Request.Files[0];

                if (context.Request.QueryString["file"] == "csv")
                {
                    string tempName = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");
                    string filePath = context.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioUploadTemporario) + tempName;
                    uploadedfile.SaveAs(filePath);

                    System.IO.FileInfo fileInfoCsv = new FileInfo(filePath);
                    if (fileInfoCsv.Exists)
                    {
                        List<string> lista = new List<string>();
                        List<string> fones = new List<string>();
                        StreamReader sr = new System.IO.StreamReader(filePath);
                        string fileContents = sr.ReadToEnd().Replace("\r", "");
                        fileContents = fileContents.Replace(';', ','); //Troca o ; por vírgula, algumas pessoas fazem essa confusão
                        sr.Close();
                        string[] lines = fileContents.Split('\n');
                        foreach (string line in lines)
                        {
                            //Ignora as linhas vazias até EOF
                            if (line.Trim().Length == 0)
                                continue;
                            
                            string[] valores = line.Split(',');

                            //Ignora linhas que não possuam exatamente 2 valores, possibilidade do arquivo estar formatado errado
                            if (valores.Length != 2)
                                continue;
                            
                            string telefone = valores[0].Trim();
                            string nome = valores[1].Trim();
                            
                            //Valido se o nome está vazio
                            if (string.IsNullOrWhiteSpace(nome))
                                continue;

                            //Valido o tamanho do telefone
                            if (telefone.Length != 10 && telefone.Length != 11)
                                continue;
                            
                            //Valido se o número é apenas número
                            if (!FileUpload.soNumeros(telefone))
                                continue;
                            
                            //Verifica se este telefone já foi adicionado, caso sim, ignora
                            if (fones.Where(p => p == telefone).Count() > 0)
                                continue;
                            
                            lista.Add("{ \"nome\":\"" + nome + "\" ,\"numero\":\"" + telefone + "\"}");
                            fones.Add(telefone);
                        }
                        context.Response.Write("{\"success\":true, \"items\":[" + string.Join(", ", lista.ToArray()) + "]}");
                        fileInfoCsv.Delete();
                    }
                    else
                    {
                        context.Response.Write("{\"success\":false}");
                    }
                    return;
                }

                if (uploadedfile.ContentLength > Turba.BLL.Constantes.AppSettings.TamanhoMaximoEmBytesArquivoUpload)
                    throw new Exception("Arquivo muito grande escolha outro arquivo. Tamanho maximo permitido é de " + ((Turba.BLL.Constantes.AppSettings.TamanhoMaximoEmBytesArquivoUpload / 1024) / 1024).ToString() + "Mb");

                System.IO.FileInfo fileInfo = new FileInfo(uploadedfile.FileName);

                string tipoArquivo = "";
                if (extensaoImagem.Contains(fileInfo.Extension.ToLower()))
                    tipoArquivo = "I";
                else if (extensaoDocumento.Contains(fileInfo.Extension.ToLower()) && context.Request.QueryString["file"] == "upfile") //A query string file=upfile vem quando o arquivo é um arquivo da solicitação
                    tipoArquivo = "D";
                else if (extensaoVideo.Contains(fileInfo.Extension.ToLower()) && context.Request.QueryString["file"] == "upfile") //A query string file=upfile vem quando o arquivo é um arquivo da solicitação
                    tipoArquivo = "V";
                else
                {
                    IEnumerable<string> extensoesPermitidas = extensaoImagem;
                    if (context.Request.QueryString["file"] == "upfile")
                        extensoesPermitidas = extensoesPermitidas.Concat(extensaoDocumento).Concat(extensaoVideo);

                    throw new Exception("O arquivo tem um formato não permitido. Formatos permitidos: " + string.Join("; ", extensoesPermitidas.Select(p => "\\\"" + p + "\\\"").ToArray()));
                }

                if (!Directory.Exists(context.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioUploadTemporario)))
                    Directory.CreateDirectory(context.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioUploadTemporario));

                string nomeNovo = Guid.NewGuid().ToString() + fileInfo.Extension.ToLower();

                uploadedfile.SaveAs(context.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioUploadTemporario) + nomeNovo);

                context.Response.ContentType = "text/plain";

                string urlNovoNome = System.Web.VirtualPathUtility.ToAbsolute(Turba.BLL.Constantes.AppSettings.DiretorioUploadTemporario + nomeNovo);
                context.Response.Write("{\"success\": true, \"DsTitulo\":\"\",\"name\":\"" + fileInfo.Name + "\",\"tipo\":\"" + tipoArquivo + "\",\"fsize\":\"" + uploadedfile.ContentLength + "\",\"nomeNovo\":\"" + urlNovoNome + "\", \"filelink\":\"" + urlNovoNome + "\"}");
            }
        }
        catch (Exception e)
        {
            context.Response.ContentType = "text/plain";
            context.Response.Write("{\"error\":\"" + e.Message + "\"}");

        }
    }

    public bool IsReusable
    {
        get
        {
            return true;
        }
    }
}
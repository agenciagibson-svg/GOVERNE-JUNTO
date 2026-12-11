using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Constantes
{
    public class AppSettings
    {
        private const string TITULO_EMAIL_ERRO = "TituloEmailErro";
        private const string EMAIL_ERRO = "EmailErro";
        private const string EMAIL_ABUSO = "EmailAbuso";
        private const string EMAIL_CONTATO = "EmailContato";
        private const string LOGAR_TODOS_ERROS = "LogarTodosErros";
        private const string TEMPO_CONSIDERAR_LOGEXCEPTION_ANTIGO_MESES = "TempoConsiderarLogExceptionAntigoMeses";
        private const string URL_ACESSO_SITE = "URLAcessoSite";
        private const string DIRETORIO_BASE_CACHE = "DiretorioBaseCache";
        private const string UTILIZAR_CACHE = "UtilizarCache";
        private const string DIRETORIO_BASE_LOG = "DiretorioBaseLog";
        private const string GRAVAR_LOG = "GravarLog";
        private const string TEMPO_REGERACAO_CACHE_MINUTOS = "TempoRegeracaoCacheMinutos";
        private const string TEMPO_REGERACAO_CACHE_SEARCHAROO_MINUTOS = "TempoRegeracaoCacheSearcharooMinutos";
        private const string TEMPO_CANCELAMENTO_SOLICITACAO_MINUTOS = "TempoCancelamentoSolicitacaoMinutos";
        private const string HORA_ENVIO_SOLICITACOES_MEU_INTERESSE = "HoraEnvioSolicitacoesMeuInteresse";
        private const string UTILIZAR_COMPRESSAO_ARQUIVOS = "UtilizarCompressaoArquivos";
        private const string FACEBOOK_APP_PAGE = "FacebookAppPage";
        private const string FACEBOOK_APP_ID = "FacebookAppId";
        private const string FACEBOOK_APP_SECRET = "FacebookAppSecret";
        private const string FACEBOOK_USER_TOKEN = "FacebookUserToken";
        private const string GOOGLE_CLIENT_ID = "GoogleClientID";
        private const string GOOGLE_CLIENT_SECRET = "GoogleClientSecret";
        private const string GOOGLE_SIMPLE_API_ACCESS = "GoogleSimpleAPIAccess";
        private const string GOOGLE_EMAIL = "GoogleEmail";
        private const string GOOGLE_SENHA = "GoogleSenha";
        private const string YOUTUBE_DEVELOPER_KEY = "YoutubeDeveloperKey";
        private const string YOUTUBE_CHANNEL = "YoutubeChannel";
        private const string YOUTUBE_CATEGORY = "YoutubeCategory";
        private const string DESENVOLVIMENTO = "Desenvolvimento";
        private const string DIRETORIO_BASE_UPLOAD = "DiretorioBaseUpload";
        private const string TAMANHO_MAXIMO_EM_BYTES_ARQUIVO_UPLOAD = "TamanhoMaximoEmBytesArquivoUpload";
        private const string EXTENSAO_IMAGEM = "ExtensaoImagem";
        private const string EXTENSAO_DOCUMENTO = "ExtensaoDocumento";
        private const string EXTENSAO_VIDEO = "ExtensaoVideo";
        private const string ENDERECO_FISICO_TEMPLATE_EMAIL = "EnderecoFisicoTemplateEmail";
        private const string ATIVAR_VALIDACAO_POR_EMAIL = "AtivarValidacaoPorEmail";
        private const string COPIA_OCULTA = "CopiaOculta";
        private const string USUARIO_CROC = "UsuarioCroc";
        private const string SENHA_CROC = "SenhaCroc";
        private const string FACEBOOK_BOT_LOGIN = "FacebookBotLogin";
        private const string FACEBOOK_BOT_SENHA = "FacebookBotSenha";
        private const string FACEBOOK_BOT_PAGE = "FacebookBotPaginaPost";
        private const string TEMPO_VALIDADE_LOGIN_MOBILE = "TempoValidadeLoginMobile";
        private const string ATIVARLOGINSITE = "AtivaLoginSite";
        private const string HOSTWCFSITE = "HostWCFSite"; 
        private const string SERVICOCEP = "ServicoCEP";
        private const string ENVIOAUTOMATICOEMAILPREFEITURA = "EnvioAltomaticoEmailPrefeitura";

        public static int TempoValidadeLoginMobile { get { return (int)(new System.Configuration.AppSettingsReader()).GetValue(TEMPO_VALIDADE_LOGIN_MOBILE, typeof(int)); } }

        public static int DiasSolicitacaoVencida { get { return 30; } }
        public static string BotFacebookLogin { get { return (string)(new System.Configuration.AppSettingsReader()).GetValue(FACEBOOK_BOT_LOGIN, typeof(string)); } }
        public static string BotFacebookSenha { get { return (string)(new System.Configuration.AppSettingsReader()).GetValue(FACEBOOK_BOT_SENHA, typeof(string)); } }
        public static string BotFacebookPage { get { return (string)(new System.Configuration.AppSettingsReader()).GetValue(FACEBOOK_BOT_PAGE, typeof(string)); } }
        public static string BotFacebookAppUrl { get { return string.Format("https://www.facebook.com/dialog/oauth?client_id={0}&redirect_uri={1}AccountCallback.htm&scope=" + Turba.BLL.Constantes.AppSettings.FacebookPermission + "&state=1", AppSettings.FacebookAppId, AppSettings.URLAcessoSite); } }
        public static string FacebookPermission
        {
            get
            {
                return string.Join(",", new string[] {
                    "email", "user_birthday"//, "publish_actions", "publish_stream", "manage_pages"
                }.Distinct().ToArray());
            }
        }

        public static string[] RespostasPadrao
        {
            get
            {
                return new string[]
                {
                    "Apoio",
                    "Critica",
                    "Sugestão"
                };
            }
        }

        public static string UsuarioCroc
        {
            get
            {
                try
                {
                    return (string)(new System.Configuration.AppSettingsReader()).GetValue(USUARIO_CROC, typeof(string));
                }
                catch
                {
                    return "";
                }
            }
        }

        public static string SenhaCroc
        {
            get
            {
                try
                {
                    return (string)(new System.Configuration.AppSettingsReader()).GetValue(SENHA_CROC, typeof(string));
                }
                catch
                {
                    return "";
                }
            }
        }

        public static string[] PaginasSemRealizarLogin
        {
            get
            {
                return new string[] { "reenviaremail.aspx", "recuperarsenha.aspx", "login.aspx", "comofunciona.aspx", "contato.aspx", "cadastrar.aspx", "detalhesolicitacao.aspx", "perilusuario.aspx", "perfilpolitico.aspx", "default.aspx" };
            }
        }

        public static string FacebookUsuarioToken
        {
            get
            {
                try
                {
                    return (string)(new System.Configuration.AppSettingsReader()).GetValue(FACEBOOK_USER_TOKEN, typeof(string));
                }
                catch (Exception ex)
                {
                    Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                    return "";
                }
            }
        }

        public static string CopiaOculta
        {
            get
            {
                try
                {
                    return (string)(new System.Configuration.AppSettingsReader()).GetValue(COPIA_OCULTA, typeof(string));
                }
                catch (Exception ex)
                {
                    Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                    return  "wandergontijo@gmail.com";
                }
            }
        }

        public static bool UtilizarValidacaoPorEmail
        {
            get
            {
                try
                {
                    return (bool)(new System.Configuration.AppSettingsReader()).GetValue(ATIVAR_VALIDACAO_POR_EMAIL, typeof(bool));
                }
                catch (Exception ex)
                {
                    Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                    return false;
                }
            }
        }

        public static int TempoCancelamentoSolicitacaoMinutos
        {
            get
            {
                try
                {
                    return (int)new System.Configuration.AppSettingsReader().GetValue(TEMPO_CANCELAMENTO_SOLICITACAO_MINUTOS, typeof(int));
                }
                catch
                {
                    return -1;
                }
            }
        }

        public static TimeSpan[] HoraEnvioSolicitacoesMeuInteresse
        {
            get
            {
                try
                {
                    string[] horas = ((string)new System.Configuration.AppSettingsReader().GetValue(HORA_ENVIO_SOLICITACOES_MEU_INTERESSE, typeof(string))).Split(';');
                    List<TimeSpan> listaHoras = new List<TimeSpan>();
                    for (int i = 0; i < horas.Length; i++)
                    {
                        if (!string.IsNullOrWhiteSpace(horas[i]))
                        {
                            try
                            {
                                listaHoras.Add(TimeSpan.Parse(horas[i].Trim()));
                            }
                            catch { }
                        }
                    }
                    return listaHoras.ToArray();
                }
                catch
                {
                    return null;
                }
            }
        }

        public static string EmailAbuso
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(EMAIL_ABUSO, typeof(string));
                }
                catch
                {
                    return "";
                }
            }
        }

        public static string EmailContato
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(EMAIL_CONTATO, typeof(string));
                }
                catch
                {
                    return "";
                }
            }
        }

        public static string TituloEmailErro
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(TITULO_EMAIL_ERRO, typeof(string));

                }
                catch
                {
                    return "";
                }
            }
        }

        public static string EmailErro
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(EMAIL_ERRO, typeof(string));
                }
                catch
                {
                    return "";
                }
            }
        }

        public static string URLAcessoSite
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(URL_ACESSO_SITE, typeof(string));
                }
                catch
                {
                    return "";
                }
            }
        }

        public static bool LogarTodosErros
        {
            get
            {
                try
                {
                    return (bool)new System.Configuration.AppSettingsReader().GetValue(LOGAR_TODOS_ERROS, typeof(bool));
                }
                catch
                {
                    return false;
                }
            }
        }

        public static int TempoConsiderarLogExceptionAntigoMeses
        {
            get
            {
                try
                {
                    return (int)new System.Configuration.AppSettingsReader().GetValue(TEMPO_CONSIDERAR_LOGEXCEPTION_ANTIGO_MESES, typeof(int));
                }
                catch
                {
                    return 6;
                }
            }
        }

        public static string DiretorioBaseCache
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(DIRETORIO_BASE_CACHE, typeof(string));
                }
                catch
                {
                    return "";
                }
            }
        }

        public static bool UtilizarCache
        {
            get
            {
                try
                {
                    return (bool)new System.Configuration.AppSettingsReader().GetValue(UTILIZAR_CACHE, typeof(bool));
                }
                catch
                {
                    return false;
                }
            }
        }

        public static string DiretorioBaseLog
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(DIRETORIO_BASE_LOG, typeof(string));
                }
                catch
                {
                    return "";
                }
            }
        }

        public static bool GravarLog
        {
            get
            {
                try
                {
                    return (bool)new System.Configuration.AppSettingsReader().GetValue(GRAVAR_LOG, typeof(bool));
                }
                catch
                {
                    return false;
                }
            }
        }

        public static int TempoRegeracaoCacheMinutos
        {
            get
            {
                try
                {
                    return (int)new System.Configuration.AppSettingsReader().GetValue(TEMPO_REGERACAO_CACHE_MINUTOS, typeof(int));
                }
                catch
                {
                    return 60;
                }
            }
        }

        public static int TempoRegeracaoCacheSearcharooMinutos
        {
            get
            {
                try
                {
                    return (int)new System.Configuration.AppSettingsReader().GetValue(TEMPO_REGERACAO_CACHE_SEARCHAROO_MINUTOS, typeof(int));
                }
                catch
                {
                    return 60;
                }
            }
        }

        public static bool UtilizarCompressaoArquivos
        {
            get
            {
                try
                {
                    return (bool)new System.Configuration.AppSettingsReader().GetValue(UTILIZAR_COMPRESSAO_ARQUIVOS, typeof(bool));
                }
                catch
                {
                    return false;
                }
            }
        }
        public static string FacebookAppPage
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(FACEBOOK_APP_PAGE, typeof(string));

                }
                catch
                {
                    return "";
                }
            }
        }
        public static string FacebookAppId
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(FACEBOOK_APP_ID, typeof(string));

                }
                catch
                {
                    return "";
                }
            }
        }
        public static string FacebookAppSecret
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(FACEBOOK_APP_SECRET, typeof(string));

                }
                catch
                {
                    return "";
                }
            }
        }

        public static string GoogleClientID
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(GOOGLE_CLIENT_ID, typeof(string));

                }
                catch
                {
                    return "";
                }
            }
        }

        public static string GoogleClientSecret
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(GOOGLE_CLIENT_SECRET, typeof(string));

                }
                catch
                {
                    return "";
                }
            }
        }

        public static string GoogleSimpleAPIAccess
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(GOOGLE_SIMPLE_API_ACCESS, typeof(string));

                }
                catch
                {
                    return "";
                }
            }
        }

        public static string GoogleEmail
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(GOOGLE_EMAIL, typeof(string));

                }
                catch
                {
                    return "";
                }
            }
        }

        public static string GoogleSenha
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(GOOGLE_SENHA, typeof(string));

                }
                catch
                {
                    return "";
                }
            }
        }

        public static string YoutubeDeveloperKey
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(YOUTUBE_DEVELOPER_KEY, typeof(string));

                }
                catch
                {
                    return "";
                }
            }
        }

        public static string YoutubeChannel
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(YOUTUBE_CHANNEL, typeof(string));

                }
                catch
                {
                    return "";
                }
            }
        }

        public static Turba.BLL.Utilitarios.Youtube.YoutubeCategory YoutubeCategory
        {
            get
            {
                try
                {
                    return (Turba.BLL.Utilitarios.Youtube.YoutubeCategory)Enum.Parse(typeof(Turba.BLL.Utilitarios.Youtube.YoutubeCategory), (string)new System.Configuration.AppSettingsReader().GetValue(YOUTUBE_CATEGORY, typeof(string)));
                }
                catch
                {
                    return Turba.BLL.Utilitarios.Youtube.YoutubeCategory.Nonprofit;
                }
            }
        }

        public static bool Desenvolvimento
        {
            get
            {
                try
                {
                    return (bool)new System.Configuration.AppSettingsReader().GetValue(DESENVOLVIMENTO, typeof(bool));

                }
                catch
                {
                    return false;
                }
            }
        }

        public static int TamanhoMaximoEmBytesArquivoUpload
        {
            get
            {
                try
                {
                    return (int)new System.Configuration.AppSettingsReader().GetValue(TAMANHO_MAXIMO_EM_BYTES_ARQUIVO_UPLOAD, typeof(int));

                }
                catch
                {
                    return -1;
                }
            }
        }

        public static string DiretorioBaseUpload
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(DIRETORIO_BASE_UPLOAD, typeof(string));
                }
                catch
                {
                    return "";
                }
            }
        }

        public static string DiretorioUploadTemporario
        {
            get
            {
                return DiretorioBaseUpload + "Temp/";
            }
        }


        public static string DiretorioImagensNoticia
        {
            get
            {
                return DiretorioBaseUpload + "Noticias/";
            }
        }

        public static string DiretorioImagensDestaque
        {
            get
            {
                return DiretorioBaseUpload + "Destaques/";
            }
        }

        public static string DiretorioImagensUsuario
        {
            get
            {
                return DiretorioBaseUpload + "Usuarios/{0}/";
            }
        }


        public static string DiretorioPastaSolicitacao
        {
            get
            {
                return DiretorioBaseUpload + "Solicitacao/";
            }
        }


        public static string DiretorioImagensSolicitacao
        {
            get
            {
                return DiretorioPastaSolicitacao + "{0}/Imagens/";
            }
        }

        public static string DiretorioDocumentosSolicitacao
        {
            get
            {
                return DiretorioPastaSolicitacao + "{0}/Documentos/";
            }
        }

        public static string DiretorioVideosSolicitacao
        {
            get
            {
                return DiretorioPastaSolicitacao + "{0}/Videos/";
            }
        }

        public static string[] ExtensaoImagem
        {
            get
            {
                try
                {
                    return ((string)new System.Configuration.AppSettingsReader().GetValue(EXTENSAO_IMAGEM, typeof(string))).Split(';').Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim().ToLower()).ToArray();

                }
                catch
                {
                    return new string[0];
                }
            }
        }

        public static string[] ExtensaoDocumento
        {
            get
            {
                try
                {
                    return ((string)new System.Configuration.AppSettingsReader().GetValue(EXTENSAO_DOCUMENTO, typeof(string))).Split(';').Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim().ToLower()).ToArray();
                }
                catch
                {
                    return new string[0];
                }
            }
        }

        public static string[] ExtensaoVideo
        {
            get
            {
                try
                {
                    return ((string)new System.Configuration.AppSettingsReader().GetValue(EXTENSAO_VIDEO, typeof(string))).Split(';').Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim().ToLower()).ToArray();
                }
                catch
                {
                    return new string[0];
                }
            }
        }

        public static string EnderecoFisicoTemplateEmail
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(ENDERECO_FISICO_TEMPLATE_EMAIL, typeof(string));
                }
                catch
                {
                    return "";
                }
            }
        }

        public static bool AtivaLoginSite
        {
            get
            {
                try
                {
                    return (bool)new System.Configuration.AppSettingsReader().GetValue(ATIVARLOGINSITE, typeof(bool));
                }
                catch
                {
                    return false;
                }
            }
        }


        public static string HostWCFSite 
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(HOSTWCFSITE, typeof(string));
                }
                catch
                {
                    return "localhost";
                }
            }

        }

        public static string ServicoCEP
        {
            get
            {
                try
                {
                    return (string)new System.Configuration.AppSettingsReader().GetValue(SERVICOCEP, typeof(string));
                }
                catch
                {
                    return "localhost";
                }
            }

        }

        public static bool EnvioAltomaticoEmailPrefeitura
        {
            get
            {
                try
                {
                    return (bool)new System.Configuration.AppSettingsReader().GetValue(ENVIOAUTOMATICOEMAILPREFEITURA, typeof(bool));
                }
                catch
                {
                    return false;
                }
            }
        }
       

    }
}

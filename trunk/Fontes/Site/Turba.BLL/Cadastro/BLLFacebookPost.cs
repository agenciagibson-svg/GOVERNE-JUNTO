using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Dynamic;
using Facebook;

namespace Turba.BLL.Cadastro
{
    public class BLLFacebookPost : AbstractBLLTurbaModel<Turba.DAO.FacebookPost_Tb>
    {
        private string Access_Token { get; set; }
        private static IList<Turba.DAO.FacebookPost_Tb> MensagensPublicar = null;
        private FacebookClient fbClient;

        static BLLFacebookPost()
        {
            MensagensPublicar = new List<Turba.DAO.FacebookPost_Tb>();
        }

        public BLLFacebookPost()
            : base()
        {
            if (string.IsNullOrWhiteSpace(this.Access_Token))
                this.Access_Token = this.Context.ConfigFacebook_Tb
                    .FirstOrDefault()
                    .DsAccessToken;
            this.fbClient = new FacebookClient(this.Access_Token);
        }

        public BLLFacebookPost(string accessToken)
            : base()
        {
            this.Access_Token = accessToken;
            this.fbClient = new FacebookClient(this.Access_Token);
        }

        public void PublicarMensagensFacebook()
        {
            lock (BLLFacebookPost.MensagensPublicar)
            {
                BLLFacebookPost.MensagensPublicar = GetMensagensNaoEnviadas();
                if (BLLFacebookPost.MensagensPublicar.Count > 0)
                {
                    try
                    {
                        Turba.DAO.Facebook.Me.Accounts accounts = fbClient.Get<Turba.DAO.Facebook.Me.Accounts>("me/accounts");
                        string defaultPageNamespace = Turba.BLL.Constantes
                            .AppSettings
                            .BotFacebookPage
                            .ToLower()
                            .Trim();

                        Turba.DAO.Facebook.Me.Data accData = accounts.data
                            .Where(p => p.name.ToLower().Trim().Equals(defaultPageNamespace))
                            .FirstOrDefault();
                        if (accData == null)
                            throw new Exception("Você não é administrador da página " + defaultPageNamespace);

                        //FacebookClient da página que irá publicar em seu mural
                        FacebookClient fbPageClient = new FacebookClient(accData.access_token);

                        foreach (Turba.DAO.FacebookPost_Tb fbPost in BLLFacebookPost.MensagensPublicar)
                        {
                            try
                            {
                                dynamic parametros = new ExpandoObject();
                                parametros.message = fbPost.DsMensagem;

                                if (!string.IsNullOrWhiteSpace(fbPost.DsCaption))
                                    parametros.caption = fbPost.DsCaption;

                                if (!string.IsNullOrWhiteSpace(fbPost.DsName))
                                    parametros.name = fbPost.DsName;

                                if (!string.IsNullOrWhiteSpace(fbPost.DsPicture))
                                    parametros.picture = fbPost.DsPicture;

                                if (!string.IsNullOrWhiteSpace(fbPost.DsDescription))
                                    parametros.description = fbPost.DsDescription;

                                if (!string.IsNullOrWhiteSpace(fbPost.DsLink))
                                    parametros.link = fbPost.DsLink;

                                dynamic resp = fbPageClient.Post(string.Format("{0}/feed", defaultPageNamespace), parametros);
                                if (resp.id != null)
                                    fbPost.DsIdRetornoFacebook = ((string)resp.id).PadRight(30, ' ').Substring(0, 30).Trim();

                                fbPost.DtPublicacao = DateTime.Now;
                                fbPost.FlPublicada = true;
                                Gravar(fbPost);
                            }
                            catch (Exception ex)
                            {
                                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    //    Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                    }
                }
            }
        }

        public void Criar(Turba.DAO.Solicitacao_Tb solicitacao, string mensagem, int idUsuario)
        {
            Turba.DAO.FacebookPost_Tb fbPost = new DAO.FacebookPost_Tb();
            fbPost.DsMensagem = mensagem;
            fbPost.DtCriacao = DateTime.Now;
            fbPost.FlPublicada = false;
            fbPost.IdUsuario = idUsuario;
            fbPost.DsLink = Turba.BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.DsUrlAmigavel;
            fbPost.DsCaption = fbPost.DsLink;
            fbPost.DsName = solicitacao.DsTituloSolicitacao;
            fbPost.DsPicture = new Turba.BLL.Solicitacao.BLLSolicitacao().GetFullHttpPathSolicitacao(solicitacao);
            Gravar(fbPost);
        }

        public void Criar(string mensagem, int idUsuario)
        {
            Turba.DAO.FacebookPost_Tb fbPost = new DAO.FacebookPost_Tb();
            fbPost.DsMensagem = mensagem;
            fbPost.DtCriacao = DateTime.Now;
            fbPost.FlPublicada = false;
            fbPost.IdUsuario = idUsuario;
            Gravar(fbPost);
        }

        public IList<Turba.DAO.FacebookPost_Tb> GetMensagensNaoEnviadas()
        {
            return this.Context.FacebookPost_Tb
                .Where(p => !p.FlPublicada)
                .ToList();
        }

        public IList<Turba.DAO.FacebookPost_Tb> GetMensagensPorUsuario(int idUsuario)
        {
            return this.Context.FacebookPost_Tb
                .Where(p => p.IdUsuario == idUsuario)
                .OrderBy(p => p.FlPublicada ? "1" : "0")
                .ToList();
        }

    }
}

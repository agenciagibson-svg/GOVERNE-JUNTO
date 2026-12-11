using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Autenticacao
{
    public class Usuario
    {
        private int idUsuario;
        public int IdUsuario { get { return idUsuario; } }

        private int? idUsuarioPolitico;
        public int? IdUsuarioPolitico
        {
            get { return idUsuarioPolitico; }
        }

        private Turba.BLL.Autenticacao.TipoLogin tipoLogin;
        public Turba.BLL.Autenticacao.TipoLogin TipoLogin { get { return tipoLogin; } }

        private Turba.BLL.Autenticacao.TipoUsuario tipoUsuario;
        public Turba.BLL.Autenticacao.TipoUsuario TipoUsuario
        {
            get
            {
                PopulaDadosUsuarioPrefeitura();
                return tipoUsuario;
            }
        }

        private string dsNome;
        public string DsNome { get { return dsNome; } }

        private string dsEmail;
        public string DsEmail { get { return dsEmail; } }

        private string dsHash;
        public string DsHash { get { return dsHash; } }

        private string dsImagem;
        public string DsImagem { get { return dsImagem; } }

        private DateTime? dtUltimoAcesso;
        public DateTime? DtUltimoAcesso { get { return dtUltimoAcesso; } }

        private DateTime dtUltimoAcessoPagina;
        public DateTime DtUltimoAcessoPagina { get { return dtUltimoAcessoPagina; } }

        private int qtAcesso;
        public int QtAcesso { get { return qtAcesso; } }

        private bool forcarLogout;
        public bool ForcarLogout
        {
            get { return forcarLogout; }
            internal set { forcarLogout = value; }
        }

        private bool flFormularioPreenchido;
        public bool FlFormularioPreenchido
        {
            get { return flFormularioPreenchido; }
            set { flFormularioPreenchido = value; }
        }

        private bool flAlterarSenha;
        public bool FlAlterarSenha
        {
            get { return flAlterarSenha; }
            set { flAlterarSenha = value; }
        }

        private bool flEmailConfirmado;
        public bool FlEmailConfirmado
        {
            get { return flEmailConfirmado; }
            set { flEmailConfirmado = value; }
        }

        private int idCidade;
        public int IdCidade
        {
            get { return idCidade; }
            set { idCidade = value; }
        }

        private int? idPrefeitura;
        public int? IdPrefeitura
        {
            get
            {
                PopulaDadosUsuarioPrefeitura();
                return idPrefeitura;
            }
        }

        private string nomePrefeitura;
        public string NomePrefeitura
        {
            get
            {
                PopulaDadosUsuarioPrefeitura();
                return nomePrefeitura;
            }
        }

        private int? idCidadePrefeitura;
        public int? IdCidadePrefeitura
        {
            get
            {
                PopulaDadosUsuarioPrefeitura();
                return idCidadePrefeitura;
            }
        }

        private string nomeCidadePrefeitura;
        public string NomeCidadePrefeitura
        {
            get
            {
                PopulaDadosUsuarioPrefeitura();

                return nomeCidadePrefeitura;
            }
        }

        private int? idUsuarioPoliticoAssessor;
        public int? IdUsuarioPoliticoAssessor
        {
            get { return this.idUsuarioPoliticoAssessor; }
        }

        private string dsNomeUsuarioPoliticoAssessor;
        public string DsNomeUsuarioPoliticoAssessor
        {
            get { return this.dsNomeUsuarioPoliticoAssessor; }
        }

        public static Usuario UsuarioAtual
        {
            get
            {
                if (System.Web.HttpContext.Current != null)
                {
                    Usuario usuario = System.Web.HttpContext.Current.Items[Constantes.HttpContextVariable.USUARIO_LOGADO] as Usuario;
                    if (usuario == null)
                    {
                        Turba.BLL.Autenticacao.BLLUsuarioPersistencia.TryAutoLogin();
                        usuario = System.Web.HttpContext.Current.Items[Constantes.HttpContextVariable.USUARIO_LOGADO] as Usuario;
                    }

                    return usuario;
                }
                else
                    return null;
            }
            private set
            {
                if (System.Web.HttpContext.Current != null)
                {
                    if (value == null)
                        System.Web.HttpContext.Current.Items.Remove(Constantes.HttpContextVariable.USUARIO_LOGADO);
                    else
                        System.Web.HttpContext.Current.Items[Constantes.HttpContextVariable.USUARIO_LOGADO] = value;
                }
            }
        }
        private DateTime dtCadastro;
        public DateTime DtCadastro { get { return this.dtCadastro; } }
        private Usuario()
        {
        }

        private Usuario(Usuario_Tb usuario, DateTime? dtUltimoAcesso, int qtAcesso)
        {
            this.idUsuario = usuario.IdUsuario;
            switch (usuario.FlTipoUsuario[0])
            {
                case 'C': this.tipoUsuario = Autenticacao.TipoUsuario.Comum; break;
                case 'P': this.tipoUsuario = Autenticacao.TipoUsuario.UsuarioPrefeitura; break;
                case 'A': this.tipoUsuario = Autenticacao.TipoUsuario.Administrador; break;
                case 'V': this.tipoUsuario = Autenticacao.TipoUsuario.Politico; break;
                case 'S': this.tipoUsuario = Autenticacao.TipoUsuario.Assessor; break;
                case 'G': this.tipoUsuario = Autenticacao.TipoUsuario.ChefeGabinete; break;
                case 'M': this.tipoUsuario = Autenticacao.TipoUsuario.Master; break;
                       
                default: throw new Exception("Tipo de usuário \"" + usuario.FlTipoUsuario[0] + "\" não tratado.");
            }

            this.dsNome = usuario.DsNome;
            this.dsEmail = usuario.DsEmail;
            this.idCidade = usuario.IdCidade.Value;
            this.dtUltimoAcesso = dtUltimoAcesso;
            this.dtUltimoAcessoPagina = DateTime.Now;
            this.dtCadastro = usuario.DtCadastro.Value;
            this.qtAcesso = qtAcesso;
            this.forcarLogout = false;
            this.flAlterarSenha = usuario.FlForcarAlterarSenha == null || usuario.FlForcarAlterarSenha.Value || usuario.DtUltimaAlteracaoSenha == null || DateTime.Now.Subtract(usuario.DtUltimaAlteracaoSenha.Value).TotalDays > BLLUsuarioPersistencia.QUANTIDADE_DIA_MAXIMO_SEM_ALTERAR_SENHA;
            this.flFormularioPreenchido = usuario.FlFormularioPreenchido.Value;
            this.tipoLogin = (Turba.BLL.Autenticacao.TipoLogin)usuario.FlTipoLogin;
            this.dsHash = usuario.DsHash;
            this.flEmailConfirmado = usuario.FlEmailConfirmado.Value;
            this.dsImagem = usuario.DsPathImagem;
            this.idUsuarioPoliticoAssessor = usuario.IdUsuarioPoliticoAssessor;
            this.dsNomeUsuarioPoliticoAssessor = (usuario.UsuarioPolitico_Tb_Assessor != null ? usuario.UsuarioPolitico_Tb_Assessor.Usuario_Tb.DsNome : null);
            if (this.tipoUsuario == Autenticacao.TipoUsuario.Politico)
                this.idUsuarioPolitico = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetByIdUsuario(usuario.IdUsuario).IdUsuarioPolitico;

            if (System.Web.HttpContext.Current != null)
            {
                UsuarioAtual = this;

                System.Web.HttpCookie cookie;

                #region Cookie Login

                //if (System.Web.HttpContext.Current.Response.Cookies["login"] != null)
                //    cookie = System.Web.HttpContext.Current.Response.Cookies["login"];
                //else
                //{
                cookie = new System.Web.HttpCookie("login");
                System.Web.HttpContext.Current.Response.Cookies.Add(cookie);
                //}
                cookie.Expires = usuario.DtExpiracaoAcesso.Value;
                cookie.HttpOnly = true;
                cookie.Values.Clear();
                if (this.TipoLogin == Autenticacao.TipoLogin.Turba)
                    cookie.Values.Add("codigo", usuario.IdUsuario.ToString());
                else if (this.TipoLogin == Autenticacao.TipoLogin.Facebook)
                    cookie.Values.Add("codigo", usuario.IdFacebook);
                else if (this.TipoLogin == Autenticacao.TipoLogin.GoogleAccount)
                    cookie.Values.Add("codigo", usuario.IdGoogleAccount);
                cookie.Values.Add("tipoLogin", usuario.FlTipoLogin.ToString());
                cookie.Values.Add("hash", usuario.DsHash);

                #endregion
            }
        }

        private void PopulaDadosUsuarioPrefeitura()
        {
            if (this.tipoUsuario == Autenticacao.TipoUsuario.UsuarioPrefeitura && this.idPrefeitura == null)
            {
                UsuarioPrefeitura_Tb usuarioPrefeituraTb = new Cadastro.BLLUsuarioPrefeitura().BuscarUsuarioPrefeituraPorIDUsuario(this.IdUsuario);
                if (usuarioPrefeituraTb == null)
                    this.tipoUsuario = Autenticacao.TipoUsuario.Comum;
                else
                {
                    this.idPrefeitura = usuarioPrefeituraTb.IdPrefeitura;
                    this.nomePrefeitura = usuarioPrefeituraTb.Prefeitura_Tb.DsNome;
                    this.idCidadePrefeitura = usuarioPrefeituraTb.Prefeitura_Tb.IdCidade;
                    this.nomeCidadePrefeitura = usuarioPrefeituraTb.Prefeitura_Tb.Cidade_Tb.DsNome + "/" + usuarioPrefeituraTb.Prefeitura_Tb.Cidade_Tb.UF_Tb.CdUF;
                }
            }
        }

        internal static Usuario CriarUsuario(Usuario_Tb usuario, DateTime? dtUltimoAcesso, int qtAcesso)
        {
            return new Usuario(usuario, dtUltimoAcesso, qtAcesso);
        }

        public void Deslogar()
        {
            Deslogar(this);
        }

        public static void Deslogar(Usuario usuario)
        {
            if (System.Web.HttpContext.Current != null)
            {
                bool usuarioAtual = Usuario.UsuarioAtual == usuario;
                Usuario.UsuarioAtual = null;
                SessionController.AbstractSessionController.ClearAllSessions();
                if (usuarioAtual)
                {
                    if (System.Web.HttpContext.Current.Response.Cookies["login"] != null)
                        System.Web.HttpContext.Current.Response.Cookies["login"].Expires = DateTime.Now.AddYears(-1);
                    if (System.Web.HttpContext.Current.Request.Cookies["login"] != null)
                        System.Web.HttpContext.Current.Request.Cookies["login"].Expires = DateTime.Now.AddYears(-1);

                    System.Web.HttpContext.Current.Session.Clear();
                    System.Web.HttpContext.Current.Session.Abandon();
                }
            }
        }

    }
}

using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;

namespace Turba.BLL.Autorizacao
{
    public class FormBase : System.Web.UI.Page
    {
        /// <summary>
        /// Sobrecarga do método Load para realizar validação de login.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnLoad(EventArgs e)
        {
            if (!IsPostBack && Request.QueryString["MENU"] == "OK")
                SessionController.AbstractSessionController.ClearAllSessions();

            if (Autenticacao.Usuario.UsuarioAtual == null || Autenticacao.Usuario.UsuarioAtual.ForcarLogout)
                Response.Redirect(Constantes.Pagina.LOGIN_AREA_RESTRITA);

            Verificacoes();

            base.OnLoad(e);

            PrevenirCache();
        }

        public void Verificacoes()
        {
            throw new NotImplementedException();

            //if (BLL.Autenticacao.Usuario.UsuarioAtual.FlAlterarSenha && !System.Web.HttpContext.Current.Request.Url.ToString().Contains(Constantes.Pagina.ALTERAR_SENHA.Split('/')[Constantes.Pagina.ALTERAR_SENHA.Split('/').Length - 1]))
            //    System.Web.HttpContext.Current.Response.Redirect(Constantes.Pagina.ALTERAR_SENHA);
            //else if (!System.Web.HttpContext.Current.Request.Url.ToString().Contains(Constantes.Pagina.ALTERAR_SENHA.Split('/')[Constantes.Pagina.ALTERAR_SENHA.Split('/').Length - 1]))
            //if (!BLL.Autenticacao.Usuario.UsuarioAtual.FlFormularioPreenchido && !System.Web.HttpContext.Current.Request.Url.ToString().Contains(Constantes.Pagina.CONFIRMAR_CADASTRO.Split('/')[Constantes.Pagina.CONFIRMAR_CADASTRO.Split('/').Length - 1]))
            //    System.Web.HttpContext.Current.Response.Redirect(Constantes.Pagina.CONFIRMAR_CADASTRO);
        }

        /// <summary>
        /// Método para previnir o cache da página pelo brownser.
        /// </summary>
        /// Criado por Alan Lopes Melo em 20/07/2012
        private void PrevenirCache()
        {
            Response.ExpiresAbsolute = new DateTime(1980, 1, 1);
            Response.AddHeader("cache-control", "no-store, must-revalidate, private");
            Response.AddHeader("Pragma", "no-cache");
        }

        /// <summary>
        /// Método de tratamento de erro quando ocorrer algum erro não tratado na página.
        /// </summary>
        /// <param name="e">Argumento do evento.</param>
        /// Criado por Alan Lopes Melo em 20/07/2012
        protected override void OnError(EventArgs e)
        {
            //GMSolucoes.Gestao.Negocios.Utilitarios.Erro.TratarErro(this.Server.GetLastError(), this.GetUpdatePanel());
            //base.OnError(e);
        }

        /// <summary>
        /// Preenche o label referente ao nome da tela
        /// </summary>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public virtual string NomeTela
        {
            get
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Preenchel label referente ao rastro de pão da tela
        /// </summary>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public virtual string RastroPao
        {
            get
            {
                return string.Empty;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ConfirmarAlteracaoEmail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["email"] != null && Request.QueryString["novoEmail"] != null && Request.QueryString["token"] != null)
        {
            string email = Request.QueryString["email"].ToString();
            string novoEmail = Request.QueryString["novoEmail"].ToString();
            string token = Request.QueryString["token"];

            try
            {
                using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
                {
                    Turba.DAO.Usuario_Tb usuarioTb = bllUsuario.GetByTokenAlteracaoEmail(token);
                    if (usuarioTb.DsEmail != email || usuarioTb.DsEmailAlteracao != novoEmail)
                    {
                        ltrMsg.Text = "Dados informados não são válidos.";
                    }
                    else
                    {
                        usuarioTb.DsEmail = usuarioTb.DsEmailAlteracao;
                        usuarioTb.DsEmailAlteracao = null;
                        usuarioTb.DsTokenAlteracaoEmail = null;
                        bllUsuario.Gravar(usuarioTb);
                        ltrMsg.Text = "E-mail alterado com sucesso.";
                    }
                }
            }
            catch
            {
                ltrMsg.Text = "Token inválido.";
            }

        }
        else
        {
            Response.Redirect("~/Default.aspx");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CadastrarGrupo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int idGrupo = 0;
        if (Request.QueryString["id"] != null && Request.QueryString["id"].ToString() != "")
        {
            if (Int32.TryParse(Request.QueryString["id"].ToString(), out idGrupo))
            {
                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "IdGrupo", "var idGrupo = " + idGrupo.ToString() + ";", true);

                txtNomeGrupo.Value = new Turba.BLL.Eleitor.BLLGrupoEleitor().GetById(idGrupo).DsNome;

            }
            else
            {
                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "IdGrupo", "var idGrupo = null;", true);
            }
        }
        else
        {
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "IdGrupo", "var idGrupo = null;", true);
        }
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string Salvar(int? idGrupo, string dsNome)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            return "Apenas usuários logados podem realizar esta ação.";
        if (!(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Master
            || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Assessor
            || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico))
        {
            return "Você não tem permissão para realizar esta ação.";
        }

        using (Turba.BLL.Eleitor.BLLGrupoEleitor bllGrupo = new Turba.BLL.Eleitor.BLLGrupoEleitor())
        {
            Turba.DAO.GruposEleitor_Tb grupo = null;
            if (idGrupo != null)
            {
                grupo = bllGrupo.GetById(idGrupo.Value);
            }
            else
            {
                grupo = new Turba.DAO.GruposEleitor_Tb();
                grupo.DtCriacao = DateTime.Now;
                grupo.IdUsuarioCriacao = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;

                if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Assessor || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico)
                {
                    if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico)
                        grupo.IdUsuarioPolitico = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico.Value;
                    else if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Assessor)
                        grupo.IdUsuarioPolitico = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPoliticoAssessor.Value;
                    else
                        return "Apenas vereadores e assessores podem criar grupos.";
                }
                else
                    return "Apenas vereadores e assessores podem criar grupos.";
            }
            grupo.DsNome = dsNome;
            try
            {
                bllGrupo.Gravar(grupo);
                return "";
            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                return ex.InnerException
                    .Message;
            }
        }

    }

}

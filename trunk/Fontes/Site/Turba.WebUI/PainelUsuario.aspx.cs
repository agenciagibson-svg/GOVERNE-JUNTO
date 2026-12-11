using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PainelUsuario : System.Web.UI.Page, IHttpHandler
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack){

            //Verifica se o usuário esta logado
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            {
                Response.Redirect("~/Default.aspx");
            }

            Turba.DAO.Usuario_Tb usuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);

            IList<Turba.DAO.AreaInteresse_Tb> areaInteresse = new Turba.BLL.Cadastro.BLLAreaInteresse().GetAllporUsuario(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);
            //Regra: Caso algum dos campos complementares não forem preenchidos direcionar para complemento de cadastro.
            // Não possui pelo menos uma área de interesse
            Boolean dadosIncompletos = false;

            if (usuario.DsNome == null || usuario.CdUF == null || usuario.Cidade_Tb == null || usuario.DtNascimento == null || usuario.Bairro_Tb == null || usuario.DsEmail == null || areaInteresse.Count() == 0)
            {
                btnCadastro.Visible = usuario.DsNome == null || usuario.DtNascimento == null || usuario.DsEmail == null;

                btMinhasSolicicitacoes.Visible = !string.IsNullOrWhiteSpace(usuario.DsEmail) &&
                                                 !string.IsNullOrWhiteSpace(usuario.DsNome);
                                                 
                btnAreaInteresse.Visible = areaInteresse.Count() == 0;

                     
                dadosIncompletos = true;
            }
           
            if (!dadosIncompletos) {
                Response.Redirect("MinhasSolicitacoes.aspx");
            }

        }
    }
}
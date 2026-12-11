using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Turba.DAO;

public partial class MapaAssessores : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Politico)
            Response.Redirect("~/Default.aspx");

        int idAssessor = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico.Value;
        IList<UsuarioCompleto> assessores = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia()
            .GetAssessores(idAssessor)
            .Where(p => p.VrLongitude != null && p.VrLatitude != null)
            .ToList();

        using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
        {
            ddlAssessor.Items.Clear();
            ddlAssessor.DataSource = bllUsuario.GetAssessores(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico.Value);
            ddlAssessor.DataTextField = "DsNome";
            ddlAssessor.DataValueField = "IdUsuario";
            ddlAssessor.DataBind();
            ddlAssessor.Items.Insert(0, new ListItem("Nenhum", ""));
        }

        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Markers", "var usuario = " + new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(assessores) + ";", true);
    }
}
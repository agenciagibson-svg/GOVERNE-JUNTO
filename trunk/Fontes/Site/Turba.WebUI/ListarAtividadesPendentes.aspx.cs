using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class ListarAtividadesPendentes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
            Response.Redirect("~/Default.aspx");
        int idUsuario = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
        rptAtividades.DataSource = new Turba.BLL.Solicitacao.BLLUsuarioAtividade().GetAtividadesPendenteResposta(idUsuario);
        rptAtividades.DataBind();
    }

    public void rptAtividades_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Turba.DAO.UsuarioAtividade_Tb atividade = (Turba.DAO.UsuarioAtividade_Tb)e.Item.DataItem;
            HtmlButton btnAceitar = (HtmlButton)e.Item.FindControl("btnAceitar");
            HtmlButton btnRejeitar = (HtmlButton)e.Item.FindControl("btnRejeitar");
            btnAceitar.Attributes.Add("onclick", "AtualizarAtividade(" + atividade.IdUsuarioAtividade.ToString() + ", 2, this);");
            btnRejeitar.Attributes.Add("onclick", "AtualizarAtividade(" + atividade.IdUsuarioAtividade.ToString() + ", 3, this);");
        }
    }

}
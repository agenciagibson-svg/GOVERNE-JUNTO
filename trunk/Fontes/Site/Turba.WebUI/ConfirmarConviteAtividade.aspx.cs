using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ConfirmarConviteAtividade : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int idConvite = 0;
        if (Request.QueryString["id"] != null && Request.QueryString["aceite"] != null && Int32.TryParse(Request.QueryString["id"].ToString(), out idConvite))
        {
            bool aceite = Request.QueryString["aceite"].ToString() == "s" ? true : false;
            using (Turba.BLL.Solicitacao.BLLAtividadeConvite bllConvite = new Turba.BLL.Solicitacao.BLLAtividadeConvite())
            {
                Turba.DAO.AtividadeConviteExterno_Tb convite = bllConvite.GetById(idConvite);
                convite.FlConviteAceito = aceite;
                try
                {
                    bllConvite.Gravar(convite);
                }
                catch (Exception ex)
                {
                    Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                }
                finally
                {
                    Response.Redirect("~/Default.aspx");
                }
            }
        }

        //Response.Redirect("~/Default");
    }
}
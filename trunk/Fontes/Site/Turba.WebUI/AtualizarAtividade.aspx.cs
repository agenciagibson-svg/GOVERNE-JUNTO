using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AtualizarAtividade : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["hash"] == null)
            Response.Redirect("~/Default.aspx");
        
        if (Request.QueryString["opcao"] == null)
            Response.Redirect("~/Default.aspx");

        int iOpcao = 0;
        if (!Int32.TryParse(Request.QueryString["opcao"].ToString(), out iOpcao))
            Response.Redirect("~/Default.aspx");
        string hash = Request.QueryString["hash"].ToString();

        using (Turba.BLL.Solicitacao.BLLUsuarioAtividade bllUsuarioAtividade = new Turba.BLL.Solicitacao.BLLUsuarioAtividade())
        {
            Turba.DAO.UsuarioAtividade_Tb atividade = bllUsuarioAtividade.GetByHash(hash);
            if (atividade == null)
                Response.Redirect("~/Default.aspx");
            atividade.FlStatusAtividade = (short)iOpcao;
            bllUsuarioAtividade.Gravar(atividade);
            Response.Redirect("~/Calendario.aspx");
        }
    }
}
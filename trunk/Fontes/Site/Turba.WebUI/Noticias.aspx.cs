using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Noticias : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            using (Turba.BLL.Cadastro.BLLNoticia bllNoticia = new Turba.BLL.Cadastro.BLLNoticia())
            {
                WebControlBind.TotalRegistros = bllNoticia.GetQuantityByName(Request["nome"]);
                ltrQtdRegistros.Text = WebControlBind.TotalRegistros.ToString();
                ltrTextoBusca.Text = Request["nome"] == null ? "" : " para o termo: <strong>" + Request["nome"] + "</strong>";
                IList<Turba.BLL.Cadastro.BLLNoticia.NoticiaPreview> noticiaList = bllNoticia.GetPreviewByName(Request["nome"], WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
                WebControlBind.RepeaterBind<Turba.BLL.Cadastro.BLLNoticia.NoticiaPreview>(rptGrid, noticiaList);
            }
        }
    }
}
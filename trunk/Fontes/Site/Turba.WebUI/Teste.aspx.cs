using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Turba.DAO;

public partial class Teste : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string html = Turba.BLL.Utilitarios.Utilitario.GerarHTMLPagina("Template/EmailTreinamento.aspx", "id=12");
        Response.Write(html);
        Response.End();
    }
}
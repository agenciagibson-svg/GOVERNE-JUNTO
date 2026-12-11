using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Includes_CidadeUsuario : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rptCidades.DataSource = new Turba.BLL.Cadastro.BLLCidade().GetAllAtivos();
            rptCidades.DataBind();
        }
    }
}
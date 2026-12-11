using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// WebUsercontrol
/// </summary>
/// <returns>Databind com a Lista com os estados</returns>
/// Criado por Renato Caixeta Amâncio em 08/04/2012
/// 
public partial class Includes_EstadoUsuario : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rptEstados.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAll();
            rptEstados.DataBind();
        }
    }
}
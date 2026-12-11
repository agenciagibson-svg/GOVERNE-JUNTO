using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class autoriza : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            if ((txtUsuario.Attributes["value"].ToString() == "admin") &&
                (txtSenha.Attributes["value"].ToString() == "admin2099"))
            {
                Session["usuario"] = "admin";
                Session["senha"] = "admin2099";
                Response.Redirect("default.aspx");
            }
            else
            {
                Session["usuario"] = null;
                Session["senha"] = null;
                ClientScript.RegisterClientScriptBlock(typeof(string), string.Empty, "window.alert(\"" + "Usuario e senha incorretos" + "\");", true);

            }

        }

    }
}
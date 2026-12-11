using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Turba.BLL.Constantes;
public partial class RedirectLoginFacebook : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Redirect("https://www.facebook.com/dialog/oauth?client_id=" + AppSettings.FacebookAppId + "&redirect_uri=" + AppSettings.URLAcessoSite
            + "AccountCallback.htm&scope="+Turba.BLL.Constantes.AppSettings.FacebookPermission+"&state=1,1");
    }
}
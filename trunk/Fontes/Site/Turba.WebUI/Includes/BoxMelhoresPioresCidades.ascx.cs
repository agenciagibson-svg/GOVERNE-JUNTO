using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Includes_BoxMelhoresPioresCidades : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Turba.BLL.Performance.Cache.FileCacheControler.DeveExecutarPageLoad(this))
            return;
    }

    protected override void Render(HtmlTextWriter writer)
    {
        Turba.BLL.Performance.Cache.FileCacheControler.VerificarFileCacheControlRender(this, writer, base.Render);
    }
}
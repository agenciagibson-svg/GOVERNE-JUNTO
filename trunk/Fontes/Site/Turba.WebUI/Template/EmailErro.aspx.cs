using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class Template_EmailErro : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string texto = "";

        if (!string.IsNullOrWhiteSpace(Turba.SessionController.LogExceptionSession.LogException.DsMensagem) )
            texto +="Mensagem = " + Turba.SessionController.LogExceptionSession.LogException.DsMensagem + '\n'+'\r';

        if (!string.IsNullOrWhiteSpace(Turba.SessionController.LogExceptionSession.LogException.DsInnerException) )
            texto += "InnerException = " + Turba.SessionController.LogExceptionSession.LogException.DsInnerException + '\n' + '\r';

        if (!string.IsNullOrWhiteSpace(Turba.SessionController.LogExceptionSession.LogException.DsStackTrace))
            texto += "StackTrace = " + Turba.SessionController.LogExceptionSession.LogException.DsStackTrace + '\n' + '\r';

        if (!string.IsNullOrWhiteSpace(Turba.SessionController.LogExceptionSession.LogException.DsQueryString))
            texto += "QueryString = " + Turba.SessionController.LogExceptionSession.LogException.DsQueryString + '\n' + '\r';       
        

        ltrNome.Text = texto;

        

        ((ITemplateMaster)this.Master).TituloEmail = "Erro Sistema";
    }
}
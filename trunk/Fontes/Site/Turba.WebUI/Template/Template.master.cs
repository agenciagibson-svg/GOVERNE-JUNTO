using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Turba.BLL.Constantes;

public partial class Template_Template : System.Web.UI.MasterPage, ITemplateMaster
{
    protected void Page_Load(object sender, EventArgs e)
    {
        #region DEFINE OS CAMINHOS BÁSICOS
        imgLogoGoverne.Src = AppSettings.URLAcessoSite + "Images/logo_governe.jpg";
        lnkGoverne.HRef = AppSettings.URLAcessoSite;
        imgBgHeader.Src = AppSettings.URLAcessoSite + "Images/bg_header.jpg";
        imgBgContentLeft.Src = AppSettings.URLAcessoSite + "Images/bg_content-left.jpg";
        imgBgContentRight.Src = AppSettings.URLAcessoSite + "Images/bg_content-right.jpg";
        lnkGoverneHome.HRef = AppSettings.URLAcessoSite + "";
        lnkGoverneCadastrar.HRef = AppSettings.URLAcessoSite + "Cadastrar.aspx";
        lnkGoverneComoFunciona.HRef = AppSettings.URLAcessoSite + "ComoFunciona.aspx";
        lnkGoverneContato.HRef = AppSettings.URLAcessoSite + "Contato.aspx";
        #endregion
    }

    public string TituloEmail
    {
        get
        {
            return ltrTituloEmail.Text;
        }
        set
        {
            ltrTituloEmail.Text = value;
        }
    }
}

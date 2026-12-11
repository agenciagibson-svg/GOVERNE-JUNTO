using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ListarEleitores : FormBase, IHttpHandler, IPaginaPesquisa
{
    protected void Page_Load(object sender, EventArgs e)
    {
        #region SUMIU
        int idGrupo = 0;
        bool temCookie = false;
        if (Request.QueryString["gid"] != null && Request.QueryString["gid"].ToString() != "" && Int32.TryParse(Request.QueryString["gid"].ToString(), out idGrupo))
        {
            HttpCookie cookieIdGrupo = new HttpCookie("cookieIdGrupo");
            cookieIdGrupo.Value = idGrupo.ToString();
            Response.Cookies.Add(cookieIdGrupo);
            temCookie = true;
        }
        if (!temCookie && Request.Cookies["cookieIdGrupo"] != null)
        {
            temCookie = true;
            idGrupo = Convert.ToInt32(Request.Cookies["cookieIdGrupo"].Value);
        }

        if (temCookie && idGrupo > 0)
        {
            ltrGid.Text = idGrupo.ToString();
            Turba.DAO.GruposEleitor_Tb grupo = new Turba.BLL.Eleitor.BLLGrupoEleitor().GetById(idGrupo);
            ltrNomeGrupo.Text = grupo.DsNome;
        }
        else
        {
            Response.Redirect("~/ListarGrupos.aspx");
        }
        #endregion
    }

    private bool PopularDropDownListOrdernacao(System.Web.UI.WebControls.DropDownList dropDownList)
    {
        dropDownList.Items.Clear();

        dropDownList.Items.Add(new ListItem("E-mail (Crescente)", Turba.BLL.Eleitor.BLLEleitor.OrdemEleitores.EmailC.ToString()));
        dropDownList.Items.Add(new ListItem("E-mail (Decrescente)", Turba.BLL.Eleitor.BLLEleitor.OrdemEleitores.EmailD.ToString()));

        dropDownList.Items.Add(new ListItem("ID (Crescente)", Turba.BLL.Eleitor.BLLEleitor.OrdemEleitores.IdC.ToString()));
        dropDownList.Items.Add(new ListItem("ID (Decrescente)", Turba.BLL.Eleitor.BLLEleitor.OrdemEleitores.IdD.ToString()));

        dropDownList.Items.Add(new ListItem("Nome (Crescente)", Turba.BLL.Eleitor.BLLEleitor.OrdemEleitores.NomeC.ToString()));
        dropDownList.Items.Add(new ListItem("Nome (Decrescente)", Turba.BLL.Eleitor.BLLEleitor.OrdemEleitores.NomeD.ToString()));

        dropDownList.Items.Add(new ListItem("Nenhum", Turba.BLL.Eleitor.BLLEleitor.OrdemEleitores.Nenhum.ToString()));

        return true;
    }

    public Repeater PopularGrid()
    {
        int? idEleitor = (Request.QueryString["idEleitor"] != null && Request.QueryString["idEleitor"].ToString() != "" ? (int?)Convert.ToInt32(Request.QueryString["idEleitor"].ToString()) : null);
        string dsNome = (Request.QueryString["nome"] != null && Request.QueryString["nome"].ToString() != "" ? Request.QueryString["nome"].ToString() : null);
        string dsEmail = (Request.QueryString["email"] != null && Request.QueryString["email"].ToString() != "" ? Request.QueryString["email"].ToString() : null);
        DateTime? dtNascimento = null;
        Turba.BLL.Eleitor.BLLEleitor.OrdemEleitores ordem = (Request.QueryString["order"] != null && Request.QueryString["order"].ToString() != "" ? (Turba.BLL.Eleitor.BLLEleitor.OrdemEleitores)Enum.Parse(typeof(Turba.BLL.Eleitor.BLLEleitor.OrdemEleitores), Request.QueryString["order"].ToString()) : Turba.BLL.Eleitor.BLLEleitor.OrdemEleitores.Nenhum);

        using (Turba.BLL.Eleitor.BLLEleitor bllEleitor = new Turba.BLL.Eleitor.BLLEleitor())
        {
            WebControlBind.TotalRegistros = bllEleitor.GetQuantityListagemEleitor(idEleitor, dsNome, dsEmail, dtNascimento, ordem);
            IList<Turba.DAO.Eleitor_Tb> lista = bllEleitor.GetListagemEleitor(idEleitor, dsNome, dsEmail, dtNascimento, ordem, WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
            WebControlBind.RepeaterBind<Turba.DAO.Eleitor_Tb>(rptGrid, lista, WebControlBind.PaginaAtual, WebControlBind.QtdRegistrosPagina, WebControlBind.TotalRegistros, null, PopularDropDownListOrdernacao, null);
        }

        return rptGrid;
    }

}
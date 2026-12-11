using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ListarConhecimentos : FormBase, IHttpHandler, IPaginaPesquisa
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrListarNoticiasJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/ListarNoticias.js")).LastWriteTime.Ticks.ToString();
       
        if (!IsPostBack)
        {
            //Verifico permissão de acesso (JUST ADMIN)
            //if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Administrador)
            //    Response.Redirect("~/Default.aspx");

            PopulaDropDownListCidadesComNoticia();
        }
    }

    private void PopulaDropDownListCidadesComNoticia()
    {
        ddlCidade.Items.Clear();
        Turba.BLL.Cadastro.BLLNoticia bllNoticia = new Turba.BLL.Cadastro.BLLNoticia();
        IList<Turba.DAO.Cidade_Tb> cidadesQuePossuemNoticias = bllNoticia.GetCidadesComNoticia();
        ddlCidade.DataSource = cidadesQuePossuemNoticias;
        ddlCidade.DataTextField = "DsNome";
        ddlCidade.DataValueField = "IdCidade";
        ddlCidade.DataBind();
        ddlCidade.Items.Insert(0, new ListItem("Todas", ""));
    }

    private bool PopularDropDownListOrdernacao(System.Web.UI.WebControls.DropDownList dropDownList)
    {
        dropDownList.Items.Clear();
        dropDownList.Items.Add(new ListItem("ID (crescente)", Turba.BLL.Cadastro.TipoOrdenacaoNoticia.IdC.ToString()));
        dropDownList.Items.Add(new ListItem("ID (decrescente)", Turba.BLL.Cadastro.TipoOrdenacaoNoticia.IdD.ToString()));
        dropDownList.Items.Add(new ListItem("Titulo (crescente)", Turba.BLL.Cadastro.TipoOrdenacaoNoticia.TituloC.ToString()));
        dropDownList.Items.Add(new ListItem("Titulo (decrescente)", Turba.BLL.Cadastro.TipoOrdenacaoNoticia.TituloD.ToString()));
        dropDownList.Items.Add(new ListItem("Cidade (crescente)", Turba.BLL.Cadastro.TipoOrdenacaoNoticia.CidadeC.ToString()));
        dropDownList.Items.Add(new ListItem("Cidade (decrescente)", Turba.BLL.Cadastro.TipoOrdenacaoNoticia.CidadeD.ToString()));
        dropDownList.Items.Add(new ListItem("Cadastro (crescente)", Turba.BLL.Cadastro.TipoOrdenacaoNoticia.CadastroC.ToString()));
        dropDownList.Items.Add(new ListItem("Cadastro (decrescente)", Turba.BLL.Cadastro.TipoOrdenacaoNoticia.CadastroD.ToString()));
        return true;
    }

    public Repeater PopularGrid()
    {

        #region DEFINE OS PARAMETROS DO FILTRO
        //Defino os parametros de filtro
        DateTime? de = null;
        DateTime? ate = null;
        string titulo = !string.IsNullOrWhiteSpace(Request.QueryString["titulo"]) ? Request.QueryString["titulo"].ToString() : null;

        if (Request.QueryString["de"] != null)
            try
            {
                de = Convert.ToDateTime(Request.QueryString["de"]);
            }
            catch { }

        if (Request.QueryString["ate"] != null)
            try
            {
                ate = Convert.ToDateTime(Request.QueryString["ate"]);
            }
            catch { }
        int? idCidade = !string.IsNullOrWhiteSpace(Request.QueryString["idCidade"]) ? (int?)Convert.ToInt32(Request.QueryString["idCidade"].ToString()) : null;

        Turba.BLL.Cadastro.TipoOrdenacaoNoticia order = ((!string.IsNullOrWhiteSpace(Request.QueryString["order"])) ? (Turba.BLL.Cadastro.TipoOrdenacaoNoticia)Enum.Parse(typeof(Turba.BLL.Cadastro.TipoOrdenacaoNoticia), Request.QueryString["order"]) : Turba.BLL.Cadastro.TipoOrdenacaoNoticia.CadastroD);

        #endregion

        using (Turba.BLL.Cadastro.BLLNoticia bllNoticia = new Turba.BLL.Cadastro.BLLNoticia())
        {
            WebControlBind.TotalRegistros = bllNoticia.GetQuantityNoticiasFiltro(titulo, de, ate, idCidade, order);
            IList<Turba.DAO.Noticia_Tb> noticias = bllNoticia.GetNoticiasFiltro(titulo, de, ate, idCidade, order, WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
            WebControlBind.RepeaterBind(rptNoticias, noticias, WebControlBind.PaginaAtual, WebControlBind.QtdRegistrosPagina, WebControlBind.TotalRegistros, null, PopularDropDownListOrdernacao, null);
        }
        return rptNoticias;
    }

    /*protected void rptNoticias_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.Noticia_Tb noticiaTb = (Turba.DAO.Noticia_Tb)e.Item.DataItem;
            HyperLink lnkNoticia = (HyperLink)e.Item.FindControl("lnkEnderecoNoticia");
        }
    }//*/

}
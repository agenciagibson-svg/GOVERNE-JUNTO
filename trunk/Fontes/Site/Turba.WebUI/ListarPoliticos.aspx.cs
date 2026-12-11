using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Turba.BLL.Autenticacao;

public partial class ListarPoliticos : FormBase, IHttpHandler, IPaginaPesquisa
{
    protected void Page_Load(object sender, EventArgs e)
    {

        //Verifico permissão de acesso (JUST ADMIN)
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master)
            Response.Redirect("~/Default.aspx");

        PopularEstados();
    }

    protected void PopularEstados()
    {
        ddlEstado.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAll().OrderBy(estado => estado.DsUF).ToList();
        ddlEstado.DataTextField = "DsUF";
        ddlEstado.DataValueField = "CdUF";
        ddlEstado.DataBind();
        ddlEstado.Items.Insert(0, new ListItem("Selecione um estado", ""));
    }

    public void rptUsuarios_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal ltrTipoLogin = (Literal)e.Item.FindControl("ltrTipoLogin");
            HtmlButton btnAtivarUsuario = (HtmlButton)e.Item.FindControl("btnAtivarUsuario");
            Turba.DAO.UsuarioPolitico_Tb usuarioTb = (Turba.DAO.UsuarioPolitico_Tb)e.Item.DataItem;
            btnAtivarUsuario.InnerHtml = (usuarioTb.Usuario_Tb.DtDesativacao == null ? "Ativar" : "Desativar");
            
            Turba.BLL.Autenticacao.TipoLogin tipoLogin = (Turba.BLL.Autenticacao.TipoLogin)Enum.Parse(typeof(Turba.BLL.Autenticacao.TipoLogin), usuarioTb.Usuario_Tb.FlTipoLogin.ToString());
            ltrTipoLogin.Text = tipoLogin == TipoLogin.Turba ? "OSUberlandia" : tipoLogin == TipoLogin.Facebook ? "Facebook" : "Google";
        }
    }

    private bool PopularDropDownListOrdernacao(System.Web.UI.WebControls.DropDownList dropDownList)
    {
        dropDownList.Items.Clear();
        dropDownList.Items.Add(new ListItem("ID (Crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.IdC.ToString()));
        dropDownList.Items.Add(new ListItem("ID (Decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.IdD.ToString()));

        dropDownList.Items.Add(new ListItem("Cidade (Crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.CidadeC.ToString()));
        dropDownList.Items.Add(new ListItem("Cidade (Decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.CidadeD.ToString()));

        dropDownList.Items.Add(new ListItem("Estado (Crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.EstadoC.ToString()));
        dropDownList.Items.Add(new ListItem("Estado (Decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.EstadoD.ToString()));

        dropDownList.Items.Add(new ListItem("Nome (Crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.NomeC.ToString()));
        dropDownList.Items.Add(new ListItem("Nome (Decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.NomeD.ToString()));

        dropDownList.Items.Add(new ListItem("Data Cadastro (Crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.DtCadastroC.ToString()));
        dropDownList.Items.Add(new ListItem("Data Cadastro (Decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.DtCadastroD.ToString()));

        dropDownList.Items.Add(new ListItem("Partido (Crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.PartidoC.ToString()));
        dropDownList.Items.Add(new ListItem("Partido (Decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.PartidoD.ToString()));

        dropDownList.Items.Add(new ListItem("Nenhum", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.Nenhum.ToString()));

        return true;
    }

    public Repeater PopularGrid()
    {

        string strBusca = (Request.QueryString["strBusca"] != null && !string.IsNullOrEmpty(Request.QueryString["strBusca"].ToString()) ? Request.QueryString["strBusca"] : null);
        string idEstado = (Request.QueryString["estado"] != null && !string.IsNullOrEmpty(Request.QueryString["estado"].ToString()) ? Request.QueryString["estado"].ToString() : null);
        int? idCidade = (Request.QueryString["cidade"] != null ? (int?)Convert.ToInt32(Request.QueryString["cidade"]) : null);
        BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico ordem = (Request.QueryString["order"] != null ? 
            (BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico)Enum.Parse(typeof(BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico), Request.QueryString["order"])
            : BLLUsuarioPersistencia.OrdenacaoUsuarioPolitico.Nenhum);

        using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
        {
            WebControlBind.TotalRegistros = bllUsuario.GetQuantityPoliticoComFiltro(strBusca, idCidade, idEstado, ordem);
            IList<Turba.DAO.UsuarioPolitico_Tb> lista = bllUsuario.GetPoliticosComFiltro(strBusca, idCidade, idEstado, ordem, WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
            WebControlBind.RepeaterBind<Turba.DAO.UsuarioPolitico_Tb>(rptUsuarios, lista, WebControlBind.PaginaAtual, WebControlBind.QtdRegistrosPagina, WebControlBind.TotalRegistros, null, PopularDropDownListOrdernacao, null);
        }
        return rptUsuarios;
    }

    public class DDLCidade
    {
        public string Id { get; set; }
        public string Nome { get; set; }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<DDLCidade> RecuperaCidades(string CdUF)
    {
        return new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(CdUF).Select(p => new DDLCidade() { Id = p.IdCidade.ToString(), Nome = p.DsNome }).ToList();
    }

}
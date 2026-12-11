using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class ListarUsuarios : FormBase, IHttpHandler, IPaginaPesquisa
{

    public class ComboValues
    {
        public string name { get; set; }
        public string id { get; set; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //Verifico permissão de acesso (JUST ADMIN)
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null || 
            (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Administrador &&
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master))
            Response.Redirect("~/Default.aspx");

        rptUsuarios.DataSource = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetAll();
        rptUsuarios.DataBind();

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

    private bool PopularDropDownListOrdernacao(System.Web.UI.WebControls.DropDownList dropDownList)
    {
        dropDownList.Items.Clear();
        dropDownList.Items.Add(new ListItem("Cidade (crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.CidadeC.ToString()));
        dropDownList.Items.Add(new ListItem("Cidade (decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.CidadeD.ToString()));

        dropDownList.Items.Add(new ListItem("Data Cadastro (crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.DtCadastroC.ToString()));
        dropDownList.Items.Add(new ListItem("Data Cadastro (decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.DtCadastroD.ToString()));

        dropDownList.Items.Add(new ListItem("E-mail (crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.EmailC.ToString()));
        dropDownList.Items.Add(new ListItem("E-mail (decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.EmailD.ToString()));

        dropDownList.Items.Add(new ListItem("Estado (crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.EstadoC.ToString()));
        dropDownList.Items.Add(new ListItem("Estado (decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.EstadoD.ToString()));

        dropDownList.Items.Add(new ListItem("ID (crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.IdC.ToString()));
        dropDownList.Items.Add(new ListItem("ID (decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.IdD.ToString()));

        dropDownList.Items.Add(new ListItem("Nome (crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.NomeApelidoC.ToString()));
        dropDownList.Items.Add(new ListItem("Nome (decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.NomeApelidoD.ToString()));

        dropDownList.Items.Add(new ListItem("Tipo de Login (crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.TipoLoginC.ToString()));
        dropDownList.Items.Add(new ListItem("Tipo de Login (decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.TipoLoginD.ToString()));
        
        return true;
    }

    protected void rptUsuarios_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal ltrDsNome = (Literal)e.Item.FindControl("ltrDsNome");
            Literal ltrTipoUsuario = (Literal)e.Item.FindControl("ltrTipoUsuario");
            HtmlButton btnAtivarUsuario = (HtmlButton)e.Item.FindControl("btnAtivarUsuario");
            Turba.DAO.Usuario_Tb usuarioTb = (Turba.DAO.Usuario_Tb)e.Item.DataItem;

            ltrDsNome.Text = usuarioTb.DsNome + (!string.IsNullOrEmpty(usuarioTb.DsApelido) ? " / " + usuarioTb.DsApelido : "");
            ltrTipoUsuario.Text = usuarioTb.FlTipoUsuario == "A" ? "Admin" : usuarioTb.FlTipoUsuario == "C" ? "Comum" : "Prefeitura";
            btnAtivarUsuario.InnerHtml = usuarioTb.DtDesativacao == null ? "Desativar" : "Reativar";

            btnAtivarUsuario.Attributes.Add("idUsuario", usuarioTb.IdUsuario.ToString());
            btnAtivarUsuario.Attributes.Add("acao", ((usuarioTb.DtDesativacao == null )? "D" : "A"));
        }
    }

    public Repeater PopularGrid()
    {
        //TODO: Verificar se o método que retorna o filtro está gerando as queries corretamente.
        string strBusca = (!string.IsNullOrWhiteSpace(Request.QueryString["strBusca"])?Request.QueryString["strBusca"]:null);
        string cdUf = (!string.IsNullOrWhiteSpace(Request.QueryString["cdUf"]) ? Request.QueryString["cdUf"] : null);
        int? idCidade = ((!string.IsNullOrWhiteSpace(Request.QueryString["idCidade"]) && Request.QueryString["idCidade"]!="0") ? (int?)Convert.ToInt32(Request.QueryString["idCidade"]) : null);
        string dataDe = (!string.IsNullOrWhiteSpace(Request.QueryString["dataDe"]) ? Request.QueryString["dataDe"] : null);
        string dataAte = (!string.IsNullOrWhiteSpace(Request.QueryString["dataAte"]) ? Request.QueryString["dataAte"] : null);
        string tipoUsuario = (!string.IsNullOrWhiteSpace(Request.QueryString["tipoUsuario"]) ? Request.QueryString["tipoUsuario"] : null);
        //Turba.BLL.Autenticacao.TipoUsuario? tipoUsuarioEnum = string.IsNullOrEmpty(tipoUsuario) ? null : tipoUsuarioEnum = tipoUsuario == "A" ? Turba.BLL.Autenticacao.TipoUsuario.Administrador : tipoUsuario == "P" ? Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura : Turba.BLL.Autenticacao.TipoUsuario.Comum;
        DateTime? dtDe = null;
        DateTime? dtAte = null;
        if(dataDe != null)
            try { dtDe = Convert.ToDateTime(dataDe); } catch { }
        if(dataAte != null)
            try { dtAte = Convert.ToDateTime(dataAte); } catch { }

        Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario ordenacao = ((!string.IsNullOrEmpty(Request.QueryString["order"])) ? (Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario)Enum.Parse(typeof(Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario), Request.QueryString["order"]) : Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoUsuario.Nenhum);

        //Popula o grid com os dados de paginação, etc
        using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
        {
            WebControlBind.TotalRegistros = bllUsuario.GetQuantityComFiltros(strBusca, idCidade, cdUf, dtDe, dtAte, tipoUsuario);
            IList<Turba.DAO.Usuario_Tb> usuariosList = bllUsuario.GetUsuariosFiltro(strBusca, idCidade, cdUf, dtDe, dtAte, tipoUsuario, ordenacao, WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
            WebControlBind.RepeaterBind<Turba.DAO.Usuario_Tb>(rptUsuarios, usuariosList, WebControlBind.PaginaAtual, WebControlBind.QtdRegistrosPagina, WebControlBind.TotalRegistros, null, PopularDropDownListOrdernacao, null);
        }

        rptUsuarios.Visible = rptUsuarios.Items.Count > 0;

        return rptUsuarios;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static List<ComboValues> BuscarCidades(String CdUF)
    {
        IList<Turba.DAO.Cidade_Tb> cidades = new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(CdUF);

        var comboValues = new List<ComboValues>();
        comboValues.Add(new ComboValues() { id = "0", name = "Selecione sua Cidade:" });
        foreach (Turba.DAO.Cidade_Tb cidade in cidades)
        {
            comboValues.Add(new ComboValues() { id = cidade.IdCidade.ToString(), name = cidade.DsNome });
        }
        return comboValues;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static int DesativarUsuario(int idUsuario, string acao)
    {
        try
        {
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null ||
                (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Administrador && 
                 Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master))
                return -1;

            Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia();
            Turba.DAO.Usuario_Tb usuarioTb = bllUsuario.GetById(idUsuario);

            if (acao == "D")
            {
                usuarioTb.DtDesativacao = DateTime.Now;
                usuarioTb.IdUsuarioDesativacao = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
            }
            else
            {
                usuarioTb.DtDesativacao = null;
                usuarioTb.IdUsuarioDesativacao = null;
            }

            bllUsuario.Gravar(usuarioTb);

            return 0;
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return 1;
        }
    }    
}
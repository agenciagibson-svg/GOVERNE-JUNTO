using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ListarGrupos : FormBase, IHttpHandler, IPaginaPesquisa
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null && 
            !(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Master ||
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura ||
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Assessor))
        {
            Response.Redirect("~/Defaul.aspx");
        }

        //popula grids

        //Se o usuário é admin, exibe todos os assessores, caso contrário, apenas do político
        ddlUsuarioCriacao.Items.Clear();
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Master)
            ddlUsuarioCriacao.DataSource = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetAllUsuariosAssessores(null);
        else
        {
            if(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico)
                ddlUsuarioCriacao.DataSource = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetAllUsuariosAssessores(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico.Value);
            else if(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Assessor)
                ddlUsuarioCriacao.DataSource = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetAllUsuariosAssessores(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPoliticoAssessor.Value);
        }
        ddlUsuarioCriacao.DataValueField = "IdUsuario";
        ddlUsuarioCriacao.DataTextField = "DsNome";
        ddlUsuarioCriacao.DataBind();
        ddlUsuarioCriacao.Items.Insert(0, new ListItem("Selecione um assessor", ""));

        //Se admin, data source com todos os vereadores
        ddlUsuarioPolitico.Items.Clear();
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Master)
            ddlUsuarioPolitico.DataSource = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetAllDAO();
        else
        {
            IList<Turba.DAO.UsuarioPolitico> lista = new List<Turba.DAO.UsuarioPolitico>();
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico)
                lista.Add(new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetByIdDAO(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico.Value));
            else
                lista.Add(new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetByIdDAO(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPoliticoAssessor.Value));
            ddlUsuarioPolitico.DataSource = lista;
        }
        ddlUsuarioPolitico.DataValueField = "IdUsuarioPolitico";
        ddlUsuarioPolitico.DataTextField = "DsNome";
        ddlUsuarioPolitico.DataBind();
        ddlUsuarioPolitico.Items.Insert(0, new ListItem("Selecione um político", ""));
    }

    private bool PopularDropDownListOrdernacao(System.Web.UI.WebControls.DropDownList dropDownList)
    {
        dropDownList.Items.Clear();

        dropDownList.Items.Add(new ListItem("Criador (Crescente)", Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.CriadorC.ToString()));
        dropDownList.Items.Add(new ListItem("Criador (Decrescente)", Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.CriadorD.ToString()));

        dropDownList.Items.Add(new ListItem("Data Criação (Crescente)", Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.DataC.ToString()));
        dropDownList.Items.Add(new ListItem("Data Criação (Decrescente)", Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.DataD.ToString()));

        dropDownList.Items.Add(new ListItem("ID (Crescente)", Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.IdC.ToString()));
        dropDownList.Items.Add(new ListItem("ID (Decrescente)", Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.IdD.ToString()));

        dropDownList.Items.Add(new ListItem("Nome do Grupo (Crescente)", Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.NomeC.ToString()));
        dropDownList.Items.Add(new ListItem("Nome do Grupo (Decrescente)", Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.NomeD.ToString()));

        dropDownList.Items.Add(new ListItem("Político (Crescente)", Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.PoliticoC.ToString()));
        dropDownList.Items.Add(new ListItem("Político (Decrescente)", Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.PoliticoD.ToString()));

        dropDownList.Items.Add(new ListItem("Nenhum", Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.Nenhum.ToString()));

        return true;
    }

    public Repeater PopularGrid()
    {
        string dsNomeGrupo = (Request.QueryString["nomegrupo"] != null && Request.QueryString["nomegrupo"].ToString() != "" ? Request.QueryString["nomegrupo"].ToString() : null);
        DateTime? dtCriacao = (Request.QueryString["dtCriacao"] != null && Request.QueryString["dtCriacao"].ToString() != "" ? (DateTime?)Convert.ToDateTime(Request.QueryString["dtCriacao"].ToString()) : null);
        int? idUsuarioCriacao = (Request.QueryString["idUsuarioCriacao"] != null && Request.QueryString["idUsuarioCriacao"].ToString() != "" ? (int?)Convert.ToInt32(Request.QueryString["idUsuarioCriacao"].ToString()) : null);
        int? idUsuarioPolitico = (Request.QueryString["idUsuarioPolitico"] != null && Request.QueryString["idUsuarioPolitico"].ToString() != "" ? (int?)Convert.ToInt32(Request.QueryString["idUsuarioPolitico"].ToString()) : null);
        Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem ordem = (Request.QueryString["order"] != null && Request.QueryString["order"].ToString() != "" ? (Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem)Enum.Parse(typeof(Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem), Request.QueryString["order"].ToString()) : Turba.BLL.Eleitor.BLLGrupoEleitor.GrupoOrdem.Nenhum);

        using (Turba.BLL.Eleitor.BLLGrupoEleitor bllGrupoEleitor = new Turba.BLL.Eleitor.BLLGrupoEleitor())
        {
            WebControlBind.TotalRegistros = bllGrupoEleitor.GetQuantityGrupos(idUsuarioPolitico, idUsuarioCriacao, dtCriacao, dsNomeGrupo, ordem);
            IList<Turba.DAO.GrupoEleitor> lista = bllGrupoEleitor.GetGrupos(idUsuarioPolitico, idUsuarioCriacao, dtCriacao, dsNomeGrupo, ordem, WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
            WebControlBind.RepeaterBind<Turba.DAO.GrupoEleitor>(rptGrid, lista, WebControlBind.PaginaAtual, WebControlBind.QtdRegistrosPagina, WebControlBind.TotalRegistros, null, PopularDropDownListOrdernacao, null);
        }

        return rptGrid;
    }

}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MeusAssessores : FormBase, IHttpHandler, IPaginaPesquisa
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Politico)
            Response.Redirect("~/Default.aspx");
    }

    private bool PopularDropDownListOrdernacao(System.Web.UI.WebControls.DropDownList dropDownList)
    {
        dropDownList.Items.Clear();

        dropDownList.Items.Add(new ListItem("ID (Crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores.IdC.ToString()));
        dropDownList.Items.Add(new ListItem("ID (Decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores.IdD.ToString()));

        dropDownList.Items.Add(new ListItem("E-mail (Crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores.EmailC.ToString()));
        dropDownList.Items.Add(new ListItem("E-mail (Decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores.EmailD.ToString()));

        dropDownList.Items.Add(new ListItem("Nome (Crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores.NomeC.ToString()));
        dropDownList.Items.Add(new ListItem("Nome (Decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores.NomeD.ToString()));

        dropDownList.Items.Add(new ListItem("Vereador (Crescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores.VereadorC.ToString()));
        dropDownList.Items.Add(new ListItem("Vereador (Decrescente)", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores.VereadorD.ToString()));

        dropDownList.Items.Add(new ListItem("Nenhum", Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores.Nenhum.ToString()));

        return true;
    }

    public Repeater PopularGrid()
    {
        string dsNome = (Request.QueryString["dsnome"] != null && Request.QueryString["dsnome"].ToString() != "" ? Request.QueryString["dsnome"].ToString() : null);

        int? idUsuarioPolitico = null;
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico ||
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.ChefeGabinete ||
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Assessor)
        {
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Assessor ||
                Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.ChefeGabinete)
                idUsuarioPolitico = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPoliticoAssessor;
            else
                idUsuarioPolitico = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico;
        }
        Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores ordem = (Request.QueryString["order"] != null && Request.QueryString["order"].ToString() != "" ? (Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores)Enum.Parse(typeof(Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores), Request.QueryString["order"]) : Turba.BLL.Autenticacao.BLLUsuarioPersistencia.OrdenacaoListagemAssessores.Nenhum);

        using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
        {
            WebControlBind.TotalRegistros = bllUsuario.GetQuantityUsuariosAssessores(dsNome, idUsuarioPolitico, ordem);
            IList<Turba.DAO.Usuario_Tb> lista = bllUsuario.GetUsuariosAssessores(dsNome, idUsuarioPolitico, ordem, WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
            WebControlBind.RepeaterBind<Turba.DAO.Usuario_Tb>(rptUsuarios, lista, WebControlBind.PaginaAtual, WebControlBind.QtdRegistrosPagina, WebControlBind.TotalRegistros, null, PopularDropDownListOrdernacao, null);
        }

        return rptUsuarios;
    }

    public void rptUsuarios_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {

        }
    }

}
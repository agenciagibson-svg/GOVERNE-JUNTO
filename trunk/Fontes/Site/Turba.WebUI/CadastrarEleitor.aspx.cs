using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CadastrarEleitor : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        //Popula estados
        ddlEstado.Items.Clear();
        ddlEstado.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAll();
        ddlEstado.DataValueField = "CdUF";
        ddlEstado.DataTextField = "DsUF";
        ddlEstado.DataBind();
        ddlEstado.Items.Insert(0, new ListItem("Selecione um estado", ""));

        int idEleitor = 0;
        if (Request.QueryString["id"] != null && Request.QueryString["id"].ToString() != ""
            && Int32.TryParse(Request.QueryString["id"].ToString(), out idEleitor))
        {
            Turba.DAO.Eleitor_Tb eleitor = new Turba.BLL.Eleitor.BLLEleitor().GetById(idEleitor);

            txtNome.Value = eleitor.DsNome;
            txtEmail.Value = eleitor.DsEmail;
            txtDtNascimento.Value = (eleitor.DtNascimento != null ? eleitor.DtNascimento.Value.ToString("dd/MM/yyyy") : string.Empty);
            txtTelefone.Value = (eleitor.DsTelefone != null ? eleitor.DsTelefone : string.Empty);
            if (eleitor.CdSexo != null)
                ddlSexo.Items.FindByValue(eleitor.CdSexo.ToUpper()).Selected = true;
            txtCep.Value = (!string.IsNullOrWhiteSpace(eleitor.DsCep) ? eleitor.DsCep : string.Empty);
            if (!string.IsNullOrWhiteSpace(eleitor.CdUF))
                ddlEstado.Items.FindByValue(eleitor.CdUF).Selected = true;
            if (eleitor.IdCidade != null)
                ddlCidade.Items.FindByValue(eleitor.IdCidade.Value.ToString()).Selected = true;
            if (eleitor.IdBairro != null)
                ddlBairro.Items.FindByValue(eleitor.IdBairro.Value.ToString()).Selected = true;
            if (!string.IsNullOrWhiteSpace(eleitor.DsEndereco))
                txtEndereco.Value = eleitor.DsEndereco;
            if (!string.IsNullOrWhiteSpace(eleitor.DsNumero))
                txtNumero.Value = eleitor.DsNumero;
            if (!string.IsNullOrWhiteSpace(eleitor.DsReferencia))
                txtReferencia.Value = eleitor.DsReferencia;

        }

        if (Request.QueryString["gid"] == null)
        {
            Response.Redirect("~/ListarGrupos.aspx");
        }

        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "IdEleitor", "var idEleitor = " + (idEleitor > 0 ? idEleitor.ToString() : "null") + ";", true);

    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string Salvar(int? idEleitor, int idGrupo, string dsNome, string dsEmail, string dtNascimentoStr, string dsTelefone, string cdSexo, string dsCep, string cdUf, int? idCidade, int? idBairro, string dsEndereco, string dsNumero, string dsReferencia)
    {
        Turba.DAO.Eleitor_Tb eleitor = null;
        using (Turba.BLL.Eleitor.BLLEleitor bllEleitor = new Turba.BLL.Eleitor.BLLEleitor())
        {
            if (idEleitor != null)
            {
                eleitor = bllEleitor.GetById(idEleitor.Value);
            }
            else
            {
                eleitor = new Turba.DAO.Eleitor_Tb();
            }
            eleitor.DsNome = dsNome;
            eleitor.DsEmail = dsEmail;
            DateTime dtNascimento = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(dtNascimentoStr) && !DateTime.TryParse(dtNascimentoStr, out dtNascimento))
                return "Data inválida.";
            eleitor.DtNascimento = (string.IsNullOrWhiteSpace(dtNascimentoStr) ? null : (DateTime?)dtNascimento);
            eleitor.DsTelefone = dsTelefone;
            eleitor.CdSexo = (string.IsNullOrWhiteSpace(cdSexo) && new string[] { "M", "F" }.Contains(cdSexo) ? cdSexo : null);
            eleitor.CdUF = (string.IsNullOrWhiteSpace(cdUf) ? null : cdUf);
            eleitor.IdCidade = idCidade;
            eleitor.IdBairro = idBairro;
            eleitor.DsEndereco = dsEndereco;
            eleitor.DsNumero = dsNumero;
            eleitor.DsReferencia = dsReferencia;
            eleitor.IdGruposEleitor = idGrupo;

            try
            {
                bllEleitor.Gravar(eleitor);
                return "";
            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                return ex.InnerException.Message;
            }

        }
    }

}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Turba.DAO;

public partial class EditarSolicitacao : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null ||
           Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master)
            Response.Redirect("~/Default.aspx");

        int idSolicitacao;
        if (Request.QueryString["id"] != null && Int32.TryParse(Request.QueryString["id"].ToString(), out idSolicitacao))
        {
            Solicitacao_Tb solicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao().GetById(idSolicitacao);

            CarregaDados(solicitacao);
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "SetSolId", "var solId = " + solicitacao.IdSolicitacao.ToString() + ";", true);

        }

    }

    public void CarregaDados(Solicitacao_Tb pEntity)
    {
        ddlEstado.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAll();
        ddlEstado.DataTextField = "DsUF";
        ddlEstado.DataValueField = "CdUF";
        ddlEstado.DataBind();
        ddlEstado.Items.Insert(0, new ListItem("Selecione um estado", ""));
        ddlEstado.Items.FindByValue(pEntity.Cidade_Tb.CdUF).Selected = true;

        ddlCidade.DataSource = new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(pEntity.Cidade_Tb.CdUF);
        ddlCidade.DataTextField = "DsNome";
        ddlCidade.DataValueField = "IdCidade";
        ddlCidade.DataBind();
        ddlCidade.Items.Insert(0, new ListItem("Selecione uma cidade", ""));
        ddlCidade.Items.FindByValue(pEntity.IdCidade.ToString()).Selected = true;

        ddlBairro.DataSource = new Turba.BLL.Comparador.BLLBairro().GetAllAtivosPorCidade(pEntity.IdCidade.Value);
        ddlBairro.DataTextField = "DsNome";
        ddlBairro.DataValueField = "IdBairro";
        ddlBairro.DataBind();
        ddlBairro.Items.Insert(0, new ListItem("Selecione um bairro", ""));
        if (pEntity.IdBairro == null)
            ddlBairro.Items[0].Selected = true;
        else
            ddlBairro.Items.FindByValue(pEntity.IdBairro.Value.ToString()).Selected = true;

        ddlSegmento.DataSource = new Turba.BLL.Cadastro.BLLSegmento().GetAll();
        ddlSegmento.DataTextField = "DsSegmento";
        ddlSegmento.DataValueField = "IdSegmento";
        ddlSegmento.DataBind();
        ddlSegmento.Items.Insert(0, new ListItem("Selecione um segmento", ""));
        ddlSegmento.Items.FindByValue(pEntity.TipoSolicitacao_Tb.IdSegmento.ToString()).Selected = true;

        ddlTipoSolicitacao.DataSource = new Turba.BLL.Cadastro.BLLTipoSolicitacao().GetAllPorSegmento(pEntity.TipoSolicitacao_Tb.IdSegmento.Value);
        ddlTipoSolicitacao.DataTextField = "DsTipoSolicitacao";
        ddlTipoSolicitacao.DataValueField = "IdTipoSolicitacao";
        ddlTipoSolicitacao.DataBind();
        ddlTipoSolicitacao.Items.Insert(0, new ListItem("Selecione um tipo de solicitação", ""));
        ddlTipoSolicitacao.Items.FindByValue(pEntity.IdTipoSolicitacao.Value.ToString()).Selected = true;

        ddlUsuarioSolicitante.DataSource = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetAll(false);
        ddlUsuarioSolicitante.DataTextField = "DsNome";
        ddlUsuarioSolicitante.DataValueField = "IdUsuario";
        ddlUsuarioSolicitante.DataBind();
        ddlUsuarioSolicitante.Items.Insert(0, new ListItem("Selecione um usuário", ""));
        ddlUsuarioSolicitante.Items.FindByValue(pEntity.IdUsuarioSolicitante.Value.ToString()).Selected = true;

        ddlStatusSolicitacao.DataSource = new Turba.BLL.Solicitacao.BLLStatusSolicitacao().GetAll();
        ddlStatusSolicitacao.DataTextField = "DsStatusSolicitacao";
        ddlStatusSolicitacao.DataValueField = "IdStatusSolicitacao";
        ddlStatusSolicitacao.DataBind();
        ddlStatusSolicitacao.Items.Insert(0, new ListItem("Selecione um status", ""));
        ddlStatusSolicitacao.Items.FindByValue(pEntity.IdStatusSolicitacao.Value.ToString()).Selected = true;

        txtTituloSolicitacao.Value = pEntity.DsTituloSolicitacao;
        txtCep.Value = pEntity.CdCep;
        txtLogradouro.Value = pEntity.DsLogradouro;
        txtNrLogradouro.Value = (pEntity.NrLogradouro != null ? pEntity.NrLogradouro : "");
        txtComplemento.Value = pEntity.DsComplemento;
        txtUrlAmigavel.Value = pEntity.DsUrlAmigavel;
        txtDataCadastro.Value = pEntity.DtCadastro.Date.ToString("dd/MM/yyyy");
        txtLatitude.Value = pEntity.VrLatitude;
        txtLongitude.Value = pEntity.VrLongitude;
        txtQtdApoioPositivo.Value = pEntity.QtApoioPositivo.ToString();
        txtQtdApoioNegativo.Value = pEntity.QtApoioNegativo.ToString();
        txtDataUltimaInteracao.Value = pEntity.DtUltimaInteracao.Date.ToString("dd/MM/yyyy");
        flSolicitacaoAprovada.Checked = (pEntity.FlSolicitacaoAprovada != null ? pEntity.FlSolicitacaoAprovada.Value : false);
        txtSolicitacao.Value = pEntity.DsSolicitacao;
        txtDataResolucao.Value = (pEntity.DtResolucao != null ? pEntity.DtResolucao.Value.Date.ToString("dd/MM/yyyy") : "");
        txtRespostaSolicitacao.Value = pEntity.DsRespostaSolicitacao != null ? pEntity.DsRespostaSolicitacao : "";
        txtNotaAvaliacao.Value = (pEntity.VrNota != null ? pEntity.VrNota.Value.ToString() : "");
        txtComentarioNota.Value = (pEntity.DsComentarioNota != null ? pEntity.DsComentarioNota : "");
        txtHashAvaliacaoUsuario.Value = (pEntity.DsHashAvaliacaoUsuario != null ? pEntity.DsHashAvaliacaoUsuario : "");
        txtHashRespostaPrefeitura.Value = (pEntity.DsHashRespostaPrefeitura != null ? pEntity.DsHashRespostaPrefeitura : "");
        flReportada.Checked = pEntity.FlReportada;
        txtDataReportada.Value = (pEntity.DtReportada != null ? pEntity.DtReportada.Value.Date.ToString("dd/MM/yyyy") : "");
        txtMotivoCancelamento.Value = (pEntity.DsMotivoCancelamento != null ? pEntity.DsMotivoCancelamento : "");

        ddlUsuarioCancelamento.DataSource = ddlUsuarioSolicitante.DataSource;
        ddlUsuarioCancelamento.DataValueField = ddlUsuarioSolicitante.DataValueField;
        ddlUsuarioCancelamento.DataTextField = ddlUsuarioSolicitante.DataTextField;
        ddlUsuarioCancelamento.DataBind();
        ddlUsuarioCancelamento.Items.Insert(0, new ListItem("Selecione um usuário", ""));

        if (pEntity.IdUsuarioCancelamento == null)
            ddlUsuarioCancelamento.Items[0].Selected = true;
        else
            ddlUsuarioCancelamento.Items.FindByValue(pEntity.IdUsuarioCancelamento.Value.ToString()).Selected = true;

        txtQtdLikes.Value = pEntity.QtLikes.ToString();
        flEnviadoPrefeitura.Checked = (pEntity.FlEnviadoPrefeitura != null ? (pEntity.FlEnviadoPrefeitura == 0 ? false : true) : false);
        flEnviadoUsuario.Checked = (pEntity.FlEnviadoUsuario != null ? (pEntity.FlEnviadoUsuario == 0 ? false : true) : false);

        ddlUsuarioPolitico.DataSource = new Turba.BLL.Cadastro.BLLUsuarioPolitico().GetUsuarioPoliticoPorCidade(pEntity.IdCidade.Value);
        ddlUsuarioPolitico.DataTextField = "DsNome";
        ddlUsuarioPolitico.DataValueField = "IdUsuarioPolitico";
        ddlUsuarioPolitico.DataBind();
        ddlUsuarioPolitico.Items.Insert(0, new ListItem("Selecione um político", ""));
        if (pEntity.IdUsuarioPolitico == null)
            ddlUsuarioPolitico.Items[0].Selected = true;
        else
            ddlUsuarioPolitico.Items.FindByValue(pEntity.IdUsuarioPolitico.Value.ToString()).Selected = true;

        txtDataApoioPolitico.Value = (pEntity.DtApoioPolitico != null ? pEntity.DtApoioPolitico.Value.Date.ToString("dd/MM/yyyy") : "");
        flApoioPolitico.Checked = (pEntity.FlApoioPolitico != null ? pEntity.FlApoioPolitico.Value : false);
        flEnviadoPolitico.Checked = pEntity.FlEnviadoPolitico;
        txtHashApoioPolitico.Value = (pEntity.DsHashPolitico != null ? pEntity.DsHashPolitico : "");
        txtJustificativaApoio.Value = (pEntity.DsMotivoApoio != null ? pEntity.DsMotivoApoio : "");
        flPublicadoFacebook.Checked = pEntity.FlPublicadoFacebook;

    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string SalvarSolicitacao(Turba.DAO.SolicitacaoDAO solicitacao)
    {

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null ||
            Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.Master)
            return "Você não possui permissão para editar solicitações.";
        using (Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao())
        {

            Solicitacao_Tb sol = bllSolicitacao.GetById(solicitacao.IdSolicitacao);
            #region PREENCHE_OBJECTO
            sol.CdCep = solicitacao.CdCep;
            sol.CdUF = solicitacao.CdUF;
            sol.DsComentarioNota = solicitacao.DsComentarioNota;
            sol.DsComplemento = solicitacao.DsComplemento;
            sol.DsHashAvaliacaoUsuario = solicitacao.DsHashAvaliacaoUsuario;
            sol.DsHashPolitico = solicitacao.DsHashPolitico;
            sol.DsHashRespostaPrefeitura = solicitacao.DsHashRespostaPrefeitura;
            sol.DsLogradouro = solicitacao.DsLogradouro;
            sol.DsMotivoApoio = solicitacao.DsMotivoApoio;
            sol.DsMotivoCancelamento = solicitacao.DsMotivoCancelamento;
            sol.DsRespostaSolicitacao = solicitacao.DsRespostaSolicitacao;
            sol.DsSolicitacao = solicitacao.DsSolicitacao;
            sol.DsTituloSolicitacao = solicitacao.DsTituloSolicitacao;
            sol.DtApoioPolitico = solicitacao.DtApoioPolitico;
            sol.DtCadastro = solicitacao.DtCadastro;
            sol.DtReportada = solicitacao.DtReportada;
            sol.DtResolucao = solicitacao.DtResolucao;
            sol.DtUltimaInteracao = solicitacao.DtUltimaInteracao;
            sol.FlApoioPolitico = solicitacao.FlApoioPolitico;
            sol.FlEnviadoPolitico = solicitacao.FlEnviadoPolitico;
            sol.FlEnviadoPrefeitura = (solicitacao.FlEnviadoPrefeitura ? 1 : 0);
            sol.FlEnviadoUsuario = (solicitacao.FlEnviadoUsuario ? 1 : 0);
            sol.FlPublicadoFacebook = solicitacao.FlPublicadoFacebook;
            sol.FlReportada = solicitacao.FlReportada;
            sol.FlSolicitacaoAprovada = solicitacao.FlSolicitacaoAprovada;
            sol.IdBairro = solicitacao.IdBairro;
            sol.IdCidade = solicitacao.IdCidade;
            sol.IdStatusSolicitacao = solicitacao.IdStatusSolicitacao;
            sol.IdTipoSolicitacao = solicitacao.IdTipoSolicitacao;
            sol.IdUsuarioCancelamento = solicitacao.IdUsuarioCancelamento;
            sol.IdUsuarioPolitico = solicitacao.IdUsuarioPolitico;
            sol.IdUsuarioSolicitante = solicitacao.IdUsuarioSolicitante;
            sol.NrLogradouro = solicitacao.NrLogradouro;
            sol.QtApoioNegativo = solicitacao.QtApoioNegativo;
            sol.QtApoioPositivo = solicitacao.QtApoioPositivo;
            sol.QtLikes = solicitacao.QtLikes;
            sol.VrLatitude = solicitacao.VrLatitude;
            sol.VrLongitude = solicitacao.VrLongitude;
            sol.VrNota = solicitacao.VrNota;
            #endregion

            try
            {
                bllSolicitacao.Gravar(sol);
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }

}
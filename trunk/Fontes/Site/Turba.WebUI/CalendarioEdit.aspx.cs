using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CalendarioEdit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int idEvento = 0;
        //Deletebtn.Visible = false;
        //Savebtn.Visible = false;

        if (Request.QueryString["id"] != null && Request.QueryString["id"].ToString() != "" && Int32.TryParse(Request.QueryString["id"].ToString(), out idEvento))
        {
            WdCalendar.Event evento = new Turba.BLL.Solicitacao.Calendario().GetCalendarByRange(idEvento);
            if (evento != null)
            {
                ltrTitulo.Text = evento.Subject + " #" + evento.Id.ToString();
                ltrInicio.Text = evento.StartTime.ToString("dd/MM/yyyy 'às' HH:mm");
                ltrTermino.Text = evento.EndTime.ToString("dd/MM/yyyy 'às' HH:mm");
                ltrLocalizacao.Text = evento.Location;
                ltrDescricao.Text = evento.Description;
                lnkDetalhe.Text = "Clique aqui";
                lnkDetalhe.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + evento.DsUrlAmigavel;
                lnkDetalhe.Attributes.Add("target", "_blank");

                rptRelacionados.DataSource = new Turba.BLL.Solicitacao.BLLAtividade().GetAllUsuariosAtividade(evento.Id);
                rptRelacionados.DataBind();

                rptQuemMais.DataSource = new Turba.BLL.Solicitacao.BLLAtividadeConvite().GetAll(evento.Id);
                rptQuemMais.DataBind();

                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "CalendarId", "var idSelectedCalendar = " + idEvento.ToString() + ";", true);
            }
        }
    }

    public void rptRelacionados_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal ltrStatusAtividade = (Literal)e.Item.FindControl("ltrStatusAtividade");
            Turba.DAO.UsuarioAtividade_Tb atividade = (Turba.DAO.UsuarioAtividade_Tb)e.Item.DataItem;
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null)
            {
                if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.Politico)
                {
                    Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade statusAtividade = (Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade)Enum.Parse(typeof(Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade), atividade.FlStatusAtividade.ToString());
                    ltrStatusAtividade.Text = "(" + (statusAtividade == Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade.Aceito ? " ACEITO"
                        : statusAtividade == Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade.Convidado ? " CONVIDADO"
                        : " RECUSADO &gt; <a href='javascript:void(0);' onclick='Reconvidar(" + atividade.IdUsuarioAtividade.ToString() + ", this)';>Reconvidar</a>") + ")";
                }
                else
                {
                    Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade statusAtividade = (Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade)Enum.Parse(typeof(Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade), atividade.FlStatusAtividade.ToString());
                    if (atividade.IdUsuario == Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario)
                    {
                        if (statusAtividade == Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade.Convidado)
                            ltrStatusAtividade.Text = "(" + (" CONVIDADO - <a href='javascript:void(0);' onclick='AtualizarAtividade(" + atividade.IdUsuarioAtividade.ToString() + ", 2, this);'>[ACEITAR]</a> - <a href='javascript:void(0);' onclick='AtualizarAtividade(" + atividade.IdUsuarioAtividade.ToString() + ", 3, this);'>[RECUSAR]</a>") + ")";
                        else
                            ltrStatusAtividade.Text = statusAtividade == Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade.Aceito ? " ACEITO" : " RECUSADO";
                    }
                    else
                    {
                        ltrStatusAtividade.Text = "(" + (statusAtividade == Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade.Aceito ? 
                            "ACEITO" : statusAtividade == Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade.Convidado ? 
                            "CONVIDADO" : 
                            "RECUSADO") + ")";
                    }
                }
            }
        }
    }

    public void rptQuemMais_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal ltrStatusAtividade = (Literal)e.Item.FindControl("ltrStatusAtividade");
            Turba.DAO.AtividadeConviteExterno_Tb atividade = (Turba.DAO.AtividadeConviteExterno_Tb)e.Item.DataItem;

            ltrStatusAtividade.Text = "(" + (atividade.FlConviteAceito == null ? "CONVIDADO" : atividade.FlConviteAceito.Value ? "ACEITO" : "RECUSOU") + ")";

        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string AtualizarStatusAtividade(int idAtividade, int flStatusSolicitacao)
    {
        try
        {
            new Turba.BLL.Solicitacao.BLLSolicitacao().AtualizarStatusAtividade(idAtividade, flStatusSolicitacao);
            return "";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string Reconvidar(int idAtividade)
    {
        try
        {
            new Turba.BLL.Solicitacao.BLLSolicitacao().EnviarEmailConvite(idAtividade);
            return "";
        }
        catch (Exception ex)
        {
            return ex.InnerException.Message;
        }
    }

}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Template_EmailConviteAtualizacao : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int idAtividadeConvite = 0;
        if (Request.QueryString["id"] != null && Int32.TryParse(Request.QueryString["id"].ToString(), out idAtividadeConvite))
        {
            Turba.DAO.AtividadeConviteExterno_Tb convite = new Turba.BLL.Solicitacao.BLLAtividadeConvite().GetById(idAtividadeConvite);
            Turba.DAO.Usuario_Tb convidante = convite.Usuario_Tb;
            Turba.DAO.Solicitacao_Tb atividade = convite.Solicitacao_Tb;
            if (convite != null)
            {
                ltrNome.Text = convite.DsNome;
                ltrNomeConvidante.Text = convidante.DsNome;
                ltrNomeEvento.Text = atividade.DsTituloSolicitacao;
                ltrLocalizacao.Text = atividade.DsLogradouro + (!string.IsNullOrWhiteSpace(atividade.NrLogradouro) ? " nº " + atividade.NrLogradouro : "");
                ltrDataEvento.Text = atividade.DataInicio.Value.ToString("dd/MM/yyyy 'às' HH:mm");

                ltrUrlAceite.Text = lnkUrlAceite.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + string.Format("ConfirmarConviteAtividade.aspx?id={0}&aceite={1}", idAtividadeConvite, "s");
                ltrUrlRejeite.Text = lnkUrlRejeite.NavigateUrl = Turba.BLL.Constantes.AppSettings.URLAcessoSite + string.Format("ConfirmarConviteAtividade.aspx?id={0}&aceite={1}", idAtividadeConvite, "n");

                ((ITemplateMaster)this.Master).TituloEmail = "Convite para atividade";
            }
        }
        else
        {
            Response.Write("erro");
            Response.End();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Template_EmailCancelamentoTreinamento : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int idParticipante = 0;
        if (Int32.TryParse(Request.QueryString["id"].ToString(), out idParticipante))
        {
            ((ITemplateMaster)this.Master).TituloEmail = "Solicitação de treinamento";
            using (Turba.BLL.Treinamento.BLLTreinamentoParticipante bllTreinamentoParticipante = new Turba.BLL.Treinamento.BLLTreinamentoParticipante())
            {
                Turba.DAO.TreinamentoParticipante_Tb participanteTb = bllTreinamentoParticipante.GetById(idParticipante);
                Turba.DAO.Treinamento_Tb treinamentoTb = participanteTb.Treinamento_Tb;
                ltrDtTreinamento.Text = treinamentoTb.DtTreinamento.ToString("dd/MM/yyyy");
                ltrHoraTreinamento.Text = treinamentoTb.TreinamentoConfiguracaoHorario_Tb.DsHora;
                ltrUsuarioSolicitante.Text = treinamentoTb.Usuario_Tb.DsNome;
                ltrNome.Text = participanteTb.DsNome;
            }
        }
    }
}
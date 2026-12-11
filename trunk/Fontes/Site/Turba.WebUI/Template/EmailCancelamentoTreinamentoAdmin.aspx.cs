using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Template_EmailCancelamentoTreinamentoAdmin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int idTreinamento = 0;
        if (Int32.TryParse(Request.QueryString["id"].ToString(), out idTreinamento))
        {
            ((ITemplateMaster)this.Master).TituloEmail = "Solicitação de treinamento";
            using (Turba.BLL.Treinamento.BLLTreinamento bllTreinamento = new Turba.BLL.Treinamento.BLLTreinamento())
            {
                Turba.DAO.Treinamento_Tb treinamentoTb = bllTreinamento.GetById(idTreinamento);
                ltrDtTreinamento.Text = treinamentoTb.DtTreinamento.ToString("dd/MM/yyyy");
                ltrHoraTreinamento.Text = treinamentoTb.TreinamentoConfiguracaoHorario_Tb.DsHora;
                ltrUsuarioTreinamento.Text = treinamentoTb.Usuario_Tb.DsNome;
                rptParticipantes.DataSource = treinamentoTb.TreinamentoParticipante_Tb.ToList();
                rptParticipantes.DataBind();
            }
        }
    }
}
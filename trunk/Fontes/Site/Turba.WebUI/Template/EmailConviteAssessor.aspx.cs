using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Turba.DAO;
using Turba.BLL;

public partial class Template_EmailAvaliacaoRespostaPrefeitura : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int idAtividade = 0;
        if (Request.QueryString["id"] != null
            && Int32.TryParse(Request.QueryString["id"].ToString(), out idAtividade))
        {
            UsuarioAtividade_Tb atividade = new Turba.BLL.Solicitacao.BLLUsuarioAtividade().GetById(idAtividade);
            Solicitacao_Tb solicitacao = atividade.Solicitacao_Tb;
            Usuario_Tb assessor = atividade.Usuario_Tb;

            string lnkAtividade = Turba.BLL.Constantes.AppSettings.URLAcessoSite + "AtualizarAtividade.aspx?hash={0}&opcao={1}";

            lnkAceitarAtividade.Text = lnkAceitarAtividade.NavigateUrl = string.Format(lnkAtividade, atividade.DsHashAtualizacao, ((int)Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade.Aceito).ToString());
            lnkRecusarAtividade.Text = lnkRecusarAtividade.NavigateUrl = string.Format(lnkAtividade, atividade.DsHashAtualizacao, ((int)Turba.BLL.Solicitacao.BLLSolicitacao.FlStatusAtividade.Recusado).ToString());

            ltrNomeVereador.Text = solicitacao.UsuarioPolitico_Tb.Usuario_Tb.DsNome;
            ltrDataAtividade.Text = solicitacao.DataInicio.Value.ToString("dd/MM/yyyy 'às' HH:mm");
            ltrTituloAtividade.Text = solicitacao.DsTituloSolicitacao;
            ltrNomeUsuario.Text = assessor.DsNome;
            
            ((ITemplateMaster)this.Master).TituloEmail = "Abertura de solicitação";
        }
        else
        {
            throw new Exception("Erro ao capturar ID");
        }
    }
}
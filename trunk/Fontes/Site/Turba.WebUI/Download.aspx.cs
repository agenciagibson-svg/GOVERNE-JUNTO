using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Download : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int idSolicitacaoAnexo = 0;
        if (Context.Request.QueryString["id"] != null)
        {
            try
            {
                Int32.TryParse(Context.Request.QueryString["id"].ToString(), out idSolicitacaoAnexo);
            }
            catch
            {
                Response.Write("Erro ao converter o ID do anexo");
                Response.End();
            }
            //Verifico se existe anexo com este ID
            Turba.BLL.Solicitacao.BLLSolicitacaoAnexo bllSolicitacaoAnexo = new Turba.BLL.Solicitacao.BLLSolicitacaoAnexo();
            Turba.DAO.SolicitacaoAnexo_Tb solicitacaoAnexo = null;
            try
            {
                solicitacaoAnexo = bllSolicitacaoAnexo.GetById(idSolicitacaoAnexo);
            }
            catch
            {
                Response.Write("Anexo não encontrado!");
                Response.End();
            }

            if (solicitacaoAnexo != null)
            {
                string caminho = "";
                if (solicitacaoAnexo.FlTipoAnexo == "D")
                    caminho = Turba.BLL.Constantes.AppSettings.DiretorioDocumentosSolicitacao;
                else
                    throw new Exception("Download para esse tipo de anexo não implementado!");
                caminho = string.Format(caminho, solicitacaoAnexo.SolicitacaoInteracao_Tb.IdSolicitacao) + solicitacaoAnexo.DsPath;

                caminho = Server.MapPath(caminho);
                if (System.IO.File.Exists(caminho))
                {
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + solicitacaoAnexo.DsTitulo);
                    Response.ContentType = "application/octet-stream";
                    Response.WriteFile(caminho);
                }
                else
                {
                    Response.Write("Arquivo não encontrado.");
                }
            }
        }
        Response.End();
    }
}
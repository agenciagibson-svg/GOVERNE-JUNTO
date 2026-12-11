using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class NoticiaListagem : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrUtilitarioJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Utilitario.js")).LastWriteTime.Ticks.ToString();
        ltrNoticiaListagemJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/NoticiaListagem.js")).LastWriteTime.Ticks.ToString();

        if (!IsPostBack)
        {
            CarregarNoticias();
        }
    }

    public void CarregarNoticias()
    {
        using (Turba.BLL.Cadastro.BLLNoticia bllNoticia = new Turba.BLL.Cadastro.BLLNoticia())
        {
            WebControlBind.TotalRegistros = bllNoticia.GetQuantityByName(Request["nome"]);
            ltrQtdRegistros.Text = WebControlBind.TotalRegistros.ToString();
            IList<Turba.DAO.Noticia_Tb> noticiaList = bllNoticia.GetByName(Request["nome"], WebControlBind.PaginaAtual * WebControlBind.QtdRegistrosPagina, WebControlBind.QtdRegistrosPagina);
            WebControlBind.RepeaterBind<Turba.DAO.Noticia_Tb>(rptGrid, noticiaList);
        }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static int Excluir(int idNoticia)
    {
        try
        {
            Turba.BLL.Cadastro.BLLNoticia bllNoticia = new Turba.BLL.Cadastro.BLLNoticia();
            Turba.BLL.Cadastro.BLLImagemNoticia bllImagem = new Turba.BLL.Cadastro.BLLImagemNoticia();
            Turba.DAO.Noticia_Tb noticia;

            noticia = bllNoticia.GetById(idNoticia);

            //Busca as imagens associadas a noticia
            List<Turba.DAO.ImagemNoticia_Tb> listImagem = bllImagem.GetAllPorNoticia(noticia.IdNoticia).ToList();

            foreach(var img in listImagem)
            {
                noticia.ImagemNoticia_Tb.Add(new Turba.DAO.ImagemNoticia_Tb() { IdNoticia = noticia.IdNoticia, IdImagemNoticia = img.IdImagemNoticia });
            }
            
            bllNoticia.Delete(noticia);

            return 0;//Sucesso
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1; //Exceção
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class DetalheNoticia : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            int idNoticia = 0;
            if (Page.Request.QueryString["id"] != null && Int32.TryParse(Page.Request.QueryString["id"].ToString(), out idNoticia))
            {
                Turba.DAO.Noticia_Tb noticia = new Turba.BLL.Cadastro.BLLNoticia().GetById(idNoticia);

                if (noticia != null)
                {

                    //Opengraph conf to share
                    if (noticia.ImagemNoticia_Tb.Count() > 0) //Seleciono um imagem ou deixo a imagem padrão do site
                    {
                        Turba.DAO.ImagemNoticia_Tb imagem = noticia.ImagemNoticia_Tb.First();
                        ltrOgImage.Text = Turba.BLL.Constantes.AppSettings.URLAcessoSite + "Upload/Noticias/" + noticia.IdNoticia.ToString() + "/" + imagem.DsPathImagem;
                    }
                    else
                    {
                        ltrOgImage.Text = Turba.BLL.Constantes.AppSettings.URLAcessoSite + "Images/GoverneLogo250x250.png";
                    }

                    ltrOgDescription.Text = noticia.DsRelease;
                    ltrOgUrl.Text = Turba.BLL.Constantes.AppSettings.URLAcessoSite + noticia.DsUrlAmigavel;
                    ltrOgTitle.Text = noticia.DsTituloNoticia;

                    ltrAutor.Text = noticia.DsAutor;
                    ltrData.Text = (noticia.DtNoticia != null ? string.Format("{0:dd/MM/yyyy}", noticia.DtNoticia) : "");
                    ltrRelease.Text = noticia.DsRelease;
                    ltrNoticia.Text = noticia.DsNoticia;
                    ltrTitulo.Text = noticia.DsTituloNoticia;

                    List<Turba.DAO.ImagemNoticia_Tb> imagensTb = new Turba.BLL.Cadastro.BLLImagemNoticia().GetAllPorNoticia(noticia.IdNoticia).ToList();
                    rptGaleria.DataSource = imagensTb;
                    rptGaleria.DataBind();
                    rptGaleria.Visible = rptGaleria.Items.Count > 0;
                    galeria.Visible = rptGaleria.Visible;
                }
            }
        }
    }

    protected void rptGaleria_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Turba.DAO.ImagemNoticia_Tb imagemTb = (Turba.DAO.ImagemNoticia_Tb)e.Item.DataItem;
            HtmlAnchor lnkImgGaleria = (HtmlAnchor)e.Item.FindControl("lnkImgGaleria");
            HtmlImage imgGaleria = (HtmlImage)e.Item.FindControl("imgGaleria");
            lnkImgGaleria.HRef = this.ResolveClientUrl(Turba.BLL.Constantes.AppSettings.DiretorioImagensNoticia) + imagemTb.IdNoticia.ToString() + "/" + imagemTb.DsPathImagem;
            imgGaleria.Src = this.ResolveClientUrl(Turba.BLL.Constantes.AppSettings.DiretorioImagensNoticia) + imagemTb.IdNoticia.ToString() + "/thumb_" + imagemTb.DsPathImagem;
        }
    }

}
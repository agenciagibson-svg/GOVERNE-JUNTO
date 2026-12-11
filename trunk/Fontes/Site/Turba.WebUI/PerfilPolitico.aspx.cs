using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Turba.DAO;
using Turba.BLL.Constantes;
using Turba.BLL.Solicitacao;

public partial class PerfilPolitico : System.Web.UI.Page
{
    public class ComboValues
    {
        public string name { get; set; }
        public string id { get; set; }
    }

    private const int QtdRecuperacaoInicial = 10;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["id"] != null)
        {
            int idPolitico = Convert.ToInt32(Request.QueryString["id"].ToString());
            using (Turba.BLL.Cadastro.BLLUsuarioPolitico bllPolitico = new Turba.BLL.Cadastro.BLLUsuarioPolitico())
            {
                UsuarioPolitico_Tb usuario = bllPolitico.GetById(idPolitico);

                #region FOTO_DO_USUÁRIO
                if (!string.IsNullOrEmpty(usuario.Usuario_Tb.DsPathImagem))
                {
                    if (usuario.Usuario_Tb.DsPathImagem.Contains("http"))
                    {
                        imgFotoUsuario.Src = usuario.Usuario_Tb.DsPathImagem;
                    }
                    else
                    {
                        imgFotoUsuario.Src = string.Format(AppSettings.DiretorioImagensUsuario, usuario.Usuario_Tb.IdUsuario.ToString()) + usuario.Usuario_Tb.DsPathImagem;
                    }
                }
                else
                {
                    imgFotoUsuario.Src = "images/img-solicitante.png";
                }
                #endregion
                lblNomeUsuario.InnerHtml = (usuario.FlTipoPolitico == "V" ? "Vereador " : "Deputado ") + usuario.Usuario_Tb.DsNome + " - " + usuario.PartidoPolitico_Tb.DsSigla;
                lblCidadeBairro.InnerHtml = usuario.Usuario_Tb.Cidade_Tb3.DsNome + " > " + usuario.Usuario_Tb.Bairro_Tb3.DsNome;
                ltrEmail.Text = usuario.Usuario_Tb.DsEmail;
                ltrWebsite.Text = usuario.DsSitePessoal;
                pWebsite.Visible = !string.IsNullOrEmpty(usuario.DsSitePessoal);
                ltrEstadoCidadeNaturalidade.Text = usuario.Cidade_Tb.DsNome + " - " + usuario.Cidade_Tb.UF_Tb.DsUF;
                if (usuario.Usuario_Tb.DtNascimento != null)
                    ltrDtNascimento.Text = usuario.Usuario_Tb.DtNascimento.Value.ToString("dd/MM/yyyy");
                else
                    pDtNascimento.Visible = false;



                var areaInteresse = BuscarAreasInteresse(usuario.Usuario_Tb.IdUsuario);
                rptMinhasAreasInteresse.DataSource = areaInteresse;
                rptMinhasAreasInteresse.DataBind();
                rptMinhasAreasInteresse.Visible = rptMinhasAreasInteresse.Items.Count > 0;

                lblMinhasSolicitacoes.InnerHtml = string.Format("Minhas Solicitações ({0})", bllPolitico.GetQuantitySolicitacoesApoio(idPolitico).ToString());
                rptSolicitacoes.DataSource = new BLLSolicitacao().GetSolicitacoesApoioPolitico(idPolitico, 0, 10);
                rptSolicitacoes.DataBind();
                rptSolicitacoes.Visible = lblMinhasSolicitacoes.Visible = rptSolicitacoes.Items.Count > 0;
                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "QtdSolicitacoes", "var QtdSolicitacoes = " + bllPolitico.GetQuantitySolicitacoesApoio(idPolitico).ToString() + ";", true);

                rptEscritorioPolitico.DataSource = usuario.EscritorioPolitico_Tb.ToList();
                rptEscritorioPolitico.DataBind();
                rptEscritorioPolitico.Visible = rptEscritorioPolitico.Items.Count > 0;

                rptGabinete.DataSource = usuario.GabinetePolitico_Tb.ToList();
                rptGabinete.DataBind();
                rptGabinete.Visible = rptGabinete.Items.Count > 0;

                rptTelefone.DataSource = usuario.TelefonePolitico_Tb.OrderBy(p => p.FlTipoTelefone).ToList();
                rptTelefone.DataBind();
                rptTelefone.Visible = rptTelefone.Items.Count > 0;

                rptRedesSociais.DataSource = new Turba.BLL.Cadastro.BLLRedeSocial().GetRedesSociaisPorPolitico(usuario.IdUsuarioPolitico);
                rptRedesSociais.DataBind();
                rptRedesSociais.Visible = rptRedesSociais.Items.Count > 0;

                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "VarJaInseridos", "var registroInicial = " + QtdRecuperacaoInicial.ToString() + "; var quantidade = 10; var idUsuarioAtual = " + idPolitico.ToString() + ";", true);

            }
        }
    }

    protected void rptSolicitacoes_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            HtmlAnchor lnkUrl = (HtmlAnchor)e.Item.FindControl("lnkUrl");
            HtmlImage imgThumb = (HtmlImage)e.Item.FindControl("imgThumb");
            HtmlAnchor lnkUrl2 = (HtmlAnchor)e.Item.FindControl("lnkUrl2");
            Literal ltrTitulo = (Literal)e.Item.FindControl("ltrTitulo");
            Literal ltrEstadoCidade = (Literal)e.Item.FindControl("ltrEstadoCidade");
            Literal ltrSegmentoTipo = (Literal)e.Item.FindControl("ltrSegmentoTipo");
            Literal ltrDescricao = (Literal)e.Item.FindControl("ltrDescricao");
            Literal ltrNomeUsuario = (Literal)e.Item.FindControl("ltrNomeUsuario");
            SolicitacaoHome solicitacao = (SolicitacaoHome)e.Item.DataItem;

            ltrNomeUsuario.Text = solicitacao.Eleitor != null?solicitacao.Eleitor.DsNome:solicitacao.DsNomeSolicitante;
            lnkUrl.HRef = lnkUrl2.HRef = AppSettings.URLAcessoSite + solicitacao.DsUrlAmigavel;
            imgThumb.Src = string.IsNullOrEmpty(solicitacao.DsPathImagem) ? "Images/sample/articleHome.jpg" : solicitacao.DsPathImagem;
            ltrTitulo.Text = solicitacao.DsTituloSolicitacao;
            ltrEstadoCidade.Text = string.Format("{0} > {1}", solicitacao.DsNomeEstado, solicitacao.DsNomeCidade);
            ltrSegmentoTipo.Text = string.Format("{0} > {1}", solicitacao.DsSegmento, solicitacao.DsTipoSolicitacao);
            ltrDescricao.Text = solicitacao.DsSolicitacao;
        }
    }

    protected void rptTelefone_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal ltrFoneFax = (Literal)e.Item.FindControl("ltrFoneFax");
            Turba.DAO.TelefonePolitico_Tb telefone = (Turba.DAO.TelefonePolitico_Tb)e.Item.DataItem;

            ltrFoneFax.Text = telefone.FlTipoTelefone == "T" ? "Fone: " : telefone.FlTipoTelefone == "F" ? "Fax: " : "Fone/Fax: ";
        }

    }

    public List<ComboValues> BuscarAreasInteresse(int idUsuario)
    {
        IList<Turba.DAO.AreaInteresse_Tb> ListAreasInteresse = new Turba.BLL.Cadastro.BLLAreaInteresse().GetAllporUsuario(idUsuario);

        var comboValues = new List<ComboValues>();
        Turba.DAO.TipoSolicitacao_Tb tipoSolicitacaoTb;
        Turba.DAO.Segmento_Tb segmentoTb;
        Turba.DAO.Bairro_Tb bairroTb;
        Turba.DAO.Cidade_Tb cidadeTb;
        bool informouLocal;

        foreach (Turba.DAO.AreaInteresse_Tb area in ListAreasInteresse)
        {
            string descricao = "";

            tipoSolicitacaoTb = null;
            segmentoTb = null;
            bairroTb = null;
            cidadeTb = null;
            informouLocal = false;

            if (area.IdSegmento != null)
                segmentoTb = new Turba.BLL.Cadastro.BLLSegmento().GetById(Convert.ToInt32(area.IdSegmento));

            if (area.IdTipoSolicitacao != null)
                tipoSolicitacaoTb = new Turba.BLL.Solicitacao.BLLTipoSolicitacao().GetById(Convert.ToInt32(area.IdTipoSolicitacao));

            if (area.IdBairro != null)
                bairroTb = new Turba.BLL.Comparador.BLLBairro().GetById(Convert.ToInt32(area.IdBairro));

            //if (area.IdCidade != null)
                cidadeTb = new Turba.BLL.Cadastro.BLLCidade().GetById(Convert.ToInt32(area.IdCidade));

            //Segmento
            if (segmentoTb != null)
            {
                descricao += "Segmento: " + segmentoTb.DsSegmento;

                //Tipo de solicitação
                if (tipoSolicitacaoTb != null)
                    descricao += " (" + tipoSolicitacaoTb.DsTipoSolicitacao + ")";


                if (bairroTb != null)
                {
                    descricao += " em " + bairroTb.DsNome;
                    informouLocal = true;
                }

                if (cidadeTb != null)
                {
                    if (informouLocal)
                    {
                        descricao += " - " + cidadeTb.DsNome;
                    }
                    else
                    {
                        descricao += " em " + cidadeTb.DsNome;
                        informouLocal = true;
                    }

                }

                if (area.CdUF != null)
                {
                    if (informouLocal)
                    {
                        descricao += " / " + area.CdUF;
                    }
                    else
                    {
                        descricao += " em " + area.CdUF;
                    }
                }
            }

            //Bairro
            else if (bairroTb != null && cidadeTb != null && area.CdUF != null)
            {
                descricao += "Bairro: " + bairroTb.DsNome + " - " + cidadeTb.DsNome + " / " + area.CdUF;
            }

            //Cidade
            else if (cidadeTb != null && area.CdUF != null)
            {
                descricao += "Cidade: " + cidadeTb.DsNome + " / " + area.CdUF;
            }

            //Estado
            else if (area.CdUF != null)
            {
                descricao += "Estado: " + area.CdUF;
            }

            if (descricao != string.Empty)
                comboValues.Add(new ComboValues() { id = area.IdAreaInteresse.ToString(), name = descricao });
        }

        return comboValues.OrderBy(p => p.name).ToList();
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<Turba.DAO.SolicitacaoHome> BuscarSolicitacaoes(int idUsuario, int registroInicial, int quantidade)
    {
        Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao();
        IList<Turba.DAO.SolicitacaoHome> listaSolicitacoesHome = bllSolicitacao.GetSolicitacoesApoioPolitico(idUsuario, registroInicial, quantidade);
        System.Web.UI.Page pagina = new System.Web.UI.Page();
        for (int i = 0; i < listaSolicitacoesHome.Count; i++)
        {
            if (!string.IsNullOrWhiteSpace(listaSolicitacoesHome[i].DsPathImagem))
            {
                listaSolicitacoesHome[i].DsPathImagemPequena = pagina.ResolveUrl(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, listaSolicitacoesHome[i].IdSolicitacao) + "thumb_67x50_" + listaSolicitacoesHome[i].DsPathImagem).Replace("~/", "");
                listaSolicitacoesHome[i].DsPathImagem = pagina.ResolveUrl(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, listaSolicitacoesHome[i].IdSolicitacao) + "thumb_197x133_" + listaSolicitacoesHome[i].DsPathImagem).Replace("~/", "");
            }
            else
                listaSolicitacoesHome[i].DsPathImagem = "Images/sample/articleHome.jpg";
        }


        return listaSolicitacoesHome;
    }

}
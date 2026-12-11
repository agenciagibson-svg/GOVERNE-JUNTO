using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

public partial class PerfilUsuario : System.Web.UI.Page
{
    public class ComboValues
    {
        public string name { get; set; }
        public string id { get; set; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["ID"] == null)
        {
            Response.Redirect("~/Default.aspx");
        }

        if (!IsPostBack)
        {
            try
            {
                new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(Convert.ToInt32(Request.QueryString["ID"].ToString()));
            }
            catch (Exception)
            {
                Response.Redirect("~/Default.aspx", true);
            }

            Turba.DAO.Usuario_Tb usuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(Convert.ToInt32(Request.QueryString["ID"].ToString()));

            if (usuario.FlTipoUsuario == "P")
            {
                Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada = new Turba.BLL.Cadastro.BLLUsuarioPrefeitura().BuscarUsuarioPrefeituraPorIDUsuario(usuario.IdUsuario).Prefeitura_Tb.IdCidade;
                Response.Redirect("~/Default.aspx");
            }

            if (usuario.FlTipoUsuario == "V")
            {
                Response.Redirect("~/" + usuario.UsuarioPolitico_Tb.FirstOrDefault().DsUrlAmigavel);
            }

            Turba.DAO.Cidade_Tb cidade = new Turba.BLL.Cadastro.BLLCidade().GetById(Convert.ToInt32(usuario.IdCidade));
            Turba.DAO.Bairro_Tb bairro = null;
            if(usuario.IdBairro != null)
                bairro = new Turba.BLL.Comparador.BLLBairro().GetById(Convert.ToInt32(usuario.IdBairro));

            lblNomeUsuario.InnerHtml = usuario.DsNome;
            lblCidadeBairro.InnerHtml = cidade.UF_Tb.DsUF + " > " + cidade.DsNome + (bairro != null ? " > " + bairro.DsNome : "");

            //ToDo: Verificar problemas com as fotos.
            if (usuario.DsPathImagem != null && usuario.DsPathImagem.IndexOf("http") > -1)
                imgFotoUsuario.Src = usuario.DsPathImagem;
            else
                imgFotoUsuario.Src = string.IsNullOrEmpty(usuario.DsPathImagem) || !File.Exists(Server.MapPath(usuario.DsPathImagem)) ? "images/img-solicitante.png" : this.ResolveClientUrl(usuario.DsPathImagem);

            rptMinhasAreasInteresse.DataSource = BuscarAreasInteresse(usuario.IdUsuario);
            rptMinhasAreasInteresse.DataBind();
            rptMinhasAreasInteresse.Visible = rptMinhasAreasInteresse.Items.Count > 0;
            strongAreaInteresse.Visible = !rptMinhasAreasInteresse.Visible;

            Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao();
            lblMinhasSolicitacoes.InnerHtml = "Minhas solicitações (" + (new Turba.BLL.Solicitacao.BLLSolicitacao()).GetQuantitySolicitacoesPorIdUsuario(usuario.IdUsuario) + ")";
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "IdUsuario", "var idUsuarioAtual = '" + usuario.IdUsuario + "';", true);
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "QtdSolicitacoes", "var QtdSolicitacoes = '" + (new Turba.BLL.Solicitacao.BLLSolicitacao()).GetQuantitySolicitacoesPorIdUsuario(usuario.IdUsuario) + "';", true);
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
        IList<Turba.DAO.SolicitacaoHome> listaSolicitacoesHome = bllSolicitacao.GetSolicitacoesHome(null, null, null, null, null, idUsuario, null, registroInicial, quantidade);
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
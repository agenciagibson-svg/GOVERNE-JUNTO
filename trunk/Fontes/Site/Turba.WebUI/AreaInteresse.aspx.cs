using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AreaInteresse : System.Web.UI.Page
{
    public class ComboValues
    {
        public string name { get; set; }
        public string id { get; set; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //Verifica se o usuário esta logado
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
        {
            Response.Redirect("~/Default.aspx");
        }

        ltrAreaInteresseJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/AreaInteresse.js")).LastWriteTime.Ticks.ToString();

        if (!Turba.BLL.Performance.Cache.FileCacheControler.DeveExecutarPageLoad(this))
            return;

        if (!Page.IsPostBack)
        {
            Turba.DAO.Usuario_Tb usuarioTb = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);

            //Estados
            IList<Turba.DAO.UF_Tb> ListEstados = new Turba.BLL.Cadastro.BLLEstado().GetAll().ToList();
            ListEstados.Insert(0, new Turba.DAO.UF_Tb() { CdUF = "0", DsUF = "Selecione o Estado:" });
            estado.DataSource = ListEstados;
            estado.DataTextField = "DsUF";
            estado.DataValueField = "CdUF";
            estado.DataBind();

            for (int i = 0; i <= estado.Items.Count - 1; i++)
            {
                if (estado.Items[i].Value == usuarioTb.CdUF)
                {
                    estado.Items[i].Selected = true;
                    break;
                }
            }

            //Estados
            IList<Turba.DAO.Cidade_Tb> ListCidades = new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(usuarioTb.CdUF);
            cidade.DataSource = ListCidades;
            cidade.DataTextField = "DsNome";
            cidade.DataValueField = "IdCidade";
            cidade.DataBind();
            ListCidades.Insert(0, new Turba.DAO.Cidade_Tb() { IdCidade = 0, DsNome = "Selecione a Cidade:" });

            for (int i = 0; i <= cidade.Items.Count - 1; i++)
            {
                if (cidade.Items[i].Value == usuarioTb.IdCidade.ToString())
                {
                    cidade.Items[i].Selected = true;
                    break;
                }
            }

            //Estados
            IList<Turba.DAO.Bairro_Tb> ListBairro = new Turba.BLL.Comparador.BLLBairro().GetAllAtivosPorCidade(usuarioTb.IdCidade.Value);
            bairro.DataSource = ListBairro;
            bairro.DataTextField = "DsNome";
            bairro.DataValueField = "IdBairro";
            bairro.DataBind();
            ListBairro.Insert(0, new Turba.DAO.Bairro_Tb() { IdBairro = 0, DsNome = "Selecione o Bairro:" });

            for (int i = 0; i <= bairro.Items.Count - 1; i++)
            {
                if (bairro.Items[i].Value == usuarioTb.IdBairro.ToString())
                {
                    bairro.Items[i].Selected = true;
                    break;
                }
            }


            //Segmento
            IList<Turba.DAO.Segmento_Tb> ListSegmento = new Turba.BLL.Cadastro.BLLSegmento().GetAll().ToList();
            ListSegmento.Insert(0, new Turba.DAO.Segmento_Tb() { DsSegmento = "Selecione o Segmento:" });
            segmento.DataSource = ListSegmento;
            segmento.DataTextField = "DsSegmento";
            segmento.DataValueField = "IdSegmento";
            segmento.DataBind();

            List<ComboValues> interesses = BuscarAreasInteresse();

            foreach (ComboValues combo in interesses)
            {
                System.Web.UI.HtmlControls.HtmlGenericControl li = new System.Web.UI.HtmlControls.HtmlGenericControl("li");
                li.ID = combo.id;
                li.InnerHtml = "<a class='hand'>" + combo.name + "</a>";
                li.Attributes.Add("onclick", "Excluir(this)");
                li.Attributes.Add("class", "area");
                areasInteresse.Controls.Add(li);
            }

            Turba.DAO.Usuario_Tb usuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);

            chkReceberEmail.Checked = (usuario.FlReceberEmailInteresse != null ? (bool)usuario.FlReceberEmailInteresse : false);
            periodicidade.Value = (usuario.FlPeriodicidadeEnvioEmail != null ? usuario.FlPeriodicidadeEnvioEmail : "D");
        }
    }

    protected override void Render(HtmlTextWriter writer)
    {
        Turba.BLL.Performance.Cache.FileCacheControler.VerificarFileCacheControlRender(this, writer, base.Render);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static List<ComboValues> BuscarCidades(String CdUF)
    {
        IList<Turba.DAO.Cidade_Tb> cidades = new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(CdUF);

        var comboValues = new List<ComboValues>();
        comboValues.Add(new ComboValues() { id = "0", name = "Selecione a Cidade:" });
        foreach (Turba.DAO.Cidade_Tb cidade in cidades)
        {
            comboValues.Add(new ComboValues() { id = cidade.IdCidade.ToString(), name = cidade.DsNome });
        }
        return comboValues;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static List<ComboValues> BuscarBairros(int IdCidade)
    {
        IList<Turba.DAO.Bairro_Tb> bairros = new Turba.BLL.Comparador.BLLBairro().GetAllAtivosPorCidade(IdCidade);

        var comboValues = new List<ComboValues>();
        comboValues.Add(new ComboValues() { id = "0", name = "Selecione o Bairro:" });
        foreach (Turba.DAO.Bairro_Tb bairro in bairros)
        {
            comboValues.Add(new ComboValues() { id = bairro.IdBairro.ToString(), name = bairro.DsNome });
        }
        return comboValues;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static List<ComboValues> BuscarTipoSolicitacao(int IdSegmento)
    {
        IList<Turba.DAO.TipoSolicitacao_Tb> tipos = new Turba.BLL.Solicitacao.BLLTipoSolicitacao().GetAllPorSegmento(IdSegmento);

        var comboValues = new List<ComboValues>();
        comboValues.Add(new ComboValues() { id = "0", name = "Selecione o Tipo de Solicitação:" });
        foreach (Turba.DAO.TipoSolicitacao_Tb tipo in tipos)
        {
            comboValues.Add(new ComboValues() { id = tipo.IdTipoSolicitacao.ToString(), name = tipo.DsTipoSolicitacao });
        }
        return comboValues;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static List<ComboValues> BuscarAreasInteresse()
    {
        IList<Turba.DAO.AreaInteresse_Tb> ListAreasInteresse = new Turba.BLL.Cadastro.BLLAreaInteresse().GetAllporUsuario(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);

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
    public static string Inserir(string cdUF, string idCidade, string idBairro, string idSegmento, string idTipoSolicitacao)
    {
        try
        {
            Turba.DAO.AreaInteresse_Tb areaInteresseTb = new Turba.DAO.AreaInteresse_Tb();

            if (cdUF != "0")
            {
                Turba.DAO.UF_Tb ufTb = new Turba.BLL.Cadastro.BLLEstado().GetById(cdUF);
                if (ufTb == null)
                    return "Estado não encontrado!";

                areaInteresseTb.CdUF = cdUF;
            }

            if (idCidade != "0")
            {
                Turba.DAO.Cidade_Tb cidadeTb = new Turba.BLL.Cadastro.BLLCidade().GetById(Convert.ToInt32(idCidade));
                if (cidadeTb == null || cidadeTb.CdUF != cdUF)
                    return "Cidade não encontrada!";

                areaInteresseTb.IdCidade = Convert.ToInt32(idCidade);
            }

            if (idBairro != "0")
            {
                Turba.DAO.Bairro_Tb bairroTb = new Turba.BLL.Comparador.BLLBairro().GetById(Convert.ToInt32(idBairro));
                if (bairroTb == null || bairroTb.IdCidade != Convert.ToInt32(idCidade))
                    return "Bairro não encontrado!";

                areaInteresseTb.IdBairro = Convert.ToInt32(idBairro);
            }

            if (idSegmento != "0")
            {
                Turba.DAO.Segmento_Tb segmentoTb = new Turba.BLL.Cadastro.BLLSegmento().GetById(Convert.ToInt32(idSegmento));
                if (segmentoTb == null)
                    return "Segmento não encontrado!";

                areaInteresseTb.IdSegmento = Convert.ToInt32(idSegmento);
            }

            if (idTipoSolicitacao != "0")
            {
                Turba.DAO.TipoSolicitacao_Tb tipoSolicitacaoTb = new Turba.BLL.Solicitacao.BLLTipoSolicitacao().GetById(Convert.ToInt32(idTipoSolicitacao));
                if (tipoSolicitacaoTb == null || tipoSolicitacaoTb.IdSegmento != Convert.ToInt32(idSegmento))
                    return "Tipo de Solicitação não encontrada!";

                areaInteresseTb.IdTipoSolicitacao = Convert.ToInt32(idTipoSolicitacao);
            }

            areaInteresseTb.IdUsuario = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;

            using (var areaInteresseBll = new Turba.BLL.Cadastro.BLLAreaInteresse())
            {
                if (areaInteresseBll.GetAreaInteresse(areaInteresseTb.IdUsuario, 0, areaInteresseTb.CdUF, areaInteresseTb.IdBairro, areaInteresseTb.IdCidade, areaInteresseTb.IdSegmento, areaInteresseTb.IdTipoSolicitacao).Count > 0)
                {
                    return "Àrea de interesse já cadastrada!";
                }

                areaInteresseBll.Gravar(areaInteresseTb);
            }

            return "SUCESSO"; //Sucesso

        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return "ERRO"; //Exceção
        }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static int ExcluirInteresse(string idAreaInteresse)
    {
        try
        {
            Turba.BLL.Cadastro.BLLAreaInteresse bllAreaInteresse = new Turba.BLL.Cadastro.BLLAreaInteresse();
            Turba.DAO.AreaInteresse_Tb areaInteresseTb = bllAreaInteresse.GetById(Convert.ToInt32(idAreaInteresse));

            if (areaInteresseTb == null)
                return 1;

            bllAreaInteresse.Delete(areaInteresseTb);

            return 0; //Sucesso
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1; //Exceção
        }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static int AlterarCadastro(bool receberEmail, string periodo)
    {
        try
        {
            Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia();
            Turba.DAO.Usuario_Tb usuario = bllUsuario.GetById(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);

            usuario.FlReceberEmailInteresse = receberEmail;
            usuario.FlPeriodicidadeEnvioEmail = periodo;

            bllUsuario.Gravar(usuario);

            return 0; //Sucesso

        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return -1; //Exceção
        }
    }
}
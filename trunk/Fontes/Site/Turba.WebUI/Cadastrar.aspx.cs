using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Cadastrar : FormBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Turba.BLL.Performance.Cache.FileCacheControler.DeveExecutarPageLoad(this))
            return;

        ltrCadastrarJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Cadastrar.js")).LastWriteTime.Ticks.ToString();

        if (!IsPostBack)
        {
            //Preenche os estados
            ddlEstado.DataSource = new Turba.BLL.Cadastro.BLLEstado().GetAllAtivados();
            ddlEstado.DataValueField = "CdUF";
            ddlEstado.DataTextField = "DsUF";
            ddlEstado.DataBind();
            ddlEstado.Items.Insert(0, new ListItem("Selecione um estado", ""));
        }
    }

    protected override void Render(HtmlTextWriter writer)
    {
        Turba.BLL.Performance.Cache.FileCacheControler.VerificarFileCacheControlRender(this, writer, base.Render);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string EfetuarCadastro(string cidade, string estado, string bairro, string nome, string email, string emailConfirmacao, string senha, string senhaConfirmacao, bool termoAceiteLido, string sexo)
    {
        try
        {
            int idCidade = -1;

            if (string.IsNullOrWhiteSpace(nome))
                return "Informe o nome.";

            if (email != emailConfirmacao)
                return "O e-mail informado é diferente do de confirmação.";

            if (!Turba.BLL.Utilitarios.Validacao.ValidarEmail(email))
                return "E-mail inválido!.";

            if (string.IsNullOrWhiteSpace(estado))
                return "Preencha o estado corretamente.";

            if (string.IsNullOrWhiteSpace(senha))
                return "informe a senha corretamente.";

            if (string.IsNullOrWhiteSpace(cidade))
                return "Informe a cidade.";

            // TODO: Verificar robo de quebrar senha no login.
            if (!Turba.BLL.Utilitarios.Validacao.ValidarSenhaValida(nome, senha))
                return "A senha informada não atende os critérios de segurança. Ela deve pelo menos um numero. Informe outra por favor..";

            if (senha != senhaConfirmacao)
                return "A senha informada é diferente da senha de confirmação.";

            if (!termoAceiteLido)
                return "Aceite o termo de prosseguir.";

            if (!int.TryParse(cidade, out idCidade))
                return "Cidade inválida.";

            Turba.DAO.Cidade_Tb cidadeTb = new Turba.BLL.Cadastro.BLLCidade().GetById(idCidade);
            if (cidadeTb == null)
                return "Cidade inválida.";

            if (new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetByEmail(email, Turba.BLL.Autenticacao.TipoLogin.Turba) != null)
                return "E-mail já cadastrado no sistema.";

            Turba.DAO.Usuario_Tb usuarioTb = new Turba.DAO.Usuario_Tb()
            {
                FlTipoUsuario = "C",
                DsNome = nome,
                DsEmail = email,
                DsSenha = senha,
                FlForcarAlterarSenha = false,
                //CdUF = cidadeTb.CdUF,
                FlFormularioPreenchido = false,
                DtAlteracao = DateTime.Now,
                DtCadastro = DateTime.Now,
                DtNascimento = DateTime.Now,
                DtUltimaAlteracaoSenha = DateTime.Now,
                DtUltimoAcesso = DateTime.Now,
                FlTipoLogin = (short)Turba.BLL.Autenticacao.TipoLogin.Turba,
                FlEmailConfirmado = false,
                IdCidade = cidadeTb.IdCidade,
                CdUF = cidadeTb.CdUF,
                IdBairro = (!string.IsNullOrEmpty(bairro) ? new Turba.BLL.Comparador.BLLBairro().GetById(Convert.ToInt32(bairro)).IdBairro : (int?)null),
                CdSexo = sexo
            };

            using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
            {
                bllUsuario.Gravar(usuarioTb, true);
                usuarioTb.DsUrlAmigavel = Turba.BLL.Utilitarios.Formatar.GerarUrlAmigavel(usuarioTb);
                bllUsuario.Gravar(usuarioTb, true);
            }
            if (Turba.BLL.Constantes.AppSettings.UtilizarValidacaoPorEmail)
            {
                return "SUCESSO";
            }
            else
            {
                return "SUCESSO2";
            }

        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return "Ocorreu um erro no sistema. Tente mais tarde.";
        }

    }

    //TODO: centralizar a busca de cidades por estado
    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string RecuperaCidades(string CDUf)
    {
        AjaxHelper ajaxHelper = new AjaxHelper();
        if (CDUf.Length != 2)
        {
            ajaxHelper.StatusCode = "1";
            ajaxHelper.Data = "Código do estado inválido.";
        }
        else
        {
            IList<AjaxCidadeHelper> cidades = null;
            //tento encontrar as cidades para este estado
            using (Turba.BLL.Cadastro.BLLCidade bllCidade = new Turba.BLL.Cadastro.BLLCidade())
            {
                cidades = bllCidade.GetAllAtivosPorEstado(CDUf)
                    .Select(p => new AjaxCidadeHelper() { IdCidade = p.IdCidade.ToString(), DsNome = p.DsNome })
                    .ToList();
            }
            if (cidades.Count > 0)
            {
                ajaxHelper.StatusCode = "0";
                ajaxHelper.Data = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(cidades);
            }
            else
            {
                ajaxHelper.StatusCode = "1";
                ajaxHelper.Data = "Não foi possível localizar nenhuma cidade para o estado selecionado.";
            }
        }
        return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ajaxHelper);
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string Recuperabairros(int idCidade)
    {
        AjaxHelper ajaxHelper = new AjaxHelper();
        if (idCidade <= 0)
        {
            ajaxHelper.StatusCode = "1";
            ajaxHelper.Data = "Código de cidade inválido.";
        }
        else
        {
            IList<AjaxBairroHelper> bairros = null;
            //tento encontrar as cidades para este estado
            using (Turba.BLL.Cadastro.BLLCidade bllCidade = new Turba.BLL.Cadastro.BLLCidade())
            {
                bairros = bllCidade.GetById(idCidade).Bairro_Tb
                    .Select(p => new AjaxBairroHelper() { IdBairro = p.IdBairro.ToString(), DsBairro = p.DsNome })
                    .OrderBy(p => p.DsBairro)
                    .ToList();
            }
            if (bairros.Count > 0)
            {
                ajaxHelper.StatusCode = "0";
                ajaxHelper.Data = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(bairros);
            }
            else
            {
                ajaxHelper.StatusCode = "1";
                ajaxHelper.Data = "Não foi possível localizar nenhum bairro para a cidade selecionada.";
            }
        }
        return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ajaxHelper);
    }

    class AjaxHelper
    {
        public string StatusCode { get; set; }
        public string Data { get; set; }
    }

    class AjaxCidadeHelper
    {
        public string IdCidade { get; set; }
        public string DsNome { get; set; }
    }

    class AjaxBairroHelper
    {
        public string IdBairro { get; set; }
        public string DsBairro { get; set; }
    }

}
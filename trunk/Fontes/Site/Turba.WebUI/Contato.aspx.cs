using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Turba.BLL;
using Turba.BLL.Utilitarios;
using System.Configuration;


public partial class Contato : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Turba.BLL.Performance.Cache.FileCacheControler.DeveExecutarPageLoad(this))
            return;

        ltrContatoJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Contato.js")).LastWriteTime.Ticks.ToString();
    }

    protected override void Render(HtmlTextWriter writer)
    {
        Turba.BLL.Performance.Cache.FileCacheControler.VerificarFileCacheControlRender(this, writer, base.Render);
    }

    public class ComparadorRetorno
    {
        public string titulo { get; set; }
        public int valorTotal { get; set; }
        public List<Categoria> categorias { get; set; }

    }

    public class Categoria
    {
        public string nome { get; set; }
        public int valorTotal { get; set; }
        public List<Object> itens { get; set; }
    }

    public class ComboValues
    {
        public string name { get; set; }
        public string id { get; set; }
        public ComboValues(String id, String name)
        {
            this.id = id;
            this.name = name;
        }
        public ComboValues()
        {
        }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string EfetuarContato(int cidade, string nome, string email, string telefone, string assunto, string mensagem)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(nome))
                return "Informe o nome."; //Falha no preenchimento dos dados do formulário
            if (!Turba.BLL.Utilitarios.Validacao.ValidarEmail(email))
                return "Informe o email de contato."; //Falha no preenchimento dos dados do formulário
            if (string.IsNullOrWhiteSpace(telefone))
                return "Informe o telefone.";//Falha no preenchimento dos dados do formulário
            if (string.IsNullOrWhiteSpace(assunto))
                return "Informe o assunto";//Falha no preenchimento dos dados do formulário
            if (string.IsNullOrWhiteSpace(mensagem))
                return "Preencha a mensagem.";//Falha no preenchimento dos dados do formulário

            Turba.DAO.Cidade_Tb cidadeTb = new Turba.BLL.Cadastro.BLLCidade().GetById(cidade);
            if (cidadeTb == null)
                return "Cidade não encontrada!"; //Falha no preenchimento dos dados do formulário


            Turba.DAO.Contato_Tb contatotb = new Turba.DAO.Contato_Tb()
            {
                DsNome = nome,
                DsEmail = email,
                IdCidade = cidade,
                DsAssunto = assunto,
                DsTelefone = telefone,
                DsMensagem = mensagem,
                DtCadastro = DateTime.Now,
            };

            EnvioEmailContato(nome, email, assunto, mensagem, cidadeTb.DsNome, cidadeTb.CdUF, telefone);

            new Turba.BLL.Cadastro.BLLContato().Gravar(contatotb, true);
            return "SUCESSO"; //Sucesso

        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return "ERRO"; //Exceção
        }
    }

    private static void EnvioEmailContato(string nome, string email, string assunto, string mensagem, string nomeCidade, string cdUF, string telefone)
    {
        Turba.BLL.Utilitarios.Email enviarEmail = new Turba.BLL.Utilitarios.Email();
        Turba.SessionController.ContatoSession.NomeUsuario = nome;
        Turba.SessionController.ContatoSession.EmailEnvio = email;
        Turba.SessionController.ContatoSession.Assunto = assunto;
        Turba.SessionController.ContatoSession.Mensagem = mensagem;
        Turba.SessionController.ContatoSession.NomeCidade = nomeCidade;
        Turba.SessionController.ContatoSession.CdUF = cdUF;
        Turba.SessionController.ContatoSession.Telefone = telefone;

        enviarEmail.To.Add(Turba.BLL.Constantes.AppSettings.EmailContato);
        enviarEmail.Subject = "[OSUberlandia - Contato] - " + assunto;
        enviarEmail.TemplateBody = "Template/EmailContato.aspx";
        enviarEmail.EmailRemetente = email;
        enviarEmail.NomeRemetente = nome;
        enviarEmail.EnviaEmail();
        Turba.SessionController.ContatoSession.ClearSession();
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static List<ComboValues> getCity(String stateId)
    {
        IList<Turba.DAO.Cidade_Tb> cidades = new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(stateId);
        var comboValues = new List<ComboValues>();
        foreach (Turba.DAO.Cidade_Tb cidade in cidades)
        {
            comboValues.Add(new ComboValues(cidade.IdCidade.ToString(), cidade.DsNome));
        }
        return comboValues;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<ComboValues> getState()
    {
        return new Turba.BLL.Cadastro.BLLEstado().GetAll().Select(p => new ComboValues() { id = p.CdUF, name = p.DsUF }).ToList();
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<ComboValues> getAssunto()
    {
        return new Turba.BLL.Cadastro.BLLEstado().GetAll().Select(p => new ComboValues() { id = p.CdUF, name = p.DsUF }).ToList();
    }


    ///disparar e-mail informando contato e e-mail de cadastro parar o administrador

}
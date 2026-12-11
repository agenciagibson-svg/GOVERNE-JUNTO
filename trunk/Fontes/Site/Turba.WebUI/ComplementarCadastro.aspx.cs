using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using Turba.BLL.Utilitarios;
using System.IO;
using System.Web.Script.Serialization;

public partial class ComplementarCadastro : System.Web.UI.Page
{
    bool direcionarCadastroSolicitacao = false;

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

        ltrComplementarCadastroJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Default.js")).LastWriteTime.Ticks.ToString();

        //Todo: Falta desativar os campos de alteração de e-mail, senha, foto e data de aniversário quando o login for do facebook e gmail.
        bool isFacebookOrGoogle = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoLogin == Turba.BLL.Autenticacao.TipoLogin.Facebook || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoLogin == Turba.BLL.Autenticacao.TipoLogin.GoogleAccount;



        Page.Form.Enctype = "multipart/form-data";

        if (!Turba.BLL.Performance.Cache.FileCacheControler.DeveExecutarPageLoad(this))
            return;

        if (!Page.IsPostBack)
        {
            CarregarUsuarioLogado();

            if (isFacebookOrGoogle)
            {
                liBlocoUploadFoto.Visible = false;
                txtEmail.Disabled = !string.IsNullOrWhiteSpace(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.DsEmail);
            }
        }

        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DefinicoesFileUpload", "var tamanhoMaximoArquivo = " + Turba.BLL.Constantes.AppSettings.TamanhoMaximoEmBytesArquivoUpload + "; var extensoesPermitidas = [" + string.Join(", ", Turba.BLL.Constantes.AppSettings.ExtensaoImagem.Select(p => "\"" + p.Substring(1) + "\"")) + "];", true);

        direcionarCadastroSolicitacao = this.Request.QueryString["msg"] != null;
    }

    protected override void Render(HtmlTextWriter writer)
    {
        Turba.BLL.Performance.Cache.FileCacheControler.VerificarFileCacheControlRender(this, writer, base.Render);
    }

    public void CarregarUsuarioLogado()
    {
        Turba.DAO.Usuario_Tb usuario = null;
        int cep = 0;

        usuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);

        if (string.IsNullOrWhiteSpace(usuario.DsPathImagem) || usuario.DsPathImagem.ToLower().Contains("http") || (int)usuario.FlTipoLogin != (int)Turba.BLL.Autenticacao.TipoLogin.Turba)
        {
            lnkRemoverFoto.Visible = false;
        }

        txtNome.Value = usuario.DsNome;
        txtApelido.Value = usuario.DsApelido;
        txtEndereco.Value = usuario.DsLogradouro;
        txtNumero.Value = usuario.NrLogradouro;
        txtComplemento.Value = usuario.DsComplemento;
        txtNascimento.Value = (usuario.DtNascimento != null ? string.Format("{0:dd/MM/yyyy}", usuario.DtNascimento) : "");
        txtCpf.Value = Formatar.FormatarCPF(usuario.NrCPF);
        txtRG.Value = usuario.NrRG;
        txtTelefone.Value = Formatar.FormatarTelefone(usuario.DsTelefone);
        txtEmail.Value = usuario.DsEmail;
        int.TryParse(usuario.NrCep, out cep);
        txtCep.Value = cep == 0 ? "" : Formatar.FormatarCEP(cep);
        radMasc.Checked = usuario.CdSexo == "M";
        radFem.Checked = usuario.CdSexo == "F";
        if (usuario.DsPathImagem != null)
        {
            //Verifico se é http
            if (usuario.DsPathImagem.ToLower().Contains("http"))
            {
                imgFotoUsuario.Src = usuario.DsPathImagem;
            }
            else
            {
                imgFotoUsuario.Src = string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensUsuario, usuario.IdUsuario.ToString()) + usuario.DsPathImagem;
            }
        }
        else
        {
            imgFotoUsuario.Src = "images/img-solicitante.png";
        }

        //Estados
        IList<Turba.DAO.UF_Tb> ListEstados = new Turba.BLL.Cadastro.BLLEstado().GetAll().ToList();
        ListEstados.Insert(0, new Turba.DAO.UF_Tb() { CdUF = "0", DsUF = "Selecione o Estado:" });
        estado.DataSource = ListEstados;
        estado.DataTextField = "DsUF";
        estado.DataValueField = "CdUF";
        estado.DataBind();

        for (int i = 0; i <= estado.Items.Count - 1; i++)
        {
            if (estado.Items[i].Value == usuario.CdUF)
            {
                estado.Items[i].Selected = true;
                break;
            }
        }

        //Estados
        IList<Turba.DAO.Cidade_Tb> ListCidades = new Turba.BLL.Cadastro.BLLCidade().GetAllEstado(usuario.CdUF);
        cidade.DataSource = ListCidades;
        cidade.DataTextField = "DsNome";
        cidade.DataValueField = "IdCidade";
        cidade.DataBind();
        ListCidades.Insert(0, new Turba.DAO.Cidade_Tb() { IdCidade = 0, DsNome = "Selecione a Cidade:" });

        for (int i = 0; i <= cidade.Items.Count - 1; i++)
        {
            if (cidade.Items[i].Value == usuario.IdCidade.ToString())
            {
                cidade.Items[i].Selected = true;
                break;
            }
        }

        //Estados
        IList<Turba.DAO.Bairro_Tb> ListBairro = new Turba.BLL.Comparador.BLLBairro().GetAllAtivosPorCidade(usuario.IdCidade.Value);
        ListBairro.Insert(0, new Turba.DAO.Bairro_Tb() { IdBairro = 0, DsNome = "Selecione o Bairro:" });
        bairro.DataSource = ListBairro;
        bairro.DataTextField = "DsNome";
        bairro.DataValueField = "IdBairro";
        bairro.DataBind();

        for (int i = 0; i <= bairro.Items.Count - 1; i++)
        {
            if (bairro.Items[i].Value == usuario.IdBairro.ToString())
            {
                bairro.Items[i].Selected = true;
                break;
            }
        }

        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
        {
            liDtNascimento.Visible = false;
            divDadosSolicitante.Visible = false;
            ulDadosSolicitante.Visible = false;//*/
            htmlLiSexo.Visible = false;
        }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string ExcluirFoto()
    {
        new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().DeletarFoto(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);
        return "";
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static List<ComboValues> BuscarCidades(String CdUF)
    {
        IList<Turba.DAO.Cidade_Tb> cidades = new Turba.BLL.Cadastro.BLLCidade().GetAllEstado(CdUF);

        var comboValues = new List<ComboValues>();
        comboValues.Add(new ComboValues() { id = "0", name = "Selecione sua Cidade:" });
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
        comboValues.Add(new ComboValues() { id = "0", name = "Selecione seu Bairro:" });
        foreach (Turba.DAO.Bairro_Tb bairro in bairros)
        {
            comboValues.Add(new ComboValues() { id = bairro.IdBairro.ToString(), name = bairro.DsNome });
        }
        return comboValues;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string SalvarCadastro(string nome, string apelido, string cep, string sexo, string estado, string cidade, string bairro, string endereco, string numero, string complemento, string nascimento, string cpf, string rg, string telefone, string email, string senha, string dsPathImagem, Turba.BLL.Autenticacao.BLLUsuarioPersistencia.Imagem_Crop dadosCrop, bool direcionarSolicitacao)
    {
        Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia();
        Turba.DAO.Usuario_Tb usuarioTb = bllUsuario.GetById(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);
        DateTime dtNascimento = DateTime.MinValue;

        try
        {
            if (string.IsNullOrWhiteSpace(nome))
                return "Campo nome é obrigatório.";
            //if (string.IsNullOrWhiteSpace(cep))
            //    return "Campo CEP é obrigatório.";
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
            {
                if ((string.IsNullOrWhiteSpace(estado) || estado == "0"))
                    return "Campo estado é obrigatório.";
                if ((string.IsNullOrWhiteSpace(cidade) || cidade == "0"))
                    return "Campo cidade é obrigatório.";
                if ((string.IsNullOrWhiteSpace(bairro) || bairro == "0"))
                    return "Campo bairro é obrigatório.";
            }

            if(string.IsNullOrEmpty(sexo) &&  Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
            {
                return "Por favor, selecione um sexo.";
            }

            //if (string.IsNullOrWhiteSpace(endereco))
            //    return "Campo endereço é obrigatório.";
            //if (string.IsNullOrWhiteSpace(numero))
            //    return "Campo número é obrigatório.";
            if (string.IsNullOrWhiteSpace(nascimento) || (!DateTime.TryParse(nascimento, out dtNascimento)))
                return "Campo data de nascimento é obrigatório.";
            if (!Turba.BLL.Utilitarios.Validacao.ValidarEmail(email))
                return "E-mail incorreto.";
            if (!VerificarEmailCadastrado(email))
                return "E-mail já existente.";
            //if (!string.IsNullOrWhiteSpace(cpf) && !Turba.BLL.Utilitarios.Validacao.ValidarCPF(Formatar.RemoverFormatacao(cpf)))
            //    return "CPF inválido.";
            //if (string.IsNullOrWhiteSpace(cpf) && !VerificarCpfCadastrado(Formatar.RemoverFormatacao(cpf)))
            //    return "CPF já cadastrado.";

            Turba.DAO.Cidade_Tb cidadeTb = null;
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
            {
                cidadeTb = new Turba.BLL.Cadastro.BLLCidade().GetById(Convert.ToInt32(cidade));
                if (cidadeTb == null || cidadeTb.CdUF != estado)
                    return "Erro ao localizar a cidade.";
            }
            else
            {
                cidadeTb = new Turba.BLL.Cadastro.BLLCidade().GetById(Convert.ToInt32(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdCidade));
            }

            Turba.DAO.UF_Tb ufTb = null;
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
            {
                ufTb = new Turba.BLL.Cadastro.BLLEstado().GetById(estado);
                if (ufTb == null)
                    return "Erro ao localizar o estado.";
            }
            else
            {
                ufTb = cidadeTb.UF_Tb;
            }

            Turba.DAO.Bairro_Tb bairroTb = null;
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
            {
                bairroTb = new Turba.BLL.Comparador.BLLBairro().GetById(Convert.ToInt32(bairro));
                if (bairroTb == null || bairroTb.IdCidade != Convert.ToInt32(cidade))
                    return "Erro ao localizar o bairro.";
            }

            if (!string.IsNullOrEmpty(senha) && !Turba.BLL.Utilitarios.Validacao.ValidarSenhaValida(nome, senha))
                return "Senha inválida.";
            bool alterandoEmail = email != usuarioTb.DsEmail;

            usuarioTb.CdUF = ufTb.CdUF;
            usuarioTb.DsApelido = apelido;
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
                usuarioTb.DsBairro = bairroTb.DsNome;
            usuarioTb.DsCidade = cidadeTb.DsNome;
            usuarioTb.DsComplemento = complemento;
            usuarioTb.NrCep = Formatar.RemoverFormatacao(cep);
            //usuarioTb.DsEmail = email; //Removido pois agora o e-mail só é trocado após acessar o link
            usuarioTb.DsLogradouro = endereco;
            usuarioTb.DsNome = nome;
            usuarioTb.DsTelefone = Formatar.RemoverFormatacao(telefone);
            usuarioTb.DtNascimento = dtNascimento;
            usuarioTb.DtAlteracao = DateTime.Now;
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura)
                usuarioTb.IdBairro = bairroTb.IdBairro;
            usuarioTb.IdCidade = cidadeTb.IdCidade;
            usuarioTb.IdUsuarioAlteracao = usuarioTb.IdUsuario;
            usuarioTb.NrCPF = Formatar.RemoverFormatacao(cpf);
            usuarioTb.NrLogradouro = numero;
            usuarioTb.NrRG = Formatar.RemoverFormatacao(rg);
            usuarioTb.FlFormularioPreenchido = true;
            usuarioTb.CdSexo = sexo;

            if (!string.IsNullOrEmpty(dsPathImagem))
            {
                usuarioTb.DsPathImagem = dsPathImagem;
            }

            bllUsuario.Gravar(usuarioTb, senha, dsPathImagem, dadosCrop, email);

            if (direcionarSolicitacao)
                return "REDIRECIONAR";

            if (alterandoEmail)
                return "SUCESSO2"; //Sucesso
            return "SUCESSO";

        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            return "Ocorreu um erro no sistema. Favor tentar mais tarde."; //Exceção
        }
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static EnderecoTipo RetornaEndereco(string cep)
    {
        Turba.BLL.Utilitarios.EnderecoTipo retorno = new EnderecoTipo();
        string strEndereco = Turba.BLL.Utilitarios.Endereco.RetornaEndereco(cep);
        JavaScriptSerializer js = new JavaScriptSerializer();
        retorno = (EnderecoTipo)js.Deserialize<EnderecoTipo>(strEndereco);
        return retorno;

    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static bool VerificarCpfCadastrado(string cpf)
    {
        Turba.DAO.Usuario_Tb usuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetByCPF(Formatar.RemoverFormatacao(cpf));

        if (usuario == null || usuario.IdUsuario == Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario)
            return true;
        else
            return false;

    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static bool VerificarEmailCadastrado(string email)
    {
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual != null)
        {
            Turba.DAO.Usuario_Tb usuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);

            if (email.ToLower().Trim() != usuario.DsEmail.ToLower().Trim())
            {
                Turba.DAO.Usuario_Tb outroUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetByEmail(email, Turba.BLL.Autenticacao.TipoLogin.Turba);

                if (outroUsuario == null || outroUsuario.IdUsuario == Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario)
                    return true;
                else
                    return false;
            }
            else
                return true;
        }
        else
            return false;
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static string ExcluirImagem(string fileName)
    {
        FileInfo file = new FileInfo(fileName);

        fileName = HttpContext.Current.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioUploadTemporario) + file.Name;

        if (System.IO.File.Exists(fileName))
        {
            try
            {
                System.IO.File.Delete(fileName);
            }
            catch (System.IO.IOException e)
            {
                return e.Message;
            }
        }
        else
            return "Arquivo não pode ser excluído";

        return "";
    }

}
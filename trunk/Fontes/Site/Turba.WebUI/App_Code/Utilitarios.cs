using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using Turba.DAO;
using Turba.BLL;

/// <summary>
/// Summary description for Utilitarios
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.Web.Script.Services.ScriptService]
public class Utilitarios : System.Web.Services.WebService
{

    public Utilitarios()
    {
        //InitializeComponent(); 
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public List<Turba.DAO.Ajax.Trecho> GetTrechos(int? idUsuario, DateTime? data = null)
    {
        DateTime dataFiltro = DateTime.Now.Date;
        if (data != null)
            dataFiltro = data.Value.Date;
        using (Turba.BLL.Autenticacao.BLLLocalizacaoTrecho bllTrecho = new Turba.BLL.Autenticacao.BLLLocalizacaoTrecho())
        {
            return bllTrecho.GetTrechos(idUsuario, dataFiltro) as List<Turba.DAO.Ajax.Trecho>;
        }
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public List<Turba.DAO.Ajax.LocalizacaoUsuario> GetLocalizacaoPontosAssessor(int idUsuario)
    {
        using (Turba.BLL.Autenticacao.BLLLocalizacaoUsuario bllLocalizacao = new Turba.BLL.Autenticacao.BLLLocalizacaoUsuario())
        {
            return bllLocalizacao.GetPontosLocalizacaoUsuario(idUsuario)
                .Select(p => new Turba.DAO.Ajax.LocalizacaoUsuario()
                {
                    DtCriacao = p.DtCriacao,
                    IdUsuario = p.IdUsuario,
                    StrDtCriacao = p.DtCriacao.ToString("dd/MM/yyyy HH:mm:ss"),
                    VrLatitude = p.VrLatitude,
                    VrLongitude = p.VrLongitude
                }).ToList();
        }
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public void AtualizaDtUltimoLogin(int idUsuario)
    {
        using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllusuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
        {
            Usuario_Tb u = bllusuario.GetById(idUsuario);
            u.DtUltimoAcesso = DateTime.Now;
            bllusuario.Gravar(u);
        }
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public JsonReturnObject AtualizaPosicaoGPS(int idUsuario, string vrLatitudade, string vrLongitude)
    {
        JsonReturnObject jro = new JsonReturnObject();
        try
        {
            using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
            {
                using (Turba.BLL.Autenticacao.BLLLocalizacaoUsuario bllLocalizacao = bllUsuario.CriarObjetoNoMesmoContexto<Turba.BLL.Autenticacao.BLLLocalizacaoUsuario>())
                {
                    bllLocalizacao.Inserir(vrLatitudade, vrLongitude, idUsuario);

                    Turba.DAO.Usuario_Tb usuarioTb = bllUsuario.GetById(idUsuario);
                    usuarioTb.VrLatitude = vrLatitudade;
                    usuarioTb.VrLongitude = vrLongitude;
                    usuarioTb.FlPermiteLocalizacao = true;
                    bllUsuario.Gravar(usuarioTb);
                    jro.Status = 200;
                    jro.Data = string.Format("New pos: lat={0}, lng={1}", vrLatitudade, vrLongitude);
                }
            }
        }
        catch (Exception ex)
        {
            jro.Status = 500;
            jro.Data = ex.Message;
        }
        return jro;
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public JsonReturnObject RecuperaDadosCep(string cep)
    {
        JsonReturnObject jro = new JsonReturnObject()
        {
            Data = null,
            Status = 200
        };

        try
        {
            jro.Data = Turba.BLL.Utilitarios.Endereco.RetornaDadosCep(cep.Replace("-", "").Replace(".", ""));
        }
        catch (Exception ex)
        {
            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            jro.Status = 500;
            jro.Data = ex.Message;
        }

        return jro;
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public JsonReturnObject AtualizaExibePosicao(int idUsuario, bool flExibePosicao)
    {
        JsonReturnObject jro = new JsonReturnObject();
        try
        {
            using (Turba.BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia())
            {
                Turba.DAO.Usuario_Tb usuarioTb = bllUsuario.GetById(idUsuario);
                usuarioTb.FlPermiteLocalizacao = flExibePosicao;
                bllUsuario.Gravar(usuarioTb);
                jro.Status = 200;
                jro.Data = null;
            }
        }
        catch (Exception ex)
        {
            jro.Status = 500;
            jro.Data = ex.Message;
        }
        return jro;
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public List<Turba.DAO.Ajax.Cidade> RecuperaCidades(string cdUf)
    {
        return new Turba.BLL.Cadastro.BLLCidade().GetAllEstado(cdUf).Select(p => new Turba.DAO.Ajax.Cidade()
        {
            DsNome = p.DsNome,
            IdCidade = p.IdCidade
        }).ToList();
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public List<Turba.DAO.Ajax.Cidade> RecuperaCidadesAtivas(string cdUf)
    {
        return new Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(cdUf).Select(p => new Turba.DAO.Ajax.Cidade()
        {
            DsNome = p.DsNome,
            IdCidade = p.IdCidade
        }).ToList();
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public List<Turba.DAO.Ajax.Bairro> RecuperaBairros(int idCidade)
    {
        return new Turba.BLL.Comparador.BLLBairro().GetAllAtivosPorCidade(idCidade)
            .Select(bairro => new Turba.DAO.Ajax.Bairro()
            {
                DsNome = bairro.DsNome,
                IdBairro = bairro.IdBairro
            }).ToList();
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public List<Turba.DAO.SolicitacaoCompleta> GetSolicitacoesDia(int dia, int mes, int ano, int idUsuarioPolitico, int? idUsuarioAssessor)
    {
        DateTime dataInicio = new DateTime(ano, mes, dia, 0, 0, 0);
        DateTime dataTermino = new DateTime(ano, mes, dia, 23, 59, 59);
        return (List<Turba.DAO.SolicitacaoCompleta>)new Turba.BLL.Solicitacao.BLLSolicitacao().RecuperaSolicitacoes(idUsuarioPolitico, idUsuarioAssessor, dataInicio, dataTermino)
            .Select(p => new Turba.DAO.SolicitacaoCompleta()
            {
                DsTituloSolicitacao = p.DsTituloSolicitacao,
                DtInicio = p.DataInicio,
                DtTermino = p.DataTermino,
                DsUrlAmigavel = p.DsUrlAmigavel
            }).ToList();
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public List<int> GetDiasComAtividade(int mes, int ano, int idUsuarioPolitico, int? idUsuarioAssessor)
    {
        if (mes < 1 || mes > 12)
            return new List<int>();
        DateTime dataInicio = new DateTime(ano, mes, 1, 0, 0, 0);
        DateTime dataTermino = dataInicio.AddMonths(1).AddSeconds(-1);
        return new Turba.BLL.Solicitacao.BLLSolicitacao().RecuperaSolicitacoes(idUsuarioPolitico, idUsuarioAssessor, dataInicio, dataTermino)
            .Select(p => Convert.ToInt32(p.DataInicio.Value.ToString("dd"))).ToList();
    }

}

public class JsonReturnObject
{
    public int Status;
    public object Data;
}
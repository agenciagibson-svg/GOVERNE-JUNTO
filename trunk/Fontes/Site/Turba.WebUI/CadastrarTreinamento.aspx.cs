using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CadastrarTreinamento : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        IList<Turba.DAO.Treinamento_Tb> treinamentos = new Turba.BLL.Treinamento.BLLTreinamento().GetBySolicitante(Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);
        rptTreinamentos.DataSource = treinamentos;
        rptTreinamentos.DataBind();
        rptTreinamentos.Visible = rptTreinamentos.Items.Count > 0;

        int mes, ano;
        mes = DateTime.Now.Month;
        ano = DateTime.Now.Year;
        IList<Turba.DAO.Feriado_Tb> feriadosMes = new Turba.BLL.Feriado.BLLFeriado().GetFeriadosMes();

        IList<Turba.DAO.Feriado.FeriadoCompleto> diasComerciais = feriadosMes.Where(p => p.FlComercial)
            .Select(p => new Turba.DAO.Feriado.FeriadoCompleto()
            {
                DsFeriado = p.DsFeriado,
                DtFeriado = p.DtFeriado,
                FlComercial = p.FlComercial
            }).ToList();

        IList<Turba.DAO.Feriado.FeriadoCompleto> feriados = feriadosMes.Where(p => !p.FlComercial)
            .Select(p => new Turba.DAO.Feriado.FeriadoCompleto()
            {
                DsFeriado = p.DsFeriado,
                DtFeriado = p.DtFeriado,
                FlComercial = p.FlComercial
            }).ToList();
        IList<Turba.DAO.Feriado.FeriadoCompleto> agendados = treinamentos.Select(p => new Turba.DAO.Feriado.FeriadoCompleto()
        {
            DsFeriado = "Treinamento já agendado nesta data.",
            DtFeriado = p.DtTreinamento,
            FlComercial = false
        }).ToList();

        DateTime dtSolicitacao = DateTime.Now;
        while (!IsDiaValido(dtSolicitacao, feriadosMes, treinamentos))
            dtSolicitacao = dtSolicitacao.AddDays(1);

        txtDtTreinamento.Value = dtSolicitacao.ToString("dd/MM/yyyy");

        rptHorarios.DataSource = new Turba.BLL.Treinamento.BLLTreinamentoConfiguracaoHorario().GetHorarios(dtSolicitacao, Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);
        rptHorarios.DataBind();

        txtNome.Value = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.DsNome;
        txtEmail.Value = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.DsEmail;

        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "DiasComerciais", string.Format("var diasComerciais = {0};", new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(diasComerciais)), true);
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Feriados", string.Format("var feriados = {0};", new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(feriados)), true);
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "JaAgendados", string.Format("var agendados = {0};", new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(agendados)), true);
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet=false, ResponseFormat=System.Web.Script.Services.ResponseFormat.Json)]
    public static Turba.DAO.JsonReturnObject RecuperaHorariosData(string data)
    {
        Turba.DAO.JsonReturnObject response = new Turba.DAO.JsonReturnObject();
        using (Turba.BLL.Treinamento.BLLTreinamentoConfiguracaoHorario bllHorario = new Turba.BLL.Treinamento.BLLTreinamentoConfiguracaoHorario())
        {
            try
            {
                response.Status = "200";
                response.Data = bllHorario.GetHorarios(Convert.ToDateTime(data), Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);
            }
            catch (Exception ex)
            {
                response.Status = "500";
                response.Data = ex.Message;
            }
        }
        return response;
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static Turba.DAO.JsonReturnObject Salvar(string data, Turba.DAO.Treinamento.Horario horario, Turba.DAO.Treinamento.UsuarioTreinamento[] participantes)
    {
        Turba.DAO.JsonReturnObject response = new Turba.DAO.JsonReturnObject();
        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
        {
            response.Status = "999";
            response.Data = "Esta ação requer que você conectado ao sistema.";
        }
        else
        {
            using (Turba.BLL.Treinamento.BLLTreinamento bllTreinamento = new Turba.BLL.Treinamento.BLLTreinamento())
            {
                DateTime dtTreinamento = Convert.ToDateTime(data);
                try
                {
                    bllTreinamento.Salvar(null, dtTreinamento, horario.IdTreinamentoConfiguracaoHorario, Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario, participantes);
                    response.Status = "200";
                    response.Data = "OK";
                }
                catch (Exception ex)
                {
                    response.Status = "500";
                    response.Data = ex.Message;
                }
            }
        }
        return response;
    }

    [System.Web.Services.WebMethod(true)]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static Turba.DAO.JsonReturnObject CancelarTreinamento(int idTreinamento)
    {
        Turba.DAO.JsonReturnObject response = new Turba.DAO.JsonReturnObject();
        try
        {
            using (Turba.BLL.Treinamento.BLLTreinamento bllTreinamento = new Turba.BLL.Treinamento.BLLTreinamento())
            {
                bllTreinamento.CancelarTreinamento(idTreinamento);
                response.Status = "200";
                response.Data = "OK";
            }
        }
        catch (Exception ex)
        {
            response.Status = "500";
            response.Data = ex.Message;
        }
        return response;
    }

    private bool IsDiaValido(DateTime data, IList<Turba.DAO.Feriado_Tb> excecoes, IList<Turba.DAO.Treinamento_Tb> treinamentos)
    {
        if(treinamentos.Select(p => p.DtTreinamento).ToList().Contains(data.Date))
            return false;

        DayOfWeek dayOfWeek = data.DayOfWeek;
        bool isComercial = true;
        if (dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday)
        {
            isComercial = false;
            foreach (Turba.DAO.Feriado_Tb feriado in excecoes.Where(p => p.FlComercial).ToList())
            {
                if (feriado.DtFeriado.Date == data.Date)
                {
                    isComercial = true;
                    break;
                }
            }
        }
        else
        {
            isComercial = true;
            foreach (Turba.DAO.Feriado_Tb diaComercial in excecoes.Where(p => !p.FlComercial).ToList())
            {
                if (diaComercial.DtFeriado.Date == data.Date)
                {
                    isComercial = false;
                    break;
                }
            }
        }
        return isComercial;
    }
}
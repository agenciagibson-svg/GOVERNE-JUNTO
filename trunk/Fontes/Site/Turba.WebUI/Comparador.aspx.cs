using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Comparador: FormBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ltrComparadorJs.Text = new System.IO.FileInfo(Server.MapPath("~/Scripts/Comparador.js")).LastWriteTime.Ticks.ToString();
    }

    public class ComparadorRetorno {
        public string erro { get; set; }
        public string titulo { get; set; }
        public int valorTotal { get; set; }
        public List<Categoria> categorias { get; set; }
    
    }

    public class Categoria {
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
    public static IList<ComboValues> getState()
    {
        return new Turba.BLL.Cadastro.BLLEstado().GetAll().Select(p => new ComboValues() { id =  p.CdUF, name = p.DsUF }).ToList();
   }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<ComboValues> getCity(String stateId)
    {
        return new  Turba.BLL.Cadastro.BLLCidade().GetAllAtivosPorEstado(stateId).Select(p => new ComboValues() { id = p.IdCidade.ToString(), name =  p.DsNome}).ToList();
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static IList<ComboValues> getNeighborhood(int cityId)
    {
        return new Turba.BLL.Comparador.BLLBairro().GetAllAtivosPorCidade(cityId).Select(p => new ComboValues() { id = p.IdBairro.ToString(), name = p.DsNome }).ToList();
    }

    [System.Web.Services.WebMethod()]
    [System.Web.Script.Services.ScriptMethod(UseHttpGet = false, ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static ComparadorRetorno addComparison(String stateId, String cityId, String neighborhoodId, String dateFrom, String dateTo)
    {

        ComparadorRetorno comparador = new ComparadorRetorno();
        if (dateFrom == "" || dateTo == "") {
            comparador.erro = "Data inválida.";
            return comparador;
        }
        DateTime dataInicial;
        DateTime dataFinal;
        try
        {
            dataInicial = Convert.ToDateTime(dateFrom);
            dataFinal = Convert.ToDateTime(dateTo);
            if ((dataFinal - dataInicial).TotalDays > 31)
            {
                comparador.erro = "Período máximo de 30 dias.";
                return comparador;
            }
           dataFinal = dataFinal.AddDays(1);
        }
        catch (Exception) {
            comparador.erro = "Data inválida.";
            return comparador;
        }
        
        try
        {
            comparador.categorias = new List<Categoria>();
            //Busca somente os segmentos desse bairro
            if (neighborhoodId != "")
            {
                Turba.DAO.Bairro_Tb bairro = new Turba.BLL.Comparador.BLLBairro().GetById(Convert.ToInt16(neighborhoodId));
                String cidadeNome = bairro.Cidade_Tb.DsNome;
                String estadoNome = bairro.Cidade_Tb.CdUF;
                String bairroNome = bairro.DsNome;

                var seguimentos = new Turba.BLL.Solicitacao.BLLSolicitacao().GetSeguimentosPorBairro(Convert.ToInt32(neighborhoodId), dataInicial, dataFinal);
                Categoria categoria = new Categoria();
                categoria.nome = "Segmentos";
                categoria.itens = seguimentos.itens.ToList<Object>();
                categoria.valorTotal = seguimentos.total;
                comparador.valorTotal = categoria.valorTotal;
                comparador.categorias.Add(categoria);

                comparador.titulo = cidadeNome + "/" + estadoNome + " - " + bairroNome;

            }
            //Busca o rank dos bairros dessa cidade e os seguimentos
            else if (cityId != "")
            {

                Turba.DAO.Cidade_Tb cidade = new Turba.BLL.Cadastro.BLLCidade().GetById(Convert.ToInt16(cityId));
                String cidadeNome = cidade.DsNome;
                String estadoNome = cidade.CdUF;
                comparador.titulo = cidadeNome + "/" + estadoNome;

                //TODO: Ver com o alan como reaproveitar os métodos
                var bairros = new Turba.BLL.Solicitacao.BLLSolicitacao().GetBairroPorCidade(Convert.ToInt32(cityId), dataInicial, dataFinal);
                Categoria bairro = new Categoria();
                bairro.nome = "Bairros";
                bairro.itens = bairros.itens.ToList<Object>();
                bairro.valorTotal = bairros.total;
                comparador.categorias.Add(bairro);
                comparador.valorTotal += bairro.valorTotal;

                //TODO: Ver com o alan como reaproveitar os métodos
                var seguimentos = new Turba.BLL.Solicitacao.BLLSolicitacao().GetSeguimentosPorCidade(Convert.ToInt32(cityId), dataInicial, dataFinal);
                Categoria segmento = new Categoria();
                segmento.nome = "Segmentos";
                segmento.itens = seguimentos.itens.ToList<Object>();
                segmento.valorTotal = seguimentos.total;
                comparador.categorias.Add(segmento);
                comparador.valorTotal += segmento.valorTotal;

            }
            // Busca o rank das cidades desse estado e os segmentos
            else if (stateId != "")
            {

                Turba.DAO.UF_Tb estado = new Turba.BLL.Cadastro.BLLEstado().GetById(stateId);
                comparador.titulo = estado.DsUF;

                //TODO: Ver com o alan como reaproveitar os métodos
                var cidades = new Turba.BLL.Solicitacao.BLLSolicitacao().GetCidadePorEstado(stateId, dataInicial, dataFinal);
                Categoria cidade = new Categoria();
                cidade.nome = "Cidades";
                cidade.itens = cidades.itens.ToList<Object>();
                cidade.valorTotal = cidades.total;
                comparador.categorias.Add(cidade);
                comparador.valorTotal += cidade.valorTotal;

                //TODO: Ver com o alan como reaproveitar os métodos
                var seguimentos = new Turba.BLL.Solicitacao.BLLSolicitacao().GetSeguimentosPorEstado(stateId, dataInicial, dataFinal);
                Categoria segmento = new Categoria();
                segmento.nome = "Segmentos";
                segmento.itens = seguimentos.itens.ToList<Object>();
                segmento.valorTotal = seguimentos.total;
                comparador.categorias.Add(segmento);
                comparador.valorTotal += segmento.valorTotal;

            }
        }
        catch (Exception)
        {
            comparador = new ComparadorRetorno();
            comparador.erro = "Erro ao gerar a comparação.";
        }

        return comparador;
        
    }


}
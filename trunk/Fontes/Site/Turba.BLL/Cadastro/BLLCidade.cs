using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Cadastro
{
    public class BLLCidade : AbstractBLLTurbaModel<Cidade_Tb>
    {
        /// <summary>
        /// Método para obter todas as cidades
        /// </summary>
        /// <returns>Lista com as cidades</returns>
        /// Criado por Eduardo Mendes
        public IList<Cidade_Tb> GetAll()
        {
            return Context.Cidade_Tb
                .OrderBy(p => p.DsNome)
                .ToList();
        }

        /// <summary>
        /// Método para obter todas as cidades ativas
        /// </summary>
        /// <returns>Lista com as cidades ativas</returns>
        /// Criado por Eduardo Mendes
        public IList<Cidade_Tb> GetAllAtivos()
        {
            return Context.Cidade_Tb
                .Where(p => p.DtDesativacao == null && p.FlCidadeAtivada)
                .OrderBy(p => p.DsNome)
                .ToList();
        }


        /// <summary>
        /// Método para obter todas as cidades ativas por estado
        /// </summary>
        /// <returns>Lista com as cidades por estado</returns>
        /// Criado por Eduardo Mendes
        public IList<Cidade_Tb> GetAllAtivosPorEstado(String estatoId)
        {
            return Context.Cidade_Tb
                .Where(p => p.DtDesativacao == null && p.CdUF == estatoId && p.FlCidadeAtivada)
                .OrderBy(p => p.DsNome)
                .ToList();
        }

        public IList<Cidade_Tb> GetAllEstado(String estatoId)
        {
            return Context.Cidade_Tb
                .Where(p => p.CdUF == estatoId)
                .OrderBy(p => p.DsNome)
                .ToList();
        }

        public IList<Cidade_Tb> GetAllAtivosPorEstadoEComDestaque(String estatoId)
        {
            var query = this.Context.Cidade_Tb
                .Join(this.Context.Destaque_Tb, p => p.IdCidade, p => p.IdCidade, (tb1, tb2) => new { Cidade_Tb = tb1, Destaque_Tb = tb2 });

            query = query.Where(p => p.Cidade_Tb.CdUF == estatoId && p.Cidade_Tb.DtDesativacao == null);
            return query.GroupBy(p => p.Cidade_Tb)
                .Select(p => p.Key)
                .ToList();
        }

        public IList<DDLCidade> GetAllAtivosPorEstadoDdl(String estatoId)
        {
            var Cidades = Context.Cidade_Tb
                 .Where(p => p.DtDesativacao == null && p.CdUF == estatoId)
                 .OrderBy(p => p.DsNome)
                 .ToList();
            IList<DDLCidade> cidadelist = new List<DDLCidade>();
            foreach (Cidade_Tb tb in Cidades)
            {
                cidadelist.Add(new DDLCidade(tb.IdCidade, tb.DsNome));
            }


            return cidadelist;
        }

        public IList<string> GetLatitudeLongitude(Int32 IdCidade)
        {
            var Cidades = Context.Cidade_Tb
                 .Where(p => p.DtDesativacao == null && p.IdCidade == IdCidade)
                 .OrderBy(p => p.DsNome)
                 .ToList();

            return new List<String> { Cidades[0].VrLatitude, Cidades[0].VrLongitude };
        }

        public static int IdCidadeSelecionada
        {
            get
            {
                if (System.Web.HttpContext.Current != null)
                {
                    int idCidade = 0;

                    if(System.Web.HttpContext.Current.Items[Constantes.HttpContextVariable.CIDADE_ATUAL] != null)
                        idCidade = (int)System.Web.HttpContext.Current.Items[Constantes.HttpContextVariable.CIDADE_ATUAL];
                    else if (System.Web.HttpContext.Current.Request.Cookies["cidade"] != null && !string.IsNullOrWhiteSpace(System.Web.HttpContext.Current.Request.Cookies["cidade"].Value))
                    {
                        idCidade = Convert.ToInt32(System.Web.HttpContext.Current.Request.Cookies["cidade"].Value);
                        System.Web.HttpContext.Current.Items[Constantes.HttpContextVariable.CIDADE_ATUAL] = idCidade;
                    }
                    else
                    {
                        idCidade = new BLLCidade().Context.Cidade_Tb.FirstOrDefault().IdCidade;
                        IdCidadeSelecionada = idCidade;
                    }
                    return idCidade;
                }
                else
                    return new BLLCidade().Context.Cidade_Tb.FirstOrDefault().IdCidade;
            }
            set
            {
                if (new BLLCidade().GetById(value) == null)
                    throw new Exception("Código de cidade inválido!");

                if (System.Web.HttpContext.Current != null)
                {
                    System.Web.HttpContext.Current.Items[Constantes.HttpContextVariable.CIDADE_ATUAL] = value;

                    System.Web.HttpCookie cookie= new System.Web.HttpCookie("cidade");
                    cookie.Expires = DateTime.Now.AddMonths(1);
                    cookie.HttpOnly = true;
                    cookie.Value = value.ToString();
                    System.Web.HttpContext.Current.Response.Cookies.Add(cookie);
                }
            }
        }
    }

    public class DDLCidade
    {
        public Int32 idCidade;
        public String dsNome;

        public DDLCidade(Int32 id, String nome)
        {
            idCidade = id;
            dsNome = nome;
        }
    }

}
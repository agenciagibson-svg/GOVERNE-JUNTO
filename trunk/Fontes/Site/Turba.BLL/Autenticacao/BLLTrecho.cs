using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Autenticacao
{
    public class BLLLocalizacaoTrecho : AbstractBLLTurbaModel<Turba.DAO.LocalizacaoTrecho_Tb>
    {

        /// <summary>
        /// Cria um novo trecho e retorna a ID do trecho criado.
        /// </summary>
        /// <param name="idUsuario"></param>
        /// <returns></returns>
        public int CriarNovoTrecho(int idUsuario)
        {
            Turba.DAO.LocalizacaoTrecho_Tb trechoTb = new DAO.LocalizacaoTrecho_Tb();
            trechoTb.IdUsuario = idUsuario;
            trechoTb.DtCriacao = DateTime.Now;
            Gravar(trechoTb);
            return trechoTb.IdLocalizacaoTrecho;
        }
        public IList<Turba.DAO.Ajax.Trecho> GetTrechos(int? idUsuario, DateTime data, Decimal? precisaoMinima = 12)
        {
            var query = this.Context.LocalizacaoTrecho_Tb.AsQueryable();
            DateTime dataFinal = data.AddDays(1);

            if (idUsuario != null)
                query = query.Where(p => p.IdUsuario == idUsuario.Value);

            query = query.Where(p => p.DtCriacao >= data && p.DtCriacao <= dataFinal);

            IList<Turba.DAO.Ajax.Trecho> trechos = new List<Turba.DAO.Ajax.Trecho>();

            foreach (Turba.DAO.LocalizacaoTrecho_Tb trecho in query.ToList())
            {
                trechos.Add(new Turba.DAO.Ajax.Trecho() {
                    DtCriacao = trecho.DtCriacao,
                    IdUsuario = trecho.IdUsuario,
                    Caminho = trecho.LocalizacaoUsuario_Tb
                                .Where(p => p.VrAccuracy < precisaoMinima)
                                .Select(p => new Turba.DAO.Ajax.LocalizacaoUsuario()
                                {
                                    DtCriacao = p.DtCriacao,
                                    IdUsuario = p.IdUsuario,
                                    StrDtCriacao = p.DtCriacao.ToString("dd/MM/yyyy hh:mm:ss"),
                                    VrAccuracy = p.VrAccuracy,
                                    VrLatitude = p.VrLatitude,
                                    VrLongitude = p.VrLongitude
                                }).ToList()
                });
            }

            return trechos;
                //.Select(p => new Turba.DAO.Ajax.Trecho()
                //{
                //    DtCriacao = p.DtCriacao,
                //    IdUsuario = p.IdUsuario,
                //    Caminho = p.LocalizacaoUsuario_Tb.Select(p2 => new Turba.DAO.Ajax.LocalizacaoUsuario()
                //    {
                //        DtCriacao = p2.DtCriacao,
                //        IdUsuario = p2.IdUsuario,
                //        VrAccuracy = p2.VrAccuracy,
                //        VrLatitude = p2.VrLatitude,
                //        VrLongitude = p2.VrLongitude
                //    }).ToList()
                //}).ToList();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;
using System.IO;
using System.Web;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Turba.BLL.Cadastro
{

    public enum OrdemDestaque
    {
        IdC,
        IdD,
        UsuarioC,
        UsuarioD,
        TituloD,
        TituloC,
        EntradaC,
        EntradaD,
        SaidaC,
        SaidaD,
        CidadeC,
        CidadeD,
        Nenhum,
    }

    public class BLLDestaque : AbstractBLLTurbaModel<Destaque_Tb>
    {
        /// <summary>
        /// Método para obter a quantidade de Destaques com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a ser pesquisado</param>
        /// <returns>A quantidade de Destaques existentes</returns>
        public int GetQuantityByName(string nome)
        {
            return GetQueryByName(nome).Count();
        }

        /// <summary>
        /// Método para gerar uma query de filtro de Destaques com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a ser pesquisado</param>
        /// <returns>Query básica para ser finalizada pelos outros métodos</returns>
        private IQueryable<Destaque_Tb> GetQueryByName(string nome)
        {
            var query = Context.Destaque_Tb.AsQueryable();
            if (!string.IsNullOrWhiteSpace(nome))
            {
                //Sempre realize os ajustes nas variáveis de consulta fora do método "Where"
                nome = nome.ToLower();
                query = query.Where(p => p.DsTitulo.ToLower().Contains(nome));
            }
            return query.OrderBy(p => p.DsTitulo);
        }

        /// <summary>
        /// Método para obter as Destaques com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a ser pesquisado</param>
        /// <returns>Lista com as Destaques</returns>
        /// Criado por Nadson Luiz em 03/09/2012
        public IList<Destaque_Tb> GetByName(string nome)
        {
            return GetQueryByName(nome).ToList();
        }

        /// <summary>
        /// Método para obter as Destaques com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a ser pesquisado</param>
        /// <param name="registroInicial">Primeiro registro a ser apresentado na página de resultado.</param>
        /// <param name="quatidade">Quantidade de registros a serem apresentados na página de resultado.</param>
        /// <returns>Lista com as Destaques</returns>
        /// Criado por Nadson Luiz em 03/09/2012
        public IList<Destaque_Tb> GetByName(string nome, int registroInicial, int quatidade)
        {
            return GetQueryByName(nome).Skip(registroInicial).Take(quatidade).ToList();
        }

        public int GetQuantityByQuery(string strBusca, DateTime? dtEntrada, DateTime? dtSaida, string cdUf, int? idCidade, OrdemDestaque ordem)
        {
            return GetQueryPorFiltro(strBusca, dtEntrada, dtSaida, cdUf, idCidade, ordem).Count();
        }

        public IList<Destaque_Tb> GetDestaquesPorFiltro(string strBusca, DateTime? dtEntrada, DateTime? dtSaida, string cdUf, int? idCidade, OrdemDestaque ordem, int skip, int take)
        {
            return GetQueryPorFiltro(strBusca, dtEntrada, dtSaida, cdUf, idCidade, ordem).Skip(skip).Take(take).ToList();
        }

        private IEnumerable<Destaque_Tb> GetQueryPorFiltro(string strBusca, DateTime? dtEntrada, DateTime? dtSaida, string cdUf, int? idCidade, OrdemDestaque ordem)
        {
            var query = this.Context.Destaque_Tb.AsQueryable();

            if (!string.IsNullOrWhiteSpace(strBusca))
            {
                query = query.Where(p => p.DsTitulo.Contains(strBusca));
            }

            if (dtEntrada != null)
            {
                query = query.Where(p => p.DtEntrada >= dtEntrada.Value || p.DtSaida >= dtEntrada.Value);
            }

            if (dtSaida != null)
            {
                query = query.Where(p => p.DtEntrada <= dtSaida.Value || p.DtSaida <= dtSaida.Value);
            }

            if (!string.IsNullOrWhiteSpace(cdUf))
            {
                query = query.Where(p => p.Cidade_Tb.CdUF == cdUf);
            }

            if (idCidade != null)
            {
                query = query.Where(p => p.IdCidade == idCidade.Value);
            }

            if (ordem == OrdemDestaque.Nenhum)
                return query;

            Func<Destaque_Tb, object> ordenacao = null;
            switch (ordem)
            {
                case OrdemDestaque.CidadeC:
                case OrdemDestaque.CidadeD:
                    ordenacao = p => p.IdCidade;
                    break;

                case OrdemDestaque.EntradaC:
                case OrdemDestaque.EntradaD:
                    ordenacao = p => p.DtEntrada;
                    break;

                case OrdemDestaque.IdC:
                case OrdemDestaque.IdD:
                    ordenacao = p => p.IdDestaque;
                    break;

                case OrdemDestaque.SaidaC:
                case OrdemDestaque.SaidaD:
                    ordenacao = p => p.DtSaida;
                    break;

                case OrdemDestaque.TituloC:
                case OrdemDestaque.TituloD:
                    ordenacao = p => p.DsTitulo;
                    break;

                case OrdemDestaque.UsuarioC:
                case OrdemDestaque.UsuarioD:
                    ordenacao = p => p.IdUsuarioCadastro;
                    break;
            }
            if (new OrdemDestaque[] { OrdemDestaque.CidadeC, OrdemDestaque.EntradaC, OrdemDestaque.IdC, OrdemDestaque.SaidaC, OrdemDestaque.TituloC, OrdemDestaque.UsuarioC }.Contains(ordem))
                return query.OrderBy(ordenacao);
            return query.OrderByDescending(ordenacao);
        }

        /// <summary>
        /// Método para obter as Destaques ordenados por data decrescentes.
        /// </summary>
        /// <param name="quatidade">Quantidade de registros a serem apresentados na página de resultado.</param>
        /// <returns>Lista com as Destaques</returns>
        /// Criado por Nadson Luiz em 03/09/2012
        public IList<Destaque_Tb> GetAll(int quatidade)
        {
            return Context.Destaque_Tb.AsQueryable().OrderByDescending(p => p.DtCadastro).Take(quatidade).ToList();
        }

        public IList<Destaque_Tb> GetAll(int idCidade, int quatidade)
        {
            DateTime agora = DateTime.Now;
            return Context.Destaque_Tb.AsQueryable()
                .Where(p => p.IdCidade == idCidade && p.DtEntrada <= agora && p.DtSaida >= agora)
                .OrderByDescending(p => p.DtCadastro)
                .Take(quatidade)
                .ToList();
        }

        public override void Delete(Destaque_Tb pEntity)
        {
            try
            {
                //Turba.BLL.Cadastro.BLLImagemDestaque DestaqueBll = this.CriarObjetoNoMesmoContexto<BLL.Cadastro.BLLImagemDestaque>();

                //DestaqueBll.DeleteRange(pEntity.ImagemDestaque_Tb.ToList());

                base.Delete(pEntity);
            }
            catch (Exception ex)
            {
                this.ReciclarContext();
                throw ex;
            }
        }

        public void Gravar(Destaque_Tb pEntity, string DsPathImagem)
        {
            if ((pEntity.EntityState == System.Data.EntityState.Modified || pEntity.EntityState == System.Data.EntityState.Unchanged) && !string.IsNullOrWhiteSpace(DsPathImagem))
            {
                if (!string.IsNullOrWhiteSpace(pEntity.DsPathImagem))
                {
                    if (DsPathImagem.Contains("Temp"))
                    {
                        FileInfo imagemAntiga = new FileInfo(HttpContext.Current.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioImagensDestaque + pEntity.DsPathImagem));
                        FileInfo novaImagem = new FileInfo(HttpContext.Current.Server.MapPath(DsPathImagem));
                        try
                        {
                            if (novaImagem.Exists)
                            {
                                novaImagem.MoveTo(HttpContext.Current.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioImagensDestaque) + novaImagem.Name);
                                if (imagemAntiga.Exists)
                                    imagemAntiga.Delete();
                                pEntity.DsPathImagem = novaImagem.Name;
                            }
                        }
                        catch (Exception ex)
                        {
                            Utilitarios.LogException.GravaLogException(ex);
                        }
                    }
                }
            }
            if ((pEntity.EntityState == System.Data.EntityState.Added || pEntity.EntityState == System.Data.EntityState.Detached) && DsPathImagem.Contains("Temp"))
                pEntity.DsPathImagem = DsPathImagem;
            this.Gravar(pEntity);
        }

        public override void Gravar(Destaque_Tb pEntity)
        {
            try
            {
                string arquivoTemporario = HttpContext.Current.Server.MapPath(pEntity.DsPathImagem);

                if (File.Exists(arquivoTemporario))
                {
                    string novoArquivo = HttpContext.Current.Server.MapPath(pEntity.DsPathImagem.Replace("Temp", "Destaques"));
                    FileInfo finfo = new FileInfo(novoArquivo);

                    if (!finfo.Directory.Exists)
                        finfo.Directory.Create();

                    using (var imagem = Image.FromFile(arquivoTemporario))
                    {
                        byte[] byteArray = new Utilitarios.GeraThumb().GerarThumbsDaImagem(imagem, 365, 192);
                        System.IO.StreamWriter sw = new StreamWriter(novoArquivo.Replace(".tmp", ""), false);
                        sw.BaseStream.Write(byteArray, 0, byteArray.Length);
                        pEntity.DsPathImagem = finfo.Name;
                        sw.Close();
                        sw.Dispose();
                        sw = null;
                    }

                    new FileInfo(arquivoTemporario).Delete();
                }

                base.Gravar(pEntity);

            }
            catch (Exception ex)
            {
                this.ReciclarContext();
                throw ex;
            }
        }
    }
}
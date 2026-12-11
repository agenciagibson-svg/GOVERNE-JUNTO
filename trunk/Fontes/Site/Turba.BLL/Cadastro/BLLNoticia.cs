using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;
using System.IO;
using System.Web;

namespace Turba.BLL.Cadastro
{
    public class BLLNoticia : AbstractBLLTurbaModel<Noticia_Tb>
    {
        /// <summary>
        /// Recupera todas as notícias
        /// </summary>
        /// <returns>Lista contendo todas as notícias</returns>
        public IList<Noticia_Tb> GetAll()
        {
            return this.Context.Noticia_Tb.ToList();
        }

        /// <summary>
        /// Método para obter a quantidade de noticias com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a ser pesquisado</param>
        /// <returns>A quantidade de noticias existentes</returns>
        public int GetQuantityByName(string nome)
        {
            return GetQueryByName(nome).Count();
        }

        /// <summary>
        /// Método para gerar uma query de filtro de noticias com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a ser pesquisado</param>
        /// <returns>Query básica para ser finalizada pelos outros métodos</returns>
        private IQueryable<Noticia_Tb> GetQueryByName(string nome)
        {
            var query = Context.Noticia_Tb.AsQueryable();
            if (!string.IsNullOrWhiteSpace(nome))
            {
                //Sempre realize os ajustes nas variáveis de consulta fora do método "Where"
                nome = nome.ToLower();
                query = query.Where(p => p.DsTituloNoticia.ToLower().Contains(nome));
            }
            return query.OrderBy(p => p.DsTituloNoticia);
        }

        /// <summary>
        /// Recupera a quantidade de notícias com base no filtro
        /// </summary>
        /// <param name="titulo"></param>
        /// <param name="de"></param>
        /// <param name="ate"></param>
        /// <param name="idCidade"></param>
        /// <param name="tipoOrdenacao"></param>
        /// <returns>Quantidade de notícias</returns>
        public int GetQuantityNoticiasFiltro(string titulo, DateTime? de, DateTime? ate, int? idCidade, TipoOrdenacaoNoticia tipoOrdenacao)
        {
            return GetQueryFiltro(titulo, de, ate, idCidade, tipoOrdenacao).Count();
        }

        /// <summary>
        /// Recupera a lista de notícias "paginada" de acordo com os parametros
        /// </summary>
        /// <param name="titulo"></param>
        /// <param name="de"></param>
        /// <param name="ate"></param>
        /// <param name="idCidade"></param>
        /// <param name="tipoOrdenacao"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns>Lista de notícias paginada</returns>
        public IList<Noticia_Tb> GetNoticiasFiltro(string titulo, DateTime? de, DateTime? ate, int? idCidade, TipoOrdenacaoNoticia tipoOrdenacao, int skip, int take)
        {
            return GetQueryFiltro(titulo, de, ate, idCidade, tipoOrdenacao).Skip(skip).Take(take).ToList();
        }

        /// <summary>
        /// Recupera a lista de notícias de acordo com os filtros
        /// </summary>
        /// <param name="titulo"></param>
        /// <param name="de"></param>
        /// <param name="ate"></param>
        /// <param name="idCidade"></param>
        /// <param name="tipoOrdenacao"></param>
        /// <returns>Lista de notícias</returns>
        public IList<Noticia_Tb> GetNoticiasFiltro(string titulo, DateTime? de, DateTime? ate, int? idCidade, TipoOrdenacaoNoticia tipoOrdenacao)
        {
            return GetQueryFiltro(titulo, de, ate, idCidade, tipoOrdenacao).ToList();
        }

        /// <summary>
        /// Método comum que recupera a query com base nos filtros
        /// </summary>
        /// <param name="titulo"></param>
        /// <param name="de"></param>
        /// <param name="ate"></param>
        /// <param name="idCidade"></param>
        /// <param name="tipoOrdenacao"></param>
        /// <returns>Query com os filtros aplicados</returns>
        private IEnumerable<Noticia_Tb> GetQueryFiltro(string titulo, DateTime? de, DateTime? ate, int? idCidade, TipoOrdenacaoNoticia tipoOrdenacao)
        {
            var query = this.Context.Noticia_Tb.AsQueryable();

            if (titulo != null)
                query = query.Where(noticiaTB => noticiaTB.DsTituloNoticia.Contains(titulo));

            if (de != null)
                query = query.Where(noticiaTb => noticiaTb.DtCadastro >= de.Value);

            if (ate != null)
                query = query.Where(noticiaTb => noticiaTb.DtCadastro <= ate.Value);

            if (idCidade != null)
                query = query.Where(noticiaTb => noticiaTb.IdCidade == idCidade.Value);

            Func<Turba.DAO.Noticia_Tb, object> paramOrdenacao = null;
            if (tipoOrdenacao == TipoOrdenacaoNoticia.Nenhum)
                return query;
            switch (tipoOrdenacao)
            {
                case TipoOrdenacaoNoticia.IdC:
                case TipoOrdenacaoNoticia.IdD:
                    paramOrdenacao = noticiaTb => noticiaTb.IdNoticia;
                    break;
                case TipoOrdenacaoNoticia.CadastroC:
                case TipoOrdenacaoNoticia.CadastroD:
                    paramOrdenacao = notiticaTb => notiticaTb.DtCadastro;
                    break;
                case TipoOrdenacaoNoticia.CidadeC:
                case TipoOrdenacaoNoticia.CidadeD:
                    paramOrdenacao = noticiaTb => noticiaTb.IdCidade;
                    break;
                case TipoOrdenacaoNoticia.TituloC:
                case TipoOrdenacaoNoticia.TituloD:
                    paramOrdenacao = noticiaTb => noticiaTb.DsTituloNoticia;
                    break;
            }
            if (tipoOrdenacao == TipoOrdenacaoNoticia.CadastroC || tipoOrdenacao == TipoOrdenacaoNoticia.CidadeC || tipoOrdenacao == TipoOrdenacaoNoticia.IdC || tipoOrdenacao == TipoOrdenacaoNoticia.TituloC)
            {
                return query.OrderBy(paramOrdenacao);
            }
            else
            {
                return query.OrderByDescending(paramOrdenacao);
            }

        }

        /// <summary>
        /// Método para obter as noticias com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a ser pesquisado</param>
        /// <returns>Lista com as noticias</returns>
        /// Criado por Nadson Luiz em 03/09/2012
        public IList<Noticia_Tb> GetByName(string nome)
        {
            return GetQueryByName(nome).ToList();
        }

        public IList<Cidade_Tb> GetCidadesComNoticia()
        {
            return this.QueryGetCidadesComNoticia().ToList();
        }

        /// <summary>
        /// Selecione as cidades com notícia
        /// </summary>
        /// <returns>Query com as cidades com notícia</returns>
        private IQueryable<Cidade_Tb> QueryGetCidadesComNoticia()
        {
            var query = this.Context.Noticia_Tb
                .Join(this.Context.Cidade_Tb, p => p.IdCidade, p => p.IdCidade, (Noticia_Tb, Cidade_Tb) => new { Noticia_Tb, Cidade_Tb })
                .GroupBy(p => p.Cidade_Tb)
                .Select(p => p.Key);
            return query;
        }

        /// <summary>
        /// Método para obter as noticias com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a ser pesquisado</param>
        /// <param name="registroInicial">Primeiro registro a ser apresentado na página de resultado.</param>
        /// <param name="quatidade">Quantidade de registros a serem apresentados na página de resultado.</param>
        /// <returns>Lista com as noticias</returns>
        /// Criado por Nadson Luiz em 03/09/2012
        public IList<Noticia_Tb> GetByName(string nome, int registroInicial, int quatidade)
        {
            return GetQueryByName(nome).Skip(registroInicial).Take(quatidade).ToList();
        }

        public List<NoticiaPreview> GetPreviewByName(string nome, int registroInicial, int quatidade)
        {
            var resultado = (from t1 in Context.Noticia_Tb
                             join t2 in Context.ImagemNoticia_Tb on t1.IdNoticia equals t2.IdNoticia into t3
                             from t2 in t3.DefaultIfEmpty()
                             where t2.NrOrdemImagem == 1 || t2.NrOrdemImagem == null
                             select new
                             {
                                 IdNoticia = t1.IdNoticia,
                                 DsTituloNoticia = t1.DsTituloNoticia,
                                 DsRelease = t1.DsRelease,
                                 DsPathImagem = t2.DsPathImagem,
                                 DtNoticia = t1.DtNoticia,
                                 DtCadastro = t1.DtCadastro,
                                 NrOrdemImagem = t2.NrOrdemImagem ?? 0
                             })
                       .OrderByDescending(p => p.DtCadastro)
                       .Skip(registroInicial)
                       .Take(quatidade);
            //.Where(p => p.NrOrdemImagem == 1;

            if (!string.IsNullOrWhiteSpace(nome))
            {
                nome = nome.ToLower();
                resultado = resultado.Where(p => p.DsTituloNoticia.ToLower().Contains(nome));
            }

            if (string.IsNullOrEmpty(nome))
                resultado = resultado.OrderByDescending(p => p.DtCadastro);

            var noticias = new List<NoticiaPreview>();
            foreach (var value in resultado)
            {
                noticias.Add(new NoticiaPreview()
                {
                    IdNoticia = value.IdNoticia,
                    DsPathImagem = Turba.BLL.Constantes.AppSettings.DiretorioImagensNoticia.Replace("~/", "") + value.IdNoticia.ToString() + "/" + value.DsPathImagem, // Turba.BLL.Constantes.AppSettings.EnderecoImagensNoticia.Replace("~/", "") + "thumb_" + value.DsPathImagem,
                    DsRelease = value.DsRelease,
                    DsTituloNoticia = value.DsTituloNoticia,
                    DtNoticia = value.DtNoticia,
                    DtCadastro = value.DtCadastro,
                    NrOrdemImagem = value.NrOrdemImagem
                });
            }

            return noticias;
        }

        //TODO: Ver com o mestre alan como fazer o override deste método sem duplica-lo, apenas inserindo o param idCidade
        public List<NoticiaPreview> GetPreviewByName(string nome, int registroInicial, int quatidade, int idCidade)
        {
            var resultado = (from t1 in Context.Noticia_Tb
                             join t2 in Context.ImagemNoticia_Tb on t1.IdNoticia equals t2.IdNoticia into t3
                             from t2 in t3.DefaultIfEmpty()
                             where (t2.NrOrdemImagem == 1 || t2.NrOrdemImagem == null) && t1.IdCidade == idCidade
                             select new
                             {
                                 IdNoticia = t1.IdNoticia,
                                 DsTituloNoticia = t1.DsTituloNoticia,
                                 DsRelease = t1.DsRelease,
                                 DsPathImagem = t2.DsPathImagem,
                                 DtNoticia = t1.DtNoticia,
                                 DtCadastro = t1.DtCadastro,
                                 NrOrdemImagem = t2.NrOrdemImagem ?? 0,
                                 DsUrlAmigavel = t1.DsUrlAmigavel,
                                 DsUrlExterna = t1.DsUrlExterna
                             })
                       .OrderByDescending(p => p.DtCadastro)
                       .Skip(registroInicial)
                       .Take(quatidade);
            //.Where(p => p.NrOrdemImagem == 1;

            if (!string.IsNullOrWhiteSpace(nome))
            {
                nome = nome.ToLower();
                resultado = resultado.Where(p => p.DsTituloNoticia.ToLower().Contains(nome));
            }

            if (string.IsNullOrEmpty(nome))
                resultado = resultado.OrderByDescending(p => p.DtCadastro);

            var noticias = new List<NoticiaPreview>();
            foreach (var value in resultado)
            {
                noticias.Add(new NoticiaPreview()
                {
                    IdNoticia = value.IdNoticia,
                    DsPathImagem = Turba.BLL.Constantes.AppSettings.DiretorioImagensNoticia.Replace("~/", "") + value.IdNoticia.ToString() + "/" + value.DsPathImagem, // Turba.BLL.Constantes.AppSettings.EnderecoImagensNoticia.Replace("~/", "") + "thumb_" + value.DsPathImagem,
                    DsRelease = value.DsRelease,
                    DsTituloNoticia = value.DsTituloNoticia,
                    DtNoticia = value.DtNoticia,
                    NrOrdemImagem = value.NrOrdemImagem,
                    DsUrlAmigavel = Turba.BLL.Constantes.AppSettings.URLAcessoSite  + value.DsUrlAmigavel,
                    DsUrlExterna = value.DsUrlExterna

                });
            }

            return noticias;
        }

        public class NoticiaPreview
        {
            public string DsTituloNoticia { get; set; }
            public int IdNoticia { get; set; }
            public string DsRelease { get; set; }
            public string DsPathImagem { get; set; }
            public DateTime? DtNoticia { get; set; }
            public DateTime? DtCadastro { get; set; }
            public int? NrOrdemImagem { get; set; }
            public string DsUrlAmigavel { get; set; }
            public string DsUrlExterna { get; set; }
        }

        public override void Gravar(Noticia_Tb pEntity)
        {
            try
            {


                bool gerarURLAmigavel = false;
                if (pEntity.EntityState == System.Data.EntityState.Added || pEntity.EntityState == System.Data.EntityState.Detached)
                    gerarURLAmigavel = true;
                else if (pEntity.EntityState == System.Data.EntityState.Modified)
                    pEntity.DsUrlAmigavel = Turba.BLL.Utilitarios.Formatar.GerarUrlAmigavel(pEntity);

                base.Gravar(pEntity);

                if (gerarURLAmigavel)
                {
                    pEntity.DsUrlAmigavel = Turba.BLL.Utilitarios.Formatar.GerarUrlAmigavel(pEntity);
                    base.Gravar(pEntity);
                }
            }
            catch (Exception ex)
            {
                this.ReciclarContext();
                throw ex;
            }
        }

        public override void Delete(Noticia_Tb pEntity)
        {
            try
            {
                Turba.BLL.Cadastro.BLLImagemNoticia noticiaBll = this.CriarObjetoNoMesmoContexto<BLL.Cadastro.BLLImagemNoticia>();

                noticiaBll.DeleteRange(pEntity.ImagemNoticia_Tb.ToList());

                base.Delete(pEntity);
            }
            catch (Exception ex)
            {
                this.ReciclarContext();
                throw ex;
            }
        }

        public void Inserir(Noticia_Tb noticia, Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.Solicitacao_Anexo[] Anexos)
        {
            try
            {
                string dirPathImagensNoticias = "";
                if (noticia.IdNoticia > 0)
                {
                    BLLImagemNoticia imagemNoticaBll = this.CriarObjetoNoMesmoContexto<BLLImagemNoticia>();

                    dirPathImagensNoticias = HttpContext.Current.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioImagensNoticia) + noticia.IdNoticia.ToString() + "/";
                    foreach (var noticiaImagemTb in noticia.ImagemNoticia_Tb.ToList())
                        if (!File.Exists(dirPathImagensNoticias + noticiaImagemTb.DsPathImagem))
                            imagemNoticaBll.Delete(noticiaImagemTb);
                }

                List<ImagemNoticia_Tb> novasImagensNoticia = new List<ImagemNoticia_Tb>();

                int ordem = noticia.ImagemNoticia_Tb.Count;

                for (int i = 0; i < Anexos.Length; i++)
                {
                    System.IO.FileInfo infoFile = new FileInfo(Anexos[i].NomeNovo);
                    string TempArquivo = HttpContext.Current.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioUploadTemporario + infoFile.Name);

                    if (File.Exists(TempArquivo))
                    {
                        ImagemNoticia_Tb tpImagem = new ImagemNoticia_Tb();

                        tpImagem.DsPathImagem = infoFile.Name;
                        tpImagem.NrOrdemImagem = ++ordem;
                        tpImagem.IdNoticia = noticia.IdNoticia;
                        noticia.ImagemNoticia_Tb.Add(tpImagem);
                        novasImagensNoticia.Add(tpImagem);
                    }
                }

                this.Gravar(noticia);

                //Faço o move das imagens TEMP para seu diretório final e atualizo os caminhos do html da notícia
                string strRegex = "(<img[^>]+src=\")([^\">]+)(Temp)([^\">]+)(\")";
                System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(strRegex, System.Text.RegularExpressions.RegexOptions.Compiled);
                System.Text.RegularExpressions.MatchCollection matches = regex.Matches(noticia.DsNoticia);

                string strTempFilePath = HttpContext.Current.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioUploadTemporario);
                string strTempNewFilePath = HttpContext.Current.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioImagensNoticia + noticia.IdNoticia + "/");
                if (matches.Count > 0)
                {
                    if (!System.IO.Directory.Exists(strTempNewFilePath))
                        System.IO.Directory.CreateDirectory(strTempNewFilePath);

                    foreach (System.Text.RegularExpressions.Match match in matches)
                    {
                        System.IO.File.Move(strTempFilePath + match.Groups[4].Value, strTempNewFilePath + match.Groups[4].Value);
                    }
                }

                noticia.DsNoticia = regex.Replace(noticia.DsNoticia, "$1$2Noticias/" + noticia.IdNoticia.ToString() + "$4$5");
                Gravar(noticia);

                dirPathImagensNoticias = HttpContext.Current.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioImagensNoticia) + noticia.IdNoticia.ToString() + "/";
                if (novasImagensNoticia.Count != 0 && !Directory.Exists(dirPathImagensNoticias))
                    Directory.CreateDirectory(dirPathImagensNoticias);

                for (int i = 0; i < novasImagensNoticia.Count; i++)
                {
                    string tempArquivo = HttpContext.Current.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioUploadTemporario + novasImagensNoticia[i].DsPathImagem);

                    if (File.Exists(tempArquivo))
                    {
                        File.Move(tempArquivo, dirPathImagensNoticias + novasImagensNoticia[i].DsPathImagem);
                        Turba.BLL.Utilitarios.GeraThumb.GerarThumbDaImagem(dirPathImagensNoticias + novasImagensNoticia[i].DsPathImagem, dirPathImagensNoticias + "thumb_" + novasImagensNoticia[i].DsPathImagem, 120, 120);
                    }
                }
            }
            catch (Exception ex)
            {
                this.ReciclarContext();
                throw ex;
            }
        }
    }

    public enum TipoOrdenacaoNoticia
    {
        Nenhum,
        IdC,
        IdD,
        TituloC,
        TituloD,
        CidadeC,
        CidadeD,
        CadastroC,
        CadastroD
    }

}

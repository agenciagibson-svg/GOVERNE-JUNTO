using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;
/**/
namespace Turba.BLL.Solicitacao
{
    public class BLLSolicitacaoAnexo : AbstractBLLTurbaModel<SolicitacaoAnexo_Tb>
    {

        public class Solicitacao_Anexo
        {
            public string DsPath = "";
            public string DsTitulo = "";
            public string Name = "";
            public string tipo = "";
            public int fsize = 0;
            public string NomeNovo = "";

        }



        /// <summary>
        /// Método para obter todas as solicitacoes
        /// </summary>
        /// <returns>Lista com todas as solicitacoes</returns>
        /// Criado por Wander em 06/08/2012
        public IList<SolicitacaoAnexo_Tb> GetAll()
        {
            return Context.SolicitacaoAnexo_Tb
                .OrderBy(p => p.DsPath)
                .ToList();
        }

        /// <summary>
        /// Método que recupera uma lista de anexos para uma determinada solicitação
        /// </summary>
        /// <param name="idSolicitacao"></param>
        /// <returns>Lista contendo anexos</returns>
        public IList<SolicitacaoAnexo_Tb> GetAllPorSolicitacao(int idSolicitacao)
        {
            return Context.SolicitacaoAnexo_Tb
                .Where(p => p.SolicitacaoInteracao_Tb.IdSolicitacao == idSolicitacao)
                .OrderBy(p => p.DsPath)
                .ToList();
        }

        public IList<SolicitacaoAnexo_Tb> FiltraAnexos(IList<SolicitacaoAnexo_Tb> anexos, int idInteracao, string tipoAnexo)
        {
            return anexos.Where(p => p.IdSolicitacaoInteracao == idInteracao && p.FlTipoAnexo == tipoAnexo).ToList();
        }

        /// <summary>
        /// Método que recupera a classe css do arquivo
        /// </summary>
        /// <param name="anexoTb"></param>
        /// <returns>string contendo a classe css que deve ser utilizada no arquivo</returns>
        public static string GetCssClass(SolicitacaoAnexo_Tb anexoTb)
        {
            switch (anexoTb.DsExtensaoArquivo.ToLower())
            {
                case ".doc":
                case ".docx":
                    return "word";

                case ".xls":
                case ".xlsx":
                case ".csv":
                    return "excel";

                case ".pdf":
                    return "pdf";

                case ".ppt":
                case ".pptx":
                    return "powerpoint";

                default:
                    return "pdf";
            }
        }

        public static string GetCssClass(InteracaoAnexo anexoTb)
        {
            switch (anexoTb.DsExtensaoArquivo.ToLower())
            {
                case ".doc":
                case ".docx":
                    return "word";

                case ".xls":
                case ".xlsx":
                case ".csv":
                    return "excel";

                case ".pdf":
                    return "pdf";

                case ".ppt":
                case ".pptx":
                    return "powerpoint";

                default:
                    return "pdf";
            }
        }

        /// <summary>
        /// Método para gerar uma query de filtro dos estados com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a serem pesquisados os estados</param>
        /// <returns>Query básica para ser finalizada pelos outros métodos</returns>
        private IQueryable<SolicitacaoAnexo_Tb> GetQueryById(int codigo)
        {
            var query = Context.SolicitacaoAnexo_Tb.AsQueryable();
            if (codigo > 0)
            {
                //Sempre realize os ajustes nas variáveis de consulta fora do método "Where"
                query = query.Where(p => p.IdSolicitacaoAnexo.Equals(codigo));
            }
            return query.OrderBy(p => p.DsPath);
        }

        private IQueryable<SolicitacaoAnexo_Tb> GetQueryAnexosBySolicitacao(int idSolicitacao)
        {
            var query = this.Context.SolicitacaoAnexo_Tb.AsQueryable();
            query = query
                    .Where(anexo => anexo.SolicitacaoInteracao_Tb.Solicitacao_Tb.IdSolicitacao == idSolicitacao);
            return query;
        }

        /// <summary>
        /// Método que recupera os anexos pelo da interação
        /// </summary>
        /// <param name="idInteracao"></param>
        /// <returns>Lista contendo os anexos da interação selecionada</returns>
        public IList<SolicitacaoAnexo_Tb> GetAnexosByIdInteracao(int idInteracao)
        {
            return GetQueryAnexosByIdInteracao(idInteracao).ToList();
        }

        public IList<InteracaoAnexo> BuscaAnexosPorInteracao(int idInteracao)
        {
            return GetQueryAnexosByIdInteracao(idInteracao).Select(p => new InteracaoAnexo()
            {
                DsExtensaoArquivo = p.DsExtensaoArquivo,
                DsPath = p.DsPath,
                DsTitulo = p.DsTitulo,
                FlTipoAnexo = p.FlTipoAnexo,
                IdSolicitacaoAnexo = p.IdSolicitacaoAnexo,
                IdSolicitacaoInteracao = p.IdSolicitacaoInteracao.Value,
                VrTamanhoArquivo = p.VrTamanhoArquivo.Value,
                IdSolicitacao = p.SolicitacaoInteracao_Tb.IdSolicitacao.Value
            }).ToList();
        }

        /// <summary>
        /// Método que recupera os anexos pelo id da interação e pelo tipo do anexo
        /// </summary>
        /// <param name="idInteracao"></param>
        /// <param name="tipo"></param>
        /// <returns>Lista contendo os anexos da interação e do tipo informado</returns>
        public IList<SolicitacaoAnexo_Tb> GetAnexosByIdInteracao(int idInteracao, string tipo)
        {
            return GetQueryAnexosByIdInteracao(idInteracao).Where(anexo => anexo.FlTipoAnexo == tipo).ToList();
        }

        /// <summary>
        /// Método que retorna a consulta de um anexo pelo ID da interação
        /// </summary>
        /// <param name="idInteracao"></param>
        /// <returns>Query de anexos pelo id da interação</returns>
        private IQueryable<SolicitacaoAnexo_Tb> GetQueryAnexosByIdInteracao(int idInteracao)
        {
            var query = this.Context.SolicitacaoAnexo_Tb.AsQueryable();
            return query
                    .Where(anexo => anexo.SolicitacaoInteracao_Tb.IdSolicitacaoInteracao == idInteracao);
        }

        public IList<SolicitacaoAnexo_Tb> buscaAnexosDocumentoPrefeituraPorIdSolicitacao(int idSolicitacao)
        {
            return buscaAnexosPrefeituraPorIdSolicitacao(idSolicitacao) != null ? buscaAnexosPrefeituraPorIdSolicitacao(idSolicitacao).Where(p => p.FlTipoAnexo == "D").ToList() : null;
        }

        public IList<SolicitacaoAnexo_Tb> buscaAnexosImagemPrefeituraPorIdSolicitacao(int idSolicitacao)
        {
            return buscaAnexosPrefeituraPorIdSolicitacao(idSolicitacao) != null ? buscaAnexosPrefeituraPorIdSolicitacao(idSolicitacao).Where(p => p.FlTipoAnexo == "I").ToList() : null;
        }

        public IList<SolicitacaoAnexo_Tb> buscaAnexosVideoPrefeituraPorIdSolicitacao(int idSolicitacao)
        {
            return buscaAnexosPrefeituraPorIdSolicitacao(idSolicitacao) != null ? buscaAnexosPrefeituraPorIdSolicitacao(idSolicitacao).Where(p => p.FlTipoAnexo == "V").ToList() : null;
        }

        private IQueryable<SolicitacaoAnexo_Tb> buscaAnexosPrefeituraPorIdSolicitacao(int idSolicitacao)
        {
            //Monto a query
            var query = Context.SolicitacaoAnexo_Tb.AsQueryable();

            //Busco as interações por idSolicitacao
            Turba.BLL.Solicitacao.BLLSolicitacaoInteracao bllSolicitacaoInteracao = new Turba.BLL.Solicitacao.BLLSolicitacaoInteracao();
            Turba.BLL.Cadastro.BLLUsuarioPrefeitura bllUsuarioPrefeitura = new Turba.BLL.Cadastro.BLLUsuarioPrefeitura();
            IList<Turba.DAO.SolicitacaoInteracao_Tb> interacoes = bllSolicitacaoInteracao.buscaInteracoesPorIdSolicitacao(idSolicitacao);
            if (interacoes.Count > 0)
            {
                foreach (Turba.DAO.SolicitacaoInteracao_Tb interacao in interacoes)
                {
                    if (bllUsuarioPrefeitura.BuscarUsuarioPrefeituraPorIDUsuario(interacao.IdUsuarioInteracao) != null)
                    {
                        return query.Where(p => p.IdSolicitacaoInteracao == interacao.IdSolicitacaoInteracao);
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Método para gerar uma query de filtro dos com base na interacao da solicitacao
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a serem pesquisados</param>
        /// <returns>Query básica para ser finalizada pelos outros métodos</returns>
        public IQueryable<SolicitacaoAnexo_Tb> GetQueryByCodigoInteracao(int codigo)
        {
            var query = Context.SolicitacaoAnexo_Tb.AsQueryable();
            if (codigo > 0)
            {
                //Sempre realize os ajustes nas variáveis de consulta fora do método "Where"
                query = query.Where(p => p.IdSolicitacaoInteracao.Equals(codigo));
            }
            return query.OrderBy(p => p.DsPath);
        }

        internal IList<SolicitacaoAnexo_Tb> GetAnexosByNotUploadVideo()
        {
            return this.Context.SolicitacaoAnexo_Tb
                .Where(p => p.FlTipoAnexo == "V" && p.DsExtensaoArquivo != null)
                .ToList();
        }

        public String Inserir(Solicitacao_Anexo[] anexos)
        {

            SolicitacaoAnexo_Tb anexos_tb = null;


            try
            {
                Gravar(anexos_tb);



            }
            catch (Exception ex)
            {

                return ex.InnerException.Message;
            }

            return "";
        }

        /// <summary>
        /// Enumerador para odernação do resultado da query.
        /// </summary>
        public enum TipoOrdenacaoSolicitacaoAnexo
        {
            Nenhum,
            CodigoCrescente,
            CodigoDecrescente,
            DataCadastroCrescente,
            DataCadastroDecrescente
        }


        /// <summary>
        /// Método para obter as solicitações já ordenadas pelos parâmetros passados. 
        /// </summary>
        /// <param name="tipoOrdenacao">enumerador com as opções de filtro</param>
        /// <param name="tipoArquivo">tipo de arquivo para filtro I = Imagem | V = Video | D = Documentos</param>
        /// <param name="ascendente"> true para retorno ascendente e false para retorno descendente</param>
        /// <param name="registroInicial"> posição do registro inicial</param>
        /// <param name="quatidade">quantidade de registros retornados</param>
        /// <returns></returns>
        public IList<SolicitacaoAnexo_Tb> GetAnexosOrdenados(string tipoAnexo, TipoOrdenacaoSolicitacaoAnexo tipoOrdenacao, int registroInicial, int quatidade)
        {
            return GetQueryOrdenada(tipoAnexo, tipoOrdenacao).Skip(registroInicial).Take(quatidade).ToList();
        }

        public IList<SolicitacaoAnexo_Tb> GetAnexosOrdenados(string tipoAnexo, TipoOrdenacaoSolicitacaoAnexo tipoOrdenacao, int registroInicial, int quatidade, int idCidade, bool exibeCanceladas)
        {
            if(exibeCanceladas)
                return GetQueryOrdenada(tipoAnexo, tipoOrdenacao).Where(p => p.SolicitacaoInteracao_Tb.Solicitacao_Tb.IdCidade == idCidade).Skip(registroInicial).Take(quatidade).ToList();
            return GetQueryOrdenada(tipoAnexo, tipoOrdenacao).Where(p => p.SolicitacaoInteracao_Tb.Solicitacao_Tb.IdCidade == idCidade && p.SolicitacaoInteracao_Tb.Solicitacao_Tb.IdStatusSolicitacao != (int)StatusSolicitacao.Cancelada).Skip(registroInicial).Take(quatidade).ToList();
        }

        public IList<SolicitacaoAnexo_Tb> GetAnexosOrdenados(string tipoAnexo, TipoOrdenacaoSolicitacaoAnexo tipoOrdenacao, int registroInicial, int quatidade, int idCidade)
        {
            return GetQueryOrdenada(tipoAnexo, tipoOrdenacao).Where(p => p.SolicitacaoInteracao_Tb.Solicitacao_Tb.IdCidade == idCidade).Skip(registroInicial).Take(quatidade).ToList();
        }

        /// <summary>
        /// Método utilizado para setar a ordenação dos anexos.
        /// </summary>
        /// <param name="tipoOrdenacao">enumerador pela qual a query será ordenada</param>
        /// <param name="ascendente">true para ascendente e false para descendente</param>
        /// <returns></returns>
        private IEnumerable<SolicitacaoAnexo_Tb> GetQueryOrdenada(string tipoAnexo, TipoOrdenacaoSolicitacaoAnexo tipoOrdenacao)
        {
            var query = Context.SolicitacaoAnexo_Tb.AsQueryable();
            query = query.Where(p => p.FlTipoAnexo == tipoAnexo);

            if (tipoOrdenacao == TipoOrdenacaoSolicitacaoAnexo.Nenhum)
                return query;

            Func<SolicitacaoAnexo_Tb, object> campoOdernacao = null;
            switch (tipoOrdenacao)
            {
                case TipoOrdenacaoSolicitacaoAnexo.CodigoCrescente:
                case TipoOrdenacaoSolicitacaoAnexo.CodigoDecrescente:
                    campoOdernacao = p => p.IdSolicitacaoInteracao;
                    break;
                case TipoOrdenacaoSolicitacaoAnexo.DataCadastroCrescente:
                case TipoOrdenacaoSolicitacaoAnexo.DataCadastroDecrescente:
                    campoOdernacao = p => p.SolicitacaoInteracao_Tb.DtCadastro;
                    break;
                default:
                    break;
            }

            if (tipoOrdenacao == TipoOrdenacaoSolicitacaoAnexo.CodigoCrescente || tipoOrdenacao == TipoOrdenacaoSolicitacaoAnexo.DataCadastroCrescente)
                return query.OrderBy(campoOdernacao);
            else
                return query.OrderByDescending(campoOdernacao);
        }
    }
}

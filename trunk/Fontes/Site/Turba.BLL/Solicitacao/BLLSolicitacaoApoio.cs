using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Solicitacao
{
    public class BLLSolicitacaoApoio : AbstractBLLTurbaModel<SolicitacaoApoio_Tb>
    {

        public class Solicitacao_Apoio
        {
            public string DsPath = "";
            public string DsTitulo = "";
            public Int32 VrTamanhoArquivo = 0;
        }


        /// <summary>
        /// Método para obter todas as solicitacoes
        /// </summary>
        /// <returns>Lista com todas as solicitacoes</returns>
        /// Criado por Wander em 06/08/2012
        public IList<SolicitacaoApoio_Tb> GetAll()
        {
            return Context.SolicitacaoApoio_Tb
                .OrderBy(p => p.IdSolicitacaoApoio)
                .ToList();
        }


        /// <summary>
        /// Método para gerar uma query de filtro dos estados com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a serem pesquisados os estados</param>
        /// <returns>Query básica para ser finalizada pelos outros métodos</returns>
        private IQueryable<SolicitacaoApoio_Tb> GetQueryById(int codigo)
        {
            var query = Context.SolicitacaoApoio_Tb.AsQueryable();
            if (codigo > 0)
            {
                //Sempre realize os ajustes nas variáveis de consulta fora do método "Where"
                query = query.Where(p => p.IdSolicitacaoApoio.Equals(codigo));
            }
            return query.OrderBy(p => p.IdSolicitacaoApoio);
        }

        /// <summary>
        /// Verifica se o usuário já apoiou a solicitação em questão
        /// </summary>
        /// <param name="idSolicitacao">id da solicitação</param>
        /// <param name="idUsuario">id do usuário que está apoiando</param>
        /// <returns>boolean</returns>
        public bool VerificaApoio(int idSolicitacao, int idUsuario)
        {
            return Context.SolicitacaoApoio_Tb
                           .AsQueryable()
                           .Where(p => p.IdSolicitacao == idSolicitacao && p.IdUsuarioApoiante == idUsuario)
                           .Count() > 0;
        }

        public String CadastrarApoio(int idSolicitacao, int idUsuario, bool positivo)
        {

            if (idSolicitacao <= 0)
                return "Não foi possível encontrar a solicitação, tente novamente mais tarde.";
            if (idUsuario <= 0)
                return "Não foi possível encontrar o usuário, tente novamente mais tarde.";

            //Verifico se já foi apoiado
            if (VerificaApoio(idSolicitacao, idUsuario))
            {
                return "Você já apoiou esta solicitação.";
            }

            Turba.DAO.SolicitacaoApoio_Tb solicitacaoApoio = new Turba.DAO.SolicitacaoApoio_Tb();
            solicitacaoApoio.IdUsuarioApoiante = idUsuario;
            solicitacaoApoio.IdSolicitacao = idSolicitacao;
            
            Turba.BLL.Solicitacao.BLLSolicitacao bllSolicitacao = new Turba.BLL.Solicitacao.BLLSolicitacao();
            Turba.DAO.Solicitacao_Tb solicitacao = bllSolicitacao.GetById(idSolicitacao);

            //Não permitir que a solicitação seja apoiada após avaliada;
            if (solicitacao.VrNota != null)
            {
                return "Esta solicitação não pode receber mais apoios pois já foi avaliada.";
            }

            if (positivo)
                solicitacao.QtApoioPositivo = Convert.ToInt32(solicitacao.QtApoioPositivo) + 1;
            else
                solicitacao.QtApoioNegativo = Convert.ToInt32(solicitacao.QtApoioNegativo) + 1;

            if (solicitacao.IdUsuarioSolicitante == idUsuario)
            {
                return "Você não pode apoiar sua própria solicitação!";
            }

            solicitacao.SolicitacaoApoio_Tb.Add(solicitacaoApoio);
            try
            {
                bllSolicitacao.Gravar(solicitacao);
                return "";
            }
            catch
            {
                return "Tivemos um problema ao registrar seu apoio.Tente novamente mais tarde.";
            }
        }

        /// <summary>
        /// Método para gerar uma query de filtro dos com base no código da solicitacao
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a serem pesquisados</param>
        /// <returns>Query básica para ser finalizada pelos outros métodos</returns>
        public IQueryable<SolicitacaoApoio_Tb> GetQueryByCodigoInteracao(int codigo)
        {
            var query = Context.SolicitacaoApoio_Tb.AsQueryable();

            if (codigo > 0)
            {
                //Sempre realize os ajustes nas variáveis de consulta fora do método "Where"
                query = query.Where(p => p.IdSolicitacao.Equals(codigo));
            }
            return query.OrderBy(p => p.IdSolicitacao);
        }

        public String Inserir(Solicitacao_Apoio[] Apoios)
        {
            SolicitacaoApoio_Tb Apoios_tb = null;

            try
            {
                Gravar(Apoios_tb);

            }
            catch (Exception ex)
            {

                return ex.InnerException.Message;
            }

            return "";
        }

    }
}

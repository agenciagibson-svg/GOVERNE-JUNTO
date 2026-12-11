using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;
using System.Collections;
using System.Web;
using System.IO;
using System.Data;
using System.Data.EntityClient;
using System.Data.Common;
using System.Drawing;
using System.Drawing.Imaging;
using System.Net;

namespace Turba.BLL.Solicitacao
{
    public class BLLSolicitacao : AbstractBLLTurbaModel<Solicitacao_Tb>
    {

        public enum FlStatusAtividade
        {
            Convidado = 1,
            Aceito = 2,
            Recusado = 3
        }

        private static int TOTAL_ITENS_BOX = 10;
        private static List<int> solicitacaoAnexoEnviarYoutube;
        private static List<int> solicitacaoEnviarPoliticos;

        static BLLSolicitacao()
        {
            solicitacaoAnexoEnviarYoutube = new List<int>();
            solicitacaoEnviarPoliticos = new List<int>();
        }

        public string GetFullHttpPathSolicitacao(Solicitacao_Tb solicitacao)
        {
            string pathImagem = string.Empty;

            //Verifico se tem alguma interação, caso tenha, verifica nela(s) se existe alguma imagem
            IList<SolicitacaoAnexo_Tb> anexos = this.Context.SolicitacaoAnexo_Tb
                .Where(p => p.SolicitacaoInteracao_Tb.Solicitacao_Tb.IdSolicitacao == solicitacao.IdSolicitacao && p.FlTipoAnexo == "I").ToList();

            //Verifico se existe algum anexo de imagem
            if (anexos.Count() > 0)
            {
                pathImagem = Turba.BLL.Constantes.AppSettings.URLAcessoSite +
                    string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, solicitacao.IdSolicitacao).Substring(2) +
                    anexos.First().DsPath;
            }
            else
            {
                pathImagem = Turba.BLL.Constantes.AppSettings.URLAcessoSite + "Images/sample/articleHome.jpg";
            }
            return pathImagem;
        }

        public IList<Solicitacao_Tb> RecuperaSolicitacoes(int idUsuarioPolitico, int? idAssessor, DateTime dtInicio, DateTime dtTermino)
        {
            var query = Context.Solicitacao_Tb
                .Where(p => p.DataInicio != null && p.DataTermino != null);

            query = query
                .Where(p => p.DataInicio >= dtInicio && p.DataInicio <= dtTermino);

            return query.ToList();
        }

        public int GetQuantityCadastradasPorCidade(int idCidade)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return this.Context.Solicitacao_Tb.Where(p => p.IdStatusSolicitacao != 5 && p.IdCidade == idCidade && p.FlTipoSolicitacao == idFlTipoSolicitacao).Count();
        }

        public int GetQuantityRespondidasPorCidade(int idCidade)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return this.Context.Solicitacao_Tb.Where(p => p.IdStatusSolicitacao != 5 && p.DsRespostaSolicitacao != null && p.IdCidade == idCidade && p.FlTipoSolicitacao == idFlTipoSolicitacao).Count();
        }

        public int GetQuantityAvaliadasPorCidade(int idCidade)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return this.Context.Solicitacao_Tb.Where(p => p.IdStatusSolicitacao != 5 && p.VrNota != null && p.IdCidade == idCidade && p.FlTipoSolicitacao == idFlTipoSolicitacao).Count();
        }

        public string CadastrarApoio(int idSolicitacao, bool apoio, string dsMotivo)
        {
            Solicitacao_Tb solicitacao = GetById(idSolicitacao);

            if (solicitacao.IdUsuarioPolitico == null)
                return "O solicitante não pediu apoio a nenhum político nesta solicitação";

            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Autenticacao.TipoUsuario.Politico)
                return "Apenas políticos podem apoiar solicitações";

            if (solicitacao.IdUsuarioPolitico != Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuarioPolitico)
                return "Você não é o político requisitado a apoiar esta solicitação";

            /*if (string.IsNullOrWhiteSpace(dsMotivo))
                return "Por favor, informe o motivo de apoio, ou de não apoiar, esta solicitação.";//*/

            solicitacao.DtApoioPolitico = DateTime.Now;
            solicitacao.FlApoioPolitico = apoio;
            solicitacao.DsHashPolitico = null;

            Gravar(solicitacao);

            if (apoio)
            {
                try
                {
                    EnviarEmailApoioPolitico(solicitacao);
                }
                catch (Exception e)
                {
                    return e.Message;
                }
            }

            return "";

        }

        public void EnviarEmailApoioPolitico(Solicitacao_Tb solicitacao)
        {
            Utilitarios.Email email = new Utilitarios.Email();

            email.Subject = "[OSUberlandia] - Solicitação de Apoio | ID # " + solicitacao.IdSolicitacao.ToString();
            //email.TemplateBody = "Template/EmailApoioPolitico.aspx";
            email.Body = Turba.BLL.Utilitarios.Email.TransformarStyleParaInline(Turba.BLL.Utilitarios.Utilitario.GerarHTMLPagina("Template/EmailApoioPoliticoUsuario.aspx", "id=" + solicitacao.IdSolicitacao.ToString()));
            email.To = new List<string>() { solicitacao.Usuario_Tb.DsEmail };
            Turba.SessionController.SolicitacaoSession.IdSolicitacao = solicitacao.IdSolicitacao;
            email.EnviaEmail();
        }

        public IList<SolicitacaoHome> GetSolicitacoesApoioPolitico(int idUsuarioPolitico, int skip, int take)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            IList<Solicitacao_Tb> solicitacoesRAW = Context.Solicitacao_Tb
                .Where(p => p.FlApoioPolitico == true && p.IdUsuarioPolitico == idUsuarioPolitico && p.FlTipoSolicitacao == idFlTipoSolicitacao)
                .OrderByDescending(p => p.DtCadastro)
                .Skip(skip)
                .Take(take).ToList();
            IList<SolicitacaoHome> solicitacoes = new List<SolicitacaoHome>();
            foreach (Solicitacao_Tb p in solicitacoesRAW)
            {
                SolicitacaoHome solicitacaoHome = new SolicitacaoHome();
                solicitacaoHome.DsComplemento = p.DsComplemento;
                solicitacaoHome.DsLogradouro = p.DsLogradouro;
                solicitacaoHome.DsNomeBairro = p.Bairro_Tb == null ? "" : p.Bairro_Tb.DsNome;
                solicitacaoHome.DsNomeCidade = p.Cidade_Tb == null ? "" : p.Cidade_Tb.DsNome;
                solicitacaoHome.DsNomeEstado = p.Cidade_Tb == null ? "" : p.Cidade_Tb.UF_Tb == null ? "" : p.Cidade_Tb.UF_Tb.DsUF;
                solicitacaoHome.DsPathImagem = (p.SolicitacaoInteracao_Tb.Count() > 0 && p.SolicitacaoInteracao_Tb.FirstOrDefault().SolicitacaoAnexo_Tb.Count() > 0 && p.SolicitacaoInteracao_Tb.FirstOrDefault().SolicitacaoAnexo_Tb.Where(sol => sol.FlTipoAnexo == "I").Count() > 0 ? p.SolicitacaoInteracao_Tb.FirstOrDefault().SolicitacaoAnexo_Tb.Where(sol => sol.FlTipoAnexo == "I").FirstOrDefault().DsPath : null);
                solicitacaoHome.DsSegmento = p.TipoSolicitacao_Tb.Segmento_Tb.DsSegmento;
                solicitacaoHome.DsSolicitacao = p.DsSolicitacao;
                solicitacaoHome.DsStatusSolicitacao = "";
                solicitacaoHome.DsTipoSolicitacao = p.TipoSolicitacao_Tb.DsTipoSolicitacao;
                solicitacaoHome.DsTituloSolicitacao = p.DsTituloSolicitacao;
                solicitacaoHome.DsUrlAmigavel = p.DsUrlAmigavel;
                solicitacaoHome.IdSegmento = p.TipoSolicitacao_Tb.IdSegmento.Value;
                solicitacaoHome.IdSolicitacao = p.IdSolicitacao;
                solicitacaoHome.IdStatusSolicitacao = p.IdStatusSolicitacao.Value;
                solicitacaoHome.IdTipoSolicitacao = p.IdTipoSolicitacao.Value;
                solicitacaoHome.NrLogradouro = p.NrLogradouro;
                solicitacaoHome.QtApoioNegativo = p.QtApoioNegativo;
                solicitacaoHome.QtApoioPositivo = p.QtApoioPositivo;
                solicitacaoHome.VrLatitude = p.VrLatitude;
                solicitacaoHome.VrLongitude = p.VrLongitude;
                solicitacaoHome.VrNota = p.VrNota;
                solicitacaoHome.DtCadastro = p.DtCadastro;
                solicitacaoHome.strDtCadastro = p.DtCadastro.ToString("dd/MM/yyyy 'às' hh:mm");
                solicitacaoHome.DsNomeSolicitante = p.Usuario_Tb.DsNome;
                solicitacaoHome.DsUrlAmigavelSolicitante = p.Usuario_Tb.DsUrlAmigavel;

                if (p.Eleitor_Tb != null)
                {
                    Turba.DAO.DadosUsuario dadosEleitor = new Turba.DAO.DadosUsuario();
                    dadosEleitor.CdSexo = p.Eleitor_Tb.CdSexo;
                    dadosEleitor.CdUF = p.Eleitor_Tb.CdUF;
                    dadosEleitor.DsCep = p.Eleitor_Tb.DsCep;
                    dadosEleitor.DsEmail = p.Eleitor_Tb.DsEmail;
                    dadosEleitor.DsEndereco = p.Eleitor_Tb.DsEndereco;
                    dadosEleitor.DsNome = p.Eleitor_Tb.DsNome;
                    dadosEleitor.DsNumero = p.Eleitor_Tb.DsNumero;
                    dadosEleitor.DsTelefone = p.Eleitor_Tb.DsTelefone;
                    dadosEleitor.IdBairro = p.Eleitor_Tb.IdBairro;
                    dadosEleitor.IdCidade = p.Eleitor_Tb.IdCidade;
                    solicitacaoHome.Eleitor = dadosEleitor;
                }

                solicitacoes.Add(solicitacaoHome);
            }

            int i = 1;
            foreach (SolicitacaoHome sol in solicitacoes)
            {
                sol.DsPathImagem = (!string.IsNullOrEmpty(sol.DsPathImagem) ? string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao, sol.IdSolicitacao.ToString()) + sol.DsPathImagem : null);
                sol.NrPosicao = i++;
            }
            return solicitacoes;
        }

        public IList<Solicitacao_Tb> GetSolicitacoesEnviarEmailPrefeitura()
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            DateTime dataCorte = DateTime.Now.AddMinutes(-Turba.BLL.Constantes.AppSettings.TempoCancelamentoSolicitacaoMinutos);
            return Context.Solicitacao_Tb.AsQueryable().Where(sol => sol.FlEnviadoPrefeitura == 0 && sol.DtCadastro <= dataCorte && sol.IdStatusSolicitacao != (int)StatusSolicitacao.Cancelada && sol.FlTipoSolicitacao == idFlTipoSolicitacao).ToList();
        }

        public string ExcluirArquivo(string fileName)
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

        public class SeguimentoRetorno
        {

            public int total { get; set; }
            public List<Seguimento> itens { get; set; }
            public SeguimentoRetorno(int total, List<Seguimento> seguimentos)
            {
                this.total = total;
                this.itens = seguimentos;
            }
        }

        public class Seguimento
        {
            public string name { get; set; }
            public int value { get; set; }
            public Seguimento(String name, int value)
            {
                this.name = name;
                this.value = value;
            }
        }

        public string CancelarSolicitacao(int idSolicitacao, int idUsuario, string motivoCancelamento)
        {
            if (idSolicitacao <= 0)
                return "Não foi possível localizar o Solicitante.";
            if (idUsuario <= 0)
                return "Não foi possível localizar o Usuário.";
            if (motivoCancelamento.Length == 0)
                return "Preencha o motivo do cancelamento da solicitação.";
            Turba.DAO.Solicitacao_Tb solicitacao = GetById(idSolicitacao);
            if (solicitacao.SolicitacaoInteracao_Tb.Count() > 1)
                return "Você não pode cancelar esta solicitação pois ela já foi respondida.";

            if (!(solicitacao.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta ||
                solicitacao.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Visualizada ||
                solicitacao.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Encaminhada))
            {
                return "A solicitação só pode ser cancelada quando está com status Aberta, Visualizada ou Encaminada.";
            }

            if (DateTime.Now >= solicitacao.DtCadastro.AddMinutes(Turba.BLL.Constantes.AppSettings.TempoCancelamentoSolicitacaoMinutos))
                return string.Format("O prazo de {0} minutos para o cancelamento da solicitação foi ultrapassado em {1}.", Turba.BLL.Constantes.AppSettings.TempoCancelamentoSolicitacaoMinutos.ToString(), solicitacao.DtCadastro.AddMinutes(Turba.BLL.Constantes.AppSettings.TempoCancelamentoSolicitacaoMinutos).ToString());
            solicitacao.DtCancelamento = DateTime.Now;
            solicitacao.DsMotivoCancelamento = motivoCancelamento;
            solicitacao.IdUsuarioCancelamento = idUsuario;
            solicitacao.IdStatusSolicitacao = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Cancelada;
            try
            {
                Gravar(solicitacao);
                return "";
            }
            catch
            {
                return "Não consegui processar o seu cancelamento. Tente novamente mais tarde.";
            }
        }

        public string ReportarAbuso(int idSolicitacao)
        {
            if (idSolicitacao <= 0)
                return "Não foi possível localizar a solicitação!";
            try
            {
                Turba.DAO.Solicitacao_Tb solicitacao = GetById(idSolicitacao);
                if (solicitacao != null)
                {
                    solicitacao.FlReportada = true;
                    solicitacao.DtReportada = DateTime.Now;
                    Gravar(solicitacao);

                    try
                    {
                        //Enviar e-mail
                        string emailTurba = Turba.BLL.Constantes.AppSettings.EmailAbuso;
                        Turba.BLL.Utilitarios.Email email = new Turba.BLL.Utilitarios.Email();
                        email.TemplateBody = Resources.ConstantesResource.PathArquivoEmailAbuso;// "Template/EmailReportarAbuso.aspx";
                        email.To = new List<string>() { emailTurba };
                        email.Subject = "Report de Abuso | ID #" + solicitacao.IdSolicitacao.ToString();
                        Turba.SessionController.UsuarioSession.IdUsuario = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
                        Turba.SessionController.SolicitacaoSession.IdSolicitacao = idSolicitacao;
                        email.EnviaEmail();
                    }
                    catch(Exception ex)
                    {
                        Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                    }

                    return "";
                }
                else
                {
                    return "Não foi possível localizar a solicitação!";
                }
            }
            catch
            {
                return "Não foi possível localizar a solicitação!";
            }
        }

        public string DefinirNotaSolicitacao(int idSolicitacao, int idUsuario, int nota, string comentario, string codigo_resposta, string enderecoIp)
        {
            if (idSolicitacao <= 0)
                return "Não conseguimos localizar a solicitação.";
            if (nota < 0 || nota > 5)
                return "A nota deve estar num intervalo de 0 à 5.";
            if (string.IsNullOrWhiteSpace(comentario))
                return "Por favor, preencha o campo comentário.";

            Turba.DAO.Solicitacao_Tb solicitacao = GetById(idSolicitacao);


            solicitacao.VrNota = nota;
            solicitacao.DsComentarioNota = comentario;

            if ((codigo_resposta == "") ||
                 (solicitacao.DsHashAvaliacaoUsuario == "") ||
                 !(solicitacao.DsHashAvaliacaoUsuario.Equals(codigo_resposta))
               )
            {
                //Verifico se está logado
                if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
                    return "Você deve estar logado para realizar esta ação.";

                if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario != solicitacao.IdUsuarioSolicitante)
                    return "Você não é o solicitante que iniciou esta solicitação portanto não pode avalia-la.";
            }
            try
            {

                Turba.DAO.SolicitacaoLogIp_Tb logIp = new SolicitacaoLogIp_Tb();
                logIp.DsIp = enderecoIp;
                logIp.IdSolicitacao = idSolicitacao;
                logIp.IdStatusLog = (int)Turba.BLL.Solicitacao.BLLSolicitacaoInteracao.StatusLogSolicitacao.Avaliada;
                logIp.IdUsuario = idUsuario;
                solicitacao.SolicitacaoLogIp_Tb.Add(logIp);

                solicitacao.DsHashAvaliacaoUsuario = "";
                Gravar(solicitacao);
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        /// <summary>
        /// Método para obter todas as solicitações por bairro
        /// </summary>
        /// <returns>Lista com as solicitações por bairro</returns>
        /// Criado por Eduardo Mendes
        public SeguimentoRetorno GetSeguimentosPorBairro(int bairroId, DateTime dataInicial, DateTime dataFinal)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            var query = (from s in Context.Solicitacao_Tb
                         join t in Context.TipoSolicitacao_Tb on s.IdTipoSolicitacao equals t.IdTipoSolicitacao
                         where s.IdBairro == bairroId && s.DtCadastro >= dataInicial && s.DtCadastro <= dataFinal && s.FlTipoSolicitacao == idFlTipoSolicitacao
                         group t by new { t.DsTipoSolicitacao } into g
                         orderby g.Count() descending
                         select new { Seguimento = g.Key.DsTipoSolicitacao, Quantidade = g.Count() }).Take(TOTAL_ITENS_BOX);


            var seguimentos = new List<Seguimento>();
            int total = 0;
            foreach (var value in query)
            {
                total += value.Quantidade;
                seguimentos.Add(new Seguimento(value.Seguimento, value.Quantidade));
            }

            return new SeguimentoRetorno(total, seguimentos);
        }

        /// <summary>
        /// Método para obter todas as solicitações por cidade
        /// </summary>
        /// <returns>Lista com as solicitações por cidade</returns>
        /// Criado por Eduardo Mendes
        public SeguimentoRetorno GetSeguimentosPorCidade(int cidadeId, DateTime dataInicial, DateTime dataFinal)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            var query = (from s in Context.Solicitacao_Tb
                         join t in Context.TipoSolicitacao_Tb on s.IdTipoSolicitacao equals t.IdTipoSolicitacao
                         where s.IdCidade == cidadeId && s.DtCadastro >= dataInicial && s.DtCadastro <= dataFinal && s.FlTipoSolicitacao == idFlTipoSolicitacao
                         group t by new { t.DsTipoSolicitacao } into g
                         orderby g.Count() descending
                         select new { Seguimento = g.Key.DsTipoSolicitacao, Quantidade = g.Count() }).Take(TOTAL_ITENS_BOX);


            var seguimentos = new List<Seguimento>();
            int total = 0;
            foreach (var value in query)
            {
                total += value.Quantidade;
                seguimentos.Add(new Seguimento(value.Seguimento, value.Quantidade));
            }

            return new SeguimentoRetorno(total, seguimentos);
        }

        public string AprovarSolicitacao(int idSolicitacao, bool aprovar)
        {
            if (idSolicitacao <= 0)
                return "Não foi possível localizar a solicitação!";
            //Busco a solicitação
            try
            {
                Solicitacao_Tb solicitacaoTB = GetById(idSolicitacao);
                if (solicitacaoTB.FlSolicitacaoAprovada != null)
                {
                    return "Esta solicitação já foi " + (solicitacaoTB.FlSolicitacaoAprovada.Value ? "aprovada" : "reprovada");
                }
                solicitacaoTB.FlSolicitacaoAprovada = aprovar;
                try
                {
                    Gravar(solicitacaoTB);
                    return "";
                }
                catch
                {
                    return "Não consegui salvar a aprovação!\\nTente novamente mais tarde!";
                }
            }
            catch
            {
                return "Solicitação não encontrada!";
            }
        }

        /// <summary>
        /// Método para obter todas as solicitações por estado
        /// </summary>
        /// <returns>Lista com as solicitações por estado</returns>
        /// Criado por Eduardo Mendes
        public SeguimentoRetorno GetSeguimentosPorEstado(string estadoId, DateTime dataInicial, DateTime dataFinal)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            var query = (from s in Context.Solicitacao_Tb
                         join t in Context.TipoSolicitacao_Tb on s.IdTipoSolicitacao equals t.IdTipoSolicitacao
                         where s.CdUF == estadoId && s.DtCadastro >= dataInicial && s.DtCadastro <= dataFinal && s.FlTipoSolicitacao == idFlTipoSolicitacao
                         group t by new { t.DsTipoSolicitacao } into g
                         orderby g.Count() descending
                         select new { Seguimento = g.Key.DsTipoSolicitacao, Quantidade = g.Count() }).Take(TOTAL_ITENS_BOX);


            var seguimentos = new List<Seguimento>();
            int total = 0;
            foreach (var value in query)
            {
                total += value.Quantidade;
                seguimentos.Add(new Seguimento(value.Seguimento, value.Quantidade));
            }

            return new SeguimentoRetorno(total, seguimentos);
        }

        /// <summary>
        /// Método para obter todas os bairros por cidade
        /// </summary>
        /// <returns>Lista com os bairros por cidade</returns>
        /// Criado por Eduardo Mendes
        public SeguimentoRetorno GetBairroPorCidade(int cidadeId, DateTime dataInicial, DateTime dataFinal)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            var query = (from s in Context.Solicitacao_Tb
                         join b in Context.Bairro_Tb on s.IdBairro equals b.IdBairro
                         where s.IdCidade == cidadeId && s.DtCadastro >= dataInicial && s.DtCadastro <= dataFinal && s.FlTipoSolicitacao == idFlTipoSolicitacao
                         group b by new { b.DsNome } into g
                         orderby g.Count() descending
                         select new { Seguimento = g.Key.DsNome, Quantidade = g.Count() }).Take(TOTAL_ITENS_BOX);

            var seguimentos = new List<Seguimento>();
            int total = 0;
            foreach (var value in query)
            {
                total += value.Quantidade;
                seguimentos.Add(new Seguimento(value.Seguimento, value.Quantidade));
            }

            return new SeguimentoRetorno(total, seguimentos);
        }

        /// <summary>
        /// Método para obter todas os bairros por cidade
        /// </summary>
        /// <returns>Lista com os bairros por cidade</returns>
        /// Criado por Eduardo Mendes
        public SeguimentoRetorno GetCidadePorEstado(string stateId, DateTime dataInicial, DateTime dataFinal)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            var query = (from s in Context.Solicitacao_Tb
                         join c in Context.Cidade_Tb on s.IdCidade equals c.IdCidade
                         where s.CdUF == stateId && s.DtCadastro >= dataInicial && s.DtCadastro <= dataFinal && s.FlTipoSolicitacao == idFlTipoSolicitacao
                         group c by new { c.DsNome } into g
                         orderby g.Count() descending
                         select new { Seguimento = g.Key.DsNome, Quantidade = g.Count() }).Take(TOTAL_ITENS_BOX);


            var seguimentos = new List<Seguimento>();
            int total = 0;
            foreach (var value in query)
            {
                total += value.Quantidade;
                seguimentos.Add(new Seguimento(value.Seguimento, value.Quantidade));
            }

            return new SeguimentoRetorno(total, seguimentos);
        }

        /// <summary>
        /// Recupera a quantidade de solicitações aguardando moderação
        /// </summary>
        /// <returns>int - quantidade de registros aguardando moderação</returns>
        public int GetQuantitySolicitacoesNaoAprovadas()
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return Context.Solicitacao_Tb.Where(p => p.FlSolicitacaoAprovada == false && p.FlTipoSolicitacao == idFlTipoSolicitacao).Count();
        }

        /// <summary>
        /// Método para obter as solicitacoes por descrição, situação ou segmento
        /// </summary>
        /// <returns>Lista com as solicitações</returns>
        public IList<SolicitacaoCompleta> GetSolicitacoesBySolicitante(int? idUsuarioSolicitante, string dsTitulo, int? situacao, int? idSegmento, TipoOrdenacaoSolicitacaoCompleta tipoOrdenacao)
        {
            return GetQuerySolicitacoesBySolicitante(idUsuarioSolicitante, dsTitulo, situacao, idSegmento, tipoOrdenacao).ToList();
        }

        public IList<SolicitacaoCompleta> GetSolicitacoesBySolicitante(int? idUsuarioSolicitante, string dsTitulo, int? situacao, int? idSegmento, int? flTipoSolicitacao, TipoOrdenacaoSolicitacaoCompleta tipoOrdenacao, int registroInicial, int quatidade)
        {
            return GetQuerySolicitacoesBySolicitante(idUsuarioSolicitante, dsTitulo, situacao, idSegmento, tipoOrdenacao, flTipoSolicitacao).Skip(registroInicial).Take(quatidade).ToList();
        }

        public IList<SolicitacaoCompleta> GetSolicitacoesBySolicitante(int? idUsuarioSolicitante, string dsTitulo, int? situacao, int? idSegmento, TipoOrdenacaoSolicitacaoCompleta tipoOrdenacao, int registroInicial, int quatidade)
        {
            return GetQuerySolicitacoesBySolicitante(idUsuarioSolicitante, dsTitulo, situacao, idSegmento, tipoOrdenacao).Skip(registroInicial).Take(quatidade).ToList();
        }

        public IList<SolicitacaoCompleta> GetSolicitacoesByVereador(int? idUsuarioPolitico, int? idAssessor, string dsTitulo, int? situacao, int? idSegmento, int? flTipoSolicitacao, DateTime? dtInicio, DateTime? dtTermino, TipoOrdenacaoSolicitacaoCompleta tipoOrdenacao, int registroInicial, int quatidade)
        {
            return GetQuerySolicitacoesByVereador(idUsuarioPolitico, idAssessor, dsTitulo, situacao, idSegmento, dtInicio, dtTermino, tipoOrdenacao, flTipoSolicitacao).Skip(registroInicial).Take(quatidade).ToList();
        }

        public IList<SolicitacaoCompleta> GetSolicitacoesAprovacao(string dsTitulo, int? situacao, int? idSegmento, TipoOrdenacaoSolicitacaoCompleta tipoOrdenacao, int registroInicial, int quatidade)
        {
            return GetQuerySolicitacoesBySolicitante(null, dsTitulo, situacao, idSegmento, tipoOrdenacao).Where(p => p.SolicitacaoAprovada == null).Skip(registroInicial).Take(quatidade).ToList();
        }

        public IList<SolicitacaoCompleta> GetSolicitacoesByCidade(int? idCidade, string dsTitulo, int? situacao, int? idSegmento, TipoOrdenacaoSolicitacaoCompleta tipoOrdenacao, int registroInicial, int quatidade)
        {
            return GetQuerySolicitacoesByCidade(idCidade, dsTitulo, situacao, idSegmento, tipoOrdenacao).Skip(registroInicial).Take(quatidade).ToList();
        }

        public IList<Solicitacao_Tb> GetSolicitacoesRespondidasByCidade(int? idCidade, int registroInicial, int quatidade)
        {  
            return GetQueryOrdenada(TipoOrdenacaoSolicitacao.DataCadastro, false).Where(p => p.IdCidade == idCidade && p.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Respondida).Skip(registroInicial).Take(quatidade).ToList();

        }

        /// <summary>
        /// Busca as solicitações, que podem ser aprovadas ou não
        /// </summary>
        /// <param name="idCidade">id da cidade</param>
        /// <param name="dsTitulo">filtro para título</param>
        /// <param name="situacao">id da situação</param>
        /// <param name="idSegmento">id do segmento</param>
        /// <param name="tipoOrdenacao">enumeração tipo da ordenação</param>
        /// <param name="registroInicial">quantos registros irei ignorar</param>
        /// <param name="quatidade">quantidade de registros que serão recuperados</param>
        /// <param name="flSolicitacaoAprovada">se o registro é aprovado</param>
        /// <returns></returns>
        public IList<SolicitacaoCompleta> GetSolicitacoesByCidade(int? idCidade, string dsTitulo, int? situacao, int? idSegmento, TipoOrdenacaoSolicitacaoCompleta tipoOrdenacao, int registroInicial, int quatidade, bool flSolicitacaoAprovada)
        {
            return GetQuerySolicitacoesByCidade(idCidade, dsTitulo, situacao, idSegmento, tipoOrdenacao).Where(p => p.SolicitacaoAprovada == flSolicitacaoAprovada).Skip(registroInicial).Take(quatidade).ToList();
        }

        public int GetQuantitySolicitacoesBySolicitante(int? idUsuarioSolicitante, string dsTitulo, int? situacao, int? idSegmento, int? flTipoSolicitacao)
        {
            return GetQuerySolicitacoesBySolicitante(idUsuarioSolicitante, dsTitulo, situacao, idSegmento, TipoOrdenacaoSolicitacaoCompleta.Nenhuma, flTipoSolicitacao).Count();
        }

        public int GetQuantitySolicitacoesBySolicitante(int? idUsuarioSolicitante, string dsTitulo, int? situacao, int? idSegmento)
        {
            return GetQuerySolicitacoesBySolicitante(idUsuarioSolicitante, dsTitulo, situacao, idSegmento, TipoOrdenacaoSolicitacaoCompleta.Nenhuma).Count();
        }

        public int GetQuantitySolicitacoesByVereador(int? idUsuarioPolitico, int? idAssessor, string dsTitulo, int? situacao, int? idSegmento, int? flTipoSolicitacao, DateTime? dtInicio, DateTime? dtTermino)
        {
            return GetQuerySolicitacoesByVereador(idUsuarioPolitico, idAssessor, dsTitulo, situacao, idSegmento, dtInicio, dtTermino, TipoOrdenacaoSolicitacaoCompleta.Nenhuma, flTipoSolicitacao).Count();
        }

        /// <summary>
        /// Método que busca a quantidade solicitações para aprovação
        /// </summary>
        /// <param name="dsTitulo"></param>
        /// <param name="situacao"></param>
        /// <param name="idSegmento"></param>
        /// <returns></returns>
        public int GetQuantitySolicitacoesAprovacao(string dsTitulo, int? situacao, int? idSegmento)
        {
            return GetQuerySolicitacoesBySolicitante(null, dsTitulo, situacao, idSegmento, TipoOrdenacaoSolicitacaoCompleta.Nenhuma).Where(p => p.SolicitacaoAprovada == null).Count();
        }

        public int GetQuantitySolicitacoesByCidade(int? idCidade, string dsTitulo, int? situacao, int? idSegmento)
        {
            return GetQuerySolicitacoesByCidade(idCidade, dsTitulo, situacao, idSegmento, TipoOrdenacaoSolicitacaoCompleta.Nenhuma).Count();
        }

        /// <summary>
        /// Método que retorna a quantidade de solicitações de acordo com os filtros passados
        /// </summary>
        /// <param name="idCidade"></param>
        /// <param name="dsTitulo"></param>
        /// <param name="situacao"></param>
        /// <param name="idSegmento"></param>
        /// <param name="flSolicitacaoAprovada"></param>
        /// <returns></returns>
        public int GetQuantitySolicitacoesByCidade(int? idCidade, string dsTitulo, int? situacao, int? idSegmento, bool? flSolicitacaoAprovada)
        {
            return GetQuerySolicitacoesByCidade(idCidade, dsTitulo, situacao, idSegmento, TipoOrdenacaoSolicitacaoCompleta.Nenhuma).Where(p => p.SolicitacaoAprovada == flSolicitacaoAprovada).Count();
        }

        private IEnumerable<DAO.SolicitacaoCompleta> GetQuerySolicitacoesByCidade(int? idCidade, string dsTitulo, int? situacao, int? idSegmento, TipoOrdenacaoSolicitacaoCompleta tipoOrdenacao)
        {
            int idSolicitacao = -1;
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            var query = Context.Solicitacao_Tb.AsQueryable()
                .Join(this.Context.TipoSolicitacao_Tb, p => p.IdTipoSolicitacao, p => p.IdTipoSolicitacao, (tb1, tb2) => new { Solicitacao_Tb = tb1, TipoSolicitacao_Tb = tb2 })
                .Join(this.Context.Segmento_Tb, p => p.TipoSolicitacao_Tb.IdSegmento, p => p.IdSegmento, (tb1, tb2) => new { Solicitacao_Tb = tb1.Solicitacao_Tb, TipoSolicitacao_Tb = tb1.TipoSolicitacao_Tb, Segmento_Tb = tb2 })
                .Join(this.Context.Cidade_Tb, p => p.Solicitacao_Tb.IdCidade, p => p.IdCidade, (tb1, tb2) => new { Solicitacao_Tb = tb1.Solicitacao_Tb, TipoSolicitacao_Tb = tb1.TipoSolicitacao_Tb, Segmento_Tb = tb1.Segmento_Tb, Cidade_Tb = tb2 })
                .Join(this.Context.UF_Tb, p => p.Cidade_Tb.CdUF, p => p.CdUF, (tb1, tb2) => new { Solicitacao_Tb = tb1.Solicitacao_Tb, TipoSolicitacao_Tb = tb1.TipoSolicitacao_Tb, Segmento_Tb = tb1.Segmento_Tb, Cidade_Tb = tb1.Cidade_Tb, UF_Tb = tb2 })
                .Join(this.Context.StatusSolicitacao_Tb, p => p.Solicitacao_Tb.IdStatusSolicitacao, p => p.IdStatusSolicitacao, (tb1, tb2) => new { Solicitacao_Tb = tb1.Solicitacao_Tb, TipoSolicitacao_Tb = tb1.TipoSolicitacao_Tb, Segmento_Tb = tb1.Segmento_Tb, Cidade_Tb = tb1.Cidade_Tb, UF_Tb = tb1.UF_Tb, StatusSolicitacao_Tb = tb2 });
            query = query.Where(p => p.Solicitacao_Tb.FlTipoSolicitacao == idFlTipoSolicitacao);
            if (idCidade != null)
                query = query.Where(p => p.Solicitacao_Tb.IdCidade == idCidade.Value);

            if (Int32.TryParse(dsTitulo, out idSolicitacao))
            {
                query = query.Where(p => p.Solicitacao_Tb.IdSolicitacao == idSolicitacao);
            }
            else if (!string.IsNullOrWhiteSpace(dsTitulo))
                query = query.Where(p => p.Solicitacao_Tb.DsTituloSolicitacao.Contains(dsTitulo));

            if (idSegmento != null)
                query = query.Where(p => p.Segmento_Tb.IdSegmento == idSegmento.Value);

            if (situacao != null)
                query = query.Where(p => p.Solicitacao_Tb.IdStatusSolicitacao == situacao.Value);

            var querySolicitacaoCompleta = query.Select(p => new DAO.SolicitacaoCompleta() { IdSolicitacao = p.Solicitacao_Tb.IdSolicitacao, DsTituloSolicitacao = p.Solicitacao_Tb.DsTituloSolicitacao, DsUrlAmigavel = p.Solicitacao_Tb.DsUrlAmigavel, DtCadastro = p.Solicitacao_Tb.DtCadastro, DtUltimaInteracao = p.Solicitacao_Tb.DtUltimaInteracao, DsSegmento = p.Segmento_Tb.DsSegmento, DsStatusSolicitacao = p.StatusSolicitacao_Tb.DsStatusSolicitacao, DsTipoSolicitacao = p.TipoSolicitacao_Tb.DsTipoSolicitacao, DsNomeCidade = p.Cidade_Tb.DsNome, CdUF = p.UF_Tb.CdUF, IdStatusSolicitacao = p.Solicitacao_Tb.IdStatusSolicitacao.Value, SolicitacaoAprovada = p.Solicitacao_Tb.FlSolicitacaoAprovada, DsHashRespostaPrefeitura = p.Solicitacao_Tb.DsHashRespostaPrefeitura, FlPublicadoFacebook = p.Solicitacao_Tb.FlPublicadoFacebook });

            if (tipoOrdenacao == TipoOrdenacaoSolicitacaoCompleta.Nenhuma)
                return querySolicitacaoCompleta.OrderBy(p => p.IdSolicitacao);

            Func<DAO.SolicitacaoCompleta, object> paramOrdenacao = null;

            switch (tipoOrdenacao)
            {
                case TipoOrdenacaoSolicitacaoCompleta.TituloC:
                case TipoOrdenacaoSolicitacaoCompleta.TituloD:
                    paramOrdenacao = p => p.DsTituloSolicitacao;
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.DataC:
                case TipoOrdenacaoSolicitacaoCompleta.DataD:
                    paramOrdenacao = p => p.DtCadastro;
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.LocalC:
                case TipoOrdenacaoSolicitacaoCompleta.LocalD:
                    paramOrdenacao = p => p.CdUF + "-" + p.DsNomeCidade;
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.SegmentoC:
                case TipoOrdenacaoSolicitacaoCompleta.SegmentoD:
                    paramOrdenacao = p => p.DsSegmento;
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.IdC:
                case TipoOrdenacaoSolicitacaoCompleta.IdD:
                    paramOrdenacao = p => p.IdSolicitacao;
                    break;
            }

            if (new TipoOrdenacaoSolicitacaoCompleta[] { TipoOrdenacaoSolicitacaoCompleta.TituloC, TipoOrdenacaoSolicitacaoCompleta.LocalC, TipoOrdenacaoSolicitacaoCompleta.DataC, TipoOrdenacaoSolicitacaoCompleta.SegmentoC, TipoOrdenacaoSolicitacaoCompleta.IdC }.Contains(tipoOrdenacao))
                return querySolicitacaoCompleta.OrderBy(paramOrdenacao);
            else
                return querySolicitacaoCompleta.OrderByDescending(paramOrdenacao);
        }

        private IEnumerable<DAO.SolicitacaoCompleta> GetQuerySolicitacoesBySolicitante(int? idUsuarioSolicitante, string dsTitulo, int? situacao, int? idSegmento, TipoOrdenacaoSolicitacaoCompleta tipoOrdenacao)
        {
            return GetQuerySolicitacoesBySolicitante(idUsuarioSolicitante, dsTitulo, situacao, idSegmento, tipoOrdenacao, null);
        }

        private IEnumerable<DAO.SolicitacaoCompleta> GetQuerySolicitacoesBySolicitante(int? idUsuarioSolicitante, string dsTitulo, int? situacao, int? idSegmento, TipoOrdenacaoSolicitacaoCompleta tipoOrdenacao, int? flTipoSolicitacao)
        {
            var query = Context.Solicitacao_Tb.AsQueryable()
                .Join(this.Context.TipoSolicitacao_Tb, p => p.IdTipoSolicitacao, p => p.IdTipoSolicitacao, (tb1, tb2) => new { Solicitacao_Tb = tb1, TipoSolicitacao_Tb = tb2 })
                .Join(this.Context.Segmento_Tb, p => p.TipoSolicitacao_Tb.IdSegmento, p => p.IdSegmento, (tb1, tb2) => new { Solicitacao_Tb = tb1.Solicitacao_Tb, TipoSolicitacao_Tb = tb1.TipoSolicitacao_Tb, Segmento_Tb = tb2 })
                .Join(this.Context.Cidade_Tb, p => p.Solicitacao_Tb.IdCidade, p => p.IdCidade, (tb1, tb2) => new { Solicitacao_Tb = tb1.Solicitacao_Tb, TipoSolicitacao_Tb = tb1.TipoSolicitacao_Tb, Segmento_Tb = tb1.Segmento_Tb, Cidade_Tb = tb2 })
                .Join(this.Context.UF_Tb, p => p.Cidade_Tb.CdUF, p => p.CdUF, (tb1, tb2) => new { Solicitacao_Tb = tb1.Solicitacao_Tb, TipoSolicitacao_Tb = tb1.TipoSolicitacao_Tb, Segmento_Tb = tb1.Segmento_Tb, Cidade_Tb = tb1.Cidade_Tb, UF_Tb = tb2 })
                .Join(this.Context.StatusSolicitacao_Tb, p => p.Solicitacao_Tb.IdStatusSolicitacao, p => p.IdStatusSolicitacao, (tb1, tb2) => new { Solicitacao_Tb = tb1.Solicitacao_Tb, TipoSolicitacao_Tb = tb1.TipoSolicitacao_Tb, Segmento_Tb = tb1.Segmento_Tb, Cidade_Tb = tb1.Cidade_Tb, UF_Tb = tb1.UF_Tb, StatusSolicitacao_Tb = tb2 });

            if (flTipoSolicitacao != null)
                query = query.Where(p => p.Solicitacao_Tb.FlTipoSolicitacao == flTipoSolicitacao.Value);

            if (idUsuarioSolicitante != null)
                query = query.Where(p => p.Solicitacao_Tb.IdUsuarioSolicitante == idUsuarioSolicitante.Value);

            if (!string.IsNullOrWhiteSpace(dsTitulo))
                query = query.Where(p => p.Solicitacao_Tb.DsTituloSolicitacao.Contains(dsTitulo));

            if (idSegmento != null)
                query = query.Where(p => p.Segmento_Tb.IdSegmento == idSegmento.Value);

            if (situacao != null)
                query = query.Where(p => p.Solicitacao_Tb.IdStatusSolicitacao == situacao.Value);

            var querySolicitacaoCompleta = query.Select(p => new DAO.SolicitacaoCompleta() { DsSolicitacao = p.Solicitacao_Tb.DsSolicitacao, IdSolicitacao = p.Solicitacao_Tb.IdSolicitacao, DsTituloSolicitacao = p.Solicitacao_Tb.DsTituloSolicitacao, DsUrlAmigavel = p.Solicitacao_Tb.DsUrlAmigavel, DtCadastro = p.Solicitacao_Tb.DtCadastro, DtUltimaInteracao = p.Solicitacao_Tb.DtUltimaInteracao, DsSegmento = p.Segmento_Tb.DsSegmento, DsStatusSolicitacao = p.StatusSolicitacao_Tb.DsStatusSolicitacao, DsTipoSolicitacao = p.TipoSolicitacao_Tb.DsTipoSolicitacao, DsNomeCidade = p.Cidade_Tb.DsNome, CdUF = p.UF_Tb.CdUF, IdStatusSolicitacao = p.Solicitacao_Tb.IdStatusSolicitacao.Value, SolicitacaoAprovada = p.Solicitacao_Tb.FlSolicitacaoAprovada });

            if (tipoOrdenacao == TipoOrdenacaoSolicitacaoCompleta.Nenhuma)
                return querySolicitacaoCompleta;

            Func<DAO.SolicitacaoCompleta, object> paramOrdenacao = null;

            switch (tipoOrdenacao)
            {
                case TipoOrdenacaoSolicitacaoCompleta.TituloC:
                case TipoOrdenacaoSolicitacaoCompleta.TituloD:
                    paramOrdenacao = p => p.DsTituloSolicitacao;
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.DataC:
                case TipoOrdenacaoSolicitacaoCompleta.DataD:
                    paramOrdenacao = p => p.DtCadastro;
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.LocalC:
                case TipoOrdenacaoSolicitacaoCompleta.LocalD:
                    paramOrdenacao = p => p.CdUF + "-" + p.DsNomeCidade;
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.SegmentoC:
                case TipoOrdenacaoSolicitacaoCompleta.SegmentoD:
                    paramOrdenacao = p => p.DsSegmento;
                    break;
            }

            if (new TipoOrdenacaoSolicitacaoCompleta[] { TipoOrdenacaoSolicitacaoCompleta.TituloC, TipoOrdenacaoSolicitacaoCompleta.LocalC, TipoOrdenacaoSolicitacaoCompleta.DataC, TipoOrdenacaoSolicitacaoCompleta.SegmentoC }.Contains(tipoOrdenacao))
                return querySolicitacaoCompleta.OrderBy(paramOrdenacao);
            else
                return querySolicitacaoCompleta.OrderByDescending(paramOrdenacao);
        }

        private IEnumerable<DAO.SolicitacaoCompleta> GetQuerySolicitacoesByVereador(int? idUsuarioPolitico, int? idAssessor, string dsTitulo, int? situacao, int? idSegmento, DateTime? dtInicio, DateTime? dtTermino, TipoOrdenacaoSolicitacaoCompleta tipoOrdenacao, int? idFlTipoSolicitacao)
        {
            var query = Context.Solicitacao_Tb.AsQueryable()
                .Join(this.Context.TipoSolicitacao_Tb, p => p.IdTipoSolicitacao, p => p.IdTipoSolicitacao, (tb1, tb2) => new { Solicitacao_Tb = tb1, TipoSolicitacao_Tb = tb2 })
                .Join(this.Context.Segmento_Tb, p => p.TipoSolicitacao_Tb.IdSegmento, p => p.IdSegmento, (tb1, tb2) => new { Solicitacao_Tb = tb1.Solicitacao_Tb, TipoSolicitacao_Tb = tb1.TipoSolicitacao_Tb, Segmento_Tb = tb2 })
                .Join(this.Context.Cidade_Tb, p => p.Solicitacao_Tb.IdCidade, p => p.IdCidade, (tb1, tb2) => new { Solicitacao_Tb = tb1.Solicitacao_Tb, TipoSolicitacao_Tb = tb1.TipoSolicitacao_Tb, Segmento_Tb = tb1.Segmento_Tb, Cidade_Tb = tb2 })
                .Join(this.Context.UF_Tb, p => p.Cidade_Tb.CdUF, p => p.CdUF, (tb1, tb2) => new { Solicitacao_Tb = tb1.Solicitacao_Tb, TipoSolicitacao_Tb = tb1.TipoSolicitacao_Tb, Segmento_Tb = tb1.Segmento_Tb, Cidade_Tb = tb1.Cidade_Tb, UF_Tb = tb2 })
                .Join(this.Context.StatusSolicitacao_Tb, p => p.Solicitacao_Tb.IdStatusSolicitacao, p => p.IdStatusSolicitacao, (tb1, tb2) => new { Solicitacao_Tb = tb1.Solicitacao_Tb, TipoSolicitacao_Tb = tb1.TipoSolicitacao_Tb, Segmento_Tb = tb1.Segmento_Tb, Cidade_Tb = tb1.Cidade_Tb, UF_Tb = tb1.UF_Tb, StatusSolicitacao_Tb = tb2 });

            if (idFlTipoSolicitacao != null)
                query = query.Where(p => p.Solicitacao_Tb.FlTipoSolicitacao == idFlTipoSolicitacao);

            if (idUsuarioPolitico != null)
                query = query.Where(p => p.Solicitacao_Tb.IdUsuarioPolitico == idUsuarioPolitico.Value);

            if (!string.IsNullOrWhiteSpace(dsTitulo))
                query = query.Where(p => p.Solicitacao_Tb.DsTituloSolicitacao.StartsWith(dsTitulo));

            if (dtInicio != null)
                query = query.Where(p => p.Solicitacao_Tb.DtCadastro >= dtInicio.Value);

            if (dtTermino != null)
                query = query.Where(p => p.Solicitacao_Tb.DtCadastro <= dtTermino.Value);

            if (idAssessor != null)
                query = query.Where(p => p.Solicitacao_Tb.IdUsuarioSolicitante == idAssessor.Value);

            if (idSegmento != null)
                query = query.Where(p => p.Segmento_Tb.IdSegmento == idSegmento.Value);

            if (situacao != null)
                query = query.Where(p => p.Solicitacao_Tb.IdStatusSolicitacao == situacao.Value);

            var querySolicitacaoCompleta = query.Select(p => new DAO.SolicitacaoCompleta() { DsSolicitacao = p.Solicitacao_Tb.DsSolicitacao, IdSolicitacao = p.Solicitacao_Tb.IdSolicitacao, DsTituloSolicitacao = p.Solicitacao_Tb.DsTituloSolicitacao, DsUrlAmigavel = p.Solicitacao_Tb.DsUrlAmigavel, DtCadastro = p.Solicitacao_Tb.DtCadastro, DtUltimaInteracao = p.Solicitacao_Tb.DtUltimaInteracao, DsSegmento = p.Segmento_Tb.DsSegmento, DsStatusSolicitacao = p.StatusSolicitacao_Tb.DsStatusSolicitacao, DsTipoSolicitacao = p.TipoSolicitacao_Tb.DsTipoSolicitacao, DsNomeCidade = p.Cidade_Tb.DsNome, CdUF = p.UF_Tb.CdUF, IdStatusSolicitacao = p.Solicitacao_Tb.IdStatusSolicitacao.Value, SolicitacaoAprovada = p.Solicitacao_Tb.FlSolicitacaoAprovada, IdUsuarioSolicitante = p.Solicitacao_Tb.IdUsuarioSolicitante.Value, DsNomeSolicitante = p.Solicitacao_Tb.Usuario_Tb.DsNome, FlApoioPolitico = p.Solicitacao_Tb.FlApoioPolitico });

            if (tipoOrdenacao == TipoOrdenacaoSolicitacaoCompleta.Nenhuma)
                return querySolicitacaoCompleta;

            Func<DAO.SolicitacaoCompleta, object> paramOrdenacao = null;

            switch (tipoOrdenacao)
            {
                case TipoOrdenacaoSolicitacaoCompleta.TituloC:
                case TipoOrdenacaoSolicitacaoCompleta.TituloD:
                    paramOrdenacao = p => p.DsTituloSolicitacao;
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.DataC:
                case TipoOrdenacaoSolicitacaoCompleta.DataD:
                    paramOrdenacao = p => p.DtCadastro;
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.LocalC:
                case TipoOrdenacaoSolicitacaoCompleta.LocalD:
                    paramOrdenacao = p => p.CdUF + "-" + p.DsNomeCidade;
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.SegmentoC:
                case TipoOrdenacaoSolicitacaoCompleta.SegmentoD:
                    paramOrdenacao = p => p.DsSegmento;
                    break;
            }

            if (new TipoOrdenacaoSolicitacaoCompleta[] { TipoOrdenacaoSolicitacaoCompleta.TituloC, TipoOrdenacaoSolicitacaoCompleta.LocalC, TipoOrdenacaoSolicitacaoCompleta.DataC, TipoOrdenacaoSolicitacaoCompleta.SegmentoC }.Contains(tipoOrdenacao))
                return querySolicitacaoCompleta.OrderBy(paramOrdenacao);
            else
                return querySolicitacaoCompleta.OrderByDescending(paramOrdenacao);
        }

        public enum TipoOrdenacaoSolicitacaoCompleta
        {
            IdC,
            IdD,
            Nenhuma,
            TituloC,
            TituloD,
            DataC,
            DataD,
            LocalC,
            LocalD,
            SegmentoC,
            SegmentoD
        }

        /// <summary>
        /// Método para obter todas as solicitacoes
        /// </summary>
        /// <returns>Lista com todas as solicitacoes</returns>
        /// Criado por Wander em 06/08/2012
        public IList<Solicitacao_Tb> GetAll()
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return Context.Solicitacao_Tb
                .Where(p => p.FlTipoSolicitacao == idFlTipoSolicitacao)
                .OrderBy(p => p.DtCadastro)
                .ToList();
        }

        /// <summary>
        /// Método para obter todas as solicitacoes por status
        /// </summary>
        /// <returns>Lista com todas as solicitacoes</returns>
        /// Criado por Wander em 06/08/2012
        public IList<Solicitacao_Tb> GetAllAbertas()
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return Context.Solicitacao_Tb
                .Where(p => p.StatusSolicitacao_Tb.IdStatusSolicitacao != 5 && p.FlTipoSolicitacao == idFlTipoSolicitacao)
                .OrderBy(p => p.DtCadastro)
                .ToList();
        }


        /// <summary>
        /// Método para gerar uma query de filtro dos estados com base no nome
        /// </summary>
        /// <param name="nome">Nome ou parte do nome a serem pesquisados os estados</param>
        /// <returns>Query básica para ser finalizada pelos outros métodos</returns>
        private IQueryable<Solicitacao_Tb> GetQueryById(int codigo)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            var query = Context.Solicitacao_Tb.AsQueryable();
            if (codigo > 0)
            {
                //Sempre realize os ajustes nas variáveis de consulta fora do método "Where"
                query = query.Where(p => p.IdUsuarioSolicitante.Equals(codigo) && p.FlTipoSolicitacao == idFlTipoSolicitacao);
            }
            return query.OrderBy(p => p.DtCadastro);
        }

        private void EnviarEmail(Solicitacao_Tb pEntity, int Tipo)
        {
            Turba.BLL.Utilitarios.Email email = new Utilitarios.Email();

            if (Tipo == 1)
            {
                email.TemplateBody = Turba.BLL.Resources.SolicitacaoResource.TemplateAberturaSolicitacaoUsuario;
                email.Subject = string.Format(Turba.BLL.Resources.SolicitacaoResource.AssuntoEmailUsuario, pEntity.IdSolicitacao.ToString());
            }
            else
                if (Tipo == 2)
                {
                    email.TemplateBody = Turba.BLL.Resources.SolicitacaoResource.TemplateEmailRespostaPrefeitura;
                    email.Subject = string.Format(Turba.BLL.Resources.SolicitacaoResource.AssuntoEmailRespostaPrefeitura, pEntity.IdSolicitacao.ToString());
                }



            Usuario_Tb usuarioTb = null;// pEntity.Usuario_Tb;
            if (usuarioTb == null)
                usuarioTb = this.CriarObjetoNoMesmoContexto<BLL.Autenticacao.BLLUsuarioPersistencia>().GetById(pEntity.IdUsuarioSolicitante.Value);



            Turba.SessionController.SolicitacaoSession.IdSolicitacao = pEntity.IdSolicitacao;
            Turba.SessionController.SolicitacaoSession.TituloSolicitacao = pEntity.DsTituloSolicitacao;

            email.To = new List<string>() { usuarioTb.DsEmail };
            email.Bcc = Turba.BLL.Constantes.AppSettings.CopiaOculta.Split('$').ToList();
            email.EnviaEmail();
        }

        private void EnviarEmailPrefeitura(Solicitacao_Tb pEntity)
        {
            Turba.BLL.Utilitarios.Email email = new Utilitarios.Email();
            email.TemplateBody = Turba.BLL.Resources.SolicitacaoResource.TemplateEmailAberturaSolititacaoPrefeitura;
            email.Subject = string.Format(Turba.BLL.Resources.SolicitacaoResource.AssuntoEmailUsuario, pEntity.IdSolicitacao.ToString());


            email.To = new List<string>() { GetUsuarioPrefeituraSolicitacao(pEntity.IdSolicitacao).DsEmail };
            email.Bcc = new List<string>() { Turba.BLL.Constantes.AppSettings.EmailContato };

            Turba.SessionController.SolicitacaoSession.IdSolicitacao = pEntity.IdSolicitacao;
            Turba.SessionController.SolicitacaoSession.TituloSolicitacao = pEntity.DsTituloSolicitacao;
            email.EnviaEmail();
        }

        public String Responder(int idSolicitacao, int idUsuario, DateTime? dataResolucao, string respostaPrefeitura, Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.Solicitacao_Anexo[] anexos, string enderecoIp)
        {
            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null)
                return "Você deve estar conectado ao sistema para poder responder.";

            if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Turba.BLL.Autenticacao.TipoUsuario.UsuarioPrefeitura &&
                Turba.BLL.Autenticacao.Usuario.UsuarioAtual.TipoUsuario != Autenticacao.TipoUsuario.Master)
                return "Você não tem permissão para realizar esta ação!";

            if (idSolicitacao == 0)
                return "Não foi possível selecionar a solicitação, tente novamente mais tarde.";

            /*if (dataResolucao == null)
                return "Preencha o campo data de resolução.";//*/
            if (respostaPrefeitura == null || string.IsNullOrEmpty(respostaPrefeitura))
                return "Preencha o campo de resposta da prefeitura.";
            int? statusAntigo;
            //Salvo a resposta da prefeitura
            Solicitacao_Tb solicitacao = GetById(idSolicitacao);

            //Verifico se a cidade do usuário da prefeitura é a mesma cidade da reclamação
            if (Autenticacao.Usuario.UsuarioAtual.TipoUsuario == Autenticacao.TipoUsuario.UsuarioPrefeitura && solicitacao.IdCidade != Autenticacao.Usuario.UsuarioAtual.IdCidadePrefeitura)
            {
                return "Você não possui autorização para realizar esta ação.";
            }

            statusAntigo = solicitacao.IdStatusSolicitacao;
            solicitacao.DtResolucao = dataResolucao;
            solicitacao.DtUltimaInteracao = DateTime.Now;
            solicitacao.IdStatusSolicitacao = (int?)Turba.BLL.Solicitacao.StatusSolicitacao.Respondida;

            #region REGISTRA O LOG DE IP DE RESPOSTA
            Turba.DAO.SolicitacaoLogIp_Tb logIp = new Turba.DAO.SolicitacaoLogIp_Tb();
            logIp.DsIp = enderecoIp;
            logIp.IdStatusLog = (int)Turba.BLL.Solicitacao.BLLSolicitacaoInteracao.StatusLogSolicitacao.Respondida;
            logIp.IdUsuario = idUsuario;
            solicitacao.SolicitacaoLogIp_Tb.Add(logIp);
            #endregion

            if (!string.IsNullOrEmpty(solicitacao.DsRespostaSolicitacao))
            {
                return "Esta solicitação já foi respondida.";
            }
            else
            {
                solicitacao.DsRespostaSolicitacao = respostaPrefeitura;
            }

            //Crio a Iteração
            Turba.DAO.SolicitacaoInteracao_Tb solicitacaoInteracao = new Turba.DAO.SolicitacaoInteracao_Tb();
            solicitacaoInteracao.IdUsuarioInteracao = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
            solicitacaoInteracao.IdStatusSolicitacaoAnterior = statusAntigo;
            solicitacaoInteracao.IdStatusSolicitacaoAtual = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Respondida;
            solicitacaoInteracao.DtCadastro = DateTime.Now;
            solicitacaoInteracao.DsInteracao = "Solicitação Respondida";
            solicitacaoInteracao.Solicitacao_Tb = solicitacao;
            solicitacao.SolicitacaoInteracao_Tb.Add(solicitacaoInteracao);

            solicitacao.DsHashRespostaPrefeitura = "";

            IList<Turba.DAO.SolicitacaoAnexo_Tb> listaNovosAnexos = AdicionarAnexosSolicitacao(solicitacaoInteracao, anexos);

            try
            {
                solicitacao.FlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
                Gravar(solicitacao);

                MoverNovosAnexos(listaNovosAnexos);
            }
            catch (Exception ex)
            {

                return ex.InnerException.Message;
            }

            try
            {
                EnviarEmail(solicitacao, 2);
                solicitacao.FlEnviadoUsuario = 1;// tudo certo.
                solicitacao.FlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
                Gravar(solicitacao);

            }
            catch (Exception ex)
            {
                Utilitarios.LogException.GravaLogException(ex);
                solicitacao.FlEnviadoUsuario = 0;// deu error

            }


            try
            {
                solicitacao.FlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
                Gravar(solicitacao);

                //Envia e-mail para o vereador


                MoverNovosAnexos(listaNovosAnexos);
            }
            catch (Exception ex)
            {

                return ex.InnerException.Message;
            }


            return "";
        }

        public void AtualizarStatusAtividade(int idAtividade, int flStatus)
        {
            using (BLLUsuarioAtividade bllAtividade = new BLLUsuarioAtividade())
            {
                DAO.UsuarioAtividade_Tb atividade = bllAtividade.GetById(idAtividade);
                atividade.FlStatusAtividade = (short)flStatus;
                bllAtividade.Gravar(atividade);
            }
        }

        public void EnviarEmailConvite(int idAtividade)
        {
            using (BLLUsuarioAtividade bllAtividade = new BLLUsuarioAtividade())
            {
                DAO.UsuarioAtividade_Tb atividade = bllAtividade.GetById(idAtividade);
                EnviarEmailConvite(atividade);
                atividade.FlStatusAtividade = (int)FlStatusAtividade.Convidado;
                bllAtividade.Gravar(atividade);
            }
        }

        public void EnviarEmailConvite(UsuarioAtividade_Tb atividade)
        {
            if (atividade != null)
            {
                Turba.DAO.Solicitacao_Tb solicitacao = atividade.Solicitacao_Tb;
                Usuario_Tb assessor = atividade.Usuario_Tb;

                Turba.BLL.Utilitarios.Email email = new Turba.BLL.Utilitarios.Email();
                email.Body = Turba.BLL.Utilitarios.Email.TransformarStyleParaInline(
                    Turba.BLL.Utilitarios.Utilitario.MakeGetRequest(
                        Turba.BLL.Constantes.AppSettings.URLAcessoSite + string.Format("template/EmailConviteAssessor.aspx?id={0}", atividade.IdUsuarioAtividade.ToString())));
                email.To = new List<string>() { assessor.DsEmail };
                email.Bcc = Turba.BLL.Constantes.AppSettings.CopiaOculta.Split('$').ToList();
                email.Subject = "Convite para atividade | ID: #" + solicitacao.IdSolicitacao.ToString();
                email.EnviaEmailAssyncrono();
            }
        }

        public bool JaPossuiAtividadeHorario(DateTime inicio, DateTime termino, int idAssessor)
        {
            return this.Context.Solicitacao_Tb
                .Where(p => p.DataInicio != null && p.DataTermino != null && ((inicio >= p.DataInicio && inicio <= p.DataTermino) || (termino >= p.DataInicio && termino <= p.DataTermino)))
                .Count() > 0;
        }

        public Solicitacao_Tb GetEventoAssessorData(DateTime inicio, DateTime termino, int idAssessor)
        {
            return this.Context.Solicitacao_Tb
                .Where(p => p.DataInicio != null && p.DataTermino != null && ((inicio >= p.DataInicio && inicio <= p.DataTermino) || (termino >= p.DataInicio && termino <= p.DataTermino)))
                .FirstOrDefault();
        }

        private void EnviarEmailsConviteAtividade(List<AtividadeConviteExterno_Tb> convites)
        {
            foreach (AtividadeConviteExterno_Tb convite in convites)
            {
                Utilitarios.Email email = new Utilitarios.Email();
                email.Body = Turba.BLL.Utilitarios.Email.TransformarStyleParaInline(
                    Turba.BLL.Utilitarios.Utilitario.MakeGetRequest(
                        Turba.BLL.Constantes.AppSettings.URLAcessoSite + string.Format("template/EmailConviteAtualizacao.aspx?id={0}", convite.IdAtividadeConviteExterno)));
                email.To = new List<string>() { convite.DsEmail };
                email.Subject = string.Format("Convite para à atividade {0} | #{1}", convite.Solicitacao_Tb.DsTituloSolicitacao, convite.IdAtividadeConviteExterno);
                email.EnviaEmailAssyncrono();
            }
        }

        public string CadastrarAtividade(int idUsuarioSolicitante, DateTime dataInicio, DateTime dataTermino, int idSegmento, int idTipoSolicitacao, int idPolitico, int? idBairro, int? idCidade, string dsLogradouro, string vrNumeroLogradouro, string dsTituloSolicitacao, string dsDescricaoSolicitacao, string vrLatitude, string vrLongitude, Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.Solicitacao_Anexo[] arrayAnexos, string enderecoIp, int[] idsAssessores, string[] convidadosExternos, int[] eleitoresConvidados)
        {
            if (idSegmento <= 0)
                return "Por favor, selecione um segmento";
            if (idTipoSolicitacao <= 0)
                return "Por favor, selecione um tipo de solicitação";
            if (string.IsNullOrEmpty(dsTituloSolicitacao))
                return "Por favor, preencha o campo título da solicitação";
            if (string.IsNullOrEmpty(dsDescricaoSolicitacao))
                return "Por favor, preencha o campo descrição da solicitação";
            if (dsTituloSolicitacao.Length > 100)
                return "Título da solicitação muito grande, diminua um pouco.";
            Turba.DAO.Solicitacao_Tb Solicitacao = new Turba.DAO.Solicitacao_Tb();

            Turba.DAO.Usuario_Tb solicitanteTb = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(idUsuarioSolicitante);

            //string[] convidadosExternos, int[] eleitoresConvidados
            List<EleitorCompleto> convidados = new List<EleitorCompleto>();
            foreach (string dadosConvidado in convidadosExternos)
                convidados.Add(new EleitorCompleto() { DsNome = dadosConvidado.Split(',')[1], DsEmail = dadosConvidado.Split(',')[0] });
            foreach (int idEleitor in eleitoresConvidados)
            {
                BLL.Eleitor.BLLEleitor bllEleitor = CriarObjetoNoMesmoContexto<BLL.Eleitor.BLLEleitor>();
                Eleitor_Tb eleitor = bllEleitor.GetById(idEleitor);
                convidados.Add(new EleitorCompleto() { DsNome = eleitor.DsNome, DsEmail = eleitor.DsEmail });
            }

            List<AtividadeConviteExterno_Tb> convidadosAtividade = new List<AtividadeConviteExterno_Tb>();
            foreach (EleitorCompleto eleitor in convidados)
            {
                AtividadeConviteExterno_Tb atividade = new AtividadeConviteExterno_Tb()
                {
                    DsEmail = eleitor.DsEmail,
                    DsNome = eleitor.DsNome,
                    DtConvite = DateTime.Now,
                    FlConviteAceito = null,
                    IdUsuario = idUsuarioSolicitante
                };

                Solicitacao.AtividadeConviteExterno_Tb.Add(atividade);
                convidadosAtividade.Add(atividade);
            }

            Solicitacao.IdTipoSolicitacao = idTipoSolicitacao;
            Solicitacao.DsLogradouro = dsLogradouro;
            Solicitacao.NrLogradouro = vrNumeroLogradouro;
            Solicitacao.IdUsuarioSolicitante = idUsuarioSolicitante;
            Solicitacao.IdStatusSolicitacao = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta;
            Solicitacao.DsTituloSolicitacao = dsTituloSolicitacao;
            Solicitacao.DsSolicitacao = dsDescricaoSolicitacao;
            Solicitacao.DsLogradouro = dsLogradouro;
            Solicitacao.FlSolicitacaoAprovada = true; //ToDo: Alterar quando a aprovação estiver feita.
            Solicitacao.DtCadastro = DateTime.Now;
            Solicitacao.VrLatitude = vrLatitude;
            Solicitacao.VrLongitude = vrLongitude;
            Solicitacao.QtApoioPositivo = 0;
            Solicitacao.QtApoioNegativo = 0;
            Solicitacao.DtUltimaInteracao = Solicitacao.DtCadastro;
            Solicitacao.DsHashRespostaPrefeitura = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");
            Solicitacao.DsHashAvaliacaoUsuario = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");
            Solicitacao.IdCidade = (idCidade != null ? idCidade : solicitanteTb.Cidade_Tb3.IdCidade);
            Solicitacao.IdBairro = (idBairro != null ? idBairro : (solicitanteTb.Bairro_Tb3 != null ? solicitanteTb.Bairro_Tb3.IdBairro : (int?)null));
            Solicitacao.FlEnviadoPrefeitura = 0;
            Solicitacao.IdUsuarioPolitico = idPolitico;
            Solicitacao.FlApoioPolitico = null;
            Solicitacao.DsHashPolitico = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");
            Solicitacao.CdUF = solicitanteTb.Cidade_Tb3.CdUF;
            Turba.DAO.SolicitacaoInteracao_Tb Interacao = new Turba.DAO.SolicitacaoInteracao_Tb();
            Solicitacao.FlTipoSolicitacao = 2; // Define como atividade

            //Referente apenas a atividade
            Solicitacao.DataInicio = dataInicio;
            Solicitacao.DataTermino = dataTermino;

            //Víncula as atividades
            IList<UsuarioAtividade_Tb> atividades = new List<UsuarioAtividade_Tb>();
            List<string> erros = new List<string>();
            foreach (int idUsuarioAssessor in idsAssessores)
            {
                Turba.DAO.UsuarioAtividade_Tb atividade = new UsuarioAtividade_Tb();
                Turba.DAO.Usuario_Tb usuarioAtividade = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(idUsuarioAssessor);

                if (JaPossuiAtividadeHorario(dataInicio, dataTermino, idUsuarioAssessor))
                {
                    Turba.DAO.Solicitacao_Tb atividadeEncontrada = GetEventoAssessorData(dataInicio, dataTermino, idUsuarioAssessor);
                    erros.Add(string.Format("{0} - {1} de {2:dd/MM/yyyy 'às' HH:mm} até {3:dd/MM/yyyy 'às' HH:mm}.", usuarioAtividade.DsNome, atividadeEncontrada.DsTituloSolicitacao, atividadeEncontrada.DataInicio, atividadeEncontrada.DataTermino));
                }

                atividade.DtCriacao = DateTime.Now;
                atividade.FlStatusAtividade = 1; // 1 = Convidado, 2 = Aceito, 3 = Recusado
                atividade.IdUsuario = idUsuarioAssessor;
                atividade.IdUsuarioPoliticoCriacao = idPolitico;
                atividade.DsHashAtualizacao = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");
                Solicitacao.UsuarioAtividade_Tb.Add(atividade);
                atividades.Add(atividade);
            }

            if (erros.Count > 0)
                return ("Conflito de horários:\n" + string.Join("\n", erros.ToArray())).Trim();

            Interacao.DtCadastro = Solicitacao.DtCadastro;
            Interacao.IdSolicitacao = Solicitacao.IdSolicitacao;
            Interacao.IdStatusSolicitacaoAtual = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta;
            Interacao.IdUsuarioInteracao = idUsuarioSolicitante;
            Solicitacao.IdStatusSolicitacao = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta;
            Interacao.Solicitacao_Tb = Solicitacao;
            Interacao.DsInteracao = Solicitacao.DsSolicitacao;
            Solicitacao.SolicitacaoInteracao_Tb.Add(Interacao);

            IList<Turba.DAO.SolicitacaoAnexo_Tb> listaNovosAnexos = AdicionarAnexosSolicitacao(Interacao, arrayAnexos);

            #region REALIZA O LOG DE IP DE QUEM CADASTROU
            Turba.DAO.SolicitacaoLogIp_Tb logIp = new Turba.DAO.SolicitacaoLogIp_Tb();
            logIp.DsIp = enderecoIp;
            logIp.IdStatusLog = (int)Turba.BLL.Solicitacao.BLLSolicitacaoInteracao.StatusLogSolicitacao.Criada;
            logIp.IdUsuario = idUsuarioSolicitante;
            Solicitacao.SolicitacaoLogIp_Tb.Add(logIp);
            #endregion

            try
            {

                Solicitacao.FlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Atividade;
                Gravar(Solicitacao);
                MoverNovosAnexos(listaNovosAnexos);
                foreach (UsuarioAtividade_Tb atividade in atividades)
                {
                    EnviarEmailConvite(atividade);
                }
                Gravar(Solicitacao);
                EnviarEmailsConviteAtividade(Solicitacao.AtividadeConviteExterno_Tb.ToList());
            }
            catch (Exception ex)
            {
                return ex.InnerException.Message;
            }

            try
            {

                //EnviarEmail(Solicitacao, 1);
                /*if (Solicitacao.IdUsuarioPolitico != null)
                    EnviarEmailApoioPolitico(Solicitacao);*/
                // EnviarEmailPrefeitura(Solicitacao);

            }
            catch (Exception ex)
            {
                Utilitarios.LogException.GravaLogException(ex);
            }

            return "";
        }

        public string Inserir(int idUsuarioSolicitante, int idSegmento, int idTipoSolicitacao, int? idGrupo, int? idPolitico, int? idBairro, int? idCidade, string dsLogradouro, string vrNumeroLogradouro, string dsTituloSolicitacao, string dsDescricaoSolicitacao, string vrLatitude, string vrLongitude, Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.Solicitacao_Anexo[] arrayAnexos, string enderecoIp, Turba.DAO.EleitorCompleto dadosUsuario, string mensagemFacebook, string dtNascimentoEleitor)
        {
            if (idSegmento <= 0)
                return "Por favor, selecione um segmento";
            if (idTipoSolicitacao <= 0)
                return "Por favor, selecione um tipo de solicitação";
            if (string.IsNullOrEmpty(dsTituloSolicitacao))
                return "Por favor, preencha o campo título da solicitação";
            if (string.IsNullOrEmpty(dsDescricaoSolicitacao))
                return "Por favor, preencha o campo descrição da solicitação";
            if (dsTituloSolicitacao.Length > 100)
                return "Título da solicitação muito grande, diminua um pouco.";
            Turba.DAO.Solicitacao_Tb Solicitacao = new Turba.DAO.Solicitacao_Tb();

            Turba.DAO.Usuario_Tb solicitanteTb = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(idUsuarioSolicitante);

            Solicitacao.IdTipoSolicitacao = idTipoSolicitacao;
            Solicitacao.DsLogradouro = dsLogradouro;
            Solicitacao.NrLogradouro = vrNumeroLogradouro;
            Solicitacao.IdUsuarioSolicitante = idUsuarioSolicitante;
            Solicitacao.IdStatusSolicitacao = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta;
            Solicitacao.DsTituloSolicitacao = dsTituloSolicitacao;
            Solicitacao.DsSolicitacao = dsDescricaoSolicitacao;
            Solicitacao.DsLogradouro = dsLogradouro;
            Solicitacao.FlSolicitacaoAprovada = true; //ToDo: Alterar quando a aprovação estiver feita.
            Solicitacao.DtCadastro = DateTime.Now;
            Solicitacao.VrLatitude = vrLatitude;
            Solicitacao.VrLongitude = vrLongitude;
            Solicitacao.QtApoioPositivo = 0;
            Solicitacao.QtApoioNegativo = 0;
            Solicitacao.DtUltimaInteracao = Solicitacao.DtCadastro;
            Solicitacao.DsHashRespostaPrefeitura = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");
            Solicitacao.DsHashAvaliacaoUsuario = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");
            Solicitacao.IdCidade = (idCidade != null ? idCidade : solicitanteTb.Cidade_Tb3.IdCidade);
            Solicitacao.IdBairro = (idBairro != null ? idBairro : (solicitanteTb.Bairro_Tb3 != null ? solicitanteTb.Bairro_Tb3.IdBairro : (int?)null));
            Solicitacao.FlEnviadoPrefeitura = 0;
            Solicitacao.IdUsuarioPolitico = idPolitico;
            Solicitacao.FlApoioPolitico = null;
            Solicitacao.DsHashPolitico = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");
            Solicitacao.CdUF = solicitanteTb.Cidade_Tb3.CdUF;
            Turba.DAO.SolicitacaoInteracao_Tb Interacao = new Turba.DAO.SolicitacaoInteracao_Tb();

            //Dados do Usuário
            if (dadosUsuario != null)
            {
                BLL.Eleitor.BLLEleitor bllEleitor = CriarObjetoNoMesmoContexto<BLL.Eleitor.BLLEleitor>();

                Eleitor_Tb dadosUsuarioTb = null;
                if (dadosUsuario.IdEleitor == null)
                {
                    dadosUsuarioTb = new Eleitor_Tb();
                }
                else
                {
                    dadosUsuarioTb = bllEleitor.GetById(dadosUsuario.IdEleitor.Value);
                }
                dadosUsuarioTb.CdSexo = dadosUsuario.CdSexo;
                dadosUsuarioTb.DsCep = dadosUsuario.DsCep;
                dadosUsuarioTb.DsReferencia = dadosUsuario.DsReferencia;
                dadosUsuarioTb.DsEmail = dadosUsuario.DsEmail;
                dadosUsuarioTb.DsEndereco = dadosUsuario.DsEndereco;
                dadosUsuarioTb.DsNome = dadosUsuario.DsNome;
                dadosUsuarioTb.DsNumero = dadosUsuario.DsNumero;
                dadosUsuarioTb.DsTelefone = dadosUsuario.DsTelefone;
                dadosUsuarioTb.IdGruposEleitor = idGrupo.Value;
                DateTime dtNasc;
                if (DateTime.TryParse(dtNascimentoEleitor, out dtNasc))
                    dadosUsuarioTb.DtNascimento = dtNasc;
                dadosUsuarioTb.IdBairro = dadosUsuario.IdBairro;
                dadosUsuarioTb.IdCidade = dadosUsuario.IdCidade;

                try
                {
                    bllEleitor.Gravar(dadosUsuarioTb);
                    Solicitacao.IdEleitor = dadosUsuarioTb.IdEleitor;
                    Gravar(Solicitacao);
                    EnviarEmailEleitor(Solicitacao);
                }
                catch (Exception ex)
                {
                    Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                    throw ex;
                }
            }

            Interacao.DtCadastro = Solicitacao.DtCadastro;
            Interacao.IdSolicitacao = Solicitacao.IdSolicitacao;
            Interacao.IdStatusSolicitacaoAtual = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta;
            Interacao.IdUsuarioInteracao = idUsuarioSolicitante;
            Solicitacao.IdStatusSolicitacao = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta;
            Interacao.Solicitacao_Tb = Solicitacao;
            Interacao.DsInteracao = Solicitacao.DsSolicitacao;
            Solicitacao.SolicitacaoInteracao_Tb.Add(Interacao);

            IList<Turba.DAO.SolicitacaoAnexo_Tb> listaNovosAnexos = AdicionarAnexosSolicitacao(Interacao, arrayAnexos);

            #region REALIZA O LOG DE IP DE QUEM CADASTROU
            Turba.DAO.SolicitacaoLogIp_Tb logIp = new Turba.DAO.SolicitacaoLogIp_Tb();
            logIp.DsIp = enderecoIp;
            logIp.IdStatusLog = (int)Turba.BLL.Solicitacao.BLLSolicitacaoInteracao.StatusLogSolicitacao.Criada;
            logIp.IdUsuario = idUsuarioSolicitante;
            Solicitacao.SolicitacaoLogIp_Tb.Add(logIp);
            #endregion

            try
            {

                Solicitacao.FlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
                Gravar(Solicitacao);
                MoverNovosAnexos(listaNovosAnexos);
                if (!string.IsNullOrWhiteSpace(mensagemFacebook))
                {
                    try
                    {
                        string link = Turba.BLL.Constantes.AppSettings.URLAcessoSite + Solicitacao.DsUrlAmigavel;
                        //string idUsuario = Turba.BLL.Constantes.AppSettings.BotFacebookPage;
                        new Turba.BLL.Cadastro.BLLFacebookPost()
                        .Criar(Solicitacao, mensagemFacebook, idUsuarioSolicitante);
                    }
                    catch (Exception ex)
                    {
                        Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                        if (ex.InnerException != null)
                            Turba.BLL.Utilitarios.LogException.GravaLogException(ex.InnerException);
                        return ex.InnerException.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                return ex.Message;
            }

            try
            {
                EnviarEmail(Solicitacao, 1);
                if (Turba.BLL.Constantes.AppSettings.EnvioAltomaticoEmailPrefeitura )
                   EnviarEmailPrefeitura(Solicitacao);

                //if (Solicitacao.IdUsuarioPolitico != null)
                //    EnviarEmailApoioPolitico(Solicitacao);
            }
            catch (Exception ex)
            {
                Utilitarios.LogException.GravaLogException(ex);
            }

            return "";
        }

        private void EnviarEmailEleitor(Solicitacao_Tb pEntity)
        {
            if (pEntity != null && pEntity.Eleitor_Tb != null)
            {
                Utilitarios.Email email = new Utilitarios.Email();
                email.Subject = "Abertura de Solicitação | ID #" + pEntity.IdSolicitacao.ToString();
                email.Body = Turba.BLL.Utilitarios.Email.TransformarStyleParaInline(
                        Turba.BLL.Utilitarios.Utilitario.MakeGetRequest(
                            Turba.BLL.Constantes.AppSettings.URLAcessoSite + string.Format("template/EmailAberturaSolicitacaoEleitor.aspx?eid={0}&sid={1}", pEntity.Eleitor_Tb.IdEleitor, pEntity.IdSolicitacao)));
                email.To = new List<string>() { pEntity.Eleitor_Tb.DsEmail };
                email.EnviaEmail();
            }
        }

        public String Inserir(int IdCidade, int? IdBairro, String CdUf, int IdTipoSolicitacao, int IdUsuarioSolicitante, String DsTituloSolicitacao, String DsSolicitacao, String CdCep, String DsLogradouro, string NrLogradouro, String DsComplemento, String VrLatitude, String VrLongitude, Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.Solicitacao_Anexo[] anexos, string enderecoIp)
        {
            if (IdTipoSolicitacao <= 0)
            {
                return "Por favor, selecione o tipo.";
            }
            if (String.IsNullOrEmpty(DsTituloSolicitacao))
            {
                return "Por favor, informe o titulo.";
            }
            if (String.IsNullOrEmpty(DsSolicitacao))
            {
                return "Por favor, informe a descrição";
            }

            if (String.IsNullOrEmpty(CdUf))
            {
                return "Por favor, selecione o estado.";
            }

            if (IdCidade <= 0)
            {
                return "Por favor, informe o estado.";
            }

            /*if (IdBairro <= 0)
            {
                return "Por favor, informe o Bairro.";
            }*/

            Solicitacao_Tb Solicitacao = new Solicitacao_Tb();

            Solicitacao.IdCidade = IdCidade;
            Solicitacao.IdBairro = IdBairro;
            Solicitacao.CdUF = CdUf;
            Solicitacao.IdTipoSolicitacao = IdTipoSolicitacao;
            Solicitacao.IdUsuarioSolicitante = IdUsuarioSolicitante;
            Solicitacao.IdStatusSolicitacao = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta;
            Solicitacao.DsTituloSolicitacao = DsTituloSolicitacao;
            Solicitacao.DsSolicitacao = DsSolicitacao;
            Solicitacao.CdCep = CdCep;
            Solicitacao.DsLogradouro = DsLogradouro;
            Solicitacao.FlSolicitacaoAprovada = true; //ToDo: Alterar quando a aprovação estiver feita.
            Solicitacao.NrLogradouro = NrLogradouro;
            Solicitacao.DsComplemento = DsComplemento;
            Solicitacao.DtCadastro = DateTime.Now;
            Solicitacao.VrLatitude = VrLatitude;
            Solicitacao.VrLongitude = VrLongitude;
            Solicitacao.QtApoioPositivo = 0;
            Solicitacao.QtApoioNegativo = 0;
            Solicitacao.DtUltimaInteracao = Solicitacao.DtCadastro;
            Solicitacao.DsHashRespostaPrefeitura = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");
            Solicitacao.DsHashAvaliacaoUsuario = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");

            Turba.DAO.SolicitacaoInteracao_Tb Interacao = new Turba.DAO.SolicitacaoInteracao_Tb();


            Interacao.DtCadastro = Solicitacao.DtCadastro;
            Interacao.IdSolicitacao = Solicitacao.IdSolicitacao;
            Interacao.IdStatusSolicitacaoAtual = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta;
            Interacao.IdUsuarioInteracao = IdUsuarioSolicitante;
            Solicitacao.IdStatusSolicitacao = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta;
            Interacao.Solicitacao_Tb = Solicitacao;
            Solicitacao.SolicitacaoInteracao_Tb.Add(Interacao);

            IList<Turba.DAO.SolicitacaoAnexo_Tb> listaNovosAnexos = AdicionarAnexosSolicitacao(Interacao, anexos);

            #region REALIZA O LOG DE IP DE QUEM CADASTROU
            Turba.DAO.SolicitacaoLogIp_Tb logIp = new Turba.DAO.SolicitacaoLogIp_Tb();
            logIp.DsIp = enderecoIp;
            logIp.IdStatusLog = (int)Turba.BLL.Solicitacao.BLLSolicitacaoInteracao.StatusLogSolicitacao.Criada;
            logIp.IdUsuario = IdUsuarioSolicitante;
            Solicitacao.SolicitacaoLogIp_Tb.Add(logIp);
            #endregion

            try
            {

                Solicitacao.FlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
                Gravar(Solicitacao);
                MoverNovosAnexos(listaNovosAnexos);
            }
            catch (Exception ex)
            {
                return ex.InnerException.Message;
            }

            try
            {

                EnviarEmail(Solicitacao, 1);
                EnviarEmailPrefeitura(Solicitacao);

            }
            catch (Exception ex)
            {
                Utilitarios.LogException.GravaLogException(ex);
            }

            return "";
        }

        public override void Gravar(Solicitacao_Tb pEntity)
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

        private IList<Turba.DAO.SolicitacaoAnexo_Tb> AdicionarAnexosSolicitacao(SolicitacaoInteracao_Tb solicitacaoInteracaoTb, BLLSolicitacaoAnexo.Solicitacao_Anexo[] anexos)
        {
            IList<Turba.DAO.SolicitacaoAnexo_Tb> listaNovosAnexos = new List<Turba.DAO.SolicitacaoAnexo_Tb>();

            for (int i = 0; i < anexos.Length; i++)
            {
                System.IO.FileInfo fileInfo = new FileInfo(anexos[i].NomeNovo);
                string tempArquivo = HttpContext.Current.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioUploadTemporario + fileInfo.Name);

                if (File.Exists(tempArquivo))
                {
                    Turba.DAO.SolicitacaoAnexo_Tb anexoTb = new SolicitacaoAnexo_Tb();

                    anexoTb.DsPath = fileInfo.Name;
                    anexoTb.DsTitulo = anexos[i].Name;
                    anexoTb.DsExtensaoArquivo = fileInfo.Extension;
                    anexoTb.VrTamanhoArquivo = anexos[i].fsize;
                    anexoTb.FlTipoAnexo = anexos[i].tipo[0].ToString();
                    anexoTb.SolicitacaoInteracao_Tb = solicitacaoInteracaoTb;
                    solicitacaoInteracaoTb.SolicitacaoAnexo_Tb.Add(anexoTb);
                    listaNovosAnexos.Add(anexoTb);
                }
            }

            return listaNovosAnexos;
        }

        public void EnviarEmailAvisoAtualizacao(IList<Usuario_Tb> usuarios, Solicitacao_Tb solicitacao)
        {
            foreach (Usuario_Tb usuarioTb in usuarios)
            {
                Utilitarios.Email email = new Utilitarios.Email();
                email.Body = Turba.BLL.Utilitarios.Email.TransformarStyleParaInline(
                        Turba.BLL.Utilitarios.Utilitario.MakeGetRequest(
                            Turba.BLL.Constantes.AppSettings.URLAcessoSite + string.Format("template/EmailAtualizacaoInteracao.aspx?uid={0}&sid={1}", usuarioTb.IdUsuario, solicitacao.IdSolicitacao)));
                email.To = new List<string>() { usuarioTb.DsEmail };
                email.Subject = string.Format("Atualização Solicitação {0} | #{1}", solicitacao.DsTituloSolicitacao, solicitacao.IdSolicitacao);
                email.EnviaEmailAssyncrono();
            }
        }

        public string CadastrarInteracao(int idSolicitacao, string resposta, int idUsuarioInteracao, int novoStatus, Turba.BLL.Solicitacao.BLLSolicitacaoAnexo.Solicitacao_Anexo[] anexos)
        {
            Turba.DAO.Solicitacao_Tb Solicitacao = GetById(idSolicitacao);
            if (Solicitacao == null)
                return "Solicitação informadao não foi localizada.";

            //Recupera o ID de todos os usuários que já interagiram 
            IList<Usuario_Tb> usuariosInteracao = this.Context
                    .SolicitacaoInteracao_Tb
                    .Where(p => p.IdSolicitacao == idSolicitacao && p.IdUsuarioInteracao != idUsuarioInteracao)
                    .GroupBy(p => p.Usuario_Tb)
                    .Select(p => p.Key)
                    .ToList();

            EnviarEmailAvisoAtualizacao(usuariosInteracao, Solicitacao);

            SolicitacaoInteracao_Tb Interacao = new SolicitacaoInteracao_Tb();
            Interacao.DsInteracao = resposta;
            Interacao.DtCadastro = DateTime.Now;
            Interacao.IdUsuarioInteracao = idUsuarioInteracao;
            Interacao.IdStatusSolicitacaoAtual = novoStatus;

            Solicitacao.SolicitacaoInteracao_Tb.Add(Interacao);
            IList<Turba.DAO.SolicitacaoAnexo_Tb> listaNovosAnexos = AdicionarAnexosSolicitacao(Interacao, anexos);
            try
            {
                Solicitacao.FlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
                Gravar(Solicitacao);
                MoverNovosAnexos(listaNovosAnexos);
                return "";
            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                return ex.InnerException.Message;
            }
        }

        private void MoverNovosAnexos(IList<SolicitacaoAnexo_Tb> listaNovosAnexos)
        {
            SolicitacaoAnexo_Tb primeiraImagem = null;
            if (listaNovosAnexos.Count > 0 && listaNovosAnexos[0].SolicitacaoInteracao_Tb.Solicitacao_Tb.SolicitacaoInteracao_Tb.Count > 0)
                primeiraImagem = listaNovosAnexos[0].SolicitacaoInteracao_Tb.Solicitacao_Tb.SolicitacaoInteracao_Tb.First().SolicitacaoAnexo_Tb.Where(p => p.FlTipoAnexo == "I").FirstOrDefault();

            for (int i = 0; i < listaNovosAnexos.Count; i++)
            {
                string nomeTempArquivo = HttpContext.Current.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioUploadTemporario + listaNovosAnexos[i].DsPath);

                if (File.Exists(nomeTempArquivo))
                {
                    string diretorioNovoArquivo = "";
                    switch (listaNovosAnexos[i].FlTipoAnexo)
                    {
                        case "I":
                            diretorioNovoArquivo = Turba.BLL.Constantes.AppSettings.DiretorioImagensSolicitacao;
                            break;
                        case "D":
                            diretorioNovoArquivo = Turba.BLL.Constantes.AppSettings.DiretorioDocumentosSolicitacao;
                            break;
                        case "V":
                            diretorioNovoArquivo = Turba.BLL.Constantes.AppSettings.DiretorioVideosSolicitacao;
                            break;
                        default:
                            throw new Exception("Tipo de arquivo não implementado.");
                    }

                    diretorioNovoArquivo = HttpContext.Current.Server.MapPath(string.Format(diretorioNovoArquivo, listaNovosAnexos[i].SolicitacaoInteracao_Tb.IdSolicitacao));
                    System.IO.DirectoryInfo dirInfo = new DirectoryInfo(diretorioNovoArquivo);
                    if (!dirInfo.Parent.Exists)
                        dirInfo.Parent.Create();
                    if (!dirInfo.Exists)
                        dirInfo.Create();

                    File.Move(nomeTempArquivo, diretorioNovoArquivo + listaNovosAnexos[i].DsPath);

                    if (listaNovosAnexos[i].FlTipoAnexo == "I")
                    {
                        //Redimensiona a imagem respeitando um tamanho máximo
                        Utilitarios.GeraThumb.GerarImagemTamanhoMaximo(diretorioNovoArquivo + listaNovosAnexos[i].DsPath, 800, 600);

                        //thumb utilizado nas páginas de responder solicitação e detalhe da solicitação.
                        string thumb_136x103 = diretorioNovoArquivo + "thumb_136x103_" + listaNovosAnexos[i].DsPath;
                        byte[] byteArray = new Utilitarios.GeraThumb().GerarThumbsDaImagem(Image.FromFile(diretorioNovoArquivo + listaNovosAnexos[i].DsPath), 136, 103);
                        MemoryStream memStream = new MemoryStream();
                        memStream.Write(byteArray, 0, byteArray.Length);
                        Bitmap bitmap = new Bitmap(memStream);
                        bitmap.Save(thumb_136x103, ImageFormat.Jpeg);

                        //thumb utilizado nas Últimas Fotos Publicadas da HOME.
                        string thumb_197x133 = diretorioNovoArquivo + "thumb_197x133_" + listaNovosAnexos[i].DsPath;
                        byteArray = new Utilitarios.GeraThumb().GerarThumbsDaImagem(Image.FromFile(diretorioNovoArquivo + listaNovosAnexos[i].DsPath), 197, 133);
                        memStream = new MemoryStream();
                        memStream.Write(byteArray, 0, byteArray.Length);
                        bitmap = new Bitmap(memStream);
                        bitmap.Save(thumb_197x133, ImageFormat.Jpeg);

                        //thumb utilizado nas Últimas Fotos Publicadas da HOME.
                        string thumb_300x300 = diretorioNovoArquivo + "thumb_300x300_" + listaNovosAnexos[i].DsPath;
                        byteArray = new Utilitarios.GeraThumb().GerarThumbsDaImagem(Image.FromFile(diretorioNovoArquivo + listaNovosAnexos[i].DsPath), 300, 300);
                        memStream = new MemoryStream();
                        memStream.Write(byteArray, 0, byteArray.Length);
                        bitmap = new Bitmap(memStream);
                        bitmap.Save(thumb_300x300, ImageFormat.Jpeg);

                        memStream.Flush();
                        memStream.Close();
                        memStream.Dispose();

                        bitmap.Dispose();
                    }

                    if (listaNovosAnexos[i] == primeiraImagem)
                    {
                        //thumb utilizado nas miniaturas das últimas solicitações da HOME.
                        string thumb_67x50 = diretorioNovoArquivo + "thumb_67x50_" + listaNovosAnexos[i].DsPath;
                        byte[] byteArray = new Utilitarios.GeraThumb().GerarThumbsDaImagem(Image.FromFile(diretorioNovoArquivo + listaNovosAnexos[i].DsPath), 67, 50);
                        MemoryStream memStream = new MemoryStream();
                        memStream.Write(byteArray, 0, byteArray.Length);
                        Bitmap bitmap = new Bitmap(memStream);
                        bitmap.Save(thumb_67x50, ImageFormat.Jpeg);

                        //thumb utilizado no mapa de consulta da HOME.
                        string thumb_95x67 = diretorioNovoArquivo + "thumb_95x67_" + listaNovosAnexos[i].DsPath;
                        byteArray = new Utilitarios.GeraThumb().GerarThumbsDaImagem(Image.FromFile(diretorioNovoArquivo + listaNovosAnexos[i].DsPath), 95, 67);
                        memStream = new MemoryStream();
                        memStream.Write(byteArray, 0, byteArray.Length);
                        bitmap = new Bitmap(memStream);
                        bitmap.Save(thumb_95x67, ImageFormat.Jpeg);
                    }
                }
            }

            UploadVideoYoutube(listaNovosAnexos.Where(p => p.FlTipoAnexo == "V").ToList());
        }

        public IList<Solicitacao_Tb> GetSolicitacoesEnviarPolitico()
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            DateTime dataCorte = DateTime.Now.AddMinutes(30 * -1);
            var query = this.Context.Solicitacao_Tb.AsQueryable();
            query = query.Where(p => p.IdUsuarioPolitico != null && p.FlApoioPolitico == null && p.DtApoioPolitico == null && p.DtCadastro <= dataCorte && p.FlEnviadoPolitico == false && p.FlTipoSolicitacao == idFlTipoSolicitacao);
            return query.ToList();
        }

        public static string NovaTentativaEnviarEmailsPolitico()
        {
            lock (solicitacaoEnviarPoliticos)
            {
                IList<Solicitacao_Tb> listaSolicitacoes = new BLLSolicitacao().GetSolicitacoesEnviarPolitico();
                return EnviarEmailPolitico(listaSolicitacoes.Select(p => p.IdSolicitacao).ToList());
            }
        }

        public static void EnviarEmailPolitico(Solicitacao_Tb solicitacao)
        {
            List<string> bcc;
            string emailsBCC = (string)new System.Configuration.AppSettingsReader().GetValue("CopiaOculta", typeof(string));
            if (emailsBCC.Split('$').Length > 0)
                bcc = emailsBCC.Split('$').ToList();
            else
                bcc = new List<string>() { emailsBCC };

            using (WebClient client = new WebClient())
            {
                client.Encoding = Encoding.UTF8;
                Turba.BLL.Utilitarios.Email email = new Turba.BLL.Utilitarios.Email();
                email.Subject = "[OSUberlandia] - Solicitação de Apoio | ID #" + solicitacao.IdSolicitacao.ToString();
                email.To = new List<string>() { solicitacao.UsuarioPolitico_Tb.Usuario_Tb.DsEmail };
                email.Bcc = bcc;
                email.Body = Turba.BLL.Utilitarios.Email.TransformarStyleParaInline(client.DownloadString(Turba.BLL.Constantes.AppSettings.URLAcessoSite + "Template/EmailSolicitacaoApoioPolitico.aspx?id=" + solicitacao.IdSolicitacao.ToString()));
                email.EnviaEmail();
            }

        }

        public static string EnviarEmailPolitico(IList<int> listaSolicitacoesNovas)
        {
            int solicitacoesProcessadas = 0;
            foreach (int IdSolicitacao in listaSolicitacoesNovas)
            {
                try
                {
                    BLLSolicitacao bllSolicitacao = new BLLSolicitacao();
                    Solicitacao_Tb solicitacao = bllSolicitacao.GetById(IdSolicitacao);
                    EnviarEmailPolitico(solicitacao);
                    solicitacao.FlEnviadoPolitico = true;
                    bllSolicitacao.Gravar(solicitacao);
                    solicitacoesProcessadas++;
                }
                catch (Exception ex)
                {
                    Utilitarios.LogException.GravaLogException(ex);
                }
            }

            return "Solicitacoes processadas: " + solicitacoesProcessadas.ToString();
        }

        public void NovaTentativaUploadVideoYoutube()
        {
            IList<SolicitacaoAnexo_Tb> listaAnexo = this.CriarObjetoNoMesmoContexto<BLLSolicitacaoAnexo>().GetAnexosByNotUploadVideo();
            lock (solicitacaoAnexoEnviarYoutube)
            {
                listaAnexo = listaAnexo.Where(p => !solicitacaoAnexoEnviarYoutube.Contains(p.IdSolicitacaoAnexo)).ToList();
                UploadVideoYoutube(listaAnexo);
            }
        }

        private void UploadVideoYoutube(IList<SolicitacaoAnexo_Tb> listaNovosAnexos)
        {
            if (listaNovosAnexos.Count > 0)
            {
                lock (solicitacaoAnexoEnviarYoutube)
                {
                    solicitacaoAnexoEnviarYoutube.AddRange(listaNovosAnexos.Select(p => p.IdSolicitacaoAnexo).ToList());
                }

                System.Threading.Thread th = new System.Threading.Thread(UploadVideoYoutubeAssyncrono);
                th.Start(listaNovosAnexos);
            }
        }

        private void UploadVideoYoutubeAssyncrono(object param)
        {
            IList<SolicitacaoAnexo_Tb> listaNovosAnexos = (IList<SolicitacaoAnexo_Tb>)param;
            for (int i = 0; i < listaNovosAnexos.Count; i++)
            {
                try
                {
                    System.IO.FileInfo fileInfo = new FileInfo(string.Format(Turba.BLL.Constantes.AppSettings.DiretorioVideosSolicitacao, listaNovosAnexos[i].SolicitacaoInteracao_Tb.IdSolicitacao).Replace("~/", System.Web.HttpRuntime.AppDomainAppPath).Replace("/", "\\") + listaNovosAnexos[i].DsPath);
                    if (fileInfo.Exists)
                    {
                        Solicitacao_Tb solicitacaoTb = listaNovosAnexos[i].SolicitacaoInteracao_Tb.Solicitacao_Tb;

                        string tituloVideo = solicitacaoTb.DsTituloSolicitacao;

                        string descricaoVideo = tituloVideo + "\r\n" + "\r\n" + Constantes.AppSettings.URLAcessoSite + solicitacaoTb.DsUrlAmigavel + "\r\n" + "\r\n" + solicitacaoTb.DsSolicitacao;

                        List<string> keyWords = tituloVideo.Split(' ').Where(p => p.Length > 3).ToList();
                        keyWords.Add(solicitacaoTb.TipoSolicitacao_Tb.Segmento_Tb.DsSegmento);
                        keyWords.Add(solicitacaoTb.TipoSolicitacao_Tb.DsTipoSolicitacao);
                        keyWords.Add(solicitacaoTb.Cidade_Tb.UF_Tb.CdUF);
                        keyWords.Add(solicitacaoTb.Cidade_Tb.UF_Tb.DsUF);
                        keyWords.Add(solicitacaoTb.Cidade_Tb.DsNome);
                        keyWords.Add(solicitacaoTb.Bairro_Tb.DsNome);
                        keyWords.Add(solicitacaoTb.DsLogradouro);
                        keyWords.Add(solicitacaoTb.DsComplemento);

                        Stream streamReader = fileInfo.OpenRead();

                        string chaveYoutube = Utilitarios.Youtube.UploadVideo(tituloVideo, descricaoVideo, keyWords, streamReader, fileInfo.Name);
                        streamReader.Close();

                        BLLSolicitacaoAnexo anexoBLL = new BLLSolicitacaoAnexo();
                        SolicitacaoAnexo_Tb anexoTb = anexoBLL.GetById(listaNovosAnexos[i].IdSolicitacaoAnexo);
                        anexoTb.DsPath = chaveYoutube;
                        anexoTb.DsExtensaoArquivo = null;
                        anexoBLL.Gravar(anexoTb);

                        fileInfo.Delete();
                    }

                }
                catch (Exception ex)
                {
                    Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                }

                lock (solicitacaoAnexoEnviarYoutube)
                {
                    if (solicitacaoAnexoEnviarYoutube.Contains(listaNovosAnexos[i].IdSolicitacaoAnexo))
                        solicitacaoAnexoEnviarYoutube.Remove(listaNovosAnexos[i].IdSolicitacaoAnexo);
                }
            }
        }

        /// <summary>
        /// Método para obter as solicitações já ordenadas pelos parâmetros passados. 
        /// </summary>
        /// <param name="tipoOrdenacao">enumerador com as opções de filtro</param>
        /// <param name="ascendente"> true para retorno ascendente e false para retorno descendente</param>
        /// <param name="registroInicial"> posição do registro inicial</param>
        /// <param name="quatidade">quantidade de registros retornados</param>
        /// <returns></returns>
        public IList<Solicitacao_Tb> GetSolicitacoesOrdenadas(TipoOrdenacaoSolicitacao tipoOrdenacao, bool ascendente, int registroInicial, int quatidade)
        {
            return GetQueryOrdenada(tipoOrdenacao, ascendente).Skip(registroInicial).Take(quatidade).ToList();
        }

        /// <summary>
        /// Método para obter as solicitação já ordenadas pelos parâmetros passados
        /// </summary>
        /// <param name="tipoOrdenacao"></param>
        /// <param name="ascendente"></param>
        /// <param name="registroInicial"></param>
        /// <param name="quatidade"></param>
        /// /// <param name="idCidade"></param>
        /// <returns></returns>
        public IList<Solicitacao_Tb> GetSolicitacoesOrdenadas(TipoOrdenacaoSolicitacao tipoOrdenacao, bool ascendente, int registroInicial, int quatidade, int idCidade)
        {
            return GetQueryOrdenada(tipoOrdenacao, ascendente).Where(p => p.IdCidade == idCidade).Skip(registroInicial).Take(quatidade).ToList();
        }

        public IList<Solicitacao_Tb> GetSolicitacoesOrdenadas(TipoOrdenacaoSolicitacao tipoOrdenacao, bool ascendente, int registroInicial, int quatidade, int idCidade, bool cancelada)
        {
            if (!cancelada)
                return GetQueryOrdenada(tipoOrdenacao, ascendente).Where(p => p.IdCidade == idCidade && p.IdStatusSolicitacao != (int)Turba.BLL.Solicitacao.StatusSolicitacao.Cancelada).Skip(registroInicial).Take(quatidade).ToList();
            return GetQueryOrdenada(tipoOrdenacao, ascendente).Where(p => p.IdCidade == idCidade).Skip(registroInicial).Take(quatidade).ToList();
        }

        /// <summary>
        /// Enumerador para odernação do resultado da query.
        /// </summary>
        public enum TipoOrdenacaoSolicitacao
        {
            Codigo,
            Descricao,
            DataCadastro
        }

        /// <summary>
        /// Método utilizado para setar a ordenação das solicitações.
        /// </summary>
        /// <param name="tipoOrdenacao">enumerador pela qual a query será ordenada</param>
        /// <param name="ascendente">true para ascendente e false para descendente</param>
        /// <returns></returns>
        private IOrderedEnumerable<Solicitacao_Tb> GetQueryOrdenada(TipoOrdenacaoSolicitacao tipoOrdenacao, bool ascendente)
        {
            var query = Context.Solicitacao_Tb.AsQueryable();
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            query = query.Where(p => p.FlTipoSolicitacao == idFlTipoSolicitacao);
            Func<Solicitacao_Tb, object> campoOdernacao = null;
            switch (tipoOrdenacao)
            {
                case TipoOrdenacaoSolicitacao.Codigo:
                    campoOdernacao = p => p.IdSolicitacao;
                    break;
                case TipoOrdenacaoSolicitacao.Descricao:
                    campoOdernacao = p => p.DsTituloSolicitacao;
                    break;
                case TipoOrdenacaoSolicitacao.DataCadastro:
                    campoOdernacao = p => p.DtCadastro;
                    break;
                default:
                    break;
            }

            if (ascendente)
                return query.OrderBy(campoOdernacao);
            else
                return query.OrderByDescending(campoOdernacao);
        }

        public IList<Solicitacao_Tb> GetSolicitacoesMaisApoio(int idCidade)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return Context.Solicitacao_Tb
                .Where(p => p.FlTipoSolicitacao == idFlTipoSolicitacao && p.IdCidade == idCidade && p.IdStatusSolicitacao != (int)Turba.BLL.Solicitacao.StatusSolicitacao.Cancelada)
                .OrderByDescending(p => p.QtLikes)
                .Take(5).ToList();
        }

        public class SolicitacaoPeriodo
        {
            private int quantidadeSolicitacao = 0;
            private DateTime dataCadastro = DateTime.Now;

            public SolicitacaoPeriodo(int quantidadeSolicitacao, DateTime dataCadastro)
            {
                this.quantidadeSolicitacao = quantidadeSolicitacao;
                this.dataCadastro = dataCadastro;
            }

            public int QuantidadeSolicitacao
            {
                get { return quantidadeSolicitacao; }
                set { quantidadeSolicitacao = value; }
            }

            public DateTime DataCadastro
            {
                get { return dataCadastro; }
                set { dataCadastro = value; }
            }
        }

        public IList<SolicitacaoPeriodo> GetSolicitacoesPorPeriodo(int? idCidade, DateTime? dataInicial, DateTime? dataFinal, Solicitacao.StatusSolicitacao? status)
        {
            var query = Context.Solicitacao_Tb.AsQueryable();
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            query = query.Where(p => p.FlTipoSolicitacao == idFlTipoSolicitacao);
            if (idCidade != null)
                query = query.Where(p => p.IdCidade == idCidade.Value);

            if (dataInicial != null)
                query = query.Where(p => p.DtCadastro.Date >= dataInicial.Value.Date);

            if (dataFinal != null)
                query = query.Where(p => p.DtCadastro.Date <= dataFinal.Value.Date);

            if (status != null)
            {
                int statusSolicitacao = Convert.ToInt32(status);
                query = query.Where(p => p.IdStatusSolicitacao == statusSolicitacao);
            }

            var resultado = query.GroupBy(p => p.DtCadastro.Date).Select(p => new { Quantidade = p.Count(), DataCadastro = p.Key }).ToList();

            IList<SolicitacaoPeriodo> lista = new List<SolicitacaoPeriodo>();

            foreach (var result in resultado)
            {
                lista.Add(new SolicitacaoPeriodo(result.Quantidade, result.DataCadastro));
            }

            return lista;

        }

        public IList<Solicitacao_Tb> GetSolicitacoesMaisApoio()
        {
            //select sa.IdSolicitacao, COUNT(FlApoio) from SolicitacaoApoio_Tb sa inner join Solicitacao_Tb s on sa.idSolicitacao = s.idSolicitacao
            //group by  sa.IdSolicitacao order by COUNT(FlApoio) desc;
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return Context.Solicitacao_Tb.Join(Context.SolicitacaoApoio_Tb, p => p.IdSolicitacao, p => p.IdSolicitacao, (tb1, tb2) => new { solicitacao = tb1, solicitacaoApoio = tb2 })
                .Where(p => p.solicitacao.FlTipoSolicitacao == idFlTipoSolicitacao)
                .GroupBy(p => p.solicitacao)
                .OrderByDescending(grupo => grupo.Count()).Select(p => p.Key).Take(3).ToList();
        }

        public IList<Usuario_Tb> GetPrincipaisSolicitantes()
        {
            return Context.Solicitacao_Tb.Join(Context.Usuario_Tb, p => p.IdUsuarioSolicitante, p => p.IdUsuario, (tb1, tb2) => new { solicitacao = tb1, usuario = tb2 })
                .GroupBy(p => p.usuario)
                .OrderByDescending(grupo => grupo.Count()).Select(p => p.Key).Take(3).ToList();
        }

        public IList<UsuarioRankingHome> GetPrincipaisSolicitantes(int idCidade)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return Context.Solicitacao_Tb
                .Join(Context.Usuario_Tb, p => p.IdUsuarioSolicitante, p => p.IdUsuario, (tb1, tb2) => new { solicitacao = tb1, usuario = tb2 })
                .Where(p => p.solicitacao.IdCidade == idCidade && p.solicitacao.IdStatusSolicitacao != (int)Turba.BLL.Solicitacao.StatusSolicitacao.Cancelada)
                .Where(p => p.solicitacao.FlTipoSolicitacao == idFlTipoSolicitacao)
                .GroupBy(p => p.usuario)
                .OrderByDescending(grupo => grupo.Count())
                .Select(p => new Turba.DAO.UsuarioRankingHome()
                {
                    DsNome = p.Key.DsNome,
                    QtdSolicitacoes = p.Count(),
                    DsBairro = p.Key.Bairro_Tb3.DsNome,
                    DsCidade = p.Key.Cidade_Tb3.DsNome,
                    DsPathImagem = p.Key.DsPathImagem,
                    IdUsuario = p.Key.IdUsuario,
                    FlTipoLogin = (int)p.Key.FlTipoLogin,
                    DsUrlAmigavel = p.Key.DsUrlAmigavel
                })
                .Take(5)
                .ToList();
        }

        public IList<RankingSolicitacaoTipo> GetSolicitacoesPorTipo(int idCidade)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return this.Context.TipoSolicitacao_Tb
                .Join(this.Context.Solicitacao_Tb, p => p.IdTipoSolicitacao, p => p.IdTipoSolicitacao, (TipoSolicitacao_Tb, Solicitacao_Tb) => new { TipoSolicitacao_Tb, Solicitacao_Tb })
                .Where(p => p.Solicitacao_Tb.IdStatusSolicitacao != (int)Turba.BLL.Solicitacao.StatusSolicitacao.Cancelada)
                .Where(p => p.Solicitacao_Tb.IdCidade == idCidade)
                .Where(p => p.Solicitacao_Tb.FlTipoSolicitacao == idFlTipoSolicitacao)
                .GroupBy(p => new { p.TipoSolicitacao_Tb.IdTipoSolicitacao, p.TipoSolicitacao_Tb.IdSegmento, p.TipoSolicitacao_Tb.DsTipoSolicitacao })
                .Select(p => new RankingSolicitacaoTipo() { IdTipoSolicitacao = p.Key.IdTipoSolicitacao, IdSegmento = p.Key.IdSegmento.Value, DsTipoSolicitacao = p.Key.DsTipoSolicitacao, Valor = p.Count() })
                .Where(p => p.Valor != null)
                .OrderByDescending(p => p.Valor)
                .Take(10)
                .ToList();
        }

        /// <summary>
        /// Método que carrega os bairros mais atendidos por cidade.
        /// </summary>
        /// <param name="idCidade"></param>
        /// <returns></returns>
        public IList<RankingSolicitacaoBairro> GetBairrosMaisSolicitacoes(int idCidade)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return this.Context.Bairro_Tb
                .Join(this.Context.Solicitacao_Tb, p => p.IdBairro, p => p.IdBairro, (Bairro_Tb, Solicitacao_Tb) => new { Bairro_Tb, Solicitacao_Tb })
                .Where(p => p.Solicitacao_Tb.IdStatusSolicitacao != (int)StatusSolicitacao.Cancelada && p.Solicitacao_Tb.IdCidade == idCidade)
                .Where(p => p.Solicitacao_Tb.FlTipoSolicitacao == idFlTipoSolicitacao)
                .GroupBy(p => p.Bairro_Tb)
                .Select(p => new RankingSolicitacaoBairro() { IdBairro = p.Key.IdBairro, DsNome = p.Key.DsNome, Diferenca = p.Count() })
                .OrderByDescending(p => p.Diferenca)
                .Take(10)
                .ToList();
        }

        /// <summary>
        /// M'etodo que carrega os bairros que mais solicitacoes por cidade.
        /// </summary>
        /// <param name="idCidade"></param>
        /// <returns></returns>
        public IList<RankingSolicitacaoTipo> GetSolicitacoesPorTipoMelhorAvaliadas(int idCidade)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return this.Context.TipoSolicitacao_Tb
                .Join(this.Context.Solicitacao_Tb, p => p.IdTipoSolicitacao, p => p.IdTipoSolicitacao, (TipoSolicitacao_Tb, Solicitacao_Tb) => new { TipoSolicitacao_Tb, Solicitacao_Tb })
                .Where(p => p.Solicitacao_Tb.IdStatusSolicitacao != (int)Turba.BLL.Solicitacao.StatusSolicitacao.Cancelada)
                .Where(p => p.Solicitacao_Tb.IdCidade == idCidade)
                .Where(p => p.Solicitacao_Tb.FlTipoSolicitacao == idFlTipoSolicitacao)
                .GroupBy(p => new { p.TipoSolicitacao_Tb.IdTipoSolicitacao, p.TipoSolicitacao_Tb.IdSegmento, p.TipoSolicitacao_Tb.DsTipoSolicitacao })
                .Select(p => new RankingSolicitacaoTipo() { IdTipoSolicitacao = p.Key.IdTipoSolicitacao, IdSegmento = p.Key.IdSegmento.Value, DsTipoSolicitacao = p.Key.DsTipoSolicitacao, Valor = p.Average(pInterno => (decimal?)pInterno.Solicitacao_Tb.VrNota) })
                .Where(p => p.Valor != null)
                .OrderByDescending(p => p.Valor)
                .Take(10)
                .ToList();
        }

        public IList<ChartData> GetMelhoresAssessores()
        {
            IList<ChartData> rank = new List<ChartData>();
            rank = this.Context.Solicitacao_Tb
                .Join(this.Context.Usuario_Tb, p => p.IdUsuarioSolicitante, p => p.IdUsuario, (tb1, tb2) => new { Solicitacao_Tb = tb1, Usuario_Tb = tb2 })
                .GroupBy(p => p.Usuario_Tb)
                .OrderByDescending(p => p.Count())
                .Select(p => new ChartData()
                {
                    Descricao = p.Key.DsNome,
                    Valor = p.Count()
                })
                .ToList();
            return rank;
        }

        /// <summary>
        /// Método que retorna a pontuação das cidades
        /// </summary>
        /// <param name="idCidade"></param>
        /// <returns></returns>
        public IList<RankingCidades> GetMelhoresCidadesPorEstado(string cdUF, int? idCidade, int registroInicial, int quantidadeRegistro)
        {
            IDbConnection conn = (this.Context.Connection as EntityConnection).StoreConnection;
            conn.Open();
            string query = @"WITH TotaisSolicitacao
                            as
                            (
                            select
	                            count(*) as QtdTotalSolicitacoes,
	                            isnull(SUM(case when IdStatusSolicitacao <> 4 then 1 else 0 end), 0) as QtdTotalSolicitacoesRespondidas,
	                            isnull(AVG(CONVERT(decimal(12,6), VrNota)), 0) as MediaNotas,
	                            convert(decimal(12,6), case when count(*) = 0 then 0 else convert(decimal(12,6), isnull(SUM(case when IdStatusSolicitacao <> 4 then 1 else 0 end), 0))/convert(decimal(12,6), count(*)) end) as PercTotalSolicitacoesRespondidas
                            from Solicitacao_Tb
                            where
	                            IdStatusSolicitacao <> 5 AND FlTipoSolicitacao = 1
                            ),
                            TotaisCidade
                            as
                            (
                            select
	                            c.IdCidade,
	                            c.DsNome as DsNomeCidade,
	                            c.CdUF,
	                            count(*) as QtdSolicitacoesCidade,
	                            isnull(SUM(case when IdStatusSolicitacao <> 4 then 1 else 0 end), 0) as QtdSolicitacoesRespondidasCidade,
	                            isnull(AVG(CONVERT(decimal(12,6), VrNota)), 0) as MediaNotasCidade,
	                            convert(decimal(12,6), case when count(*) = 0 then 0 else convert(decimal(12,6), isnull(SUM(case when IdStatusSolicitacao <> 4 then 1 else 0 end), 0))/convert(decimal(12,6), count(*)) end) as PercSolicitacoesRespondidasCidade
                            from
	                            Cidade_Tb c
	                            inner join Solicitacao_Tb s on c.IdCidade = s.IdCidade
                            where
	                            IdStatusSolicitacao <> 5
                            group by
	                            c.IdCidade, c.DsNome, c.CdUF
                            having count(*) > 0
                            ),
                            SumarizadoParcial
                            as
                            (
                            select
	                            IdCidade,
	                            DsNomeCidade,
	                            CdUF,
	                            QtdSolicitacoesCidade,
	                            QtdSolicitacoesRespondidasCidade,
	                            MediaNotasCidade,
	                            PercSolicitacoesRespondidasCidade,
	                            QtdTotalSolicitacoes,
	                            QtdTotalSolicitacoesRespondidas,
	                            MediaNotas,
	                            PercTotalSolicitacoesRespondidas,
	                            convert(decimal(12,6), case when MediaNotas = 0 then 0 else MediaNotasCidade / MediaNotas end) as RelMedias,
	                            convert(decimal(12,6), case when PercTotalSolicitacoesRespondidas = 0 then 0 else PercSolicitacoesRespondidasCidade / PercTotalSolicitacoesRespondidas end) as RelPercentuais
                            from
	                            TotaisSolicitacao ts
	                            cross join TotaisCidade tc
                            ),
                            SumarizadoGeral
                            as
                            (
                            select
	                            convert(int, ROW_NUMBER() OVER (ORDER BY RelMedias * RelPercentuais Desc)) as NrPosicao,
	                            convert(int, RelMedias * RelPercentuais * 10000) as VrPontuacao,
	                            *
                            from
	                            SumarizadoParcial
                            )
                            select * from SumarizadoGeral ";

            List<string> filtros = new List<string>();

            if (!string.IsNullOrWhiteSpace(cdUF))
                filtros.Add("CdUF = @CdUF");
            if (idCidade != null)
                filtros.Add("idCidade = @IdCidade");
            if (registroInicial > 0)
                filtros.Add("NrPosicao >= @RegistroInicial");
            if (quantidadeRegistro > 0)
                filtros.Add("NrPosicao < @RegistroInicial + @QuantidadeRegistro");

            if (filtros.Count > 0)
                query += "WHERE " + string.Join(" AND ", filtros) + " ";

            using (IDbCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = query;
                if (!string.IsNullOrWhiteSpace(cdUF))
                {
                    System.Data.SqlClient.SqlParameter cdUfParam = new System.Data.SqlClient.SqlParameter("@CdUF", SqlDbType.VarChar, 2);
                    cdUfParam.Direction = ParameterDirection.Input;
                    cdUfParam.Value = cdUF;
                    cmd.Parameters.Add(cdUfParam);
                }
                if (idCidade != null)
                {
                    System.Data.SqlClient.SqlParameter idCidadeParam = new System.Data.SqlClient.SqlParameter("@IdCidade", SqlDbType.Int);
                    idCidadeParam.Direction = ParameterDirection.Input;
                    idCidadeParam.Value = idCidade.Value;
                    cmd.Parameters.Add(idCidadeParam);
                }
                if (registroInicial > 0 || quantidadeRegistro > 0)
                {
                    System.Data.SqlClient.SqlParameter registroInicialParam = new System.Data.SqlClient.SqlParameter("@RegistroInicial", SqlDbType.Int);
                    registroInicialParam.Direction = ParameterDirection.Input;
                    registroInicialParam.Value = registroInicial;
                    cmd.Parameters.Add(registroInicialParam);
                }
                if (quantidadeRegistro > 0)
                {
                    System.Data.SqlClient.SqlParameter quantidadeRegistroParam = new System.Data.SqlClient.SqlParameter("@QuantidadeRegistro", SqlDbType.Int);
                    quantidadeRegistroParam.Direction = ParameterDirection.Input;
                    quantidadeRegistroParam.Value = quantidadeRegistro;
                    cmd.Parameters.Add(quantidadeRegistroParam);
                }

                DbDataReader readerConcorrenteAtual = (DbDataReader)cmd.ExecuteReader();

                IList<DAO.RankingCidades> lista = this.Context.Translate<DAO.RankingCidades>(readerConcorrenteAtual).ToList();

                conn.Close();

                return lista;
            }
        }

        public IList<EvolucaoSolicitacaoCidade> GetEvolucaoSolicitacoesCidade(int idCidade)
        {
            DateTime dtFim = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            DateTime dtInicio = DateTime.Now.Date;
            dtInicio = dtInicio.AddDays(-7); //Uma semana

            string query = @"
                select
                    isnull(cad.NrAno, isnull(resp.NrAno, aval.NrAno)) NrAno, isnull(cad.NrDia, isnull(resp.NrDia, aval.NrDia)) NrDia, isnull(cad.QtdSolicitacao, 0) as QtdSolicitacaoCadastrada, isnull(resp.QtdSolicitacao, 0) as QtdSolicitacaoRespondida, isnull(aval.QtdSolicitacao, 0) as QtdSolicitacaoAvaliadas, isnull(aval.QtdSolicitacaoBemAvaliada, 0) as QtdSolicitacaoBemAvaliada
                from
                (
	                select
		                DATEPART(YYYY,DtCadastro) as NrAno,
		                DATEPART(dy,DtCadastro) as NrDia,
		                COUNT(1) as QtdSolicitacao
	                from
		                Solicitacao_Tb
	                where IdCidade = @IdCidade
                        AND DtCadastro between @DtInicio and @DtFim
                        AND IdStatusSolicitacao <> 5 AND FlTipoSolicitacao = 1
	                group by DATEPART(YYYY,DtCadastro), DATEPART(dy,DtCadastro)
                ) cad
                full outer join
                (
	                select
		                DATEPART(YYYY,DtResolucao) as NrAno,
		                DATEPART(dy,DtResolucao) as NrDia,
		                COUNT(1) as QtdSolicitacao
	                from
		                Solicitacao_Tb
	                where
		                IdCidade = @IdCidade
		                AND IdStatusSolicitacao = 4
                        AND DtResolucao between @DtInicio and @DtFim
                        AND IdStatusSolicitacao <> 5
	                group by DATEPART(YYYY,DtResolucao), DATEPART(dy,DtResolucao)
                ) resp on cad.NrAno = resp.NrAno and cad.NrDia = resp.NrDia
                full outer join
                (
	                select
		                DATEPART(YYYY,DtUltimaInteracao) as NrAno,
		                DATEPART(dy,DtUltimaInteracao) as NrDia,
		                COUNT(1) as QtdSolicitacao,
                        SUM(case when VrNota >= 3 then 1 else 0 end) as QtdSolicitacaoBemAvaliada
	                from
		                Solicitacao_Tb
	                where
		                IdCidade = @IdCidade
		                AND IdStatusSolicitacao = 4
		                AND VrNota IS NOT NULL
                        AND DtResolucao between @DtInicio and @DtFim
                        AND IdStatusSolicitacao <> 5
	                group by DATEPART(YYYY,DtUltimaInteracao), DATEPART(dy,DtUltimaInteracao)
                ) aval on resp.NrAno = aval.NrAno and resp.NrDia = aval.NrDia";

            IDbConnection conn = (this.Context.Connection as EntityConnection).StoreConnection;
            conn.Open();

            IList<DAO.EvolucaoSolicitacaoCidade> lista = null;

            using (IDbCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = query;

                System.Data.SqlClient.SqlParameter idCidadeParam = new System.Data.SqlClient.SqlParameter("@IdCidade", SqlDbType.Int);
                idCidadeParam.Direction = ParameterDirection.Input;
                idCidadeParam.Value = idCidade;
                cmd.Parameters.Add(idCidadeParam);

                System.Data.SqlClient.SqlParameter dtInicioParam = new System.Data.SqlClient.SqlParameter("@DtInicio", SqlDbType.DateTime);
                dtInicioParam.Direction = ParameterDirection.Input;
                dtInicioParam.Value = dtInicio;
                cmd.Parameters.Add(dtInicioParam);

                System.Data.SqlClient.SqlParameter dtFimParam = new System.Data.SqlClient.SqlParameter("@DtFim", SqlDbType.DateTime);
                dtFimParam.Direction = ParameterDirection.Input;
                dtFimParam.Value = dtFim;
                cmd.Parameters.Add(dtFimParam);

                DbDataReader reader = (DbDataReader)cmd.ExecuteReader();

                lista = this.Context.Translate<DAO.EvolucaoSolicitacaoCidade>(reader).ToList();

                conn.Close();
            }

            int nrDia;
            DAO.EvolucaoSolicitacaoCidade evolucao;
            for (; dtInicio <= dtFim; dtInicio = dtInicio.AddDays(1))
            {
                nrDia = dtInicio.DayOfYear;
                evolucao = lista.Where(p => p.NrAno == dtInicio.Year && p.NrDia == nrDia).FirstOrDefault();
                if (evolucao == null)
                {
                    lista.Add(new EvolucaoSolicitacaoCidade()
                    {
                        NrAno = dtInicio.Year,
                        NrDia = nrDia,
                        QtdSolicitacaoCadastrada = 0,
                        QtdSolicitacaoRespondida = 0,
                        QtdSolicitacaoAvaliadas = 0,
                        QtdSolicitacaoBemAvaliada = 0
                    });
                }
            }

            DateTime dtInicioSemana;
            for (int i = 0; i < lista.Count; i++)
            {
                dtInicioSemana = new DateTime(lista[i].NrAno, 1, 1);
                dtInicioSemana = dtInicioSemana.AddDays(lista[i].NrDia - 1);

                lista[i].DtPeriodo = dtInicioSemana.ToString("dd/MM");

                if (lista[i].QtdSolicitacaoAvaliadas != 0)
                    lista[i].PercSolicitacaoBemAvaliada = lista[i].QtdSolicitacaoBemAvaliada / (decimal)lista[i].QtdSolicitacaoAvaliadas;
                else
                    lista[i].PercSolicitacaoBemAvaliada = 0;
            }

            return lista.OrderBy(p => p.NrAno).ThenBy(p => p.NrDia).ToList();
        }
        /*
                public IList<EvolucaoSolicitacaoCidade> GetEvolucaoSolicitacoesCidade(int idCidade)
                {
                    DateTime dtFim = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
                    DateTime dtInicio = DateTime.Now.Date;
                    dtInicio = dtInicio.AddDays(-(int)dtInicio.DayOfWeek);
                    dtInicio = dtInicio.AddDays(-7 * 7); //Oito semanas contando com a semana corrente.

                    string query = @"
                        select
                            cad.NrAno, cad.NrSemana, isnull(cad.QtdSolicitacao, 0) as QtdSolicitacaoCadastrada, isnull(resp.QtdSolicitacao, 0) as QtdSolicitacaoRespondida, isnull(aval.QtdSolicitacao, 0) as QtdSolicitacaoAvaliadas, isnull(aval.QtdSolicitacaoBemAvaliada, 0) as QtdSolicitacaoBemAvaliada
                        from
                        (
                            select
                                DATEPART(YYYY,DtCadastro) as NrAno,
                                DATEPART(wk,DtCadastro) as NrSemana,
                                COUNT(1) as QtdSolicitacao
                            from
                                Solicitacao_Tb
                            where IdCidade = @IdCidade
                                AND DtCadastro between @DtInicio and @DtFim
                                AND IdStatusSolicitacao <> 5
                            group by DATEPART(YYYY,DtCadastro), DATEPART(wk,DtCadastro)
                        ) cad
                        full outer join
                        (
                            select
                                DATEPART(YYYY,DtResolucao) as NrAno,
                                DATEPART(wk,DtResolucao) as NrSemana,
                                COUNT(1) as QtdSolicitacao
                            from
                                Solicitacao_Tb
                            where
                                IdCidade = @IdCidade
                                AND IdStatusSolicitacao = 4
                                AND DtResolucao between @DtInicio and @DtFim
                                AND IdStatusSolicitacao <> 5
                            group by DATEPART(YYYY,DtResolucao), DATEPART(wk,DtResolucao)
                        ) resp on cad.NrAno = resp.NrAno and cad.NrSemana = resp.NrSemana
                        full outer join
                        (
                            select
                                DATEPART(YYYY,DtUltimaInteracao) as NrAno,
                                DATEPART(wk,DtUltimaInteracao) as NrSemana,
                                COUNT(1) as QtdSolicitacao,
                                SUM(case when VrNota >= 3 then 1 else 0 end) as QtdSolicitacaoBemAvaliada
                            from
                                Solicitacao_Tb
                            where
                                IdCidade = @IdCidade
                                AND IdStatusSolicitacao = 4
                                AND VrNota IS NOT NULL
                                AND DtResolucao between @DtInicio and @DtFim
                                AND IdStatusSolicitacao <> 5
                            group by DATEPART(YYYY,DtUltimaInteracao), DATEPART(wk,DtUltimaInteracao)
                        ) aval on resp.NrAno = aval.NrAno and resp.NrSemana = aval.NrSemana";

                    IDbConnection conn = (this.Context.Connection as EntityConnection).StoreConnection;
                    conn.Open();

                    IList<DAO.EvolucaoSolicitacaoCidade> lista = null;

                    using (IDbCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = query;

                        System.Data.SqlClient.SqlParameter idCidadeParam = new System.Data.SqlClient.SqlParameter("@IdCidade", SqlDbType.Int);
                        idCidadeParam.Direction = ParameterDirection.Input;
                        idCidadeParam.Value = idCidade;
                        cmd.Parameters.Add(idCidadeParam);

                        System.Data.SqlClient.SqlParameter dtInicioParam = new System.Data.SqlClient.SqlParameter("@DtInicio", SqlDbType.DateTime);
                        dtInicioParam.Direction = ParameterDirection.Input;
                        dtInicioParam.Value = dtInicio;
                        cmd.Parameters.Add(dtInicioParam);

                        System.Data.SqlClient.SqlParameter dtFimParam = new System.Data.SqlClient.SqlParameter("@DtFim", SqlDbType.DateTime);
                        dtFimParam.Direction = ParameterDirection.Input;
                        dtFimParam.Value = dtFim;
                        cmd.Parameters.Add(dtFimParam);

                        DbDataReader reader = (DbDataReader)cmd.ExecuteReader();

                        lista = this.Context.Translate<DAO.EvolucaoSolicitacaoCidade>(reader).ToList();

                        conn.Close();
                    }

                    int nrSemana;
                    DAO.EvolucaoSolicitacaoCidade evolucao;
                    for (; dtInicio <= dtFim; dtInicio = dtInicio.AddDays(7))
                    {
                        nrSemana = System.Threading.Thread.CurrentThread.CurrentUICulture.Calendar.GetWeekOfYear(dtInicio, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Sunday);
                        evolucao = lista.Where(p => p.NrAno == dtInicio.Year && p.NrSemana == nrSemana).FirstOrDefault();
                        if (evolucao == null)
                        {
                            lista.Add(new EvolucaoSolicitacaoCidade()
                            {
                                NrAno = dtInicio.Year,
                                NrSemana = nrSemana,
                                QtdSolicitacaoCadastrada = 0,
                                QtdSolicitacaoRespondida = 0,
                                QtdSolicitacaoAvaliadas = 0,
                                QtdSolicitacaoBemAvaliada = 0
                            });
                        }
                    }

                    DateTime dtInicioSemana;
                    for (int i = 0; i < lista.Count; i++)
                    {
                        dtInicioSemana = new DateTime(lista[i].NrAno, 1, 1);
                        dtInicioSemana = dtInicioSemana.AddDays(-(int)dtInicioSemana.DayOfWeek);
                        dtInicioSemana = dtInicioSemana.AddDays((lista[i].NrSemana - 1) * 7);

                        lista[i].DtPeriodo = dtInicioSemana.ToString("dd/MM");
                        lista[i].DtPeriodo += " à ";
                        lista[i].DtPeriodo += dtInicioSemana.AddDays(6).ToString("dd/MM");

                        if (lista[i].QtdSolicitacaoAvaliadas != 0)
                            lista[i].PercSolicitacaoBemAvaliada = lista[i].QtdSolicitacaoBemAvaliada / (decimal)lista[i].QtdSolicitacaoAvaliadas;
                        else
                            lista[i].PercSolicitacaoBemAvaliada = 0;
                    }

                    return lista.OrderBy(p => p.NrAno).ThenBy(p => p.NrSemana).ToList();
                }
        */
        public int GetQuantitySolicitacoesPorIdUsuario(int idUsuario)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return this.Context.Solicitacao_Tb.Where(sol => sol.IdUsuarioSolicitante == idUsuario && sol.IdStatusSolicitacao != (int)Turba.BLL.Solicitacao.StatusSolicitacao.Cancelada && sol.FlTipoSolicitacao == idFlTipoSolicitacao).Count();
        }

        /// <summary>
        /// Método que carrega as solicitações a serem apresentadas na home
        /// </summary>
        /// <param name="idCidade"></param>
        /// <returns></returns>

        public IList<SolicitacaoHome> GetSolicitacoesHome(int? idCidade, string dsTituloSolicitacao, string dsNomeBairro, string dsLogradouro, string dsComplemento, int? idUsuarioSolicitante, int? idBairro, int registroInicial, int quantidadeRegistro)
        {
            return GetSolicitacoesHome(idCidade, dsTituloSolicitacao, dsNomeBairro, dsLogradouro, dsComplemento, idUsuarioSolicitante, idBairro, registroInicial, quantidadeRegistro, null);
        }

        public IList<SolicitacaoHome> GetSolicitacoesHome(int? idCidade, string dsTituloSolicitacao, string dsNomeBairro, string dsLogradouro, string dsComplemento, int? idUsuarioSolicitante, int? idBairro, int registroInicial, int quantidadeRegistro, FlTipoSolicitacao? flTipoSolicitacao)
        {
            string query = "select distinct * from (\n";
            query += "select\n";
            query += "	convert(int, ROW_NUMBER() OVER (ORDER BY s.DtCadastro DESC)) as NrPosicao,\n";
            query += "	s.IdSolicitacao,\n";
            query += "	seg.IdSegmento,\n";
            query += "	seg.DsSegmento,\n";
            query += "	ts.IdTipoSolicitacao,\n";
            query += "	ts.DsTipoSolicitacao,\n";
            query += "	(select top 1 sanx.DsPath from SolicitacaoInteracao_Tb si left join SolicitacaoAnexo_Tb sanx on si.IdSolicitacaoInteracao = sanx.IdSolicitacaoInteracao where si.IdSolicitacao = s.IdSolicitacao AND sanx.FlTipoAnexo = 'I' order by si.DtCadastro, IdSolicitacaoAnexo) as DsPathImagem,\n";
            query += "	s.DsTituloSolicitacao,\n";
            query += "	s.DsUrlAmigavel,\n";
            query += "	cid.DsNome as DsNomeCidade,\n";
            query += "	uf.DsUF as DsNomeEstado,\n";
            query += "	bai.DsNome as DsNomeBairro,\n";
            query += "	stat.IdStatusSolicitacao,\n";
            query += "	stat.DsStatusSolicitacao,\n";
            query += "	s.DsLogradouro,\n";
            query += "	s.DsComplemento,\n";
            query += "	s.NrLogradouro,\n";
            query += "	s.QtApoioPositivo,\n";
            query += "	s.QtApoioNegativo,\n";
            query += "	s.VrLatitude,\n";
            query += "	s.VrLongitude,\n";
            query += "	s.VrNota,\n";
            query += "	s.DtCadastro,\n";
            query += "	s.DsSolicitacao,\n";
            query += "	seg.DsIconeMapa\n";//,\n";
            //query += "	CASE WHEN ati.IdSolicitacao IS NOT NULL THEN (SELECT TOP 1 DsPathImagem FROM Usuario_Tb WHERE IdUsuario = ati.IdUsuario) ELSE NULL END AS DsFotoUsuario\n";
            query += "from\n";
            query += "	Solicitacao_Tb s\n";
            query += "	inner join TipoSolicitacao_Tb ts on s.IdTipoSolicitacao = ts.IdTipoSolicitacao\n";
            query += "	inner join Segmento_Tb seg on ts.IdSegmento = seg.IdSegmento\n";
            query += "	inner join StatusSolicitacao_Tb stat on stat.IdStatusSolicitacao = case when s.IdStatusSolicitacao = 1 or s.IdStatusSolicitacao = 2 or s.IdStatusSolicitacao = 3 then 1 else s.IdStatusSolicitacao end\n";
            query += "	left join Cidade_Tb cid on s.IdCidade = cid.IdCidade\n";
            query += "	left join UF_TB uf on cid.CdUF = uf.CdUF\n";
            query += "	left join Bairro_Tb bai on s.IdBairro = bai.IdBairro\n";
            //query += "	left join UsuarioAtividade_Tb ati on s.IdSolicitacao = ati.IdSolicitacao\n";
            query += "where\n";
            query += " s.IdStatusSolicitacao <> 5\n";
            if (flTipoSolicitacao != null)
                query += " AND s.FlTipoSolicitacao = " + ((int)flTipoSolicitacao.Value).ToString() + "\n";
            //IdStatusSolicitacao = 5 é Cancelada, FlTipoSolicitacao = 1 é Solicitação (2 é atividade)

            if (idCidade != null)
                query += " AND s.IdCidade = @IdCidade\n";

            if (idUsuarioSolicitante != null)
                query += " AND s.IdUsuarioSolicitante = @IdUsuarioSolicitante\n";

            if (idBairro != null)
                query += "	AND s.IdBairro = @IdBairro\n";

            List<string> listaOR = new List<string>();
            if (!string.IsNullOrWhiteSpace(dsTituloSolicitacao))
                listaOR.Add("s.DsTituloSolicitacao LIKE @DsTituloSolicitacao\n");
            if (!string.IsNullOrWhiteSpace(dsNomeBairro))
                listaOR.Add("bai.DsNome LIKE @DsNomeBairro\n");
            if (!string.IsNullOrWhiteSpace(dsLogradouro))
                listaOR.Add("bai.DsNome LIKE @DsLogradouro\n");
            if (!string.IsNullOrWhiteSpace(dsComplemento))
                listaOR.Add("s.DsComplemento LIKE @DsComplemento\n");

            if (listaOR.Count > 0)
                query += "AND (" + string.Join(" OR ", listaOR) + ")\n";

            query += ") as tb1 ";

            if (registroInicial != 0 || quantidadeRegistro != 0)
                query += "where NrPosicao > @NrRegistroInicial and NrPosicao <= @NrRegistroInicial + @NrQuantidadeRegistro ";

            query += "ORDER BY NrPosicao\n";

            IDbConnection conn = (this.Context.Connection as EntityConnection).StoreConnection;
            conn.Open();

            using (IDbCommand cmd = conn.CreateCommand())
            {
                System.Data.SqlClient.SqlParameter sqlParam = null;

                cmd.CommandText = query;

                if (idCidade != null)
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@IdCidade", SqlDbType.Int);
                    sqlParam.Value = idCidade;
                    cmd.Parameters.Add(sqlParam);
                }

                if (idUsuarioSolicitante != null)
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@IdUsuarioSolicitante", SqlDbType.Int);
                    sqlParam.Value = idUsuarioSolicitante;
                    cmd.Parameters.Add(sqlParam);
                }
                if (idBairro != null)
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@IdBairro", SqlDbType.Int);
                    sqlParam.Value = idBairro;
                    cmd.Parameters.Add(sqlParam);
                }
                if (dsTituloSolicitacao != null)
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@DsTituloSolicitacao", SqlDbType.VarChar);
                    sqlParam.Value = "%" + dsTituloSolicitacao + "%";
                    cmd.Parameters.Add(sqlParam);
                }
                if (dsNomeBairro != null)
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@DsNomeBairro", SqlDbType.VarChar);
                    sqlParam.Value = "%" + dsNomeBairro + "%";
                    cmd.Parameters.Add(sqlParam);
                }
                if (dsLogradouro != null)
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@DsLogradouro", SqlDbType.VarChar);
                    sqlParam.Value = "%" + dsLogradouro + "%";
                    cmd.Parameters.Add(sqlParam);
                }
                if (dsComplemento != null)
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@DsComplemento", SqlDbType.VarChar);
                    sqlParam.Value = "%" + dsComplemento + "%";
                    cmd.Parameters.Add(sqlParam);
                }

                if (registroInicial != 0 || quantidadeRegistro != 0)
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@NrRegistroInicial", SqlDbType.Int);
                    sqlParam.Value = registroInicial;
                    cmd.Parameters.Add(sqlParam);

                    sqlParam = new System.Data.SqlClient.SqlParameter("@NrQuantidadeRegistro", SqlDbType.Int);
                    sqlParam.Value = quantidadeRegistro;
                    cmd.Parameters.Add(sqlParam);
                }

                DbDataReader readerConcorrenteAtual = (DbDataReader)cmd.ExecuteReader();

                IList<DAO.SolicitacaoHome> lista = this.Context.Translate<DAO.SolicitacaoHome>(readerConcorrenteAtual).ToList();

                conn.Close();

                foreach (DAO.SolicitacaoHome sh in lista)
                {
                    sh.strDtCadastro = sh.DtCadastro.Date.ToString("dd/MM/yyyy");
                }

                return lista;
            }
        }

        public int GetQuantitySolicitacoesByInteresse(int idUsuario, string dsTituloSolicitacao, int? idStatusSolicitacao, int? idSegmento, string cdUF, int? idCidade, int? idBairro, bool filtrarDtUltimoEnvioAreaInteresse)
        {
            IDbCommand cmd = GetQuerySolicitacoesByInteresse(idUsuario, dsTituloSolicitacao, idStatusSolicitacao, idSegmento, cdUF, idCidade, idBairro, filtrarDtUltimoEnvioAreaInteresse);
            cmd.CommandText = "SELECT count (*) from (" + cmd.CommandText + ") tb1";

            DbDataReader dbReader = (DbDataReader)cmd.ExecuteReader();

            int qtd = this.Context.Translate<int>(dbReader).First();

            cmd.Connection.Close();

            return qtd;
        }

        public IList<DAO.SolicitacaoCompleta> GetSolicitacoesByInteresse(int idUsuario, string dsTituloSolicitacao, int? idStatusSolicitacao, int? idSegmento, string cdUF, int? idCidade, int? idBairro, bool filtrarDtUltimoEnvioAreaInteresse, Turba.BLL.Solicitacao.BLLSolicitacao.TipoOrdenacaoSolicitacaoCompleta tipoOrdenacao, int registroInicial, int quantidadeRegistro)
        {
            IDbCommand cmd = GetQuerySolicitacoesByInteresse(idUsuario, dsTituloSolicitacao, idStatusSolicitacao, idSegmento, cdUF, idCidade, idBairro, filtrarDtUltimoEnvioAreaInteresse);

            string colunas = "convert(int, ROW_NUMBER() OVER (ORDER BY {0})) as NrPosicao, *";

            string orderByCampo = "";

            switch (tipoOrdenacao)
            {
                case TipoOrdenacaoSolicitacaoCompleta.TituloC:
                case TipoOrdenacaoSolicitacaoCompleta.TituloD:
                    orderByCampo = "DsTituloSolicitacao ";
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.DataC:
                case TipoOrdenacaoSolicitacaoCompleta.DataD:
                    orderByCampo = "DtCadastro ";
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.LocalC:
                case TipoOrdenacaoSolicitacaoCompleta.LocalD:
                    orderByCampo = "CdUF+'-'+DsNomeCidade ";
                    break;
                case TipoOrdenacaoSolicitacaoCompleta.SegmentoC:
                case TipoOrdenacaoSolicitacaoCompleta.SegmentoD:
                    orderByCampo = "DsSegmento ";
                    break;
            }

            if (new TipoOrdenacaoSolicitacaoCompleta[] { TipoOrdenacaoSolicitacaoCompleta.TituloC, TipoOrdenacaoSolicitacaoCompleta.LocalC, TipoOrdenacaoSolicitacaoCompleta.DataC, TipoOrdenacaoSolicitacaoCompleta.SegmentoC }.Contains(tipoOrdenacao))
                orderByCampo += "ASC";
            else
                orderByCampo += "DESC";

            colunas = string.Format(colunas, orderByCampo);

            cmd.CommandText = "select * from (select " + colunas + " from (" + cmd.CommandText + ") tbInterno) as tb1 ";

            if (registroInicial != 0 || quantidadeRegistro != 0)
                cmd.CommandText += "where NrPosicao > @NrRegistroInicial and NrPosicao <= @NrRegistroInicial + @NrQuantidadeRegistro ";

            cmd.CommandText += "ORDER BY NrPosicao";

            System.Data.SqlClient.SqlParameter sqlParam;

            if (registroInicial != 0 || quantidadeRegistro != 0)
            {
                sqlParam = new System.Data.SqlClient.SqlParameter("@NrRegistroInicial", SqlDbType.Int);
                sqlParam.Value = registroInicial;
                cmd.Parameters.Add(sqlParam);

                sqlParam = new System.Data.SqlClient.SqlParameter("@NrQuantidadeRegistro", SqlDbType.Int);
                sqlParam.Value = quantidadeRegistro;
                cmd.Parameters.Add(sqlParam);
            }

            DbDataReader dbReader = (DbDataReader)cmd.ExecuteReader();

            IList<DAO.SolicitacaoCompleta> lista = this.Context.Translate<DAO.SolicitacaoCompleta>(dbReader).ToList();

            cmd.Connection.Close();

            return lista;
        }

        /// <summary>
        /// Método que carrega as solicitações a baseadas nas áreas de interesse do usuário
        /// </summary>
        /// <param name="idUsuario"></param>
        /// <param name="dsTituloSolicitacao"></param>
        /// <param name="idStatusSolicitacao"></param>
        /// <param name="idSegmento"></param>
        /// <param name="cdUF"></param>
        /// <param name="idCidade"></param>
        /// <param name="idBairro"></param>
        /// <param name="filtrarDtUltimoEnvioAreaInteresse"></param>
        /// <returns></returns>
        private IDbCommand GetQuerySolicitacoesByInteresse(int idUsuario, string dsTituloSolicitacao, int? idStatusSolicitacao, int? idSegmento, string cdUF, int? idCidade, int? idBairro, bool filtrarDtUltimoEnvioAreaInteresse)
        {
            string query = @"
                    select
	                    s.IdSolicitacao,
	                    c.CdUF,
	                    s.DsTituloSolicitacao,
	                    s.DsUrlAmigavel,
	                    s.DtCadastro,
	                    s.DtUltimaInteracao,
	                    ss.DsSegmento,
	                    sts.DsStatusSolicitacao,
	                    ts.DsTipoSolicitacao,
	                    c.DsNome as DsNomeCidade,
	                    s.QtApoioPositivo,
	                    s.QtApoioNegativo
                    FROM
	                    Solicitacao_Tb s
	                    inner join Cidade_Tb c on s.IdCidade = c.IdCidade
	                    inner join TipoSolicitacao_Tb ts on s.IdTipoSolicitacao = ts.IdTipoSolicitacao
	                    inner join Segmento_Tb ss on ts.IdSegmento = ss.IdSegmento
	                    inner join StatusSolicitacao_Tb sts on s.IdStatusSolicitacao = sts.IdStatusSolicitacao
	                    inner join AreaInteresse_Tb ai
		                    on c.CdUF = ai.CdUF
		                    and ai.IdCidade = c.IdCidade
		                    and (ai.IdSegmento is null or ts.IdSegmento = ai.IdSegmento)
		                    and (ai.IdBairro is null or ai.IdBairro = s.IdBairro)
		                    and (ai.IdTipoSolicitacao is null or ai.IdTipoSolicitacao = s.IdTipoSolicitacao)
	                    inner join Usuario_Tb u on ai.IdUsuario = u.IdUsuario
                    WHERE
	                    u.IdUsuario = @IdUsuario
	                    and s.FlSolicitacaoAprovada = 1
	                    and s.IdStatusSolicitacao <> 5 AND FlTipoSolicitacao = 1"; //FlTipoSolicitacao = 1 == Solicitacao

            if (filtrarDtUltimoEnvioAreaInteresse)
                query += "and s.DtCadastro >= DtUltimoEnvioAreaInteresse ";

            if (!string.IsNullOrWhiteSpace(dsTituloSolicitacao))
                query += "and s.DsTituloSolicitacao like @DsTituloSolicitacao ";

            if (idStatusSolicitacao != null)
                query += "and s.IdStatusSolicitacao = @IdStatusSolicitacao ";

            if (idSegmento != null)
                query += "and ss.IdSegmento = @IdSegmento ";

            if (!string.IsNullOrWhiteSpace(cdUF))
                query += "and c.CdUF = @CdUF ";

            if (idCidade != null)
                query += "and c.IdCidade = @IdCidade ";

            if (idBairro != null)
                query += "and s.IdBairro = @IdBairro ";

            query += "GROUP BY s.IdSolicitacao, c.CdUF, s.DsTituloSolicitacao, s.DsUrlAmigavel, s.DtCadastro, s.DtUltimaInteracao, ss.DsSegmento, sts.DsStatusSolicitacao, ts.DsTipoSolicitacao, c.DsNome, s.QtApoioPositivo, s.QtApoioNegativo ";

            IDbConnection conn = (this.Context.Connection as EntityConnection).StoreConnection;
            conn.Open();

            using (IDbCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = query;

                System.Data.SqlClient.SqlParameter sqlParam = new System.Data.SqlClient.SqlParameter("@IdUsuario", SqlDbType.Int);
                sqlParam.Value = idUsuario;
                cmd.Parameters.Add(sqlParam);

                if (!string.IsNullOrWhiteSpace(dsTituloSolicitacao))
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@DsTituloSolicitacao", SqlDbType.VarChar);
                    sqlParam.Value = "%" + dsTituloSolicitacao + "%";
                    cmd.Parameters.Add(sqlParam);
                }
                if (idStatusSolicitacao != null)
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@IdStatusSolicitacao", SqlDbType.Int);
                    sqlParam.Value = idStatusSolicitacao;
                    cmd.Parameters.Add(sqlParam);
                }
                if (idSegmento != null)
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@IdSegmento", SqlDbType.Int);
                    sqlParam.Value = idSegmento;
                    cmd.Parameters.Add(sqlParam);
                }
                if (!string.IsNullOrWhiteSpace(cdUF))
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@CdUF", SqlDbType.VarChar);
                    sqlParam.Value = cdUF;
                    cmd.Parameters.Add(sqlParam);
                }
                if (idCidade != null)
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@IdCidade", SqlDbType.Int);
                    sqlParam.Value = idCidade;
                    cmd.Parameters.Add(sqlParam);
                }
                if (idBairro != null)
                {
                    sqlParam = new System.Data.SqlClient.SqlParameter("@IdBairro", SqlDbType.Int);
                    sqlParam.Value = idBairro;
                    cmd.Parameters.Add(sqlParam);
                }

                return cmd;
            }
        }

        internal Usuario_Tb GetUsuarioPrefeituraSolicitacao(int idSoliticacao)
        {
            int idFlTipoSolicitacao = (int)Turba.BLL.Solicitacao.FlTipoSolicitacao.Solicitacao;
            return this.Context.Solicitacao_Tb.AsQueryable()
                .Where(p => p.IdSolicitacao == idSoliticacao && p.FlTipoSolicitacao == idFlTipoSolicitacao).FirstOrDefault().Cidade_Tb.Prefeitura_Tb.FirstOrDefault().UsuarioPrefeitura_Tb.FirstOrDefault().Usuario_Tb;
            /*return this.Context.Solicitacao_Tb
                .Join(this.Context.Prefeitura_Tb, p => p.IdCidade, p => p.IdCidade, (Solicitacao_Tb, Prefeitura_Tb) => new { Solicitacao_Tb, Prefeitura_Tb })
                .Join(this.Context.UsuarioPrefeitura_Tb, p => p.Prefeitura_Tb.IdPrefeitura, p => p.IdPrefeitura, (Join, UsuarioPrefeitura_Tb) => new { Join.Solicitacao_Tb, Join.Prefeitura_Tb, UsuarioPrefeitura_Tb })
                .Join(this.Context.Usuario_Tb, p => p.UsuarioPrefeitura_Tb.IdUsuario, p => p.IdUsuario, (Join, Usuario_Tb) => new { Join.Solicitacao_Tb, Join.Prefeitura_Tb, Join.UsuarioPrefeitura_Tb, Usuario_Tb })
                .Where(p => p.Solicitacao_Tb.IdSolicitacao == idSoliticacao)
                .Select(p => p.Usuario_Tb)
                .FirstOrDefault();*/
        }

        public string FinalizaSolicitacaoTimeOut(int Periodo, int Usuario, string RespostaSistema, bool EnviaEmail, string BodyEmail)
        {

            StringBuilder Resposta = new StringBuilder("");
            int? statusAntigo;
            DateTime DataCorte = DateTime.Now.AddMinutes(-1 * Periodo);

            var Solicitacoes = System.Linq.Enumerable.Where(this.Context.Solicitacao_Tb,
                                                               n =>
                                                               (n.DtCadastro < DataCorte) &&
                                                               ((n.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Aberta) ||
                                                                (n.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Visualizada) ||
                                                                (n.IdStatusSolicitacao == (int)Turba.BLL.Solicitacao.StatusSolicitacao.Encaminhada)
                                                                )
                                                              ).Select(p => p.IdSolicitacao).ToList();

            Resposta.AppendLine("Quantidade de Solicitacao processadas" + Solicitacoes.Count.ToString());

            for (int i = 0; i < Solicitacoes.Count; i++)
            {
                var solicitacao = GetById(Solicitacoes[i]);

                statusAntigo = solicitacao.IdStatusSolicitacao;
                solicitacao.DsRespostaSolicitacao = RespostaSistema;
                solicitacao.DtResolucao = DateTime.Now;
                solicitacao.DtUltimaInteracao = DateTime.Now;
                solicitacao.IdStatusSolicitacao = (int?)Turba.BLL.Solicitacao.StatusSolicitacao.NaoRespondida;
                //TODO 
                //Verificar se o log 
                #region REGISTRA O LOG DE IP DE RESPOSTA
                //Turba.DAO.SolicitacaoLogIp_Tb logIp = new Turba.DAO.SolicitacaoLogIp_Tb();

                //logIp.IdStatusLog = (int)Turba.BLL.Solicitacao.BLLSolicitacaoInteracao.StatusLogSolicitacao.NaoRespondida;


                //logIp.IdUsuario = Usuario;
                //solicitacao.SolicitacaoLogIp_Tb.Add(logIp);
                #endregion

                //Crio a Iteração
                Turba.DAO.SolicitacaoInteracao_Tb solicitacaoInteracao = new Turba.DAO.SolicitacaoInteracao_Tb();

                //TODO
                //VEFIFICAR SE A INTERACAO PASSA SEM USUARIO
                solicitacaoInteracao.IdUsuarioInteracao = Usuario;
                solicitacaoInteracao.IdStatusSolicitacaoAnterior = statusAntigo;
                solicitacaoInteracao.IdStatusSolicitacaoAtual = (int)Turba.BLL.Solicitacao.StatusSolicitacao.NaoRespondida;
                solicitacaoInteracao.DtCadastro = DateTime.Now;
                solicitacaoInteracao.Solicitacao_Tb = solicitacao;
                solicitacao.SolicitacaoInteracao_Tb.Add(solicitacaoInteracao);
                solicitacao.DsHashRespostaPrefeitura = RespostaSistema;

                try
                {

                    Gravar(solicitacao);

                    if (EnviaEmail)
                        EnviarEmailNaoRespondida(solicitacao, BodyEmail);

                }
                catch (Exception ex)
                {
                    Utilitarios.LogException.GravaLogException(ex);
                    Resposta.AppendLine("Erro: " + ex.InnerException);
                }

                System.Threading.Thread.Sleep(30000);
            }
            return Resposta.ToString();
        }

        private void EnviarEmailNaoRespondida(Solicitacao_Tb pEntity, string BodyEmail)
        {
            Turba.BLL.Utilitarios.Email email = new Utilitarios.Email();

            email.Subject = Turba.BLL.Resources.SolicitacaoResource.AssuntoEmailRespostaPrefeitura;

            Usuario_Tb usuarioTb = this.CriarObjetoNoMesmoContexto<BLL.Autenticacao.BLLUsuarioPersistencia>().GetById(pEntity.IdUsuarioSolicitante.Value);


            email.To = new List<string>() { usuarioTb.DsEmail };
            email.Body = BodyEmail.
                         Replace("$$URLSITE$$", Constantes.AppSettings.URLAcessoSite).
                         Replace("$$USUARIOSOLICITACAO$$", usuarioTb.DsNome).
                         Replace("$$DESCRICAOSOLICITACAO$$", pEntity.DsSolicitacao).
                         Replace("$$IDSOLICITACAO$$", pEntity.IdSolicitacao.ToString()).
                         Replace("$$CHAVEAVALIACAO$$", pEntity.DsHashAvaliacaoUsuario);



            email.EnviaEmail();
        }

        public string EnviarEmailPrefeitura(int usuarioInteracao, List<string> bcc)
        {
            StringBuilder Resposta = new StringBuilder();
            int sucesso = 0;
            IList<Solicitacao_Tb> solicitacoes = GetSolicitacoesEnviarEmailPrefeitura();
            var Solicitacoes = solicitacoes.Select(p => p.IdSolicitacao).ToList();

            for (int i = 0; i < Solicitacoes.Count; i++)
            {
                var solicitacao = GetById(Solicitacoes[i]);


                System.Net.WebClient WebRequest = new System.Net.WebClient();
                string codigo = "asdfasdf$" + Solicitacoes[i].ToString();//Utilitarios.Utilitario.GerarCriptografiaReversivel(codigo);
                string ret = UTF8Encoding.UTF8.GetString(WebRequest.DownloadData(Constantes.AppSettings.URLAcessoSite + "template/EmailAberturaSolicitacaoPrefeitura.aspx?DadosSolicitacao=" + codigo)).ToString();


                try
                {

                    EnviarEmailPrefeituraWithBoby(ret, Solicitacoes[i], bcc);

                    solicitacao.FlEnviadoPrefeitura = 1;//ok envio para a prefeitura

                    //Crio a Iteração
                    Turba.DAO.SolicitacaoInteracao_Tb solicitacaoInteracao = new Turba.DAO.SolicitacaoInteracao_Tb();
                    solicitacaoInteracao.IdUsuarioInteracao = usuarioInteracao; // TODO TROCAR PARA USUARIO PADRAO DO SISTEMA.
                    solicitacaoInteracao.IdStatusSolicitacaoAnterior = solicitacao.IdStatusSolicitacao;
                    solicitacaoInteracao.IdStatusSolicitacaoAtual = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Encaminhada;
                    solicitacaoInteracao.DtCadastro = DateTime.Now;
                    solicitacaoInteracao.Solicitacao_Tb = solicitacao;
                    solicitacao.SolicitacaoInteracao_Tb.Add(solicitacaoInteracao);

                    solicitacao.IdStatusSolicitacao = (int)Turba.BLL.Solicitacao.StatusSolicitacao.Encaminhada;


                    Gravar(solicitacao);

                    sucesso++;

                }
                catch (Exception ex)
                {
                    Utilitarios.LogException.GravaLogException(ex);
                    Resposta.AppendLine("Erro: " + ex.Message + " - inner:  " + ex.InnerException.Message);
                }

                System.Threading.Thread.Sleep(10000);
            }
            Resposta.AppendLine("Total de " + sucesso.ToString() + " solicitacoes processadas com sucesso.");

            return Resposta.ToString();
        }

        private void EnviarEmailPrefeituraWithBoby(string Body, int idSolicitacao, List<string> bcc)
        {
            Turba.BLL.Utilitarios.Email email = new Utilitarios.Email();
            email.Subject = string.Format(Turba.BLL.Resources.SolicitacaoResource.AssuntoEmailUsuario, idSolicitacao.ToString());

            email.Body = Body;

            email.To = new List<string>() { GetUsuarioPrefeituraSolicitacao(idSolicitacao).DsEmail };

            email.Bcc = bcc;

            email.EnviaEmail();
        }

        public string PublicarPostFacebook(Solicitacao_Tb solicitacao)
        {
            try
            {
                // Create a request for the URL. 		
                WebRequest request = WebRequest.Create("https://graph.facebook.com/oauth/access_token?client_id=" + Turba.BLL.Constantes.AppSettings.FacebookAppId + "&client_secret=" + Turba.BLL.Constantes.AppSettings.FacebookAppId + "&grant_type=client_credentials");
                // If required by the server, set the credentials.
                request.Credentials = CredentialCache.DefaultCredentials;
                // Get the response.
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                // Display the status.
                Console.WriteLine(response.StatusDescription);
                // Get the stream containing content returned by the server.
                Stream dataStream = response.GetResponseStream();
                // Open the stream using a StreamReader for easy access.
                StreamReader reader = new StreamReader(dataStream);
                // Read the content.
                string facabookToken = reader.ReadToEnd();

                reader.Close();
                dataStream.Close();
                response.Close();


                string pagina = @"https://graph.facebook.com/" + Turba.BLL.Constantes.AppSettings.FacebookAppPage + "/link?" + facabookToken;

                string link = solicitacao.DsUrlAmigavel;
                string message = solicitacao.DsSolicitacao.PadRight(60);

                request = WebRequest.Create(pagina);

                request.Method = "POST";
                // turn our request string into a byte stream
                byte[] postBytes = Encoding.ASCII.GetBytes(link);

                // this is important - make sure you specify type this way
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = postBytes.Length;

                Stream requestStream = request.GetRequestStream();

                // now send it
                requestStream.Write(postBytes, 0, postBytes.Length);
                requestStream.Close();

                // If required by the server, set the credentials.
                request.Credentials = CredentialCache.DefaultCredentials;
                // Get the response.
                response = (HttpWebResponse)request.GetResponse();
                // Display the status.
                Console.WriteLine(response.StatusDescription);
                // Get the stream containing content returned by the server.
                dataStream = response.GetResponseStream();
                // Open the stream using a StreamReader for easy access.
                reader = new StreamReader(dataStream);
                // Read the content.
                string retorno = reader.ReadToEnd();

                reader.Close();
                dataStream.Close();
                response.Close();


                return "SUCESSO";

            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                return "Erro ao publicar no Facebook. Veja o log.";
            }
        }

        /*    public string EnviarEmailRespostaPrefeitura()
          {

            StringBuilder Resposta = new StringBuilder();

              int sucesso = 0;

              var Solicitacoes = System.Linq.Enumerable.Where(this.Context.Solicitacao_Tb,
                                                                n =>
                                                                 (n.FlEnviadoPrefeitura == 0)
                                                                ).Select(p => p.IdSolicitacao).ToList();

              for (int i = 0; i < Solicitacoes.Count; i++)
              {
                  var solicitacao = GetById(Solicitacoes[i]);


                  System.Net.WebClient WebRequest = new System.Net.WebClient();
                  string codigo = "asdfasdf$" + Solicitacoes[i].ToString();//Utilitarios.Utilitario.GerarCriptografiaReversivel(codigo);
                  string ret = UTF8Encoding.UTF8.GetString(WebRequest.DownloadData("http://http://governe.precisatecnologia.net.br/Template/EmailAberturaSolicitacaoPrefeitura.aspx?DadosSolicitacao=" + codigo)).ToString();


                  try
                  {

                      EnviarEmailPrefeituraWithBoby(ret, Solicitacoes[i]);
                      solicitacao.FlEnviadoPrefeitura = 1;//ok envio para a prefeitura
                      Gravar(solicitacao);
                      sucesso++;

                  }
                  catch (Exception ex)
                  {
                      Utilitarios.LogException.GravaLogException(ex);
                      Resposta.AppendLine("Erro: " + ex.InnerException);
                  }

                  System.Threading.Thread.Sleep(10000);
              }
              Resposta.AppendLine("Total de " + sucesso.ToString() + " solicitacoes processadas com sucesso.");

              return Resposta.ToString();
           
          }

          private void EnviarEmailRespostaWithBoby(string Body, int idSolicitacao)
          {
              Turba.BLL.Utilitarios.Email email = new Utilitarios.Email();
              email.Subject = string.Format(Turba.BLL.Resources.SolicitacaoResource.AssuntoEmailUsuario, idSolicitacao.ToString());

              email.Body = Body;

              email.To = new List<string>() { GetUsuarioPrefeituraSolicitacao(idSolicitacao).DsEmail };

              email.Bcc = new List<string>() { "wandergontijo@gmail.com" };

              email.EnviaEmail();
          
          }
          */
    }
}

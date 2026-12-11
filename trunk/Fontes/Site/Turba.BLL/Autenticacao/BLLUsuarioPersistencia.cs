using System;
using System.Collections.Generic;
using System.Linq;
using Turba.DAO;
using System.Drawing;
using System.Data;
using System.Data.EntityClient;
using System.Data.Common;

namespace Turba.BLL.Autenticacao
{

    public class BLLUsuarioPersistencia : AbstractBLLTurbaModel<Usuario_Tb>
    {

        public enum OrdenacaoUsuarioPolitico
        {
            IdD,
            IdC,
            NomeD,
            NomeC,
            EstadoD,
            EstadoC,
            CidadeD,
            CidadeC,
            DtCadastroC,
            DtCadastroD,
            PartidoC,
            PartidoD,
            Nenhum
        }

        public enum OrdenacaoUsuario
        {
            IdD,
            IdC,
            NomeApelidoD,
            NomeApelidoC,
            EmailD,
            EmailC,
            CidadeD,
            CidadeC,
            EstadoD,
            EstadoC,
            DtCadastroD,
            DtCadastroC,
            TipoLoginD,
            TipoLoginC,
            Nenhum
        }

        public enum OrdenacaoListagemAssessores
        {
            IdD,
            IdC,
            NomeD,
            NomeC,
            EmailC,
            EmailD,
            VereadorC,
            VereadorD,
            Nenhum
        }

        public class Imagem_Crop
        {
            public string ImgWidth { get; set; }
            public string ImgHeight { get; set; }
            public string X1 { get; set; }
            public string X2 { get; set; }
            public string Y1 { get; set; }
            public string Y2 { get; set; }
            public string W { get; set; }
            public string H { get; set; }
        }

        #region Construtores

        /// <summary>
        /// Contrutor padrão da classe
        /// </summary>
        public BLLUsuarioPersistencia() { }

        #endregion

        #region Constantes

        private const int QUANTIDADE_CARACTERES_SENHA = 8;
        internal const int QUANTIDADE_DIA_MAXIMO_SEM_ALTERAR_SENHA = 90;

        #endregion

        public void InserirPosicoes(Turba.DAO.Ajax.LocalizacaoUsuario[] posicoes, int idTrecho)
        {
            Usuario_Tb usuario = GetById(posicoes.Last().IdUsuario);

            usuario.VrLatitude = posicoes.Last().VrLatitude;
            usuario.VrLongitude = posicoes.Last().VrLongitude;

            foreach (Turba.DAO.Ajax.LocalizacaoUsuario posicao in posicoes)
            {
                Turba.DAO.LocalizacaoUsuario_Tb loc = new DAO.LocalizacaoUsuario_Tb();
                //loc.IdUsuario = posicao.IdUsuario;
                //loc.DtCriacao = DateTime.Now;
                loc.DtCriacao = Convert.ToDateTime(posicao.StrDtCriacao);
                loc.IdLocalizacaoTrecho = idTrecho;
                loc.VrLatitude = posicao.VrLatitude;
                loc.VrLongitude = posicao.VrLongitude;
                loc.VrAccuracy = posicao.VrAccuracy;
                usuario.LocalizacaoUsuario_Tb.Add(loc);
                //Gravar(loc);
            }
            Gravar(usuario);
        }

        public Usuario_Tb GetByHashMobile(string hashMobile)
        {
            return this.Context.Usuario_Tb.Where(p => p.DsHashMobile == hashMobile)
                .FirstOrDefault();
        }

        public void UpdateDtExpiracao(string hashLoginMobile)
        {
            Usuario_Tb usuarioTb = GetByHashMobile(hashLoginMobile);
            if (usuarioTb != null)
            {
                try
                {
                    usuarioTb.DtExpiracaoLoginMobile = DateTime.Now.AddHours(Constantes.AppSettings.TempoValidadeLoginMobile);
                    Gravar(usuarioTb);
                }
                catch { }
            }
        }

        public string LoginMobile(string email, string senha)
        {
            Usuario_Tb usuarioTb = GetByEmail(email, TipoLogin.Turba);
            if (usuarioTb == null)
            {
                throw new Exception("Usuário não encontrado com o e-mail fornecido.");
            }
            if (usuarioTb.DsSenha == Utilitarios.Utilitario.GerarCriptografiaNaoReversivel(senha))
            {
                usuarioTb.DsHashMobile = Guid.NewGuid().ToString("N");
                usuarioTb.DtExpiracaoLoginMobile = DateTime.Now.AddHours(Constantes.AppSettings.TempoValidadeLoginMobile);
                Gravar(usuarioTb);
                return usuarioTb.DsHashMobile;
            }
            else
            {
                throw new Exception("Senha inválida.");
            }
        }

        public IList<UsuarioCompleto> GetUsuariosOnline(int idMeuUsuario)
        {
            Usuario_Tb eu = GetById(idMeuUsuario);
            var query = this.Context.Usuario_Tb.AsQueryable();
            UsuarioPolitico_Tb up = null;
            if (eu.FlTipoUsuario == "V")
            {
                up = CriarObjetoNoMesmoContexto<BLL.Cadastro.BLLUsuarioPolitico>().GetByIdUsuario(idMeuUsuario);
                //Busca apenas os assessores
                query = query
                    .Where(p => p.IdUsuario != idMeuUsuario && p.IdUsuarioPoliticoAssessor.Value == up.IdUsuarioPolitico);
            }
            else
            {
                //Verifico de quem sou assessor
                if (eu.IdUsuarioPoliticoAssessor != null)
                {
                    up = CriarObjetoNoMesmoContexto<BLL.Cadastro.BLLUsuarioPolitico>().GetById(eu.IdUsuarioPoliticoAssessor.Value);
                    query = query
                        .Where(p => (p.IdUsuario != idMeuUsuario && p.IdUsuarioPoliticoAssessor == eu.IdUsuarioPoliticoAssessor) || p.IdUsuario == up.IdUsuario);
                }
            }
            IList<UsuarioCompleto> usuariosOnline = query
                .OrderByDescending(p => p.DtUltimoAcesso)
                .ThenByDescending(p => p.DsNome)
                .Select(p => new UsuarioCompleto()
            {
                IdUsuario = p.IdUsuario,
                DsNome = p.DsNome,
                DtUltimoAcesso = p.DtUltimoAcesso == null ? DateTime.Now : p.DtUltimoAcesso.Value
            })
            .ToList();

            foreach (UsuarioCompleto usuario in usuariosOnline)
                usuario.IsOnline = (DateTime.Now - usuario.DtUltimoAcesso).TotalMinutes <= 5;

            return usuariosOnline
                .OrderBy(p => p.IsOnline ? 0 : 1)
                .ThenBy(p => p.DsNome)
                .ThenBy(p => p.DtUltimoAcesso)
                .ToList();
        }

        public Usuario_Tb CadastrarAssessor(int idUsuarioPolitico, string apelido, string cdUf, string cep, string complemento,
            string cpf, DateTime? dtNascimento, string email, string endereco, int? idBairro, int? idCidade,
            string nome, string numero, string rg, string senha, string telefone)
        {
            int idUsuarioDoPolitico = CriarObjetoNoMesmoContexto<BLL.Cadastro.BLLUsuarioPolitico>().GetById(idUsuarioPolitico).IdUsuario;
            Usuario_Tb usuarioAssessor = CadastrarUsuario(idUsuarioDoPolitico, apelido, cdUf, cep, complemento, cpf, dtNascimento, email, endereco, idBairro, idCidade, nome, numero, rg, senha, telefone);
            usuarioAssessor.IdUsuarioPoliticoAssessor = idUsuarioPolitico;
            usuarioAssessor.FlTipoUsuario = "S";
            Gravar(usuarioAssessor);
            return usuarioAssessor;
        }

        public Usuario_Tb CadastrarUsuario(int? idUsuarioCadastro, string apelido, string cdUf, string cep, string complemento,
            string cpf, DateTime? dtNascimento, string email, string endereco, int? idBairro, int? idCidade,
            string nome, string numero, string rg, string senha, string telefone)
        {
            cpf = cpf.Replace(".", "").Replace("-", "");
            if (GetByCPF(cpf) != null)
                throw new Exception("CPF já em utilização no sistema.");
            if (GetByEmail(email, TipoLogin.Turba) != null)
                throw new Exception("E-mail já em utilização no sistema.");
            Usuario_Tb novoUsuario = new Usuario_Tb()
            {
                DsApelido = apelido,
                CdUF = cdUf,
                NrCep = cep,
                DsComplemento = complemento,
                NrCPF = cpf,
                DtNascimento = dtNascimento,
                DsEmail = email,
                DsLogradouro = endereco + " " + numero,
                IdBairro = idBairro,
                IdCidade = idCidade,
                DsNome = nome,
                NrRG = rg,
                DsSenha = senha,
                DsTelefone = telefone.Replace("(", "").Replace(")", "").Replace(" ", "").Replace("-", ""),
                IdUsuarioCadastro = (idUsuarioCadastro == null ? 1 : idUsuarioCadastro.Value),
                DtCadastro = DateTime.Now,
                FlEmailConfirmado = true,
                FlAceiteRegulamento = true,
                FlTipoLogin = (short)Turba.BLL.Autenticacao.TipoLogin.Turba,
                FlTipoUsuario = "C",
                FlFormularioPreenchido = false
            };
            Gravar(novoUsuario);
            return novoUsuario;
        }

        public IList<UsuarioCompleto> GetAssessores(int idUsuarioPolitico)
        {
            IList<Usuario_Tb> usuarios = this.Context.Usuario_Tb
                .Where(usuario => usuario.FlTipoUsuario == "S" && usuario.IdUsuarioPoliticoAssessor != null && usuario.IdUsuarioPoliticoAssessor.Value == idUsuarioPolitico)
                .ToList();
            IList<UsuarioCompleto> uCompleto = new List<UsuarioCompleto>();
            foreach (Usuario_Tb usuario in usuarios)
            {
                uCompleto.Add(new UsuarioCompleto()
                {
                    DsEmail = usuario.DsEmail,
                    DsNome = usuario.DsNome,
                    IdUsuario = usuario.IdUsuario,
                    VrLatitude = usuario.VrLatitude,
                    VrLongitude = usuario.VrLongitude,
                    IdUsuarioPoliticoAssessor = usuario.IdUsuarioPoliticoAssessor,
                    FlPermiteLocalizacao = usuario.FlPermiteLocalizacao,
                    DsPathImagem = RecuperaCaminhoImagemUsuario(usuario),
                    DsUrlAmigavel = usuario.DsUrlAmigavel,
                    DsTelefone = !string.IsNullOrWhiteSpace(usuario.DsTelefone) ? usuario.DsTelefone : null
                });
            }
            return uCompleto;
        }

        public IList<Usuario_Tb> GetAllUsuariosAssessores(int? idUsuarioPolitico)
        {
            if (idUsuarioPolitico == null)
                return this.Context.Usuario_Tb.Where(p => p.FlTipoUsuario == "S" && p.IdUsuarioPoliticoAssessor != null).ToList();
            return this.Context.Usuario_Tb.Where(p => p.FlTipoUsuario == "S" && p.IdUsuarioPoliticoAssessor != null && p.IdUsuarioPoliticoAssessor.Value == idUsuarioPolitico.Value).ToList();
        }

        public int GetQuantityUsuariosAssessores(string dsNome, int? idUsuarioPolitico, OrdenacaoListagemAssessores ordem)
        {
            return GetQueryUsuariosAssessores(dsNome, idUsuarioPolitico, ordem).Count();
        }

        public IList<Usuario_Tb> GetUsuariosAssessores(string dsNome, int? idUsuarioPolitico, OrdenacaoListagemAssessores ordem, int skip, int take)
        {
            return GetQueryUsuariosAssessores(dsNome, idUsuarioPolitico, ordem).Skip(skip).Take(take).ToList();
        }

        private IEnumerable<Usuario_Tb> GetQueryUsuariosAssessores(string dsNome, int? idUsuarioPolitico, OrdenacaoListagemAssessores ordem)
        {
            var query = this.Context.Usuario_Tb.AsQueryable();

            query = query.Where(p => p.FlTipoUsuario == "S" && p.IdUsuarioPoliticoAssessor != null);

            if (!string.IsNullOrEmpty(dsNome))
                query = query.Where(p => p.DsNome.Trim().Contains(dsNome.Trim()));

            if (idUsuarioPolitico != null)
                query = query.Where(p => p.IdUsuarioPoliticoAssessor.Value == idUsuarioPolitico.Value);

            if (ordem == OrdenacaoListagemAssessores.Nenhum)
                return query.OrderBy(p => p.IdUsuario);

            Func<Usuario_Tb, object> paramOrdenacao = null;
            switch (ordem)
            {
                case OrdenacaoListagemAssessores.EmailC:
                case OrdenacaoListagemAssessores.EmailD:
                    paramOrdenacao = p => p.DsEmail;
                    break;
                case OrdenacaoListagemAssessores.IdC:
                case OrdenacaoListagemAssessores.IdD:
                    paramOrdenacao = p => p.IdUsuario;
                    break;
                case OrdenacaoListagemAssessores.NomeC:
                case OrdenacaoListagemAssessores.NomeD:
                    paramOrdenacao = p => p.DsNome;
                    break;
                case OrdenacaoListagemAssessores.VereadorC:
                case OrdenacaoListagemAssessores.VereadorD:
                    paramOrdenacao = p => p.UsuarioPolitico_Tb_Assessor.Usuario_Tb.DsNome;
                    break;
            }

            if (new OrdenacaoListagemAssessores[] { OrdenacaoListagemAssessores.EmailC, OrdenacaoListagemAssessores.IdC, OrdenacaoListagemAssessores.NomeC, OrdenacaoListagemAssessores.VereadorC }.Contains(ordem))
                return query.OrderBy(paramOrdenacao);
            return query.OrderByDescending(paramOrdenacao);

        }

        public void DeletarFoto(int idUsuario)
        {
            Turba.DAO.Usuario_Tb usuario = GetById(idUsuario);
            if (!string.IsNullOrWhiteSpace(usuario.DsPathImagem))
            {
                if (!usuario.DsPathImagem.ToLower().Contains("http"))
                {
                    System.IO.FileInfo fileInfo = new System.IO.FileInfo(System.Web.HttpContext.Current.Server.MapPath(usuario.DsPathImagem));
                    if (fileInfo.Exists)
                        fileInfo.Delete();
                }
                usuario.DsPathImagem = null;
                Gravar(usuario);
            }
        }

        /// <summary>
        /// Método para obter todas as contas de usuários
        /// </summary>
        /// <returns>Lista com os usuários</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public IList<Usuario_Tb> GetAll()
        {
            return Context.Usuario_Tb
                .OrderBy(usuario => usuario.DsNome)
                .ToList();
        }

        public IList<Usuario_Tb> GetAll(bool getNaoAtivos)
        {
            if (getNaoAtivos)
                return this.GetAll();
            else
                return this.Context.Usuario_Tb
                    .Where(p => p.DtDesativacao == null)
                    .OrderBy(p => p.DsNome)
                    .ToList();
        }

        public IList<UsuarioRankingHome> GetUsuarioAtivoPorLike(int idCidade)
        {
            var query = this.Context.Solicitacao_Tb
                .Join(this.Context.Usuario_Tb, p => p.IdUsuarioSolicitante, p => p.IdUsuario, (solicitacaoTb, usuarioTb) => new { solicitacaoTb, usuarioTb })
                .Where(p => p.solicitacaoTb.IdStatusSolicitacao != 5 && p.solicitacaoTb.IdCidade == idCidade)
                .GroupBy(p => p.usuarioTb)
                .OrderByDescending(p => p.Sum(pSum => pSum.solicitacaoTb.QtLikes))
                .Select(p => new UsuarioRankingHome() { DsNome = p.Key.DsNome, QtdCurtirSolicitacoes = p.Sum(pSum => pSum.solicitacaoTb.QtLikes), DsBairro = p.Key.Bairro_Tb3.DsNome, DsCidade = p.Key.Cidade_Tb3.DsNome, DsPathImagem = p.Key.DsPathImagem, DsUrlAmigavel = p.Key.DsUrlAmigavel, IdUsuario = p.Key.IdUsuario })
                .Take(5);

            return query.ToList();
        }

        public IList<Usuario_Tb> GetPoliticosComFiltro(string nome, int take)
        {
            return Context.Usuario_Tb.Where(p => p.DsNome.ToLower().StartsWith(nome.ToLower()) && p.DtCadastro != null && p.FlTipoUsuario == "C").Take(take).ToList();
        }

        public IList<UsuarioPolitico_Tb> GetPoliticosComFiltro(string strBusca, int? idCidade, string CdUF, OrdenacaoUsuarioPolitico ordem, int skip, int take)
        {
            return GetQueryComFiltrosPolitico(strBusca, idCidade, CdUF, ordem).Skip(skip).Take(take).ToList();
        }

        public int GetQuantityPoliticoComFiltro(string strBusca, int? idCidade, string CdUF, OrdenacaoUsuarioPolitico ordem)
        {
            return GetQueryComFiltrosPolitico(strBusca, idCidade, CdUF, ordem).Count();
        }

        private IEnumerable<UsuarioPolitico_Tb> GetQueryComFiltrosPolitico(string strBusca, int? idCidade, string CdUF, OrdenacaoUsuarioPolitico ordem)
        {
            var query = Context.UsuarioPolitico_Tb.AsQueryable();

            if (!string.IsNullOrEmpty(strBusca))
            {
                query = query.Where(p => p.Usuario_Tb.DsNome.Contains(strBusca) && p.Usuario_Tb.IdUsuario == Convert.ToInt32(strBusca));
            }

            if (idCidade != null)
            {
                query = query.Where(p => p.Usuario_Tb.IdCidade == idCidade);
            }

            if (!string.IsNullOrEmpty(CdUF))
            {
                query = query.Where(p => p.Usuario_Tb.CdUF == CdUF);
            }

            if (ordem == OrdenacaoUsuarioPolitico.Nenhum)
                return query;

            Func<UsuarioPolitico_Tb, object> paramOrdenacao = null;

            switch (ordem)
            {
                case OrdenacaoUsuarioPolitico.IdC:
                case OrdenacaoUsuarioPolitico.IdD:
                    paramOrdenacao = p => p.Usuario_Tb.IdUsuario;
                    break;
                case OrdenacaoUsuarioPolitico.CidadeC:
                case OrdenacaoUsuarioPolitico.CidadeD:
                    paramOrdenacao = p => p.Usuario_Tb.IdCidade;
                    break;
                case OrdenacaoUsuarioPolitico.EstadoC:
                case OrdenacaoUsuarioPolitico.EstadoD:
                    paramOrdenacao = p => p.Usuario_Tb.CdUF;
                    break;
                case OrdenacaoUsuarioPolitico.NomeC:
                case OrdenacaoUsuarioPolitico.NomeD:
                    paramOrdenacao = p => p.Usuario_Tb.DsNome;
                    break;
                case OrdenacaoUsuarioPolitico.DtCadastroC:
                case OrdenacaoUsuarioPolitico.DtCadastroD:
                    paramOrdenacao = p => p.Usuario_Tb.DtCadastro;
                    break;
                case OrdenacaoUsuarioPolitico.PartidoC:
                case OrdenacaoUsuarioPolitico.PartidoD:
                    paramOrdenacao = p => p.IdPartidoPolitico;
                    break;
            }

            if (new OrdenacaoUsuarioPolitico[] { OrdenacaoUsuarioPolitico.CidadeC,
                                                 OrdenacaoUsuarioPolitico.EstadoC,
                                                 OrdenacaoUsuarioPolitico.IdC, 
                                                 OrdenacaoUsuarioPolitico.NomeC, 
                                                 OrdenacaoUsuarioPolitico.DtCadastroC,
                                                 OrdenacaoUsuarioPolitico.PartidoC}.Contains(ordem))
            {
                return query.OrderBy(paramOrdenacao);
            }
            return query.OrderByDescending(paramOrdenacao);

        }

        public IList<Usuario_Tb> GetUsuariosFiltro(string strBusca, int? idCidade, string CdUF, DateTime? de, DateTime? ate, string tipoUsuario, OrdenacaoUsuario ordem, int skip, int take)
        {
            return GetQueryComFiltros(strBusca, idCidade, CdUF, de, ate, tipoUsuario, ordem).Skip(skip).Take(take).ToList();
        }

        public int GetQuantityComFiltros(string strBusca, int? idCidade, string CdUF, DateTime? de, DateTime? ate, string tipoUsuario)
        {
            return GetQueryComFiltros(strBusca, idCidade, CdUF, de, ate, tipoUsuario, OrdenacaoUsuario.Nenhum).Count();
        }

        private IEnumerable<Usuario_Tb> GetQueryComFiltros(string strBusca, int? idCidade, string CdUF, DateTime? de, DateTime? ate, string tipoUsuario, OrdenacaoUsuario ordem)
        {
            var query = Context.Usuario_Tb.AsQueryable().Join(this.Context.Cidade_Tb, p => p.IdCidade, p => p.IdCidade, (Usuario_Tb, Cidade_Tb) => new UsuarioSelect() { Usuario_Tb = Usuario_Tb, Cidade_Tb = Cidade_Tb });

            if (!string.IsNullOrEmpty(strBusca))
                query = query.Where(p => (p.Usuario_Tb.DsNome.Contains(strBusca) || p.Usuario_Tb.DsEmail.Contains(strBusca) || p.Usuario_Tb.NrCPF.Contains(strBusca) || p.Usuario_Tb.DsApelido.Contains(strBusca)));

            if (idCidade != null)
                query = query.Where(p => p.Usuario_Tb.IdCidade == idCidade.Value);

            if (!string.IsNullOrEmpty(CdUF))
                query = query.Where(p => p.Cidade_Tb.CdUF == CdUF);

            if (de != null)
                query = query.Where(p => p.Usuario_Tb.DtCadastro >= de.Value);

            if (ate != null)
                query = query.Where(p => p.Usuario_Tb.DtCadastro <= ate.Value);

            if (tipoUsuario != null)
                query = query.Where(p => p.Usuario_Tb.FlTipoUsuario == tipoUsuario);

            if (ordem == OrdenacaoUsuario.Nenhum)
                return query.Select(p => p.Usuario_Tb);

            Func<UsuarioSelect, object> paramOrdenacao = null;
            switch (ordem)
            {
                case OrdenacaoUsuario.IdC:
                case OrdenacaoUsuario.IdD:
                    paramOrdenacao = p => p.Usuario_Tb.IdUsuario;
                    break;
                case OrdenacaoUsuario.CidadeC:
                case OrdenacaoUsuario.CidadeD:
                    paramOrdenacao = p => p.Cidade_Tb.DsNome;
                    break;
                case OrdenacaoUsuario.DtCadastroC:
                case OrdenacaoUsuario.DtCadastroD:
                    paramOrdenacao = p => p.Usuario_Tb.DtCadastro;
                    break;
                case OrdenacaoUsuario.EmailC:
                case OrdenacaoUsuario.EmailD:
                    paramOrdenacao = p => p.Usuario_Tb.DsEmail;
                    break;
                case OrdenacaoUsuario.EstadoC:
                case OrdenacaoUsuario.EstadoD:
                    paramOrdenacao = p => p.Cidade_Tb.UF_Tb.DsUF;
                    break;
                case OrdenacaoUsuario.NomeApelidoC:
                case OrdenacaoUsuario.NomeApelidoD:
                    paramOrdenacao = p => p.Usuario_Tb.DsNome;
                    break;
                case OrdenacaoUsuario.TipoLoginC:
                case OrdenacaoUsuario.TipoLoginD:
                    paramOrdenacao = p => p.Usuario_Tb.FlTipoUsuario;
                    break;
            }

            if (ordem == OrdenacaoUsuario.CidadeC || ordem == OrdenacaoUsuario.DtCadastroC || ordem == OrdenacaoUsuario.EmailC || ordem == OrdenacaoUsuario.EstadoC || ordem == OrdenacaoUsuario.IdC || ordem == OrdenacaoUsuario.NomeApelidoC || ordem == OrdenacaoUsuario.TipoLoginC)
                return query.OrderBy(paramOrdenacao).Select(p => p.Usuario_Tb);
            else
                return query.OrderByDescending(paramOrdenacao).Select(p => p.Usuario_Tb);
        }
        private class UsuarioSelect
        {
            public Usuario_Tb Usuario_Tb { get; set; }
            public Cidade_Tb Cidade_Tb { get; set; }
        }

        public Usuario_Tb GetByTokenAlteracaoEmail(string DsToken)
        {
            return Context.Usuario_Tb.AsQueryable().Where(p => p.DsTokenAlteracaoEmail == DsToken).First();
        }

        /// <summary>
        /// Método para obter todas as contas de usuários ativos
        /// </summary>
        /// <returns>Lista com os usuários</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public IList<Usuario_Tb> ObterAtivos()
        {
            return Context.Usuario_Tb
                .Where(usuario => usuario.DtDesativacao == null)
                .OrderBy(usuario => usuario.DsNome)
                .ToList();
        }

        public bool IsPrefeitura(int idUsuario)
        {
            return Context.UsuarioPrefeitura_Tb.Where(p => p.IdUsuario == idUsuario).Count() > 0;
        }

        /// <summary>
        /// Método para obter a quantidade de usuários ativos
        /// </summary>
        /// <returns>Número de usuários ativos</returns>
        /// Criado por William Johnson dos Santos Okano em 14/02/2013
        public int GetQuantityAtivos()
        {
            return Context.Usuario_Tb
                  .Where(usuario => usuario.DtDesativacao == null)
                  .Count();
        }

        /// <summary>
        /// Método para obter os usuários através do email
        /// </summary>
        /// <param name="email">Email do usuário</param>
        /// <returns>Variável com o registro do usuário encontrado</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public Usuario_Tb GetByEmail(string email, TipoLogin tipoLogin)
        {
            int iTipoLogin = (int)tipoLogin;
            return Context.Usuario_Tb
                .Where(usuario => usuario.DsEmail == email && usuario.FlTipoLogin == iTipoLogin)
                .FirstOrDefault();
        }

        /// <summary>
        /// Método para obter os usuários através do id do Facebook
        /// </summary>
        /// <param name="email">ID do Facebook do usuário</param>
        /// <returns>Variável com o registro do usuário encontrado</returns>
        /// Criado por Alan Lopes Melo em 09/09/2012
        private Usuario_Tb GetByIdFacebook(string idFacebook)
        {
            return Context.Usuario_Tb
                .Where(usuario => usuario.IdFacebook == idFacebook)
                .FirstOrDefault();
        }

        /// <summary>
        /// Método para obter os usuários através do id do Google Account
        /// </summary>
        /// <param name="email">ID do Google Account do usuário</param>
        /// <returns>Variável com o registro do usuário encontrado</returns>
        /// Criado por Alan Lopes Melo em 09/09/2012
        private Usuario_Tb GetByIdGoogleAccounts(string idGoogleAccount)
        {
            return Context.Usuario_Tb
                .Where(usuario => usuario.IdGoogleAccount == idGoogleAccount)
                .FirstOrDefault();
        }

        /// <summary>
        /// Método para obter os usuários através do nome
        /// </summary>
        /// <param name="nome">Valor para buscar nomes de usuários começados com</param>
        /// <returns>Variável com o registro do usuário encontrado</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public IList<Usuario_Tb> GetByName(string nome)
        {
            return Context.Usuario_Tb
                .Where(usuario => usuario.DsNome.ToUpper().StartsWith(nome.Trim().ToUpper()))
                .OrderBy(usuario => usuario.DsNome)
                .ToList();
        }

        /// <summary>
        /// Método para obter os usuários através do CPF
        /// </summary>
        /// <param name="cpf">CPF do usuário</param>
        /// <returns>Variável com o registro do usuário encontrado</returns>
        /// Criado por Nadson Luiz em 27/08/2012
        public Usuario_Tb GetByCPF(string cpf)
        {
            return Context.Usuario_Tb
                .Where(usuario => usuario.NrCPF == cpf)
                .FirstOrDefault();
        }

        /// <summary>
        /// Retorna a lista de usuário de acordo com o nome e indicador de ativo informado.
        /// </summary>
        /// <param name="dsNome">Nome do usuário</param>
        /// <param name="idTipoUsuario">Identificador do tipo de usuário, -1 para todos.</param>
        /// <param name="ativo">Indicador se devem ser retornados todos os registros, somente os ativos, ou somente os inativos.</param>
        /// <returns>Lista de usuário</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public IList<Usuario_Tb> GetByParameter(string dsNome, int idTipoUsuario, bool? ativo)
        {
            IQueryable<Usuario_Tb> query = Context.Usuario_Tb.AsQueryable();

            if (!string.IsNullOrWhiteSpace(dsNome))
                query = query.Where(usuario => usuario.DsNome.ToUpper().StartsWith(dsNome.ToUpper()));

            //if (idTipoUsuario != -1)
            //    query = query.Where(usuario => usuario.IdTipoUsuario == idTipoUsuario);

            if (ativo != null)
                query = query.Where(usuario => (usuario.DtDesativacao == null) == ativo);

            query = query.OrderBy(usuario => usuario.DsNome);

            return query.ToList();
        }

        public override void Add(Usuario_Tb pEntity, bool? flagAtivo)
        {
            if (pEntity.DsSenha != null)
                pEntity.DsSenha = Utilitarios.Utilitario.GerarCriptografiaNaoReversivel(pEntity.DsSenha);
            pEntity.DtUltimaAlteracaoSenha = DateTime.Now;
            pEntity.QtAcesso = 0;
            pEntity.DtUltimoAcesso = DateTime.Now;

            base.Add(pEntity, flagAtivo);

            if (pEntity.FlTipoLogin == (short)Turba.BLL.Autenticacao.TipoLogin.Turba)
            {
                EnviarValidacaoEmail(pEntity, false);
                if (!Turba.BLL.Constantes.AppSettings.UtilizarValidacaoPorEmail)
                    if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null) //If adicionado, pois foi adicionado um usuário por outro que já estava logado, portanto não força login
                        this.Login(pEntity);
            }
            else if (pEntity.FlTipoLogin == (short)Turba.BLL.Autenticacao.TipoLogin.Facebook)
                this.Login(pEntity);
        }

        public override void Update(Usuario_Tb pEntity, bool? flagAtivo)
        {
            Usuario_Tb usuarioAntigoTb = new BLLUsuarioPersistencia().GetById(pEntity.IdUsuario);
            if ((usuarioAntigoTb.FlReceberEmailInteresse == null || !usuarioAntigoTb.FlReceberEmailInteresse.Value) && pEntity.FlReceberEmailInteresse != null && pEntity.FlReceberEmailInteresse.Value)
            {
                if (pEntity.FlPeriodicidadeEnvioEmail == "D")
                    pEntity.DtProximoEnvioAreaInteresse = DateTime.Now.Date.AddDays(1);
                else if (pEntity.FlPeriodicidadeEnvioEmail == "S")
                    pEntity.DtProximoEnvioAreaInteresse = DateTime.Now.Date.AddDays(7);
                else if (pEntity.FlPeriodicidadeEnvioEmail == "Q")
                    pEntity.DtProximoEnvioAreaInteresse = DateTime.Now.Date.AddDays(15);
                else
                    throw new Exception("Tipo de Periodicidade para envio de solicitações da área de interesse \"" + pEntity.FlPeriodicidadeEnvioEmail + "\" não implementado.");
            }
            else if (usuarioAntigoTb.FlReceberEmailInteresse != null && usuarioAntigoTb.FlReceberEmailInteresse.Value && (pEntity.FlReceberEmailInteresse == null || !pEntity.FlReceberEmailInteresse.Value))
                pEntity.DtProximoEnvioAreaInteresse = null;

            if ((pEntity.FlPeriodicidadeEnvioEmail != usuarioAntigoTb.FlPeriodicidadeEnvioEmail) || ((usuarioAntigoTb.FlReceberEmailInteresse == null || !usuarioAntigoTb.FlReceberEmailInteresse.Value) && pEntity.FlReceberEmailInteresse != null && pEntity.FlReceberEmailInteresse.Value))
            {
                if (pEntity.DtUltimoEnvioAreaInteresse == null)
                    pEntity.DtUltimoEnvioAreaInteresse = DateTime.Now.Date;
                else
                {
                    if (pEntity.FlPeriodicidadeEnvioEmail == "D")
                    {
                        if (pEntity.DtUltimoEnvioAreaInteresse < DateTime.Now.Date.AddDays(-1))
                            pEntity.DtProximoEnvioAreaInteresse = DateTime.Now.Date.AddDays(-1);
                    }
                    else if (pEntity.FlPeriodicidadeEnvioEmail == "S")
                    {
                        if (pEntity.DtUltimoEnvioAreaInteresse < DateTime.Now.Date.AddDays(-7))
                            pEntity.DtProximoEnvioAreaInteresse = DateTime.Now.Date.AddDays(-7);
                    }
                    else if (pEntity.FlPeriodicidadeEnvioEmail == "Q")
                    {
                        if (pEntity.DtUltimoEnvioAreaInteresse < DateTime.Now.Date.AddDays(-15))
                            pEntity.DtProximoEnvioAreaInteresse = DateTime.Now.Date.AddDays(-15);
                    }
                }
            }

            base.Update(pEntity, flagAtivo);
        }

        /// <summary>
        /// Este método, além de gravar convencionalmente, ele dispara um e-mail para alteração caso o e-mail novo seja diferente do antigo
        /// </summary>
        /// <param name="pEntity"></param>
        /// <param name="senha"></param>
        /// <param name="dsPathImagem"></param>
        /// <param name="dadosCrop"></param>
        /// <param name="novoEmail"></param>
        public void Gravar(Usuario_Tb pEntity, string senha, string dsPathImagem, Imagem_Crop dadosCrop, string novoEmail)
        {
            //Verifico se os e-mails são diferentes
            if (pEntity.DsEmail != novoEmail)
            {
                //Verifico se o novo e-mail é um e-mail válido!
                if (!Turba.BLL.Utilitarios.Validacao.ValidarEmail(novoEmail))
                {
                    throw new Exception("Este e-mail não é válido!");
                }
                else
                {
                    pEntity.DsEmailAlteracao = novoEmail;
                    pEntity.DtAlteracaoEmail = DateTime.Now;
                    pEntity.DsTokenAlteracaoEmail = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");
                    Gravar(pEntity, senha, dsPathImagem, dadosCrop);

                    Turba.SessionController.UsuarioSession.IdUsuario = Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
                    Turba.BLL.Utilitarios.Email email = new Turba.BLL.Utilitarios.Email();
                    email.TemplateBody = "Template/EmailAlteracaoEmail.aspx";
                    email.To = new List<string>() { novoEmail };
                    email.Subject = "Confirmação de alteração de e-mail";
                    email.EnviaEmail();
                }
            }
            Gravar(pEntity, senha, dsPathImagem, dadosCrop);
        }

        public void Gravar(Usuario_Tb pEntity, string senha, string dsPathImagem, Imagem_Crop dadosCrop)
        {
            if (!string.IsNullOrEmpty(senha))
                pEntity.DsSenha = Utilitarios.Utilitario.GerarCriptografiaNaoReversivel(senha);

            pEntity.DtUltimaAlteracaoSenha = DateTime.Now;
            pEntity.QtAcesso = pEntity.QtAcesso++;
            pEntity.DtUltimoAcesso = DateTime.Now;

            if (!string.IsNullOrEmpty(dsPathImagem))
            {
                string arquivoTemporario = System.Web.HttpContext.Current.Server.MapPath(pEntity.DsPathImagem);

                System.IO.FileInfo file = new System.IO.FileInfo(arquivoTemporario);

                if (file.Exists)
                {
                    string diretorio = string.Format(System.Web.HttpContext.Current.Server.MapPath(Turba.BLL.Constantes.AppSettings.DiretorioImagensUsuario), pEntity.IdUsuario);

                    System.IO.DirectoryInfo dirInfo = new System.IO.DirectoryInfo(diretorio);

                    if (!dirInfo.Exists)
                        dirInfo.Create();

                    string novoArquivo140_140 = string.Format(diretorio + "thumb_140x140_user_" + pEntity.IdUsuario + file.Extension);

                    if (dadosCrop != null && !string.IsNullOrWhiteSpace(dadosCrop.X1) && !string.IsNullOrWhiteSpace(dadosCrop.Y1) && !string.IsNullOrWhiteSpace(dadosCrop.X2) && !string.IsNullOrWhiteSpace(dadosCrop.Y2) && !string.IsNullOrWhiteSpace(dadosCrop.ImgHeight))
                        Utilitarios.GeraThumb.GerarCropDaImagem(arquivoTemporario, novoArquivo140_140, 140, 140, Convert.ToInt32(dadosCrop.X1), Convert.ToInt32(dadosCrop.Y1), Convert.ToInt32(dadosCrop.X2), Convert.ToInt32(dadosCrop.Y2), Convert.ToInt32(dadosCrop.ImgHeight));
                    else
                    {
                        using (var imagem = Image.FromFile(arquivoTemporario))
                        {
                            byte[] byteArray = new Utilitarios.GeraThumb().GerarThumbsDaImagem(imagem, 140, 140);
                            System.IO.StreamWriter sw = new System.IO.StreamWriter(novoArquivo140_140, false);
                            sw.BaseStream.Write(byteArray, 0, byteArray.Length);
                            sw.Close();
                            sw.Dispose();
                            sw = null;
                        }
                    }

                    pEntity.DsPathImagem = "thumb_140x140_user_" + pEntity.IdUsuario + file.Extension;

                    string novoArquivo50_50 = string.Format(diretorio + "thumb_50x50_user_" + pEntity.IdUsuario + file.Extension);

                    using (var imagem = Image.FromFile(novoArquivo140_140))
                    {
                        byte[] byteArray = new Utilitarios.GeraThumb().GerarThumbsDaImagem(imagem, 50, 50);
                        System.IO.StreamWriter sw = new System.IO.StreamWriter(novoArquivo50_50, false);
                        sw.BaseStream.Write(byteArray, 0, byteArray.Length);
                        sw.Close();
                        sw.Dispose();
                        sw = null;
                    }

                    new System.IO.FileInfo(arquivoTemporario).Delete();
                }
            }

            base.Gravar(pEntity);
        }

        public bool ConfirmarEmail(string email, string codigo)
        {
            Turba.DAO.Usuario_Tb usuarioTb = this.GetByEmail(email, TipoLogin.Turba);
            if (usuarioTb == null)
                return false; //O e-mail não foi localizado

            if (usuarioTb.DsHashConfirmacaoEmail != codigo)
                return false; //O código de confirmação informado é diferente do código existente

            usuarioTb.DsHashConfirmacaoEmail = null;
            usuarioTb.FlEmailConfirmado = true;
            this.Gravar(usuarioTb);

            if (usuarioTb.DtDesativacao == null)
                Login(usuarioTb);

            return true; //Sucesso
        }

        public bool EnviarValidacaoEmail(string email)
        {
            Turba.DAO.Usuario_Tb usuarioTb = this.GetByEmail(email, TipoLogin.Turba);
            if (usuarioTb == null)
                return false; //E-mail não encontrado

            this.EnviarValidacaoEmail(usuarioTb, true);

            return true; //Sucesso
        }

        private void EnviarValidacaoEmail(Usuario_Tb pEntity, bool throwException)
        {
            pEntity.DsHashConfirmacaoEmail = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");
            base.Update(pEntity);

            BLL.Utilitarios.Email email = new Utilitarios.Email();
            email.Subject = Resources.AutenticacaoResource.AssuntoEmailValidacao;
            email.To.Add(pEntity.DsEmail);
            email.TemplateBody = Resources.AutenticacaoResource.TemplateEmailValidacao;
            Turba.SessionController.CadastrarSession.NomeUsuario = pEntity.DsNome;
            Turba.SessionController.CadastrarSession.HashValidacaoEmail = pEntity.DsHashConfirmacaoEmail;
            Turba.SessionController.CadastrarSession.EmailEnvio = pEntity.DsEmail;
            try
            {
                email.EnviaEmail();
            }
            catch (Exception ex)
            {
                if (throwException)
                    throw ex;
                else
                    BLL.Utilitarios.LogException.GravaLogException(ex);
            }
            Turba.SessionController.CadastrarSession.ClearSession();
        }

        public static int Login(string email, string senha)
        {
            if (System.Web.HttpContext.Current == null)
                throw new Exception("Método de login deve ser utilizado por aplicações web.");

            if (string.IsNullOrWhiteSpace(email))
                return 1;
            if (string.IsNullOrWhiteSpace(senha))
                return 1;

            BLLUsuarioPersistencia bllUsuario = new BLLUsuarioPersistencia();

            var result = bllUsuario.GetByEmail(email, TipoLogin.Turba);
            if (result == null)
                return 1;

            if (result.DtDesativacao != null)
                return 1;

            if (Turba.BLL.Constantes.AppSettings.UtilizarValidacaoPorEmail && result.FlEmailConfirmado == false)
                return 5;

            DateTime tempoDeCadastro = result.DtCadastro.Value.AddDays(10);
            if (!Turba.BLL.Constantes.AppSettings.UtilizarValidacaoPorEmail && DateTime.Now > tempoDeCadastro && (result.FlEmailConfirmado == null || result.FlEmailConfirmado.Value == false))
            {
                return 55;
            }

            senha = Utilitarios.Utilitario.GerarCriptografiaNaoReversivel(senha);

            if (senha != result.DsSenha)
                return 1;

            bllUsuario.Login(result);

            return 0;
        }

        public static void TryAutoLogin()
        {
            if (System.Web.HttpContext.Current != null)
            {
                if (System.Web.HttpContext.Current.Request.Cookies["login"] != null)
                {
                    try
                    {
                        System.Web.HttpCookie cookie = System.Web.HttpContext.Current.Request.Cookies["login"];
                        Usuario_Tb usuario = null;
                        BLLUsuarioPersistencia bllUsuario = new BLLUsuarioPersistencia();
                        if (((Autenticacao.TipoLogin)Convert.ToInt16(cookie.Values["tipoLogin"])) == TipoLogin.Turba)
                            usuario = bllUsuario.GetById(Convert.ToInt32(cookie.Values["codigo"]));
                        else if (((Autenticacao.TipoLogin)Convert.ToInt16(cookie.Values["tipoLogin"])) == TipoLogin.Facebook)
                            usuario = bllUsuario.GetByIdFacebook(cookie.Values["codigo"]);
                        else if (((Autenticacao.TipoLogin)Convert.ToInt16(cookie.Values["tipoLogin"])) == TipoLogin.GoogleAccount)
                            usuario = bllUsuario.GetByIdGoogleAccounts(cookie.Values["codigo"]);

                        if (usuario != null && usuario.DtDesativacao == null && (usuario.FlTipoLogin != null) && (Convert.ToInt16(cookie.Values["tipoLogin"]) == usuario.FlTipoLogin.Value && cookie.Values["hash"] == usuario.DsHash))
                        {
                            Usuario.CriarUsuario(usuario, usuario.DtUltimoAcesso, usuario.QtAcesso.Value);
                            usuario.DtUltimoAcesso = DateTime.Now;
                            bllUsuario.Update(usuario);
                        }
                    }
                    catch (Exception ex)
                    {
                        if (ex.GetType() != typeof(System.Data.ObjectNotFoundException))
                        {
                            Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
                        }

                    }
                }
            }
        }

        public void LoginByEmailPrefeituraSolicitacao(int idSolicitacao, string dsCodigoValidacao)
        {

            Usuario_Tb user = this.CriarObjetoNoMesmoContexto<BLL.Solicitacao.BLLSolicitacao>().GetUsuarioPrefeituraSolicitacao(idSolicitacao);
            if (user != null)
                this.Login(user);
        }

        public void LoginByEmailApoioPolitico(int idSolicitacao, string dsCodigoValidacao)
        {
            try
            {
                Solicitacao_Tb solicitacaoTb = this.CriarObjetoNoMesmoContexto<BLL.Solicitacao.BLLSolicitacao>().GetById(idSolicitacao);
                if (solicitacaoTb.DsHashPolitico != null)
                {
                    if (solicitacaoTb.DsHashPolitico == dsCodigoValidacao)
                    {
                        if (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario != solicitacaoTb.UsuarioPolitico_Tb.IdUsuario)
                        {
                            Usuario_Tb user = this.GetById(solicitacaoTb.UsuarioPolitico_Tb.Usuario_Tb.IdUsuario);
                            if (user != null)
                                this.Login(user);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            }
        }

        public void LoginByEmailRespostaPrefeitura(int idSolicitacao, string dsCodigoValidacao)
        {
            try
            {
                Solicitacao_Tb solicitacaoTb = this.CriarObjetoNoMesmoContexto<BLL.Solicitacao.BLLSolicitacao>().GetById(idSolicitacao);

                if (solicitacaoTb.DsHashAvaliacaoUsuario == dsCodigoValidacao && (Turba.BLL.Autenticacao.Usuario.UsuarioAtual == null || Turba.BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario != solicitacaoTb.IdUsuarioSolicitante))
                {
                    Usuario_Tb user = this.GetById(solicitacaoTb.IdUsuarioSolicitante.Value);
                    if (user != null)
                        this.Login(user);
                }
            }
            catch (Exception ex)
            {
                Turba.BLL.Utilitarios.LogException.GravaLogException(ex);
            }
        }

        private void Login(Usuario_Tb result)
        {
            DateTime? dtUltimoAcesso = result.DtUltimoAcesso;
            int? qtAcesso = result.QtAcesso;
            if (qtAcesso == null)
                qtAcesso = 0;

            result.DtUltimoAcesso = DateTime.Now;
            result.QtAcesso++;
            result.DsHash = Guid.NewGuid().ToString().Replace("{", "").Replace("}", "").Replace("-", "");
            if ((TipoLogin)result.FlTipoLogin == TipoLogin.Turba)
            {
                result.DtExpiracaoAcesso = DateTime.Now.AddMonths(1);
            }
            else if (result.DtExpiracaoAcesso < DateTime.Now)
            {
                result.DtExpiracaoAcesso = DateTime.Now.AddHours(1);
            }

            Update(result);

            BLL.Cadastro.BLLCidade.IdCidadeSelecionada = result.IdCidade.Value;

            Usuario.CriarUsuario(result, dtUltimoAcesso, qtAcesso.Value);
        }

        public static int LoginFacebook(int cidade, string code)
        {
            #region Verificar Facebook

            if (cidade == 0)
                cidade = BLL.Cadastro.BLLCidade.IdCidadeSelecionada;

            try
            {
                //VERIFICAR SE ID DO FACEBOOK TEM PERMISSÃO, OU SEJA, ACEITOU O APLICATIVO
                System.Net.HttpWebRequest webReq = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create("https://graph.facebook.com/oauth/access_token?client_id=" + Constantes.AppSettings.FacebookAppId + "&redirect_uri=" + Constantes.AppSettings.URLAcessoSite + "AccountCallback.htm&client_secret=" + Constantes.AppSettings.FacebookAppSecret + "&code=" + code);
                System.Net.HttpWebResponse webResp = (System.Net.HttpWebResponse)webReq.GetResponse();
                if (!webReq.HaveResponse || webResp.StatusCode != System.Net.HttpStatusCode.OK)
                    return 1;//Falha de comunicação com o Facebook ************************
                System.IO.Stream stream = webResp.GetResponseStream();
                string webRetorno = new System.IO.StreamReader(stream).ReadToEnd();
                stream.Close();

                webRetorno = System.Web.HttpUtility.UrlDecode(webRetorno);
                string access_token = webRetorno.Split('&').Where(p => p.ToLower().StartsWith("access_token")).Select(p => p.Split('=')[1]).First();
                int expires = webRetorno.Split('&').Where(p => p.ToLower().StartsWith("expires")).Select(p => Convert.ToInt32(p.Split('=')[1])).First();

                return ExecutarLoginFacebook(cidade, access_token, expires);
            }
            catch (Exception ex)
            {
                BLL.Utilitarios.LogException.GravaLogException(ex);
                return -1;//Falha de comunicação com o Facebook ************************
            }
            #endregion
        }

        private static int ExecutarLoginFacebook(int cidade, string access_token, int? expires)
        {
            System.Net.HttpWebRequest webReq = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create("https://graph.facebook.com/me?access_token=" + access_token + "&scope=email&fields=id,name,email,birthday,picture,verified,gender");
            System.Net.HttpWebResponse webResp = (System.Net.HttpWebResponse)webReq.GetResponse();
            if (!webReq.HaveResponse)
                return 1;//Falha de comunicação com o Facebook ************************
            System.IO.Stream stream = webResp.GetResponseStream();
            string webRetorno = new System.IO.StreamReader(stream).ReadToEnd();
            stream.Close();

            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            FacebookUser fbUser = serializer.Deserialize<FacebookUser>(webRetorno);
            
            if ((fbUser == null) || (String.IsNullOrWhiteSpace(fbUser.id)) || (String.IsNullOrWhiteSpace(fbUser.verified)))
                return 2;//Facebook não confirma a autenticação ************************


           //verificacao antiga de logado 
          //  if (string.IsNullOrWhiteSpace(fbUser.email))
          //      return 2;//Facebook não confirma a autenticação ************************

            Turba.DAO.Cidade_Tb cidadeTb = new Turba.BLL.Cadastro.BLLCidade().GetById(cidade);
            if (cidadeTb == null)
                return 3; //Falha no preenchimento dos dados do formulário

            BLLUsuarioPersistencia bllUsuario = new BLLUsuarioPersistencia();
            Usuario_Tb usuarioTb = bllUsuario.GetByIdFacebook(fbUser.id);
            if (usuarioTb == null)
            {
                usuarioTb = new Turba.DAO.Usuario_Tb()
                {
                    FlTipoUsuario = "C",
                    IdCidade = cidadeTb.IdCidade,
                    DsNome = fbUser.name,
                    DsEmail = (String.IsNullOrWhiteSpace(fbUser.email) ? "": fbUser.email),
                    IdFacebook = fbUser.id,
                    DsTokenAutenticacao = access_token,
                    DsPathImagem = ((fbUser.picture != null & fbUser.picture.data != null) ? fbUser.picture.data.url : null),
                    FlForcarAlterarSenha = false,
                    CdUF = cidadeTb.CdUF,
                    FlFormularioPreenchido = false,
                    DtAlteracao = DateTime.Now,
                    DtCadastro = DateTime.Now,
                    DtNascimento = ((!string.IsNullOrWhiteSpace(fbUser.birthday)) ? DateTime.Parse(fbUser.birthday, System.Globalization.CultureInfo.InvariantCulture) : (DateTime?)null),
                    DtUltimaAlteracaoSenha = DateTime.Now,
                    DtUltimoAcesso = DateTime.Now,
                    FlTipoLogin = (short)Turba.BLL.Autenticacao.TipoLogin.Facebook,
                    FlEmailConfirmado = Convert.ToBoolean(fbUser.verified),
                    CdSexo = (!string.IsNullOrEmpty(fbUser.gender) ? (fbUser.gender == "male" ? "M" : "F") : null)
                };
            }
            else
            {
                //usuarioTb.IdCidade = cidadeTb.IdCidade;
                usuarioTb.DsNome = fbUser.name;
                if (!string.IsNullOrWhiteSpace(fbUser.email))
                   usuarioTb.DsEmail = fbUser.email;
                usuarioTb.IdFacebook = fbUser.id;
                usuarioTb.DsTokenAutenticacao = access_token;
                usuarioTb.DsPathImagem = ((fbUser.picture != null & fbUser.picture.data != null) ? fbUser.picture.data.url : null);
                usuarioTb.CdUF = cidadeTb.CdUF;
                usuarioTb.DtAlteracao = DateTime.Now;
                if (!string.IsNullOrWhiteSpace(fbUser.birthday))
                   usuarioTb.DtNascimento = ((!string.IsNullOrWhiteSpace(fbUser.birthday)) ? DateTime.Parse(fbUser.birthday, System.Globalization.CultureInfo.InvariantCulture) : (DateTime?)null);
                usuarioTb.FlEmailConfirmado = Convert.ToBoolean(fbUser.verified);
                usuarioTb.CdSexo = (!string.IsNullOrEmpty(fbUser.gender) ? (fbUser.gender == "male" ? "M" : "F") : null);
            }

            if (expires != null)
                usuarioTb.DtExpiracaoAcesso = DateTime.Now.AddSeconds(expires.Value);

            bllUsuario.Gravar(usuarioTb);

            bllUsuario.Login(usuarioTb);

            return 0;
        }

        public override void Gravar(Usuario_Tb usuarioTb)
        {
            usuarioTb.NrCPF = (string.IsNullOrEmpty(usuarioTb.NrCPF) ? null : usuarioTb.NrCPF);
            base.Gravar(usuarioTb);
            usuarioTb.DsUrlAmigavel = Turba.BLL.Utilitarios.Formatar.GerarUrlAmigavel(usuarioTb);
            base.Gravar(usuarioTb);
        }

        public static int LoginGoogleAccounts(int cidade, string access_token)
        {
            #region Verificar Google Accounts
            if (cidade == 0)
                cidade = BLL.Cadastro.BLLCidade.IdCidadeSelecionada;
            try
            {
                //VERIFICAR SE ACCESS_TOKEN DO GOOGLE É VALIDO
                System.Net.HttpWebRequest webReq = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create("https://www.googleapis.com/oauth2/v1/tokeninfo?access_token=" + access_token);
                System.Net.HttpWebResponse webResp = (System.Net.HttpWebResponse)webReq.GetResponse();
                if (!webReq.HaveResponse)
                    return 1;//Falha de comunicação com o Facebook ************************
                System.IO.Stream stream = webResp.GetResponseStream();
                string webRetorno = new System.IO.StreamReader(stream).ReadToEnd();
                stream.Close();

                GoogleConfirmation googleConfirmation = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<GoogleConfirmation>(webRetorno);
                if (string.IsNullOrWhiteSpace(googleConfirmation.error) || googleConfirmation.audience != Turba.BLL.Constantes.AppSettings.GoogleClientID)
                {
                    //Pega as informações do Usuário
                    webReq = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create("https://www.googleapis.com/oauth2/v1/userinfo?access_token=" + access_token);
                    webResp = (System.Net.HttpWebResponse)webReq.GetResponse();
                    if (!webReq.HaveResponse)
                        return 1;//Falha de comunicação com o Facebook ************************
                    stream = webResp.GetResponseStream();
                    webRetorno = new System.IO.StreamReader(stream).ReadToEnd();
                    stream.Close();

                    GoogleUser googleUser = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<GoogleUser>(webRetorno);

                    Turba.DAO.Cidade_Tb cidadeTb = new Turba.BLL.Cadastro.BLLCidade().GetById(cidade);
                    if (cidadeTb == null)
                        return 3; //Falha no preenchimento dos dados do formulário

                    BLLUsuarioPersistencia bllUsuario = new BLLUsuarioPersistencia();
                    Usuario_Tb usuarioTb = bllUsuario.GetByIdGoogleAccounts(googleUser.id);
                    if (usuarioTb == null)
                    {
                        usuarioTb = new Turba.DAO.Usuario_Tb()
                        {
                            FlTipoUsuario = "C",
                            IdCidade = cidadeTb.IdCidade,
                            DsNome = googleUser.name,
                            DsEmail = googleUser.email,
                            IdGoogleAccount = googleUser.id,
                            DsTokenAutenticacao = access_token,
                            DsPathImagem = googleUser.picture,
                            FlForcarAlterarSenha = false,
                            CdUF = cidadeTb.CdUF,
                            FlFormularioPreenchido = false,
                            DtAlteracao = DateTime.Now,
                            DtCadastro = DateTime.Now,
                            DtUltimaAlteracaoSenha = DateTime.Now,
                            DtUltimoAcesso = DateTime.Now,
                            FlTipoLogin = (short)Turba.BLL.Autenticacao.TipoLogin.GoogleAccount,
                            FlEmailConfirmado = Convert.ToBoolean(googleUser.verified_email),
                            DtExpiracaoAcesso = DateTime.Now.AddSeconds(Convert.ToInt32(googleConfirmation.expires_in)),
                            CdSexo = (!string.IsNullOrEmpty(googleUser.gender) ? (googleUser.gender.ToLower() == "male" ? "M" : "F") : null)
                        };
                    }
                    else
                    {
                        //usuarioTb.IdCidade = cidadeTb.IdCidade;
                        usuarioTb.DsNome = googleUser.name;
                        usuarioTb.DsEmail = googleUser.email;
                        usuarioTb.IdGoogleAccount = googleUser.id;
                        usuarioTb.DsTokenAutenticacao = access_token;
                        usuarioTb.DsPathImagem = googleUser.picture;
                        usuarioTb.CdUF = cidadeTb.CdUF;
                        usuarioTb.DtAlteracao = DateTime.Now;
                        usuarioTb.FlEmailConfirmado = Convert.ToBoolean(googleUser.verified_email);
                        usuarioTb.DtExpiracaoAcesso = DateTime.Now.AddSeconds(Convert.ToInt32(googleConfirmation.expires_in));
                        usuarioTb.CdSexo = (!string.IsNullOrEmpty(googleUser.gender) ? (googleUser.gender.ToLower() == "male" ? "M" : "F") : null);
                    }
                    bllUsuario.Gravar(usuarioTb);

                    bllUsuario.Login(usuarioTb);

                    return 0;
                }
                else
                    return 1; //Google Não Cofirma o Token ************************

            }
            catch (Exception ex)
            {
                throw ex;
                //BLL.Utilitarios.LogException.GravaLogException(ex);
                //return -1;//Falha de comunicação com o Google ************************
            }
            #endregion
        }

        /// <summary>
        /// Método de alteração da senha do usuário logado
        /// </summary>
        /// <param name="senha">Senha atual para validação.</param>
        /// <param name="novaSenha">Nova senha a ser definida para o usuário</param>
        /// <returns>Mensagem de erro, caso exista.</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public string AlterarSenha(string senha, string novaSenha)
        {
            if (System.Web.HttpContext.Current == null)
                throw new Exception("Método de login deve ser utilizado por aplicações web.");

            if (BLL.Autenticacao.Usuario.UsuarioAtual == null)
                throw new Exception("Método de alteração de senha somente para usuário logados");

            if (string.IsNullOrWhiteSpace(senha))
                return Resources.AutenticacaoResource.SenhaVazia;
            if (string.IsNullOrWhiteSpace(novaSenha))
                return Resources.AutenticacaoResource.NovaSenhaVazia;
            if (novaSenha.Length < 8 || novaSenha.Where(param => char.IsLetter(param)).Count() <= 0 || novaSenha.Where(param => char.IsNumber(param)).Count() <= 0)
                return Resources.AutenticacaoResource.SenhaInvalida;

            var result = GetById(BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario);

            senha = Utilitarios.Utilitario.GerarCriptografiaNaoReversivel(senha);

            if (senha != result.DsSenha)
                return Resources.AutenticacaoResource.SenhaAntigaIncorreta;

            novaSenha = Utilitarios.Utilitario.GerarCriptografiaNaoReversivel(novaSenha);

            result.DsSenha = novaSenha;
            result.FlForcarAlterarSenha = false;
            Autenticacao.Usuario.UsuarioAtual.FlAlterarSenha = false;
            result.DtUltimaAlteracaoSenha = DateTime.Now;

            Update(result);

            return String.Empty;
        }

        public bool RecuperarSenha(string dsEmail)
        {
            if (!string.IsNullOrWhiteSpace(dsEmail))
            {
                Usuario_Tb usuarioTb = this.GetByEmail(dsEmail, TipoLogin.Turba);
                if (usuarioTb == null)
                    return false;

                string senha = GerarSenha();
                usuarioTb.DsSenha = Utilitarios.Utilitario.GerarCriptografiaNaoReversivel(senha);
                BLL.Utilitarios.Email email = new Utilitarios.Email();
                email.To.Add(dsEmail);
                email.TemplateBody = Resources.AutenticacaoResource.PathArquivoEmailRecuperarSenha;
                email.Subject = Resources.AutenticacaoResource.TituloEmailNovoUsuario;
                SessionController.UsuarioSession.IdUsuario = usuarioTb.IdUsuario;
                SessionController.UsuarioSession.Senha = senha;
                try
                {
                    email.EnviaEmail();
                    SessionController.UsuarioSession.ClearSession();
                    Update(usuarioTb);
                }
                catch (Exception ex)
                {
                    BLL.Utilitarios.LogException.GravaLogException(ex);
                    throw ex;
                }
                return true;
            }
            else
                throw new Exception(Resources.AutenticacaoResource.SemEmailCadastrado);
        }

        public static string RecuperaCaminhoImagemUsuario(Usuario_Tb pEntity)
        {
            if (string.IsNullOrWhiteSpace(pEntity.DsPathImagem))
                return Turba.BLL.Constantes.AppSettings.URLAcessoSite + "images/img-solicitante.png";
            if (pEntity.DsPathImagem.Trim().Contains("http")) //Facebook ou Google account
                return pEntity.DsPathImagem;
            return Turba.BLL.Constantes.AppSettings.URLAcessoSite + string.Format(Turba.BLL.Constantes.AppSettings.DiretorioImagensUsuario.Replace("~/", ""), pEntity.IdUsuario.ToString()) + pEntity.DsPathImagem;
        }

        public enum TipoAcessoDireto
        {
            ManutencaoOS,
            AreaClienteManutencaoOS,
        }

        public string GerarSenha()
        {
            Random rand = new System.Random();
            char[] vetCaracteres = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();
            string senha = "";
            do
            {
                senha = "";
                for (int i = 0; i < QUANTIDADE_CARACTERES_SENHA; i++)
                {
                    senha += vetCaracteres[rand.Next(vetCaracteres.Length)];
                }
            }
            while (senha.Where(param => char.IsLetter(param)).Count() <= 0 || senha.Where(param => char.IsNumber(param)).Count() <= 0);
            return senha;
        }

        private class FacebookUser
        {
            public string id = null;
            public string name = null;
            public string email = null;
            public PictureData picture = null;
            public string birthday = null;
            public string verified = null;
            public string gender = null;
            internal class PictureData
            {
                public PictureDataUrl data = null;
                internal class PictureDataUrl
                {
                    public string url = null;
                }
            }
        }

        private class GoogleConfirmation
        {
            public string audience = null;
            public string scope = null;
            public string userid = null;
            public string expires_in = null;
            public string error = null;
        }

        private class GoogleUser
        {
            public string id = null;
            public string email = null;
            public string verified_email = null;
            public string name = null;
            public string given_name = null;
            public string family_name = null;
            public string picture = null;
            public string locale = null;
            public string timezone = null;
            public string gender = null;
        }

    }
}


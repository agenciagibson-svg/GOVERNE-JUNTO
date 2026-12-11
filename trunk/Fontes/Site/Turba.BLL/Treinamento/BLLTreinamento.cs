using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Treinamento
{
    public class BLLTreinamento : AbstractBLLTurbaModel<Turba.DAO.Treinamento_Tb>
    {
        public Turba.DAO.Treinamento_Tb Salvar(int? idTreinamento, DateTime dtTreinamento, int idTreinamentoConfiguracaoHorario, int idUsuarioCriacao)
        {
            Turba.DAO.Treinamento_Tb treinamentoTb = idTreinamento != null ? GetById(idTreinamento.Value) : new Turba.DAO.Treinamento_Tb();
            if (treinamentoTb == null)
                throw new Exception("Falha ao criar objeto treinamento");
            treinamentoTb.DtTreinamento = dtTreinamento;
            if (idTreinamento == null)
            {
                treinamentoTb.DtCriacao = DateTime.Now;
                treinamentoTb.IdUsuarioCriacao = idUsuarioCriacao;
            }
            BLLTreinamentoConfiguracaoHorario bllHorario = CriarObjetoNoMesmoContexto<BLLTreinamentoConfiguracaoHorario>();
            Turba.DAO.TreinamentoConfiguracaoHorario_Tb horarioTb = bllHorario.GetById(idTreinamentoConfiguracaoHorario);
            if (horarioTb == null)
                throw new Exception("Horário selecionado não encontrado.");

            //Adiciona vínculo
            treinamentoTb.TreinamentoConfiguracaoHorario_Tb = horarioTb;
            horarioTb.Treinamento_Tb.Add(treinamentoTb);

            Gravar(treinamentoTb);
            return treinamentoTb;
        }
        public Turba.DAO.Treinamento_Tb Salvar(int? idTreinamento, DateTime dtTreinamento, int idTreinamentoConfiguracaoHorario, int idUsuarioCriacao, Turba.DAO.Treinamento.UsuarioTreinamento[] usuarios)
        {
            Turba.DAO.Treinamento_Tb pEntity = Salvar(idTreinamento, dtTreinamento, idTreinamentoConfiguracaoHorario, idUsuarioCriacao);

            BLL.Solicitacao.BLLSolicitacao bllSolicitacao = CriarObjetoNoMesmoContexto<BLL.Solicitacao.BLLSolicitacao>();
            BLL.Autenticacao.BLLUsuarioPersistencia bllUsuario = CriarObjetoNoMesmoContexto<Autenticacao.BLLUsuarioPersistencia>();
            BLL.Solicitacao.BLLUsuarioAtividade bllUsuarioAtividade = CriarObjetoNoMesmoContexto<BLL.Solicitacao.BLLUsuarioAtividade>();
            
            Turba.DAO.Usuario_Tb usuarioCriacaoTb = bllUsuario.GetById(idUsuarioCriacao);

            foreach (Turba.DAO.Treinamento.UsuarioTreinamento usuario in usuarios)
            {
                Turba.DAO.TreinamentoParticipante_Tb participante = new DAO.TreinamentoParticipante_Tb();
                participante.DsEmail = usuario.DsEmail;
                participante.DsNome = usuario.DsNome;
                participante.DtCriacao = DateTime.Now;
                participante.IdUsuarioCriacao = idUsuarioCriacao;

                participante.Treinamento_Tb = pEntity;
                pEntity.TreinamentoParticipante_Tb.Add(participante);

                //Verifica se existe usuário com o e-mail fornecido, caso sim, abre uma atividade pra ele
                Turba.DAO.Usuario_Tb usuarioTb = bllUsuario.GetByEmail(usuario.DsEmail, Autenticacao.TipoLogin.Turba);
                if (usuarioTb != null)
                {
                    //Cadastra a atividade
                    Turba.DAO.Solicitacao_Tb atividade = new DAO.Solicitacao_Tb();
                    int hora = Convert.ToInt32(pEntity.TreinamentoConfiguracaoHorario_Tb.DsHora.Substring(0, 2));
                    int minuto = Convert.ToInt32(pEntity.TreinamentoConfiguracaoHorario_Tb.DsHora.Substring(3, 2));
                    TimeSpan tempo = new TimeSpan(hora, minuto, 0);
                    atividade.DsTituloSolicitacao = "Treinamento do Sistema";
                    atividade.IdTipoSolicitacao = 111;
                    atividade.DsLogradouro = "Online (Hangout, Skype ou semelhantes)";
                    atividade.DataInicio = pEntity.DtTreinamento.Add(tempo);
                    atividade.DataTermino = atividade.DataInicio.Value.AddHours(1);
                    atividade.DsSolicitacao = "Treinamento da ferramenta \"Portal OSUberlandia\".";
                    atividade.DtCadastro = DateTime.Now;
                    atividade.DtUltimaInteracao = DateTime.Now;
                    atividade.FlReportada = false;
                    usuarioTb.Solicitacao_Tb.Add(atividade);
                    atividade.Usuario_Tb = usuarioTb;

                    if (usuarioCriacaoTb.UsuarioPolitico_Tb.FirstOrDefault() != null)
                    {
                        Turba.DAO.UsuarioAtividade_Tb usuarioAtividade = new DAO.UsuarioAtividade_Tb();
                        usuarioAtividade.DsHashAtualizacao = Guid.NewGuid().ToString("N");
                        usuarioAtividade.DtCriacao = DateTime.Now;
                        usuarioAtividade.FlStatusAtividade = 1;

                        usuarioAtividade.Solicitacao_Tb = atividade;
                        atividade.UsuarioAtividade_Tb.Add(usuarioAtividade);

                        usuarioAtividade.IdUsuario = Convert.ToInt32(usuarioTb.IdUsuario);

                        usuarioAtividade.IdUsuarioPoliticoCriacao = Convert.ToInt32(usuarioCriacaoTb.UsuarioPolitico_Tb.FirstOrDefault().IdUsuarioPolitico);

                        bllUsuario.Gravar(usuarioCriacaoTb);
                        bllUsuarioAtividade.Gravar(usuarioAtividade);
                    }

                    bllUsuario.Gravar(usuarioTb);
                }
            }
            Gravar(pEntity);

            //Dispara e-mails
            EnviarEmailAdministrador(pEntity.IdTreinamento);
            EnviarEmailParticipantes(pEntity.TreinamentoParticipante_Tb.ToArray(), pEntity.IdTreinamento);

            return pEntity;
        }
        private void EnviarEmailParticipantes(Turba.DAO.TreinamentoParticipante_Tb[] participantes, int idTreinamento)
        {
            foreach (Turba.DAO.TreinamentoParticipante_Tb participante in participantes)
            {
                Turba.BLL.Utilitarios.Email email = new Turba.BLL.Utilitarios.Email();
                string corpoEmail = Turba.BLL.Utilitarios.Utilitario.GerarHTMLPagina("Template/EmailTreinamento.aspx", "id=" + participante.IdTreinamentoParticipante.ToString());

                email.Body = Turba.BLL.Utilitarios.Email.TransformarStyleParaInline(corpoEmail);
                email.To = new List<string>() { participante.DsEmail };
                email.Bcc = Turba.BLL.Constantes.AppSettings.CopiaOculta.Split('$').ToList();
                email.Subject = "Convite para treinamento | ID: #" + idTreinamento.ToString();
                email.EnviaEmailAssyncrono();
            }
        }
        private void EnviarEmailAdministrador(int idTreinamento)
        {
            Turba.BLL.Utilitarios.Email email = new Turba.BLL.Utilitarios.Email();
            string corpoEmail = Turba.BLL.Utilitarios.Utilitario.GerarHTMLPagina("Template/EmailTreinamentoAdmin.aspx", "id=" + idTreinamento.ToString());

            email.Body = Turba.BLL.Utilitarios.Email.TransformarStyleParaInline(corpoEmail);
            email.To = Turba.BLL.Constantes.AppSettings.CopiaOculta.Split('$').ToList();
            email.Subject = "Solicitação de treinamento | ID: #" + idTreinamento.ToString();
            email.EnviaEmailAssyncrono();
        }
        /// <summary>
        /// Recupera os treinamentos do usuário
        /// </summary>
        /// <param name="idUsuario"></param>
        /// <param name="todos">define true para buscar apenas os treinamentos futuros ou false para buscar todos</param>
        /// <returns></returns>
        public IList<Turba.DAO.Treinamento_Tb> GetBySolicitante(int idUsuario, bool apenasAtivos = true)
        {
            var query = this.Context.Treinamento_Tb
                .Where(p => p.IdUsuarioCriacao == idUsuario);

            if (apenasAtivos)
            {
                DateTime hoje = DateTime.Now.Date;
                query = query.Where(p => p.DtTreinamento >= hoje);
            }

            return query.OrderBy(p => p.DtTreinamento).ToList();
        }
        public void CancelarTreinamento(int idTreinamento)
        {
            Turba.DAO.Treinamento_Tb treinamentoTb = GetById(idTreinamento);
            BLLTreinamentoParticipante bllParticipantes = CriarObjetoNoMesmoContexto<BLLTreinamentoParticipante>();
            //Avisar o cancelamento aos participantes e o admin, depois deleta tudo
            EnviaEmailAvisoCancelamentoParticipantes(treinamentoTb.IdTreinamento, treinamentoTb.TreinamentoParticipante_Tb.ToList());
            EnviaEmailAvisoCancelamentoAdmin(treinamentoTb);
            bllParticipantes.DeleteRange(treinamentoTb.TreinamentoParticipante_Tb.ToList());
            Delete(treinamentoTb);

        }
        private void EnviaEmailAvisoCancelamentoAdmin(Turba.DAO.Treinamento_Tb treinamentoTb)
        {
            Turba.BLL.Utilitarios.Email email = new Turba.BLL.Utilitarios.Email();
            string corpoEmail = Turba.BLL.Utilitarios.Utilitario.GerarHTMLPagina("Template/EmailCancelamentoTreinamentoAdmin.aspx", "id=" + treinamentoTb.IdTreinamento.ToString());

            email.Body = Turba.BLL.Utilitarios.Email.TransformarStyleParaInline(corpoEmail);
            email.To = Turba.BLL.Constantes.AppSettings.CopiaOculta.Split('$').ToList();
            email.Subject = "Cancelamento de treinamento | ID: #" + treinamentoTb.IdTreinamento.ToString();
            email.EnviaEmailAssyncrono();
        }
        private void EnviaEmailAvisoCancelamentoParticipantes(int idTreinamento, IList<Turba.DAO.TreinamentoParticipante_Tb> participantes)
        {
            foreach (Turba.DAO.TreinamentoParticipante_Tb participante in participantes)
            {
                Turba.BLL.Utilitarios.Email email = new Turba.BLL.Utilitarios.Email();
                string corpoEmail = Turba.BLL.Utilitarios.Utilitario.GerarHTMLPagina("Template/EmailCancelamentoTreinamentoAdmin.aspx", "id=" + idTreinamento.ToString());

                email.Body = Turba.BLL.Utilitarios.Email.TransformarStyleParaInline(corpoEmail);
                email.To = Turba.BLL.Constantes.AppSettings.CopiaOculta.Split('$').ToList();
                email.Subject = "Cancelamento de treinamento | ID: #" + idTreinamento.ToString();
                email.EnviaEmailAssyncrono();
            }
        }
    }
}

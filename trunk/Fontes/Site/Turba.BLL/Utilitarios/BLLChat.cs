using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Utilitarios
{
    public class BLLChat : AbstractBLLTurbaModel<ChatMensagem_Tb>
    {

        public class ChatMessageList
        {
            public int IdSender { get; set; }
            public string NomeSender { get; set; }
            public IList<ChatUserMessage> Messages { get; set; }

            public class ChatUserMessage
            {
                public int IdMensagem { get; set; }
                public int IdSender { get; set; }
                public string Nome { get; set; }
                public string Message { get; set; }
                public DateTime DtCriacao { get; set; }
            }

        }

        public bool PossuoMensagensNaoLidas(int idUsuario)
        {
            return this.Context.ChatMensagem_Tb
                .Where(p => p.IdUsuarioPara == idUsuario)
                .Where(p => p.DtLeitura == null)
                .Count() > 0;
        }

        public string CadastrarMensagem(int idUsuarioDe, int idUsuarioPara, string mensagem)
        {
            ChatMensagem_Tb chatMensagem = new ChatMensagem_Tb();
            try
            {
                chatMensagem.DsMensagem = mensagem;
                chatMensagem.DtCriacao = DateTime.Now;
                chatMensagem.IdUsuarioPara = idUsuarioPara;
                chatMensagem.IdUsuarioDe = idUsuarioDe;
                Gravar(chatMensagem);
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public IList<ChatMessageList> RecuperaListaDeMensagens(int idUsuario, bool buscaLidas = true)
        {
            IList<ChatMessageList> listaDeMensagens = new List<ChatMessageList>();
            if (PossuoMensagensNaoLidas(idUsuario))
            {
                //Busco as pessoas que tem mensagens a mim que não foram lidas
                foreach (int idUsuarioSender in
                    this.Context.ChatMensagem_Tb
                    .Where(p => p.IdUsuarioPara == idUsuario)
                    .Where(p => p.DtLeitura == null)
                    .Select(p => p.IdUsuarioDe)
                    .Distinct()
                    .ToList())
                {
                    List<ChatMessageList.ChatUserMessage> ultimasMensagensLidas = new List<ChatMessageList.ChatUserMessage>();
                    if (buscaLidas)
                    {
                        ultimasMensagensLidas.AddRange(this.Context.ChatMensagem_Tb
                                .Where(p => p.IdUsuarioDe == idUsuarioSender || p.IdUsuarioDe == idUsuario)
                                .Where(p => p.IdUsuarioPara == idUsuario || p.IdUsuarioPara == idUsuarioSender)
                                .Where(p => p.DtLeitura != null)
                                .OrderByDescending(p => p.DtCriacao)
                                .Take(5)
                                .Select(p => new ChatMessageList.ChatUserMessage()
                                {
                                    IdSender = p.IdUsuarioDe,
                                    Message = p.DsMensagem,
                                    Nome = p.IdUsuarioDe == idUsuario ? "Eu" : p.Usuario_Tb_De.DsNome,
                                    DtCriacao = p.DtCriacao,
                                    IdMensagem = p.IdChatMensagem
                                }).ToList()
                                .OrderBy(p => p.DtCriacao)
                                .ToList());
                    }

                    List<ChatMessageList.ChatUserMessage> mensagensNaoLidas = this.Context.ChatMensagem_Tb
                            .Where(p => p.IdUsuarioDe == idUsuarioSender || p.IdUsuarioDe == idUsuario)
                            .Where(p => p.IdUsuarioPara == idUsuario || p.IdUsuarioPara == idUsuarioSender)
                            .Where(p => p.DtLeitura == null)
                            .OrderBy(p => p.DtCriacao)
                            .Select(p => new ChatMessageList.ChatUserMessage()
                            {
                                IdSender = p.IdUsuarioDe,
                                Message = p.DsMensagem,
                                Nome = p.IdUsuarioDe == idUsuario ? "Eu" : p.Usuario_Tb_De.DsNome,
                                DtCriacao = p.DtCriacao,
                                IdMensagem = p.IdChatMensagem
                            }).ToList();

                    MarcaComoLida(mensagensNaoLidas);

                    ultimasMensagensLidas.AddRange(mensagensNaoLidas);
                    ultimasMensagensLidas = ultimasMensagensLidas
                                                .OrderBy(p => p.DtCriacao)
                                                .ToList();

                    listaDeMensagens.Add(new ChatMessageList()
                        {
                            IdSender = idUsuarioSender,
                            NomeSender = new Turba.BLL.Autenticacao.BLLUsuarioPersistencia().GetById(idUsuarioSender).DsNome,
                            Messages = ultimasMensagensLidas
                        });
                }
            }
            return listaDeMensagens;
        }

        private void MarcaComoLida(IList<ChatMessageList.ChatUserMessage> listaDeMensagens)
        {
            foreach (ChatMessageList.ChatUserMessage cum in listaDeMensagens)
            {
                ChatMensagem_Tb msg = GetById(cum.IdMensagem);
                msg.DtLeitura = DateTime.Now;
                Gravar(msg);
            }
        }

    }
}

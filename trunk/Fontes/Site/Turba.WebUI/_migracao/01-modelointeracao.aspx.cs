using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Objects;
using Turba;

public partial class _migracao_01_modelointeracao : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Turba.DAO.TurbaEntities context = new Turba.DAO.TurbaEntities();
        IList<Turba.DAO.Solicitacao_Tb> solicitacoes = context.Solicitacao_Tb.ToList();
        IList<string> saida = new List<string>();
        saida.Add("Qtd. Solicitações: " + solicitacoes.Count.ToString());
        int i = 1;
        foreach (Turba.DAO.Solicitacao_Tb sol in solicitacoes)
        {
            saida.Add(string.Format("Interação #{0}", (++i).ToString()));
            saida.Add(string.Format("Solicitação ID: #{0} - {1}", sol.IdSolicitacao.ToString(), sol.DsTituloSolicitacao));

            int qtdInteracoes = sol.SolicitacaoInteracao_Tb.Count;

            saida.Add(string.Format("Esta solicitação possui #{0} interações!", qtdInteracoes.ToString()));

            switch (qtdInteracoes)
            {
                case 1:
                    var a = sol.SolicitacaoInteracao_Tb
                        .OrderBy(p => p.DtCadastro)
                        .ThenBy(p => p.IdSolicitacao)
                        .ToList()[0];
                    a.DsInteracao = (string.IsNullOrWhiteSpace(sol.DsSolicitacao) ? string.Empty : sol.DsSolicitacao);
                    if (string.IsNullOrWhiteSpace(sol.DsSolicitacao))
                    {
                        saida.Add(string.Format("Texto Solicitação nula! ID: {0}", sol.IdSolicitacao));
                    }

                    context.ApplyCurrentValues(a.GetType().Name, a);
                    break;
                case 2:
                    var b = sol.SolicitacaoInteracao_Tb
                        .OrderBy(p => p.DtCadastro)
                        .ThenBy(p => p.IdSolicitacao)
                        .ToList()[0];
                    b.DsInteracao = (string.IsNullOrWhiteSpace(sol.DsSolicitacao) ? string.Empty : sol.DsSolicitacao);
                    if (string.IsNullOrWhiteSpace(sol.DsSolicitacao))
                    {
                        saida.Add(string.Format("Texto Solicitação nula! ID: {0}", sol.IdSolicitacao));
                    }

                    var c = sol.SolicitacaoInteracao_Tb
                        .OrderBy(p => p.DtCadastro)
                        .ThenBy(p => p.IdSolicitacao)
                        .ToList()[1];

                    c.DsInteracao = (string.IsNullOrWhiteSpace(sol.DsRespostaSolicitacao) ? string.Empty : sol.DsRespostaSolicitacao);
                    if (string.IsNullOrWhiteSpace(sol.DsRespostaSolicitacao))
                    {
                        saida.Add(string.Format("Resposta solicitação nula! ID: {0}", sol.IdSolicitacao));
                    }

                    //Corrige para o ID do usuário da prefeitura
                    int idUsuarioPrefeitura = sol.Cidade_Tb.Prefeitura_Tb.FirstOrDefault().UsuarioPrefeitura_Tb.FirstOrDefault().IdUsuario.Value;
                    c.IdUsuarioInteracao = idUsuarioPrefeitura;

                    context.ApplyCurrentValues(b.GetType().Name, b);
                    context.ApplyCurrentValues(c.GetType().Name, c);
                    break;
                case 3:
                    var dois = sol.SolicitacaoInteracao_Tb
                        .OrderBy(p => p.DtCadastro)
                        .ThenBy(p => p.IdSolicitacao)
                        .ToList()[1];
                    dois.DsInteracao = "Enviado e-mail para a prefeitura notificando-a sobre esta solicitação.";
                    var d = sol.SolicitacaoInteracao_Tb
                        .OrderBy(p => p.DtCadastro)
                        .ThenBy(p => p.IdSolicitacao)
                        .ToList()[0];
                    d.DsInteracao = (string.IsNullOrWhiteSpace(sol.DsSolicitacao) ? string.Empty : sol.DsSolicitacao);
                    if (string.IsNullOrWhiteSpace(sol.DsSolicitacao))
                    {
                        saida.Add(string.Format("Texto solicitação nula! ID: {0}", sol.IdSolicitacao));
                    }

                    var f = sol.SolicitacaoInteracao_Tb
                        .OrderBy(p => p.DtCadastro)
                        .ThenBy(p => p.IdSolicitacao)
                        .ToList()[2];

                    //Corrige para o ID do usuário da prefeitura
                    int idUsuarioPrefeituraDo3 = sol.Cidade_Tb.Prefeitura_Tb.FirstOrDefault().UsuarioPrefeitura_Tb.FirstOrDefault().IdUsuario.Value;
                    f.IdUsuarioInteracao = idUsuarioPrefeituraDo3;

                    f.DsInteracao = (string.IsNullOrWhiteSpace(sol.DsRespostaSolicitacao) ? string.Empty : sol.DsRespostaSolicitacao);
                    if (string.IsNullOrWhiteSpace(sol.DsRespostaSolicitacao))
                    {
                        saida.Add(string.Format("Resposta nula! ID: {0}", sol.IdSolicitacao));
                    }
                    context.ApplyCurrentValues(dois.GetType().Name, dois);
                    context.ApplyCurrentValues(d.GetType().Name, d);
                    context.ApplyCurrentValues(f.GetType().Name, f);
                    break;
            }
            saida.Add("-----------------------------------");
        }
        try
        {
            context.SaveChanges();
            saida.Add("Dados atualizados com sucesso!");
        }
        finally
        {
            Response.Write(string.Join("<br/>", saida.ToArray()));
            Response.End();
        }
    }
}
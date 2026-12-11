<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmailAberturaSolicitacaoUsuario.aspx.cs"
    Inherits="Template_EmailAvaliacaoRespostaPrefeitura" MasterPageFile="~/Template/Template.master" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">Prezado(a) Sr(a). <strong>
                        <asp:Literal ID="ltrNome" runat="server" /></strong>,
                        <br />
                        <br />
                        Recebemos, com sucesso, a sua solicitação aberta no portal OSUberlandia, nomeada
                        como "<asp:Literal ID="ltrTituloSolicitacao" runat="server" />"
                        <br />
                        <br />
                        Informamos que a mesma foi encaminhada para a Prefeitura de
                        <asp:Literal ID="ltrPrefeituraNome" runat="server" />
                        e poderá, a critério do Poder Executivo, ser respondida.
                        Assim que a solicitação receber tratativa, a equipe OSUberlandia
                        informará via e-mail que sua solicitação foi ou não respondida, oportunidade
                        em que você poderá avaliar a manifestação do poder público.
                        <br />
                        <br />
                        Para visualizar a sua solicitação ou compartilhá-la com sua rede de contatos
                        <asp:HyperLink ID="lnkSolicitacao" runat="server" Style="color: #ff9000; text-decoration: underline;">clique aqui</asp:HyperLink>
                        ou copie o link abaixo em seu navegador:<br />
                        <br />
                        
                        <asp:Literal ID="ltrSolicitacao" runat="server" />
                    </font>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
        </table>
    </td>
</asp:Content>

<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmailAberturaSolicitacaoPrefeitura.aspx.cs"
    Inherits="Template_EmailAvaliacaoRespostaPrefeitura" MasterPageFile="~/Template/Template.master" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">Prezado Sr.(a),<br />
                        <br />
                        A Prefeitura de
                        <asp:Literal ID="ltrPrefeituraNome" runat="server" />
                        recebeu uma nova solicitação cadastrada no Portal OSUberlandia, referente à
                        <asp:Literal ID="ltrSegmento" runat="server" />. A solicitação recebeu o seguinte
                        título: "<asp:Literal ID="ltrTituloSolicitacao" runat="server" />".
                        <br />
                        <br />
                        A Prefeitura Municipal tem a oportunidade de responder a solicitação do usuário.
                        Ressaltamos que o envio ou a carência de resposta interferirá
                        nos indicadores de avaliação do Portal, em função da pontuação atribuída pelos usuários.
                        <br />
                        <br />
                        Clique
                        <asp:HyperLink ID="lnkSolicitacao" runat="server" Style="color: #ff9000; text-decoration: underline;"> aqui </asp:HyperLink>
                        para emitir uma resposta à solicitação ou copie o link abaixo no navegador. O retorno
                        ou a expiração do prazo será comunicado automaticamente ao usuário pelo OSUberlandia
                        <br />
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

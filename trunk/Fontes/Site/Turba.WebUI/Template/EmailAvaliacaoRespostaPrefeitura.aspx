<%@ Page Language="C#" MasterPageFile="~/Template/Template.master" AutoEventWireup="true"
    CodeFile="EmailAvaliacaoRespostaPrefeitura.aspx.cs" Inherits="Template_EmailAvaliacaoRespostaPrefeitura" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">
                        Prezado(a) Sr(a). <asp:Literal ID="ltrNome" runat="server" />,<br /><br />
                        Informamos que a Prefeitura de <asp:Literal ID="ltrPrefeituraNome" runat="server" /> respondeu a sua solicitação aberta no portal OSUberlandia, nomeada como "<asp:Literal ID="ltrTituloSolicitacao" runat="server" />".<br />
                        <asp:HyperLink ID="lnkAvaliacaoResposta" runat="server">Clique aqui</asp:HyperLink> ou copie o link abaixo em seu navegador para visualizá-la e avaliá-la.<br />
                        <asp:Literal ID="ltrLinkAvaliacao" runat="server" /><br /><br />
                        O OSUberlandia agradece o seu contato.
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

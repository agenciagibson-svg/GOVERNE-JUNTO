<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmailAtualizacaoInteracao.aspx.cs"
    Inherits="Template_EmailAtualizacaoInteracao" MasterPageFile="~/Template/Template.master" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">Prezado Sr.(a), <asp:Literal ID="ltrNomeUsuario" runat="server" /><br />
                    o portal OSUberlandia vem por meio deste avisar que a solicitacao <asp:Literal ID="ltrNomeSolicitacao" runat="server" />
                    teve uma nova resposta.<br />
                    Para acessa-la, <asp:HyperLink ID="lnkUrlSolicitacao" runat="server">clique aqui</asp:HyperLink>,
                    ou copie a url abaixo em seu navegador:<br /><br />
                    <asp:Literal ID="ltrUrlSolicitacao" runat="server" />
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

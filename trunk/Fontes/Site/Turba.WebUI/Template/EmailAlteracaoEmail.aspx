<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmailAlteracaoEmail.aspx.cs"
    Inherits="Template_EmailAlteracaoEmail" MasterPageFile="~/Template/Template.master" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">
                   
                    Prezado
                    <asp:Literal ID="ltrNome" runat="server" /><br /><br />
                   
                    Sua solicitação de alteração de e-mail foi recebida.<br /><br />
                   
                    Para confirmar sua alteração de e-mail, clique
                    <asp:HyperLink ID="lnkEmail" runat="server">aqui</asp:HyperLink>.<br /><br />
                   
                    Caso não funcione o link acima, copie e cole este endereço em seu navegador: "<asp:Literal
                        ID="ltrLinkEmail" runat="server"></asp:Literal>".<br />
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
<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmailConviteAtualizacao.aspx.cs"
    Inherits="Template_EmailConviteAtualizacao" MasterPageFile="~/Template/Template.master" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">Prezado(a) Sr(a). <strong>
                        <asp:Literal ID="ltrNome" runat="server" /></strong>,
                        venho através deste convida-lo pelo <asp:Literal ID="ltrNomeConvidante" runat="server" />
                        para participar do evento "<asp:Literal ID="ltrNomeEvento" runat="server" />"
                        que acontecerá no(a) <asp:Literal ID="ltrLocalizacao" runat="server" />
                        no dia <asp:Literal ID="ltrDataEvento" runat="server" />.<br /><br />

                        Para aceitar o convite, <asp:HyperLink ID="lnkUrlAceite" runat="server">clique aqui</asp:HyperLink> ou abra o link abaixo no seu navegador.<br />
                        <asp:Literal ID="ltrUrlAceite" runat="server" /><br /><br />
                        Para rejeitar o convite, <asp:HyperLink ID="lnkUrlRejeite" runat="server">clique aqui</asp:HyperLink> ou abra o link abaixo no seu navegador.<br />
                        <asp:Literal ID="ltrUrlRejeite" runat="server" />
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

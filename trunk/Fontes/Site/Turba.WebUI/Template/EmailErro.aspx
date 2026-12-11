<%@ Page Language="C#" MasterPageFile="~/Template/Template.master" AutoEventWireup="true"
    CodeFile="EmailErro.aspx.cs" Inherits="Template_EmailErro" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table border="0" align="center" cellpadding="0" cellspacing="0" style="height: 475px; width: 592px">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">Erro<strong>
                        </strong>,<br />
                    <strong>
                        <asp:Literal runat="server" ID="ltrNome"></asp:Literal></strong>
                    </font>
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

<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmailRecuperarSenha.aspx.cs"
    Inherits="Template_EmailRecuperarSenha" MasterPageFile="~/Template/Template.master" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">
                   
                    Prezado(a)
                    <asp:Literal runat="server" ID="ltrNome"></asp:Literal>,<br /><br />
                   
                    Sua senha para acesso ao site
                    <asp:HyperLink runat="server" ID="lnkAcesso">OSUberlandia</asp:HyperLink>
                    foi alterado.<br /><br />
                   
                    Email:
                    <asp:Literal runat="server" ID="ltrEmail"></asp:Literal><br /><br />
                   
                    Senha:
                    <asp:Literal runat="server" ID="ltrSenha"></asp:Literal><br />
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
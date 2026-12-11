<%@ Page Language="C#" MasterPageFile="~/Template/Template.master" AutoEventWireup="true" CodeFile="EmailValidacao.aspx.cs" Inherits="Template_EmailValidacao" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">
                Prezado(a) <strong><asp:Literal runat="server" ID="ltrNome"></asp:Literal></strong>,<br /><br />
                
                <a href="#" id="lnkValidacao" runat="server" target="_blank" style="color:#ff9000; text-decoration:underline;">Clique aqui</a> para validar seu e-mail ou acesse <a href="#" target="_blank" style="color:#ff9000; text-decoration:underline;"><asp:Literal runat="server" ID="ltrLinkValidacao"></asp:Literal></a> e digite o código abaixo:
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
            <tr>
                <td>
                    <table width="355" border="0" align="center" cellpadding="0" cellspacing="0">
                        <tr>
                            <td height="50" align="center" valign="middle" bgcolor="#837979">
                                <span style="font: 18px Arial; color: #fff;"><asp:Literal runat="server" ID="ltrCodigo" /></span>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </td>
</asp:Content>
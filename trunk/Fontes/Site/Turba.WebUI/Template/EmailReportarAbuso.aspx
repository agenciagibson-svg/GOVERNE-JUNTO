<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmailReportarAbuso.aspx.cs"
    Inherits="Template_EmailReportarAbuso" MasterPageFile="~/Template/Template.master" %>

<asp:content contentplaceholderid="conteudoEmail" runat="server" id="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">
                    Olá administrador, a solicitação <asp:Literal ID="ltrDsTituloSolicitacao" runat="server"></asp:Literal> foi reportada como inapropriada pelo usuário <asp:Literal ID="ltrDsNomeUsuario" runat="server"></asp:Literal> em <asp:Literal ID="ltrDataReport" runat="server"></asp:Literal><br /><br />
                    Para acessar a solicitação, clique <asp:HyperLink ID="lnkUrlSolicitacao" runat="server">aqui</asp:HyperLink>!<br />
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
</asp:content>

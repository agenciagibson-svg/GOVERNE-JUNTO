<%@ Page Language="C#" MasterPageFile="~/Template/Template.master" AutoEventWireup="true"
    CodeFile="EmailContato.aspx.cs" Inherits="Template_EmailContato" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">Prezado(a) <strong>
                        <asp:Literal runat="server" ID="ltrNome"></asp:Literal></strong>,<br />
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
                    <font style="font: 17px Arial; color: #777777;"><strong>
                        <label style="color: #ff9000">
                            E-mail:</label>
                    </strong>
                        <br />
                        <asp:Literal runat="server" ID="ltrEmail"></asp:Literal>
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
                    <font style="font: 17px Arial; color: #777777;"><strong>
                        <label style="color: #ff9000">
                            Assunto:</label>
                    </strong>
                        <br />
                        <asp:Literal runat="server" ID="ltrAssunto"></asp:Literal>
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
                    <font style="font: 17px Arial; color: #777777;"><strong>
                        <label style="color: #ff9000">
                            Mensagem:</label>
                    </strong>
                        <br />
                        <asp:Literal runat="server" ID="ltrMensagem"></asp:Literal>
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
                    <font style="font: 17px Arial; color: #777777;"><strong>
                        <label style="color: #ff9000">
                            Cidade/Estado:</label>
                    </strong>
                        <br />
                        <asp:Literal runat="server" ID="ltrCidadeEstado"></asp:Literal>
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
                    <font style="font: 17px Arial; color: #777777;"><strong>
                        <label style="color: #ff9000">
                            Telefone:</label>
                    </strong>
                        <br />
                        <asp:Literal runat="server" ID="ltrTelefone"></asp:Literal>
                    </font>
                </td>
            </tr>
        </table>
    </td>
</asp:Content>

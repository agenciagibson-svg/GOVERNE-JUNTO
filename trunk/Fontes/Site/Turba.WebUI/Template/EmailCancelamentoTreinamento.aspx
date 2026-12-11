<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmailCancelamentoTreinamento.aspx.cs"
    Inherits="Template_EmailCancelamentoTreinamento" MasterPageFile="~/Template/Template.master" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">Olá <strong>
                        <asp:Literal ID="ltrNome" runat="server"></asp:Literal>
                    </strong>,
                        <br />
                        <br />
                        A pedido de <strong>
                            <asp:Literal ID="ltrUsuarioSolicitante" runat="server"></asp:Literal></strong> foi cancelado o seu treinamento na ferramenta no dia <strong>
                                <asp:Literal ID="ltrDtTreinamento" runat="server"></asp:Literal></strong> às <strong>
                                    <asp:Literal ID="ltrHoraTreinamento" runat="server"></asp:Literal></strong><br />
                        Aguardamos a sua presença.
                    </font>
                </td>
            </tr>
            <tr>
                <td>&nbsp;
                </td>
            </tr>
            <tr>
                <td>&nbsp;
                </td>
            </tr>
        </table>
    </td>
</asp:Content>

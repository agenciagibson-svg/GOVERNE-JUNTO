<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmailCancelamentoTreinamentoAdmin.aspx.cs"
    Inherits="Template_EmailCancelamentoTreinamentoAdmin" MasterPageFile="~/Template/Template.master" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">Olá Administrador,
                        <br />
                        <br />
                        O usuário&nbsp;
                        <strong><asp:Literal ID="ltrUsuarioTreinamento" runat="server" /></strong> 
                        cancelou o treinamento para o dia <strong><asp:Literal ID="ltrDtTreinamento" runat="server" /></strong> às <strong><asp:Literal ID="ltrHoraTreinamento" runat="server" /></strong> horas.<br />
                        <br />Lista de participantes:<br />
                            <asp:Repeater ID="rptParticipantes" runat="server">
                                <HeaderTemplate>
                                    <ul>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <li><%# Eval("DsNome") %> (<%# Eval("DsEmail") %>)</li>
                                </ItemTemplate>
                                <FooterTemplate></ul></FooterTemplate>
                            </asp:Repeater>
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

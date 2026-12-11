<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmailConviteAssessor.aspx.cs"
    Inherits="Template_EmailAvaliacaoRespostaPrefeitura" MasterPageFile="~/Template/Template.master" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">Prezado Sr.(a), <asp:Literal ID="ltrNomeUsuario" runat="server" /><br />
                        <br />
                        O vereador <asp:Literal ID="ltrNomeVereador" runat="server" />
                        o convida para uma atividade na data <asp:Literal ID="ltrDataAtividade" runat="server" />
                        entitulada de <asp:Literal ID="ltrTituloAtividade" runat="server" />
                        <br />
                        <br />
                        Para aceitar esta atividade, acesse o link abaixo:<br />
                        <asp:HyperLink ID="lnkAceitarAtividade" runat="server">LINK</asp:HyperLink>
                        <br /><br />
                        Para recusar esta atividade, acesse o link abaixo:<br />
                        <asp:HyperLink ID="lnkRecusarAtividade" runat="server">LINK</asp:HyperLink>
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

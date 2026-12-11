<%@ Page Language="C#" MasterPageFile="~/Template/Template.master" AutoEventWireup="true"
    CodeFile="EmailSolicitacaoApoioPolitico.aspx.cs" Inherits="Template_EmailSolicitacaoApoioPolitico" %>

<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">
                        Prezado vereador <asp:Literal ID="ltrNomeVereador" runat="server" />,<br />
                        <br />
                        A Vossa Senhoria recebeu um pedido de apoio, por parte de um membro da população de <asp:Literal ID="ltrNomeCidade" runat="server" /> no <asp:HyperLink ID="lnkGoverne" runat="server" Style="color: #ff9000; text-decoration: underline;">Portal OSUberlandia</asp:HyperLink>, um projeto inovador e de grande repercussão no que se refere à governança pública eletrônica.<br />
                        <br />
                        A solicitação foi nomeada como: <asp:Literal ID="ltrTituloSolicitacao" runat="server" />.<br />
                        <br />
                        A Vossa Senhoria poderá apoiá-la ou não, sendo que o apoio à solicitação o aproximará da população e melhorará a confiança da sociedade em seu mandato.<br />
                        <br />
                        Clique <asp:HyperLink ID="lnkSolicitacao" runat="server" Style="color: #ff9000; text-decoration: underline;">aqui</asp:HyperLink> para visualizá-la e/ou apoiá-la, ou copie o link abaixo no seu navegador:<br /><br />
                        <asp:HyperLink ID="lnkSolicitacao2" runat="server" Style="color: #ff9000; text-decoration: underline;"><asp:Literal ID="ltrLnkSolicitacao" runat="server" /></asp:HyperLink>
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

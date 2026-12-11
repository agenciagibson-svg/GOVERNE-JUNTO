<%@ Page Language="C#" MasterPageFile="~/Template/Template.master" AutoEventWireup="true" CodeFile="EmailApoioPoliticoUsuario.aspx.cs" Inherits="Template_EmailApoioPolitico" %>
<asp:Content ContentPlaceHolderID="conteudoEmail" runat="server" ID="content1">
    <td width="600" valign="top">
        <table width="500" border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <font style="font: 17px Arial; color: #777777;">                        
                        Prezado(a) Sr(a). <asp:Literal ID="ltrNomeSolicitante" runat="server" />,<br />
                        <br />
                        Informamos que a sua solicitação aberta no portal OSUberlandia, nomeada como “<asp:Literal ID="ltrSolicitacaoTitulo" runat="server" />”, recebeu o apoio do <asp:HyperLink ID="lnkPerfilPolitico" runat="server" Style="color: #ff9000; text-decoration: underline;"><asp:Literal ID="ltrTipoPolitico" runat="server" />&nbsp;<asp:Literal ID="ltrNomePolitico" runat="server" /></asp:HyperLink>, ganhando ainda mais força para ser respondida pelo Poder Executivo de <asp:Literal ID="ltrNomeCidade" runat="server" />.<br />
                        <br />
                        Reiteramos que a solicitação já se encontra encaminhada à Prefeitura de <asp:Literal ID="ltrNomeCidade2" runat="server" /> e poderá, a critério do Poder Executivo, ser respondida. Assim que a solicitação receber tratativa, a equipe OSUberlandia enviará o retorno do seu contato para o seu endereço eletrônico.<br />
                        <br />
                        Para visualizar a sua solicitação ou compartilhá-la com sua rede de contatos clique <asp:HyperLink ID="lnkSolicitacao" runat="server" Style="color: #ff9000; text-decoration: underline;">aqui</asp:HyperLink> ou copie o link abaixo em seu navegador:<br /><br />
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
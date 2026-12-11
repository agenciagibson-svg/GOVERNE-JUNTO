<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CidadeUsuario.ascx.cs"
    Inherits="Includes_CidadeUsuario" %>
<fieldset class="city">
    <label for="city">
        Você está em:</label>
    <asp:Repeater ID="rptCidades" runat="server">
        <HeaderTemplate>
            <select class="borderGray" id="city">
        </HeaderTemplate>
        <ItemTemplate>
            <option value="<%# Eval("IdCidade") %>" <%# (((int)Eval("IdCidade")) == Turba.BLL.Cadastro.BLLCidade.IdCidadeSelecionada)? "selected=\"selected\"" : "" %>>
                <%# Eval("DsNome")%></option>
        </ItemTemplate>
        <FooterTemplate>
            </select>
        </FooterTemplate>
    </asp:Repeater>
</fieldset>
<!--/.city-->
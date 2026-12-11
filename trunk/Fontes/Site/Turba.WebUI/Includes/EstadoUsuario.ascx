<%@ Control Language="C#" AutoEventWireup="true" CodeFile="EstadoUsuario.ascx.cs" 
Inherits="Includes_EstadoUsuario" %>

<fieldset class="state">
    <label for="state">
        Você está em:</label>
    <asp:Repeater ID="rptEstados" runat="server">
        <HeaderTemplate>
            <select class="borderGray" id="state">
        </HeaderTemplate>
        <ItemTemplate>
            <option value="<%# Eval("IdEstado") %>">
                <%# Eval("DsNome")%></option>
        </ItemTemplate>
        <FooterTemplate>
            </select>
        </FooterTemplate>
    </asp:Repeater>
</fieldset>

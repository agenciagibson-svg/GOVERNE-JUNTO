<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BarraPaginacaoUC.ascx.cs"
    Inherits="Includes_BarraPaginacaoUC" %>
<div class="orderTable">
    <div class="order" runat="server" id="divOrder">
        <label>
            Ordernar por:</label>
        <asp:DropDownList ID="ddlOrdenacao" runat="server">
        </asp:DropDownList>
    </div>
    <asp:Repeater ID="rptPaginas" runat="server" OnItemDataBound="rptPaginas_ItemDataBound">
        <HeaderTemplate>
            <ul class="pagination">
                <li class="prev" runat="server" id="prev"><a href="<%# string.Format(URLPaginacao, PaginaAtual-1) %>">
                    < Anterior</a></li>
        </HeaderTemplate>
        <ItemTemplate>
            <li runat="server" id="pagina"><a href="<%# string.Format(URLPaginacao, Container.ItemIndex) %>">
                <%# (Container.ItemIndex+1) %></a></li>
        </ItemTemplate>
        <FooterTemplate>
            <li class="next" runat="server" id="next"><a href="<%# string.Format(URLPaginacao, PaginaAtual+1) %>">
                Próximo ></a></li>
            </ul>
        </FooterTemplate>
    </asp:Repeater>
    <div class="perPage">
        <label>
            Exibição:</label>
        <asp:DropDownList ID="ddlQtdRegistrosPagina" runat="server" CssClass="u223">
        </asp:DropDownList>
    </div>
</div>

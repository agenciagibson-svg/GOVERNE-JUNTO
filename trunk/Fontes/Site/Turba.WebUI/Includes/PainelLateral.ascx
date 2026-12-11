<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PainelLateral.ascx.cs" Inherits="Includes_PainelLateral" %>
<%@ Register Src="~/Includes/PainelAdmin.ascx" TagName="PainelAdminUC" TagPrefix="uc1" %>
<%@ Register Src="~/Includes/PainelPrefeitura.ascx" TagName="PainelPrefeituraUC" TagPrefix="uc1" %>
<%@ Register Src="~/Includes/PainelUsuario.ascx" TagName="PainelUsuarioUC" TagPrefix="uc1" %>
<uc1:PainelAdminUC ID="PainelAdminUC1" runat="server" />
<uc1:PainelPrefeituraUC ID="PainelPrefeituraUC1" runat="server" />
<uc1:PainelUsuarioUC ID="PainelUsuarioUC1" runat="server" />
<%@ Control Language="C#" AutoEventWireup="true" Inherits="Acceliant.EPRO.UserControls.NumericRating" Codebehind="NumericRating.ascx.cs" %>
<link href="Styles/Site.css" rel="stylesheet" type="text/css" />

<table cellpadding="0" cellspacing="0">
    <tr style="height:23px; vertical-align:top">
        <td colspan="3">
            <asp:Table ID="tbRating" runat="server" BorderColor="Black" BorderStyle="Solid" Height="20px"
                Width="200px" BorderWidth="1px" CellPadding="0" CellSpacing="0" CssClass="rating-table">
                <asp:TableRow ID="TableRow1" runat="server">
                    <asp:TableCell ID="tc0" runat="server" CssClass="rating-cell">0</asp:TableCell>
                    <asp:TableCell ID="tc1" runat="server" CssClass="rating-cell">1</asp:TableCell>
                    <asp:TableCell ID="tc2" runat="server" CssClass="rating-cell">2</asp:TableCell>
                    <asp:TableCell ID="tc3" runat="server" CssClass="rating-cell">3</asp:TableCell>
                    <asp:TableCell ID="tc4" runat="server" CssClass="rating-cell">4</asp:TableCell>
                    <asp:TableCell ID="tc5" runat="server" CssClass="rating-cell">5</asp:TableCell>
                    <asp:TableCell ID="tc6" runat="server" CssClass="rating-cell">6</asp:TableCell>
                    <asp:TableCell ID="tc7" runat="server" CssClass="rating-cell">7</asp:TableCell>
                    <asp:TableCell ID="tc8" runat="server" CssClass="rating-cell">8</asp:TableCell>
                    <asp:TableCell ID="tc9" runat="server" CssClass="rating-cell">9</asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </td>
    </tr>
    <tr>
        <td class="rating-scale-min-label-text">
            <asp:Label ID="lblMin" runat="server"></asp:Label>
        </td>
        <td align="center">
            <input id="txtRating" type="hidden" value="0" runat="server" />
        <td class="rating-scale-max-label-text">
            <asp:Label ID="lblMax" runat="server"></asp:Label>
        </td>
    </tr>
</table>

<%@ Control Language="C#" AutoEventWireup="true" Inherits="Acceliant.EPRO.UserControls.SmileyControl" Codebehind="SmileyControl.ascx.cs" %>
<link href="Styles/Site.css" rel="stylesheet" type="text/css" />


<table cellpadding="0" cellspacing="0">
    <tr style="height: 40px; vertical-align: top">
        <td colspan="3">
            <asp:Table ID="tbRating" runat="server" Height="20px" Width="200px" CellPadding="1"
                CellSpacing="0" CssClass="image-Mapping-table">
                <asp:TableRow ID="TableRow1" runat="server">
                    <asp:TableCell ID="tc0" runat="server" CssClass="">
                        <asp:Image ID="imgPain0" runat="server" ImageUrl="~/UserControls/Images/pain-0-32x32.PNG" ImageAlign="Middle"
                            CssClass="transparent-mapping-image" /></asp:TableCell>
                    <asp:TableCell ID="tc1" runat="server" CssClass="">
                        <asp:Image ID="imgPain1" runat="server" ImageUrl="~/UserControls/Images/pain-1-32x32.PNG" ImageAlign="Middle"
                            CssClass="transparent-mapping-image" />
                    </asp:TableCell>
                    <asp:TableCell ID="tc2" runat="server" CssClass="">
                        <asp:Image ID="imgPain2" runat="server" ImageUrl="~/UserControls/Images/pain-2-32x32.PNG" ImageAlign="Middle"
                            CssClass="transparent-mapping-image" /></asp:TableCell>
                    <asp:TableCell ID="tc3" runat="server" CssClass="">
                        <asp:Image ID="imgPain3" runat="server" ImageUrl="~/UserControls/Images/pain-3-32x32.PNG" ImageAlign="Middle"
                            CssClass="transparent-mapping-image" AlternateText="3"  /></asp:TableCell>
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
        </td>
        <td class="rating-scale-max-label-text" align="right">
            <asp:Label ID="lblMax" runat="server"></asp:Label>
        </td>
    </tr>
</table>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="Acceliant.EPRO.UserControls.VisualAnalogScale" Codebehind="VisualAnalogScale.ascx.cs" %>


<table onmousemove="divMouseOver()" id="tblMain" style="VISIBILITY: visible;WIDTH: 200px;POSITION: relative;HEIGHT: 20px"
	onclick="toggleMouseFlag()" borderColor="black" cellSpacing="0" cellPadding="0" runat="server" width="200px" >
	<tr height="20">
		<td id="tdSliderImg" onmousemove="divMouseOver()" vAlign="top" width="90%" colSpan="3">
			<asp:image id="imgSlider" style="POSITION: relative" runat="server"></asp:image>
            </td>
	</tr>
	<tr id="trSliderText">
		<td id="tdMin" class="" width="8%">0</td>
		<td align="center"><asp:textbox id="TextBox1" style="display:none" runat="server" width="30%"></asp:textbox></td>
		<td id="tdMax" width="8%">10</td>
	</tr>
</table>
<asp:literal id="Literal1" runat="server"></asp:literal>
<INPUT id="txtSliderPos" type="hidden" 	runat="server">
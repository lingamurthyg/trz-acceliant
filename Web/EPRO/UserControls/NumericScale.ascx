<%@ Control Language="C#" AutoEventWireup="true" Inherits="Acceliant.EPRO.UserControls.NumericScale" Codebehind="NumericScale.ascx.cs" %>


<table id="tblMain" style="VISIBILITY: visible;WIDTH: 60%;POSITION: relative;HEIGHT: 20px"
	cellSpacing="0" cellPadding="0" runat="server">
	<tr height="20">
		<td id="tdSliderImg"  vAlign="top" colSpan="3" align="left">
			<asp:textbox id="TextBox1" class="dhtmlxSlider" runat="server" style="width:97%"></asp:textbox>
            </td>
	</tr>
	<tr id="trSliderText">
		<td id="tdMin" align="left" width="8%">0</td>
		<td width="84%" align="right">&nbsp;&nbsp;
        </td>
		<td id="tdMax" align="right" width="8%">10</td>
	</tr>
</table>
<asp:literal id="Literal1" runat="server"></asp:literal>
<INPUT id="txtSliderPos" type="hidden" 	runat="server">
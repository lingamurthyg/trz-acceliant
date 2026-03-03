<%@ Control Language="C#" AutoEventWireup="true" Inherits="Acceliant.EPRO.UserControls.NumericSlider" Codebehind="NumericSlider.ascx.cs" %>


<table id="tblMain" style="VISIBILITY: visible;WIDTH: 60%;POSITION: relative;HEIGHT: 20px"
	cellSpacing="0" cellPadding="0" runat="server">
	<tr height="20">
		<td id="tdSliderImg"  vAlign="top" colSpan="3" align="left">
			<asp:textbox id="TextBox1" runat="server" style="width:97%"></asp:textbox>
<ajaxToolkit:SliderExtender  
    ID="SliderExtender1"  
    BoundControlID="slider1_display"  
    Decimals="0"  
    Minimum="0"  
    Maximum="255"  
    runat="server"  
    TargetControlID="TextBox1"  
    EnableHandleAnimation="true"  
    TooltipText="{0}">  
</ajaxToolkit:SliderExtender>  

            </td>
	</tr>
	<tr id="trSliderText">
		<td colSpan="3" align="center" width="100%">
        <%=strTable%>
        </td>
	</tr>
</table>
<asp:literal id="Literal1" runat="server"></asp:literal>
<INPUT id="txtSliderPos" type="hidden" 	runat="server">
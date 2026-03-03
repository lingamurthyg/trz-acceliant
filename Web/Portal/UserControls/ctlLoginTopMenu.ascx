<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ctlLoginTopMenu.ascx.cs" Inherits="Acceliant.Portal.LoginTopMenu" %>
		<table width="100%" border="0" cellspacing="0" cellpadding="0">
		    <tr>
				<td width="232" height="130" valign="baseline" align="left" ><asp:Image ID="imgLoginpg" ImageUrl="../Images/triallogo.png" runat="server" width="232" height="130" /></td>
				<td width="88">&nbsp;</td>
				<td align="right" class="tdnowrap">
                    <asp:Label ID="lblAcceliant" SkinID="ClinicalTrialSol" runat="server" Text="Acceliant"></asp:Label><font size="+2" color="#3A7EBF"><sup>TM</sup></font>&nbsp;<asp:Label
                        ID="lblAcceliantClinicalTrial" SkinID="ClinicalTrialSol" runat="server"></asp:Label><br /><br />
                   <%-- <asp:Label ID="lblTrial" runat="server" SkinID="Trial"></asp:Label><font face="Arial" size="+2" color="#3A7EBF"> - </font>
                    <asp:Label ID="lblTrialName" runat="server" SkinID="LoginTrialName" ></asp:Label></td>--%>
				<td width="17" align="right">&nbsp;</td>
			</tr>
		</table>


<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="HeaderControl.ascx.cs"
    Inherits="Acceliant.AcceliantMaster.UserControl.HeaderControl" %>
<table style="width:100%;" cellpadding="0" cellspacing="0" border="0">
    <tr>
        <td>
        <img src="~/images/separator.png" border="0" style="width:1px;height:48px"/>
         </td>
        <td align="right" style="width:60px;height:40px">
            <asp:Image ID="imgLogo" runat="server" ImageUrl="~/images/logo.png" Height="35px"/>
        </td>
        <td align="right" style="width:60px;height:40px"></td>
        <td align="left" style="width:27%">
         <asp:Image ID="imgUser"  runat="server" ImageUrl="~/images/user_photo.png" Height="42px"/>
         </td>
        </tr>
 </table>
        

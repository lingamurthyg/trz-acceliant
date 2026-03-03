<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TrialConfig.aspx.cs" Inherits="Acceliant.LMSWebService.TrialConfig" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <title>Trial configuration</title>
    <style type="text/css">
        .style1
        {
            width: 160px;
        }
    </style>
</head>
<body leftmargin="0">
    <form id="form1" runat="server">
  
    <table style=" width:35%; font-family:Tahoma; font-size:small; border-width:thin; border-style:solid"  cellpadding="5" align="center">
        <tr style="background-color: #3366CC;">
            <td colspan="2">
               <font color=white><b> Configure Acceliant trial with LMS </b></font></td>
        </tr>
        <tr>
            <td class="style1">
                Trial name</td>
            <td>
                <asp:TextBox ID="txtTrialname" runat="server" Width="175px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="style1">
                Trial code</td>
            <td>
                <asp:TextBox ID="txtTrialcode" runat="server" Width="175px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="style1">
                Username</td>
            <td>
                <asp:TextBox ID="txtUsername" runat="server" Width="175px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="style1">
                Password</td>
            <td>
                <asp:TextBox ID="txtPassword" runat="server" Width="175px" TextMode="Password"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="style1">
                &nbsp;</td>
            <td>
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" 
                    onclick="btnSubmit_Click" />
            </td>
        </tr>
    </table>
  
    </form>
</body>
</html>

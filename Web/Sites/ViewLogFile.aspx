<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewLogFile.aspx.cs" Inherits="Sites.ViewLogFile" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px">
    <form id="frmViewLogFile" runat="server">
    <table width="100%" border="0" cellpadding="2" cellspacing="2">
    <tr>
            <td class="tdnowrap">
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="tdnowrap" valign="bottom">
                            <!--<div class="page-icon" style="background:url('../images/users-icon.png');"></div>-->
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom" align="left">
                                        <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>                                    
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
    </table>
    <table width="100%" border="0" cellpadding="0" cellspacing="0">
    <tr>
    <td><asp:Label ID="lblMsg" runat="server" SkinID="FieldText"></asp:Label></td>
    </tr>
    </table>
    </form>
</body>
</html>

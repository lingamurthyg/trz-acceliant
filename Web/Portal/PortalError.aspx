<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PortalError.aspx.cs" Inherits="Acceliant.Portal.PortalError" ViewStateEncryptionMode="Always" %>
<%@ Register src="~/UserControls/ctlLoginTopMenu.ascx" tagname="ctlLoginTopMenu" tagprefix="uc1" %>
<%@ Register src="~/UserControls/ctlLoginFooter.ascx" tagname="ctlLoginFooter" tagprefix="uc2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    
     <script src='../Scripts/Common.js' language="javascript" type="text/javascript"> </script>
</head>
<body bgcolor="#FFFFFF" text="#000000" style="margin-left: 0px; margin-top: 0px;
    margin-right: 0px; margin-bottom: 0px;">
     <form id="hfrmPortalError" name="hfrmPortalError" runat="server">
    <table width="100%" border="0"  cellspacing="0" cellpadding="0" style="height:490px">
      <tr>
      <td> 
          <uc1:ctlLoginTopMenu ID="ctlLoginTopMenu1" runat="server" />
          </td>
      </tr>
        <tr>
            <td>
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                     <td valign="top">
                             <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr class="box_header">
                                   <td valign="middle">&nbsp;<b><asp:Label ID="lblErrorOcurred" SkinID="DashboardText" runat="server"></asp:Label></b></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr><td>&nbsp;</td></tr>
                    <tr><td>&nbsp;</td></tr>
                    <tr>
                        <td valign="top" style="height:490px">
                            <table width="80%" align="center" cellpadding="0" cellspacing="10" border="0">
                                <tr>
                                    <td valign="top">
                                        <table width="100%" cellpadding="2" cellspacing="2" align="center">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblMessage" runat="server" SkinID="FieldText"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td align="center">
                                                    <asp:Label ID="lblErrorMessage" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                              <td align="center">
                                                    <asp:Label ID="lblCustomerCareInfo" SkinID="FieldText" runat="server" ></asp:Label>
                                                </td>
                                            
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
        <td> 
            <uc2:ctlLoginFooter ID="ctlLoginFooter1" runat="server" />
            </td>
        </tr>
      </table>
  </form>    
</body>
</html>
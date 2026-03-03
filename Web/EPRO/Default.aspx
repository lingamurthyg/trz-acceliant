<%--//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : Default.aspx
//   CLASS NAME(S)	    : 
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 18-Sep-2010
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//////////////////////////////////////////////////////////////////////////////////--%>
<%@ Page Language="C#" AutoEventWireup="true" Inherits="Acceliant.EPRO.Default" Codebehind="Default.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Styles/Site.css" rel="Stylesheet" type="text/css" />
</head>
<body style="background-color:#FFFFFF">
    
    <form id="form1" runat="server">
    <div>
    
    <asp:Literal ID="Results" runat="server" />
    </div>
    <div id="dvError" runat="server" visible="false">
        <table width="100%">
            <tr height="22" >
                <td >
                </td>
            </tr>
        <tr><td>
		<table border=0 width="70%" class="tableBorder" bgcolor="#f1f5f8" align ="center" cellpadding="4" cellspacing="0" id="Table2" >
			<tr height="22" colspan=2 class="bg"><td valign="middle" class="fonth"><img src="Images/alert.png" align="middle"> &nbsp;Message</td></tr>
			<tr><td colspan=2 align ="left" class="mand"><asp:Label ID="lblMessage" runat="server" Visible="false"  Text=""></asp:Label></td></tr>
			<tr><td colspan=2 align ="left" class="font2"><asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
            </td></tr>			
		</table></td></tr></table>

    </div>
    </form>
</body>
</html>

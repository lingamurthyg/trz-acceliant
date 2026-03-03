<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FieldHelp.aspx.cs" Inherits="Acceliant.CRF.FieldHelp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title runat="server" id="pageTitle"></title>
    <script language="javascript" src="scripts\CRF.js" type="text/javascript"></script>
    <script language="javascript" src="scripts\Common.js" type="text/javascript"></script>
</head>
<body>
    <form id="frmChangeData" runat="server">
    <table id="changedatatable" cellpadding="4" cellspacing="0" width="100%" style="height:150px">
        <tr>
            <td>
                <asp:Label ID="lblHeader" runat="server" SkinID="HeaderTextBig"></asp:Label>
            </td>
        </tr>
        <tr><td style="height:10px">
            <asp:GridView ID="dbgFieldAudit" runat="server" SkinID="RegularGridView" 
                AutoGenerateColumns="False" Width="100%" 
                onrowdatabound="dbgFieldAudit_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="LOGINID" />
                    <asp:BoundField DataField="TIMESTAMP" />
                    <asp:BoundField DataField="DEVICETYPE" />
                    <asp:BoundField DataField="VERSIONID" />
                    <asp:BoundField DataField="OLDVALUE" />
                    <asp:BoundField DataField="VALUE" />
                    <asp:BoundField DataField="DESCRIPTION" />
                    <asp:BoundField DataField="COMMENTS" />
                </Columns>
            </asp:GridView>
            </td></tr>
        <tr>
          <td>
              &nbsp;</td>
        </tr>
             
    </table>
    </form>
</body>
</html>

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FieldAuditTrail.aspx.cs" Inherits="Acceliant.CRF.FieldAuditTrail" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title runat="server" id="pageTitle"></title>
    <script language="javascript" src="scripts\CRF.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\Common.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
</head>
<script type="text/javascript">
    $(document).ready(function () {
        /*dialogue box center align code*/
        jQuery.fn.center = function () {

            this.css("position", "absolute");
            this.css("top", Math.max(0, (($(window).height() - $(this).outerHeight()) / 2) + $(window).scrollTop()) + "px");
            this.css("left", Math.max(0, (($(window).width() - $(this).outerWidth()) / 2) + $(window).scrollLeft()) + "px");
            return this;
        }
        $(".dyn-color").css("background-color", "<%=strColor%>");
        $(".dyn-fore-color").css("color", "<%=strColor%>");
    });
    </script>
<body style="margin:0">
    <form id="frmAudit" runat="server">
    <table id="Audittable" cellpadding="4" cellspacing="0" style="width:100%;" class="crfTreeBackGroundColor">
        <tr>
            <td>
                <asp:Label ID="lblHeader" runat="server"  CssClass="textbold dyn-fore-color"></asp:Label>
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

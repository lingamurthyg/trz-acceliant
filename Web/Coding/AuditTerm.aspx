<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AuditTerm.aspx.cs" Inherits="Acceliant.Coding.AuditTerm" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
    <title></title>
</head>
<script type="text/javascript" src="../Scripts/jquery.min.js"></script>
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
<body style="margin-top: 0px; margin-bottom: 0px; margin-left: 0px; margin-right: 0px">
    <form id="frmAuditTerm" runat="server">
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="tdnowrap" valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>                
            </td>
        </tr>
        <tr style="height: 5px;">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td valign="top" align="center">
                            <asp:GridView ID="dbgAuditList" runat="server" Width="100%" CellPadding="1" CellSpacing="1"
                                BorderStyle="Solid" BorderWidth="0px" CssClass="GridViewStyle" GridLines="None"
                                HorizontalAlign="Left" ShowHeaderWhenEmpty="True">
                                <AlternatingRowStyle CssClass="GridViewAlternatingRowStyle" />
                                <HeaderStyle CssClass="GridViewHeaderStyle" HorizontalAlign="Center" VerticalAlign="Middle" />
                                <RowStyle CssClass="GridViewRowStyle" HorizontalAlign="Left" />
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="table_footer">
                            </div>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>

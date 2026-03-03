<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="JobAuditLog.aspx.cs" Inherits="Acceliant.Coding.JobAuditLog" %>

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
    <form id="frmJobAuditLog" runat="server">
    <table width="100%" cellpadding="0" cellspacing="0" class="TableBorder" style="height: 493px">
        <tr>
            <td class="RightTableHeaderTop" valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 28px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);"
                        valign="middle">
                        <td colspan="2">
                            <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                <tr>
                                    <td valign="middle" align="left" width="97%">
                                        &nbsp;<asp:Label ID="lblHeading" runat="server" SkinID="HeaderText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="15%">
                        </td>
                    </tr>                    
                    <tr>
                        <td colspan="4">
                            <table width="100%" cellpadding="2" cellspacing="1" align="center">
                                <tr>
                                    <td>
                                        <asp:GridView ID="dbgAuditList" runat="server" Width="100%" OnRowDataBound="dbgAuditList_RowDataBound"
                                            ShowHeaderWhenEmpty="True" SkinID="RegularGridView">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStatus" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDate" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>

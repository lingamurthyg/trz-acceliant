<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrintDraftandFinal.aspx.cs" Inherits="Acceliant.Queries.PrintDraftandFinal" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
<script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
<script language="javascript" type="text/javascript">
    function fnClose() {
        parent.document.getElementById("hinhRefreshWindow").value = "1";
        ClosePopup();
        return false;
    }
    function CheckCloseStatus() {
        var CloseStatus = document.getElementById('hinhCloseWindow').value;
        if (CloseStatus == "1") {
            parent.document.getElementById("hinhRefreshWindow").value = "1";
            ClosePopup();
        }
    }
</script>
    <style type="text/css">
        .style1
        {
            height: 24px;
        }
    </style>
<body style="margin-top:2px;margin-bottom:2px;margin-left:2px; margin-right:2px" onload="javascript:CheckCloseStatus();">
    <form id="hfrmPrintDraftandFinal" runat="server">
    <table width="100%" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td valign="top">
                <table align="center" width="97%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td style="width: 80%" valign="bottom">
                                        &#160;&#160;<asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height:10px;">
                    <td>
                    </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                        <table style="width: 100%;" cellpadding="1" cellspacing="0" border="0">
                        <tr>
                        <td align="left">
                            <span>
                                <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                            </span>
                        </td>
                        </tr>
                        </table>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td colspan="3" height="180px" valign="top">
                                        <table style="width: 99%" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 98%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblTableHeading" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="left">
                                                                                        <table style="width: 33%;" cellpadding="0" cellspacing="0" border="0">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblSelectReportTemplate" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblTemplateColon" runat="server" Text=":" SkinID="FieldBoldText"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="cboReportTemplate" runat="server">
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblDoYouWantTo" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:RadioButton ID="radPDF" runat="server" GroupName="ConvertQuery" CssClass="PageText"
                                                                                            Checked="True" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td class="style1">
                                                                                        <asp:RadioButton ID="radWord" runat="server" GroupName="ConvertQuery" CssClass="PageText" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="height: 5px;">
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="box_footer">
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 10px;" valign="top">
                                    <td>
                                    </td>
                                </tr>
                                <tr style="height: 20px;" valign="top">
                                    <td valign="top" align="left">
                                        <table width="10%" cellpadding="2" cellspacing="0" border="0">
                                            <tr valign="top">
                                                <td valign="top">
                                                    <asp:Button ID="cmdPrint" runat="server" onclick="cmdPrint_Click" />
                                                </td>
                                                <td valign="top">
                                                    <asp:Button ID="cmdPrintAndMarkReceived" runat="server" onclick="cmdPrintAndMarkReceived_Click" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="cmdCancel" runat="server" />
                                                    <asp:HiddenField ID="hinhCloseWindow" runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 10px;" valign="top">
                                    <td>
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

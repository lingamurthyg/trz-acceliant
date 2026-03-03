<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangeQueryStatus.aspx.cs" Inherits="Acceliant.Queries.ChangeQueryStatus" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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
        ClosePopup();
        return false;
    }
    function ClientValidationComments(val, args) {
        var errorMessage = document.getElementById('hinhCommentsErrMsg').value;
        var objComments = document.getElementById('txtComments');
        if (args.Value.length == 0) {
            val.errormessage = errorMessage;
            objComments.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        else {
            args.IsValid = true;
            objComments.className = 'textBox';
            parent.document.getElementById("hinhRefreshWindow").value = "1";
        }
        return;
    }
    function CheckCloseStatus() {
        var CloseStatus = document.getElementById('hinhCloseWindow').value;
        if (CloseStatus == "1") {
            //parent.document.location.href = parent.document.getElementById('hinhRefreshURL').value;
            ClosePopup();
        }
    }
</script>
<body style="margin-top:2px;margin-bottom:2px;margin-left:2px; margin-right:2px" onload="javascript:CheckCloseStatus();">
    <form id="frmGlobalUpdateDetail" runat="server">
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td valign="bottom"><br /></td>
                        </tr>
                        <tr>
                            <td valign="bottom">
                                <table cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="pageImage dyn-color" style="width:1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width:20px;height:20px;" />
                                        </td>
                                        <td style="width: 80%" valign="bottom">
                                            &nbsp;&nbsp;<asp:label id="lblHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="right" style="width: 1%">
                                &#160;
                            </td>
                        </tr>
                    </table>
            </td>
        </tr>
        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                <span>
                    <asp:ValidationSummary ID="vsumChangeStatus" runat="server" CssClass="mandatory" />
                </span>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%; height: 200px" align="center" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblSubHeading" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                        <td style="height:5px;">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblCommentsHeading" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                    </td>
                                                                    </tr>
                                                                    <tr>
                                                                    <td>
                                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                    <td>
                                                                        <asp:TextBox ID="txtComments" runat="server" TextMode="MultiLine" Rows="3" Width="50%"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:CustomValidator ID="vcstComments" runat="server" ClientValidationFunction="ClientValidationComments"
                                                                        ControlToValidate="txtComments" CssClass="mandatory" ValidateEmptyText="True" Display="Dynamic" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        <asp:HiddenField ID="hinhCommentsErrMsg" runat="server" />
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
                                                <td class="box_footer">
                                                </td>
                                            </tr>
                                        </table>
            </td>
        </tr>
        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                <tr>
                <td>
                <table style="width: 12%;" align="left" cellpadding="2" cellspacing="0">
                    <tr>
                        <td>
                            <asp:Button ID="cmdConfirm" runat="server" OnClick="cmdConfirm_Click" />
                        </td>
                        <td>
                            <asp:Button ID="cmdCancel" runat="server" />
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
        <asp:HiddenField ID="hinhCloseWindow" runat="server" />
    </form>
</body>
</html>

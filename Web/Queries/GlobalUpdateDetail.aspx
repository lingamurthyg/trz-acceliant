<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GlobalUpdateDetail.aspx.cs" Inherits="Acceliant.Queries.GlobalUpdateDetail" %>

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
        ClosePopup();
        return false;
    }
    function ClientValidationComments(imgCommentsAlertID, lblMessageID) {
        var errorMessage = document.getElementById('hinhCommentsErrMsg').value;
        var objComments = document.getElementById('txtComments');
        var ConfirmMsg = document.getElementById('hinhConfirmMsg').value;
        var objimgCommentsAlert = document.getElementById(imgCommentsAlertID);
        var objlblMessage = document.getElementById(lblMessageID);
        if (objComments.value.length == 0) {
            objComments.className = 'ValidtionStyle';
            objimgCommentsAlert.style.visibility = 'visible';
            objlblMessage.style.visibility = 'visible';
            objlblMessage.innerHTML = errorMessage;
            return false;
        }
        else {
            objlblMessage.value = '';
            objlblMessage.style.visibility = 'hidden';
            objComments.className = 'textBox';
            objimgCommentsAlert.style.visibility = 'hidden';
            if (confirm(ConfirmMsg)) {
                return true;
            }
            else
                return false;
        }
    }

    function UpdateParentStatus() {
        var UpdateStatus = document.getElementById('hinhCloseWindow').value;
        if (UpdateStatus == "1") {
            parent.document.location.href = "../Queries/GlobalUpdateList.aspx?PageSelected=GlobalUpdateList";
        }
    }

</script>

<body style="margin-top:2px;margin-bottom:2px;margin-left:2px; margin-right:2px" onload="javascript:UpdateParentStatus();">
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
                            <td align="right" style="width: 19%">
                                <asp:label id="lblMsgMandatory" runat="server" skinid="MandatoryText"></asp:label>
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
                            <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText" Visible="True"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%; height: 80px" align="center" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblNewValuesHeading" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                    <table class="userdetails_content" style="width: 100%; height: 60px" cellspacing="0"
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
                                                                        <asp:Label ID="lblNewValues" runat="server" SkinID="FieldBoldText"></asp:Label>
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
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <asp:GridView ID="dbgSiteList" runat="server" Width="100%" SkinID="RegularGridView" 
                    OnRowDataBound="dbgSiteList_RowDataBound"  ShowHeaderWhenEmpty="True">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblSite" runat="server" SkinId="GridRowLabel"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="30%" CssClass="Textpadding" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblApproval" runat="server" SkinId="GridRowLabel"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="30%" CssClass="Textpadding" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblSubjectID" runat="server" SkinId="GridRowLabel"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="40%" CssClass="Textpadding" />
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                    <td>
                        <asp:Label ID="lblCommentsHeading" runat="server" SkinID="FieldBoldText"></asp:Label>
                    </td>
                    </tr>
                    <tr>
                    <td>
                        <asp:Label ID="lblComments" runat="server" SkinID="FieldText"></asp:Label>
                    </td>
                    </tr>
                    <tr>
                    <td>
                    <table style="width: 100%;" align="left" cellpadding="1" cellspacing="0">
                    <tr>
                    <td>
                        <asp:TextBox ID="txtComments" runat="server" TextMode="MultiLine" Rows="3" 
                        Width="50%"></asp:TextBox>
                    </td>
                    <td>
                        <asp:Image ID="imgCommentsAlert" runat="server" Height="15px" Width="15px" />
                        <asp:HiddenField ID="hinhCommentsErrMsg" runat="server" />
                        <asp:HiddenField ID="hinhConfirmMsg" runat="server" />
                    </td>
                    </tr>
                    </table>
                    </td>
                    </tr>
                    <tr style="height: 3px;">
                        <td>
                        </td>
                    </tr>
                    <tr>
                    <td>
                    <table style="width: 10%;" align="left" cellpadding="2" cellspacing="0">
                    <tr>
                    <td>
                        <asp:Button ID="cmdUndo" runat="server" onclick="cmdUndo_Click" />
                    </td>
                    <td>
                        <asp:Button ID="cmdCancel" runat="server" Text="Button" />
                    </td>
                    </tr>
                    </table>
                    </td>
                    </tr>
                     <tr>
                    <tr style="height: 3px;">
                        <td>
                        </td>
                    </tr>
        <td>
            <asp:Label ID="lblAuditTrial" runat="server" SkinID="HeaderText"></asp:Label>
        </td>
        </tr>
                    <tr style="height: 3px;">
                        <td>
                        </td>
                    </tr>
                     <tr>
        <td>
        <asp:GridView ID="dbgAuditTrial" runat="server" Width="100%" SkinID="RegularGridView" 
                    OnRowDataBound="dbgAuditTrial_RowDataBound"  ShowHeaderWhenEmpty="True">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblUserName" runat="server" SkinId="GridRowLabel"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="20%" CssClass="Textpadding" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblAction" runat="server" SkinId="GridRowLabel"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="20%" CssClass="Textpadding" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblDateTime" runat="server" SkinId="GridRowLabel"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="25%" CssClass="Textpadding" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblComment" runat="server" SkinId="GridRowLabel"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="12%" CssClass="Textpadding" />
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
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

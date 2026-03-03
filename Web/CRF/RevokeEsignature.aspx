<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RevokeEsignature.aspx.cs"
    Inherits="Acceliant.Subjects.RevokeEsignature" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script type="text/javascript" language="javascript">
        function ClientValidationReason(val, args) {
            var errorMessage = document.getElementById('hinhErrMsg').value.split('|');
            var objReason = document.getElementById('txtReason');
            var objComment = args.Value;
            var Index = -1;
            if (objComment.length == 0)
                Index = 0;
            else if (objComment.length > 500)
                Index = 1;
            if (Index == -1) {
                args.IsValid = true;
                objReason.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objReason.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function CloseWindow() {
            if (document.getElementById('hinhClose').value == 1) {
                parent.location.href = "../CRF/SectionCRF.aspx?CRFOBJECTID=" + document.getElementById('hinhCRFObjectID').value + "&VISITID=" + document.getElementById('hinhVisitID').value + "&SECTIONID=" + document.getElementById('hinhSectionId').value;
                ClosePopup();
            }
        }  
        
    </script>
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
<body onload="CloseWindow()">
    <form id="hfrmSubjectVisitDelete" runat="server">
    <table width="100%" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td valign="top">
                <table align="center" width="97%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td style="width: 80%" valign="bottom">
                                        &nbsp;&nbsp;<asp:Label ID="lblRevokeESignatureHeader" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="right" style="width: 19%">
                            &nbsp;
                        </td>
                    </tr>
                    <tr style="height: 10px;">
                        <td>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="mandatory" />
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td colspan="3" height="100px" valign="top">
                                        <table style="width: 60%" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 98%; height: 100px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblComments" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                <table class="userdetails_content" style="width: 100%; height: 80px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 2%">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td height="32" style="width: 50%">
                                                                                        <asp:TextBox ID="txtReason" runat="server" Height="74px" TextMode="MultiLine" Width="328px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td style="width: 4%" colspan="2">
                                                                                        &nbsp;<asp:CustomValidator ID="vcstPassword" runat="server" ClientValidationFunction="ClientValidationReason"
                                                                                            ControlToValidate="txtReason" CssClass="mandatory" Text="&lt;img src='../Images/Alert.png' style='height:15px;width:15px' /&gt;"
                                                                                            ValidateEmptyText="True"></asp:CustomValidator>
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        &nbsp;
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
                                                    <asp:Button ID="cmdOk" runat="server" OnClick="cmdOk_Click" />
                                                </td>
                                                <td valign="top">
                                                    <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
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
    <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
    <asp:HiddenField ID="hinhVisitID" runat="server" />
    <asp:HiddenField ID="hinhSubjectID" runat="server" />
    <asp:HiddenField ID="hinhSectionId" runat="server" />
    <asp:HiddenField ID="hinhSectionName" runat="server" />
    <asp:HiddenField ID="hinhErrMsg" runat="server" />
    <asp:HiddenField ID="hinhClose" runat="server" />
    </form>
</body>
</html>

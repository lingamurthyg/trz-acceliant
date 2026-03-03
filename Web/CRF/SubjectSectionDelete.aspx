<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SubjectSectionDelete.aspx.cs" Inherits="Acceliant.Subjects.SubjectSectionDelete" %>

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
            else if (objComment.length > 150)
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
                if (document.getElementById('hinhType').value == "Delete") {
                    parent.location.href = "../CRF/SectionCRF.aspx?CRFOBJECTID=" + document.getElementById('hinhCRFObjectID').value + "&VISITID=" + document.getElementById('hinhVisitID').value + "&SECTIONID=" + document.getElementById('hinhSectionId').value;
                }
                else {                  
                    parent.location.href = "../Subjects/SubjectList.aspx?PageSelected=SubjectList";
                  //  parent.location.href = "../CRF/SectionCRF.aspx?TRANID=CT101&DELETEDVIEW=Y&CRFOBJECTID=" + document.getElementById('hinhCRFObjectID').value;
                }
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

        <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">

            <tr>
                <td>
                    <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td valign="bottom">
                                <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="tdnowrap" style="width: 30%">
                                            <asp:Label ID="lblDeleteSection" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        </td>
                                        <td class="tdnowrap" style="width: 5%">
                                            <asp:Label ID="lblDelete" runat="server" CssClass="page-heading dyn-fore-color" Visible="false"></asp:Label>
                                        </td>
                                        <td class="tdnowrap" style="width: 65%">
                                            <asp:Label ID="lblVisitAndSectionName" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="height: 10px;">
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr style="height: 10px;">
                            <td>
                                <asp:Label ID="lblWarningMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td>
                                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:ValidationSummary ID="vsumMessage" runat="server" class="mandatory" />
                                                        <asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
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
                                <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td>
                                            <table style="width: 20%" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td class="box_header" colspan="2">
                                                        <asp:Label ID="lblComments" runat="server" SkinID="DashboardText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr style="height: 3px">
                                                    <td colspan="2"></td>
                                                </tr>
                                                <tr class="dashboard_content" style="height: 10px">
                                                    <td colspan="2"></td>
                                                </tr>
                                                <tr class="dashboard_content">
                                                    <td colspan="2">
                                                        <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                            <tr>
                                                                <td width="20%">
                                                                    <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Rows="5" Width="330px"></asp:TextBox>
                                                                </td>
                                                                <td width="5%" valign="bottom">&nbsp;<asp:CustomValidator ID="vcstReason" runat="server"
                                                                    ClientValidationFunction="ClientValidationReason"
                                                                    ControlToValidate="txtReason" CssClass="mandatory"
                                                                    Text="&lt;img src='../Images/Alert.png' style='height:15px;width:15px' /&gt;"
                                                                    ValidateEmptyText="True"></asp:CustomValidator>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr class="dashboard_content" style="width: 2px">
                                                    <td colspan="2">&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="6">
                                                        <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                            <tr>
                                                                <td class="box_footer">&#160;
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr style="width: 1px">
                                                    <td colspan="2">&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellpadding="2" cellspacing="0" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Button ID="cmdDelete" runat="server" OnClick="cmdDelete_Click" />

                                                                </td>
                                                                <td></td>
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
                    </table>
                </td>
            </tr>
        </table>

        <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
        <asp:HiddenField ID="hinhVisitID" runat="server" />
        <asp:HiddenField ID="hinhSectionId" runat="server" />
        <asp:HiddenField ID="hinhSubjectID" runat="server" />
        <asp:HiddenField ID="hinhErrMsg" runat="server" />
        <asp:HiddenField ID="hinhClose" runat="server" />
        <asp:HiddenField ID="hinhType" runat="server" />
    </form>
</body>
</html>

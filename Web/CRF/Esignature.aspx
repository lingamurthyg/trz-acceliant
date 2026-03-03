<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Esignature.aspx.cs" Inherits="Acceliant.Subjects.Esignature" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
        <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script type="text/javascript" language="javascript">

       

        function ClientValidationLoginid(val, args) {
            var errorMessage = document.getElementById('hinhLoginID').value;
            var objUserName = document.getElementById('txtLogin');
            var objLogin = args.Value;
            var Index = -1;
            if (objLogin.length == 0)
                Index = 0;
            if (Index == -1) {
                args.IsValid = true;
                objUserName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage;
                objUserName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationPassword(val, args) {
            var errorMessage = document.getElementById('hinhPassword').value;
            var objUserPassword = document.getElementById('txtPassword');
            var objPassword = args.Value;
            var Index = -1;
            if (objPassword.length == 0)
                Index = 0;
            if (Index == -1) {
                args.IsValid = true;
                objUserPassword.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage;
                objUserPassword.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function CloseWindow() {
            var str;
            if (document.getElementById('hinhClose').value == "1") {
                if (document.getElementById('hinhEsigType').value == "SUBJECT") {
                    str = "../CRF/SectionCRF.aspx?CRFOBJECTID=" + document.getElementById('hinhCRFObjectID').value;
                }
                else
                {
                    str = "../CRF/SectionCRF.aspx?CRFOBJECTID=" + document.getElementById('hinhCRFObjectID').value + "&VISITID=" + document.getElementById('hinhVisitID').value + "&SECTIONID=" + document.getElementById('hinhSectionId').value;
                }
                parent.location.href = str;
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
                            <br />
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
                                        <asp:Label ID="lblESignatureHeader" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 10px;">
                        <td>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                <asp:ValidationSummary ID="vsumMessage" runat="server" CssClass="mandatory" />
                            </span>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:Label ID="lblSectionName" runat="server" SkinID="FieldText"></asp:Label>
                            </span>
                        </td>
                    </tr>
                    <asp:Panel ID="pnlSignSection" runat="server">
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
                                                                                &nbsp;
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
                                                                                        <td height="32">
                                                                                            &nbsp;<asp:Label ID="lblLoginId" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        </td>
                                                                                        <td style="width: 4%" class="field-text" colspan="2">
                                                                                            &nbsp;:
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtLogin" runat="server" Style="width: 122px"></asp:TextBox>
                                                                                        </td>
                                                                                        <td style="width: 2%">
                                                                                            <asp:CustomValidator ID="vcstLoginid" runat="server" ClientValidationFunction="ClientValidationLoginid"
                                                                                                ControlToValidate="txtLogin" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                        </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td style="width: 2%">
                                                                                                &nbsp;
                                                                                            </td>
                                                                                            <td height="32">
                                                                                                &nbsp;<asp:Label ID="lblPassword" runat="server" SkinID="FieldText"></asp:Label>
                                                                                            </td>
                                                                                            <td style="width: 4%" class="field-text" colspan="2">
                                                                                                &nbsp;:
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtPassword" runat="server" Style="width: 122px" TextMode="Password"
                                                                                                    ></asp:TextBox>
                                                                                            </td>
                                                                                            <td style="width: 2%">
                                                                                                <asp:CustomValidator ID="vcstPassword" runat="server" ClientValidationFunction="ClientValidationPassword"
                                                                                                    ControlToValidate="txtPassword" CssClass="mandatory" ValidateEmptyText="True"
                                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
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
                                                        <asp:Button ID="cmdSign" runat="server" OnClick="cmdSign_Click" />
                                                    </td>
                                                    <td valign="top">
                                                           <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" />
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
                    </asp:Panel>
                    <tr>
                    <td>
                    <asp:Panel ID="pnlSignedSection" runat="server">
                        <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                                <td align="center">
                                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <asp:Button ID="cmdOk" runat="server" OnClick="cmdOk_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    </td>
                    </tr>
                    <tr>
                    <td>
                    <asp:Panel ID="pnlSignedCRF" runat="server">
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
                                                                        <asp:Label ID="lblCreateFolderIn" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                                <td height="32" style="width: 16%">
                                                                                    &nbsp;<asp:Label ID="lblSignedBy" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                               <td style="width: 4%" class="field-text" colspan="2">
                                                                                    &nbsp;:
                                                                                </td>
                                                                                <td style="width: 40%">
                                                                                    <asp:Label ID="lblSignedByName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                                <td style="width: 2%" >
                                                                                    &nbsp;
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 2%">
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td height="32" style="width: 16%">
                                                                                    &nbsp;<asp:Label ID="lblSignedAt" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                               <td style="width: 4%" class="field-text" colspan="2">
                                                                                    &nbsp;:
                                                                                </td>
                                                                                <td style="width: 40%">
                                                                                    <asp:Label ID="lblSignedAtDateTime" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                                <td style="width: 2%" >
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
                                                <asp:Button ID="cmdRevoke" runat="server" OnClick="cmdRevoke_Click" />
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
                    </asp:Panel>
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
    <asp:HiddenField ID="hinhLoginID" runat="server" />
    <asp:HiddenField ID="hinhPassword" runat="server" />
    <asp:HiddenField ID="hinhClose" runat="server" />
    <asp:HiddenField ID="hinhEsigType" runat="server" />
    </form>
</body>
    <script language="javascript" type="text/javascript">
        function DisableButton() {
            document.getElementById("<%=cmdSign.ClientID%>").disabled = true;
    }
    window.onbeforeunload = DisableButton;
</script>
</html>


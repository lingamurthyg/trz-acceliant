<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LockUnLock.aspx.cs" Inherits="Acceliant.LockUnLock.LockUnLock" %>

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
    <script type="text/javascript" language="javascript">
        function fnCancel() {
            ClosePopup();
        }
        function SubjectValidate(QryProgress) {
            var t = true;
            var strreason = document.getElementById('txtResonValue').value;
            if (strreason.length <= 0) {
                var valMessage = document.getElementById('hinhErrMsg').value.split('|');
                document.getElementById('lblStatusMsg').innerHTML = valMessage[0];
                return false;
            }
            else {
                if (document.getElementById('hinhMode').value == "L") {
                    if (document.getElementById('hinhHasAnswerQueries').value == "false") {
                        if (document.getElementById('hinhHasQueries').value == "true" && QryProgress != "100") {
                            if (!confirm(document.getElementById('hinhQryClose').value)) {
                                t = false;
                            }
                        }
                        else {
                            if (!confirm(document.getElementById('hinhLockMsg').value)) {
                                t = false;
                            }
                            else {
                                t = true;
                            }
                        }
                    }
                    else {
                        alert(document.getElementById('hinhQryResolve').value);
                        t = false;
                    }
                }
                return t;
            }
        }        
        function Validate() {
            var strreason = document.getElementById('txtResonValue').value;
            if (strreason.length <= 0) {
                var valMessage = document.getElementById('hinhErrMsg').value.split('|');
                document.getElementById('lblStatusMsg').innerHTML = valMessage[0];
                return false;
            }
            var t = true;
            if (document.getElementById('hinhMode').value == "L") 
            {
                if (document.getElementById('hinhHasAnswerQueries').value == "false") 
                {
                    if (document.getElementById('hinhHasQueries').value == "true") 
                    {
                        if (!confirm(document.getElementById('hinhQryClose').value)) 
                        {
                            t = false;
                        }
                        else 
                        {
                            if (!confirm(document.getElementById('hinhLockMsg').value)) 
                            {
                                t = false;
                            }
                            else 
                            {
                                t = true;
                            }
                        }
                    }
                    else 
                    {
                        if (!confirm(document.getElementById('hinhLockMsg').value)) {
                            t = false;
                        }
                        else {
                            t = true;
                        }
                    }
                }
                else {
                    alert(document.getElementById('hinhQryResolve').value);
                    t = false;
                }
            }            
            return t;
        }
        function CloseWindow() {
            if (document.getElementById('hinhClose').value == 1) {
                if ("<%=strFromPage%>" == "VISIT" || "<%=strFromPage%>" == "SUBJECT") {
                    parent.location.href = "../CRF/SectionCRF.aspx?CRFOBJECTID=" + document.getElementById('hinhCRFObjectID').value;
                }
                else {
                    parent.location.href = "../CRF/SectionCRF.aspx?CRFOBJECTID=" + document.getElementById('hinhCRFObjectID').value + "&VISITID=" + document.getElementById('hinhVisitID').value + "&SECTIONID=" + document.getElementById('hinhSectionID').value;
                }
                ClosePopup();
            }
        }       
    </script>
<body onload="CloseWindow()">
    <form id="frmLockUnLock" runat="server">
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="tdnowrap" valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>&nbsp;
                                        <asp:Label ID="lblSubjectID" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label><asp:Label
                                            ID="lblSubjectIDVal" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        &nbsp;<asp:Label ID="lblInitials" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label><asp:Label
                                            ID="lblInitailsVal" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table width="99%" cellpadding="0" border="0" align="right">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <asp:ValidationSummary ID="vsumMessage" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <table width="100%" cellpadding="2" cellspacing="1" align="center">
                    <tr>
                        <td>
                            <asp:GridView ID="dbgLockUnLockList" runat="server" Width="100%" OnRowDataBound="dbgLockUnLockList_RowDataBound"
                                ShowHeaderWhenEmpty="True" SkinID="RegularGridView">
                                <Columns>
                                    <asp:TemplateField SortExpression="LOGINID">
                                        <HeaderTemplate>
                                            <table cellspacing="1">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderUserName" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblLoginID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="1">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderAction" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblAction" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="18%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="TIMESTAMP">
                                        <HeaderTemplate>
                                            <table cellspacing="1">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderDateTime" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="25%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="1">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderReason" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblReason" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="30%" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <asp:Panel ID="pnlLockUnLock" runat="server">
            <tr>
                <td>
                    <table style="width: 100%;" align="center" cellpadding="2" cellspacing="0" border="0">
                        <tr>
                            <td>
                                <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="tdnowrap" style="width: 100%" align="left">
                                            <table style="width: 50%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td class="box_header">
                                                        <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                            <tr>
                                                                <td style="width: 85%">
                                                                    <asp:Label ID="lblResonHeading" SkinID="DashboardText" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <table class="userdetails_content" style="width: 100%; height: 75px" cellspacing="0"
                                                            cellpadding="0" border="0">
                                                            <tr class="dashboard_content">
                                                                <td class="tdnowrap">
                                                                    <table style="width: 100%" cellpadding="5" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td class="tdnowrap" width="80%" align="left">
                                                                                <asp:TextBox ID="txtResonValue" runat="server" TextMode="MultiLine" Rows="5" Width="330px"></asp:TextBox>
                                                                                <asp:HiddenField ID="hinhErrMsg" runat="server" />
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
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <table width="100%" cellpadding="2" cellspacing="1" border="0">
                        <tr>
                            <td>
                                <asp:Button ID="cmdLockSubject" runat="server" CausesValidation="true" OnClick="cmdLockSubject_Click"
                                    Visible="False" />
                                <asp:Button ID="cmdLockVisit" runat="server" CausesValidation="true" OnClick="cmdLockVisit_Click"
                                    Visible="False" />
                                <asp:Button ID="cmdLockSection" runat="server" CausesValidation="true" OnClick="cmdLockSection_Click"
                                    Visible="False" />
                                <asp:Button ID="cmdLockField" runat="server" CausesValidation="true" OnClick="cmdLockField_Click"
                                    Visible="False" />
                                <asp:Button ID="cmdUnLock" runat="server" CausesValidation="true" OnClick="cmdUnLock_Click" />                                
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </asp:Panel>
    </table>
    <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
    <asp:HiddenField ID="hinhSubjectID" runat="server" />
    <asp:HiddenField ID="hinhScreeningID" runat="server" />
    <asp:HiddenField ID="hinhVisitID" runat="server" />
    <asp:HiddenField ID="hinhSectionID" runat="server" />
    <asp:HiddenField ID="hinhFieldID" runat="server" />
    <asp:HiddenField ID="hinhRowID" runat="server" />
    <asp:HiddenField ID="hinhComments" runat="server" />
    <asp:HiddenField ID="hinhHasQueries" runat="server" />
    <asp:HiddenField ID="hinhHasAnswerQueries" runat="server" />
    <asp:HiddenField ID="hinhQryClose" runat="server" />
    <asp:HiddenField ID="hinhQryResolve" runat="server" />
    <asp:HiddenField ID="hinhLockMsg" runat="server" />
    <asp:HiddenField ID="hinhMode" runat="server" />
    <asp:HiddenField ID="hinhClose" runat="server" />
    </form>
</body>
</html>

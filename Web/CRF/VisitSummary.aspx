<%@ Page Title="" Language="C#" MasterPageFile="~/CRF/CRF.Master" AutoEventWireup="true"
    CodeBehind="VisitSummary.aspx.cs" Inherits="Acceliant.CRF.VisitSummary" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="cphPageContent" runat="server">
    <script language="javascript" type="text/javascript">

    

        function OpenNotes(fromPage, crfobjectid, subjectid, screeningid, lockstatus, freezestatus, initials, sectionid, visitid, status, errmsg, secstatus, formflow, notes) {
            if (document.getElementById("hinhSiteStatus") != null) {
                if (document.getElementById("hinhSiteStatus").value == "C") {
                    alert(document.getElementById("hinhSiteClosedMsg").value);
                    return false;
                }
            }
            if ((status == "Incomplete" && fromPage == "Visit") || (secstatus == "Incomplete" && notes == "0") || formflow == "1") {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = errmsg;
                return false;
            }
            var fieldtest = '../NotesAttachments/Notes.aspx?FROMPAGE=' + fromPage + '&CRFOBJECTID=' + crfobjectid + '&SUBJECTID=' + subjectid + '&SCREENINGID=' + screeningid + '&VISITLOCKSTATUS=' + lockstatus + '&INITIALS=' + initials + '&VISITID=' + visitid + '&SECTIONID=' + sectionid + '&VISITFREEZESTATUS=' + freezestatus;
            ShowPopup(800, 500, fieldtest)
            return false;
        }
        function OpenAttachments(fromPage, crfobjectid, subjectid, screeningid, lockstatus, freezestatus, initials, sectionid, visitid, status, errmsg, secstatus, formflow, attachment) {
            if (document.getElementById("hinhSiteStatus") != null) {
                if (document.getElementById("hinhSiteStatus").value == "C") {
                    alert(document.getElementById("hinhSiteClosedMsg").value);
                    return false;
                }
            }
            if ((status == "Incomplete" && fromPage == "Visit") || (secstatus == "Incomplete" && attachment == "0") || formflow == "1") {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = errmsg;
                return false;
            }
            var fieldtest = '../NotesAttachments/Attachments.aspx?FROMPAGE=' + fromPage + '&CRFOBJECTID=' + crfobjectid + '&SUBJECTID=' + subjectid + '&SCREENINGID=' + screeningid + '&VISITLOCKSTATUS=' + lockstatus + '&INITIALS=' + initials + '&VISITID=' + visitid + '&SECTIONID=' + sectionid + '&VISITFREEZESTATUS=' + freezestatus;
            ShowPopup(800, 500, fieldtest)
            return false;
        }


        function OpenLockUnLock(fromPage, crfobjectid, subjectid, screeningid, lockstatus, initials, QryProcess, sitetype, sectionid, visitid, errMsgSectionLock, sectionstatus,visitstatus,secstatus,esigSecstatus) {
            if (document.getElementById("hinhSiteStatus") != null) {
                if (document.getElementById("hinhSiteStatus").value == "C") {
                    alert(document.getElementById("hinhSiteClosedMsg").value);
                    return false;
                }
            }
            var errorMsg = document.getElementById('<%=hinhErrMsg.ClientID%>').value;
            var esigstatus = document.getElementById('<%=hinhEsigStatus.ClientID%>').value;
            var PassStatusVal = '<%=strPassStatus%>';   
            var strMsg;
            if (fromPage == "Visit") {
                strMsg = errorMsg.split('|');
                if ('<%=strLockUnLockPermission%>' == '0') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[7];
                    return false;
                }

                else if ('<%=strCodingStatus%>' == 'True') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[0];
                    return false;
                }
                else if ('<%=strVisitStatus%>' == 'A') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[1];
                    return false;
                }
                else if ('<%=strVisitStatus%>' == 'E' && lockstatus == 'Locked') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[2];
                    return false;
                }
                else if ('<%=strVisitStatus%>' != 'I' && '<%=strVisitStatus%>' != 'C') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[3];
                    return false;
                }
                else if (esigstatus == 'True' && sitetype != 'P') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[4];
                    return false;
                }
                else if ('<%=strGlobalUpdateStatus%>' == 'true') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[5];
                    return false;
                }
                else if ('<%=strVisitStatus%>' == 'I' && '<%=strVisitStatus%>' == 'C' && sitetype == 'P' && PassStatusVal > "0") {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[6];
                    return false;
                }
            }
            else {
                strMsg = errMsgSectionLock.split('|');
                if ('<%=strLockUnLockPermission%>' == '0') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[0];
                    return false;
                }
                else if (secstatus == "Incomplete") {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[4];
                    return false;
                }
                else if ('<%=strVisitStatus%>' == "A") {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[5];
                    return false;
                }
                else if ((sectionstatus != "I") && (sectionstatus != "C")) {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[2];
                    return false;
                }
                else if ((esigSecstatus == "RQ") || (esigSecstatus == "IV")) {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[5];
                    return false;
                }


            }
            var fieldtest = '../LockUnLock/LockUnLock.aspx?FROMPAGE=' + fromPage + '&CRFOBJECTID=' + crfobjectid + '&SUBJECTID=' + subjectid + '&SCREENINGID=' + screeningid + '&SECTIONLOCKSTATUS=' + lockstatus + '&INITIALS=' + initials + '&QUERYPROGRESS=' + QryProcess + '&SITETYPE=' + sitetype + '&VISITID=' + visitid + '&SECTIONID=' + sectionid + '&FORMLOCKSTATUS=' + '<%=strCRFLockStatus%>' + '&VISITLOCKSTATUS=' + '<%=strVisitLockStatus%>';
            ShowPopup(800, 500, fieldtest)
            return false;
        }

        function OpenFreezeUnFreeze(fromPage, crfobjectid, subjectid, screeningid, freezestatus, initials, QryProcess, sitetype, sectionid, visitid, errMsgSectionfreeze, sectionstatus, visitstatus, secstatus, esigSecstatus) {
            if (document.getElementById("hinhSiteStatus") != null) {
                if (document.getElementById("hinhSiteStatus").value == "C") {
                    alert(document.getElementById("hinhSiteClosedMsg").value);
                    return false;
                }
            }
            var errorMsg = document.getElementById('<%=hinhErrMsg.ClientID%>').value;
            var esigstatus = document.getElementById('<%=hinhEsigStatus.ClientID%>').value;
            var PassStatusVal = '<%=strPassStatus%>';   
            var strMsg;
            if (fromPage == "Visit") {
                strMsg = errorMsg.split('|');
                if ('<%=strFreezeUnFreezePermission%>' == '0') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[7];
                    return false;
                }

                else if ('<%=strCodingStatus%>' == 'True') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[0];
                    return false;
                }
                else if ('<%=strVisitStatus%>' == 'A') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[1];
                    return false;
                }
                else if ('<%=strVisitStatus%>' == 'E' && freezestatus == 'Z') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[2];
                    return false;
                }
                else if ('<%=strVisitStatus%>' != 'I' && '<%=strVisitStatus%>' != 'C') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[3];
                    return false;
                }
                else if (esigstatus == 'True' && sitetype != 'P') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[8];
                    return false;
                }
                else if ('<%=strGlobalUpdateStatus%>' == 'true') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[5];
                    return false;
                }
                else if ('<%=strVisitStatus%>' == 'I' && '<%=strVisitStatus%>' == 'C' && sitetype == 'P' && PassStatusVal > "0") {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[6];
                    return false;
                }
            }
            else {
                strMsg = errMsgSectionfreeze.split('|');
                if ('<%=strFreezeUnFreezePermission%>' == '0') {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[0];
                    return false;
                }
                else if (secstatus == "Incomplete") {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[4];
                    return false;
                }
                else if ('<%=strVisitStatus%>' == "A") {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[5];
                    return false;
                }
                else if ((sectionstatus != "I") && (sectionstatus != "C")) {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[2];
                    return false;
                }
                else if ((esigSecstatus == "RQ") || (esigSecstatus == "IV")) {
                    document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[5];
                    return false;
                }


            }
            var fieldtest = '../FreezeUnFreeze/FreezeUnFreeze.aspx?FROMPAGE=' + fromPage + '&CRFOBJECTID=' + crfobjectid + '&SUBJECTID=' + subjectid + '&SCREENINGID=' + screeningid + '&SECTIONFREEZESTATUS=' + freezestatus + '&INITIALS=' + initials + '&QUERYPROGRESS=' + QryProcess + '&SITETYPE=' + sitetype + '&VISITID=' + visitid + '&SECTIONID=' + sectionid + '&FORMFREEZESTATUS=' + '<%=strCRFFreezeStatus%>' + '&VISITFREEZESTATUS=' + '<%=strVisitFreezeStatus%>';
                    ShowPopup(800, 500, fieldtest)
                    return false;
                }

        function CancelVisit(visitstatus) {
            if (document.getElementById("hinhSiteStatus") != null) {
                if (document.getElementById("hinhSiteStatus").value == "C") {
                    alert(document.getElementById("hinhSiteClosedMsg").value);
                    return false;
                }
            }
            if ('<%=strCancelUnCancelPermission%>' == '0') {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = '<%=strMsgCancelVisit%>';
                return false;
            }
            else {
                var strMsg;
                var errMsg;
                strMsg = '<%=strMsgAlert%>'.split('|');
                if (visitstatus != "Cancelled") {
                    errMsg = strMsg[0];
                }
                else {
                    errMsg = strMsg[1];
                }  
                    var objMsg;
                    objMsg = confirm(errMsg);
                    if (objMsg == false)
                        return false;
                    else
                        return true;
                  }
        }


        function DeleteVisit(crfobjectid, subjectid, screeningid, lockstatus, freezestatus, initials, sitetype, visitid, errMsg, versionid) {
            if (document.getElementById("hinhSiteStatus") != null) {
                if (document.getElementById("hinhSiteStatus").value == "C") {
                    alert(document.getElementById("hinhSiteClosedMsg").value);
                    return false;
                }
            }
            var strMsg = errMsg.split('|');
            var monitorstatus = document.getElementById('<%=hinhMoitorStatus.ClientID%>').value;
            var fieldlock;
            var PassStatusVal = '<%=strPassStatus%>';            

            if ('<%=strDeleteVisitPermission%>' == "0") {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[6];
                return false;
            }
            else if (monitorstatus == "True") {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[0];
                return false;
            }
            else if ('<%=strCodingStatus%>' == 'True') {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[1];
                return false;
            }
            else if (freezestatus == "Z") {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[8];
                return false;
            }
            else if (lockstatus == "L") {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[2];
                return false;
            }
            else if (fieldlock == "L") {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[3];
                return false;
            }
            else if ('<%=strGlobalUpdateStatus%>' == 'true') {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[4];
                return false;
            }
            else if (sitetype == 'P' && PassStatusVal > "0") {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[6];
                return false;
            }
            var fieldtest = '../CRF/SubjectVisitDelete.aspx?VERSIONID=' + versionid + '&CRFOBJECTID=' + crfobjectid + '&SUBJECTID=' + subjectid + '&SCREENINGID=' + screeningid + '&VISITID=' + visitid;
            ShowPopup(800, 500, fieldtest)
            return false;
        }

        function ClientValidationLoginid(val, args) {
            var errorMessage = document.getElementById('hinhEsignLoginIdMsg').value;
            var objUserName = document.getElementById('txtUsername');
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
            var errorMessage = document.getElementById('hinhEsignPasswordMsg').value;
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

        function IsUserTextempty() {
            var txtUsername = document.getElementById("txtUsername").value;
            var txtPassword = document.getElementById("txtPassword").value;
            if (txtUsername == '') {
                document.getElementById("lblErrorMessage1").innerText = document.getElementById("hinhEsignLoginIdMsg").value;
                return false;
            }
            else if (txtPassword == '') {
                document.getElementById("lblErrorMessage1").innerText = document.getElementById("hinhEsignPasswordMsg").value;
                return false;
            }
            else {
                document.getElementById("lblErrorMessage1").innerText = "";
            }
        }
        function getRefresh(CRFOBJECTID, VISITID, VERSIONID, SITETYPE, FORMFLOWAPPLICABLE) {
            var geturl = "";
            geturl = '../CRF/SectionCRF.aspx?CRFOBJECTID=' + CRFOBJECTID + '&VISITID=' + VISITID + '&VERSIONID=' + VERSIONID + '&SITETYPE=' + SITETYPE + '&FORMFLOWAPPLICABLE=' + FORMFLOWAPPLICABLE;
            parent.location.href = geturl;
        }
     

    </script>
     <script>
         window.onload = function () {
             window.scrollTo(0, 0);
         };

    </script>
    <table style="width:100%" cellpadding="0" cellspacing="0">
        <tr>
            <td  valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                 <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" class="subheader dyn-color">
                            <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                <tr>
                                     <td valign="middle" align="left" style="width: 5%" class="tdnowrap">
                                        <asp:Label ID="lblVisitSummaryHeading" runat="server" SkinID="DashboardText"></asp:Label>
                                     </td>
                                     <td valign="middle" align="left" style="width: 20%" class="tdnowrap">
                                        <asp:Label ID="lblVisitName" runat="server" SkinID="DashboardText"></asp:Label>
                                    </td>
                                    <td valign="middle" align="left" style="width: 5%" class="tdnowrap">
                                         <asp:Label ID="lblSubjectId" runat="server" SkinID="DashboardText"></asp:Label>
                                    </td>
                                    <td valign="middle" align="left" style="width: 20%" class="tdnowrap">
                                        <asp:Label ID="lblDBSubjectID" runat="server" SkinID="DashboardText"></asp:Label>
                                    </td>
                                    <td valign="middle" align="left" style="width: 5%" class="tdnowrap">
                                          <asp:Label ID="lblInitials" runat="server" SkinID="DashboardText"></asp:Label>
                                   <td valign="middle" align="left" style="width: 20%" class="tdnowrap">
                                        <asp:Label ID="lblDBInitials" runat="server" SkinID="DashboardText"></asp:Label>
                                   </td>
                                    <td align="left" style="width: 5%" class="tdnowrap">
                                        <asp:Label ID="lblStatus" runat="server" SkinID="DashboardText"></asp:Label>
                                    </td>
                                    <td valign="middle" align="left" style="width: 20%" class="tdnowrap">
                                        <asp:Label ID="lblDBStatus" runat="server" SkinID="DashboardText"></asp:Label>
                                    </td>
                                    <td valign="middle" align="left" style="width: 5%">
                                    <asp:ImageButton ID="imbAuditTrail" runat="server" Visible="false"/>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                   
                    <tr>
                        <td align="left">
                            <asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:LinkButton ID="lkbVisitAttachment" runat="server" CssClass="page-heading dyn-fore-color"></asp:LinkButton>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:LinkButton ID="lkbVisitNotes" runat="server" CssClass="page-heading dyn-fore-color"></asp:LinkButton>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <asp:GridView ID="dbgVisitSummary" runat="server" SkinID="RegularGridView" Width="99%"
                                AllowSorting="True" ShowHeaderWhenEmpty="True" OnRowDataBound="dbgVisitSummary_RowDataBound">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSectionName" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="30%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSectionStatus" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblOutStandQueries" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imbAddNotes" runat="server" /><asp:ImageButton ID="imbAddAttachments"
                                                runat="server" />
                                            <asp:ImageButton ID="imbFreezeUnFreeze" runat="server" />
                                            <asp:ImageButton ID="imbLockUnLock" runat="server" />
                                            <asp:HiddenField ID="hinhNotes" runat="server" />
                                            <asp:HiddenField ID="hinhAttach" runat="server" />
                                            <asp:HiddenField ID="hinhLockUnLock" runat="server" />
                                            <asp:HiddenField ID="hinhFreezeUnFreeze" runat="server" />
                                            <asp:HiddenField ID="hinhQueryStatus" runat="server" />
                                            <asp:HiddenField ID="hinhSectionID" runat="server" />
                                            <asp:HiddenField ID="hinhCoding" runat="server" />
                                            <asp:HiddenField ID="hinhSectionStatus" runat="server" />
                                            <asp:HiddenField ID="hinhEsigSecStatus" runat="server" />
                                            <asp:HiddenField ID="hinhSectionLabel" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="30%" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                    <td>&nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            <table style="width:100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td align="left">
                                        <asp:Button ID="cmdLock" runat="server" CssClass="ButtonStyle" />
                                        <asp:Button ID="cmdUnLock" runat="server" CssClass="ButtonStyle" />
                                        <asp:Button ID="cmdFreeze" runat="server" CssClass="ButtonStyle" />
                                        <asp:Button ID="cmdUnFreeze" runat="server" CssClass="ButtonStyle" />
                                        <asp:Button ID="cmdDelete" runat="server" CssClass="ButtonStyle" />
                                        <asp:Button ID="cmdCancel" runat="server" CssClass="ButtonStyle" 
                                            OnClick="cmdCancel_Click" />
                                        <asp:Button ID="cmdUncancel" runat="server" CssClass="ButtonStyle" 
                                            OnClick="cmdUncancel_Click" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    
    <table width="100%" cellpadding="0" cellspacing="0" border="0">
    <asp:Panel ID="pnlSignRevoke" runat="server">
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
                                                                                &nbsp;<asp:Label ID="lblEsignHeading" runat="server" SkinID="DashboardText"></asp:Label>                                                                            </td>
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
                                                                                            <asp:TextBox ID="txtUsername" runat="server" Style="width: 122px"></asp:TextBox>
                                                                                        </td>
                                                                                        <td style="width: 2%">
                                                                                            <asp:CustomValidator ID="vcstLoginid" runat="server" ClientValidationFunction="ClientValidationLoginid"
                                                                                                ControlToValidate="txtUsername" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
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
																							<td>
																							<asp:Label ID="lblErrorMessage1" ClientIDMode="Static" SkinID="MandatoryText" runat="server"></asp:Label>
																							</td>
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
														<asp:Button ID="btnEsign" ClientIDMode="Static" OnClick="btnEsign_Click"  SkinID="ButtonStyle" runat="server" />
                                                    </td>
                                                    <td valign="top">
														   <asp:Button ID="btnRevoke" ClientIDMode="Static" OnClick="btnRevoke_Click" SkinID="ButtonStyle" runat="server" />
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
        </table>
    <asp:HiddenField ID="hinhErrMsg" runat="server" />
    <asp:HiddenField ID="hinhEsigStatus" runat="server" />
    <asp:HiddenField ID="hinhMoitorStatus" runat="server" />
    <asp:HiddenField ID="hinhSecLock" runat="server" />
    <asp:HiddenField ID="hinhVisitStatus" runat="server" />
    <input type="hidden" id="hinhSiteStatus" name="hinhSiteStatus" value="<%=ViewState["SITESTATUS"].ToString()%>"/>
    <input type="hidden" id="hinhSiteClosedMsg" name="hinhSiteClosedMsg" value="<%=ViewState["SITECLOSEDMSG"].ToString()%>"/>
    <input type="hidden" id="hinhEsignPasswordMsg" value="<%=ViewState["ESIGNPASSWORDMSG"].ToString() %>" />
    <input type="hidden" id="hinhEsignLoginIdMsg" value="<%=ViewState["ESIGNLOGINIDMSG"].ToString() %>" />
    <script language="javascript" type="text/javascript">
        function Disablebutton() {
            document.getElementById("<%=btnEsign.ClientID %>").disabled = true;
            }
            window.onbeforeunload = Disablebutton;
    </script>
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="Users.master" AutoEventWireup="true" CodeBehind="CreateUpdateUser.aspx.cs" Inherits="Acceliant.Users.CreateUpdateUser" %>
<asp:Content ID="CreateUserContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script type="text/javascript" language="javascript">
        function AssignSubjects(txtClientId, valClientId) {
            var UserIds;
            var UserNames;
            var fieldtest;
            UserIds = document.getElementById(valClientId).value;
            UserNames = document.getElementById(txtClientId).value;
            fieldtest = '../Subjects/SubjectListPopUp.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&UserIds=' + UserIds + '&UserNames=' + UserNames;
            ShowPopup(700, 400, fieldtest);
            return false;
        }
        function ClientValidationFirstName(val, args) {
            var errorMessage = document.getElementById('<%=hinhFirstNameErrMsg.ClientID%>').value.split('|');
            var objFirstName = document.getElementById('<%=txtFirstName.ClientID%>');
            var Index = -1;
            var FirstName = args.Value;
            if (FirstName.length == 0)
                Index = 0;
            else if (!ValidateName(FirstName))
                Index = 2;
            if (Index == -1) {
                args.IsValid = true;
                objFirstName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objFirstName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }

        function ClientValidationLastName(val, args) {
            var errorMessage = document.getElementById('<%=hinhLastNameErrMsg.ClientID%>').value.split('|');
            var objLastName = document.getElementById('<%=txtLastName.ClientID%>');
            var Index = -1;
            var LastName = args.Value;
            if (LastName.length == 0)
                Index = 0;
            else if (!ValidateName(LastName))
                Index = 2;
            if (Index == -1) {
                args.IsValid = true;
                objLastName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objLastName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationTitle(val, args) {
            var errorMessage = document.getElementById('<%=hinhTitleErrMsg.ClientID%>').value.split('|');
            var objTitle = document.getElementById('<%=txtTitle.ClientID%>');
            var Index = -1;
            var Title = args.Value;
            if (!ValidateName(Title))
                Index = 1;
            if (Index == -1) {
                args.IsValid = true;
                objTitle.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objTitle.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationLoginID(val, args) {
            var errorMessage = document.getElementById('<%=hinhLoginIdErrMsg.ClientID%>').value.split('|');
            var objLoginID = document.getElementById('<%=txtLoginId.ClientID%>');
            var Index = -1;
            var LoginID = args.Value;
            if (LoginID.length == 0)
                Index = 0;
            else if (LoginID.length > 100 || LoginID.length < 5)
                Index = 1;
            else if (LoginID == 'system')
                Index = 2;
            else if (!ValidateLoginID(LoginID))
                Index = 3;
            else if (LoginID.charAt(LoginID.length - 1) == '_')
                Index = 4;
            else if (!HasSpecialCharactersAndNumbers(LoginID.charAt(0)))
                Index = 5;
            if (Index == -1) {
                args.IsValid = true;
                objLoginID.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objLoginID.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }

        function ClientValidationPassword(val, args) {
            var errorMessage = document.getElementById('<%=hinhPasswordErrMsg.ClientID%>').value.split('|');
            var objPassword = document.getElementById('<%=txtLoginPasword.ClientID%>');
            var Password = args.Value;
            if ('<%=strMode%>' != '' && Password.length == 0) {
                args.IsValid = true;
                return;
            }
            var Index = -1;
            if (Password.length == 0)
                Index = 0;           
            else if (!isNumberInBag(Password, '0123456789'))
                Index = 2;
            else if (Password.length > 50 || Password.length < 8)
                Index = 3;
            if (Index == -1) {
                args.IsValid = true;
                objPassword.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objPassword.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }

        function ClientValidationConfirmPassword(val, args) {
            var errorMessage = document.getElementById('<%=hinhConfirmPasswordErrMsg.ClientID%>').value.split('|');
            var objPassword = document.getElementById('<%=txtLoginPasword.ClientID%>');
            var objConfirmPassword = document.getElementById('<%=txtConfirmPassword.ClientID%>');
            var Password = args.Value;
            if ('<%=strMode%>' != '' && (objPassword.value.length == 0 && objConfirmPassword.value.length == 0)) {
                args.IsValid = true;
                return;
            }
            var Index = -1;
            if (objPassword.value != objConfirmPassword.value)
                Index = 0;
            if (Index == -1) {
                args.IsValid = true;
                objConfirmPassword.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objConfirmPassword.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }       
        function ClientValidationRole(val, args) {
            var errorMessage = document.getElementById('<%=hinhRoleErrMsg.ClientID%>').value.split('|');
            var objRole = document.getElementById('<%=cboRole.ClientID%>');
            var Index = -1;
            var Role = args.Value;         
            if (Role.length == 0)
                Index = 0;
            if (Index == -1) {
                args.IsValid = true;
                objRole.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objRole.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationSites(val, args) {
            var errorMessage = document.getElementById('<%=hinhSitesErrMsg.ClientID%>').value.split('|');
            var objSelectedSites = document.getElementById('<%=txtSelectedSites.ClientID%>');
            var objRole = document.getElementById('<%=cboRole.ClientID%>');
            var Index = -1;
            var SelectedSites = args.Value;
            if (objRole.value != "12") {
                if (SelectedSites.length == 0)
                    Index = 0;
            }
            if (Index == -1) {
                args.IsValid = true;
                objSelectedSites.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objSelectedSites.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationTrials(val, args) {
            var errorMessage = document.getElementById('<%=hinhTrialsErrMsg.ClientID%>').value.split('|');
            var objSelectedTrials = document.getElementById('<%=txtSelectedTrials.ClientID%>');
            var objRole = document.getElementById('<%=cboRole.ClientID%>');
            var Index = -1;
            var SelectedTrials = args.Value;
            if (objRole.value != "12") {
                if (SelectedTrials.length == 0)
                    Index = 0;
            }
            if (Index == -1) {
                args.IsValid = true;
                objSelectedTrials.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objSelectedTrials.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationPhoto(val, args) {
            var errorMessage = document.getElementById('<%=hinhPhotoErrMsg.ClientID%>').value.split('|');
            var objFuPicture = document.getElementById('<%=fuPicture.ClientID%>');
            var picture = objFuPicture.value.toLowerCase();
            var Index = -1;
            if (picture.length != 0) {
                var sFileExt = picture.substring(picture.lastIndexOf('.') + 1).toLowerCase();
                if ((sFileExt != 'gif') && (sFileExt != 'jpg') && (sFileExt != 'jpeg') && (sFileExt != 'jpe') && (sFileExt != 'bmp')) {
                    Index = 0;
                }
                else if (picture.length > 256) {
                    Index = 1;
                }
            }
            if (Index == -1) {
                args.IsValid = true;
                objFuPicture.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objFuPicture.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }

        function ClientValidationEMail(val, args) {
            var errorMessage = document.getElementById('<%=hinhEMailErrMsg.ClientID%>').value.split('|');
            var objEMail = document.getElementById('<%=txtEMail.ClientID%>');
            var Index = -1;
            var Email = objEMail.value.toLowerCase();            
            if (Email.length == 0)
                Index = 5;              
            else if (IsEmailValid(Email)==false) 
                Index = 0;            
            else if (!HasSpecialCharactersAndNumbers(Email.charAt(0)))
                Index = 4;
            if (Index == -1) {
                args.IsValid = true;
                objEMail.className = 'textBox';
            }
            else {              
                val.errormessage = errorMessage[Index];
                objEMail.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationFax(val, args) {
            var errorMessage = document.getElementById('<%=hinhFaxErrMsg.ClientID%>').value.split('|');
            var objFax = document.getElementById('<%=txtFax.ClientID%>');
            var Index = -1;
            var Fax = args.Value;
            if (Fax.length == 0) {
                args.IsValid = true;
                return;
            }

            if (IsValidPhone(Fax)) {
                args.IsValid = true;
                objFax.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[0];
                objFax.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }

        function ClientValidationWorkPhone(val, args) {
            var errorMessage = document.getElementById('<%=hinhOtherPhoneErrMsg.ClientID%>').value.split('|');
            var objOtherPhone = document.getElementById('<%=txtWorkPhone.ClientID%>');
            var Index = -1;
            var OtherPhone = args.Value;
            if (OtherPhone.length == 0) {
                args.IsValid = true;
                return;
            }
            if (IsValidPhone(OtherPhone)) {
                args.IsValid = true;
                objOtherPhone.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[0];
                objOtherPhone.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationMobilePhone(val, args) {
            var errorMessage = document.getElementById('<%=hinhWorkPhoneErrMsg.ClientID%>').value.split('|');
             var objMobilePhone = document.getElementById('<%=txtOtherPhone.ClientID%>');
             var Index = -1;
             var MobilePhone = args.Value;
             if (MobilePhone.length == 0)
                 Index = 1;
             else if (IsValidPhone(MobilePhone) == false)
                 Index = 0;
             if (Index == -1) {
                 args.IsValid = true;
                 objMobilePhone.className = 'textBox';
             }
             else {
                 val.errormessage = errorMessage[Index];
                 objMobilePhone.className = 'ValidtionStyle';
                 args.IsValid = false;
             }
             return;
         }     

        function fnPrint() {
            window.print();
            return false;
        }
        function openSubjectWindow(txtClientId, valClientId) {
            var SubjectIds;
            var SubjectText;
            var fieldtest;
            SubjectIds = document.getElementById(valClientId).value;
            SubjectText = document.getElementById(txtClientId).value;
            return false;
        }
        function openSiteWindow(txtClientId, valClientId) {
            var SiteIds;
            var SiteIdentifier;
            var fieldtest;
            SiteIds = document.getElementById(valClientId).value;
            SiteIdentifier = document.getElementById(txtClientId).value;            
            fieldtest = '../Sites/SitesPopup.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&SiteIDs=' + SiteIds + '&SiteIdentifiers=' + SiteIdentifier + '&SelectionMode=M';
            ShowPopup(720, 400, fieldtest);
            return false;
        }
        function openADUserListWindow(txtFirstName, txtLastName, txtLoginId, txtEmailId, txtPhone, txtFax, txtLoginPasword, txtConPwd, txtUserType) {
            var fieldtest;
            fieldtest = '../Users/ADUserList.aspx?FirstName=' + txtFirstName + '&LastName=' + txtLastName + '&ADLoginID=' + txtLoginId + '&EmailID=' + txtEmailId + '&Phone=' + txtPhone + '&Fax=' + txtFax + '&Password=' + txtLoginPasword + '&ConfPwd=' + txtConPwd + '&UserType=' + txtUserType;
            ShowPopup(600, 640, fieldtest);
            return false;
        }
        function openGroupWindow(txtClientId, valClientId) {
            var GroupIds;
            var GroupName;
            var fieldtest;
            GroupIds = document.getElementById(valClientId).value;
            GroupName = document.getElementById(txtClientId).value;
            fieldtest = '../Sites/SiteGroupListPopup.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&GrpIds=' + GroupIds + '&GrpNames=' + GroupName;
            ShowPopup(700, 400, fieldtest);
            return false;
        }
        function openTrialWindow(txtClientId, valClientId) {
            var TrialIds;
            var TrialName;

            var fieldtest;
            TrialName = document.getElementById(txtClientId).value;
            TrialIds = document.getElementById(valClientId).value;

            if (TrialIds == "") {
                TrialName = "";
            }
            fieldtest = '../TrialManagement/UserTrialsPopup.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&TrialIDs=' + TrialIds + '&TrialName=' + TrialName + '&FromPage=UserList';
            ShowPopup(720, 400, fieldtest);
            return false;
        }


        function SetSelectTrials(txtSelectedTrials, hinhSelectedTrialIDs) {
            document.getElementById(txtSelectedTrials).readOnly = true;
            openTrialWindow(txtSelectedTrials, hinhSelectedTrialIDs);
            return false;
        }

        function SetSelectAll(txtSelectedSites, hinhAssignSiteType, txtExcludeSites, hinhExcludeSiteIDs, cmdExcludeSite, cmdExcludeReset) {
            document.getElementById(txtExcludeSites).value = '';
            document.getElementById(hinhExcludeSiteIDs).value = '';
            document.getElementById(hinhAssignSiteType).value = 'ALL';
            document.getElementById(txtSelectedSites).value = '<%=strAllLocalized%>';
            document.getElementById(txtSelectedSites).readOnly = true;
            document.getElementById(txtExcludeSites).readOnly = false;
            document.getElementById(txtExcludeSites).disabled = false;
            document.getElementById(cmdExcludeSite).disabled = false;
            document.getElementById(cmdExcludeReset).disabled = false;
            //document.getElementById(radSelectSites).checked = false;
            //document.getElementById(radSelectGroups).checked = false;
            return false;
        }
        function SetSelectGroup(objVal, txtSelectedSites, hinhSelectedSiteIDs, hinhAssignSiteType, txtExcludeSites, hinhExcludeSiteIDs, cmdExcludeSite, cmdExcludeReset) {
            document.getElementById(txtSelectedSites).value = '';
            document.getElementById(txtExcludeSites).value = '';
            document.getElementById(hinhSelectedSiteIDs).value = '';
            document.getElementById(hinhExcludeSiteIDs).value = '';
            document.getElementById(hinhAssignSiteType).value = objVal;
            document.getElementById(txtSelectedSites).readOnly = false;
            document.getElementById(txtExcludeSites).readOnly = true;
            document.getElementById(cmdExcludeSite).disabled = true;
            document.getElementById(cmdExcludeReset).disabled = true;
            document.getElementById(txtSelectedSites).disabled = true;
            //if (document.getElementById(radSelectAll) != null)
            //    document.getElementById(radSelectAll).checked = false;
            //document.getElementById(radSelectSites).checked = false;
            openGroupWindow(txtSelectedSites, hinhSelectedSiteIDs);
            return false;
        }
        function SetExcludeSitesStatus(objVal, txtSelectedSites, hinhSelectedSiteIDs, hinhAssignSiteType, txtExcludeSites, hinhExcludeSiteIDs, cmdExcludeSite, cmdExcludeReset) {
            if (objVal == '' || objVal.toUpperCase() != '<%=strAllLocalized%>') {   
                if (document.getElementById(txtSelectedSites).value == 'ALL')
                    document.getElementById(hinhSelectedSiteIDs).value = '';
                if (document.getElementById(hinhSelectedSiteIDs).value == '')
                    document.getElementById(txtSelectedSites).value = '';                              
                document.getElementById(txtExcludeSites).value = '';              
                document.getElementById(hinhExcludeSiteIDs).value = '';
                document.getElementById(hinhAssignSiteType).value = objVal;
                document.getElementById(txtSelectedSites).readOnly = false;
                document.getElementById(txtExcludeSites).disabled = true;
                document.getElementById(txtExcludeSites).readOnly = true;
                document.getElementById(cmdExcludeSite).disabled = true;
                document.getElementById(cmdExcludeReset).disabled = true;               

                if (objVal == 'SITE') {
                    document.getElementById(txtSelectedSites).disabled = false;
                    document.getElementById(txtExcludeSites).disabled = false;                    
                    openSiteWindow(txtSelectedSites, hinhSelectedSiteIDs);
                }
                else if (objVal == 'GROUP') {
                    document.getElementById(txtSelectedSites).disabled = true;
                    openGroupWindow(txtSelectedSites, hinhSelectedSiteIDs);
                }
            }
            return false;
        }

        function CheckExcludeSites(txtSelectedSites, txtExcludeSites, hinhExcludeSiteIDs, cmdExcludeSite, cmdExcludeReset) {
            var objVal;
            objVal = document.getElementById(txtSelectedSites).value;
            if (objVal == '' || objVal.toUpperCase() != '<%=strAllLocalized%>') {
                document.getElementById(txtExcludeSites).value = "";
                document.getElementById(hinhExcludeSiteIDs).value = "";
                document.getElementById(txtExcludeSites).readOnly = true;
                document.getElementById(cmdExcludeSite).disabled = true;
                document.getElementById(cmdExcludeReset).disabled = true;
            }
            else {
                document.getElementById(txtExcludeSites).value = '';
                document.getElementById(hinhExcludeSiteIDs).value = '';
                document.getElementById(txtExcludeSites).readOnly = false;
                document.getElementById(cmdExcludeSite).disabled = false;
                document.getElementById(cmdExcludeReset).disabled = false;
            }
            return false;
        }
        /*function CheckSubjects(pnlSubject, lstRole, txtSelectSites, hinhSelectSiteIDs, txtExcludedSites, hinhExcludedSiteIDs, txtSelectedSubjects, hinhSelectedSubjectIDS, radSelectAll, radSelectSites, radSelectGroups, radReset, cmdExcludeSite, cmdExcludeReset, hinhAssignSiteType) {*/
        function CheckSubjects(pnlSubject, lstRole, txtSelectSites, hinhSelectSiteIDs, txtExcludedSites, hinhExcludedSiteIDs, txtSelectedSubjects, hinhSelectedSubjectIDS, radSelectAll, radSelectSites, radSelectGroups, cmdExcludeSite, cmdExcludeReset, hinhAssignSiteType) {
            var objSubjectDiv = document.getElementById(pnlSubject);
            var objRole = document.getElementById(lstRole);
            if (objRole.value == "12") {
                //objSubjectDiv.style.display = "";
                document.getElementById(txtSelectSites).value = "";
                document.getElementById(hinhSelectSiteIDs).value = "";
                document.getElementById(txtExcludedSites).value = "";
                document.getElementById(hinhExcludedSiteIDs).value = "";
                //if (document.getElementById(radSelectAll) != null)
                //    document.getElementById(radSelectAll).checked = false;
                //document.getElementById(radSelectSites).checked = false;
                //document.getElementById(radSelectGroups).checked = false;
                document.getElementById(txtExcludedSites).readOnly = true;
                document.getElementById(cmdExcludeSite).disabled = true;
                document.getElementById(cmdExcludeReset).disabled = true;
                document.getElementById(txtSelectSites).readOnly = true;
                document.getElementById(radSelectAll).disabled = true;
                document.getElementById(radSelectSites).disabled = true;
                document.getElementById(radSelectGroups).disabled = true;
                document.getElementById(hinhAssignSiteType).value = "SUBJECT";
            }
            else {
                objSubjectDiv.style.display = "none";
                document.getElementById(txtSelectedSubjects).value = "";
                document.getElementById(hinhSelectedSubjectIDS).value = "";
                document.getElementById(txtSelectSites).readOnly = false;
                document.getElementById(radSelectAll).disabled = false;
                document.getElementById(radSelectSites).disabled = false;
                document.getElementById(radSelectGroups).disabled = false;
                document.getElementById(hinhAssignSiteType).value = "ALL";
            }
            return false;
        }

        function SiteReset(txtSelectedSites, hinhAssignSiteType, txtExcludeSites, hinhExcludeSiteIDs, cmdExcludeSite, cmdExcludeReset, radSelectAll, radSelectSites, radSelectGroups, radReset) {
            document.getElementById(txtSelectedSites).value = '';
            document.getElementById(txtExcludeSites).value = '';
            document.getElementById(hinhExcludeSiteIDs).value = '';
            document.getElementById(txtExcludeSites).readOnly = true;
            document.getElementById(txtExcludeSites).disabled = true;
            document.getElementById(cmdExcludeSite).disabled = true;
            document.getElementById(cmdExcludeReset).disabled = true;
            if (document.getElementById(radSelectAll) != null) {
                document.getElementById(hinhAssignSiteType).value = 'ALL';
                document.getElementById(radSelectAll).checked = false;
            }
            else {
                document.getElementById(hinhAssignSiteType).value = '';
            }
            document.getElementById(radSelectSites).checked = false;
            document.getElementById(radSelectGroups).checked = false;
            return false;
        }

        function ExcludeSiteReset(txtSelectedSites, hinhAssignSiteType, txtExcludeSites, hinhExcludeSiteIDs, cmdExcludeSite, cmdExcludeReset) {
            document.getElementById(txtExcludeSites).value = '';
            document.getElementById(hinhExcludeSiteIDs).value = '';
            document.getElementById(txtExcludeSites).readOnly = false;
            return false;
        }
        function SelectExcludeSites(txtSelectedSites, hinhAssignSiteType, txtExcludeSites, hinhExcludeSiteIDs, cmdExcludeSite, cmdExcludeReset) {
            document.getElementById(txtExcludeSites).readOnly = false;
            openSiteWindow(txtExcludeSites, hinhExcludeSiteIDs);
            return false;
        }
        function SelectSubjects(txtSelectedSites, hinhAssignSiteType, txtExcludeSites, hinhExcludeSiteIDs, txtSelectSubjects, hinhSelectSubjectIDs) {
            document.getElementById(txtSelectSubjects).readOnly = false;
            openSubjectWindow(txtSelectSubjects, hinhSelectSubjectIDs);
            return false;
        }

        function ValidateStatusChange(strcboStatusClientID, strMsgActivationConfirmation, strMsgSuspendConfirmation, strMsgDeleteConfirmation, strExistingStatus) {
            var SelectedStatus;
            var objcboStatus;
            objcboStatus = document.getElementById(strcboStatusClientID);
            SelectedStatus = objcboStatus.value;
            if (strExistingStatus != SelectedStatus) {
                if (SelectedStatus == "1") {
                    if (confirm(strMsgActivationConfirmation))
                        return true;
                    else {
                        objcboStatus.value = strExistingStatus;
                        return false;
                    }
                }
                if (SelectedStatus == "0") {
                    if (confirm(strMsgSuspendConfirmation))
                        return true;
                    else {
                        objcboStatus.value = strExistingStatus;
                        return false;
                    }
                }
                if (SelectedStatus == "2") {
                    if (confirm(strMsgDeleteConfirmation))
                        return true;
                    else {
                        objcboStatus.value = strExistingStatus;
                        return false;
                    }
                }
            }
        }

    </script>
    <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table width="97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
                      {
                    %>
                    <tr style="height: 30px;">
                        <td></td>
                    </tr>
                    <%} %>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="middle" align="left" style="width: 100%" colspan="4">
                                        <table style="width: 99%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td valign="bottom">
                                                    <br />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="bottom">
                                                    <table cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                                                <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                                            </td>
                                                            <td style="width: 80%" valign="bottom">&nbsp;&nbsp;<asp:Label ID="lblCreateUserHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td align="left" style="width: 19%">
                                                    <asp:Label ID="lblMsgMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <span>
                                            <asp:ValidationSummary ID="vsumUser" runat="server" CssClass="mandatory" />
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <span>
                                            <asp:Label ID="lblMsgStatus" runat="server" SkinID="MandatoryText"></asp:Label>&nbsp;
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" style="width: 45%" height="300px" valign="top">
                                        <table width="100%" cellpadding="0" border="0">
                                            <tr>
                                                <td style="width: 100%" valign="top">
                                                    <table width="100%" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblUserDetails" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblFirstName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtFirstName" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhFirstNameErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:CustomValidator ID="vcstFirstName" runat="server" ClientValidationFunction="ClientValidationFirstName"
                                                                                            ControlToValidate="txtFirstName" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:ImageButton ID="imbADUserList" runat="server" CausesValidation="False" Height="20px"
                                                                                            Width="20px" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblLastName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtLastName" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhLastNameErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td colspan="2" align="left">
                                                                                        <asp:CustomValidator ID="vcstLastName" runat="server" ClientValidationFunction="ClientValidationLastName"
                                                                                            ControlToValidate="txtLastName" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblTitle" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTitle" runat="server" Width="208px" MaxLength="24" placeholder="(ex. M.D, Ph.D., etc)"></asp:TextBox>
                                                                                        <br />
                                                                                        <asp:Label ID="lblTitleExample" runat="server" SkinID="FieldText" Visible="False"></asp:Label>
                                                                                        <asp:HiddenField ID="hinhTitleErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td colspan="2" align="left">
                                                                                        <asp:CustomValidator ID="vcstTitle" runat="server" ClientValidationFunction="ClientValidationTitle"
                                                                                            ControlToValidate="txtTitle" CssClass="mandatory" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblPicture" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:FileUpload ID="fuPicture" runat="server" Width="212px" />
                                                                                        <asp:HiddenField ID="hinhPhotoErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td colspan="2" align="left">
                                                                                        <asp:CustomValidator ID="vcstPhoto" runat="server" ClientValidationFunction="ClientValidationPhoto"
                                                                                            ControlToValidate="fuPicture" CssClass="mandatory" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                     <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblEMail" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtEMail" runat="server" Width="208px" MaxLength="255"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhEMailErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td colspan="2" align="left">
                                                                                        <asp:CustomValidator ID="vcstEMail" runat="server" ClientValidationFunction="ClientValidationEMail"
                                                                                            ControlToValidate="txtEMail" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                     <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblMobileNo" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtOtherPhone" runat="server" Width="208px" MaxLength="20"></asp:TextBox>
                                                                                        <br />
                                                                                        <asp:HiddenField ID="hinhOtherPhoneErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td colspan="2" align="left">
                                                                                        <asp:CustomValidator ID="vcstOtherPhone" runat="server" ClientValidationFunction="ClientValidationMobilePhone"
                                                                                            ControlToValidate="txtOtherPhone" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblFax" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtFax" runat="server" Width="208px" MaxLength="20"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhFaxErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td colspan="2" align="left">
                                                                                        <asp:CustomValidator ID="vcstFax" runat="server" ClientValidationFunction="ClientValidationFax"
                                                                                            ControlToValidate="txtFax" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblPhoneNumber" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        &nbsp;
                                                                            <asp:Label ID="lblWorkPhone" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtWorkPhone" runat="server" Width="208px" MaxLength="20"></asp:TextBox>
                                                                                        <br />
                                                                                        <asp:Label ID="lblPhoneNoExample" runat="server" SkinID="FieldText" Visible="False">(ex. 800-5555555)</asp:Label>
                                                                                        <asp:HiddenField ID="hinhWorkPhoneErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td colspan="2" align="left">
                                                                                        <asp:CustomValidator ID="vcstWorkPhone" runat="server" ClientValidationFunction="ClientValidationWorkPhone"
                                                                                            ControlToValidate="txtWorkPhone" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="box_footer"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td rowspan="2" colspan="2" style="width: 55%" height="300px"
                                        valign="top">
                                        <table width="100%" cellpadding="0" border="0">
                                            <tr>
                                                <td style="width: 100%" valign="top">
                                                    <table width="100%" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblConfigurations" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblAssignRole" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="cboRole" runat="server" Height="24px" Width="216px">
                                                                                        </asp:DropDownList>
                                                                                        <asp:HiddenField ID="hinhRoleErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:CustomValidator ID="vcstRole" runat="server" ClientValidationFunction="ClientValidationRole"
                                                                                            ControlToValidate="cboRole" CssClass="mandatory" ValidateEmptyText="True"
                                                                                             Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <%-- changes---------------------------------------------%>
                                                                                <tr>
                                                                                    <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblAssignTrialAccess" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtSelectedTrials" runat="server" Rows="4" TextMode="MultiLine" Width="211px"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhExistingTrials" runat="server" />
                                                                                        <asp:HiddenField ID="hinhSelectedTrialIDs" runat="server" />
                                                                                        <asp:HiddenField ID="hinhExistingTrialIDs" runat="server" />
                                                                                        <asp:HiddenField ID="hinhTrialsErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:CustomValidator ID="vcstTrials" runat="server" ClientValidationFunction="ClientValidationTrials"
                                                                                            ControlToValidate="txtSelectedTrials" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Button ID="cmdSelectTrials" runat="server" CausesValidation="False" />
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                        <asp:HiddenField ID="hinhAssignTrialType" runat="server" />
                                                                                    </td>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <%-- changes---------------------------------------------%>
                                                                                <tr>
                                                                                    <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblAssignSiteAccess" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtSelectedSites" runat="server" Rows="4" TextMode="MultiLine" Width="211px"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhSelectedSiteIDs" runat="server" />
                                                                                        <br />
                                                                                        &#160;<asp:Label ID="lblbIndicatesiteGroup" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        <asp:HiddenField ID="hinhSitesErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:CustomValidator ID="vcstSites" runat="server" ClientValidationFunction="ClientValidationSites"
                                                                                            ControlToValidate="txtSelectedSites" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Button ID="cmdSelectAll" runat="server" CausesValidation="False" />
                                                                                                    <asp:Button ID="cmdSelectSites" runat="server" CausesValidation="False" />
                                                                                                    <asp:Button ID="cmdSelectGroups" runat="server" CausesValidation="False" Style="display: none" />
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                        <asp:HiddenField ID="hinhAssignSiteType" runat="server" />
                                                                                    </td>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblExcludeSites" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtExcludeSites" runat="server" Rows="4" TextMode="MultiLine" Width="211px"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhExcludeSiteIDs" runat="server" />
                                                                                    </td>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Button ID="cmdExcludeSite" runat="server" CausesValidation="False" />
                                                                                                    <asp:Button ID="cmdExcludeReset" runat="server" CausesValidation="False" />
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>

                                                                                    </td>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="3">
                                                                                        <asp:Panel ID="pnlSubject" runat="server">
                                                                                            <table width="100%" border="0" cellspacing="0" cellpadding="4">
                                                                                                <tr>
                                                                                                    <td style="width: 2%">&nbsp;
                                                                                                    </td>
                                                                                                    <td style="width: 36%" align="left">
                                                                                                        <asp:Label ID="lblAssignSubjectAccess" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtSelectSubjects" runat="server" Rows="4" TextMode="MultiLine"
                                                                                                            Width="211px"></asp:TextBox><asp:HiddenField ID="hinhSelectSubjectIDs" runat="server" />
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr style="height: 20%">
                                                                                                    <td></td>
                                                                                                    <td>&nbsp;
                                                                                                    </td>
                                                                                                    <td valign="middle">
                                                                                                        <asp:Button ID="cmdSelectSubjects" runat="server" CausesValidation="False" />
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                    </td>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblTimeZone" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="cboTimeZone" runat="server" Width="216px">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="3">
                                                                                        <asp:Panel ID="pnlLMS" runat="server">
                                                                                            <table width="100%" border="0" cellspacing="1" cellpadding="0">
                                                                                                <tr>
                                                                                                    <td>&nbsp;
                                                                                                    </td>
                                                                                                    <td style="width: 36%" align="left">
                                                                                                        <asp:Label ID="lblLMSStatus" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:RadioButton ID="radLMSYes" runat="server" GroupName="LMS" />&nbsp;<asp:RadioButton
                                                                                                            ID="radLMSNo" runat="server" GroupName="LMS" />
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                    </td>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="box_footer"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 100%" valign="top">
                                                    <asp:Panel ID="pnlUserPhoto" runat="server">
                                                        <table width="100%" cellpadding="0" cellspacing="0">
                                                            <tr>
                                                                <td class="box_header">
                                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td style="width: 85%">
                                                                                <asp:Label ID="lblImage" SkinID="DashboardText" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="height: 3px"></td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <table class="userdetails_content" style="width: 100%; height: 100px" cellspacing="0"
                                                                        cellpadding="0" border="0">
                                                                        <tr class="dashboard_content">
                                                                            <td valign="top">
                                                                                <asp:Image ID="imgPicture" runat="server" BorderWidth="1px" Height="65px" Width="65px" />
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="box_footer"></td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" style="width: 45%" height="100px" valign="top">
                                        <table style="width: 100%" cellspacing="0" cellpadding="2" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 100%;" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblLoginIDetails" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblLoginIdMandatory" runat="server" SkinID="MandatoryText" Text="*"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblLoginId" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtLoginId" runat="server" MaxLength="100" Width="140px"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhLoginIdErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:CustomValidator ID="vcstLoginId" runat="server" ClientValidationFunction="ClientValidationLoginID"
                                                                                            ControlToValidate="txtLoginId" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblPasswordMandatory" runat="server" SkinID="MandatoryText" Text="*"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblPassword" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtLoginPasword" runat="server" TextMode="Password" MaxLength="50" Width="141px"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhPasswordErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:CustomValidator ID="vcstPassword" runat="server" ClientValidationFunction="ClientValidationPassword"
                                                                                            ControlToValidate="txtLoginPasword" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="4">
                                                                                        <asp:Panel ID="pnlPasswordMsg" runat="server">
                                                                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                                                <tr>
                                                                                                    <td></td>
                                                                                                    <td style="width: 39%">&nbsp;
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblPasswordMsg" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>&nbsp;
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                    </td>

                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblConfirmPasswordMandatory" runat="server" SkinID="MandatoryText"
                                                                                            Text="*"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 35%">
                                                                                        <asp:Label ID="lblConfirmPassword" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" MaxLength="50"
                                                                                            Width="141px"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhConfirmPasswordErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:CustomValidator ID="vcstConfirmPassword" runat="server" ClientValidationFunction="ClientValidationConfirmPassword"
                                                                                            ControlToValidate="txtConfirmPassword" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="3">
                                                                                        <asp:Panel ID="pnlConfirmPasswordMsg" runat="server">
                                                                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                                                <tr>
                                                                                                    <td></td>
                                                                                                    <td style="width: 42%">&nbsp;
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblConfirmPasswordMsg" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>&nbsp;
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="3" align="left">
                                                                                        <asp:Panel ID="pnlStatus" runat="server">
                                                                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                                                <tr>
                                                                                                    <td style="width: 4%">&nbsp;
                                                                                                    </td>
                                                                                                    <td style="width: 38%">&nbsp;
                                                                    <asp:Label ID="lblStatus" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="cboStatus" runat="server" Width="145px">
                                                                                                        </asp:DropDownList>
                                                                                                    </td>
                                                                                                    <td>&nbsp;
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="3">
                                                                                        <asp:Panel ID="pnlDeleteMsg" runat="server">
                                                                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                                                <tr>
                                                                                                    <td>&nbsp;
                                                                                                    </td>
                                                                                                    <td style="width: 41%">&nbsp;
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblDeleteMsg" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>&nbsp;
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="box_footer"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 40px;">
                                    <td colspan="4">
                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td style="height: 25px">
                                                    <asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
                                                    <asp:Button ID="cmdUpdate" runat="server" OnClick="cmdUpdate_Click" />
                                                    <asp:Button ID="cmdPrint" runat="server" CausesValidation="False" />
                                                    <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
                                                    <asp:HiddenField ID="hinhMessages" runat="server" />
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
        <tr style="height: 30px;">
            <td></td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhUserType" runat="server" />
</asp:Content>

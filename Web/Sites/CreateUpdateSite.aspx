<%@ Page Title="" Language="C#" MasterPageFile="Sites.Master" AutoEventWireup="true" CodeBehind="CreateUpdateSite.aspx.cs" Inherits="Acceliant.Sites.CreateUpdateSite" %>
<asp:Content ID="CreateUpdateSiteContent" ContentPlaceHolderID="cphSite" runat="server">
    <script language="javascript" type="text/javascript">
        function ClientValidationIdentifierName(val, args) {
            var errorMessage = document.getElementById('<%=hinhSiteIdrerrmsg.ClientID%>').value.split('|');
            var objSiteIdentifier = document.getElementById('<%=txtsiteidentifier.ClientID%>');
            var Index = -1;
            var SiteIdentifier = args.Value;
            if (SiteIdentifier.length == 0) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objSiteIdentifier.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            else if (SpecialCharacterValidation(SiteIdentifier) == false) {
                Index = 1;
                val.errormessage = errorMessage[1];
                objSiteIdentifier.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            else if (IsSpaceValidation(SiteIdentifier) == false) {
                Index = 2;
                val.errormessage = errorMessage[2];
                objSiteIdentifier.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationSiteName(val, args) {
            var errorMessage = document.getElementById('<%=hinhSiteNameerrmsg.ClientID%>').value.split('|');
            var objSiteName = document.getElementById('<%=txtsitename.ClientID%>');
            var Index = -1;
            var SiteName = args.Value;
            if (SiteName.length > 0) {
                if (ValidateName(SiteName) == false) {
                    val.errormessage = errorMessage[0];
                    objSiteName.className = 'ValidtionStyle';
                    args.IsValid = false;
                }
                else {
                    objSiteName.className = 'textBox';
                    args.IsValid = true;
                }
            }
            return;
        }
        function ClientValidationTrialExp(val, args) {
            var errorMessage = document.getElementById('<%=hinhtrialexperrmsg.ClientID%>').value.split('|');
            var objTrialExp = document.getElementById('<%=txttrialexp.ClientID%>');
            var Index = -1;
            var TrialExp = args.Value;
            if (TrialExp.length > 150) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objTrialExp.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            else if (SpecialCharacterValidation(TrialExp) == false) {
                Index = 1;
                val.errormessage = errorMessage[1];
                objTrialExp.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationAddress1(val, args) {
            var errorMessage = document.getElementById('<%=hinhaddress1errmsg.ClientID%>').value.split('|');
            var objAddress1 = document.getElementById('<%=txtAddress1.ClientID%>');
            var Index = -1;
            var Address1 = args.Value;
            if (Address1.length == 0) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objAddress1.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            else if (IsStreetAlphaNumeric(Address1) == false) {
                Index = 1;
                val.errormessage = errorMessage[1];
                objAddress1.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationAddress2(val, args) {
            var errorMessage = document.getElementById('<%=hinhaddress2errmsg.ClientID%>').value.split('|');
            var objAddress2 = document.getElementById('<%=txtAddress2.ClientID%>');
            var Index = -1;
            var Address2 = args.Value;
            if (IsStreetAlphaNumeric(Address2) == false) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objAddress2.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationCity(val, args) {
            var errorMessage = document.getElementById('<%=hinhcityerrmsg.ClientID%>').value.split('|');
            var objCity = document.getElementById('<%=txtCity.ClientID%>');
            var Index = -1;
            var City = args.Value;
            if (City.length == 0) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objCity.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            else if (HasSpecialCharactersAndNumbers(City) == false) {
                Index = 1;
                val.errormessage = errorMessage[1];
                objCity.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationState(val, args) {
            var errorMessage = document.getElementById('<%=hinhstateerrmsg.ClientID%>').value.split('|');
            var objState = document.getElementById('<%=txtState.ClientID%>');
            var Index = -1;
            var State = args.Value;
            if (State.length == 0) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objState.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            else if (HasSpecialCharactersAndNumbers(State) == false) {
                Index = 1;
                val.errormessage = errorMessage[1];
                objState.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationCountry(val, args) {
            var errorMessage = document.getElementById('<%=hinhcountryerrmsg.ClientID%>').value.split('|');
            var objCountry = document.getElementById('<%=txtCountry.ClientID%>');
            var Index = -1;
            var Country = args.Value;
            if (Country.length == 0) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objCountry.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            else if (HasSpecialCharactersAndNumbers(Country) == false) {
                Index = 1;
                val.errormessage = errorMessage[1];
                objCountry.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationZipCode(val, args) {
            var errorMessage = document.getElementById('<%=hinhzipcodeerrmsg.ClientID%>').value.split('|');
            var objZip = document.getElementById('<%=txtZipCode.ClientID%>');
            var Index = -1;
            var Zip = args.Value;
            if (Zip.length == 0) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objZip.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            else if (SpecialCharacterValidation(Zip) == false) {
                Index = 1;
                val.errormessage = errorMessage[1];
                objZip.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationFax(val, args) {
            var errorMessage = document.getElementById('<%=hinhFaxerrmsg.ClientID%>').value.split('|');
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
        function ClientValidationWork(val, args) {
            var errorMessage = document.getElementById('<%=hinhWorkerrmsg.ClientID%>').value.split('|');
            var objWork = document.getElementById('<%=txtWork.ClientID%>');
            var Index = -1;
            var Work = args.Value;
            if (Work.length == 0) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objWork.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            else if (IsValidPhone(Work) == false) {
                Index = 1;
                val.errormessage = errorMessage[1];
                objWork.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationOther(val, args) {
            var errorMessage = document.getElementById('<%=hinhOthererrmsg.ClientID%>').value.split('|');
            var objOtherPhone = document.getElementById('<%=txtOther.ClientID%>');
            var Index = -1;
            var OtherPhone = args.Value;

            if (OtherPhone.length == 0) {
                args.IsValid = true;
                return;
            }
            if (IsValidPhone(OtherPhone) == false) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objOtherPhone.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationFirstName(val, args) {
            var errorMessage = document.getElementById('<%=hinhFirstNameerrmsg.ClientID%>').value.split('|');
            var objFirstName = document.getElementById('<%=txtFName.ClientID%>');
            var Index = -1;
            var FirstName = args.Value;
            if (ValidateName(FirstName) == false) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objFirstName.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationLastName(val, args) {
            var errorMessage = document.getElementById('<%=hinhLastNameerrmsg.ClientID%>').value.split('|');
            var objLastName = document.getElementById('<%=txtLName.ClientID%>');
            var Index = -1;
            var LastName = args.Value;
            if (ValidateName(LastName) == false) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objLastName.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationTitle(val, args) {
            var errorMessage = document.getElementById('<%=hinhTitleErrMsg.ClientID%>').value.split('|');
            var objTitle = document.getElementById('<%=txtTitle.ClientID%>');
            var Index = -1;
            var Title = args.Value;
            if (HasSpecialCharactersAndNumbers(Title) == false) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objTitle.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationEMail(val, args) {
            var errorMessage = document.getElementById('<%=hinhEMailErrMsg.ClientID%>').value.split('|');
            var objEMail = document.getElementById('<%=txtEmail.ClientID%>');
            var Index = -1;
            var Email = objEMail.value.toLowerCase();

            if (Email.length == 0) {
                args.IsValid = true;
                return;
            }
            if (!IsEmailValid(Email))
                Index = 1;
            else if (!HasSpecialCharactersAndNumbers(Email.charAt(0)))
                Index = 1;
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
        function ClientValidationMobile(val, args) {
            var errorMessage = document.getElementById('<%=hinhMobileErrMsg.ClientID%>').value.split('|');
            var objMobile = document.getElementById('<%=txtcpmobile.ClientID%>');
            var Index = -1;
            var Mobile = args.Value;
            if (IsValidPhone(Mobile) == false) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objMobile.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationCPFax(val, args) {
            var errorMessage = document.getElementById('<%=hinhCPFaxErrMsg.ClientID%>').value.split('|');
            var objFax = document.getElementById('<%=txtCPFax.ClientID%>');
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
        function ClientValidationCPWork(val, args) {
            var errorMessage = document.getElementById('<%=hinhWorkPhoneErrMsg.ClientID%>').value.split('|');
            var objWorkPhone = document.getElementById('<%=txtCPWork.ClientID%>');
            var Index = -1;
            var WorkPhone = args.Value;
            if (WorkPhone.length == 0) {
                args.IsValid = true;
                return;
            }
            if (IsValidPhone(WorkPhone)) {
                args.IsValid = true;
                objWorkPhone.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[0];
                objWorkPhone.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationCPOther(val, args) {
            var errorMessage = document.getElementById('<%=hinhCPOtherErrMsg.ClientID%>').value.split('|');
            var objOtherPhone = document.getElementById('<%=txtcpother.ClientID%>');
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

        function SelectAllOptSections(txtoptionalsections, hinhoptionalsections, stralertmsgoptional) {
            document.getElementById(txtoptionalsections).value = stralertmsgoptional;
            document.getElementById(hinhoptionalsections).value = "-10000";
            return false;

        }
        function SelectOptionalSections(txtoptionalsections, hinhoptionalsections, stralertmsgoptional) {
            var strSectionsIds = document.getElementById(hinhoptionalsections).value;
            var strSectionNames = document.getElementById(txtoptionalsections).value;

            if (strSectionNames == stralertmsgoptional) {
                strSectionNames = "";
                strSectionsIds = "";
            }
            var URL = 'OptionalSectionList.aspx?ctlId=' + hinhoptionalsections + '&ctlTxt=' + txtoptionalsections + '&SectionIds=' + strSectionsIds + '&SectionNames=' + strSectionNames;
            ShowPopup(650, 500, URL)
            return false;
        }
        function ClearSections(txtoptionalsections, hinhoptionalsections) {
            document.getElementById(txtoptionalsections).value = "";
            document.getElementById(hinhoptionalsections).value = "";
            return false;
        }
        function ValidateStatusChange(strExistingStatus, strcboStatusClientID, strActiveToEnrollMent, strEnrollmentToActive, strToSiteClosed, IsOpenQueryExist, strMsgOpenQuery) {
            var SelectedStatus;
            var objcboStatus;
            if (document.getElementById("<%=hinhStatus.ClientID%>").value == "A") {
                strExistingStatus = "Active";
            }
            else if (document.getElementById("<%=hinhStatus.ClientID%>").value == "E") {
                strExistingStatus = "EnrollMent Closed";
            }
            else if (document.getElementById("<%=hinhStatus.ClientID%>").value == "C") {
                strExistingStatus = "Site Closed";
            }

        objcboStatus = document.getElementById(strcboStatusClientID);
        SelectedStatus = objcboStatus.value;

        if (strExistingStatus != SelectedStatus) {
            if (SelectedStatus == "Enrollment Closed") {
                if (confirm(strActiveToEnrollMent))
                    return true;
                else {
                    objcboStatus.value = strExistingStatus;
                    return false;
                }
            }
            if (SelectedStatus == "Active") {
                if (confirm(strEnrollmentToActive))
                    return true;
                else {
                    objcboStatus.value = strExistingStatus;
                    return false;
                }
            }
            if (SelectedStatus == "Site Closed") {
                if (IsOpenQueryExist == "True") {
                    alert(strMsgOpenQuery);
                    objcboStatus.value = strExistingStatus;
                    return false;
                }
                else {
                    if (confirm(strToSiteClosed))
                        return true;
                    else {
                        objcboStatus.value = strExistingStatus;
                        return false;
                    }
                }
            }
        }

        return false;
    }
    </script>
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td></td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="1" border="0">
                    <tr>
                        <td class="tdnowrap" valign="bottom">
                            <table cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">&nbsp;<asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;"></td>
                                </tr>
                            </table>
                        </td>
                        <td class="tdnowrap" align="right">
                            <asp:Label ID="lblMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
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
                                        <asp:ValidationSummary ID="vsumGroups" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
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
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 200px" valign="top">
                        <td style="width: 48%">
                            <table style="width: 100%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblSiteDetails" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                    <table class="userdetails_content" style="width: 100%; height: 200px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td valign="top" height="266px;">
                                                                <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td height="3%"></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 35%">
                                                                            <asp:Label ID="lblSiteID" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 63%">
                                                                            <asp:TextBox ID="txtsiteidentifier" runat="server" Width="175px" MaxLength="50"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhSiteIdrerrmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstSiteIdentifier" runat="server" ClientValidationFunction="ClientValidationIdentifierName"
                                                                                ControlToValidate="txtsiteidentifier" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 35%">
                                                                            <asp:Label ID="lblSiteName" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 63%">
                                                                            <asp:HiddenField ID="hinhSiteNameerrmsg" runat="server" />
                                                                            <asp:TextBox ID="txtsitename" runat="server" Width="175px" MaxLength="50"></asp:TextBox>
                                                                            <asp:CustomValidator ID="vcstSiteName" runat="server" ClientValidationFunction="ClientValidationSiteName"
                                                                                ControlToValidate="txtsitename" CssClass="mandatory" ValidateEmptyText="False"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 35%">
                                                                            <asp:Label ID="lblTrialType" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 63%">
                                                                            <asp:RadioButton ID="rbEDC" runat="server" Text="EDC" GroupName="TrialType" />
                                                                            <asp:RadioButton ID="rbPaper" runat="server" Text="Paper" GroupName="TrialType" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 35%">
                                                                            <asp:Label ID="lblTrialExp" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 63%">
                                                                            <asp:TextBox ID="txttrialexp" runat="server" Height="60px" Columns="17" MaxLength="150"
                                                                                Rows="5" TextMode="MultiLine" Width="175px"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhtrialexperrmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstTrialExp" runat="server" ClientValidationFunction="ClientValidationTrialExp"
                                                                                ControlToValidate="txttrialexp" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 3%">
                                                                        <td></td>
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
                        <td style="width: 48%">
                            <table style="width: 100%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%; height: 250px;" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblAddressDetails" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                    <table class="userdetails_content" style="width: 100%; height: 255px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr>
                                                            <td height="3%"></td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td valign="top">
                                                                <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblAddress1" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 10%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtAddress1" runat="server" Width="175px" MaxLength="50"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhaddress1errmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstAddress1" runat="server" ClientValidationFunction="ClientValidationAddress1"
                                                                                ControlToValidate="txtAddress1" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblAddress2" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 10%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtAddress2" runat="server" Width="175px" MaxLength="50"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhaddress2errmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstAddress2" runat="server" ClientValidationFunction="ClientValidationAddress2"
                                                                                ControlToValidate="txtAddress2" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td style="width: 25%">
                                                                            <asp:Label ID="lblCity" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 10%"></td>
                                                                        <td align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtCity" runat="server" Width="175px" MaxLength="30"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhcityerrmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstCity" runat="server" ClientValidationFunction="ClientValidationCity"
                                                                                ControlToValidate="txtCity" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblState" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 10%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtState" runat="server" Width="175px" MaxLength="30"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhstateerrmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstState" runat="server" ClientValidationFunction="ClientValidationState"
                                                                                ControlToValidate="txtState" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblCountry" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 10%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtCountry" runat="server" Width="175px" MaxLength="30"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhcountryerrmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstCountry" runat="server" ClientValidationFunction="ClientValidationCountry"
                                                                                ControlToValidate="txtCountry" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblZipCode" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 10%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtZipCode" runat="server" Width="175px" MaxLength="15"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhzipcodeerrmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstZipCode" runat="server" ClientValidationFunction="ClientValidationZipCode"
                                                                                ControlToValidate="txtZipCode" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblPhoneNo" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" align="left" style="width: 10%">
                                                                            <asp:Label ID="lblWork" runat="server" SkinID="Note"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtWork" runat="server" Width="175px"
                                                                                MaxLength="20"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhWorkerrmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstWork" runat="server" ClientValidationFunction="ClientValidationWork"
                                                                                ControlToValidate="txtWork" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td style="width: 25%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 10%">
                                                                            <asp:Label ID="lblFax" runat="server" SkinID="Note"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtFax" runat="server" Width="175px" MaxLength="20"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhFaxerrmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstFax" runat="server" ClientValidationFunction="ClientValidationFax"
                                                                                ControlToValidate="txtFax" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td style="width: 25%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 10%">
                                                                            <asp:Label ID="lblOther" runat="server" SkinID="Note"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtOther" runat="server" Width="175px" MaxLength="20"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhOthererrmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstOther" runat="server" ClientValidationFunction="ClientValidationOther"
                                                                                ControlToValidate="txtOther" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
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
                    <tr>
                        <td>&nbsp;
                        </td>
                    </tr>
                    <tr style="height: 200px" valign="top">
                        <td style="width: 48%">
                            <table style="width: 100%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td align="left">
                                        <table style="width: 98%; height: 250px;" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblcpdetails" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                    <table class="userdetails_content" style="width: 100%; height: 255px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr>
                                                            <td height="3%"></td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td valign="top">
                                                                <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 25%">
                                                                            <asp:Label ID="lblFirstName" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 10%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtFName" runat="server" Width="175px" MaxLength="50"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhFirstNameerrmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstFirstName" runat="server" ClientValidationFunction="ClientValidationFirstName"
                                                                                ControlToValidate="txtFName" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 25%">
                                                                            <asp:Label ID="lblLastName" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 10%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtLName" runat="server" Width="175px" MaxLength="50"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhLastNameerrmsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstLastName" runat="server" ClientValidationFunction="ClientValidationLastName"
                                                                                ControlToValidate="txtLName" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 25%">
                                                                            <asp:Label ID="lblcpTitle" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 10%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtTitle" runat="server" Width="175px" placeholder="(ex. M.D, Ph.D., etc)"
                                                                                MaxLength="20"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhTitleErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstTitle" runat="server" ClientValidationFunction="ClientValidationTitle"
                                                                                ControlToValidate="txtTitle" CssClass="mandatory" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 25%">
                                                                            <asp:Label ID="lblEmail" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 10%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtEmail" runat="server" Width="175px" MaxLength="255"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhEMailErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstEMail" runat="server" ClientValidationFunction="ClientValidationEMail"
                                                                                ControlToValidate="txtEmail" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 25%">
                                                                            <asp:Label ID="lblCPPhoneNo" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" align="left" style="width: 10%">
                                                                            <asp:Label ID="lblcpwork" runat="server" SkinID="Note"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtCPWork" runat="server" Width="175px"
                                                                                MaxLength="20"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhWorkPhoneErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstWorkPhone" runat="server" ClientValidationFunction="ClientValidationCPWork"
                                                                                ControlToValidate="txtCPWork" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td style="width: 25%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 10%">
                                                                            <asp:Label ID="lblcpfax" runat="server" SkinID="Note"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtCPFax" runat="server" Width="175px" MaxLength="20"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhCPFaxErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstCPFax" runat="server" ClientValidationFunction="ClientValidationCPFax"
                                                                                ControlToValidate="txtCPFax" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td style="width: 25%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 10%">
                                                                            <asp:Label ID="lblcpmobile" runat="server" SkinID="Note"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtcpmobile" runat="server" Width="175px" MaxLength="20"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhMobileErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstMobile" runat="server" ClientValidationFunction="ClientValidationMobile"
                                                                                ControlToValidate="txtcpmobile" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td style="width: 25%"></td>
                                                                        <td class="tdnowrap" align="left" style="width: 10%">
                                                                            <asp:Label ID="lblcpother" runat="server" SkinID="Note"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" align="left" style="width: 63%">
                                                                            <asp:TextBox ID="txtcpother" runat="server" Width="175px" MaxLength="20"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhCPOtherErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstCPOther" runat="server" ClientValidationFunction="ClientValidationCPOther"
                                                                                ControlToValidate="txtcpother" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 30px">
                                                                <br />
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
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table width="100%" border="0" cellpadding="5" cellspacing="1" style="height: 70px">
        <tr valign="top">
            <td class="tdnowrap" width="1%"></td>
            <td class="tdnowrap">
                <asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
                <asp:Button ID="cmdSave" runat="server" OnClick="cmdSave_Click" />
                <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
            </td>
        </tr>
        <tr style="height: 10px">
            <td></td>
        </tr>
    </table>

    <asp:HiddenField ID="hinhMode" runat="server" />
    <asp:HiddenField ID="hinhStatus" runat="server" />
    <asp:HiddenField ID="hinhOldSiteIdentifier" runat="server" />
    <asp:HiddenField ID="hinhSiteID" runat="server" />
    <asp:HiddenField ID="hinhOptionalSections" runat="server" />
</asp:Content>

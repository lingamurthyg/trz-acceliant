<%@ Page Title="" Language="C#" MasterPageFile="AccePRO.master" AutoEventWireup="true" CodeBehind="EProCreateUser.aspx.cs" Inherits="Acceliant.AccePRO.EProCreateUser" %>

<asp:Content ID="EProCreateUserContent" ContentPlaceHolderID="cphePRO" runat="server">
       <script src='../Scripts/Common.js' language="javascript" type="text/javascript"></script>
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"> </script>
 
    <script language="javascript" type="text/javascript">
        //***** Function formating the Date for inputbox *****

        function fnSetDateFormat(oDateFormat) {
            oDateFormat['FullYear']; 	//Example = 2007
            oDateFormat['Year']; 		//Example = 07
            oDateFormat['FullMonthName']; //Example = January
            oDateFormat['MonthName']; 	//Example = Jan
            oDateFormat['Month']; 		//Example = 01
            oDateFormat['Date']; 		//Example = 01
            oDateFormat['FullDay']; 		//Example = Sunday
            oDateFormat['Day']; 			//Example = Sun
            oDateFormat['Hours']; 		//Example = 01
            oDateFormat['Minutes']; 		//Example = 01
            oDateFormat['Seconds']; 		//Example = 01
            //alert(oGlobalDateFormat);
            var sDateString;

            //Example = 01/01/00  dd/mm/yy
            if (oGlobalDateFormat == "1") {
                sDateString = oDateFormat['Date'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['Year'];
            }
            //Example = 01/01/0000  dd/mm/yyyy
            if (oGlobalDateFormat == "2") {
                sDateString = oDateFormat['Date'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['FullYear'];
            }
            //Example = 0000-01-01 yyyy/mm/dd
            if (oGlobalDateFormat == "3") {
                sDateString = oDateFormat['FullYear'] + "-" + oDateFormat['Month'] + "-" + oDateFormat['Date'];
            }
            //Example = Jan-01-0000 Mmm/dd/yyyy
            if (oGlobalDateFormat == "4") {
                sDateString = oDateFormat['MonthName'] + "-" + oDateFormat['Date'] + "-" + oDateFormat['FullYear'];
            }
            if (oGlobalDateFormat == "5") {
                sDateString = oDateFormat['Date'] + "-" + oDateFormat['MonthName'] + "-" + oDateFormat['FullYear'];
            }
            //Example = 01/01/0000  mm/dd/yyyy
            if (oGlobalDateFormat == "6") {
                sDateString = oDateFormat['Month'] + "/" + oDateFormat['Date'] + "/" + oDateFormat['FullYear'];
            }
            return sDateString;
        }

        function OpenSubjectWindow(qryString) {
            var fieldtest;
            fieldtest = 'EProSubjectList.aspx?' + qryString;
            //var retVal = window.open("EProSubjectList.aspx?" + qryString, '', 'scrollbars=yes,width=350,height=400');
            ShowPopup(500, 600, fieldtest);
            //var retVal = window.open(fieldtest, '', 'scrollbars=yes,width=450,height=400');
            return false;
        }

        function ClientValidationFirstName(val, args) {
            var errorMessage = "<%=strEproFirstNameMand%>";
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
                val.errormessage = errorMessage;
                objFirstName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationLastName(val, args) {
            var objLastName = document.getElementById("<%=txtLastName.ClientID%>");
        var errorMessage = "";
        var Index = -1;
        var LastName = args.Value;
        if (LastName.length == 0) {
            errorMessage = "<%=strEproLastNameMand%>";
            Index = 0;
        }
        else if (!ValidateName(LastName)) {
            errorMessage = "<%=strEproLastNameAlphabets%>";
                Index = 1;
            }
        if (Index == -1) {
            args.IsValid = true;
            objLastName.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage;
            objLastName.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }



    function ClientValidationInitial(val, args) {
        var objtxtInitial = document.getElementById("<%=txtInitial.ClientID%>");
        var errorMessage = "";
        var Index = -1;
        var Initial = args.Value;
        if (!ValidateName(Initial)) {
            errorMessage = "<%=strEproInitialAlphabets%>";
            Index = 0;
        }
        if (Index == -1) {
            args.IsValid = true;
            objtxtInitial.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage;
            objtxtInitial.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }

    function ClientValidationMobile(val, args) {
        var objtxtMobile = document.getElementById("<%=txtMobile.ClientID%>");
        var errorMessage = "";
        var Index = -1;
        var MobilePhone = args.Value;
        if (MobilePhone.length == 0) {
            errorMessage = "<%=strEproMobileNumberMand%>";
                Index = 0;
            }
            else if (!IsValidPhone(MobilePhone)) {
                errorMessage = "<%=strEproValidMobileNumber%>";
                Index = 1;
            }
        if (Index == -1) {
            args.IsValid = true;
            objtxtMobile.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage;
            objtxtMobile.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }

    function ClientValidationEMail(val, args) {
        var objtxtMailID = document.getElementById("<%=txtMailID.ClientID%>");
        var errorMessage = "";
        var Index = -1;
        var Email = args.Value.toLowerCase();
        if (Email.length == 0) {
            errorMessage = "<%=strEproEmailMand%>";
                Index = 0;
            }
            else if (!IsEmailValid(Email)) {
                errorMessage = "<%=strEproValidEmailID%>";
            Index = 1;
        }
        else if (!HasSpecialCharactersAndNumbers(Email.charAt(0))) {
            errorMessage = "<%=strEproValidEmailID%>";
                Index = 2;
            }
    if (Index == -1) {
        args.IsValid = true;
        objtxtMailID.className = 'textBox';
    }
    else {
        val.errormessage = errorMessage;
        objtxtMailID.className = 'ValidtionStyle';
        args.IsValid = false;
    }
    return;
}

function ClientValidationLoginID(val, args) {
    var objLoginID = document.getElementById('<%=txtLoginID.ClientID%>');
    var errorMessage = "";
    var Index = -1;
    var LoginID = args.Value;
    if (LoginID.length == 0) {
        errorMessage = "<%=strEproLoginIDMand%>";
            Index = 0;
        }
        else if (LoginID.length < 5) {
            errorMessage = "<%=strEproLoginIDMinimumFive%>";
            Index = 1;
        }
        else if (!ValidateLoginID(LoginID)) {
            errorMessage = "<%=strEproLoginIDAlphanumeric%>";
                Index = 2;
            }
    if (LoginID.toLowerCase() == "system") {
        errorMessage = "LoginID \"SYSTEM\" is not allowed";
        Index = 2;
    }
    if (Index == -1) {
        args.IsValid = true;
        objLoginID.className = 'textBox';
    }
    else {
        val.errormessage = errorMessage;
        objLoginID.className = 'ValidtionStyle';
        args.IsValid = false;
    }
    return;
}

function ClientValidationPassword(val, args) {
    var objPassword = document.getElementById('<%=txtPassword.ClientID%>');
    var errorMessage = "";
    var Index = -1;
    var Password = args.Value;
    if (Password.length == 0) {
        errorMessage = "<%=strEproPwdMand%>";
            Index = 0;
        }       
        else if (Password.length < 6) {
            errorMessage = "<%=strEproPwdMinSix%>";
                Index = 3;
            }
    if (Index == -1) {
        args.IsValid = true;
        objPassword.className = 'textBox';
    }
    else {
        val.errormessage = errorMessage;
        objPassword.className = 'ValidtionStyle';
        args.IsValid = false;
    }
    return;
}

function ClientValidationSubject(val, args) {
    var objtxtSubjectId = document.getElementById("<%=txtSubjectId.ClientID%>");
    var errorMessage = "";
    var Index = -1;
    var SubjectId = args.Value;
    if (SubjectId.length == 0) {
        errorMessage = "<%=strEproSubMand%>";
            Index = 0;
        }
        if (Index == -1) {
            args.IsValid = true;
            objtxtSubjectId.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage;
            objtxtSubjectId.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }

    function ClientValidationHomePhone(val, args) {
        var objHomePhone = document.getElementById("<%=txtHomePhone.ClientID%>");
            var errorMessage = "<%=strEproHomePhOnlyNos%>";
            var Index = -1;
            var objHomePhone = args.Value;
            if (objHomePhone.length == 0) {
                args.IsValid = true;
                return;
            }
            if (IsValidPhone(objHomePhone)) {
                args.IsValid = true;
                objOtherPhone.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage;
                objHomePhone.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function IsValidPhone(strPhoneNo) {
            var pattern = /^\(?(\d{3})\)?[- ]?(\d{3})[- ]?(\d{4})$/;
            if (pattern.test(strPhoneNo))
                return true;
            else
                return false;
        }
        function ClientValidationWorkPhone(val, args) {
            var objWorkPhone = document.getElementById("<%=txtWorkPhone.ClientID%>");
            var errorMessage = "<%=strEproWorkPhOnlyNos%>";;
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
                val.errormessage = "<%=strEproWorkPhOnlyNos%>";
            objWorkPhone.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }

    function ClientValidationPrefMsgPhone(val, args) {
        var objPrefMsgPhone = document.getElementById("<%=txtPrefMsgPhone.ClientID%>");
        var errorMessage = "";
        var Index = -1;
        var PrefMsgPhone = args.Value;
        if (PrefMsgPhone.length == 0) {
            args.IsValid = true;
            return;
        }
        if (IsValidPhone(PrefMsgPhone)) {
            args.IsValid = true;
            objPrefMsgPhone.className = 'textBox';
        }
        else {
            val.errormessage = "<%=strEproPrefMsgPhOnlyNos%>";
            objPrefMsgPhone.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }


    function ClientValidationSSN(val, args) {
        var SSN = args.Value;
        var objtxtSSN = document.getElementById("<%=txtSSN.ClientID%>");
            var errorMessage = "";
            var Index = -1;
            if (SSN == 0) {
                objtxtSSN.className = 'textBox';
                args.IsValid = true;
                return;
            }
            if (!isNaN(SSN)) {
                args.IsValid = true;
                objtxtSSN.className = 'textBox';
            }
            else {
                val.errormessage = "<%=strEproSSNOnlyNos%>";
                objtxtSSN.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationCity(val, args) {
            var objCity = document.getElementById('<%=txtCity.ClientID%>');
        var errorMessage = "";
        var Index = -1;
        var City = args.Value;
        if (City.length == 0) {
            objCity.className = 'textBox';
            args.IsValid = true;
        }
        else if (HasSpecialCharactersAndNumbers(City) == false) {
            val.errormessage = "<%=strEproCityAlphabets%>";
                objCity.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            else {
                objCity.className = 'textBox';
                args.IsValid = true;
            }
        return;
    }
    function ClientValidationState(val, args) {
        var objState = document.getElementById('<%=txtState.ClientID%>');
        var Index = -1;
        var State = args.Value;
        if (State.length == 0) {
            objState.className = 'textBox';
            args.IsValid = true;
        }
        else if (HasSpecialCharactersAndNumbers(State) == false) {
            Index = 1;
            val.errormessage = "<%=strEproStateAlphabets%>";
            objState.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        else {
            objState.className = 'textBox';
            args.IsValid = true;
        }
    return;
}

function ClientValidationZipCode(val, args) {
    var objZip = document.getElementById('<%=txtZip.ClientID%>');
    var Index = -1;
    var Zip = args.Value;
    if (Zip.length == 0) {
        objZip.className = 'textBox';
        args.IsValid = true;
    }
    else if (SpecialCharacterValidation(Zip) == false) {
        val.errormessage = "<%=strEproZipAlphaNumeric%>";
                objZip.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            else {
                objZip.className = 'textBox';
                args.IsValid = true;
            }
        return;
    }


    function Trim(s) {
        var m = s.match(/^\s*(\S+(\s+\S+)*)\s*$/);
        return (m == null) ? "" : m[1];
    }

    function Cancel() {
        //window.location = '../Home.aspx';
    }
    </script>

    <table width="100%" cellpadding="0" cellspacing="0" style="height: 510px;">
        <tr>
            <td>
                <table align="center" width="97%" cellpadding="0" cellspacing="0" style="height: 510px;">
                    <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
                      {
                    %>
                    <tr style="height: 60px">
                        <td></td>
                    </tr>
                    <%} %>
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
                                                <td style="width: 80%" valign="bottom">&nbsp;&nbsp;<asp:label id="lblHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td align="left" style="width: 19%">
                                        <asp:label id="lblMsgMandatory" runat="server" skinid="MandatoryText"></asp:label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top" align="left">
                             <span>
                                <asp:ValidationSummary ID="vsumUser" runat="server"  CssClass="mandatory" />
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left">
                            <asp:label id="lblMessage" runat="server" skinid="MandatoryText"></asp:label>
                        </td>
                    </tr>
                    <tr style="height: 10px;" valign="top">
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <table align="center" width="100%" cellpadding="2" cellspacing="0" border="0">
                                <tr>
                                    <td valign="top" style="width: 48%">
                                        <table style="width: 100%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:label id="lblUserDetails" skinid="DashboardText" runat="server"></asp:label>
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
                                                                        <td>
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td style="width: 40%">
                                                                            <asp:label id="lblFirstName" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtFirstName" runat="server" maxlength="20" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:customvalidator id="vcstFirstName" runat="server" clientvalidationfunction="ClientValidationFirstName"
                                                                                controltovalidate="txtFirstName" cssclass="mandatory" validateemptytext="True"
                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td style="width: 40%">
                                                                            <asp:label id="lblLastName" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtLastName" runat="server" maxlength="20" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:customvalidator id="vcstLastName" runat="server" clientvalidationfunction="ClientValidationLastName"
                                                                                controltovalidate="txtLastName" cssclass="mandatory"
                                                                                validateemptytext="True"
                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblInitial" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtInitial" runat="server" maxlength="20" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:customvalidator id="vcstInitial" runat="server" clientvalidationfunction="ClientValidationInitial"
                                                                                controltovalidate="txtInitial" cssclass="mandatory"
                                                                                validateemptytext="True"
                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblAddress" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtAddress" runat="server" maxlength="200" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblAlternateAddress" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtAlternateAddress" runat="server" maxlength="200" width="168px"></asp:textbox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblCity" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtCity" runat="server" maxlength="30" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:customvalidator id="vcstCity" runat="server" clientvalidationfunction="ClientValidationCity"
                                                                                controltovalidate="txtCity" cssclass="mandatory"
                                                                                validateemptytext="True"
                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblState" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtState" runat="server" maxlength="30" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:customvalidator id="vcstState" runat="server" clientvalidationfunction="ClientValidationState"
                                                                                controltovalidate="txtState" cssclass="mandatory"
                                                                                validateemptytext="True"
                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblZip" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtZip" runat="server" maxlength="10" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:customvalidator id="vcstZip" runat="server" clientvalidationfunction="ClientValidationZipCode"
                                                                                controltovalidate="txtZip" cssclass="mandatory"
                                                                                validateemptytext="True"
                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblHomePhone" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtHomePhone" runat="server" maxlength="20" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td>
                                                                          <%--  <asp:customvalidator id="vcstHomePhone" runat="server" clientvalidationfunction="ClientValidationHomePhone"
                                                                                controltovalidate="txtHomePhone" cssclass="mandatory"
                                                                                validateemptytext="True"
                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>--%>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblWorkPhone" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtWorkPhone" runat="server" maxlength="20" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td>
                                                                           <%-- <asp:customvalidator id="vcstWorkPhone" runat="server" clientvalidationfunction="ClientValidationWorkPhone"
                                                                                controltovalidate="txtWorkPhone" cssclass="mandatory"
                                                                                validateemptytext="True"
                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>--%>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblMobile" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtMobile" runat="server" maxlength="20" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td>
                                                                            <%--<asp:customvalidator id="vcstMobile" runat="server" clientvalidationfunction="ClientValidationMobile"
                                                                                controltovalidate="txtMobile" cssclass="mandatory"
                                                                                validateemptytext="True"
                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>--%>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblEMailID" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtMailID" runat="server" maxlength="255" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:customvalidator id="vcstMailID" runat="server" clientvalidationfunction="ClientValidationEMail"
                                                                                controltovalidate="txtMailID" cssclass="mandatory"
                                                                                validateemptytext="True"
                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblPrefferedMessagePhone" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtPrefMsgPhone" runat="server" maxlength="20" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td>
                                                                          <%--  <asp:customvalidator id="vcstPrefMsgPhone" runat="server" clientvalidationfunction="ClientValidationPrefMsgPhone"
                                                                                controltovalidate="txtPrefMsgPhone" cssclass="mandatory"
                                                                                validateemptytext="True"
                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>--%>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblSSN" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtSSN" runat="server" maxlength="16" width="168px"></asp:textbox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:customvalidator id="vcstSSN" runat="server" clientvalidationfunction="ClientValidationSSN"
                                                                                controltovalidate="txtSSN" cssclass="mandatory"
                                                                                validateemptytext="True"
                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblDOB" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:textbox id="txtPatientDOB" runat="server" maxlength="12"
                                                                                width="80px"></asp:textbox>
                                                                            &nbsp;<img src='../Images/cal.png' height='18px' align='absmiddle' onmouseover="fnInitCalendar(this, '<%=txtPatientDOB.ClientID%>', 'style=instance=single,close=true', '6')">
                                                                        </td>
                                                                        <td></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblMaritalStatus" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:dropdownlist id="ddlMaritalStatus" runat="server">
                                                     </asp:dropdownlist>
                                                                        </td>
                                                                        <td></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <span class="mandatory">&#160;</span>
                                                                        </td>
                                                                        <td style="width: 30%">
                                                                            <asp:label id="lblGender" runat="server" skinid="FieldText"></asp:label>
                                                                        </td>
                                                                        <td style="width: 2%">:
                                                                        </td>
                                                                        <td>
                                                                            <asp:dropdownlist id="ddlGender" runat="server">
                                                     </asp:dropdownlist>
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
                                    <td style="width: 4%" align="center" valign="middle">&#160;
                <!--Middle Splitter Coontent Here-->
                                    </td>
                                    <td valign="top" style="width: 48%">
                                        <table align="center" width="100%" cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 100%; height: 110px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:label id="lblLoginDetails" skinid="DashboardText" runat="server"></asp:label>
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
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 30%">
                                                                                        <asp:label id="lblLoging" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td style="width: 2%">:
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:textbox id="txtLoginID" runat="server" width="125px" maxlength="15"></asp:textbox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:customvalidator id="vcstLoginID" runat="server" clientvalidationfunction="ClientValidationLoginID"
                                                                                            controltovalidate="txtLoginID" cssclass="mandatory"
                                                                                            validateemptytext="True"
                                                                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 30%">
                                                                                        <asp:label id="lblPassword" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td style="width: 2%">:
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:textbox id="txtPassword" runat="server" width="125px" textmode="Password" maxlength="50"></asp:textbox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:customvalidator id="vcstPassword" runat="server" clientvalidationfunction="ClientValidationPassword"
                                                                                            controltovalidate="txtPassword" cssclass="mandatory"
                                                                                            validateemptytext="True"
                                                                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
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
                                            <tr style="height: 40px;">
                                                <td>&#160;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table style="width: 100%; height: 100px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:label id="lblConfigurations" skinid="DashboardText" runat="server"></asp:label>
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
                                                                <table class="userdetails_content" style="width: 100%; height: 70px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 30%">
                                                                                        <asp:label id="lblSelectSubject" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td style="width: 2%">:
                                                                                    </td>
                                                                                    <td>
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:textbox id="txtSubjectId" runat="server" width="102px" readonly="True" maxlength="30"></asp:textbox>
                                                                                                </td>
                                                                                                <td style="width: 2%"></td>
                                                                                                <td>
                                                                                                    <asp:button id="cmdSelect" runat="server" width="51px"
                                                                                                        causesvalidation="False" />
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                        <asp:hiddenfield id="hinhCrfObjectId" runat="server" />
                                                                                        <asp:hiddenfield id="hinhSiteID" runat="server" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:customvalidator id="vcstSubjectId" runat="server" clientvalidationfunction="ClientValidationSubject"
                                                                                            controltovalidate="txtSubjectId" cssclass="mandatory"
                                                                                            validateemptytext="True"
                                                                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <span class="mandatory">&#160;</span>
                                                                                    </td>
                                                                                    <td style="width: 30%">&nbsp;
                                                                                    </td>
                                                                                    <td style="width: 2%">&nbsp;
                                                                                    </td>
                                                                                    <td>&nbsp;<asp:button id="cmdClear" runat="server" width="51px"
                                                                                        causesvalidation="False" onclick="cmdClear_Click" />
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
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 10px;" valign="top">
                        <td></td>
                    </tr>
                    <tr style="height: 20px;" valign="top">
                        <td valign="top" align="left">
                            <table width="10%" cellpadding="2" cellspacing="0" border="0">
                                <tr valign="top">
                                    <td valign="top">
                                        <asp:button id="cmdSubmit" runat="server" onclick="cmdSubmit_Click" />
                                    </td>
                                    <td valign="top">
                                        <asp:button id="cmdCancel" runat="server" causesvalidation="False" onclick="cmdCancel_Click" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 10px;" valign="top">
                        <td></td>
                    </tr>
                    <tr style="height: 30px;">
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:hiddenfield id="hinhTranId" runat="server" />
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="TrialManagement.Master" AutoEventWireup="true" CodeBehind="CreateUpdateBackupTrial.aspx.cs" Inherits="Acceliant.TrialManagement.CreateUpdateBackupTrial" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>

<asp:Content ID="CreateUpdateBackupTrialContent" ContentPlaceHolderID="cphTrialManagement" runat="server">
    <link rel='stylesheet' href='../css/calendar.css' title='calendar' />
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">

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

            //Example = Jan-01-0000 mm/dd/yyyy
            if (oGlobalDateFormat == "1") {
                sDateString = oDateFormat['Month'] + "/" + oDateFormat['Date'] + "/" + oDateFormat['FullYear'];
            }
            return sDateString;
        }
        function HideRecurring(val) {
            if (val == "Show") {
                document.getElementById('<%=divRecur.ClientID%>').style.display = 'block';
            }
            else {
                document.getElementById('<%=divRecur.ClientID%>').style.display = 'none';
            }
        }
        function OnDemand(val) {
            document.getElementById('<%=divRecur.ClientID%>').style.display = 'none';
        }
        var month_name = new Array("Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec");
        function Recurring(val) {
            document.getElementById('<%=divRecur.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlDate.ClientID%>').style.display = 'block';
            document.getElementById('<%=radDaily.ClientID%>').checked = true;
            document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
            document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
        }
        function Daily(val) {
            document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
            document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
            document.getElementById('<%=pnlDate.ClientID%>').style.display = 'block';
        }
        function Weekly(val) {
            document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
            document.getElementById('<%=pnlDate.ClientID%>').style.display = 'block';
        }
        function Monthly(val) {

            document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
            document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlDate.ClientID%>').style.display = 'block';
        }
        function ClientValidationName(val, args) {
            var objName = document.getElementById('<%=txtName.ClientID%>');
            var Name = args.Value;
            var errorMessage = document.getElementById('<%=hinhErrorMsg.ClientID%>').value.split('|');
        var Index = -1;
        if (Name.length == 0) {
            Index = 0;
        }
        else if (SpecialCharacterValidation(Name) == false) {
            Index = 1;
        }
        if (Index == -1) {
            args.IsValid = true;
            objName.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage[Index];
            objName.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }
    function ClientValidationDescription(val, args) {
        var objDescription = document.getElementById('<%=txtDescription.ClientID%>');
        var Description = args.Value;
        var errorMessage = document.getElementById('<%=hinhErrorDescription.ClientID%>').value.split('|');
        var Index = -1;
        if (Description.length > 50) {
            Index = 0;
        }
        if (Index == -1) {
            args.IsValid = true;
            objDescription.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage[Index];
            objDescription.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }
    function ClientValidationBackupPath(val, args) {
        var objBackupPath = document.getElementById('<%=txtBackupPath.ClientID%>');
        var BackupPath = args.Value;
        var errorMessage = document.getElementById('<%=hinhErrorBackupPath.ClientID%>').value.split('|');
        var Index = -1;
        if (BackupPath.length == 0) {
            Index = 0;
        }
        if (Index == -1) {
            args.IsValid = true;
            objBackupPath.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage[Index];
            objBackupPath.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }
    function ClientValidationTerms(val, args) {

        var ErrIndex = -1;
        var weekCheck = -1;
        var strappend = 'Validation';

        if (document.getElementById('<%=rbRecurring.ClientID%>').checked == true) {
            if (document.getElementById('<%=txtStartDate.ClientID%>').value == "") {
                ErrIndex = 3;
                if (strappend != 'Validation')
                    strappend = strappend + "<li>" + errorMessage[3] + "</br></li>";
                else
                    strappend = errorMessage[3] + "</br>";
            }


            if (document.getElementById('<%=radWeekly.ClientID%>').checked == true) {

                if (document.getElementById('<%=chkSunday.ClientID%>').checked == true)
                    weekCheck = 1;
                if (document.getElementById('<%=chkMonday.ClientID%>').checked == true)
                    weekCheck = 1;
                if (document.getElementById('<%=chkTuesday.ClientID%>').checked == true)
                    weekCheck = 1;
                if (document.getElementById('<%=chkWednesday.ClientID%>').checked == true)
                    weekCheck = 1;
                if (document.getElementById('<%=chkThursday.ClientID%>').checked == true)
                    weekCheck = 1;
                if (document.getElementById('<%=chkFriday.ClientID%>').checked == true)
                    weekCheck = 1;
                if (document.getElementById('<%=chkSaturday.ClientID%>').checked == true)
                    weekCheck = 1;

                if (weekCheck == -1) {
                    ErrIndex = 5;
                    if (strappend != 'Validation')
                        strappend = strappend + "<li>" + errorMessage[5] + "</br></li>";
                    else
                        strappend = errorMessage[5] + "</br>";
                }
            }
            if (document.getElementById('<%=radMonthly.ClientID%>').checked == true) {
                if (document.getElementById('<%=txtDay.ClientID%>').value == '') {
                        ErrIndex = 6;
                        if (strappend != 'Validation')
                            strappend = strappend + "<li>" + errorMessage[6] + "</br></li>";
                        else
                            strappend = errorMessage[6] + "</br>";
                    }
                }
            }
            if (ErrIndex == -1) {
                args.IsValid = true;
            }
            else {

                val.errormessage = strappend;
                args.IsValid = false;
            }
            return;
        }


        function ClientValidationDate(val, args) {
            if (document.getElementById('<%=rbRecurring.ClientID%>').checked == true) {
                var errorMessage = document.getElementById('<%=hinhStartDateErrmsg.ClientID%>').value.split('|');
                var objScreeningDate = document.getElementById('<%=txtStartDate.ClientID%>').value;
                var Index = -1;
                var NewValue = args.Value;
                ChangeDateFormat();
                if (CheckWithDate(NewValue, 1) == false) {
                    Index = 4;
                    val.errormessage = errorMessage[0];
                    objScreeningDate.className = 'ValidtionStyle';
                    args.IsValid = false;
                    return;
                }
                if (NewValue.length == 0) {
                    val.errormessage = errorMessage[1];
                    objScreeningDate.className = 'ValidtionStyle';
                    args.IsValid = false;
                    return;
                }
            }
            return false;
        }
        function CheckWithDate(pNewValue, val) {
            pNewValue = document.getElementById('<%=hinhStartDate.ClientID%>').value;
            var theInput = pNewValue;
            var theDay = theInput.substring(0, theInput.indexOf("-"));
            var theMon = theInput.substring(theInput.indexOf("-") + 1, theInput.lastIndexOf("-"));
            var theYear = theInput.substring(theInput.lastIndexOf("-") + 1, theInput.length);
            var monFlag = 0;
            var monIndx = 0;
            var scrdate = "";
            for (var i = 0; i < month_name.length; i++) {
                if (theMon.toLowerCase() == month_name[i].toLowerCase()) {
                    monFlag = 1;
                    monIndx = i + 1;
                    if (monIndx <= 9)
                        monIndx = "0" + monIndx;
                    break;
                }
            }
            scrdate = monIndx + "/" + theDay + "/" + theYear;

            var snrdate = new Date(scrdate);

            var date2 = document.getElementById('<%=hinhDate.ClientID%>').value;
        var currDate = new Date(date2);
        var dd = currDate.getDate();
        var mm = currDate.getMonth() + 1;
        var yy = currDate.getFullYear();

        var dd1 = snrdate.getDate();
        var mm1 = snrdate.getMonth() + 1;
        var yy1 = snrdate.getFullYear();

        var cdate = mm + "/" + dd + "/" + yy;
        var sdate = mm1 + "/" + dd1 + "/" + yy1;

        enrdate = new Date(cdate);
        snrdate = new Date(sdate);

        if (snrdate < enrdate) {
            return false;
        }
    }

    function ChangeDateFormat() {
        var txtdate = document.getElementById("<%=txtStartDate.ClientID%>").value;
        var arrstrValues = txtdate.split("/");
        var strMonth;

        strDate = arrstrValues[1];
        strYear = arrstrValues[2];
        switch (arrstrValues[0]) {
            case "01":
                strMonth = "Jan";
                break;
            case "02":
                strMonth = "Feb";
                break;
            case "03":
                strMonth = "Mar";
                break;
            case "04":
                strMonth = "Apr";
                break;
            case "05":
                strMonth = "May";
                break;
            case "06":
                strMonth = "Jun";
                break;
            case "07":
                strMonth = "Jul";
                break;
            case "08":
                strMonth = "Aug";
                break;
            case "09":
                strMonth = "Sep";
                break;
            case "10":
                strMonth = "Oct";
                break;
            case "11":
                strMonth = "Nov";
                break;
            case "12":
                strMonth = "Dec";
                break;
        }
        strVal = strDate + "-" + strMonth + "-" + strYear;

        document.getElementById('<%=hinhStartDate.ClientID%>').value = strVal;
        return false;
    }

    function IsValidDay(val, args) {
        if (document.getElementById('<%=rbRecurring.ClientID%>').checked == true) {
            if (document.getElementById('<%=radMonthly.ClientID%>').checked == true) {
                var txtday = document.getElementById("<%=txtDay.ClientID%>").value;
                var errorMessage;

                if (!(isNaN(txtday))) {
                    if (txtday < 1 || txtday > 31) {
                        val.errormessage = '<%=strAlertDay%>';
                        txtday.className = 'ValidtionStyle';
                        args.IsValid = false;
                        document.getElementById("<%=txtDay.ClientID%>").value = '';
                        return;
                    }
                }
                else {
                    val.errormessage = document.getElementById('<%=hinhDayErrmsg.ClientID%>').value
                    txtday.className = 'ValidtionStyle';
                    args.IsValid = false;
                    document.getElementById("<%=txtDay.ClientID%>").value = '';
                    return;
                }
            }
        }
        return false;
    }

    function SelectSite(txtsites, hinhsites) {
        var strTxtSites = document.getElementById(txtsites).value;
        var strSiteIDs = document.getElementById(hinhsites).value;
        strTxtSites = "";
        strSiteIDs = "";
        var fieldtest = '../Sites/SitesPopup.aspx?SelectionMode=M&ctlId=' + hinhsites + '&ctlTxt=' + txtsites + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites;
        ShowPopup(700, 400, fieldtest)
        return false;
    }

    </script>
    <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 10px">
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <table style="width: 97%;" align="center" cellpadding="0" cellspacing="1" border="0">
                                <tr>
                                    <td valign="bottom" style="width: 84%">
                                        <table cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                                    <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                                </td>
                                                <td valign="bottom">&nbsp;&nbsp;<asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td class="tdnowrap" style="width: 16%" align="center">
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
                                                    <asp:ValidationSummary ID="vsumMessage" runat="server" CssClass="mandatory" HeaderText="" ShowMessageBox="false" DisplayMode="BulletList" ShowSummary="true" />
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
                        <td class="tdnowrap">
                            <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr style="height: 200px" valign="top">
                                    <td style="width: 48%">
                                        <table style="width: 70%" cellspacing="0" cellpadding="0" border="0" align="left">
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
                                                                        <td valign="top">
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
                                                                                        <asp:Label ID="lblName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 63%">
                                                                                        <asp:TextBox ID="txtName" runat="server" Width="200px" MaxLength="50"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhErrorMsg" runat="server" />
                                                                                        <asp:CustomValidator ID="vcstName" runat="server" ClientValidationFunction="ClientValidationName"
                                                                                            ControlToValidate="txtName" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 1%;"></td>
                                                                                    <td style="width: 1%"></td>
                                                                                    <td class="tdnowrap" style="width: 35%">
                                                                                        <asp:Label ID="lblDescription" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 63%">
                                                                                        <asp:TextBox ID="txtDescription" runat="server" Height="100px" Width="200px" TextMode="MultiLine"
                                                                                            Rows="5"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhErrorDescription" runat="server" />
                                                                                        <asp:CustomValidator ID="vcstDecription" runat="server" ClientValidationFunction="ClientValidationDescription"
                                                                                            ControlToValidate="txtDescription" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 1%;"></td>
                                                                                    <td style="width: 1%">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td class="tdnowrap" style="width: 35%">
                                                                                        <asp:Label ID="lblStatus" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td class="tdnowrap" style="width: 63%">
                                                                                        <asp:DropDownList ID="cboStatus" runat="server" ToolTip="Status" Width="200px" class="TextBoxStyle">
                                                                                            <asp:ListItem Value="Active"></asp:ListItem>
                                                                                            <asp:ListItem Value="Suspended"></asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 1%;"></td>
                                                                                    <td style="width: 1%">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td class="tdnowrap" style="width: 35%">
                                                                                        <asp:Label ID="lblBackupPath" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td class="tdnowrap" style="width: 63%">
                                                                                        <asp:TextBox ID="txtBackupPath" runat="server" Width="200px" MaxLength="50"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhErrorBackupPath" runat="server" />
                                                                                        <asp:CustomValidator ID="vcstBackupPath" runat="server" ClientValidationFunction="ClientValidationBackupPath"
                                                                                            ControlToValidate="txtBackupPath" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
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
                    <tr>
                        <td style="height: 10px"></td>
                    </tr>
                    <tr>
                        <td>
                            <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="tdnowrap" style="width: 25%" align="left">
                                                    <table style="width: 70%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblRenewalFrequency" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="tdnowrap">
                                                                <table class="userdetails_content" style="width: 100%; height: 100px" cellspacing="0"
                                                                    cellpadding="0" border="0">

                                                                    <tr class="dashboard_content">
                                                                        <td class="tdnowrap" style="width: 15%" align="left">
                                                                            <asp:RadioButton ID="rbOnDemand" GroupName="Frequency" CssClass="PageText" runat="server" Checked />
                                                                            <asp:RadioButton ID="rbRecurring" GroupName="Frequency" runat="server" CssClass="PageText" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10px"></td>
                                                                    </tr>
                                                                    <tr class="dashboard_content">
                                                                        <td align="left" class="labelfont">
                                                                            <div id="divRecur" runat="server">
                                                                                <table width="100%" border="0" cellspacing="0" cellpadding="0" class="TableBorder">
                                                                                    <tr>
                                                                                        <td colspan="3" align="left">
                                                                                            <asp:Panel ID="pnlDate" runat="server" Style="display: none">
                                                                                                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                                                                                    <tr>
                                                                                                        <td class="tdnowrap" width="10%">&nbsp;<asp:Label ID="lblIfRecurringStart" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                        </td>
                                                                                                        <td class="tdnowrap" width="10%">
                                                                                                            <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>
                                                                                                            <asp:CustomValidator ID="vcstdate" runat="server" ClientValidationFunction="ClientValidationDate"
                                                                                                                ControlToValidate="txtStartDate" CssClass="mandatory" ValidateEmptyText="True"
                                                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                                        </td>
                                                                                                        <td class="tdnowrap" width="5%">
                                                                                                            <img src='../Images/cal.png' alt="" height="18px" align="middle" onmouseover="fnInitCalendar(this, '<%=txtStartDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '1')" />
                                                                                                        </td>
                                                                                                        <td class="tdnowrap" width="5%">&nbsp;<asp:Label ID="lblTime" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                        </td>
                                                                                                        <td class="tdnowrap" width="15%">
                                                                                                            <asp:DropDownList ID="cboHours" runat="server">
                                                                                                                <asp:ListItem Selected="True">00</asp:ListItem>
                                                                                                                <asp:ListItem>01</asp:ListItem>
                                                                                                                <asp:ListItem>02</asp:ListItem>
                                                                                                                <asp:ListItem>03</asp:ListItem>
                                                                                                                <asp:ListItem>04</asp:ListItem>
                                                                                                                <asp:ListItem>05</asp:ListItem>
                                                                                                                <asp:ListItem>06</asp:ListItem>
                                                                                                                <asp:ListItem>07</asp:ListItem>
                                                                                                                <asp:ListItem>08</asp:ListItem>
                                                                                                                <asp:ListItem>09</asp:ListItem>
                                                                                                                <asp:ListItem>10</asp:ListItem>
                                                                                                                <asp:ListItem>11</asp:ListItem>
                                                                                                                <asp:ListItem>12</asp:ListItem>
                                                                                                                <asp:ListItem>13</asp:ListItem>
                                                                                                                <asp:ListItem>14</asp:ListItem>
                                                                                                                <asp:ListItem>15</asp:ListItem>
                                                                                                                <asp:ListItem>16</asp:ListItem>
                                                                                                                <asp:ListItem>17</asp:ListItem>
                                                                                                                <asp:ListItem>18</asp:ListItem>
                                                                                                                <asp:ListItem>19</asp:ListItem>
                                                                                                                <asp:ListItem>20</asp:ListItem>
                                                                                                                <asp:ListItem>21</asp:ListItem>
                                                                                                                <asp:ListItem>22</asp:ListItem>
                                                                                                                <asp:ListItem>23</asp:ListItem>
                                                                                                            </asp:DropDownList>
                                                                                                            <asp:DropDownList ID="cboMinutes" runat="server">
                                                                                                                <asp:ListItem Selected="True">00</asp:ListItem>
                                                                                                                <asp:ListItem>30</asp:ListItem>
                                                                                                            </asp:DropDownList>
                                                                                                        </td>
                                                                                                        <td class="tdnowrap" width="5%">
                                                                                                            <asp:Label ID="lblTimeZone" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                        </td>
                                                                                                        <td class="tdnowrap" width="40%">
                                                                                                            <asp:RadioButton ID="radDaily" GroupName="subgrpRecurring" runat="server" />
                                                                                                            <asp:RadioButton ID="radWeekly" GroupName="subgrpRecurring" runat="server" />
                                                                                                            <asp:RadioButton ID="radMonthly" GroupName="subgrpRecurring" runat="server" />
                                                                                                        </td>
                                                                                                        <td class="tdnowrap" width="30%"></td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:Panel>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr style="height: 23px">
                                                                                        <td colspan="3" style="width: 10%" align="left">
                                                                                            <asp:Panel ID="pnlWeekDays" Style="display: none" runat="server">
                                                                                                <table style="width: 80%" border="0" align="center" cellpadding="0" cellspacing="0">
                                                                                                    <tr>
                                                                                                        <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                            <asp:CheckBox ID="chkSunday" runat="server" SkinID="CodingChkBox" />
                                                                                                        </td>
                                                                                                        <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                            <asp:CheckBox ID="chkMonday" runat="server" SkinID="CodingChkBox" />
                                                                                                        </td>
                                                                                                        <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                            <asp:CheckBox ID="chkTuesday" runat="server" SkinID="CodingChkBox" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                            <asp:CheckBox ID="chkWednesday" runat="server" SkinID="CodingChkBox" />
                                                                                                        </td>
                                                                                                        <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                            <asp:CheckBox ID="chkThursday" runat="server" SkinID="CodingChkBox" />
                                                                                                        </td>
                                                                                                        <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                            <asp:CheckBox ID="chkFriday" runat="server" SkinID="CodingChkBox" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                            <asp:CheckBox ID="chkSaturday" runat="server" SkinID="CodingChkBox" />
                                                                                                        </td>
                                                                                                        <td style="width: 20%" class="trBgcolorFontBlue">&nbsp;
                                                                                                        </td>
                                                                                                        <td style="width: 20%" class="trBgcolorFontBlue">&nbsp;
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:Panel>
                                                                                            <asp:Panel ID="pnlMonth" Style="display: none" runat="server">
                                                                                                <table border="0" width="100%" cellspacing="3" cellpadding="0">
                                                                                                    <tr>
                                                                                                        <td class="tdnowrap" width="8%">
                                                                                                            <asp:Label ID="lblDay" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                            <asp:TextBox ID="txtDay" runat="server" Style="float: none;" Width="30px"></asp:TextBox>
                                                                                                            <asp:Label ID="lblDayOfeveryMonth" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                            <asp:CustomValidator ID="vcstday" runat="server" ClientValidationFunction="IsValidDay"
                                                                                                                ControlToValidate="txtDay" CssClass="mandatory" ValidateEmptyText="True"
                                                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>

                                                                                            </asp:Panel>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </div>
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
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 10px"></td>
                    </tr>
                </table>
                <table width="100%" border="0" cellpadding="5" cellspacing="1" style="height: 70px">
                    <tr valign="top">
                        <td class="tdnowrap" width="1%"></td>
                        <td class="tdnowrap">
                            <asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
                            <asp:Button ID="cmdSave" runat="server" OnClick="cmdSave_Click" />
                            <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="False" />
                        </td>
                    </tr>
                    <tr style="height: 10px">
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhJobID" runat="server" />
    <asp:HiddenField ID="hinhStatus" runat="server" />
    <asp:HiddenField ID="hinhFrequency" runat="server" />
    <asp:HiddenField ID="hinhSuggestion" runat="server" />
    <asp:HiddenField ID="hinhSuggestionStrength" runat="server" />
    <asp:HiddenField ID="hinhManualCoding" runat="server" />
    <asp:HiddenField ID="hinhSectID" runat="server" />
    <asp:HiddenField ID="hinhDictName" runat="server" />
    <asp:HiddenField ID="hinhDictClass" runat="server" />
    <asp:HiddenField ID="hinhDictCode" runat="server" />
    <asp:HiddenField ID="hinhDictID" runat="server" />
    <asp:HiddenField ID="hinhCheck" Value="0" runat="server" />
    <asp:HiddenField ID="hinhValues" runat="server" />
    <asp:HiddenField ID="hinhSiteID" runat="server" />
    <asp:HiddenField ID="hinhThressid" runat="server" />
    <asp:HiddenField ID="hinhDefaultDictID" runat="server" />
    <asp:HiddenField ID="hinhStartDate" runat="server" />
    <asp:HiddenField ID="hinhDate" runat="server" />
    <asp:HiddenField ID="hinhStartDateErrmsg" runat="server" />
    <asp:HiddenField ID="hinhDayErrmsg" runat="server" />
</asp:Content>

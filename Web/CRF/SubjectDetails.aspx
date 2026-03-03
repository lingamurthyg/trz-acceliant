<%@ Page Title="" Language="C#" MasterPageFile="CRF.Master" AutoEventWireup="true" CodeBehind="SubjectDetails.aspx.cs" Inherits="Acceliant.CRF.SubjectDetails" %>
<asp:Content ID="SubjectDetailscontent" ContentPlaceHolderID="cphPageContent" runat="server">
<link rel='stylesheet' href='../css/calendar.css' title='calendar'/>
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

        //Example = 01/01/00  DD-MMM-YYYY
        if (oGlobalDateFormat == "1") {
            sDateString = oDateFormat['Date'] + "-" + oDateFormat['MonthName'] + "-" + oDateFormat['FullYear'];
        }        
        return sDateString;
    }

    function SelectSites(txtsites, hinhsites, strSitetype) {
        var strTxtSites = document.getElementById(txtsites).value;
        var strSiteIDs = document.getElementById(hinhsites).value;
        var fieldtest = '../Sites/SitesPopup.aspx?SelectionMode=S&ctlId=' + hinhsites + '&ctlTxt=' + txtsites + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites + '&SiteType='+strSitetype;
        //var temp = open(fieldtest, '', 'width=700,height=400 ,screenX=100,screenY=150,left=50,top=150,toolbar=1,scrollbars=1');
        ShowPopup(700, 400, fieldtest)
        return false;
    }
    function OpenNotes(crfobjectid, subjectid, screeningid, lockstatus, initials) {
        var fieldtest = '../NotesAttachments/Notes.aspx?FROMPAGE=Subject&CRFOBJECTID=' + crfobjectid + '&SUBJECTID=' + subjectid + '&SCREENINGID=' + screeningid + '&LOCKSTATUS=' + lockstatus + '&INITIALS=' + initials + '&VISITID=&SECTIONID=';
        ShowPopup(800, 500, fieldtest)
        return false;
    }
    function OpenAttachments(crfobjectid, subjectid, screeningid, lockstatus, initials) {
        var fieldtest = '../NotesAttachments/Attachments.aspx?FROMPAGE=Subject&CRFOBJECTID=' + crfobjectid + '&SUBJECTID=' + subjectid + '&SCREENINGID=' + screeningid + '&LOCKSTATUS=' + lockstatus + '&INITIALS=' + initials + '&VISITID=&SECTIONID=';
        ShowPopup(800, 500, fieldtest)
        return false;
    }
function ShowSelectedVal(crfobjectid,sitetype,Val) {
    window.location.href = "SubjectDetails.aspx?SelectedVal=" + Val+"&CRFOBJECTID="+crfobjectid+"&SITETYPE="+sitetype;
    return false;
}
var month_name = new Array("Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec");

function ClientValidationReason(val, args) {
    var errorMessage = document.getElementById('<%=hinhErrReason.ClientID%>').value.split('|');
    var objValue = document.getElementById('<%=txtResonValue.ClientID%>');
    var Index = -1;
    var NewValue = args.Value;    
    if (NewValue.length == 0) {        
        val.errormessage = errorMessage[0];
        objValue.className = 'ValidtionStyle';
        args.IsValid = false;
        return false;
    }
}
function ClientValidationInitials(val, args) {
    var errorMessage = document.getElementById('<%=hinhErrReason.ClientID%>').value.split('|');
    var objFirstValue = document.getElementById('<%=txtFirstInitial.ClientID%>').value;
    var objLastValue = document.getElementById('<%=txtLastInitial.ClientID%>').value;
    var objMiddleValue = document.getElementById('<%=txtMiddleInitial.ClientID%>').value;    
    if (objFirstValue == '') {
        Index = 1;
        val.errormessage = errorMessage[1];
        objFirstValue.className = 'ValidtionStyle';
        args.IsValid = false;
        return false;
    }
    else if (objLastValue == '') {
        Index = 1;
        val.errormessage = errorMessage[1];
        objLastValue.className = 'ValidtionStyle';
        args.IsValid = false;
        return false;
    }
    else if (SpecialCharacterValidation(objFirstValue) == false) {
        Index = 0;
        val.errormessage = errorMessage[2];
        objFirstValue.className = 'ValidtionStyle';
        args.IsValid = false;
        return false;
    }
    else if (SpecialCharacterValidation(objLastValue) == false) {
        Index = 0;
        val.errormessage = errorMessage[2];
        objLastValue.className = 'ValidtionStyle';
        args.IsValid = false;
        return false;
    }
    else if (SpecialCharacterValidation(objMiddleValue) == false) {
        Index = 0;
        val.errormessage = errorMessage[2];
        objMiddleValue.className = 'ValidtionStyle';
        args.IsValid = false;
        return false;
    }
    else if (objFirstValue == '' && objLastValue == '') {
        Index = 1;
        val.errormessage = errorMessage[1];
        objSiteIdentifier.className = 'ValidtionStyle';
        args.IsValid = false;
        return false;
    }
}
function ClientValidationNewValue(val, args) {    
    var errorMessage = document.getElementById('<%=hinhErrMsg.ClientID%>').value.split('|');
    var objValue = document.getElementById('<%=txtEnterNewValue.ClientID%>');
    var SelectVal = document.getElementById('<%=hinhSelectedVal.ClientID%>');
    var NewValue = args.Value;
    if (SelectVal.value == "SUBJECTID") {
        if (NewValue.length == 0) {
            Index = 2;
            val.errormessage = errorMessage[2];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
    }
    else if (SelectVal.value == "SCREENINGID") {
        if (NewValue.length == 0) {
            Index = 0;
            val.errormessage = errorMessage[0];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
    }
    else if (SelectVal.value == "SCREENINGDATE") {       
        if (checkdate(NewValue, 1) == false) {          
            Index = 3;
            val.errormessage = errorMessage[3];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        if (CheckCurrentDate(NewValue, 1) == false) {          
            Index = 9;
            val.errormessage = errorMessage[9];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }

        if (CheckWithDate(NewValue, 1) == false) {           
            Index = 4;
            val.errormessage = errorMessage[4];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }

        if (CheckSameDate(NewValue, 1) == false)
        {          
            Index = 5;
            val.errormessage = errorMessage[5];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
    }
    else if (SelectVal.value == "ENROLLMENTDATE") {
        if (checkdate(NewValue, 2) == false) {
            Index = 3;
            val.errormessage = errorMessage[3];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }

        if (CheckCurrentDate(NewValue, 2) == false) {
            Index = 10;
            val.errormessage = errorMessage[10];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }

        if (CheckWithDate(NewValue, 2) == false) {
            Index = 6;
            val.errormessage = errorMessage[6];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }

        if (CheckSameDate(NewValue, 2) == false) {
            Index = 7;
            val.errormessage = errorMessage[7];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
    }
    return;
}
function CheckCurrentDate(pTempValue, pFlag) 
{
    var theInput = pTempValue;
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
    if (snrdate > enrdate) {
        return false;
    }
}
function checkdate(pTempValue, pFlag) {
   
    var err = 0
    var ok = "yes";
    var temp;
    var temp1;
    for (var i = 0; i < pTempValue.length; i++) {
        temp = "" + pTempValue.substring(i, i + 1);
        temp = temp.charCodeAt(0);
        if ((temp < 47 && temp > 59) || (temp < 64 && temp > 91) || (temp < 96 && temp > 123))
            err = 1;
    }
    if (pTempValue.length != 11)
        err = 1;
    b = pTempValue.substring(0, 2) // day
    c = pTempValue.substring(2, 3)// '-'
    d = pTempValue.substring(3, 6) // month
    e = pTempValue.substring(6, 7)// '-'
    f = pTempValue.substring(7, 11) // year
    var monFlag = 0;
    var monIndx = 0;
    for (var i = 0; i < month_name.length; i++) {
        if (d.toLowerCase() == month_name[i].toLowerCase()) {
            monFlag = 1;
            monIndx = i + 1;
            break;
        }
    }
    if (!monFlag)
        err = 1;
    if (c != '-')
        err = 1;
    if (b < 1 || b > 31)
        err = 1;
    if (e != '-')
        err = 1;
    if (f < 0 || f > 4713)
        err = 1;
    if (monIndx == 4 || monIndx == 6 || monIndx == 9 || monIndx == 11) {
        if (b == 31)
            err = 1;
    }
    if (monIndx == 2) {
        var g = parseInt(f / 4)
        if (isNaN(g)) {
            err = 1
        }
        if (b > 29)
            err = 1;
        if (b == 29 && ((f / 4) != parseInt(f / 4)))
            err = 1;
    }
    if (err == 1) {        
        return false;
    }
}
function CheckSameDate(pNewValue, val) {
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
            if (monIndx < 9)
                monIndx = "0" + monIndx;
            break;
        }
    }
    scrdate = monIndx + "/" + theDay + "/" + theYear;
    if (val == 1) {
        var date2 = document.getElementById('<%=hinhEnrollmentDate.ClientID%>').value;
    }
    else {
        var date2 = document.getElementById('<%=hinhScreeningDate.ClientID%>').value;
    }

    if (scrdate == date2) {
        return false;
    }
    //return true;
}
function CheckWithDate(pNewValue, val) {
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
    
    if (val == 1) {
        var date2 = document.getElementById('<%=hinhEnrollmentDate.ClientID%>').value;
    }
    else {
        var date2 = document.getElementById('<%=hinhScreeningDate.ClientID%>').value;
    }    

    var theInput1 = date2;
    var theDay1 = theInput1.substring(0, theInput1.indexOf("-"));
    var theMon1 = theInput1.substring(theInput1.indexOf("-") + 1, theInput1.lastIndexOf("-"));
    var theYear1 = theInput1.substring(theInput1.lastIndexOf("-") + 1, theInput1.length);
    var monFlag1 = 0;
    var monIndx1 = 0;
    var erdate = "";
    for (var i = 0; i < month_name.length; i++) {
        if (theMon1.toLowerCase() == month_name[i].toLowerCase()) {
            monFlag1 = 1;
            monIndx1 = i + 1;
            if (monIndx1 <= 9)
                monIndx1 = "0" + monIndx1;
            break;
        }
    }    
    erdate = monIndx1 + "/" + theDay1 + "/" + theYear1;
   
    var enrdate = new Date(erdate);
    var snrdate = new Date(scrdate);    
    var dd = enrdate.getDate();
    var mm = enrdate.getMonth() + 1;
    var yy = enrdate.getFullYear();

    var dd1 = snrdate.getDate();
    var mm1 = snrdate.getMonth() + 1;
    var yy1 = snrdate.getFullYear();

    var cdate = mm + "/" + dd + "/" + yy;
    var sdate = mm1 + "/" + dd1 + "/" + yy1;

    enrdate = new Date(cdate);
    snrdate = new Date(sdate);
   
    if (val == 1) {
        if (snrdate > enrdate) {
            return false;
        }
    }
    else {
        if (snrdate < enrdate) {
            return false;
        }
    }
    //return true;
}
    </script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom" style="width: 99%" align="left">
                                        <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        <asp:Label ID="lblSubject" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        <asp:Label ID="lblInitial" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
            <td class="tdnowrap" valign="top">
                <table width="97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="tdnowrap">
                            <asp:LinkButton ID="lnkNotes" runat="server" SkinID="GridLink">
                            </asp:LinkButton>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdnowrap">
                            <asp:LinkButton ID="lnkAttachment" runat="server" SkinID="GridLink">
                            </asp:LinkButton>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="tdnowrap" valign="top">
                <table width="97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="tdnowrap" valign="top">
                            <table width="40%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="top">
                                        <table width="50%" align="left" cellpadding="1" cellspacing="1" border="0" class="userdetails_content">
                                            <tr class="box_header">
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblProperty" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                </td>
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblValue" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                </td>
                                                <td width="10%">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 3px">
                                                </td>
                                            </tr>
                                            <tr class="GridViewRowStyle">
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblSiteID" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblSiteIDVal" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td width="10%">
                                                    &nbsp;<asp:Button ID="cmdEditSiteID" runat="server" />
                                                </td>
                                            </tr>
                                            <tr class="GridViewAlternatingRowStyle">
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblScreeningID" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblScreeningIDVal" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td width="10%">
                                                    &nbsp;<asp:Button ID="cmdScreeningID" runat="server" />
                                                </td>
                                            </tr>
                                            <tr class="GridViewRowStyle">
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblSubjectID" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblSubjectIDVal" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td width="10%">
                                                    &nbsp;<asp:Button ID="cmdSubjectID" runat="server" />
                                                </td>
                                            </tr>
                                            <tr class="GridViewAlternatingRowStyle">
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblInitials" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblInitialsVal" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td width="10%">
                                                    &nbsp;<asp:Button ID="cmdInitials" runat="server" />
                                                </td>
                                            </tr>
                                            <tr class="GridViewRowStyle">
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblScreeningDate" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblScreeningDateVal" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td width="10%">
                                                    &nbsp;<asp:Button ID="cmdScreeningDate" runat="server" />
                                                </td>
                                            </tr>
                                            <tr class="GridViewAlternatingRowStyle">
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblEnrollmentDate" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td width="20%">
                                                    &nbsp;<asp:Label ID="lblEnrollmentDateVal" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td width="10%">
                                                    &nbsp;<asp:Button ID="cmdEnrollmentdate" runat="server" />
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
            <td height="10px">
            </td>
        </tr>
        <asp:Panel ID="pnlReason" runat="server">
            <tr>
                <td>
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td>
                                <table style="width: 40%" align="left" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="tdnowrap" style="width: 25%" align="left">
                                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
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
                                                    <td style="height: 3px">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <table class="userdetails_content" style="width: 100%; height: 150px" cellspacing="0"
                                                            cellpadding="0" border="0">
                                                            <tr class="dashboard_content">
                                                                <td class="tdnowrap">
                                                                    <table style="width: 100%" cellpadding="5" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td class="tdnowrap" width="20%" align="left">
                                                                                <asp:Label ID="lblEditedOld" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                            </td>
                                                                            <td class="tdnowrap" width="60%" align="left">
                                                                                <asp:Label ID="lblEditedOldValue" runat="server" SkinID="FieldText"></asp:Label>
                                                                            </td>
                                                                            <td class="tdnowrap" width="20%" align="left">
                                                                            </td>
                                                                        </tr>
                                                                        <tr valign="bottom">
                                                                            <td class="tdnowrap" valign="middle" width="20%" align="left">
                                                                                <asp:Label ID="lblEnterNew" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                            </td>
                                                                            <td class="tdnowrap" width="60%" valign="middle" align="left">
                                                                                <asp:DropDownList ID="ddlSiteList" runat="server">
                                                                                </asp:DropDownList>
                                                                                <asp:TextBox ID="txtFirstInitial" MaxLength="1" runat="server" Columns="1">
                                                                                </asp:TextBox>
                                                                                <asp:TextBox ID="txtMiddleInitial" MaxLength="1" runat="server" Columns="1">
                                                                                </asp:TextBox>
                                                                                <asp:TextBox ID="txtLastInitial" MaxLength="1" runat="server" Columns="1">
                                                                                </asp:TextBox>
                                                                                <asp:TextBox ID="txtEnterNewValue" runat="server" width="90%">
                                                                                </asp:TextBox>
                                                                                <asp:HiddenField ID="hinhErrMsg" runat="server" />
                                                                                <asp:CustomValidator ID="vcstNewValue" runat="server" ClientValidationFunction="ClientValidationNewValue"
                                                                                    ControlToValidate="txtEnterNewValue" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />">
                                                                                </asp:CustomValidator>
                                                                            </td>
                                                                            <td class="tdnowrap" width="20%" align="left">
                                                                                <asp:panel ID="pnlCal" runat="server">
                                                                                    <img src='../Images/cal.png' align='top' alt='' onmouseover="fnInitCalendar(this, '<%=txtEnterNewValue.ClientID%>', 'style=../css/calendar_blue.css,instance=single', '1')" />
                                                                                </asp:panel>
                                                                                <asp:Button ID="cmdSites" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr valign="bottom">
                                                                            <td class="tdnowrap" width="20%" valign="middle" align="left">
                                                                                <asp:Label ID="lblReson" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                            </td>
                                                                            <td class="tdnowrap" width="60%" align="left">
                                                                                <asp:TextBox ID="txtResonValue" runat="server" TextMode="MultiLine" width="90%" Rows="5">
                                                                                </asp:TextBox>
                                                                                <asp:HiddenField ID="hinhErrReason" runat="server" />
                                                                                <asp:CustomValidator ID="vcstReason" runat="server" ClientValidationFunction="ClientValidationReason"
                                                                                    ControlToValidate="txtResonValue" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />">
                                                                                </asp:CustomValidator>
                                                                            </td>
                                                                            <td class="tdnowrap" width="20%" align="left">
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
                    <table width="100%" cellpadding="5" cellspacing="1" border="0">
                        <tr>
                            <td style="width: 1%">
                            </td>
                            <td>
                                <asp:Button ID="cmdSubmit" runat="server" onclick="cmdSubmit_Click" />
                                <asp:Button ID="cmdCancel" runat="server" onclick="cmdCancel_Click" CausesValidation="false" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </asp:Panel>
        <tr>
            <td style="height: 30px">
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
    <asp:HiddenField ID="hinhSelectedVal" runat="server" />
    <asp:HiddenField ID="hinhSiteType" runat="server" />
    <asp:HiddenField ID="hinhSiteIDs" runat="server" />
    <asp:HiddenField ID="hinhEnrollmentDate" runat="server" />
    <asp:HiddenField ID="hinhScreeningDate" runat="server" />
    <asp:HiddenField ID="hinhOldSiteID" runat="server" />
    <asp:HiddenField ID="hinhDate" runat="server" />
</asp:Content>

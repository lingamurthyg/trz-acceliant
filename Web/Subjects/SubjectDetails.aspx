<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="SubjectDetails.aspx.cs" Inherits="Acceliant.Subjects.SubjectDetails" %>
<asp:Content ID="SubjectDetailsListcontent" ContentPlaceHolderID="cphSubjects" runat="server">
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
        var fieldtest = '../Sites/SitesOperations.aspx?SelectionMode=S&ctlId=' + hinhsites + '&ctlTxt=' + txtsites + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites + '&SiteType='+strSitetype;
        //var temp = open(fieldtest, '', 'width=700,height=400 ,screenX=100,screenY=150,left=50,top=150,toolbar=1,scrollbars=1');
        ShowPopup(700, 400, fieldtest)
        return false;
    } 
function ShowSelectedVal(Val) {
    alert(Val);
    window.location.href = "SubjectDetailsList.aspx?SelectedVal=" + Val;
    return false;
}
var month_name = new Array("Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec");

function ClientValidationNewValue(val, args) {

    var errorMessage = document.getElementById('<%=hinhErrMsg.ClientID%>').value.split('|');
    var objValue = document.getElementById('<%=txtEnterNewValue.ClientID%>');
    var SelectVal = document.getElementById('<%=hinhSelectedVal.ClientID%>');
    var Index = -1;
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
    else if (SelectVal.value == "SCREENINGDATE") 
    {
        if (checkdate(NewValue, 1) == false)
        {
            Index = 3;
            val.errormessage = errorMessage[3];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }

        if (CheckWithDate(NewValue, 1) == false) 
        {
            Index = 4;
            val.errormessage = errorMessage[4];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }

        if (CheckSameDate(NewValue,1) == false) {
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

        if (CheckWithDate(NewValue,2) == false) {
            Index = 6;
            val.errormessage = errorMessage[6];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }

        if (CheckSameDate(NewValue,2) == false) {
            Index = 7;
            val.errormessage = errorMessage[7];
            objValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
    }
    return;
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
    return true;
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

    var enrdate = new Date(date2);
    var snrdate = new Date(scrdate);

    var dd = enrdate.getDate();
    var mm = enrdate.getMonth() + 1;
    var yy = enrdate.getFullYear();

    var dd1 = snrdate.getDate();
    var mm1 = snrdate.getMonth() + 1;
    var yy1 = snrdate.getFullYear();

    var cdate = mm + "-" + dd + "-" + yy;
    var sdate = mm1 + "-" + dd1 + "-" + yy1;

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
    return true;
}
    </script>
    <table width="100%" cellpadding="0" cellspacing="0" class="TableBorder" style="height: 493px">
        <tr>
            <td class="RightTableHeaderTop" valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 28px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);"
                        valign="middle">
                        <td>
                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td valign="middle" align="left" class="ImageColumnWidth">
                                        <img style="vertical-align: bottom" alt="" height="22px" src="../Images/lnb_subjdetails.png" />
                                    </td>
                                    <td valign="middle" align="left" width="98%">
                                        <asp:Label ID="lblHeading" runat="server" SkinID="HeaderText"></asp:Label>
                                        &nbsp;&nbsp;|
                                        <asp:Label ID="lblSubject" runat="server" SkinID="HeaderText"></asp:Label>
                                        &nbsp;&nbsp;|
                                        <asp:Label ID="lblInitial" runat="server" SkinID="HeaderText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                     <tr>
                        <td height="15%">
                        </td>
                    </tr>
                    <tr>
                        <td style="background-color: white" height="10px" valign="top">
                            <table width="100%" cellpadding="5" border="0">
                                <tr>
                                    <td style="width: 50%" valign="top">
                                        <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td>
                                                    <asp:ValidationSummary ID="vsumMessage" runat="server" class="mandatoryText" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblStatusMsg" runat="server" SkinID="Mandatory"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="10%">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" width="45%" cellpadding="2" cellspacing="2" align="left" >
                                <tr class="GridViewHeaderStyle">
                                    <td width="10%" >
                                        <asp:Label ID="lblProperty" runat="server" CssClass="GridViewHeaderStyle"></asp:Label>
                                    </td>
                                    <td width="20%" >
                                        <asp:Label ID="lblValue" runat="server" CssClass="GridViewHeaderStyle"></asp:Label>
                                    </td>
                                    <td width="15%">
                                        &nbsp;
                                    </td>                                    
                                </tr>
                                <tr class="GridViewRowStyle">
                                    <td  width="10%">
                                        <asp:Label ID="lblSiteID" runat="server"></asp:Label>
                                    </td>
                                    <td width="20%">
                                        <asp:Label ID="lblSiteIDVal" runat="server"></asp:Label>
                                    </td>
                                    <td width="15%">
                                        <asp:Button ID="cmdEditSiteID" runat="server" />                                        
                                    </td>
                                </tr>
                                <tr class="GridViewAlternatingRowStyle">
                                    <td  width="10%">
                                        <asp:Label ID="lblScreeningID" runat="server"></asp:Label>
                                    </td>
                                    <td width="20%">
                                        <asp:Label ID="lblScreeningIDVal" runat="server"></asp:Label>
                                    </td>
                                    <td width="15%">
                                        <asp:Button ID="cmdScreeningID" runat="server" />
                                    </td>
                                </tr>
                                <tr class="GridViewRowStyle">
                                    <td  width="10%">
                                        <asp:Label ID="lblSubjectID" runat="server"></asp:Label>
                                    </td>
                                    <td width="20%">
                                        <asp:Label ID="lblSubjectIDVal" runat="server"></asp:Label>
                                    </td>
                                    <td width="15%">
                                        <asp:Button ID="cmdSubjectID" runat="server" />
                                    </td>
                                </tr>
                                <tr class="GridViewAlternatingRowStyle">
                                    <td  width="10%">
                                        <asp:Label ID="lblInitials" runat="server"></asp:Label>
                                    </td>
                                    <td width="20%">
                                        <asp:Label ID="lblInitialsVal" runat="server"></asp:Label>
                                    </td>
                                    <td width="15%">
                                        <asp:Button ID="cmdInitials" runat="server" />
                                    </td>
                                </tr>
                                <tr class="GridViewRowStyle">
                                    <td  width="10%">
                                        <asp:Label ID="lblScreeningDate" runat="server"></asp:Label>
                                    </td>
                                    <td width="20%">
                                        <asp:Label ID="lblScreeningDateVal" runat="server"></asp:Label>
                                    </td>
                                    <td width="15%">
                                        <asp:Button ID="cmdScreeningDate" runat="server" />
                                    </td>
                                </tr>
                                <tr class="GridViewAlternatingRowStyle">
                                    <td  width="10%">
                                        <asp:Label ID="lblEnrollmentDate" runat="server"></asp:Label>
                                    </td>
                                    <td width="20%">
                                        <asp:Label ID="lblEnrollmentDateVal" runat="server"></asp:Label>
                                    </td>
                                    <td width="15%">
                                        <asp:Button ID="cmdEnrollmentdate" runat="server" />                                        
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <asp:Panel ID="pnlReason" runat="server">
                    <tr>
                        <td colspan="4" style="background-color: white" height="150px" valign="top">
                            <table width="100%" cellpadding="10" border="0">
                                <tr>
                                    <td style="width: 50%" valign="top">
                                        <table width="40%" cellpadding="3" cellspacing="0" border="0" class="TableBorder">
                                            <tr class="ContentHeader">
                                                <td class="PageText" width="38%" align="left">
                                                    <b>
                                                        <asp:Label ID="lblResonHeading" runat="server" SkinID="Legend"></asp:Label></b>
                                                </td>
                                                <td style="width: 2%">
                                                    <img src="../Images/info.png" alt="" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">                                                        
                                                        <tr>
                                                            <td width="1%">
                                                            </td>
                                                            <td width="10%" align="left" class="PageText">
                                                                <asp:Label ID="lblEditedOld" runat="server"></asp:Label>
                                                            </td>
                                                            <td width="1%" align="left">
                                                                :
                                                            </td>
                                                            <td width="15%">
                                                                <asp:Label ID="lblEditedOldValue" runat="server"></asp:Label>
                                                            </td>
                                                            <td width="13%" align="left">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="1%">
                                                            </td>
                                                            <td width="10%" align="left" class="PageText">
                                                                <asp:Label ID="lblEnterNew" runat="server"></asp:Label>
                                                            </td>
                                                            <td width="1%" align="left">
                                                                :
                                                            </td>
                                                            <td width="15%">
                                                            <asp:DropDownList ID="ddlSiteList" runat="server">
                                                                </asp:DropDownList> 
                                                                <asp:TextBox ID="txtFirstInitial" runat="server" Columns="1"></asp:TextBox>
                                                                <asp:TextBox ID="txtMiddleInitial" runat="server" Columns="1"></asp:TextBox>
                                                                <asp:TextBox ID="txtLastInitial" runat="server" Columns="1"></asp:TextBox>
                                                                <asp:TextBox ID="txtEnterNewValue" runat="server" width="77%"></asp:TextBox>                                                                
                                                                <asp:HiddenField ID="hinhErrMsg" runat="server" />
                                                                <asp:CustomValidator ID="vcstNewValue" runat="server" ClientValidationFunction="ClientValidationNewValue"
                                                                    ControlToValidate="txtEnterNewValue" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>                                                                                                                    
                                                            </td>
                                                            <td width="13%" align="left">
                                                            <asp:panel ID="pnlCal" runat="server">
                                                                <img src='../Images/cal.gif' align='top' alt='' onmouseover="fnInitCalendar(this, '<%=txtEnterNewValue.ClientID%>', 'style=../css/calendar_blue.css,instance=single', '1')"/>
                                                                </asp:panel>
                                                                <asp:Button ID="cmdSites" runat="server"  />  
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="1%">
                                                            </td>
                                                            <td width="10%" align="left" class="PageText">
                                                                <asp:Label ID="lblReson" runat="server"></asp:Label>
                                                            </td>
                                                            <td width="1%" align="left">
                                                                :
                                                            </td>
                                                            <td width="15%">
                                                                <asp:TextBox ID="txtResonValue" runat="server" TextMode="MultiLine" Rows="5" ></asp:TextBox>
                                                            </td>
                                                            <td width="13%" align="left"></td>
                                                        </tr>                                                        
                                                        <tr>
                                                            <td height="1px">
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
                    <table width="100%" cellpadding="3" cellspacing="0" border="0">     
                    <tr>
                    <td>                    
                        <asp:Button ID="cmdSubmit" runat="server" onclick="cmdSubmit_Click"  />
                        <asp:Button ID="cmdCancel" runat="server" onclick="cmdCancel_Click" CausesValidation="false" />
                    </td>
                    </tr>
                    </table>

                    </td>
                    </tr>
                    </asp:Panel>
                </table>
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
</asp:Content>

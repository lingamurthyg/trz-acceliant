<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateEproSubject.aspx.cs" Inherits="Acceliant.AccePRO.CreateEproSubject" %>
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

        //Example = 01/01/0000  dd/mm/yyyy

        if (oGlobalDateFormat == "1") {
            sDateString = oDateFormat['Date'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['FullYear'];
        }
        //Example = 0000-01-01 yyyy/mm/dd
        if (oGlobalDateFormat == "2") {
            sDateString = oDateFormat['FullYear'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['Date'];
        }
        //Example = Jan-01-0000 mm/dd/yyyy
        if (oGlobalDateFormat == "3") {
            sDateString = oDateFormat['Month'] + "/" + oDateFormat['Date'] + "/" + oDateFormat['FullYear'];
        }
        if (oGlobalDateFormat == "4") {
            sDateString = oDateFormat['Date'] + "-" + oDateFormat['MonthName'] + "-" + oDateFormat['FullYear'];
        }

        return sDateString;
    }
</script>
<script type="text/javascript" language="javascript">
    var month_name = new Array("Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec");
    function Redirect() {
        window.location.href = "CreateSubject.aspx?FromPage=Create";
        return true;
    }
    function CloseSubjectWindow() {
        if (document.getElementById("<%=hinhSuccess.ClientID%>").value == "1") {
            parent.location.reload();
            fnClose();
        }
    }
    function fnClose() {
        ClosePopup();
        return false;
    }
    function ClientValidationLastValue(val, args) {
        var errorMessage = document.getElementById('<%=hinhErrMsg.ClientID%>').value.split('|');
        var objFirstValue = document.getElementById('<%=txtFirstInitial.ClientID%>').value;
        var objLastValue = document.getElementById('<%=txtLastInitial.ClientID%>').value;
        var Index = -1;
        var NewValue = args.Value;
        if (objFirstValue != '') {
            if (objLastValue == '') {
                Index = 1;
                val.errormessage = errorMessage[1];
                objLastValue.className = 'ValidtionStyle';
                args.IsValid = false;
                return false;
            }
        }
    }
    function ClientValidationSite(val, args) {
        var errorMessage = document.getElementById('<%=hinhErrMsg.ClientID%>').value.split('|');
        var objSelectedSite = document.getElementById('<%=ddlSiteList.ClientID%>').value;
        if (objSelectedSite == '') {
            Index = 2;
            val.errormessage = errorMessage[2];
            objSelectedSite.className = 'ValidtionStyle';
            args.IsValid = false;
            return false;
        }
    }
    function ClientValidationSiteText(val, args) {
        var errorMessage = document.getElementById('<%=hinhErrMsg.ClientID%>').value.split('|');
        var objSelectedSite = document.getElementById('<%=txtSiteID.ClientID%>').value;
        if (objSelectedSite == '') {
            Index = 2;
            val.errormessage = errorMessage[2];
            objSelectedSite.className = 'ValidtionStyle';
            args.IsValid = false;
            return false;
        }
    }

    function ClientValidationNewValue(val, args) {
        var errorMessage = document.getElementById('<%=hinhErrMsg.ClientID%>').value.split('|');
        var objFirstValue = document.getElementById('<%=txtFirstInitial.ClientID%>').value;
        var objLastValue = document.getElementById('<%=txtLastInitial.ClientID%>').value;
        var objMiddleValue = document.getElementById('<%=txtMiddleInitial.ClientID%>').value;
        var Index = -1;
        var NewValue = args.Value;
        if (objFirstValue == '') {
            Index = 1;
            val.errormessage = errorMessage[1];
            objFirstValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return false;
        }
        else if (objFirstValue == '' && objLastValue == '') {
            Index = 1;
            val.errormessage = errorMessage[1];
            objFirstValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return false;
        }
        else if (SpecialCharacterValidation(objFirstValue) == false) {
            Index = 0;
            val.errormessage = errorMessage[0];
            objFirstValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return false;
        }
        else if (SpecialCharacterValidation(objLastValue) == false) {
            Index = 0;
            val.errormessage = errorMessage[0];
            objFirstValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return false;
        }
        else if (SpecialCharacterValidation(objMiddleValue) == false) {
            Index = 0;
            val.errormessage = errorMessage[0];
            objMiddleValue.className = 'ValidtionStyle';
            args.IsValid = false;
            return false;
        }

    }
    function ClientValidationDate(val, args) {
        var errorMessage = document.getElementById('<%=hinhErrMsg.ClientID%>').value.split('|');
        var objScreeningDate = document.getElementById('<%=txtScreeningDate.ClientID%>').value;
        var Index = -1;
        var NewValue = args.Value;
        ChangeDateFormat();
        if (objScreeningDate == '' || objScreeningDate == 'DD/MM/YYYY' || objScreeningDate == 'YYYY/MM/DD' || objScreeningDate == 'MM/DD/YYYY' || objScreeningDate == 'DD-MON-YYYY') {
            Index = 3;
            val.errormessage = errorMessage[3];
            objScreeningDate.className = 'ValidtionStyle';
            args.IsValid = false;
            return false;
        }
        if (CheckWithDate(NewValue, 1) == false) {
            Index = 4;
            val.errormessage = errorMessage[4];
            objScreeningDate.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        return false;
    }
    function CheckWithDate(pNewValue, val) {
        pNewValue = document.getElementById('<%=hinhScreeningDate.ClientID%>').value;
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

        var cdate = mm + "-" + dd + "-" + yy;
        var sdate = mm1 + "-" + dd1 + "-" + yy1;

        enrdate = new Date(cdate);
        snrdate = new Date(sdate);
        if (snrdate > enrdate) {
            return false;
        }
    }
    function SelectSites(txtsites, hinhsites, strSitetype, strCRFObjectId, strSitesSeq) {
        var strTxtSites = document.getElementById(txtsites).value;
        var strSiteIDs = document.getElementById(hinhsites).value;
        var strCRFObjectID = document.getElementById(strCRFObjectId).value;
        var fieldtest = '../Sites/SitesPopup.aspx?SelectionMode=S&FromPage=CreateSubject&ctlId=' + hinhsites + '&ctlTxt=' + txtsites + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites + '&SiteType=' + strSitetype + '&CRFObjectID=' + strCRFObjectID + '&SitesSeq=' + strSitesSeq;
        ShowPopup(700, 400, fieldtest)
        return false;
    }
    function OnChangeSites(SelectedSite, strcboSiteClientID, hinhSitesSeq, hinhGenSeqForSites, hinhAppendSiteID, hinhSubjectLength, hinhDelimiter, hinhCRFObjectID, txtScreeningID) {
        GetSubjectCount(strcboSiteClientID, hinhSitesSeq, hinhGenSeqForSites, hinhAppendSiteID, hinhSubjectLength, hinhDelimiter, hinhCRFObjectID, txtScreeningID);
        return true;
    }
    function GetSubjectCount(strcboSiteClientID, hinhSitesSeq, hinhGenSeqForSites, hinhAppendSiteID, hinhSubjectLength, hinhDelimiter, hinhCRFObjectID, txtScreeningID) {
        var strSubjectId = "";
        var strSiteIds = document.getElementById(hinhSitesSeq).value;
        var arrSiteDet = strSiteIds.split("~");
        var intSubjectLenght = document.getElementById(hinhSubjectLength).value;
        var strTempCrfObjectId = "";
        var hdnCRFObjectID = document.getElementById(hinhCRFObjectID).value;
        var objcboStatus1 = document.getElementById(strcboSiteClientID).value;
        var objcboStatus = objcboStatus1.split("^");
        var strSiteID;
        if (objcboStatus[2] == "P") {
            strSubjectId = document.getElementById("<%=hinhScreeningIDOld.ClientID%>").value;
        }
        else if (objcboStatus[2] == "E") {
            if (document.getElementById(hinhGenSeqForSites).value.toUpperCase() == "YES") {
                for (var intIndex = 0; intIndex < arrSiteDet.length; intIndex++) {
                    var arrSitId = arrSiteDet[intIndex].split(":");
                    if (objcboStatus[0] == arrSitId[1]) {
                        if (intSubjectLenght != "0") {
                            for (var intIndex1 = 0; intIndex1 < parseInt(intSubjectLenght) - parseInt(arrSitId[2].length); ++intIndex1) {
                                strTempCrfObjectId = strTempCrfObjectId + "0";
                            }
                        }
                        strSubjectId = objcboStatus[0] + document.getElementById(hinhDelimiter).value + strTempCrfObjectId + arrSitId[2];
                    }

                }
            }
            else if (document.getElementById(hinhAppendSiteID).value.toUpperCase() == "YES") {
                if (intSubjectLenght != "0") {
                    for (var intIndex1 = 0; intIndex1 < parseInt(intSubjectLenght) - parseInt(hdnCRFObjectID.length); ++intIndex1) {
                        strTempCrfObjectId = strTempCrfObjectId + "0";
                    }
                }
                strSubjectId = objcboStatus[0] + document.getElementById(hinhDelimiter).value + strTempCrfObjectId + hdnCRFObjectID;
            }

            if (document.getElementById(hinhAppendSiteID).value.toUpperCase() == "YES" || document.getElementById(hinhGenSeqForSites).value.toUpperCase() == "YES") {
                if (strSubjectId == "") {
                    if (intSubjectLenght != "0") {
                        for (var intIndex1 = 0; intIndex1 < parseInt(intSubjectLenght) - 1; ++intIndex1) {
                            strTempCrfObjectId = strTempCrfObjectId + "0";
                        }
                    }
                    strSubjectId = objcboStatus[0] + document.getElementById(hinhDelimiter).value + strTempCrfObjectId + "1";
                }
            }
            else {
                strSubjectId = document.getElementById("<%=hinhScreeningID.ClientID%>").value;
            }
        }
        document.getElementById("<%=txtScreeningID.ClientID%>").value = strSubjectId;
        document.getElementById("<%=hinhScreeningID.ClientID%>").value = strSubjectId;
        return true;
    }

    function GetSubjectCount1(siteidentifier, siteid, sitetype) {
        var strSubjectId = "";
        var strSiteIds = document.getElementById("<%=hinhSitesSeqCount.ClientID%>").value;
        var arrSiteDet = strSiteIds.split("~");
        if (sitetype == "P") {
            strSubjectId = document.getElementById("<%=hinhScreeningIDOld.ClientID%>").value;
        }
        else if (sitetype == "E") {
            var intSubjectLenght = document.getElementById("<%=hinhFixedSubjectIdLength.ClientID%>").value;
            var strTempCrfObjectId = "";
            var hdnCRFObjectID = document.getElementById("<%=hinhCRFObjectID.ClientID%>").value;
            //var objSiteIDs = document.getElementById("<%=txtSiteID.ClientID%>").value;
            var objSiteIDs = siteidentifier;
            var strSiteID;
            if (document.getElementById("<%=hinhGenerateUniqueSeqForSite.ClientID%>").value.toUpperCase() == "YES") {
                for (var intIndex = 0; intIndex < arrSiteDet.length; intIndex++) {
                    var arrSitId = arrSiteDet[intIndex].split(":");
                    if (objSiteIDs == arrSitId[1]) {
                        if (intSubjectLenght != "0") {
                            for (var intIndex1 = 0; intIndex1 < parseInt(intSubjectLenght) - parseInt(arrSitId[2].length); ++intIndex1) {
                                strTempCrfObjectId = strTempCrfObjectId + "0";
                            }
                        }
                        strSubjectId = objSiteIDs + document.getElementById("<%=hinhAppendTextDelimiter.ClientID%>").value + strTempCrfObjectId + arrSitId[2];
                    }

                }
            }
            else if (document.getElementById("<%=hinhAppendSiteId.ClientID%>").value.toUpperCase() == "YES") {
                if (intSubjectLenght != "0") {
                    for (var intIndex1 = 0; intIndex1 < parseInt(intSubjectLenght) - parseInt(hdnCRFObjectID.length); ++intIndex1) {
                        strTempCrfObjectId = strTempCrfObjectId + "0";
                    }
                }
                strSubjectId = objSiteIDs + document.getElementById("<%=hinhAppendTextDelimiter.ClientID%>").value + strTempCrfObjectId + hdnCRFObjectID;
            }

            if (document.getElementById("<%=hinhAppendSiteId.ClientID%>").value.toUpperCase() == "YES" || document.getElementById("<%=hinhGenerateUniqueSeqForSite.ClientID%>").value.toUpperCase() == "YES") {
                if (strSubjectId == "") {
                    if (intSubjectLenght != "0") {
                        for (var intIndex1 = 0; intIndex1 < parseInt(intSubjectLenght) - 1; ++intIndex1) {
                            strTempCrfObjectId = strTempCrfObjectId + "0";
                        }
                    }
                    strSubjectId = objSiteIDs + document.getElementById("<%=hinhAppendTextDelimiter.ClientID%>").value + strTempCrfObjectId + "1";
                }
            }
            else {
                strSubjectId = document.getElementById("<%=hinhScreeningID.ClientID%>").value;
            }
        }
        document.getElementById("<%=hinhSiteType.ClientID%>").value = sitetype;
        document.getElementById("<%=txtScreeningID.ClientID%>").value = strSubjectId;
        document.getElementById("<%=hinhScreeningID.ClientID%>").value = strSubjectId;
        return true;
    }
    function ChangeDateFormat() {
        var strdateformat = document.getElementById("<%=hinhScreeningDateFormat.ClientID%>").value;
        var txtdate = document.getElementById("<%=txtScreeningDate.ClientID%>").value;
        var arrstrValues = txtdate.split("/");
        var strMonth;
        switch (arrstrValues[1]) {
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

        if (strdateformat == "DD/MM/YYYY") {
            strDate = arrstrValues[0];
            strYear = arrstrValues[2];
            strVal = strDate + "-" + strMonth + "-" + strYear;
        }
        else if (strdateformat == "YYYY/MM/DD") {
            strDate = arrstrValues[2];
            strYear = arrstrValues[0];
            strVal = strDate + "-" + strMonth + "-" + strYear;
        }
        else if (strdateformat == "MM/DD/YYYY") {
            strDate = arrstrValues[1];
            strYear = arrstrValues[2];
            arrstrValues[1] = arrstrValues[0];
            strVal = strDate + "-" + strMonth + "-" + strYear;
        }
        else if (strdateformat = "DD-MON-YYYY") {
            strVal = txtdate;
        }
        document.getElementById('<%=hinhScreeningDate.ClientID%>').value = strVal;
        return false;
    }
    function ClientValidationLoginID(val, args) {
        var objLoginID = document.getElementById('<%=txtLoginID.ClientID%>');
        var errorMessage = "";
        var Index = -1;
        var LoginID = objLoginID.value;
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
            objLoginID.className = 'textBox';
            args.IsValid = true;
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
        var Password = objPassword.value;
        if (Password.length == 0) {
            errorMessage = "<%=strEproPwdMand%>";
            Index = 0;
        }     
        else if (Password.length < 6) {
            errorMessage = "<%=strEproPwdMinSix%>";
            Index = 3;
        }
        if (Index == -1) {

            objPassword.className = 'textBox';
            args.IsValid = true;
        }
        else {
            val.errormessage = errorMessage;
            objPassword.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }

</script>


<body onload="javascript:CloseSubjectWindow();">
    <form id="hfrmEproUser" runat="server">
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td valign="middle" align="left" style="width: 100%" colspan="4">
                <table style="width: 97%;" align="left" cellpadding="0" cellspacing="0" border="0">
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
                                    <td style="width: 60%" valign="bottom">
                                        &nbsp;&nbsp;<asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="left" style="width: 39%">
                            <asp:Label ID="lblMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width="97%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <asp:ValidationSummary ID="vsumGroups" runat="server" CssClass="mandatory" />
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
        <tr>
            <td>
                <table style="width: 100%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                    <tr>
                        <td class="box_header">
                            <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 85%">
                                        <asp:Label ID="lblLegend" SkinID="DashboardText" runat="server"></asp:Label>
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
                            <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                cellpadding="0" border="0">
                                <tr class="dashboard_content">
                                    <td valign="top">
                                        <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                            <tr>
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td width="1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td width="12%" align="left">
                                                                <asp:Label ID="lblScreeningID" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td width="1%" align="left">
                                                                :
                                                            </td>
                                                            <td width="23%">
                                                                <asp:TextBox ID="txtScreeningID" runat="server" Width="100px"
                                                                    MaxLength="50"></asp:TextBox>
                                                            </td>
                                                            <td width="3%" valign="middle" align="left">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td width="20%" align="left">
                                                                <asp:Label ID="lblInitials" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td width="1%" align="left">
                                                                :
                                                            </td>
                                                            <td width="58%">
                                                                                <asp:TextBox ID="txtFirstInitial" runat="server" Columns="1" MaxLength="1" Width="29px"></asp:TextBox>
                                                                                <asp:TextBox ID="txtMiddleInitial" runat="server" Columns="1" MaxLength="1" Width="29px"></asp:TextBox>
                                                                                <asp:TextBox ID="txtLastInitial" runat="server" Columns="1" MaxLength="1" Width="29px"></asp:TextBox>
                                                                                <asp:HiddenField ID="hinhErrMsg" runat="server" />
                                                                                <asp:CustomValidator ID="vcstNewValue" runat="server" ClientValidationFunction="ClientValidationNewValue"
                                                                                    ControlToValidate="txtFirstInitial" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                <asp:CustomValidator ID="vcstLastValue" runat="server" ClientValidationFunction="ClientValidationLastValue"
                                                                                    ControlToValidate="txtLastInitial" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td>
                                                            <td width="20%" valign="bottom" align="left">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td width="20%" align="left">
                                                                <asp:Label ID="lblSiteID" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td width="1%" align="left">
                                                                :
                                                            </td>
                                                            <td width="58%">
                                                                <asp:DropDownList ID="ddlSiteList" runat="server" Width="100px">
                                                                </asp:DropDownList>
                                                                <asp:TextBox ID="txtSiteID" runat="server" Width="100px" MaxLength="50"></asp:TextBox>
                                                                                <asp:CustomValidator ID="vcstSiteID" runat="server" ClientValidationFunction="ClientValidationSite"
                                                                                    ControlToValidate="ddlSiteList" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                <asp:CustomValidator ID="vcstTxtSiteID" runat="server" ClientValidationFunction="ClientValidationSiteText"
                                                                                    ControlToValidate="txtSiteID" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                <asp:Button ID="cmdSites" runat="server" />
                                                            </td>
                                                            <td width="20%" valign="bottom" align="left">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td width="20%" align="left">
                                                                <asp:Label ID="lblScreeningDate" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td width="1%" align="left">
                                                                :
                                                            </td>
                                                            <td width="58%">
                                                                <asp:TextBox ID="txtScreeningDate" runat="server" Width="100px"
                                                                    MaxLength="50"></asp:TextBox>
                                                                <%if (txtScreeningDate.Text == "DD/MM/YYYY")
                                                                  {%>
                                                                <img src='../Images/cal.png' height="18px" align='top' alt='' onmouseover="fnInitCalendar(this, '<%=txtScreeningDate.ClientID%>', 'instance=single,close=true', '1')" />
                                                                <%}
                                                                  else if (txtScreeningDate.Text == "YYYY/MM/DD")
                                                                  {%>
                                                                <img src='../Images/cal.png' height="18px" align='top' alt='' onmouseover="fnInitCalendar(this, '<%=txtScreeningDate.ClientID%>', 'instance=single,close=true', '2')" />
                                                                <%}
                                                                  else if (txtScreeningDate.Text == "MM/DD/YYYY")
                                                                  {%>
                                                                <img src='../Images/cal.png' height="18px" align='top' alt='' onmouseover="fnInitCalendar(this, '<%=txtScreeningDate.ClientID%>', 'instance=single,close=true', '3')" />
                                                                <%}
                                                                  else if (txtScreeningDate.Text == "DD-MON-YYYY")
                                                                  {%>
                                                                <img src='../Images/cal.png' height="18px" align='top' alt='' onmouseover="fnInitCalendar(this, '<%=txtScreeningDate.ClientID%>', 'instance=single,close=true', '4')" />
                                                                <%} %>
                                                                <asp:CustomValidator ID="vcstdate" runat="server" ClientValidationFunction="ClientValidationDate"
                                                                    ControlToValidate="txtScreeningDate" CssClass="mandatory" ValidateEmptyText="True"
                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td>
                                                            <td width="20%" valign="bottom" align="left">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width: 20%">
                                                                <asp:Label ID="lblLoginID" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 1%" align="left">
                                                                :
                                                            </td>
                                                            <td style="width: 58%">
                                                                <asp:TextBox ID="txtLoginID" runat="server" Width="208px" MaxLength="15"></asp:TextBox>
                                                                <asp:CustomValidator ID="vcstLoginID" runat="server" ClientValidationFunction="ClientValidationLoginID"
                                                                    ControlToValidate="txtLoginID" CssClass="mandatory" ValidateEmptyText="True"
                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>

                                                            </td>
                                                            <td style="width: 20%" valign="bottom" align="left">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width: 20%">
                                                                <asp:Label ID="lblPassword" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 1%" align="left">
                                                                :
                                                            </td>
                                                            <td style="width: 58%">
                                                                <asp:TextBox ID="txtPassword" runat="server" Width="208px" MaxLength="50" TextMode="Password"></asp:TextBox>
                                                                <asp:CustomValidator ID="vcstPassword" runat="server" ClientValidationFunction="ClientValidationPassword"
                                                                    ControlToValidate="txtPassword" CssClass="mandatory" ValidateEmptyText="True"
                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td>
                                                            <td style="width: 20%" valign="bottom" align="left">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="5px">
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
                        <td class="box_footer">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 5px;">
        <td></td>
        </tr>
        <tr>
            <td align="left">
                <table width="20%" cellpadding="2" cellspacing="0" border="0">
                    <tr>
                        <td align="left">
                            <asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
                            </td>
                        <td>
                            <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" 
                                OnClick="cmdCancel_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
    <asp:HiddenField ID="hinhSiteType" runat="server" />
    <asp:HiddenField ID="hinhSiteIDs" runat="server" />
    <asp:HiddenField ID="hinhSelectedVal" runat="server" />
    <asp:HiddenField ID="hinhScreeningID" runat="server" />
    <asp:HiddenField ID="hinhSitesSeqCount" runat="server" />
    <asp:HiddenField ID="hinhGenerateUniqueSeqForSite" runat="server" />
    <asp:HiddenField ID="hinhAppendSiteId" runat="server" />
    <asp:HiddenField ID="hinhFixedSubjectIdLength" runat="server" />
    <asp:HiddenField ID="hinhAppendTextDelimiter" runat="server" />
    <asp:HiddenField ID="hinhScreeningDateFormat" runat="server" />
    <asp:HiddenField ID="hinhScreeningDate" runat="server" />
    <asp:HiddenField ID="hinhDate" runat="server" />
    <asp:HiddenField ID="hinhScreeningIDOld" runat="server" />
    <asp:HiddenField ID="hinhSuccess" runat="server" />
    <div id="overlay" class="overlay"></div> 
    <div id="popup" class="popup"> 
        <table cellpadding="0" cellspacing="0" class="popuptable">
            <tr>
                <td style="height:25px" align="right"><a href="#"><img src="../images/close.png" border="0" onclick="ClosePopup()"/></a>&nbsp;</td>
            </tr>
            <tr>
                <td><iframe id="ifrmPopup" frameborder="0" scrolling="auto"></iframe></td>
            </tr>
        </table>
    </div>
    <div id="tooltipper" style="display:none" class="tooltip"></div>
    </form>
</body>
</html>

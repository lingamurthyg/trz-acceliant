<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="CreateSubject.aspx.cs" Inherits="Acceliant.Subjects.CreateSubject" %>
<asp:Content ID="CreateSubjectContent" ContentPlaceHolderID="cphSubjects" runat="server">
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
    var month_name = new Array("Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec");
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
    function ClientValidationScreeningID(val,args) {
        var errorMessage = document.getElementById('<%=hinhScreeningIDErrMsg.ClientID%>').value;
        var objScreeningID = document.getElementById('<%=txtScreeningID.ClientID%>').value;
        if (objScreeningID == '') {         
            val.errormessage = errorMessage;
            objScreeningID.className = 'ValidtionStyle';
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
        var objScreeningDate1 = document.getElementById('<%=txtScreeningDate.ClientID%>');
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

        var cdate = mm + "/" + dd + "/" + yy;
        var sdate = mm1 + "/" + dd1 + "/" + yy1;
       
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
        var allowUserToChangeSubjectId = document.getElementById('<%=hinhAllowUserToChangeSubjectId.ClientID%>').value;
        var strSubjectId = "";
        var strSiteIds = document.getElementById(hinhSitesSeq).value;
        var arrSiteDet = strSiteIds.split("~");
        var intSubjectLenght = document.getElementById(hinhSubjectLength).value;
        var strTempCrfObjectId = "";
        var hdnCRFObjectID = document.getElementById(hinhCRFObjectID).value;
		var hdnSubInfix  = "-17-0772-";
        var objcboStatus1 = document.getElementById(strcboSiteClientID).value;
        var objcboStatus = objcboStatus1.split("^");
        var strSiteID;
        var strInfixText = document.getElementById("<%=hinhsInfixText.ClientID%>").value;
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
                        if (document.getElementById(hinhDelimiter).value != "") {
                        strSubjectId = objcboStatus[0] + document.getElementById(hinhDelimiter).value + strTempCrfObjectId + arrSitId[2];
                    }
                        else if (strInfixText != "") {
                            strSubjectId = objcboStatus[0] + strInfixText + strTempCrfObjectId + arrSitId[2];
                        }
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
        if (allowUserToChangeSubjectId == "NO") {
            document.getElementById("<%=txtScreeningID.ClientID%>").value = strSubjectId;
            document.getElementById("<%=hinhScreeningID.ClientID%>").value = strSubjectId;
        }
        return true;
    }

    function GetSubjectCount1(siteidentifier, siteid, sitetype) {
        var allowUserToChangeSubjectId = document.getElementById('<%=hinhAllowUserToChangeSubjectId.ClientID%>').value;
        var strSubjectId = "";
        var strSiteIds = document.getElementById("<%=hinhSitesSeqCount.ClientID%>").value;
        var arrSiteDet = strSiteIds.split("~");
        var strInfixText = document.getElementById("<%=hinhsInfixText.ClientID%>").value;
        var strAppendTextDelimiter = document.getElementById("<%=hinhAppendTextDelimiter.ClientID%>").value;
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
                        if (strAppendTextDelimiter != "") {
                            strSubjectId = objSiteIDs + document.getElementById("<%=hinhAppendTextDelimiter.ClientID%>").value + strTempCrfObjectId + arrSitId[2];

                        }
                        else if (strInfixText != "") {
                            strSubjectId = objSiteIDs + strInfixText + strTempCrfObjectId + arrSitId[2];
                        }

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
        if (allowUserToChangeSubjectId == "NO") {
            document.getElementById("<%=txtScreeningID.ClientID%>").value = strSubjectId;
            document.getElementById("<%=hinhScreeningID.ClientID%>").value = strSubjectId;
        }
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
        }
        else if (strdateformat = "DD-MON-YYYY") {
            strVal = txtdate;            
        }        
        document.getElementById('<%=hinhScreeningDate.ClientID%>').value = strVal;        
        return false;
    }  
</script>
   
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="1" border="0">
                    <tr>
                        <td valign="bottom">
                            <table cellpadding="0" cellspacing="0" border="0" style="width: 100%;">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        &nbsp;<asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                    </td>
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
        <asp:Panel ID="pnlSubject" runat="server">
            <tr>
                <td>
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td>
                                <table style="width: 60%" align="left" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td style="width: 25%" align="left">
                                            <table style="width: 65%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td class="box_header">
                                                        <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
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
                                                    <td class="tdnowrap">
                                                        <table class="userdetails_content" style="width: 100%; height: 150px" cellspacing="0"
                                                            cellpadding="0" border="0">
                                                            <tr class="dashboard_content">
                                                                <td>
                                                                    <table style="width: 96%" cellpadding="5" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td style="width: 1%;">
                                                                            </td>
                                                                            <td style="width: 1%">
                                                                                <span class="mandatory">*</span>
                                                                            </td>
                                                                            <td class="tdnowrap" style="width: 35%">
                                                                                <asp:Label ID="lblScreeningID" runat="server" SkinID="FieldText"></asp:Label>
                                                                            </td>
                                                                            <td style="width: 63%">
                                                                                <asp:TextBox ID="txtScreeningID" runat="server" Width="100px"></asp:TextBox>
                                                                                 <asp:CustomValidator ID="vcstScreeningID" runat="server" ClientValidationFunction="ClientValidationScreeningID"
                                                                                    ControlToValidate="txtScreeningID" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                <asp:HiddenField ID="hinhScreeningIDErrMsg" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 1%;">
                                                                            </td>
                                                                            <td style="width: 1%">
                                                                               <%if (hinhSubjectInitialCapture.Value == "YES")
                                                                                  {%>
                                                                                <span class="mandatory">*</span>
                                                                                 <%} %>
                                                                            </td>
                                                                            <td class="tdnowrap" style="width: 35%">
                                                                                <asp:Label ID="lblInitials" runat="server" SkinID="FieldText"></asp:Label>
                                                                            </td>
                                                                            <td style="width: 63%">
                                                                                <asp:TextBox ID="txtFirstInitial" runat="server" Columns="1" MaxLength="1" Width="29px" style="text-transform: uppercase !important;"></asp:TextBox>
                                                                                <asp:TextBox ID="txtMiddleInitial" runat="server" Columns="1" MaxLength="1" Width="29px" style="text-transform: uppercase !important;"></asp:TextBox>
                                                                                <asp:TextBox ID="txtLastInitial" runat="server" Columns="1" MaxLength="1" Width="29px" style="text-transform: uppercase !important;"></asp:TextBox>
                                                                                <asp:HiddenField ID="hinhErrMsg" runat="server" />
                                                                                <%if (hinhSubjectInitialCapture.Value == "YES")
                                                                                  {%>
                                                                                <asp:CustomValidator ID="vcstNewValue" runat="server" ClientValidationFunction="ClientValidationNewValue"
                                                                                    ControlToValidate="txtFirstInitial" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                <asp:CustomValidator ID="vcstLastValue" runat="server" ClientValidationFunction="ClientValidationLastValue"
                                                                                    ControlToValidate="txtLastInitial" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                <%} %>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 1%;">
                                                                            </td>
                                                                            <td style="width: 1%">
                                                                                <span class="mandatory">*</span>
                                                                            </td>
                                                                            <td class="tdnowrap" style="width: 35%">
                                                                                <asp:Label ID="lblSiteID" runat="server" SkinID="FieldText"></asp:Label>
                                                                            </td>
                                                                            <td style="width: 63%">
                                                                                <asp:DropDownList ID="ddlSiteList" runat="server" Width="100px" CssClass="dropDownStyle">
                                                                                </asp:DropDownList>
                                                                                <asp:TextBox ID="txtSiteID" runat="server" Width="100px" MaxLength="50"></asp:TextBox>
                                                                                <asp:CustomValidator ID="vcstSiteID" runat="server" ClientValidationFunction="ClientValidationSite"
                                                                                    ControlToValidate="ddlSiteList" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                <asp:CustomValidator ID="vcstTxtSiteID" runat="server" ClientValidationFunction="ClientValidationSiteText"
                                                                                    ControlToValidate="txtSiteID" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                <asp:Button ID="cmdSites" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 1%;">
                                                                            </td>
                                                                            <td style="width: 1%">
                                                                                <span class="mandatory">*</span>
                                                                            </td>
                                                                            <td class="tdnowrap" style="width: 35%">
                                                                                <asp:Label ID="lblScreeningDate" runat="server" SkinID="FieldText"></asp:Label>
                                                                            </td>
                                                                            <td style="width: 63%">
                                                                                <asp:TextBox ID="txtScreeningDate" ReadOnly="true"  runat="server" Width="100px" MaxLength="50"></asp:TextBox>&nbsp;&nbsp;
                                                                                <%if (txtScreeningDate.Text == "DD/MM/YYYY")
                                                                                  {%>
                                                                                <img src='../Images/cal.png' alt="" height="18px" align="top" onmouseover="fnInitCalendar(this, '<%=txtScreeningDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '1')" />
                                                                                <%}
                                                                                  else if (txtScreeningDate.Text == "YYYY/MM/DD")
                                                                                  {%>
                                                                                <img src='../Images/cal.png' alt="" height="18px" align="top" onmouseover="fnInitCalendar(this, '<%=txtScreeningDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '2')" />
                                                                                <%}
                                                                                  else if (txtScreeningDate.Text == "MM/DD/YYYY")
                                                                                  {%>
                                                                                <img src='../Images/cal.png' alt="" height="18px" align="top" onmouseover="fnInitCalendar(this, '<%=txtScreeningDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '3')" />
                                                                                <%}
                                                                                  else if (txtScreeningDate.Text == "DD-MON-YYYY")
                                                                                  {%>
                                                                                <img src='../Images/cal.png' alt="" height="18px" align="top" onmouseover="fnInitCalendar(this, '<%=txtScreeningDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '4')" />
                                                                                <%} %>
                                                                                <asp:CustomValidator ID="vcstdate" runat="server" ClientValidationFunction="ClientValidationDate"
                                                                                    ControlToValidate="txtScreeningDate" CssClass="mandatory" ValidateEmptyText="True"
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
                <td style="height: 10px">
                </td>
            </tr>
            <tr>
                <td>
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td>
                                <asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
                                <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </asp:Panel>
        <tr>
            <td style="height: 50px">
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
    <asp:HiddenField ID="hinhAllowUserToChangeSubjectId" runat="server" />
    <asp:HiddenField ID="hinhSubjectInitialCapture" runat="server" />
    <asp:HiddenField ID="hinhsInfixText" runat="server" />
<script>
    window.onload = function () {
        document.getElementById('<%=txtScreeningID.ClientID%>').value = "";
     document.getElementById("<%=hinhScreeningID.ClientID%>").value = "";
 }
</script>
</asp:Content>

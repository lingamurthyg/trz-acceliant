<%@ Page Title="" Language="C#" MasterPageFile="Export.master" AutoEventWireup="true" CodeBehind="CreateModifiyExport.aspx.cs" Inherits="Acceliant.Export.CreateModifiyExport" %>

<asp:Content ID="ContentCreateModifiyExport" ContentPlaceHolderID="cphExport" runat="server">
    <link rel='stylesheet' href='../css/calendar.css' title='calendar'>
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"> </script>
    <script language="javascript" type="text/javascript">
        var selectedSectionIDs = "";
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

        function HeaderClick() {
            selectedSectionIDs = "";
            var Counter = 0;
            var RowCount = "<%=strSectionCount%>";
            var chkHeaderClientID = "<%=chkHeader.ClientID%>";
            var dtlSectionClientID = "<%=dtlSection.ClientID%>";
            var chkHeader = document.getElementById(chkHeaderClientID);
            var dtlSection = document.getElementById(dtlSectionClientID);
            var chkSelectID = dtlSectionClientID + "_chkSelect_";

            var hinhSection = dtlSectionClientID + "_hinhSectionID_";
            var hinhSelectedSectionIDs = "<%=hinhSelectedSectionIDs.ClientID%>";

        for (i = 0; i < parseInt(RowCount) ; i++) {
            var chkSelect = eval(document.getElementById(chkSelectID + i));
            var hinhSectionID = eval(document.getElementById(hinhSection + i));
            if (chkHeader.checked == true) {
                chkSelect.checked = chkHeader.checked;
                selectedSectionIDs = selectedSectionIDs + hinhSectionID.value + ",";
                document.getElementById(hinhSelectedSectionIDs).value = selectedSectionIDs;
            }
            else {
                chkSelect.checked = chkHeader.checked;
                document.getElementById(hinhSelectedSectionIDs).value = "";
            }

        }

        var RowVisitCount = "<%=strVisitCount%>";
        var chkHeaderVisitClientID = "<%=chkHeadrVisits.ClientID%>";
            var dtlVisitClientID = "<%=dtlVisits.ClientID%>";
            var chkVisitHeader = document.getElementById(chkHeaderVisitClientID);
            var dtlVisit = document.getElementById(dtlVisitClientID);
            var chkVisitSelectID = dtlVisitClientID + "_chkVisitSelect_";

            if (chkHeader.checked) {
                for (i = 0; i < parseInt(RowVisitCount) ; i++) {
                    var chkvisitSelect = eval(document.getElementById(chkVisitSelectID + i));
                    chkvisitSelect.checked = false;
                    chkvisitSelect.disabled = "disabled";
                }
                chkVisitHeader.checked = false;
                chkVisitHeader.disabled = "disabled";
            }
            else {
                for (i = 0; i < parseInt(RowVisitCount) ; i++) {
                    var chkvisitSelect = eval(document.getElementById(chkVisitSelectID + i));
                    chkvisitSelect.disabled = "";
                }
                chkVisitHeader.disabled = "";
                selectedSectionIDs = "";
            }
        }

        function ChildClick() {
            selectedSectionIDs = "";
            var Counter = 0;
            var RowCount = "<%=strSectionCount%>";
        var chkHeaderClientID = "<%=chkHeader.ClientID%>";
        var dtlSectionClientID = "<%=dtlSection.ClientID%>";
        var chkHeader = document.getElementById(chkHeaderClientID);
        var dtlSection = document.getElementById(dtlSectionClientID);
        var chkSelectID = dtlSectionClientID + "_chkSelect_";
        var hinhSection = dtlSectionClientID + "_hinhSectionID_";
        var hinhSelectedSectionIDs = "<%=hinhSelectedSectionIDs.ClientID%>";


        for (i = 0; i < parseInt(RowCount) ; i++) {
            var chkSelect = eval(document.getElementById(chkSelectID + i));
            var hinhSectionID = eval(document.getElementById(hinhSection + i));
            if (chkSelect.checked == true) {
                selectedSectionIDs = selectedSectionIDs + hinhSectionID.value + ",";
                document.getElementById(hinhSelectedSectionIDs).value = selectedSectionIDs;
                Counter++;
            }
            document.getElementById(hinhSelectedSectionIDs).value = selectedSectionIDs;
        }

        var RowVisitCount = "<%=strVisitCount%>";
        var chkHeaderVisitClientID = "<%=chkHeadrVisits.ClientID%>";
        var dtlVisitClientID = "<%=dtlVisits.ClientID%>";
        var chkVisitHeader = document.getElementById(chkHeaderVisitClientID);
        var dtlVisit = document.getElementById(dtlVisitClientID);
        var chkVisitSelectID = dtlVisitClientID + "_chkVisitSelect_";

        if (Counter == 0) {
            SelectedSectionIDs = "";
            for (i = 0; i < parseInt(RowVisitCount) ; i++) {
                var chkvisitSelect = eval(document.getElementById(chkVisitSelectID + i));
                chkvisitSelect.disabled = "";
            }
            chkVisitHeader.disabled = "";
        }
        else if (Counter < parseInt(RowCount)) {
            chkHeader.checked = false;
            for (i = 0; i < parseInt(RowVisitCount) ; i++) {
                var chkvisitSelect = eval(document.getElementById(chkVisitSelectID + i));
                chkvisitSelect.checked = false;
                chkvisitSelect.disabled = "disabled";
            }
            chkVisitHeader.checked = false;
            chkVisitHeader.disabled = "disabled";
        }
        else if (Counter == parseInt(RowCount)) {
            chkHeader.checked = true;
            for (i = 0; i < parseInt(RowVisitCount) ; i++) {
                var chkvisitSelect = eval(document.getElementById(chkVisitSelectID + i));
                chkvisitSelect.checked = false;
                chkvisitSelect.disabled = "disabled";
            }
            chkVisitHeader.checked = false;
            chkVisitHeader.disabled = "disabled";
        }
    }


    function HeaderVisitClick() {
        selectedSectionIDs = "";
        var Counter = 0;
        var RowCount = "<%=strVisitCount%>";
        var chkHeaderVisitClientID = "<%=chkHeadrVisits.ClientID%>";
        var dtlVisitClientID = "<%=dtlVisits.ClientID%>";
        var chkVisitHeader = document.getElementById(chkHeaderVisitClientID);
        var dtlVisit = document.getElementById(dtlVisitClientID);
        var chkVisitSelectID = dtlVisitClientID + "_chkVisitSelect_";

        for (i = 0; i < parseInt(RowCount) ; i++) {
            var chkHeadrVisits = eval(document.getElementById(chkVisitSelectID + i));
            chkHeadrVisits.checked = chkVisitHeader.checked;
        }

        var RowCount = "<%=strSectionCount%>";
        var dtlSectionClientID = "<%=dtlSection.ClientID%>";
        var dtlSection = document.getElementById(dtlSectionClientID);
        var chkSelectID = dtlSectionClientID + "_chkSelect_";
        var chkHeaderClientID = "<%=chkHeader.ClientID%>";
        var chkHeader = document.getElementById(chkHeaderClientID);


        var hinhSection = dtlSectionClientID + "_hinhSectionID_";
        var hinhSelectedSectionIDs = "<%=hinhSelectedSectionIDs.ClientID%>";

        if (chkHeadrVisits.checked) {
            for (i = 0; i < parseInt(RowCount) ; i++) {
                var chkSelect = eval(document.getElementById(chkSelectID + i));
                var hinhSectionID = eval(document.getElementById(hinhSection + i));
                chkSelect.checked = true;
                chkSelect.disabled = "disabled";
                selectedSectionIDs = selectedSectionIDs + hinhSectionID.value + ",";
                document.getElementById(hinhSelectedSectionIDs).value = selectedSectionIDs;
            }
            chkHeader.checked = true;
            chkHeader.disabled = "disabled";
        }
        else {
            for (i = 0; i < parseInt(RowCount) ; i++) {
                var chkSelect = eval(document.getElementById(chkSelectID + i));
                chkSelect.checked = false;
                chkSelect.disabled = "";
            }
            chkHeader.disabled = "";
            chkHeader.checked = false;
            selectedSectionIDs = "";
        }
    }

    function ValidateCodelist() {
        strhdnsectionselect = document.getElementById('<%=hinhSelectedSectionIDs.ClientID%>').value;
        if (strhdnsectionselect.indexOf("-100") > -1) {
            var selectdrpdown = "<%=cboFileType.ClientID%>";
            var e = document.getElementById(selectdrpdown);
            var strUser = e.options[e.selectedIndex].text;
            if (strUser != "sas") {
                alert("Codelists can be able to export only in sas format.");
                return false;
            }
        }
    }

    function ChildVisitClick(objVisitSectionIds) {
        selectedSectionIDs = "";
        var Counter = 0;
        var RowVisitCount = "<%=strVisitCount%>";
          var chkHeaderVisitClientID = "<%=chkHeadrVisits.ClientID%>";
          var dtlVisitClientID = "<%=dtlVisits.ClientID%>";
          var chkVisitHeader = document.getElementById(chkHeaderVisitClientID);
          var dtlVisit = document.getElementById(dtlVisitClientID);
          var chkVisitSelectID = dtlVisitClientID + "_chkVisitSelect_";
          var visitSectionIDs = "";
          var totalVisitSection = dtlVisitClientID + "_hinhSectionIDs_";

          for (i = 0; i < parseInt(RowVisitCount) ; i++) {
              var chkSelect1 = eval(document.getElementById(chkVisitSelectID + i));
              var totalVisitSectionIDs = eval(document.getElementById(totalVisitSection + i));
              if (chkSelect1.checked) {
                  Counter++;
                  visitSectionIDs = visitSectionIDs + totalVisitSectionIDs.value + ",";
              }
          }
          visitSectionIDs = visitSectionIDs.substring(0, visitSectionIDs.length - 1);
          visitSectionIDs = visitSectionIDs.split(",");

          var RowCount = "<%=strSectionCount%>";
        var dtlSectionClientID = "<%=dtlSection.ClientID%>";
          var dtlSection = document.getElementById(dtlSectionClientID);
          var chkSelectID = dtlSectionClientID + "_chkSelect_";
          var chkHeaderClientID = "<%=chkHeader.ClientID%>";
        var chkHeader = document.getElementById(chkHeaderClientID);
        var hinhSection = dtlSectionClientID + "_hinhSectionID_";
        var hinhSelectedSectionIDs = "<%=hinhSelectedSectionIDs.ClientID%>";
        if (Counter == 0) {
            for (i = 0; i < parseInt(RowCount) ; i++) {
                var chkSelect = eval(document.getElementById(chkSelectID + i));
                chkSelect.disabled = "";
                chkSelect.checked = false;
            }
            chkHeader.disabled = "";
            selectedSectionIDs = "";
        }
        else if (Counter < parseInt(RowVisitCount)) {
            chkVisitHeader.checked = false;
            for (i = 0; i < parseInt(RowCount) ; i++) {
                var chkSelect = eval(document.getElementById(chkSelectID + i));
                var hinhSectionID = eval(document.getElementById(hinhSection + i));
                // Start Checked Section Id Based on Visit Id 
                chkSelect.checked = false;
                for (var j = 0; j < visitSectionIDs.length; j++) {
                    if (hinhSectionID.value == visitSectionIDs[j]) {
                        chkSelect.checked = true;
                        selectedSectionIDs = selectedSectionIDs + visitSectionIDs[j] + ",";
                        document.getElementById(hinhSelectedSectionIDs).value = selectedSectionIDs;
                    }
                }
                // End Checked Section Id Based on Visit Id 
                if (chkSelect.checked) {
                    chkSelect.disabled = "disabled";
                }
            }
            chkHeader.checked = false;
            chkHeader.disabled = "disabled";
        }
        else if (Counter == parseInt(RowVisitCount)) {
            chkVisitHeader.checked = true;
            for (i = 0; i < parseInt(RowCount) ; i++) {
                var hinhSectionID = eval(document.getElementById(hinhSection + i));
                var chkSelect = eval(document.getElementById(chkSelectID + i));
                // Start Checked Section Id Based on Visit Id 
                for (var j = 0; j < visitSectionIDs.length; j++) {
                    if (hinhSectionID.value == visitSectionIDs[j]) {
                        chkSelect.checked = true;
                        selectedSectionIDs = selectedSectionIDs + visitSectionIDs[j] + ",";
                        document.getElementById(hinhSelectedSectionIDs).value = selectedSectionIDs;
                    }
                }
                // End Checked Section Id Based on Visit Id 
                chkSelect.disabled = "disabled";
            }
            chkHeader.checked = true;
            chkHeader.disabled = "disabled";
        }
    }

    function CheckRecurring() {
        Parent = document.getElementById("<%=radRecurring.ClientID%>");
        if (Parent.checked == true)
            document.getElementById("<%=radDaily.ClientID%>").checked = true;

    }

    function OnDemand(val) {
        document.getElementById('<%=pnlDate.ClientID%>').style.display = 'none';
    }

    function Recurring(val) {
        document.getElementById('<%=radDaily.ClientID%>').checked = true;
        document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
        document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
        document.getElementById('<%=pnlDate.ClientID%>').style.display = 'block';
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


    function ClientValidationSchName(val, args) {
        var objDefName = document.getElementById('<%=txtScheduleName.ClientID%>');
        var DefName = args.Value;
        var errorMessage = document.getElementById('<%=hinhScheduleNameMsg.ClientID%>').value.split('|');
        var Index = -1;
        if (DefName.length == 0) {
            Index = 0;
        }
        else if (!IsAlphaNumeric(DefName))
            Index = 1;
        else if (!HasSpecialCharactersAndNumbers(DefName.charAt(0)))
            Index = 3;
        else if (DefName.length > 30)
            Index = 4;

        if (document.getElementById("<%=radRecurring.ClientID%>").checked == false)
            Index = -1;
        if (Index == -1) {
            args.IsValid = true;
            objDefName.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage[Index];
            objDefName.className = 'ValidtionStyle';
            args.IsValid = false;
        }

        return;
    }

    function ClientValidationSchedule(val, args) {
        var errorMessage = document.getElementById('<%=hinhSchErrorMsg.ClientID%>').value.split('|');
        var Index = -1;
        var weekCheck = -1;
        if (document.getElementById('<%=radRecurring.ClientID%>').checked == true) {
            if (document.getElementById('<%=txtStartDate.ClientID%>').value == '') {
                Index = 0;
            }
        }
        if (document.getElementById('<%=radWeekly.ClientID%>').checked == true) {

            if (document.getElementById('<%=chlWeek.ClientID%>' + "_0").checked == true)
                weekCheck = 1;
            if (document.getElementById('<%=chlWeek.ClientID%>' + "_1").checked == true)
                weekCheck = 1;
            if (document.getElementById('<%=chlWeek.ClientID%>' + "_2").checked == true)
                weekCheck = 1;
            if (document.getElementById('<%=chlWeek.ClientID%>' + "_3").checked == true)
                weekCheck = 1;
            if (document.getElementById('<%=chlWeek.ClientID%>' + "_4").checked == true)
                weekCheck = 1;
            if (document.getElementById('<%=chlWeek.ClientID%>' + "_5").checked == true)
                weekCheck = 1;
            if (document.getElementById('<%=chlWeek.ClientID%>' + "_6").checked == true)
                weekCheck = 1;

            if (weekCheck == -1)
                Index = 2;
        }
        if (document.getElementById('<%=radMonthly.ClientID%>').checked == true) {
            if (document.getElementById('<%=txtDay.ClientID%>').value == '') {
                Index = 3;
            }
        }
        if (document.getElementById("<%=radRecurring.ClientID%>").checked == false)
            Index = -1;
        if (Index == -1) {
            args.IsValid = true;
        }
        else {
            val.errormessage = errorMessage[Index];
            args.IsValid = false;
        }
        return;
    }


    function ClientValidationSubjectIDs(val, args) {
        var objSubjectIDs = document.getElementById('<%=txtSubjectIDs.ClientID%>');
        var errorMessage = document.getElementById('<%=hinhSubjectIDsErrMsg.ClientID%>').value.split('|');
        var Index = -1;
        var givenSubID = objSubjectIDs.value;
        var arrgivenSubID = givenSubID.split(",");
        if (givenSubID.length > 0) {

            var arr = givenSubID;

            var arr1 = arr.split(",");
            var unique = arr1.unique();

            if (arr != unique) {
                Index = 0;
            }
        }

        if (!HasSpecialCharactersWithoutCommaAndUnderscore(objSubjectIDs.value))
            Index = 1;

        if (Index == -1) {
            args.IsValid = true;
            objSubjectIDs.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage[Index];
            objSubjectIDs.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }

    function ClientValidationSiteIDs(val, args) {
        var objSiteIDs = document.getElementById('<%=txtSiteIDs.ClientID%>');
        var errorMessage = document.getElementById('<%=hinhSiteIDsErrMsg.ClientID%>').value.split('|');
        var Index = -1;
        var givenSiteID = objSiteIDs.value;
        var arrgivenSiteID = givenSiteID.split(",");
        if (givenSiteID.length > 0) {

            var arr = givenSiteID;

            var arr1 = arr.split(",");
            var unique = arr1.unique();

            if (arr != unique) {
                Index = 0;
            }
        }

        if (Index == -1) {
            args.IsValid = true;
            objSiteIDs.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage[Index];
            objSiteIDs.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }

    Array.prototype.unique = function () {
        var r = new Array();
        o: for (var i = 0, n = this.length; i < n; i++) {
            for (var x = 0, y = r.length; x < y; x++) {
                if (r[x] == this[i]) {
                    continue o;
                }
            }
            r[r.length] = this[i];
        }
        return r;
    }

    function SiteSelected() {
        if (document.getElementById("<%=radExportBySite.ClientID%>").checked == true) {
            document.getElementById("<%=txtSubjectIDs.ClientID%>").value = '';
            document.getElementById("<%=txtSubjectIDs.ClientID%>").readOnly = true;
           // document.getElementById("<%=txtSiteIDs.ClientID%>").readOnly = false;
            document.getElementById("<%=cmdSelectSite.ClientID%>").disabled = false;
        }
    }

    function SubjectSelected() {
        if (document.getElementById("<%=radExportBySubject.ClientID%>").checked == true) {
            document.getElementById("<%=txtSiteIDs.ClientID%>").value = '';
            document.getElementById("<%=hinhSiteIDs.ClientID%>").value = '';
            document.getElementById("<%=txtSiteIDs.ClientID%>").readOnly = true;
            document.getElementById("<%=txtSubjectIDs.ClientID%>").readOnly = false;
            document.getElementById("<%=cmdSelectSite.ClientID%>").disabled = true;
        }
    }

    function openSiteWindow(txtClientId, valClientId) {
        var SiteIds;
        var SiteIdentifier;
        var fieldtest;
        SiteIds = document.getElementById(valClientId).value;
        SiteIdentifier = document.getElementById(txtClientId).value;
        fieldtest = '../Sites/SitesPopup.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&SiteIDs=' + SiteIds + '&SiteIdentifiers=' + SiteIdentifier + '&SelectionMode=M';
        //var temp = open(fieldtest, '', 'width=700,height=400 ,screenX=100,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
        ShowPopup(720, 400, fieldtest);
        return false;
    }
    </script>
    <asp:Panel ID="pnlMessage" runat="server">
        <table width="100%" cellpadding="0" cellspacing="0" style="height: 30px;">
            <tr valign="middle">
                <td align="left" valign="middle">
                    <asp:Label ID="lblDeployedMsg" runat="server" Style="font-size: 21px" SkinID="Note"></asp:Label><br />
                </td>
            </tr>
        </table>
    </asp:Panel>


    <asp:Panel ID="pnlPageDetail" runat="server">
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
                            <td>
                                <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td valign="bottom">
                                            <table cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td valign="bottom">
                                                        <br />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                                    </td>
                                                    <td style="width: 80%" valign="bottom">&nbsp;&nbsp;<asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                            <td>
                                <span>
                                    <asp:ValidationSummary ID="vsumExport" runat="server" CssClass="mandatory" />
                                </span>
                            </td>
                        </tr>
                        <tr valign="top">
                            <td valign="top">
                                <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td align="left" valign="middle" align="center">
                                            <!--<div style="overflow: auto; height: 390px;">-->
                                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                <tr style="height: 20px;">
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        
                                                            <table width="99%" border="0" cellspacing="0" cellpadding="0">
                                                                <tr style="width: 30%; height: 20px;">
                                                                    <td class="box_header">
                                                                        <table cellspacing="2" cellpadding="0" border="0">
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:CheckBox ID="chkHeadrVisits" runat="server" />
                                                                                </td>
                                                                                <td>
                                                                                    <asp:Label ID="lblVisitList" runat="server" SkinID="DashboardText"></asp:Label>
                                                                                </td>
                                                                            </tr>
                                                                        </table>

                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <div style="overflow: auto; height: 100px;">
                                                                        <asp:DataList ID="dtlVisits" runat="server" HorizontalAlign="Left" RepeatDirection="Horizontal"
                                                                            RepeatColumns="4" OnItemDataBound="dtlVisits_ItemDataBound">
                                                                            <ItemTemplate>
                                                                                <asp:CheckBox ID="chkVisitSelect" runat="server" />
                                                                                <asp:Label ID="lblVisitLabel" runat="server" Text='<%# Eval("VISITNAME") %>' SkinID="FieldText"></asp:Label>
                                                                                <asp:HiddenField ID="hinhVisitName" runat="server" Value='<%# Eval("VISITNAME") %>' />
                                                                                <asp:HiddenField ID="hinhVisitID" runat="server" Value='<%# Eval("[VISITID]") %>' />
                                                                                <asp:HiddenField ID="hinhSectionIDs" runat="server" Value='<%# Eval("[SectionIDs]") %>' />
                                                                            </ItemTemplate>
                                                                        </asp:DataList>
                                                                            </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        
                                                    </td>
                                                </tr>


                                                <tr>
                                                    <td>
                                                       
                                                            <table width="99%" border="0" cellspacing="0" cellpadding="0">
                                                                <tr style="width: 30%; height: 20px;">
                                                                    <td class="box_header">
                                                                        <table cellspacing="2" cellpadding="0" border="0">
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:CheckBox ID="chkHeader" runat="server" />
                                                                                </td>
                                                                                <td>
                                                                                    <asp:Label ID="lblSectionList" runat="server" SkinID="DashboardText"></asp:Label>
                                                                                </td>
                                                                            </tr>
                                                                        </table>

                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                         <div style="overflow: auto; height: 100px;">
                                                                        <asp:DataList ID="dtlSection" runat="server" HorizontalAlign="Left" RepeatDirection="Horizontal"
                                                                            RepeatColumns="4" OnItemDataBound="dtlSection_ItemDataBound">
                                                                            <ItemTemplate>
                                                                                <asp:CheckBox ID="chkSelect" runat="server" />
                                                                                <asp:Label ID="lblSectionLabel" runat="server" Text='<%# Eval("SECTIONLABEL") %>' SkinID="FieldText"></asp:Label>
                                                                                <asp:HiddenField ID="hinhSectionName" runat="server" Value='<%# Eval("SECTIONNAME") %>' />
                                                                                <asp:HiddenField ID="hinhSectionID" runat="server" Value='<%# Eval("SECTIONID") %>' />
                                                                            </ItemTemplate>
                                                                        </asp:DataList>
                                                                              </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                       
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table width="99%" border="0" cellspacing="0" cellpadding="0">
                                                            <tr style="width: 30%; height: 20px;">
                                                                <td class="box_header">&nbsp;<asp:Label ID="lblFormat" runat="server" SkinID="DashboardText"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:RadioButton ID="radFormatLabel" GroupName="grpFormat" runat="server"
                                                                        Checked="True" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:RadioButton ID="radFormatField" GroupName="grpFormat" runat="server" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr style="height: 20px;">
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table width="99%" border="0" cellspacing="0" cellpadding="0">
                                                            <tr style="width: 30%; height: 20px;">
                                                                <td class="box_header">&nbsp;<asp:Label ID="lblCodelistFormat" runat="server" SkinID="DashboardText"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:RadioButton ID="radCodeName" GroupName="grpCodelist" runat="server" Checked="True" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:RadioButton ID="radCodeValue" GroupName="grpCodelist" runat="server" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr style="height: 20px;">
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table width="99%" border="0" cellspacing="0" cellpadding="0">
                                                            <tr style="width: 30%; height: 20px;">
                                                                <td class="box_header">&nbsp;<asp:Label ID="lblExportType" runat="server" SkinID="DashboardText"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:RadioButton ID="radExportTypeDefault" GroupName="grpExportType" runat="server"
                                                                        Checked="True" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:RadioButton ID="radExportTypeSREMRE" GroupName="grpExportType" runat="server" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr style="height: 20px;">
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table width="99%" border="0" cellspacing="0" cellpadding="0">
                                                            <tr style="width: 30%; height: 20px;">
                                                                <td colspan="2" class="box_header">&nbsp;<asp:Label ID="lblFileType" runat="server" SkinID="DashboardText"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="45%">
                                                                    <asp:Label ID="lblSelectFileType" runat="server" Style="float: left" SkinID="FieldText"></asp:Label>
                                                                    &nbsp;&nbsp; &nbsp;&nbsp;
                                                        <asp:DropDownList ID="cboFileType" Style="float: none" runat="server"></asp:DropDownList>
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="chkCompress" runat="server" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr style="height: 20px;">
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table width="99%" border="0" cellspacing="0" cellpadding="2">
                                                            <tr style="width: 30%; height: 20px;">
                                                                <td class="box_header">&nbsp;<asp:Label ID="lblExportBy" runat="server" SkinID="DashboardText"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <table width="30%" border="0" cellspacing="0" cellpadding="2">
                                                                        <tr>
                                                                            <td width="15%">
                                                                                <asp:RadioButton ID="radExportBySite" GroupName="grpExportBy" runat="server" Checked="True" />
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtSiteIDs" runat="server" Width="200px"></asp:TextBox>
                                                                                <asp:HiddenField ID="hinhSiteIDs" runat="server" />
                                                                            </td>
                                                                            <td>
                                                                                <asp:CustomValidator ID="vcstSiteIDs" runat="server" ClientValidationFunction="ClientValidationSiteIDs"
                                                                                    ControlToValidate="txtSiteIDs" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                <asp:HiddenField ID="hinhSiteIDsErrMsg" runat="server" />
                                                                            </td>
                                                                            <td>
                                                                                <asp:Button ID="cmdSelectSite" runat="server" CausesValidation="False" />
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <table width="40%" border="0" cellspacing="0" cellpadding="2">
                                                                        <tr>
                                                                            <td width="20%">
                                                                                <asp:RadioButton ID="radExportBySubject" GroupName="grpExportBy" runat="server" />
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtSubjectIDs" runat="server" Width="200px"></asp:TextBox>
                                                                            </td>
                                                                            <td>
                                                                                <asp:CustomValidator ID="vcstSubjectIDs" runat="server" ClientValidationFunction="ClientValidationSubjectIDs"
                                                                                    ControlToValidate="txtSubjectIDs" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                            </td>
                                                                            <td>
                                                                                <asp:HiddenField ID="hinhSubjectIDsErrMsg" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>&nbsp;<asp:Label ID="lblExportFilterMessage" runat="server" SkinID="Note"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr style="height: 20px;">
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table width="99%" border="0" cellspacing="0" cellpadding="0">
                                                            <tr>
                                                                <td colspan="2">
                                                                    <asp:Panel ID="pnlRnlfreqHeader" runat="server">
                                                                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                            <tr style="width: 30%; height: 20px;">
                                                                                <td class="box_header">&nbsp;<asp:Label ID="lblRenewalFrequency" runat="server" SkinID="DashboardText"></asp:Label>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="2"></td>
                                                            </tr>
                                                            <tr style="height: 23px">
                                                                <td colspan="2" align="left">
                                                                    <asp:Panel ID="pnlRnlfreq" runat="server">
                                                                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                            <tr>
                                                                                <td style="width: 5%" align="left">&nbsp;
                                                            <asp:RadioButton ID="radOnDemand" GroupName="grpRenFreq" runat="server" />
                                                                                </td>
                                                                                <td style="width: 15%" align="left">&nbsp;
                                                            <asp:RadioButton ID="radRecurring" GroupName="grpRenFreq" runat="server" />
                                                                                </td>

                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                            <tr style="height: 30px">
                                                                <td colspan="2" align="left">
                                                                    <asp:Panel ID="pnlDate" runat="server">
                                                                        <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                                            <tr>
                                                                                <td>
                                                                                    <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                                                        <tr>
                                                                                            <td style="width: 1%"></td>
                                                                                            <td style="width: 10%; height: 25px" align="left">&nbsp;&nbsp;<asp:Label ID="lblSchedlueName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                            </td>
                                                                                            <td style="width: 1%" class="PageText">:
                                                                                            </td>
                                                                                            <td align="left">
                                                                                                <asp:TextBox ID="txtScheduleName" runat="server" Width="200px"
                                                                                                    MaxLength="200"></asp:TextBox>
                                                                                                <asp:HiddenField ID="hinhScheduleNameMsg" runat="server" />
                                                                                                <asp:CustomValidator ID="vcstSchName" runat="server" ClientValidationFunction="ClientValidationSchName"
                                                                                                    ControlToValidate="txtScheduleName" CssClass="mandatory" ValidateEmptyText="True"
                                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>

                                                                                            </td>
                                                                                            <td style="width: 2%">&nbsp;
                                                                                            </td>
                                                                                            <td style="width: 2%">&nbsp;
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                                                        <tr>
                                                                                            <td style="width: 1%"></td>
                                                                                            <td style="width: 10%; height: 25px" align="left">&nbsp;&nbsp;<asp:Label ID="lblScheduleDesc" runat="server" SkinID="FieldText"></asp:Label>
                                                                                            </td>
                                                                                            <td style="width: 1%" class="PageText">:
                                                                                            </td>
                                                                                            <td align="left">
                                                                                                <asp:TextBox ID="txtScheduleDesc" runat="server" Width="200px"
                                                                                                    MaxLength="200"></asp:TextBox>
                                                                                            </td>
                                                                                            <td style="width: 2%">&nbsp;
                                                                                            </td>
                                                                                            <td style="width: 2%">&nbsp;
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                                                                        <tr>
                                                                                            <td style="width: 1%"></td>
                                                                                            <td align="left">
                                                                                                <table width="60%" cellpadding="1" cellspacing="0" border="0">
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblIfRecurringStart" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>&nbsp;
                                                                                        <img src='../Images/cal.png'
                                                                                            height="18px" onmouseover="fnInitCalendar(this, '<%=txtStartDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '6')">
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblTime" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:DropDownList
                                                                                                                ID="cboHours" runat="server">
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
                                                                                                        </td>
                                                                                                        <td>:
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:DropDownList ID="cboMinutes" runat="server">
                                                                                                                <asp:ListItem Selected="True">00</asp:ListItem>
                                                                                                                <asp:ListItem>30</asp:ListItem>
                                                                                                            </asp:DropDownList>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblTimeZone" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:RadioButton ID="radDaily" GroupName="subgrpRecurring" runat="server" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:RadioButton ID="radWeekly" GroupName="subgrpRecurring" runat="server" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:RadioButton ID="radMonthly" GroupName="subgrpRecurring" runat="server" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:CustomValidator ID="vcstSchedule" runat="server" ClientValidationFunction="ClientValidationSchedule"
                                                                                                                ControlToValidate="txtStartDate" CssClass="mandatory" ValidateEmptyText="True"
                                                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                                <asp:HiddenField ID="hinhSchErrorMsg" runat="server" />
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                            <tr style="height: 23px">
                                                                                <td style="width: 10%" align="left">
                                                                                    <asp:Panel ID="pnlWeekDays" runat="server">
                                                                                        <table style="width: 80%" border="0" align="center" cellpadding="0" cellspacing="0">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:CheckBoxList ID="chlWeek" runat="server" RepeatColumns="3" RepeatDirection="Horizontal">
                                                                                                        <asp:ListItem Value="0"></asp:ListItem>
                                                                                                        <asp:ListItem Value="1"></asp:ListItem>
                                                                                                        <asp:ListItem Value="2"></asp:ListItem>
                                                                                                        <asp:ListItem Value="3"></asp:ListItem>
                                                                                                        <asp:ListItem Value="4"></asp:ListItem>
                                                                                                        <asp:ListItem Value="5"></asp:ListItem>
                                                                                                        <asp:ListItem Value="6"></asp:ListItem>
                                                                                                    </asp:CheckBoxList>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </asp:Panel>
                                                                                    <asp:Panel ID="pnlMonth" runat="server">
                                                                                        &nbsp;<asp:Label ID="lblDay" runat="server" SkinID="FieldText"></asp:Label><asp:TextBox
                                                                                            ID="txtDay" runat="server" Width="30px"></asp:TextBox>&nbsp;<asp:Label ID="lblDayOfeveryMonth"
                                                                                                runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </asp:Panel>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr style="height: 20px;">
                                                    <td></td>
                                                </tr>
                                            </table>
                                            <!--</div>-->
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="height: 20px;" valign="top">
                            <td valign="top">
                                <table width="20%" cellpadding="2" cellspacing="0" border="0">
                                    <tr valign="top">
                                        <td valign="top">
                                            <asp:Button ID="cmdSave" runat="server" OnClick="cmdSave_Click" />
                                            <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="False" />
                                            <asp:HiddenField ID="hinhSelectedSectionIDs" runat="server" />
                                            <asp:HiddenField ID="hinhSelectedVisitIDs" runat="server" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="height: 50px;">
                            <td></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <script language="javascript" type="text/javascript">
            var strType = "<%=strPageType%>";
            var radOnDemand = document.getElementById('<%=radOnDemand.ClientID%>');
            var radRecurring = document.getElementById('<%=radRecurring.ClientID%>');
            if (strType == "S")
                radRecurring.checked = true;
            else
                radOnDemand.checked = true;

            if (radOnDemand.checked) {
                document.getElementById('<%=pnlRnlfreqHeader.ClientID%>').style.display = 'none';
                document.getElementById('<%=pnlDate.ClientID%>').style.display = 'none';
                document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
                document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%=pnlRnlfreqHeader.ClientID%>').style.display = 'block';
                var radDaily = document.getElementById('<%=radDaily.ClientID%>');
                var radWeekly = document.getElementById('<%=radWeekly.ClientID%>');
                var radMonthly = document.getElementById('<%=radMonthly.ClientID%>');
                document.getElementById('<%=pnlDate.ClientID%>').style.display = 'block';
                if (radDaily.checked)
                    Daily('D');
                else if (radWeekly.checked)
                    Weekly('W');
                else if (radMonthly.checked)
                    Monthly('M');
                if (!radDaily.checked && !radWeekly.checked && !radMonthly.checked) {
                    radDaily.checked = true;
                    Daily('D');
                }
            }
            document.getElementById('<%=pnlRnlfreq.ClientID%>').style.display = 'none';
        </script>
    </asp:Panel>
</asp:Content>

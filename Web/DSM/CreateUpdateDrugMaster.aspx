<%@ Page Title="" Language="C#" MasterPageFile="DSM.Master" AutoEventWireup="true" CodeBehind="CreateUpdateDrugMaster.aspx.cs" Inherits="Acceliant.DSM.CreateUpdateDrugMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphDSM" runat="server">
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"> </script>
    <script type="text/javascript">
        function onlyNos(e, t) {
            try {
                if (window.event) {
                    var charCode = window.event.keyCode;
                }
                else if (e) {
                    var charCode = e.which;
                }
                else { return true; }
                if (charCode != 46 && charCode > 31
              && (charCode < 48 || charCode > 57)) {
                    document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhposint.ClientID%>").value;
                    return false;
                }
                document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
                return true;
            }
            catch (err) {
                alert(err.Description);
            }
        }


        function ClientValidation() {
            var errMsg = document.getElementById("<%=hinhErrMsg.ClientID %>").value;
            var lblStatusMsg = document.getElementById("<%=lblStatusMsg.ClientID %>");
            lblStatusMsg.innerHTML = "";
            if (document.getElementById("<%=txtDrug.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtStrength.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtManufacturer.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=TxtSponsor.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtprovided.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtDepotName.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=TxtDepotLocation.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtDepotEmail.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtmnfctBtchNo.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtManufacturingDate.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtDateType.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtRecDate.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtunitsincontainer.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (lblStatusMsg.innerHTML.length > 0)
                return false;

            if (!CheckAddOnSave())
                return false;
            var tltcount = document.getElementById("<%=txttotalContainers.ClientID %>").value;
            var validcount = document.getElementById("<%=hinhValidRecordsCount.ClientID %>").value;

            if (tltcount > 0 && validcount < 1) {
                lblStatusMsg.innerHTML = errMsg;
            }
            else {

                if (ValidateRows())
                    return true;
                else
                    return false;
            }
            if (lblStatusMsg.innerHTML == "")
                return true;
            else
                return false;
        }

        function CheckAddOnSave() {
            var dispatchcount = parseInt(document.getElementById('<%=txttotalContainers.ClientID%>').value);
            if (isNaN(dispatchcount)) {
                alert('Container NO is empty or not valid number'); return false;
            }
            else {
                if (dispatchcount == 0) {
                    alert('No of Containers cannot be zero');
                    return false;
                }

                var validgridrowcount = parseInt(document.getElementById('<%=hinhValidRecordsCount.ClientID%>').value);
                if (validgridrowcount > dispatchcount) {
                    alert('No of Containers doesnot match with added no of Containers');
                    return false;

                }
            }
            return true;
        }
        function CheckAdd() {

            var dispatchcount = parseInt(document.getElementById('<%=txttotalContainers.ClientID%>').value);
            if (isNaN(dispatchcount)) {
                return false;
            }
            else {
                if (dispatchcount == 0) {
                    alert('No of Containers cannot be zero');
                    return false;
                }
                else if (dispatchcount > 0) {
                    if (document.getElementById('<%=cmdCreate.ClientID%>') != null) {
                        var gridrowcount = parseInt(document.getElementById('<%=hdnRowCount.ClientID%>').value);

                        if (gridrowcount > dispatchcount) {

                            var gridView = document.getElementById("<%=dbgContainers.ClientID %>");
                            var tbody = gridView.getElementsByTagName("tbody")[0];
                            for (var i = gridrowcount; i > dispatchcount; i--) {
                                var Removerow = tbody.getElementsByTagName("tr")[i];
                                tbody.removeChild(Removerow);
                                Removerow = Removerow.cloneNode(true);
                            }
                            document.getElementById("<%=hdnRowCount.ClientID %>").value = dispatchcount;
                            document.getElementById('<%=hinhValidRecordsCount.ClientID%>').value = dispatchcount;
                        }
                        if (gridrowcount > 0) {

                            var bottleNoCounter = document.getElementById("<%=txtFrom.ClientID %>").value;

                            if (bottleNoCounter == '' || isNaN(bottleNoCounter)) {
                                bottleNoCounter = parseInt(1);
                                var gridView = document.getElementById("<%=dbgContainers.ClientID %>");
                                 var tbody = gridView.getElementsByTagName("tbody")[0];
                                 var row = tbody.getElementsByTagName("tr")[1];

                                 for (var i = 0; i < gridrowcount; i++) {
                                     var txt = document.getElementById('cphMain_cphDSM_dbgContainers_txtContainerNum_' + i);
                                     if (txt != null && txt != 'undefined') {
                                         if (!txt.disabled) {                                            
                                             txt.value = "";
                                             bottleNoCounter = parseInt(bottleNoCounter) + 1;
                                         }
                                     }

                                 }
                                 for (var i = gridrowcount; i < dispatchcount; i++) {
                                     var tbody = gridView.getElementsByTagName("tbody")[0];
                                     row = row.cloneNode(true);
                                     SetSno(row, i, bottleNoCounter);
                                     tbody.appendChild(row);
                                     bottleNoCounter = parseInt(bottleNoCounter) + 1;
                                 }
                                 document.getElementById("<%=hdnRowCount.ClientID %>").value = dispatchcount;
                                document.getElementById('<%=hinhValidRecordsCount.ClientID%>').value = dispatchcount;
                            }
                            else {
                                bottleNoCounter = parseInt(bottleNoCounter);
                                var gridView = document.getElementById("<%=dbgContainers.ClientID %>");
                                var tbody = gridView.getElementsByTagName("tbody")[0];
                                var row = tbody.getElementsByTagName("tr")[1];

                                for (var i = 0; i < gridrowcount; i++) {
                                    var txt = document.getElementById('cphMain_cphDSM_dbgContainers_txtContainerNum_' + i);
                                    if (txt != null && txt != 'undefined') {
                                        if (!txt.disabled) {
                                            //txt.value = bottleNoCounter;
                                            // txt.value = txt.value.padStart(4, "0");
                                            var str = "" + bottleNoCounter;
                                            var pad = "0000";
                                            var ans = pad.substring(0, pad.length - str.length) + str;
                                            txt.value = ans;
                                            bottleNoCounter = parseInt(bottleNoCounter) + 1;
                                        }
                                    }

                                }
                                for (var i = gridrowcount; i < dispatchcount; i++) {
                                    var tbody = gridView.getElementsByTagName("tbody")[0];
                                    row = row.cloneNode(true);
                                    SetSno(row, i, bottleNoCounter);
                                    tbody.appendChild(row);
                                    bottleNoCounter = parseInt(bottleNoCounter) + 1;
                                }
                                document.getElementById("<%=hdnRowCount.ClientID %>").value = dispatchcount;
                                document.getElementById('<%=hinhValidRecordsCount.ClientID%>').value = dispatchcount;
                            }
                        }
                    }
                }
        }
        return true;
    }
    function SetSno(row, rowcount, bottleNoCounter) {
        var rowElements = row.getElementsByTagName("*");
        var newDatectrlID;
        for (var iter = 0; iter < rowElements.length; iter++) {
            var ctrl = rowElements[iter];

            if (ctrl.id.lastIndexOf("_lblSNo") > 0) {
                var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + rowcount;
                newDatectrlID = newctrlID;
                ctrl.removeAttribute("id");
                ctrl.setAttribute("id", newctrlID);
                ctrl.removeAttribute("name");
                ctrl.setAttribute("name", newctrlID);
                ctrl.innerHTML = rowcount + 1;
            }
            else if (ctrl.type == "text") {
                var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + rowcount;
                newDatectrlID = newctrlID;
                ctrl.removeAttribute("id");
                ctrl.setAttribute("id", newctrlID);
                ctrl.removeAttribute("name");
                ctrl.setAttribute("name", newctrlID);
                //ctrl.value = "";

                //ctrl.value = bottleNoCounter;
                //ctrl.value = ctrl.value.padStart(4, "0");

                var str = "" + bottleNoCounter;
                var pad = "0000";
                var ans = pad.substring(0, pad.length - str.length) + str;
                ctrl.value = ans;

                ctrl.removeAttribute("disabled");



            }
        }
    }

    function CalculateTotalContainers() {
        var from = document.getElementById("<%=txtFrom.ClientID %>").value;
        var to = document.getElementById("<%=txtTo.ClientID %>").value;

        if (from != '' && to != '') {

            if (parseInt(to) < parseInt(from)) {
                alert("Container IDs Range is invlaid.");
                document.getElementById("<%=txtTo.ClientID %>").value = "";
                document.getElementById("<%=txttotalContainers.ClientID %>").value = "";
                return;
            }
            else {
                totalbottels = parseInt(to) - parseInt(from) + 1;
                if (totalbottels > 0) {
                    var gridrowcount = parseInt(document.getElementById('<%=hdngridviewRowCount.ClientID%>').value);
                    if (gridrowcount == '' || isNaN(gridrowcount))
                        gridrowcount = 0;
                    if (gridrowcount == 1)
                        gridrowcount = 0;
                    document.getElementById("<%=txttotalContainers.ClientID %>").value = parseInt(gridrowcount) + parseInt(totalbottels);
                    CheckAdd();
                }
                else {
                    alert("Container IDs Range is invlaid.");
                    document.getElementById("<%=txtTo.ClientID %>").value = "";
                    document.getElementById("<%=txttotalContainers.ClientID %>").value = "";
                }
            }
        }
    }

    function ChangeManDateFormat() {
        var txtdate = document.getElementById("<%=txthinManufacturingDate.ClientID%>").value;
        if (txtdate != '') {
            var arrstrValues = txtdate.split("-");
            if (arrstrValues.length > 2) {
                strYear = arrstrValues[0];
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
                document.getElementById("<%=txtManufacturingDate.ClientID%>").value = strMonth + "-" + strYear;
            }
        }
        return true;
    }


    function ChangeDateFormat() {
        var txtdate = document.getElementById("<%=txthinDateType.ClientID%>").value;
        if (txtdate != '') {
            var arrstrValues = txtdate.split("-");
            if (arrstrValues.length > 2) {
                strYear = arrstrValues[0];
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
                document.getElementById("<%=txtDateType.ClientID%>").value = strMonth + "-" + strYear;
            }
        }
        return true;
    }
    </script>
    <%--<table width="100%" border="0" cellpadding="0" cellspacing="0" style="height: 520px">
        <tr>
            <td valign="top">--%>

    <table style="width: 97%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td></td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="left">
                <table style="width: 97%;" align="center" cellpadding="5" cellspacing="1" border="0">
                    <tr>
                        <td valign="bottom">
                            <table cellpadding="0" cellspacing="0" border="0" style="width: 100%;">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%">
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">&nbsp;<asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;"></td>
                                </tr>
                            </table>
                        </td>
                        <td class="tdnowrap" align="right">
                            <asp:Label ID="lblMandatory" runat="server" SkinID="MandatoryText" Visible="true"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="left">
                <table width="97%" cellpadding="5" border="0" align="right">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblStatusMsg" runat="server" Font-Bold="true" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="width: 50%" valign="top">
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 100%" align="left">
                                        <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblUserDetails" Text="Depot Details" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                    <table class="userdetails_content" style="width: 100%; height: 650px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content" valign="top">
                                                            <td>
                                                                <table style="width: 96%" cellpadding="5" cellspacing="7" border="0">
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblProjectNo" Text="Project No." runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtProjectNo" runat="server" Width="258px" MaxLength="50"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblDrug" Text="Drug" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtDrug" runat="server" Width="258px" MaxLength="50" ></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblStrength" Text="Strength" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtStrength" runat="server" Width="258px" MaxLength="50" ></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblManufacturer" Text="Manufacturer" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtManufacturer" runat="server" Width="258px" MaxLength="50" ></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblSponsor" Text="Sponsor" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="TxtSponsor" runat="server" Width="258px" MaxLength="50" ></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblprovided" Text="Provided in" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtprovided" runat="server" Width="258px" MaxLength="50" ></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblDepotName" Text="Depot Name" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtDepotName" runat="server" Width="258px" MaxLength="50" ></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblDepotLocation" Text="Depot Location" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="TxtDepotLocation" runat="server" Width="258px" MaxLength="50" ></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblDepotEmail" Text="Depot Email" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%; word-wrap: break-word;white-space:pre-wrap ">
                                                                            <textarea cols="34" rows="5" id="txtDepotEmail" runat="server" maxlength="500" ></textarea>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblunitsincontainer" Text="Capsules in Each Container" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtunitsincontainer" runat="server" Width="258px" MaxLength="50" onkeypress="return onlyNos(event,this);" Text="25" ></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblverification" Text="Verification Confirmation" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:RadioButtonList ID="rblverification" runat="server" SkinID="RadioButtonList" RepeatDirection="Horizontal">
                                                                                <asp:ListItem Text="Yes" Value="YES" Selected="True"></asp:ListItem>
                                                                                <asp:ListItem Text="No" Value="NO"></asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblreadyfordispatch" Text="Ready For Dispatch" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <%--  <asp:TextBox ID="Txtreadyfordispatch" runat="server" Width="258px" MaxLength="50"></asp:TextBox>--%>
                                                                            <asp:RadioButtonList ID="rblreadyfordispatch" runat="server" SkinID="RadioButtonList" RepeatDirection="Horizontal">
                                                                                <asp:ListItem Text="Yes" Value="YES" Selected="True"></asp:ListItem>
                                                                                <asp:ListItem Text="No" Value="NO"></asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblRecDate" runat="server" Text="Date of Receipt" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <table id="tblRecDate" width="208px" style="width: 100%;" cellpadding="0" cellspacing="0" runat="server" border="0">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtRecDate" runat="server" MaxLength="12"></asp:TextBox>
                                                                                        &nbsp;<img src='../Images/cal.png' height='18px' align='middle' onmouseover="fnInitCalendar(this, '<%=txtRecDate.ClientID%>', 'instance=single,close=true', '5')">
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
            <td style="width: 50%" valign="top">
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 100%" align="left">
                                        <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblContainerDetails" Text="Container Details" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                    <table class="userdetails_content" style="width: 100%; height: 650px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td valign="top">
                                                                <table style="width: 96%" cellpadding="3" cellspacing="7" border="0">


                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblmnfctBtchNo" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtmnfctBtchNo" runat="server" MaxLength="50"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                                <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblManufacturingDate" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtManufacturingDate" runat="server" MaxLength="12" ReadOnly="true"></asp:TextBox>
                                                                            <asp:TextBox ID="txthinManufacturingDate" runat="server" Style="display: none;" onblur="return ChangeManDateFormat();" />
                                                                            &nbsp;<img src='../Images/cal.png' height='18px' align='middle' onmouseover="fnInitCalendar(this, '<%=txthinManufacturingDate.ClientID%>', 'instance=single,close=true', '5'); " />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 23%">
                                                                            <asp:Label ID="lblDateType" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%" class="tdnowrap">
                                                                            <table>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:RadioButtonList ID="rdbtnDateType" runat="server" SkinID="RadioButtonList" RepeatDirection="Horizontal">
                                                                                            <asp:ListItem Text="Expiry" Value="0" Selected="True"></asp:ListItem>
                                                                                            <asp:ListItem Text="Re-Test" Value="1"></asp:ListItem>
                                                                                        </asp:RadioButtonList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtDateType" runat="server" MaxLength="12" Width="100px" ReadOnly="true"></asp:TextBox>
                                                                                        <asp:TextBox ID="txthinDateType" runat="server" Style="display: none;" onblur="return ChangeDateFormat();" />
                                                                                        &nbsp;<img src='../Images/cal.png' height='18px' align='middle' onmouseover="fnInitCalendar(this, '<%=txthinDateType.ClientID%>', 'instance=single,close=true', '5')" />
                                                                        </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%--  <span class="mandatory">*</span>--%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="Label1" Text="Container IDs Range" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <table>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblFrom" Text="From" runat="server" SkinID="FieldText"></asp:Label></td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtFrom" Width="75px" runat="server" onkeypress="return onlyNos(event,this);" MaxLength="4"></asp:TextBox></td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblTo" Text="To" runat="server" SkinID="FieldText"></asp:Label></td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTo" Width="75px" runat="server" onkeypress="return onlyNos(event,this);" MaxLength="4"></asp:TextBox></td>
                                                                                </tr>
                                                                            </table>

                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lbltotalContainers" Text="Total No. Of Containers" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txttotalContainers" Width="208px" runat="server" onkeypress="return onlyNos(event,this);" MaxLength="4"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%" valign="top">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%" valign="top">
                                                                            <asp:Label ID="lblContainersID" Text="Container ID" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">

                                                                            <table style="width: 100%;">
                                                                                <tr>

                                                                                    <td style="width: 75%">
                                                                                        <div style="height: 400px; width: 350px; overflow: auto;">
                                                                                            <asp:GridView ID="dbgContainers" runat="server" SkinID="RegularGridView" Width="98%"
                                                                                                ShowHeaderWhenEmpty="True" OnRowDataBound="dbgContainers_RowDataBound" Style="margin-left: 0px">
                                                                                                <Columns>
                                                                                                    <asp:TemplateField>
                                                                                                        <HeaderTemplate>
                                                                                                            <asp:Label ID="lblSNoHdr" runat="server"></asp:Label>
                                                                                                        </HeaderTemplate>
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblSNo" runat="server"></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                        <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField>
                                                                                                        <HeaderTemplate>
                                                                                                            <asp:Label ID="lblContainersIDHdr" runat="server"></asp:Label>
                                                                                                        </HeaderTemplate>
                                                                                                        <ItemTemplate>
                                                                                                            <asp:TextBox ID="txtContainerNum" MaxLength="20" runat="server"></asp:TextBox>
                                                                                                            <asp:HiddenField ID="hinhDSMDRUGCONTAINERID" runat="server" />
                                                                                                        </ItemTemplate>
                                                                                                        <HeaderStyle Width="80%" />
                                                                                                    </asp:TemplateField>
                                                                                                </Columns>
                                                                                            </asp:GridView>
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
                            <asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
                            <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td style="height: 50px"></td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhposint" runat="server" />
    <asp:HiddenField ID="hinhErrMsg" runat="server" />
    <asp:HiddenField ID="hdnRowCount" runat="server" />
    <asp:HiddenField ID="hdngridviewRowCount" runat="server" />
    <asp:HiddenField ID="hinhValidRecordsCount" runat="server" />

</asp:Content>

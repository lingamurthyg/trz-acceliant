<%@ Page Title="" Language="C#" MasterPageFile="DSM.Master" AutoEventWireup="true" CodeBehind="CreateUpdateDrugDispatch.aspx.cs" Inherits="Acceliant.DSM.CreateUpdateDrugDispatch" %>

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

        function SelectSite(txtsites, hinhsites) {
            var strTxtSites = document.getElementById(txtsites).value;
            var strSiteIDs = document.getElementById(hinhsites).value;
            strTxtSites = "";
            strSiteIDs = "";
            var fieldtest = '../Sites/SitesPopup.aspx?SelectionMode=M&ctlId=' + hinhsites + '&ctlTxt=' + txtsites + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites;
            ShowPopup(700, 400, fieldtest)
            return false;
        }
        function CheckAddOnSave() {
            var availablecount = parseInt(document.getElementById('<%=hinhAvailableCount.ClientID%>').value);
            var dispatchcount = parseInt(document.getElementById('<%=txtTtlContainersNo.ClientID%>').value);
            if (isNaN(dispatchcount)) {
                alert('Container NO is empty or not valid number'); return false;
            }
            else {
                if (dispatchcount == 0) {
                    alert('No of Containers cannot be zero');
                    return false;
                }
                if (dispatchcount > availablecount) {
                    alert('Cannot add containers more than available no of containers');
                    return false;
                }
                else {
                    var validgridrowcount = parseInt(document.getElementById('<%=hinhValidRecordsCount.ClientID%>').value);
                    if (validgridrowcount > dispatchcount) {
                        alert('No of Containers doesnot match with added no of Containers');
                        return false;
                    }
                }
            }
            return true;
        }

        function CheckAdd() {
            var availablecount = parseInt(document.getElementById('<%=hinhAvailableCount.ClientID%>').value);
            var dispatchcount = parseInt(document.getElementById('<%=txtTtlContainersNo.ClientID%>').value);
            if (isNaN(dispatchcount)) {
                alert('Container NO is empty or not valid number'); return false;
            }
            else {
                if (dispatchcount == 0) {
                    alert('No of Containers cannot be zero');
                    return false;
                }
                if (dispatchcount > availablecount) {
                    alert('Cannot add containers more than available no of containers');
                    return false;
                }
                else {
                    var gridrowcount = parseInt(document.getElementById('<%=hdnRowCount.ClientID%>').value);

                    if (gridrowcount > dispatchcount) {
                        //alert('No of Containers doesnot match with added no of Containers');
                        //return false;
                    }
                    else {
                        var gridView = document.getElementById("<%=dbgContainers.ClientID %>");
                        var tbody = gridView.getElementsByTagName("tbody")[0];
                        var row = tbody.getElementsByTagName("tr")[1];

                        for (var i = gridrowcount; i < dispatchcount; i++) {
                            var tbody = gridView.getElementsByTagName("tbody")[0];
                            row = row.cloneNode(true);
                            SetSno(row, i);
                            tbody.appendChild(row);
                        }
                        document.getElementById("<%=hdnRowCount.ClientID %>").value = dispatchcount;
                        document.getElementById('<%=hinhValidRecordsCount.ClientID%>').value = dispatchcount;
                    }
                }
            }
            return true;
        }
        function SetSno(row, rowcount) {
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
                    ctrl.value = "";
                }
            }
        }
        function ValidateRows() {

            var validRowCount = 0;
            //Reference the GridView.
            var gridView = document.getElementById("<%=dbgContainers.ClientID %>");
            var totrowcount = parseInt(document.getElementById("<%=hdnRowCount.ClientID %>").value);
            //Reference the TBODY tag.
            var tbody = gridView.getElementsByTagName("tbody")[0];
            var validgridrowcount = 0;
            //Check previous row before adding new 
            for (var i = 1; i <= totrowcount; i++) {
                var prow = tbody.getElementsByTagName("tr")[i];
                var rowElements = prow.getElementsByTagName("*");
                for (var iter = 0; iter < rowElements.length; iter++) {
                    var ctrl = rowElements[iter];
                    if (ctrl.type == "text") {
                        if (ctrl.value.trim() == "") {

                        }
                        else {
                            for (var x = i + 1; x <= totrowcount; x++) {
                                var pxrow = tbody.getElementsByTagName("tr")[x];
                                var xrowElements = pxrow.getElementsByTagName("*");
                                for (var xiter = 0; xiter < xrowElements.length; xiter++) {
                                    var xctrl = xrowElements[xiter];
                                    if (xctrl.type == "text") {
                                        if (xctrl.value.trim() != "") {
                                            if (ctrl.value.trim().toLowerCase() == xctrl.value.trim().toLowerCase()) {
                                                alert("Duplicate Container Nos!!!");
                                                xctrl.focus();
                                                return false;
                                            }
                                            else {
                                                validgridrowcount = validgridrowcount + 1;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            document.getElementById("<%=hinhValidRecordsCount.ClientID %>").value = validgridrowcount;
            return true;
        }
        function ClientValidation() {
            var errMsg = document.getElementById("<%=hinhErrMsg.ClientID %>").value;
            var lblStatusMsg = document.getElementById("<%=lblStatusMsg.ClientID %>");
            lblStatusMsg.innerHTML = "";
            if (document.getElementById("<%=txtShipmentNo.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;

            var dropdown = document.getElementById('<%=ddlSiteList.ClientID%>');
            if (dropdown != null && dropdown != 'undefined') {
                if (dropdown.selectedIndex < 1) {
                    lblStatusMsg.innerHTML = errMsg;
                }
            }
            if (document.getElementById("<%=txtSiteAddress.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtInvestigator.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtShipmentDate.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtVendor.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtTempRange.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtTtlContainersNo.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;

            if (!CheckAddOnSave())
                return false;
            //if (document.getElementById("<%=txtAvbCont.ClientID %>").value == "0") {
            //  lblStatusMsg.innerHTML = "No containers availble in depot to dispatch";
            //return false;
            //}
            var tltcount = document.getElementById("<%=txtTtlContainersNo.ClientID %>").value;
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
    </script>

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
                                    <td valign="bottom" align="left" style="width: 27%;">&nbsp;<asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
            <td valign="top" colspan="2" align="left">
                <table width="97%" cellpadding="5" border="0" align="right">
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
                                                                <asp:Label ID="lblShipmentDetails" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                    <table class="userdetails_content" style="width: 100%; height: 500px;" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content" valign="top">
                                                            <td>
                                                                <table style="width: 96%" cellpadding="5" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblShipmentNo" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtShipmentNo" runat="server" MaxLength="50"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblSiteID" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:DropDownList ID="ddlSiteList" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSiteList_SelectedIndexChanged"></asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblSiteAddress" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtSiteAddress" runat="server" MaxLength="1000" Width="208px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblInvestigator" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtInvestigator" runat="server" MaxLength="50"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <%--  <tr >
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                    <%--</td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblCapsulesNo" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtCapsulesNo" onkeypress="return onlyNos(event,this);" runat="server" MaxLength="50"></asp:TextBox>
                                                                        </td>
                                                                    </tr>--%>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblShipmentDate" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <table id="tblShipmentDate" style="width: 100%;" cellpadding="0" cellspacing="0" runat="server" border="0">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtShipmentDate" runat="server" MaxLength="12"></asp:TextBox>
                                                                                        &nbsp;<img src='../Images/cal.png' height='18px' align='middle' onmouseover="fnInitCalendar(this, '<%=txtShipmentDate.ClientID%>', 'instance=single,close=true', '5')">
                                                                                    </td>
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
                                                                            <asp:Label ID="lblVendor" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtVendor" runat="server" MaxLength="100"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblTempRange" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtTempRange" runat="server" MaxLength="100"></asp:TextBox>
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
                                                                <asp:Label ID="lblContainerDetails" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                    <table class="userdetails_content" style="width: 100%; height: 500px;" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td valign="top">
                                                                <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%--<span class="mandatory">*</span>--%> 
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblAvbCont" Text="Available no. of Containers" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtAvbCont" runat="server" ReadOnly="true" Enabled="false"></asp:TextBox>
                                                                            <%--<asp:HiddenField ID="hinhdrugname" runat="server" />--%>
                                                               
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblContainersNo" Text="No. of Containers" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtTtlContainersNo" runat="server" onkeypress="return onlyNos(event,this);" MaxLength="50"></asp:TextBox>
                                                                            <%--<asp:HiddenField ID="hinhdrugname" runat="server" />--%>
                                                               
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
                                                                                    <td valign="top" style="width: 25%">
                                                                                        <asp:Button ID="btnAddContainer" runat="server" Text="Add Container" Style="display: none;" />
                                                                                        <asp:Button ID="btnRemove" runat="server" Style="display: none;" OnClientClick="return RemoveRow()" />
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
    <asp:HiddenField ID="hdnRowCount" runat="server" />
    <asp:HiddenField ID="hinhSiteType" runat="server" />
    <asp:HiddenField ID="hinhSiteIDs" runat="server" />
    <asp:HiddenField ID="hinhSelectedVal" runat="server" />
    <asp:HiddenField ID="hinhSitesSeqCount" runat="server" />
    <asp:HiddenField ID="hinhGenerateUniqueSeqForSite" runat="server" />
    <asp:HiddenField ID="hinhAppendSiteId" runat="server" />
    <asp:HiddenField ID="hinhposint" runat="server" />
    <asp:HiddenField ID="hinhErrMsg" runat="server" />
    <asp:HiddenField ID="hinhValidRecordsCount" runat="server" />
    <asp:HiddenField ID="hinhAvailableCount" runat="server" />
</asp:Content>

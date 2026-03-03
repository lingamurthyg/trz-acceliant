<%@ Page Title="" Language="C#" MasterPageFile="DSM.Master" AutoEventWireup="true" CodeBehind="CreateUpdateDSMSiteReceipt.aspx.cs" Inherits="Acceliant.DSM.CreateUpdateDSMSiteReceipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphDSM" runat="server">
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"> </script>
    <script type="text/javascript">


        function openPopUpWindow(DrugDispatchID, ContainerDg, ContainerNum, ContainerId, txtTtlContainersNo, hinhIsAddClicked) {
            var ContainerIds;
            var ContainerNums;
            var DrugDispatchIDValue;
            var fieldtest;

            document.getElementById('<%=hinhIsAddClicked.ClientID%>').value = "ADD";
            ContainerNums = document.getElementById(ContainerNum).value;
            ContainerIds = document.getElementById(ContainerId).value;
            DrugDispatchIDValue = document.getElementById(DrugDispatchID).value;
            document.getElementById(hinhIsAddClicked).value = 'ADD';
            fieldtest = '../DSM/DrugContainerPopup.aspx?DrugDispatchID=' + DrugDispatchIDValue + '&ctl=' + ContainerDg + '&ctlId=' + ContainerId + '&ctlTxt=' +
                ContainerNum + '&ContainerIds=' + ContainerIds + '&ContainerNums=' + ContainerNums + '&FromPage=SiteReceipt' + '&ctlCTN=' + txtTtlContainersNo;
            ShowPopup(720, 400, fieldtest);
            return false;
        }
        function GetSelectedDrugDispatchID(ShipmentNo, DrugDispatchID) {

            var dropdown = document.getElementById(ShipmentNo);
            document.getElementById(DrugDispatchID).value = dropdown.options[dropdown.selectedIndex].value;

            return true;
        }

        function ShowDamagedContainers() {
            var radiobuttonlist = document.getElementById('<%=rblShpmtIntactDamage.ClientID%>');
            var dropdown = document.getElementById('<%=ddlShipmentNo.ClientID%>');
            if (dropdown != null && dropdown != 'undefined') {
                if (dropdown.selectedIndex < 1) {
                    alert("Select Shipment no!!");
                    var listItems = radiobuttonlist.getElementsByTagName("input");
                    for (var i = 0; i < listItems.length; i++) {
                        if (listItems[i].value == "INTACT") {
                            listItems[i].checked = true;
                        }
                    }
                    return false;
                }
            }
            // ID of DropDown
            var listItems = radiobuttonlist.getElementsByTagName("input");
            for (var i = 0; i < listItems.length; i++) {
                if (listItems[i].checked) {
                    if (listItems[i].value == "DAMAGE") {
                        document.getElementById('<%=divDamagedContainers.ClientID%>').style.display = "";
                    }
                    if (listItems[i].value == "INTACT") {
                        document.getElementById('<%=divDamagedContainers.ClientID%>').style.display = "none";
                        var gridrowcount = parseInt(document.getElementById('<%=txtTtlContainersNo.ClientID%>').value);
                        document.getElementById('<%=hdnRowCount.ClientID%>').value = "1";
                        document.getElementById('<%=txtTtlContainersNo.ClientID%>').value = "";
                        document.getElementById('<%=hinhSelectContIDs.ClientID%>').value = "";
                        document.getElementById('<%=hinhSelectContNums.ClientID%>').value = "";

                        var gridView = document.getElementById("<%=dbgContainers.ClientID %>");
                        var tbody = gridView.getElementsByTagName("tbody")[0];
                        for (var i = gridrowcount; i > 1; i--) {
                            var Removerow = tbody.getElementsByTagName("tr")[i];
                            tbody.removeChild(Removerow);
                            Removerow = Removerow.cloneNode(true);

                        }
                        var row = tbody.getElementsByTagName("tr")[1];
                        SetValue(row,0);
                    }
                }
            }
            return false;
        }
        function CheckAdd(hdnRowCount, txtTotalContainersNo, btnAddContainer) {
            var totrowcount = parseInt(document.getElementById(hdnRowCount).value);
            var maxrowcount = parseInt(document.getElementById(txtTotalContainersNo).value);
            if (isNaN(maxrowcount)) {
            }
            else {

                if (totrowcount >= maxrowcount) {
                    document.getElementById('<%=btnAddContainer.ClientID%>').style.display = "none";
                }
                else {
                    document.getElementById('<%=btnAddContainer.ClientID%>').style.display = "";
                }
            }
            return false;
        }
        function AddRow(hdnRowCount, txtTotalContainersNo) {
            var totrowcount = parseInt(document.getElementById(hdnRowCount).value);
            var maxrowcount = parseInt(document.getElementById(txtTotalContainersNo).value);
            if (isNaN(maxrowcount)) {
                alert('Container NO is empty or not valid number'); return false;
            }

            //Reference the GridView.
            var gridView = document.getElementById("<%=dbgContainers.ClientID %>");

            //Reference the TBODY tag.
            var tbody = gridView.getElementsByTagName("tbody")[0];

            //Check previous row before adding new 
            for (var i = 1; i <= totrowcount; i++) {
                var prow = tbody.getElementsByTagName("tr")[i];
                var rowElements = prow.getElementsByTagName("*");
                for (var iter = 0; iter < rowElements.length; iter++) {
                    var ctrl = rowElements[iter];
                    if (ctrl.type == "text") {
                        if (ctrl.value.trim() == "") {
                            alert("Enter container ID before adding new row");
                            ctrl.focus();
                            return false;
                        }
                    }
                }
            }
            //Reference the first row.
            var row = tbody.getElementsByTagName("tr")[1];

            //Clone the reference first row.
            row = row.cloneNode(true);

            SetValue(row, totrowcount);

            //Add the row to the GridView.
            tbody.appendChild(row);
            totrowcount = totrowcount + 1;
            document.getElementById(hdnRowCount).value = totrowcount;
            if (totrowcount >= maxrowcount) {
                document.getElementById('<%=btnAddContainer.ClientID%>').style.display = "none";
                return false;
            }
            return false;

        }

        //function SetValue(row, rowcount) {
        //    var rowElements = row.getElementsByTagName("*");

        //    for (var iter = 0; iter < rowElements.length; iter++) {
        //        var ctrl = rowElements[iter];
        //        var ctrlidval = ctrl.id;
        //        if (ctrlidval.includes("lblSNo")) {
        //            var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + rowcount;
        //            ctrl.removeAttribute("id");
        //            ctrl.setAttribute("id", newctrlID);
        //            ctrl.removeAttribute("name");
        //            ctrl.setAttribute("name", newctrlID);
        //            ctrl.innerHTML = rowcount + 1;
        //        }
        //        else if (ctrlidval.includes("txtContainerNum")) {
        //            var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + rowcount;
        //            ctrl.removeAttribute("id");
        //            ctrl.setAttribute("id", newctrlID);
        //            ctrl.removeAttribute("name");
        //            ctrl.setAttribute("name", newctrlID);
        //            ctrl.value = "";
        //            ctrl.focus();
        //        }
        //    }
        //}

        function SetValue(row, rowcount) {
            var rowElements = row.getElementsByTagName("*");

            var newDatectrlID;
            for (var iter = 0; iter < rowElements.length; iter++) {
                var ctrl = rowElements[iter];
                if (ctrl.type == "text") {
                    var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + rowcount;
                    newDatectrlID = newctrlID;
                    ctrl.removeAttribute("id");
                    ctrl.setAttribute("id", newctrlID);
                    ctrl.removeAttribute("name");
                    ctrl.setAttribute("name", newctrlID);
                    ctrl.value = "";
                }
                else {
                    if (ctrl.id.lastIndexOf("_lbl") > 0) {

                        var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + rowcount;
                        newDatectrlID = newctrlID;
                        ctrl.removeAttribute("id");
                        ctrl.setAttribute("id", newctrlID);
                        ctrl.removeAttribute("name");
                        ctrl.setAttribute("name", newctrlID);
                        ctrl.innerHTML = rowcount + 1;
                    }
                }
            }
        }
        function RemoveRow() {
            //Reference the GridView.
            var gridView = document.getElementById("<%=dbgContainers.ClientID %>");

        //Reference the TBODY tag.
        var tbody = gridView.getElementsByTagName("tbody")[0];

        var totrowcount = parseInt(document.getElementById("<%=hdnRowCount.ClientID%>").value);
              if (totrowcount > 2) {
                  var Removerow = tbody.getElementsByTagName("tr")[totrowcount];
                  tbody.removeChild(Removerow);
                  Removerow = Removerow.cloneNode(true);
                  totrowcount = totrowcount - 1;
                  document.getElementById("<%=hdnRowCount.ClientID%>").value = totrowcount;
                    if (totrowcount <= 2) {
                        document.getElementById('<%=btnRemove.ClientID%>').style.display = "none";
                }
                if (totrowcount <= 11) {
                    document.getElementById('<%=btnAddContainer.ClientID%>').style.display = "";
                }
            }
            return false;
        }
        function ClientValidation() {
            var errMsg = document.getElementById("<%=hinhErrMsg.ClientID %>").value;
            var lblStatusMsg = document.getElementById("<%=lblStatusMsg.ClientID %>");
            lblStatusMsg.innerHTML = "";
            var dropdown = document.getElementById('<%=ddlShipmentNo.ClientID%>');
            if (dropdown != null && dropdown != 'undefined') {
                if (dropdown.selectedIndex < 1) {
                    lblStatusMsg.innerHTML = errMsg;
                }
            }
            if (document.getElementById("<%=txtRecDate.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            if (document.getElementById("<%=txtmailids.ClientID %>").value == "")
                lblStatusMsg.innerHTML = errMsg;
            var radiobuttonlist = document.getElementById('<%=rblShpmtIntactDamage.ClientID%>');
            var listItems = radiobuttonlist.getElementsByTagName("input");
            for (var i = 0; i < listItems.length; i++) {
                if (listItems[i].checked) {
                    if (listItems[i].value == "DAMAGE") {
                        if (document.getElementById("<%=txtTtlContainersNo.ClientID %>").value == "")
                            lblStatusMsg.innerHTML = errMsg;
                    }

                }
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
                                                        <tr class="dashboard_content">
                                                            <td valign="top">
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
                                                                            <asp:DropDownList ID="ddlShipmentNo" runat="server" Visible="false" OnSelectedIndexChanged="ddlShipmentNo_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                                                            <asp:TextBox ID="txtShipmentNo" runat="server" MaxLength="50" Visible="false"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblRecDate" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <table id="tblRecDate" style="width: 100%;" cellpadding="0" cellspacing="0" runat="server" border="0">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtRecDate" runat="server" MaxLength="12"></asp:TextBox>
                                                                                        &nbsp;<img src='../Images/cal.png' height='18px' align='middle' onmouseover="fnInitCalendar(this, '<%=txtRecDate.ClientID%>', 'instance=single,close=true', '5')">
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <%--   <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblImpTemp" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtImpTemp" runat="server" MaxLength="200"></asp:TextBox>
                                                                        </td>
                                                                    </tr>--%>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblIntactDamage" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:RadioButtonList ID="rblShpmtIntactDamage" runat="server" SkinID="RadioButtonList" RepeatDirection="Horizontal">
                                                                                <asp:ListItem Text="Intact" Value="INTACT"></asp:ListItem>
                                                                                <asp:ListItem Text="Damage" Value="DAMAGE"></asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </td>
                                                                    </tr>
                                                                       <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">    
                                                                            <asp:Label ID="lblmail" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%;white-space:normal;">
                                                                            <textarea cols="30" rows="5" ID="txtmailids" runat="server" MaxLength="500"></textarea>
                                                                        </td>
                                                                    </tr>
                                                                    <%-- <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%--   <span class="mandatory">*</span>--%>
                                                                    <%-- </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblDamageReason" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 73%">
                                                                            <asp:TextBox ID="txtDamageReason" runat="server" MaxLength="500"></asp:TextBox>
                                                                        </td>
                                                                    </tr>--%>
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
                <div id="divDamagedContainers" runat="server" style="display: none">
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
                                                                    <asp:Label ID="lblDamagedContDet" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                                <%--   <span class="mandatory">*</span>--%>
                                                                            </td>
                                                                            <td class="tdnowrap" style="width: 25%">
                                                                                <asp:Label ID="lblDamagedContsNo" Text="No. of Containers" runat="server" SkinID="FieldText"></asp:Label>
                                                                            </td>
                                                                            <td style="width: 73%">
                                                                                <asp:TextBox ID="txtTtlContainersNo" runat="server" MaxLength="50" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 1%;"></td>
                                                                            <td style="width: 1%" valign="top">
                                                                                <span class="mandatory">*</span>
                                                                            </td>
                                                                            <td class="tdnowrap" style="width: 25%" valign="top">
                                                                                <asp:Label ID="lblDamagedContID" Text="Container ID" runat="server" SkinID="FieldText"></asp:Label>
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
                                                                                                                <asp:Label ID="lblDamagedContNumHdr" runat="server"></asp:Label>
                                                                                                            </HeaderTemplate>
                                                                                                            <ItemTemplate>
                                                                                                                <asp:TextBox ID="txtDamagedContNum" ReadOnly="true" MaxLength="50" runat="server"></asp:TextBox>
                                                                                                                <asp:HiddenField ID="hinhDamagedContID" runat="server" />
                                                                                                            </ItemTemplate>
                                                                                                            <HeaderStyle Width="80%" />
                                                                                                        </asp:TemplateField>
                                                                                                    </Columns>
                                                                                                </asp:GridView>
                                                                                            </div>
                                                                                        </td>
                                                                                        <td valign="top" style="width: 25%">
                                                                                            <asp:Button ID="btnAddContainer" runat="server" Text="Add Container" />
                                                                                            <asp:HiddenField runat="server" ID="hinhSelectContNums" />
                                                                                            <asp:HiddenField runat="server" ID="hinhSelectContIDs" />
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
                </div>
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
    <asp:HiddenField ID="hinhIsAddClicked" runat="server" />
    <asp:HiddenField ID="hinhDrugDispatchID" runat="server" />
    <asp:HiddenField ID="hinhErrMsg" runat="server" />
</asp:Content>

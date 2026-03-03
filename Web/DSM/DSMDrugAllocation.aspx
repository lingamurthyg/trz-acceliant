<%@ Page Title="" Language="C#" MasterPageFile="DSM.Master" AutoEventWireup="true" CodeBehind="DSMDrugAllocation.aspx.cs" Inherits="Acceliant.DSM.DrugAllocation" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphDSM" runat="server">
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"> </script>


    <script src="../Scripts/calendar.js" type="text/javascript"> </script>
    <script type="text/javascript" src="../Scripts/Common.js"></script>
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
        function ShowUnAllocatedContainers() {
            var radiobuttonlist = document.getElementById('<%=rblAsgnContDispensed.ClientID%>');
            var listItems = radiobuttonlist.getElementsByTagName("input");
            for (var i = 0; i < listItems.length; i++) {
                if (listItems[i].checked) {
                    if (listItems[i].value == "TRUE") {
                        document.getElementById('<%=divUnAllContNumsDispensed.ClientID%>').style.display = "none";
                }
                else if (listItems[i].value == "FALSE") {
                    document.getElementById('<%=divUnAllContNumsDispensed.ClientID%>').style.display = "";
                }
        }
    }
    return false;
}
function openPopUpWindow(DrugDispensionID, ContainerNum, ContainerId, txtUnAllContNumsDispd) {
    var ContainerIds;
    var ContainerNums;
    var DrugDispensionIDValue;
    var fieldtest;

    ContainerNums = document.getElementById(ContainerNum).value;
    ContainerIds = document.getElementById(ContainerId).value;
    DrugDispensionIDValue = document.getElementById(DrugDispensionID).value;

    fieldtest = '../DSM/DrugContainerPopup.aspx?DrugDispensionID=' + DrugDispensionIDValue + '&ctl=' + txtUnAllContNumsDispd + '&ctlId=' + ContainerId + '&ctlTxt=' +
        ContainerNum + '&ContainerIds=' + ContainerIds + '&ContainerNums=' + ContainerNums + '&FromPage=DrugDispension';
    ShowPOPPopup(720, 400, fieldtest);
    return false;
}
    </script>

    <script language="javascript" type="text/javascript">
        var TotalChkBx = 0;
        var Counter = 0;
        function HeaderClick(chkHeader, dbgContainersList) {
            //Get target base & child control.
            var grid = document.getElementById(dbgContainersList);
            TotalChkBx = document.getElementById('<%=hinhTotalRowCount.ClientID%>').value;
            var CheckBox = document.getElementById(chkHeader);
            var TargetChildControl = "chkSelect";
            document.getElementById('<%=hinhContainerIds.ClientID%>').value = '';
            document.getElementById('<%=hinhContainerNums.ClientID%>').value = '';
            var cell;
            var cell1;
            var RuleId;
            var RuleName;
            Counter = CheckBox.checked ? TotalChkBx : 0;
            if (CheckBox.checked) {
                document.getElementById('<%=txtUnAllContNumsDispd.ClientID%>').value = "ALL";
            }
            else {
                document.getElementById('<%=txtUnAllContNumsDispd.ClientID%>').value = '';
            }

            //Get all the control of the type INPUT in the base control.
            if (grid.rows.length > 0) {
                //loop starts from 1. rows[0] points to the header.
                for (i = 1; i < grid.rows.length; i++) {
                    //get the reference of first column
                    cell = grid.rows[i].cells[0];
                    cell1 = grid.rows[i].cells[1];
                    //loop according to the number of childNodes in the cell
                    for (j = 0; j < cell.childNodes.length; j++) {
                        //if childNode type is CheckBox                 
                        if (cell.childNodes[j].type == "checkbox") {
                            //assign the status of the Select All checkbox to the cell checkbox within the grid
                            cell.childNodes[j].checked = CheckBox.checked;
                        }
                        if (cell.childNodes[j].type == "hidden") {
                            UpdateRule(cell.childNodes[j].value, cell1.innerText, CheckBox.checked);
                        }
                    }
                }
            }
            //Reset Counter
            Counter = CheckBox.checked ? TotalChkBx : 0;

            if (CheckBox.checked) {
                document.getElementById('<%=txtUnAllContNumsDispd.ClientID%>').value = "ALL";
            }
            else {
                document.getElementById('<%=txtUnAllContNumsDispd.ClientID%>').value = '';
            }
        }
        function UpdateRule(RuleId, RuleName, objChecked) {

            hinhContainerIds = document.getElementById('<%=hinhContainerIds.ClientID%>');
            hinhContainerAllIds = document.getElementById('<%=hinhContainerAllIds.ClientID%>');
            hinhContainerNums = document.getElementById('<%=hinhContainerNums.ClientID%>');
            hinhContainerAllNums = document.getElementById('<%=hinhContainerAllNums.ClientID%>');

            if (Counter == TotalChkBx) {
                hinhContainerIds.value = hinhContainerAllIds.value;
                hinhContainerNums.value = hinhContainerAllNums.value;
            }

            var RuleIds = hinhContainerIds.value;
            var RuleNames = hinhContainerNums.value;
            var RuleIdToRemove = RuleId + ',';
            var RuleNameToRemove = RuleName + ',';
            if (hinhContainerNums.value != ' ') {
                if (objChecked) {
                    lPosition = hinhContainerNums.value.search(RuleName);
                    if (lPosition == -1) {
                        hinhContainerIds.value = hinhContainerIds.value + RuleId + ',';
                        hinhContainerNums.value = hinhContainerNums.value + RuleName + ',';
                    }
                }
                else {
                    hinhContainerIds.value = RuleIds.replace(RuleIdToRemove, '');
                    hinhContainerNums.value = RuleNames.replace(RuleNameToRemove, '');
                }
            }
            ShowAssignedRules(1);
        }
        function ChildClick(chkSelect, HCheckBox, dbgContainersList) {
            var TargetBaseControl = document.getElementById(dbgContainersList);
            TotalChkBx = document.getElementById('<%=hinhTotalRowCount.ClientID%>').value;
            //get target control.
            var HeaderCheckBox = document.getElementById(HCheckBox);
            var CheckBox = document.getElementById(chkSelect);
            //Modifiy Counter;
            if (CheckBox.checked && Counter < TotalChkBx)
                Counter++;
            else if (Counter > 0)
                Counter--;
            //Change state of the header CheckBox.
            if (Counter < TotalChkBx)
                HeaderCheckBox.checked = false;
            else if (Counter == TotalChkBx)
                HeaderCheckBox.checked = true;
        }
        function Trim(s) {
            var m = s.match(/^\s*(\S+(\s+\S+)*)\s*$/);
            return (m == null) ? "" : m[1];
        }
        function AddRules(RuleId, RuleName, objSelect, objChkHeader, dbgContainersList) {

            hinhContainerIds = document.getElementById('<%=hinhContainerIds.ClientID%>');
            hinhContainerAllIds = document.getElementById('<%=hinhContainerAllIds.ClientID%>');
            hinhContainerNums = document.getElementById('<%=hinhContainerNums.ClientID%>');
            hinhContainerAllNums = document.getElementById('<%=hinhContainerAllNums.ClientID%>');
            var arrRuleId;
            var arrRuleName;
            var lPosition = -1;
            var RuleIdToRemove = RuleId + ',';
            var RuleNameToRemove = RuleName + ',';
            ChildClick(objSelect, objChkHeader, dbgContainersList);
            if (Counter == TotalChkBx) {
                hinhContainerIds.value = hinhContainerAllIds.value;
                hinhContainerNums.value = hinhContainerAllNums.value;
            }
            var RuleIds = hinhContainerIds.value;
            var RuleNames = hinhContainerNums.value;
            if (hinhContainerNums.value != ' ') {
                if (document.getElementById(objSelect).checked) {
                    lPosition = hinhContainerNums.value.search(RuleName);
                    if (lPosition == -1) {
                        hinhContainerIds.value = hinhContainerIds.value + RuleId + ',';
                        hinhContainerNums.value = hinhContainerNums.value + RuleName + ',';
                    }
                }
                else {
                    hinhContainerIds.value = RuleIds.replace(RuleIdToRemove, '');
                    hinhContainerNums.value = RuleNames.replace(RuleNameToRemove, '');
                }
            }
            TotalChkBx = document.getElementById('<%=hinhTotalRowCount.ClientID%>').value;
            HeaderCheckBox = document.getElementById(objChkHeader);
            Counter = HeaderCheckBox.checked ? TotalChkBx : Counter;

            ShowAssignedRules(1);
        }
        function ShowAssignedRules(inti) {

            hinhContainerIds = document.getElementById('<%=hinhContainerIds.ClientID%>');
            hinhContainerAllIds = document.getElementById('<%=hinhContainerAllIds.ClientID%>');
            hinhContainerNums = document.getElementById('<%=hinhContainerNums.ClientID%>');
            hinhContainerAllNums = document.getElementById('<%=hinhContainerAllNums.ClientID%>');

            TotalChkBx = document.getElementById('<%=hinhTotalRowCount.ClientID%>').value;
            var strCount;
            var strRule;
            var strRuleIds;
            if (inti == 0) {
                Counter = hinhContainerIds.value.split(',').length - 1;
            }
            if (Counter == TotalChkBx) {
                hinhContainerIds.value = hinhContainerAllIds.value;
                hinhContainerNums.value = hinhContainerAllNums.value;
            }
            strRuleNames = hinhContainerNums.value;
            strRuleIds = hinhContainerIds.value;
            if (hinhContainerNums.value != '') {
                strRuleNames = strRuleNames.substr(0, strRuleNames.length - 1);
                strRuleIds = strRuleIds.substr(0, strRuleIds.length - 1);
                if (Counter == TotalChkBx) {
                    strRuleNames = 'ALL';
                }
                document.getElementById('<%=txtUnAllContNumsDispd.ClientID%>').value = strRuleNames;
            }
            else
                document.getElementById('<%=txtUnAllContNumsDispd.ClientID%>').value = '';



        } function fnAdd() {
            var text = document.getElementById('<%=cmdAdd.ClientID%>').value;
            if (text == 'Add') {
                document.getElementById('<%=divtable.ClientID%>').style.display = "";
                document.getElementById('<%=cmdAdd.ClientID%>').value = 'Close';
                return false;
            }
            else {
                document.getElementById('<%=divtable.ClientID%>').style.display = "none";
                document.getElementById('<%=cmdAdd.ClientID%>').value = 'Add';
                return false;
            }
        }
    </script>
    <table style="width: 97%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td></td>
        </tr>
        <tr>
            <td valign="top" align="left">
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
                            <asp:Label ID="lblMandatory" runat="server" SkinID="MandatoryText" Visible="false"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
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
                <table style="width: 75%;" align="left" cellpadding="0" cellspacing="0" border="0">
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
                                                                <asp:Label ID="lblSubContainerDetails" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                    <table class="userdetails_content" style="width: 100%;" cellspacing="0" valign="top"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td>
                                                                <table style="width: 96%" cellpadding="5" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblSubject" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <%--<asp:DropDownList ID="ddlSubject" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSubject_SelectedIndexChanged"></asp:DropDownList>--%>
                                                                             <asp:TextBox ID="txtSubject" runat="server" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblVisitName" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtVisitName" runat="server" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblCapsulesRemainingPV" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtCapsulesRemainingPV" runat="server" MaxLength="50" onkeypress="return onlyNos(event,this);" AutoPostBack="true" OnTextChanged="CalculateCapsulesGiven"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblCapsulesNeededCV" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtCapsulesNeededCV" runat="server" MaxLength="50" onkeypress="return onlyNos(event,this);" AutoPostBack="true" OnTextChanged="CalculateCapsulesGiven"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblTtlContNoAllctCV" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtTtlContNoAllctCV" runat="server" MaxLength="50" onkeypress="return onlyNos(event,this);" AutoPostBack="true" OnTextChanged="txtTtlContNoAllctCV_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblContNumsAllctCV" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtContNumsAllctCV" runat="server" Width="208px" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblCapsulesGivenCV" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtCapsulesGivenCV" runat="server" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblAsgnContDispensed" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:RadioButtonList ID="rblAsgnContDispensed" runat="server" SkinID="RadioButtonList" RepeatDirection="Horizontal">
                                                                                <asp:ListItem Text="Yes" Value="TRUE" Selected="True"></asp:ListItem>
                                                                                <asp:ListItem Text="No" Value="FALSE"></asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td colspan="4" style="width: 99%;">
                                                                            <div runat="server" id="divUnAllContNumsDispensed" style="display: none">
                                                                                <table style="width: 100%;">
                                                                                    <tr>
                                                                                        <td class="tdnowrap" style="width: 28%">
                                                                                            <asp:Label ID="lblUnAllContNumsDispd" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        </td>
                                                                                        <td style="width: 70%" class="tdnowrap">
                                                                                            <asp:TextBox ID="txtUnAllContNumsDispd" runat="server" Width="208px" TextMode="MultiLine" ReadOnly="true"></asp:TextBox>
                                                                                            &nbsp; &nbsp; 
                                                                                                <asp:Button ID="cmdAdd" runat="server" Text="Add" />
                                                                                            &nbsp; &nbsp; 
                                                                                               <%-- <asp:Button ID="cmdClose" runat="server" Text="Close" />--%>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="tdnowrap" style="width: 28%"></td>
                                                                                        <td>
                                                                                            <div runat="server" id="divtable" style="display: none">
                                                                                                <table cellspacing="0" cellpadding="0" width="250px" border="0">
                                                                                                    <tr>
                                                                                                        <td class="tdnowrap">
                                                                                                            <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                                                                                                                <tr>
                                                                                                                    <td valign="bottom" align="center" style="width: 50%;">
                                                                                                                        <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                            </table>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:GridView ID="dbgContainersList" runat="server" SkinID="RegularGridView" Width="100%"
                                                                                                                OnRowDataBound="dbgContainersPopupList_RowDataBound" ShowHeaderWhenEmpty="True">
                                                                                                                <Columns>
                                                                                                                    <asp:TemplateField>
                                                                                                                        <HeaderTemplate>
                                                                                                                            <asp:CheckBox ID="chkHeader" runat="server" />
                                                                                                                        </HeaderTemplate>
                                                                                                                        <ItemTemplate>
                                                                                                                            <asp:CheckBox ID="chkSelect" runat="server" SkinID="GridRowLabel" />
                                                                                                                            <asp:HiddenField ID="hinhContainerId" runat="server" />
                                                                                                                            <asp:HiddenField ID="hinhContainerNum" runat="server" />
                                                                                                                        </ItemTemplate>
                                                                                                                    </asp:TemplateField>
                                                                                                                    <asp:TemplateField>
                                                                                                                        <HeaderTemplate>
                                                                                                                            <asp:Label ID="lblHeaderContainerNum" runat="server" SkinID="GridLink"></asp:Label>
                                                                                                                        </HeaderTemplate>
                                                                                                                        <ItemTemplate>
                                                                                                                            <asp:Label ID="lblContainerNum" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                                                        </ItemTemplate>
                                                                                                                    </asp:TemplateField>
                                                                                                                </Columns>
                                                                                                            </asp:GridView>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </div>
                                                                                            <asp:HiddenField ID="hinhContainerIds" runat="server" />
                                                                                            <asp:HiddenField ID="hinhContainerNums" runat="server" />
                                                                                            <asp:HiddenField ID="hinhContainerAllIds" runat="server" />
                                                                                            <asp:HiddenField ID="hinhContainerAllNums" runat="server" />
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblDispenseRemarks" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtDispenseRemarks" runat="server" MaxLength="500"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblPartialDispense" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:RadioButtonList ID="rblPartialDispense" runat="server" SkinID="RadioButtonList" RepeatDirection="Horizontal">
                                                                                <asp:ListItem Text="Yes" Value="TRUE" Selected="True"></asp:ListItem>
                                                                                <asp:ListItem Text="No" Value="FALSE"></asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblPartialRemarks" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtPartialRemarks" runat="server" MaxLength="500"></asp:TextBox>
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
                               <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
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
    <asp:HiddenField ID="hinhDrugAllocateID" runat="server" />
    <asp:HiddenField ID="hinhDrugAllocateIDPrev" runat="server" />
    <asp:HiddenField ID="hinhTotalRowCount" runat="server" />
    <asp:HiddenField ID="hinhContIdsAllct" runat="server" />
    <asp:HiddenField ID="hinhCapsulesPerContainer" runat="server" />
</asp:Content>

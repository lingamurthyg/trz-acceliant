<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DrugContainerPopup.aspx.cs" Inherits="Acceliant.DSM.DrugContainerPopup" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>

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

        $("form").submit(function () {
            var inputs = document.getElementsByTagName('input'), input = null, flag = true;
            for (var i = 0, len = inputs.length; i < len; i++) {
                input = inputs[i];
                if (input.type == 'text') {
                    if (input.value != "") {
                        var result = FieldValidationForSpecialCharacters(input.value);
                        if (result == false) {
                            input.value = "";
                            alert('Special characters are not allowed');
                            return false;
                        }
                    }
                }
            }
        });
    });

    function FieldValidationForSpecialCharacters(pValue) {
        re = /[&\?\%\<\>\+\;\(\)\'\"\`\#\$\,\[\]\\\{\}\\@\~\^\|]/gi;
        var temp = pValue;
        var result;
        result = temp.match(re)
        if (temp.match(re) == null) {
            return true;
        }
        else {
            return false;
        }
    }
</script>

<script language="javascript" type="text/javascript">
    var TotalChkBx = 0;
    var Counter = 0;
    function HeaderClick(chkHeader, dbgContainersList) {
        //Get target base & child control.
        var grid = document.getElementById(dbgContainersList);
        TotalChkBx = document.getElementById('hinhTotalRowCount').value;
        var CheckBox = document.getElementById(chkHeader);
        var TargetChildControl = "chkSelect";
        document.getElementById('hinhContainerIds').value = '';
        document.getElementById('hinhContainerNums').value = '';
        var cell;
        var cell1;
        var RuleId;
        var RuleName;
        Counter = CheckBox.checked ? TotalChkBx : 0;
        if (CheckBox.checked) {
            document.getElementById('lblSelectedRule').value = "ALL";
        }
        else {
            document.getElementById('lblSelectedRule').innerText = '';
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
            document.getElementById('lblSelectedRule').innerText = "ALL";
                     
        }
        else {
            document.getElementById('lblSelectedRule').innerText = '';
        }
    }
    function UpdateRule(RuleId, RuleName, objChecked) {

        if (Counter == TotalChkBx) {
            document.getElementById('hinhContainerIds').value = document.getElementById("hinhContainerAllIds").value;
            document.getElementById('hinhContainerNums').value = document.getElementById("hinhContainerAllNums").value;
        }

        var RuleIds = document.getElementById('hinhContainerIds').value;
        var RuleNames = document.getElementById('hinhContainerNums').value;
        var RuleIdToRemove = RuleId + ',';
        var RuleNameToRemove = RuleName + ',';
        if (document.getElementById('hinhContainerNums').value != ' ') {
            if (objChecked) {
                lPosition = document.getElementById('hinhContainerNums').value.search(RuleName);
                if (lPosition == -1) {
                    document.getElementById('hinhContainerIds').value = document.getElementById("hinhContainerIds").value + RuleId + ',';
                    document.getElementById('hinhContainerNums').value = document.getElementById("hinhContainerNums").value + RuleName + ',';
                }
            }
            else {
                document.getElementById('hinhContainerIds').value = RuleIds.replace(RuleIdToRemove, '');
                document.getElementById('hinhContainerNums').value = RuleNames.replace(RuleNameToRemove, '');
            }
        }
        ShowAssignedRules(1);
    }
    function ChildClick(chkSelect, HCheckBox, dbgContainersList) {
        var TargetBaseControl = document.getElementById(dbgContainersList);
        TotalChkBx = document.getElementById('hinhTotalRowCount').value;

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
        var arrRuleId;
        var arrRuleName;
        var lPosition = -1;
        var RuleIdToRemove = RuleId + ',';
        var RuleNameToRemove = RuleName + ',';
        ChildClick(objSelect, objChkHeader, dbgContainersList);
     
        if (Counter == TotalChkBx) {
                    
            document.getElementById('hinhContainerIds').value = document.getElementById("hinhContainerAllIds").value;
            document.getElementById('hinhContainerNums').value = document.getElementById("hinhContainerAllNums").value;
        }
        var RuleIds = document.getElementById('hinhContainerIds').value;
        var RuleNames = document.getElementById('hinhContainerNums').value;
        if (document.getElementById('hinhContainerNums').value != ' ') {
            if (document.getElementById(objSelect).checked) {
                lPosition = document.getElementById('hinhContainerNums').value.search(RuleName);
                if (lPosition == -1) {
                    document.getElementById('hinhContainerIds').value = document.getElementById("hinhContainerIds").value + RuleId + ',';
                    document.getElementById('hinhContainerNums').value = document.getElementById("hinhContainerNums").value + RuleName + ',';
                }
            }
            else {

               
                document.getElementById('hinhContainerIds').value = RuleIds.replace(RuleIdToRemove, '');
                document.getElementById('hinhContainerNums').value = RuleNames.replace(RuleNameToRemove, '');
            }
        }
        TotalChkBx = document.getElementById('hinhTotalRowCount').value;
        HeaderCheckBox = document.getElementById(objChkHeader);
        Counter = HeaderCheckBox.checked ? TotalChkBx : Counter;

        ShowAssignedRules(1);
    }
    function ShowAssignedRules(inti) {
        TotalChkBx = document.getElementById('hinhTotalRowCount').value;
        var strCount;
        var strRule;
        var strRuleIds;
        if (inti == 0) {
            Counter = document.getElementById('hinhContainerIds').value.split(',').length - 1;
        }
        if (Counter == TotalChkBx) {
            document.getElementById('hinhContainerIds').value = document.getElementById("hinhContainerAllIds").value;
            document.getElementById('hinhContainerNums').value = document.getElementById("hinhContainerAllNums").value;
        }
        strRuleNames = document.getElementById('hinhContainerNums').value;
        strRuleIds = document.getElementById('hinhContainerIds').value;
        if (document.getElementById('hinhContainerNums').value != '') {
            strRuleNames = strRuleNames.substr(0, strRuleNames.length - 1);
            strRuleIds = strRuleIds.substr(0, strRuleIds.length - 1);
            if (Counter == TotalChkBx) {
                strRuleNames = 'ALL';
            }
            document.getElementById('lblSelectedRule').innerText = strRuleNames;
        }
        else
            document.getElementById('lblSelectedRule').innerText = '';

    } function fnAdd(MsgAdd) {
        var strContainerNums = "";
        var strContainerIds = "";
        var txtField = "";
        var valueField = "";
        var NoContField = "";
        var fromPage = "";
        fromPage = document.getElementById('hinhFromPage').value;
        txtField = document.getElementById('hinhText').value;
        valueField = document.getElementById('hinhValue').value;
        NoContField = document.getElementById('hinhctlCTN').value;
        strContainerNums = document.getElementById('hinhContainerNums').value;
        var strContainerIdsExist = document.getElementById('hinhContainerIdsExist').value;
        strContainerIdsExist = strContainerIdsExist.replace(/(^[,\s]+)|([,\s]+$)/g, '');
        strContainerIds = document.getElementById('hinhContainerIds').value;
        if (strContainerIds == "") {
            alert(MsgAdd);
            return false;
        }
        if (document.getElementById('hinhContainerIds').value != ' ') {
            strContainerNums = strContainerNums.substr(0, strContainerNums.length - 1);
            strContainerIds = strContainerIds.substr(0, strContainerIds.length - 1);
        }
        parent.document.getElementById(txtField).value = strContainerNums;
        parent.document.getElementById(valueField).value = strContainerIds;
        if (fromPage == "SiteReceipt" || fromPage == "DrugDispatch") {
            var strArrayContainerNums = strContainerNums.split(',');
            var strArrayContainerIds = strContainerIds.split(',');
            var gridViewId = document.getElementById('hinhContainerGrid').value;
            parent.document.getElementById(NoContField).value = strArrayContainerIds.length;
            for (var iter = 0; iter < strArrayContainerIds.length; iter++) {
                //Reference the GridView.
                var gridView = parent.document.getElementById(gridViewId);
                //Reference the TBODY tag.
                var tbody = gridView.getElementsByTagName("tbody")[0];
                var rows = tbody.getElementsByTagName("tr");
                if (rows.length <= strArrayContainerIds.length) {
                    //Reference the first row.
                    var row = tbody.getElementsByTagName("tr")[1];
                    //Clone the reference first row.
                    row = row.cloneNode(true);
                    //Add the row to the GridView.                
                    tbody.appendChild(row);
                }
                //set values to gridview.           
                var nrow = tbody.getElementsByTagName("tr")[iter + 1];
                SetValue(nrow, iter, strArrayContainerNums[iter], strArrayContainerIds[iter]);
            }
            var gridView = parent.document.getElementById(gridViewId);
            //Reference the TBODY tag.
            var tbody = gridView.getElementsByTagName("tbody")[0];
            var rows = tbody.getElementsByTagName("tr");
            var gridrowcount = rows.length;
     
            for (var iter = gridrowcount - 1; iter > strArrayContainerIds.length; iter--) {              
                var gridView = parent.document.getElementById(gridViewId);
                var tbody = gridView.getElementsByTagName("tbody")[0];
                var Removerow = tbody.getElementsByTagName("tr")[iter];
                tbody.removeChild(Removerow);
                Removerow = Removerow.cloneNode(true);
            }

        }
        else if (fromPage == "DrugDispension") {
            var txtbox = document.getElementById('hinhContainerGrid').value;
            parent.document.getElementById(txtbox).value = strContainerNums;
        }
        ClosePopup();
        return false;
    }
    function SetValue(row, rowcount, rowvalue, rowid) {

        var rowElements = row.getElementsByTagName("*");

        for (var iter = 0; iter < rowElements.length; iter++) {
            var ctrl = rowElements[iter];
            var ctrlidval = ctrl.id;
            //  if (ctrlidval.includes("lblSNo")) {
            if (ctrl.id.lastIndexOf("_lbl") > 0) {
                var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + rowcount;
                ctrl.removeAttribute("id");
                ctrl.setAttribute("id", newctrlID);
                ctrl.removeAttribute("name");
                ctrl.setAttribute("name", newctrlID);
                ctrl.innerHTML = rowcount + 1;
            }
                // else if (ctrlidval.includes("txtDamagedContNum")) {
            else if (ctrl.id.lastIndexOf("_txt") > 0) {
                var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + rowcount;
                ctrl.removeAttribute("id");
                ctrl.setAttribute("id", newctrlID);
                ctrl.removeAttribute("name");
                ctrl.setAttribute("name", newctrlID);
                ctrl.value = rowvalue;
            }
                // else if (ctrlidval.includes("hinhDamagedContID")) {
            else if (ctrl.id.lastIndexOf("_hinh") > 0) {
                var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + rowcount;
                ctrl.removeAttribute("id");
                ctrl.setAttribute("id", newctrlID);
                ctrl.removeAttribute("name");
                ctrl.setAttribute("name", newctrlID);
                ctrl.value = rowid;
            }
        }
    }
    function fnClosePopUp(Message) {
        alert(Message);
        ClosePopup();
    }
    function ClosePopup() {
        if (document.getElementById('hinhRefreshWindow') != null) {
            if (document.getElementById('hinhRefreshWindow').value == "1")
                parent.document.location.href = document.getElementById('hinhRefreshURL').value;
        }
        parent.document.documentElement.style.overflow = "auto";
        parent.document.getElementById("ifrmPopup").src = "";
        parent.document.getElementById("overlay").style.display = "none";
        parent.document.getElementById("popup").style.display = "none";
        return false;
    }
</script>

<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px"
    onload="javascript:ShowAssignedRules(0);">
    <form id="hfrmOptionalSection" runat="server">
        <table cellspacing="0" cellpadding="0" width="100%" border="0">
            <tr>
                <td class="tdnowrap">
                    <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td class="tdnowrap" valign="bottom">
                                <!--<div class="page-icon" style="background:url('../images/users-icon.png');"></div>-->
                                <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td valign="bottom" align="left" style="width: 50%;">
                                            <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        </td>
                                        <td valign="bottom" align="right" style="width: 50%;">
                                            <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style="height: 10px;">
                <td></td>
            </tr>
            <tr>
                <td>
                    <table width="100%" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td valign="top" colspan="2">
                                <div id="divRule">
                                    <fieldset class="table_border">
                                        <legend class="legends">
                                            <asp:Label ID="lblSelectedContainers" runat="server"></asp:Label></legend>
                                        &nbsp;&nbsp;<asp:Label ID="lblSelectedRule" runat="server" SkinID="FieldText" Style="max-width: 450px; word-wrap: break-word; text-overflow: ellipsis" Width="450px"></asp:Label>
                                    </fieldset>
                                </div>

                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblSearchMsg" runat="server" SkinID="FieldText"></asp:Label>
                </td>
            </tr>
            <tr style="height: 3px;">
                <td></td>
            </tr>
            <tr>
                <td>
                    <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                        border="0">
                        <tr>
                            <td class="subheader dyn-color" align="right">
                                <table cellpadding="2" cellspacing="2">
                                    <tr>
                                        <td>
                                            <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                            <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                            <asp:Button ID="cmdAdd" runat="server" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="height: 3px;">
                            <td></td>
                        </tr>
                        <tr>
                            <td valign="top" align="center">
                                <asp:GridView ID="dbgContainersList" runat="server" SkinID="RegularGridView" Width="100%"
                                    OnRowDataBound="dbgContainersPopupList_RowDataBound" ShowHeaderWhenEmpty="True">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkHeader" runat="server" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelect" runat="server" SkinID="GridRowLabel" />
                                                <asp:HiddenField ID="hinhContainerId" runat="server" />
                                                <asp:HiddenField ID="hinhContainerNum" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtContainerNum" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblHeaderContainerNum" runat="server" SkinID="GridLink"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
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
                </td>
            </tr>
        </table>
        <asp:HiddenField ID="hinhContainerIds" runat="server" />
        <asp:HiddenField ID="hinhContainerIdsExist" runat="server" />
        <asp:HiddenField ID="hinhContainerNums" runat="server" />
        <asp:HiddenField ID="hinhContainerAllIds" runat="server" />
        <asp:HiddenField ID="hinhContainerAllNums" runat="server" />
        <asp:HiddenField ID="hinhText" runat="server" />
        <asp:HiddenField ID="hinhValue" runat="server" />
        <asp:HiddenField ID="hinhFromPage" runat="server" />
        <asp:HiddenField ID="hinhContainerGrid" runat="server" />
        <asp:HiddenField ID="hinhTotalRowCount" runat="server" />
        <asp:HiddenField ID="hinhctlCTN" runat="server" />
    </form>
</body>
</html>

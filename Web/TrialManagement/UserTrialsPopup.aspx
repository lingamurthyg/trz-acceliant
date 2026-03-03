<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserTrialsPopup.aspx.cs" Inherits="Acceliant.TrialManagement.UserTrialsPopup" %>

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
        $(".dyn-color").css("background-color", "<%=strColor%>");
        $(".dyn-fore-color").css("color", "<%=strColor%>");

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
    function HeaderClick(chkHeader, dbgUserTrialsList) {
        //Get target base & child control.
        document.getElementById('hinhTrialIds').value = '';
        document.getElementById('hinhTrialNames').value = '';
        var SecIds = document.getElementById('hinhTrialIds').value;
        var SecNames = document.getElementById('hinhTrialNames').value;
        var grid = document.getElementById(dbgUserTrialsList);
        TotalChkBx = parseInt(grid.rows.length) - 1;
        var CheckBox = document.getElementById(chkHeader);
        var TargetChildControl = "chkSelect";
        var cell;
        var cell1;
        var SecId;
        var SecName;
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
                        UpdateSec(cell.childNodes[j].value, cell1.innerText, CheckBox.checked);
                    }
                }
            }
        }
        //Reset Counter
        Counter = CheckBox.checked ? TotalChkBx : 0;
    }
    function UpdateSec(SecId, SecName, objChecked) {
        var SecIds = document.getElementById('hinhTrialIds').value;
        var SecNames = document.getElementById('hinhTrialNames').value;
        var SecIdToRemove = SecId + ',';
        var SecNameToRemove = SecName + ',';
        if (document.getElementById('hinhTrialNames').value != ' ') {
            if (objChecked) {
                lPosition = document.getElementById('hinhTrialNames').value.search(SecName);
                if (lPosition == -1) {
                    document.getElementById('hinhTrialIds').value = document.getElementById("hinhTrialIds").value + SecId + ',';
                    document.getElementById('hinhTrialNames').value = document.getElementById("hinhTrialNames").value + SecName + ',';
                }
            }
            else {
                document.getElementById('hinhTrialIds').value = SecIds.replace(SecIdToRemove, '');
                document.getElementById('hinhTrialNames').value = SecNames.replace(SecNameToRemove, '');
            }
        }
        ShowAssignedTrials();
    }

    function ChildClick(chkSelect, HCheckBox, dbgUserTrialsList) {
        var TargetBaseControl = document.getElementById(dbgUserTrialsList);
        TotalChkBx = parseInt(TargetBaseControl.rows.length) - 1;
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
    function AddOptSections(SecId, SecName, objSelect, objChkHeader, dbgUserTrialsList) {
        var arrSecId;
        var arrSecName;
        var lPosition = -1;
        var SecIdToRemove = SecId;
        var SecNameToRemove = SecName;
        var SecIds = document.getElementById('hinhTrialIds').value;
        var SecNames = document.getElementById('hinhTrialNames').value;
        if (document.getElementById('hinhTrialNames').value != ' ') {
            if (document.getElementById(objSelect).checked) {                
                lPosition = document.getElementById('hinhTrialNames').value.search(SecName);
                document.getElementById('hinhTrialIds').value = document.getElementById("hinhTrialIds").value + SecId + ',';
                document.getElementById('hinhTrialNames').value = document.getElementById("hinhTrialNames").value + SecName + ',';
            }
            else {

                var lstrSectionName = SecNames.split(",");
                var lstrSectionIds = SecIds.split(",");
                var lstrSection = "";
                var lstrSectionId = "";
                var i;
                for (i = 0; i < lstrSectionName.length; i++) {
                    if (Trim(lstrSectionName[i]) != Trim(SecNameToRemove)) {
                        lstrSection = lstrSection + lstrSectionName[i] + ",";
                    }
                }
                for (i = 0; i < lstrSectionIds.length; i++) {
                    if (Trim(lstrSectionIds[i]) != Trim(SecIdToRemove)) {
                        lstrSectionId = lstrSectionId + lstrSectionIds[i] + ",";
                    }
                }
                if (lstrSection != '') {
                    lstrSection = lstrSection.substr(0, lstrSection.length - 1);
                    lstrSectionId = lstrSectionId.substr(0, lstrSectionId.length - 1);
                }
                document.getElementById('hinhTrialIds').value = lstrSectionId;
                document.getElementById('hinhTrialNames').value = lstrSection;
            }
        }
        ChildClick(objSelect, objChkHeader, dbgUserTrialsList);
        ShowAssignedTrials();
    }

    function ShowAssignedTrials() {
        var strSec;
        var strSecIds;
        strSecNames = document.getElementById('hinhTrialNames').value;
        strSecIds = document.getElementById('hinhTrialIds').value;
        if (strSecIds == "")
            strSecNames = "";

        if (strSecNames != '') {
            document.getElementById("divSec").style.display = 'block';
            strSecNames = strSecNames.substr(0, strSecNames.length - 1);
            strSecIds = strSecIds.substr(0, strSecIds.length - 1);
            document.getElementById('divSelectedSections').innerHTML = strSecNames + "<br />";
        }
        else
            document.getElementById("divSec").style.display = 'none';
    }

    function fnAdd(MsgAdd) {
        var strTrialNames = "";
        var strTrialIds = "";
        var txtField = "";
        var valueField = "";
        var saveButton = "";
        var Sequence;
        var strFromPage;
        var strTrialList="";
        txtField = document.getElementById('hinhText').value;
        valueField = document.getElementById('hinhValue').value;
        strTrialNames = document.getElementById('hinhTrialNames').value;
        var strTrialIdsExist = document.getElementById('hinhTrialIdsExist').value;
        strTrialIdsExist = strTrialIdsExist.replace(/(^[,\s]+)|([,\s]+$)/g, '');
        strTrialIds = document.getElementById('hinhTrialIds').value;
        strFromPage = document.getElementById('hinhFromPage').value;
        saveButton = document.getElementById('hinhSaveButton').value;       
        strTrialList = document.getElementById('hinhTrialList').value;

        if (strTrialIds == "") {
            alert(MsgAdd);
            return false;
        }
        if (document.getElementById('hinhTrialIds').value != ' ') {
            strTrialNames = strTrialNames.substr(0, strTrialNames.length - 1);
            strTrialIds = strTrialIds.substr(0, strTrialIds.length - 1);
        }
        parent.document.getElementById(txtField).value = strTrialNames;
      //  parent.document.getElementById(strTrialList).value = strTrialNames;
        parent.document.getElementById(valueField).value = strTrialIds;      
        ClosePopup();
        return false;
    }

    function fnClose(MsgCancel) {
        var strTrialNames;
        var strTrialIds;
        var txtField;
        var valueField;
        var valCancel;
        txtField = document.getElementById('hinhText').value;
        valueField = document.getElementById('hinhValue').value;
        strTrialNames = document.getElementById('hinhTrialNames').value;
        strTrialIds = document.getElementById('hinhTrialIds').value;
        if (strTrialIds != '') {
            if (confirm(MsgCancel)) {
                ClosePopup();
            }
        }
        else {
            ClosePopup();
        }
        return false;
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
    onload="javascript:ShowAssignedTrials();">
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
                                <div id="divSec" style="display: none">
                                    <fieldset class="table_border">
                                        <legend>
                                            <asp:Label ID="lblSelectedTrials" runat="server"></asp:Label></legend>
                                        <div id="divSelectedSections">
                                        </div>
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
                                <asp:GridView ID="dbgUserTrialsList" runat="server" SkinID="RegularGridView" Width="100%"
                                    OnRowDataBound="dbgUserTrialsPopupList_RowDataBound" ShowHeaderWhenEmpty="True">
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
                                                <asp:HiddenField ID="hinhTrialID" runat="server" />
                                                <asp:HiddenField ID="hinhTrialName" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtTrialName" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblHeaderTrialName" runat="server" SkinID="GridLink"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblTrialName" runat="server" SkinID="GridRowLabel"></asp:Label>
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
        <asp:HiddenField ID="hinhTrialIds" runat="server" />
         <asp:HiddenField ID="hinhTrialIdsExist" runat="server" />
        <asp:HiddenField ID="hinhTrialNames" runat="server" />
        <asp:HiddenField ID="hinhText" runat="server" />
        <asp:HiddenField ID="hinhValue" runat="server" />
        <asp:HiddenField ID="hinhFromPage" runat="server" />
        <asp:HiddenField ID="hinhSaveButton" runat="server" />
        <asp:HiddenField ID="hinhTrialList" runat="server" />
    </form>
</body>
</html>

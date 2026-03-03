<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SectionListPopup.aspx.cs" Inherits="Acceliant.Roles.SectionListPopup" %>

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
    function HeaderClick(chkHeader, dbgSectionList) {
        //Get target base & child control.
      //  document.getElementById('hinhSectionIds').value = '';
      //  document.getElementById('hinhSectionNames').value = '';
        var SecIds = document.getElementById('hinhSectionIds').value;
        var SecNames = document.getElementById('hinhSectionNames').value;
        var grid = document.getElementById(dbgSectionList);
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
        var SecIds = document.getElementById('hinhSectionIds').value;
        var SecNames = document.getElementById('hinhSectionNames').value;
        var SecIdToRemove = SecId + ',';
        var SecNameToRemove = SecName + ',';
        if (document.getElementById('hinhSectionNames').value != ' ') {
            if (objChecked) {
                lPosition = document.getElementById('hinhSectionNames').value.search(SecName);
                if (lPosition == -1) {
                    document.getElementById('hinhSectionIds').value = document.getElementById("hinhSectionIds").value + SecId + ',';
                    document.getElementById('hinhSectionNames').value = document.getElementById("hinhSectionNames").value + SecName + ',';
                }
            }
            else {
                document.getElementById('hinhSectionIds').value = SecIds.replace(SecIdToRemove, '');
                document.getElementById('hinhSectionNames').value = SecNames.replace(SecNameToRemove, '');
            }
        }
        ShowAssignedSections();
    }

    function ChildClick(chkSelect, HCheckBox, dbgSectionList) {
        var TargetBaseControl = document.getElementById(dbgSectionList);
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
    function AddSections(SecId, SecName, objSelect, objChkHeader, dbgSectionList) {
        var arrSecId;
        var arrSecName;
        var lPosition = -1;
        var SecIdToRemove = SecId;
        var SecNameToRemove = SecName;
        var SecIds = document.getElementById('hinhSectionIds').value;
        var SecNames = document.getElementById('hinhSectionNames').value;
        if (document.getElementById('hinhSectionNames').value != ' ') {
            if (document.getElementById(objSelect).checked) {
                lPosition = document.getElementById('hinhSectionNames').value.search(SecName);
                document.getElementById('hinhSectionIds').value = document.getElementById("hinhSectionIds").value + SecId + ',';
                document.getElementById('hinhSectionNames').value = document.getElementById("hinhSectionNames").value + SecName + ',';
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
                document.getElementById('hinhSectionIds').value = lstrSectionId;
                document.getElementById('hinhSectionNames').value = lstrSection;
            }
        }
        ChildClick(objSelect, objChkHeader, dbgSectionList);
        ShowAssignedSections();
    }

    function ShowAssignedSections() {
        var strSec;
        var strSecIds;
        strSecNames = document.getElementById('hinhSectionNames').value;
        strSecIds = document.getElementById('hinhSectionIds').value;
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
        var strSectionNames = "";
        var strSectionIds = "";
        var txtField = "";
        var valueField = "";
        var saveButton = "";
        var Sequence;
        var strFromPage;
        var strSectionList = "";
        txtField = document.getElementById('hinhText').value;
        valueField = document.getElementById('hinhValue').value;
        strSectionNames = document.getElementById('hinhSectionNames').value;
        var strSectionIdsExist = document.getElementById('hinhSectionIdsExist').value;
        strSectionIdsExist = strSectionIdsExist.replace(/(^[,\s]+)|([,\s]+$)/g, '');
        strSectionIds = document.getElementById('hinhSectionIds').value;
        strFromPage = document.getElementById('hinhFromPage').value;
        saveButton = document.getElementById('hinhSaveButton').value;
        strSectionList = document.getElementById('hinhSectionList').value;

        if (strSectionIds == "") {
            alert(MsgAdd);
            return false;
        }
        if (document.getElementById('hinhSectionIds').value != ' ') {
            strSectionNames = strSectionNames.substr(0, strSectionNames.length - 1);
            strSectionIds = strSectionIds.substr(0, strSectionIds.length - 1);
        }
        parent.document.getElementById(txtField).innerText = strSectionNames;
        //  parent.document.getElementById(strSectionList).value = strSectionNames;
        parent.document.getElementById(valueField).value = strSectionIds;
        ClosePopup();
        return false;
    }

    function fnClose(MsgCancel) {
        var strSectionNames;
        var strSectionIds;
        var txtField;
        var valueField;
        var valCancel;
        txtField = document.getElementById('hinhText').value;
        valueField = document.getElementById('hinhValue').value;
        strSectionNames = document.getElementById('hinhSectionNames').value;
        strSectionIds = document.getElementById('hinhSectionIds').value;
        if (strSectionIds != '') {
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

<body onload="javascript:ShowAssignedSections();">
    <form id="hfrmAddressBook" runat="server">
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
                                            <asp:Label ID="lblSectionListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                            <asp:Label ID="lblSelectedSections" runat="server"></asp:Label></legend>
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
                                <table cellpadding="1" cellspacing="2">
                                    <tr>
                                        <td>
                                            <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                            <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                            <asp:Button ID="cmdAdd" runat="server" />
                                            <asp:Button ID="cmdClose" runat="server" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="height: 3px;">
                            <td></td>
                        </tr>
                        <tr>
                            <td valign="top" align="center" colspan="2">
                                <asp:GridView ID="dbgSectionList" runat="server" Width="100%" SkinID="RegularGridView"
                                    OnRowDataBound="dbgSectionList_RowDataBound" ShowHeaderWhenEmpty="True" AllowSorting="True" OnSorting="SortGrid">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkHeader" runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelect" runat="server" />
                                                <asp:HiddenField ID="hinhSectionId" runat="server" />
                                                <asp:HiddenField ID="hinhSectionName" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle Width="3%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="SECTIONNAME">
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtSearchSection" runat="server" SkinID="GridHeaderText"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left" valign="baseline">
                                                            <asp:LinkButton ID="lnkSectionNameHeader" runat="server" SkinID="GridHeaderLink"
                                                                CommandName="Sort" CommandArgument="SECTIONNAME"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblSectionName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="30%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <div class="table_footer"></div>
                            </td>
                        </tr>
                        <tr style="height: 30px;">
                            <td valign="middle" colspan="2">
                                <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td align="left" valign="middle">
                                            <asp:Label ID="lblWildcardSearch" runat="server" SkinID="Note"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <asp:HiddenField ID="hinhSectionIds" runat="server" />
        <asp:HiddenField ID="hinhSectionIdsExist" runat="server" />
        <asp:HiddenField ID="hinhSectionNames" runat="server" />
        <asp:HiddenField ID="hinhText" runat="server" />
        <asp:HiddenField ID="hinhValue" runat="server" />
        <asp:HiddenField ID="hinhRowCount" runat="server" />
        <asp:HiddenField ID="hinhSelectionMode" runat="server" />
        <asp:HiddenField ID="hinhValueLoadType" runat="server" />
        <asp:HiddenField ID="hinhFromPage" runat="server" />
        <asp:HiddenField ID="hinhSaveButton" runat="server" />
        <asp:HiddenField ID="hinhSectionList" runat="server" />
        <!-- Bootstrap -->
        <script src="../btstrp/vendors/bootstrap/dist/js/bootstrap.min.js"></script>
        <!-- Custom Theme Scripts -->
        <script src="../btstrp/build/js/custom.js"></script>
    </form>
</body>
</html>

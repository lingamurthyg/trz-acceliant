<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OptionalSectionList.aspx.cs" Inherits="Acceliant.Sites.OptionalSectionList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
<script language="javascript" type="text/javascript">
    var TotalChkBx = 0;
    var Counter = 0;
    function HeaderClick(chkHeader, dbgOptionalSectionList) {

        //Get target base & child control.
        var SecIds = document.getElementById('hinhSecIds').value;
        var SecNames = document.getElementById('hinhSecNames').value;
        var grid = document.getElementById(dbgOptionalSectionList);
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
        var SecIds = document.getElementById('hinhSecIds').value;
        var SecNames = document.getElementById('hinhSecNames').value;
        var SecIdToRemove = SecId + ',';
        var SecNameToRemove = SecName + ',';
        if (document.getElementById('hinhSecNames').value != ' ') {
            if (objChecked) {
                lPosition = document.getElementById('hinhSecNames').value.search(SecName);
                if (lPosition == -1) {
                    document.getElementById('hinhSecIds').value = document.getElementById("hinhSecIds").value + SecId + ',';
                    document.getElementById('hinhSecNames').value = document.getElementById("hinhSecNames").value + SecName + ',';
                }
            }
            else {
                document.getElementById('hinhSecIds').value = SecIds.replace(SecIdToRemove, '');
                document.getElementById('hinhSecNames').value = SecNames.replace(SecNameToRemove, '');
            }
        }
        ShowAssignedSections();
    }

    function ChildClick(chkSelect, HCheckBox, dbgOptionalSectionList) {
        var TargetBaseControl = document.getElementById(dbgOptionalSectionList);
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
    function AddOptSections(SecId, SecName, objSelect, objChkHeader, dbgOptionalSectionList) {
        var arrSecId;
        var arrSecName;
        var lPosition = -1;
        var SecIdToRemove = SecId + ',';
        var SecNameToRemove = SecName + ',';
        var SecIds = document.getElementById('hinhSecIds').value;
        var SecNames = document.getElementById('hinhSecNames').value;
        if (document.getElementById('hinhSecNames').value != ' ') {
            if (document.getElementById(objSelect).checked) {
                lPosition = document.getElementById('hinhSecNames').value.search(SecName);
                if (lPosition == -1) {
                    document.getElementById('hinhSecIds').value = document.getElementById("hinhSecIds").value + SecId + ',';
                    document.getElementById('hinhSecNames').value = document.getElementById("hinhSecNames").value + SecName + ',';
                }
            }
            else {
                document.getElementById('hinhSecIds').value = SecIds.replace(SecIdToRemove, '');
                document.getElementById('hinhSecNames').value = SecNames.replace(SecNameToRemove, '');
            }
        }
        ChildClick(objSelect, objChkHeader, dbgOptionalSectionList);
        ShowAssignedSections();
    }
    function ShowAssignedSections() {
        var strSec;
        var strSecIds;
        strSecNames = document.getElementById('hinhSecNames').value;
        strSecIds = document.getElementById('hinhSecIds').value;
        if (document.getElementById('hinhSecNames').value != '') {
            document.getElementById("divSec").style.display = 'block';
            strSecNames = strSecNames.substr(0, strSecNames.length - 1);
            strSecIds = strSecIds.substr(0, strSecIds.length - 1);
            document.getElementById('divSelectedSections').innerHTML = strSecNames + "<br />";
        }
        else
            document.getElementById("divSec").style.display = 'none';
    }
    function fnAdd() {
        var strSectionNames;
        var strSectionIds;
        var txtField;
        var valueField;
        txtField = document.getElementById('hinhText').value;
        valueField = document.getElementById('hinhValue').value;
        strSectionNames = document.getElementById('hinhSecNames').value;
        strSectionIds = document.getElementById('hinhSecIds').value;
        if (document.getElementById('hinhSecIds').value != ' ') {
            strSectionNames = strSectionNames.substr(0, strSectionNames.length - 1);
            strSectionIds = strSectionIds.substr(0, strSectionIds.length - 1);
        }
        parent.document.getElementById(txtField).value = strSectionNames;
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
        strSectionNames = document.getElementById('hinhSecNames').value;
        strSectionIds = document.getElementById('hinhSecIds').value;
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
</script>

<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px"
    onload="javascript:ShowAssignedSections();">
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
                                <asp:GridView ID="dbgOptionalSectionList" runat="server" SkinID="RegularGridView" Width="100%"
                                    OnRowDataBound="dbgOptionalSectionList_RowDataBound" ShowHeaderWhenEmpty="True">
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
                                                <asp:HiddenField ID="hinhSectionID" runat="server" />
                                                <asp:HiddenField ID="hinhSectionName" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtsectionname" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblHeaderSecName" runat="server" SkinID="GridLink"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblSecName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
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
                                                            <asp:Label ID="lblHeaderSecLabel" runat="server" SkinID="GridLink"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblSecLabel" runat="server" SkinID="GridRowLabel"></asp:Label>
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
        <asp:HiddenField ID="hinhSecIds" runat="server" />
        <asp:HiddenField ID="hinhSecNames" runat="server" />
        <asp:HiddenField ID="hinhText" runat="server" />
        <asp:HiddenField ID="hinhValue" runat="server" />
        <asp:HiddenField ID="hinhFromPage" runat="server" />
        <asp:HiddenField ID="hinhSecIdsExist" runat="server" />
        <asp:HiddenField ID="hinhSaveButton" runat="server" />

    </form>
</body>
</html>

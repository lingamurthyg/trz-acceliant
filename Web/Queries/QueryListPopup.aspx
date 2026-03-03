<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QueryListPopup.aspx.cs" Inherits="Acceliant.Queries.QueryListPopup" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<!DOCTYPE html>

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
    var Counter = '<%=intChecked%>';
    function HeaderClick(chkHeader, dbgQueryList) {
        //Get target base & child control.
        var QueryIds = document.getElementById('hinhQueryIds').value;
        var QueryIdentifiers = document.getElementById('hinhQueryIdentifiers').value;
        var grid = document.getElementById(dbgQueryList);
        TotalChkBx = parseInt(grid.rows.length) - 1;
        var CheckBox = document.getElementById(chkHeader);
        var TargetChildControl = "chkQueryID";
        var cell;
        var cell1;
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
                        UpdateQuery(cell.childNodes[j].value, cell1.innerText, CheckBox.checked);
                    }
                }
            }
        }
        if (document.getElementById(chkHeader).checked == false) {
            document.getElementById('divSelectedQueries').innerHTML = '';
            document.getElementById('hinhQueryIds').value = '';
            document.getElementById('hinhQueryIdentifiers').value = '';
        }
        //Reset Counter
        Counter = CheckBox.checked ? TotalChkBx : 0;
    }

    function chkBoxSelection(chkdValue) {
        var chkdQuery = chkdValue.split(",");
        var gv = document.getElementById("<%=dbgQueryList.ClientID %>");
        var gvRowCount = gv.rows.length;
        var rwIndex = 1;
        for (rwIndex; rwIndex <= gvRowCount - 1; rwIndex++) {
            if (chkdQuery.length > 0) {
                for (i = 0; i < chkdQuery.length - 1; ++i) {
                    if (chkdQuery[i] == gv.rows[rwIndex].cells[2].childNodes[1].innerHTML) {
                        gv.rows[rwIndex].cells[0].childNodes[1].checked = true;
                    }
                }
            }
        }
    }

    function firstTimeAssignQuery() {
        if (document.getElementById('hinhValueLoadType').value == "OnLoad") {
            document.getElementById('hinhValueLoadType').value = 'Inside';
        }
        var HeaderCheckBox = document.getElementById('<%=strHeaderCheckBoxName%>');
        var ChildCheckCount = 0;
        var QueryIds = document.getElementById('hinhQueryIds').value;
        var QueryIdentifiers = document.getElementById('hinhQueryIdentifiers').value;
        var dbgQueryList = '<%=dbgQueryList.ClientID%>'
            var grid = document.getElementById(dbgQueryList);
            TotalChkBx = parseInt(grid.rows.length) - 1;
            var TargetChildControl = "chkQueryID";
            var QueryId;
            var QueryIdentifier;
            var lPosition = -1;
            var ChildCheckBox;
            var lUserIdCheck = -1;
            chkBoxSelection(document.getElementById('hinhQueryIds').value);
            var SelectedMode = document.getElementById('hinhSelectionMode').value;
            if (SelectedMode != "S") {
                if (ChildCheckCount < TotalChkBx)
                    HeaderCheckBox.checked = false;
                else if (ChildCheckCount == TotalChkBx)
                    HeaderCheckBox.checked = true;
            }
            Counter = ChildCheckCount;
        }

        function UpdateQuery(QueryId, QueryIdentifier, objChecked) {
            var QueryIds = document.getElementById('hinhQueryIds').value;
            var QueryIdentifiers = document.getElementById('hinhQueryIdentifiers').value;
            var QueryIdToRemove = QueryId + ',';
            var QueryIdentifierToRemove = QueryIdentifier + ',';
            if (document.getElementById('hinhQueryIds').value != ' ') {
                if (objChecked) {
                    lPosition = document.getElementById('hinhQueryIds').value.search(QueryId);
                    if (lPosition == -1) {
                        document.getElementById('hinhQueryIds').value = document.getElementById("hinhQueryIds").value + QueryId + ',';
                        document.getElementById('hinhQueryIdentifiers').value = document.getElementById("hinhQueryIdentifiers").value + QueryIdentifier + ',';
                    }
                }
                else {
                    document.getElementById('hinhQueryIds').value = QueryIds.replace(QueryIdToRemove, '');
                    document.getElementById('hinhQueryIdentifiers').value = QueryIdentifiers.replace(QueryIdToRemove, '');
                }
            }
            ShowAssignedQueries();
        }

        function ChildClick(chkQueryID, HCheckBox, dbgQueryList) {
            var TargetBaseControl = document.getElementById(dbgQueryList);
            TotalChkBx = parseInt(TargetBaseControl.rows.length) - 1;
            //get target control.
            var HeaderCheckBox = document.getElementById(HCheckBox);
            var CheckBox = document.getElementById(chkQueryID);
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

        function AddQueryID(QueryId, QueryIdentifier, objSelect, objChkHeader, dbgQueryList) {
            var arrQueryId;
            var arrQueryIdentifier;
            var QueryIdToRemove = QueryId + ',';
            var QueryIdentifierToRemove = QueryIdentifier + ',';
            var QueryIds = document.getElementById('hinhQueryIds').value;
            var QueryIdentifiers = document.getElementById('hinhQueryIdentifiers').value;
            if (document.getElementById('hinhQueryIds').value != ' ') {
                if (document.getElementById(objSelect).checked) {
                    document.getElementById('hinhQueryIds').value = document.getElementById("hinhQueryIds").value + QueryId + ',';
                    document.getElementById('hinhQueryIdentifiers').value = document.getElementById("hinhQueryIdentifiers").value + QueryIdentifier + ',';
                }
                else {
                    document.getElementById('hinhQueryIds').value = QueryIds.replace(QueryIdToRemove, '');
                    document.getElementById('hinhQueryIdentifiers').value = QueryIdentifiers.replace(QueryIdToRemove, '');
                }
            }
            ChildClick(objSelect, objChkHeader, dbgQueryList);
            ShowAssignedQueries();
        }
        function ShowAssignedQueries() {
            var strQueries;
            var strQueryIds;
            var txtField;
            var valueField;
            var Type;
            txtField = document.getElementById('hinhText').value;
            valueField = document.getElementById('hinhValue').value;
            Type = document.getElementById('hinhValueLoadType').value;
            var SelectedMode = document.getElementById('hinhSelectionMode').value;
            if (SelectedMode != "S") {
                if (Type == "OnLoad") {
                    strQueries = parent.document.getElementById(txtField).value;
                    strQueryIds = parent.document.getElementById(valueField).value;
                    strQueryIds = strQueries;
                    if (strQueryIds.length > 0) {
                        if (strQueryIds.substr(strQueryIds.length - 1, 1) != ',') {
                            strQueryIds = strQueryIds + ",";
                            strQueries = strQueryIds;
                        }
                    }
                    document.getElementById('hinhQueryIds').value = strQueryIds;
                    document.getElementById('hinhQueryIdentifiers').value = strQueries;
                }
                else {
                    strQueries = rtrim(document.getElementById('hinhQueryIdentifiers').value);
                    strQueryIds = rtrim(document.getElementById('hinhQueryIds').value);
                }

                if (document.getElementById('hinhQueryIds').value != ' ') {
                    //document.getElementById("divQueries").style.visibility = 'visible';
                    document.getElementById("divQueries").style.display = 'block';
                    if (strQueries.substr(strQueries.length - 1, 1) == ',') {
                        strQueries = strQueries.substr(0, strQueries.length - 1);
                        strQueryIds = strQueryIds.substr(0, strQueryIds.length - 1);
                    }
                    document.getElementById('divSelectedQueries').innerHTML = strQueryIds + "<br />";
                }
                else {
                    //document.getElementById("divQueries").style.visibility = 'hidden';
                    document.getElementById("divQueries").style.display = 'none';
                }
            }
            else {
                document.getElementById("divQueries").style.display = 'none';
            }
            if (document.getElementById('hinhValueLoadType').value == "OnLoad") {
                firstTimeAssignQuery();
            }
        }

        function SelectSingleQuery(rdbtnid, LoginID, QueryIdentifier) {
            var rdBtn = document.getElementById(rdbtnid);
            var rdBtnList = document.getElementsByTagName("input");
            for (i = 0; i < rdBtnList.length; i++) {
                if (rdBtnList[i].type == "radio" && rdBtnList[i].id != rdBtn.id) {
                    rdBtnList[i].checked = false;
                }
            }

            document.getElementById('hinhQueryIds').value = LoginID + ',';
            document.getElementById('hinhQueryIdentifiers').value = QueryIdentifier + ',';
            document.getElementById('hinhSelectionMode').value = 'S';
            document.getElementById("divQueries").style.display = 'none';
            document.getElementById('divSelectedQueries').innerHTML = "";
        }

        function fnAdd(strMsgNoQuery) {

            var strQueries;
            var strQueryIds;
            var txtField;
            var valueField;

            var saveButton;
            var strQueryIdsExist;

            txtField = document.getElementById('hinhText').value;
            valueField = document.getElementById('hinhValue').value;
            strQueries = rtrim(document.getElementById('hinhQueryIdentifiers').value);
            strQueryIds = rtrim(document.getElementById('hinhQueryIds').value);
            saveButton = document.getElementById('hinhSaveButton').value;
            strQueryIdsExist = document.getElementById('hinhQueryIdsExist').value;

            if (strQueryIds != '') {
                //strQueries = strQueries.substr(0, strQueries.length - 1);
                strQueryIds = strQueryIds.substr(0, strQueryIds.length - 1);
            }
            else {
                alert(strMsgNoQuery);
                return false;
            }
            parent.document.getElementById(txtField).value = strQueryIds;
            parent.document.getElementById(valueField).value = strQueryIds;
            ClosePopup();
            return false;
        }
        function trim(s) {
            return rtrim(ltrim(s));
        }

        function ltrim(s) {
            var l = 0;
            while (l < s.length && s[l] == ' ')
            { l++; }
            return s.substring(l, s.length);
        }

        function rtrim(s) {
            var r = s.length - 1;
            while (r > 0 && s[r] == ' ')
            { r -= 1; }
            return s.substring(0, r + 1);
        }


        function fnClose(MsgCancel) {
            var strQueries;
            var strQueryIds;
            var txtField;
            var valueField;
            var valCancel;
            txtField = document.getElementById('hinhText').value;
            valueField = document.getElementById('hinhValue').value;
            strQueries = document.getElementById('hinhQueryIdentifiers').value;
            strQueryIds = document.getElementById('hinhQueryIds').value;
            if (strQueryIds != '') {
                if (confirm(MsgCancel)) {
                    //window.opener.document.getElementById(txtField).value = '';
                    //window.opener.document.getElementById(valueField).value = '';
                    ClosePopup();
                }
            }
            else
                ClosePopup();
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
    onload="javascript:ShowAssignedQueries();">
    <form id="frmSelectOperations" runat="server">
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
                                <div id="divQueries" style="display: none; width:100%">
                                    <fieldset class="table_border">
                                        <legend>
                                            <asp:Label ID="lblSelectedQueries" runat="server"></asp:Label></legend>
                                        <div id="divSelectedQueries" style="word-break: break-all;height: 50px;overflow-y: auto;">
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
                            <td valign="top" align="center">
                                <asp:GridView ID="dbgQueryList" runat="server" SkinID="RegularGridView" Width="100%"
                                    OnRowDataBound="dbgQueryList_RowDataBound" ShowHeaderWhenEmpty="True">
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
                                                <asp:CheckBox ID="chkQueryID" SkinID="GridRowLabel" runat="server" />
                                                <asp:RadioButton ID="rbQueryID" runat="server" />
                                                <asp:HiddenField ID="hinhQueryID" runat="server" />
                                                <asp:HiddenField ID="hinhRuleName" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtQueryID" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblHeaderQueryID" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblQueryID" SkinID="GridRowLabel" runat="server"></asp:Label>
                                                <asp:HiddenField ID="hinhQueryIDentifier" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtRuleName" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblHeaderRuleName" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblRuleName" SkinID="GridRowLabel" runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div class="table_footer">
                                </div>
                            </td>
                        </tr>
                        <tr style="height: 40px;">
                            <td valign="middle">
                                <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                    <tr valign="middle">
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
        <asp:HiddenField ID="hinhSelectionMode" runat="server" />
        <asp:HiddenField ID="hinhQueryIds" runat="server" />
        <asp:HiddenField ID="hinhQueryIdentifiers" runat="server" />
        <asp:HiddenField ID="hinhText" runat="server" />
        <asp:HiddenField ID="hinhValue" runat="server" />
        <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
        <asp:HiddenField ID="hinhSaveButton" runat="server" />
        <asp:HiddenField ID="hinhQueryIdsExist" runat="server" />
        <asp:HiddenField ID="hinhValueLoadType" runat="server" />         
    </form>
</body>
</html>

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddressBook.aspx.cs" Inherits="Acceliant.Users.AddressBook" %>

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
    var Counter = '<%=intChecked%>';
        function HeaderClick(chkHeader, dbgAddressBook) {
            //Get target base & child control.
            var UserIds = document.getElementById('hinhUserIds').value;
            var UserNames = document.getElementById('hinhUserNames').value;
            var grid = document.getElementById(dbgAddressBook);
            TotalChkBx = parseInt(grid.rows.length) - 1;
            var CheckBox = document.getElementById(chkHeader);
            var TargetChildControl = "chkSelect";
            var cell;
            var cell1;
            var UserId;
            var UserName;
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
                            UpdateUser(cell.childNodes[j].value, cell1.innerText, CheckBox.checked);
                        }
                    }
                }
            }
            //Reset Counter
            Counter = CheckBox.checked ? TotalChkBx : 0;
        }

        function chkBoxSelection(chkdValue) {
            var chkdUser = chkdValue.split(",");                 
            var gv = document.getElementById("<%=dbgAddressBook.ClientID %>");
            var gvRowCount = gv.rows.length;
            var rwIndex = 1;
            for (rwIndex; rwIndex <= gvRowCount - 1; rwIndex++) {
                if (chkdUser.length > 0) {
                    for (i = 0; i < chkdUser.length - 1; ++i) {
                        if (chkdUser[i] == gv.rows[rwIndex].cells[2].childNodes[1].innerHTML) {
                            gv.rows[rwIndex].cells[0].childNodes[1].checked = true;                           
                        }
                    }
                }
            }          
        }

        function firstTimeAssignUser() {
            if (document.getElementById('hinhValueLoadType').value == "OnLoad") {
                document.getElementById('hinhValueLoadType').value = 'Inside';
            }
            var HeaderCheckBox = document.getElementById('<%=strHeaderCheckBoxName%>');
            var ChildCheckCount = 0;
            var UserIds = document.getElementById('hinhUserIds').value;
            var UserNames = document.getElementById('hinhUserNames').value;
            var dbgAddressBook = '<%=dbgAddressBook.ClientID%>'
            var grid = document.getElementById(dbgAddressBook);
            TotalChkBx = parseInt(grid.rows.length) - 1;
            var TargetChildControl = "chkSelect";
            var UserId;
            var UserName;
            var lPosition = -1;
            var ChildCheckBox;
            var lUserIdCheck = -1;          
            chkBoxSelection(document.getElementById('hinhUserIds').value);                  
            var SelectedMode = document.getElementById('hinhSelectionMode').value;
            if (SelectedMode != "S") {
                if (ChildCheckCount < TotalChkBx)
                    HeaderCheckBox.checked = false;
                else if (ChildCheckCount == TotalChkBx)
                    HeaderCheckBox.checked = true;
            }
            Counter = ChildCheckCount;
        }

        function UpdateUser(UserId, UserName, objChecked) {
            var UserIds = document.getElementById('hinhUserIds').value;
            var UserNames = document.getElementById('hinhUserNames').value;
            var UseIdToRemove = UserId + ',';
            var UserNameToRemove = UserName + ',';
            if (document.getElementById('hinhUserIds').value != ' ') {
                if (objChecked) {
                    lPosition = document.getElementById('hinhUserIds').value.search(UserId);
                    if (lPosition == -1) {
                        document.getElementById('hinhUserIds').value = document.getElementById("hinhUserIds").value + UserId + ',';
                        document.getElementById('hinhUserNames').value = document.getElementById("hinhUserNames").value + UserName + ',';
                    }
                }
                else {
                    document.getElementById('hinhUserIds').value = UserIds.replace(UseIdToRemove, '');
                    document.getElementById('hinhUserNames').value = UserNames.replace(UseIdToRemove, '');
                }
            }
            ShowAssignedUsers();
        }

        function ChildClick(chkSelect, HCheckBox, dbgAddressBook) {
            var TargetBaseControl = document.getElementById(dbgAddressBook);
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

        function AddUser(UserId, UserName, objSelect, objChkHeader, dbgAddressBook) {          
            var arrUserId;
            var arrUserName;           
            var UseIdToRemove = UserId + ',';
            var UserNameToRemove = UserName + ',';
            var UserIds = document.getElementById('hinhUserIds').value;
            var UserNames = document.getElementById('hinhUserNames').value;          
            if (document.getElementById('hinhUserIds').value != ' ') {
                if (document.getElementById(objSelect).checked) {                
                    document.getElementById('hinhUserIds').value = document.getElementById("hinhUserIds").value + UserId + ',';
                    document.getElementById('hinhUserNames').value = document.getElementById("hinhUserNames").value + UserName + ',';
                }
                else {
                    document.getElementById('hinhUserIds').value = UserIds.replace(UseIdToRemove, '');
                    document.getElementById('hinhUserNames').value = UserNames.replace(UseIdToRemove, '');
                }
            }
            ChildClick(objSelect, objChkHeader, dbgAddressBook);
            ShowAssignedUsers();
        }
        function ShowAssignedUsers() {
            var strUsers;
            var strUserIds;
            var txtField;
            var valueField;
            var Type;
            txtField = document.getElementById('hinhText').value;
            valueField = document.getElementById('hinhValue').value;
            Type = document.getElementById('hinhValueLoadType').value;
            var strFromPage = document.getElementById('hinhFromPage').value;
            var SelectedMode = document.getElementById('hinhSelectionMode').value;
            if (SelectedMode != "S") {
                if (Type == "OnLoad") {
                    if (strFromPage == "TrialList") {
                        if (document.getElementById('hinhUserIds').value == "")
                            strUsers = "";
                        else
                            strUsers = parent.document.getElementById(txtField).innerText;
                    }
                    else {
                        strUsers = parent.document.getElementById(txtField).value;
                    }
                    strUserIds = parent.document.getElementById(valueField).value;
                    strUserIds = strUsers;
                    if (strUserIds.length > 0) {
                        if (strUserIds.substr(strUserIds.length - 1, 1) != ',') {
                            strUserIds = strUserIds + ",";
                            strUsers = strUserIds;
                        }
                    }
                    document.getElementById('hinhUserIds').value = strUserIds;
                    document.getElementById('hinhUserNames').value = strUsers;
                }
                else {
                    strUsers = rtrim(document.getElementById('hinhUserNames').value);
                    strUserIds = rtrim(document.getElementById('hinhUserIds').value);
                }

                if (document.getElementById('hinhUserIds').value != ' ') {
                    //document.getElementById("divUsers").style.visibility = 'visible';
                    document.getElementById("divUsers").style.display = 'block';
                    if (strUsers.substr(strUsers.length - 1, 1) == ',') {
                        strUsers = strUsers.substr(0, strUsers.length - 1);
                        strUserIds = strUserIds.substr(0, strUserIds.length - 1);
                    }                   
                    document.getElementById('divSelectedUsers').innerHTML = strUserIds + "<br />";
                }
                else {
                    //document.getElementById("divUsers").style.visibility = 'hidden';
                    document.getElementById("divUsers").style.display = 'none';
                }
            }
            else {
                document.getElementById("divUsers").style.display = 'none';
            }
            if (document.getElementById('hinhValueLoadType').value == "OnLoad") {
                firstTimeAssignUser();
            }
        }

        function SelectSingleUser(rdbtnid, LoginID, UserName) {
            var rdBtn = document.getElementById(rdbtnid);
            var rdBtnList = document.getElementsByTagName("input");
            for (i = 0; i < rdBtnList.length; i++) {
                if (rdBtnList[i].type == "radio" && rdBtnList[i].id != rdBtn.id) {
                    rdBtnList[i].checked = false;
                }
            }

            document.getElementById('hinhUserIds').value = LoginID + ',';
            document.getElementById('hinhUserNames').value = UserName + ',';
            document.getElementById('hinhSelectionMode').value = 'S';
            document.getElementById("divUsers").style.display = 'none';
            document.getElementById('divSelectedUsers').innerHTML = "";
        }

        function fnAdd(strMsgNoUser) {

            var strUsers;
            var strUserIds;
            var txtField;
            var valueField;

            var strFromPage;
            var saveButton;
            var strUserIdsExist;

            txtField = document.getElementById('hinhText').value;
            valueField = document.getElementById('hinhValue').value;
            strUsers = rtrim(document.getElementById('hinhUserNames').value);
            strUserIds = rtrim(document.getElementById('hinhUserIds').value);
            strFromPage = document.getElementById('hinhFromPage').value;
            saveButton = document.getElementById('hinhSaveButton').value;
            strUserIdsExist = document.getElementById('hinhUserIdsExist').value;

            if (strUserIds != '') {
                //strUsers = strUsers.substr(0, strUsers.length - 1);
                strUserIds = strUserIds.substr(0, strUserIds.length - 1);
            }
            else {
                alert(strMsgNoUser);
                return false;
            }
            if (strFromPage == "TrialList") {
                parent.document.getElementById(txtField).innerText = strUserIds;
                if (strUserIdsExist != strUserIds) { parent.document.getElementById(saveButton).style.display = ''; }
                else { parent.document.getElementById(saveButton).style.display = 'none'; }
            }
            else {
                parent.document.getElementById(txtField).value = strUserIds;
            }
            parent.document.getElementById(valueField).value = strUserIds;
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
            var strUsers;
            var strUserIds;
            var txtField;
            var valueField;
            var valCancel;
            txtField = document.getElementById('hinhText').value;
            valueField = document.getElementById('hinhValue').value;
            strUsers = document.getElementById('hinhUserNames').value;
            strUserIds = document.getElementById('hinhUserIds').value;
            if (strUserIds != '') {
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
    onload="javascript:ShowAssignedUsers();">
    <form id="hfrmAddressBook" runat="server">
        <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
            <tr style="height: 30px;">
                <td>&nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td valign="bottom">
                                <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                            <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                        </td>
                                        <td valign="bottom" align="left" style="width: 27%;">
                                            <asp:Label ID="lblAddressBookHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        </td>
                                        <td valign="bottom" align="right" style="width: 70%;">
                                            <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style="height: 5px;">
                <td></td>
            </tr>
            <tr>
                <td>
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                        <tr>
                            <td>
                                <div id="divUsers" style="display: none; width: 100%;">
                                    <fieldset class="table_border">
                                        <legend>
                                            <asp:Label ID="lblSelectedUsers" runat="server" SkinID="FieldText"></asp:Label></legend>
                                        <div id="divSelectedUsers" class="field-text" style="width: 99%;">
                                        </div>
                                    </fieldset>
                                </div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style="height: 5px;">
                <td></td>
            </tr>
            <tr>
                <td>
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                        border="0">
                        <tr>
                            <td class="subheader dyn-color" align="right">
                                <table cellpadding="2" cellspacing="2">
                                    <tr>
                                        <td>
                                            <asp:Button ID="cmdShow" runat="server" OnClick="cmdShow_Click" />
                                        </td>
                                        <td>
                                            <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                        </td>
                                        <td>
                                            <asp:Button ID="cmdAdd" runat="server" />
                                        </td>
                                        <td>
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
                                <asp:GridView ID="dbgAddressBook" runat="server" Width="100%" SkinID="RegularGridView"
                                    OnRowDataBound="dbgAddressBook_RowDataBound" ShowHeaderWhenEmpty="True">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkHeader" runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelect" runat="server" />
                                                <asp:RadioButton ID="radSelect" runat="server" />
                                                <asp:HiddenField ID="hinhUserId" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle Width="3%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtSearchUser" runat="server" Width="180px"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left" valign="baseline">
                                                            <asp:Label ID="lblUserNameHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblUserName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="30%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>&#160;
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left" valign="baseline">
                                                            <asp:Label ID="lblUserIdHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblUserId" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="25%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div class="table_footer"></div>
                            </td>
                        </tr>
                        <tr style="height: 30px;">
                            <td valign="middle">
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
        <asp:HiddenField ID="hinhUserIds" runat="server" />
        <asp:HiddenField ID="hinhUserNames" runat="server" />
        <asp:HiddenField ID="hinhText" runat="server" />
        <asp:HiddenField ID="hinhValue" runat="server" />
        <asp:HiddenField ID="hinhRowCount" runat="server" />
        <asp:HiddenField ID="hinhSelectionMode" runat="server" />
        <asp:HiddenField ID="hinhValueLoadType" runat="server" />
        <asp:HiddenField ID="hinhFromPage" runat="server" />
        <asp:HiddenField ID="hinhSaveButton" runat="server" />
        <asp:HiddenField ID="hinhUserIdsExist" runat="server" />

    </form>
</body>
</html>

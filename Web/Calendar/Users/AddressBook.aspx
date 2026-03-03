<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddressBook.aspx.cs" Inherits="Acceliant.Users.AddressBook" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
    <script language="javascript" type="text/javascript">
        var TotalChkBx=0;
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
            var lPosition = -1;
            var UseIdToRemove = UserId + ',';
            var UserNameToRemove = UserName + ',';
            var UserIds = document.getElementById('hinhUserIds').value;
            var UserNames = document.getElementById('hinhUserNames').value;
            if (document.getElementById('hinhUserIds').value != ' ') {
                if (document.getElementById(objSelect).checked) {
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
            ChildClick(objSelect, objChkHeader, dbgAddressBook);
            ShowAssignedUsers();
        }
        function ShowAssignedUsers() {
            var strUsers;
            var strUserIds;
            strUsers = rtrim(document.getElementById('hinhUserNames').value);
            strUserIds = rtrim(document.getElementById('hinhUserIds').value);
            if (document.getElementById('hinhUserIds').value != '') {
                //document.getElementById("divUsers").style.visibility = 'visible';
                document.getElementById("divUsers").style.display = 'block';
                strUsers = strUsers.substr(0, strUsers.length - 1);
                strUserIds = strUserIds.substr(0, strUserIds.length - 1);
                document.getElementById('divSelectedUsers').innerHTML = strUserIds + "<br />";
            }
            else {
                //document.getElementById("divUsers").style.visibility = 'hidden';
                document.getElementById("divUsers").style.display = 'none';
            }
        }

        function fnAdd() {
            var strUsers;
            var strUserIds;
            var txtField;
            var valueField;
            txtField = document.getElementById('hinhText').value;
            valueField = document.getElementById('hinhValue').value;
            strUsers = rtrim(document.getElementById('hinhUserNames').value);
            strUserIds = rtrim(document.getElementById('hinhUserIds').value);
            if (strUserIds != '') {
                //strUsers = strUsers.substr(0, strUsers.length - 1);
                strUserIds = strUserIds.substr(0, strUserIds.length - 1);
            }
            //window.opener.document.getElementById(txtField).value = strUsers;
            window.opener.document.getElementById(txtField).value = strUserIds;
            window.opener.document.getElementById(valueField).value = strUserIds;
            window.close();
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
                if(confirm(MsgCancel))
                {
                    //window.opener.document.getElementById(txtField).value = '';
                    //window.opener.document.getElementById(valueField).value = '';
                    window.close();
                }
            }
            else
                window.close();
            return false;
        }
    </script>
<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px"
    onload="javascript:ShowAssignedUsers();">
    <form id="hfrmAddressBook" runat="server">
    <table cellspacing="0" cellpadding="0" width="100%" border="0" class="TableBorder">
        <tr>
            <td colspan="2" class="RightTableHeaderTop">
                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr style="height: 28px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);" valign="middle">
                        <td colspan="2">
                            <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                <tr>
                                    <td valign="middle" align="left" class="ImageColumnWidth">
                                        <img style="vertical-align: bottom" alt="" height="20px" src="../Images/lnb_users_n.png" />
                                    </td>
                                    <td valign="middle" style="width:45%">
                                        <asp:Label ID="lblAddressBookHeading" runat="server" SkinID="HeaderText"></asp:Label>
                                        &nbsp;<asp:Label ID="lblUsersFound" runat="server" SkinID="SubHeaderText"></asp:Label>
                                    </td>
                                    <td valign="middle" align="right" style="width:55%">
                                        <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" class="PageText">
                <div id="divUsers" style="display:none;">
                    <fieldset class="legend">
                        <legend class="Headerfont">
                            <asp:Label ID="lblSelectedUsers" runat="server"></asp:Label></legend>
                        <div id="divSelectedUsers" >
                        </div>
                    </fieldset>
                </div>
            </td>
        </tr>
        <tr style="height: 28px;" valign="middle">
            <td class="FilterTableBgColor" valign="top" colspan="2">
                <table width="100%" cellpadding="2" cellspacing="2" border="0">
                    <tr>
                        <td width="8%">
                        </td>
                        <td width="25%" align="left">
                            <asp:TextBox ID="txtSearchUser" runat="server" Width="180px"></asp:TextBox>
                        </td>
                        <td width="30%" align="left">
                            <asp:Button ID="cmdShow" runat="server" OnClick="cmdShow_Click" />
                            <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                        </td>
                        <td width="30%" align="right">
                            <asp:Button ID="cmdAdd" runat="server" />
                            <asp:Button ID="cmdClose" runat="server" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr valign="top">
            <td valign="top" colspan="2">
                <asp:GridView ID="dbgAddressBook" runat="server" Width="99%" SkinID="RegularGridView" 
                    OnRowDataBound="dbgAddressBook_RowDataBound" ShowHeaderWhenEmpty="True">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkHeader" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelect" runat="server" />
                                <asp:HiddenField ID="hinhUserId" runat="server" />
                            </ItemTemplate>
                            <HeaderStyle Width="3%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblUserName" runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="30%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblUserId" runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="25%" />
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
        <tr style="height: 28px;" valign="top">
            <td colspan="2" valign="top">
                <asp:Label ID="lblWildcardSearch" runat="server" SkinId="Note"></asp:Label>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhUserIds" runat="server" />
    <asp:HiddenField ID="hinhUserNames" runat="server" />
    <asp:HiddenField ID="hinhText" runat="server" />
    <asp:HiddenField ID="hinhValue" runat="server" />
    <asp:HiddenField ID="hinhRowCount" runat="server" />
    </form>
</body>
</html>

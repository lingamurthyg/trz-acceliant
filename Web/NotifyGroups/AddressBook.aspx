<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddressBook.aspx.cs" Inherits="Acceliant.Users.AddressBook" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script language="javascript" type="text/javascript">
        var TotalChkBx=0;
        var Counter = 0;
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
            strUsers = document.getElementById('hinhUserNames').value;
            strUserIds = document.getElementById('hinhUserIds').value;
            if (document.getElementById('hinhUserIds').value != '') {
                document.getElementById("divUsers").style.visibility = 'visible';
                strUsers = strUsers.substr(0, strUsers.length - 1);
                strUserIds = strUserIds.substr(0, strUserIds.length - 1);
                document.getElementById('divSelectedUsers').innerHTML = strUserIds + "<br />";
            }
            else
                document.getElementById("divUsers").style.visibility = 'hidden';
        }

        function fnAdd() {
            var strUsers;
            var strUserIds;
            var txtField;
            var valueField;
            txtField = document.getElementById('hinhText').value;
            valueField = document.getElementById('hinhValue').value;
            strUsers = document.getElementById('hinhUserNames').value;
            strUserIds = document.getElementById('hinhUserIds').value;
            if (document.getElementById('hinhUserIds').value != ' ') {
                strUsers = strUsers.substr(0, strUsers.length - 1);
                strUserIds = strUserIds.substr(0, strUserIds.length - 1);
            }
            //window.opener.document.getElementById(txtField).value = strUsers;
            window.opener.document.getElementById(txtField).value = strUserIds;
            window.opener.document.getElementById(valueField).value = strUserIds;
            window.close();
            return false;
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
            if (strUserIds != ' ') {
                if(confirm(MsgCancel))
                {
                    window.opener.document.getElementById(txtField).value = '';
                    window.opener.document.getElementById(valueField).value = '';
                    window.close();
                }
            }
            return false;
        }
    </script>
</head>
<body leftmargin="0" topmargin="0" rightmargin="0" bottommargin="0" onload="javascript:ShowAssignedUsers();">
<form id="hfrmAddressBook" runat="server">
<table cellspacing="0" cellpadding="3" width="100%" border="0">
				<tr class="TableHeader">
					<td valign="middle" colspan="2">
							<asp:label id="lblAddressBookHeading" runat="server" SkinID="PageHeaderLabel"></asp:label>
                    </td>
				</tr>
				<tr>
					<td valign="top" colspan="2">
                    <div id="divUsers" style="overflow: auto" class="labelfont">
                        <fieldset class="legend"> 
                            <legend class="Headerfont">
                                <asp:Label ID="lblSelectedUsers" runat="server"></asp:Label></legend>
                                    <div id="divSelectedUsers" style="overflow: auto" class="labelfont">
                                    </div>
                        </fieldset>
                     </div>
                    </td>
				</tr>
				<tr>
					<td class="trBgcolorFontWhite" valign="top" colSpan="2">
                    <table width="30%" cellpadding="2" cellspacing="2" border="0">
                    <tr>
                    <td>
                        <asp:textbox id="txtSearchUser" runat="server" Width="200px"></asp:textbox>
                    </td>
                    <td>
                        <asp:Button ID="cmdShow" runat="server" onclick="cmdShow_Click" />
                    </td>
                    <td>
                        <asp:Button ID="cmdReset" runat="server" onclick="cmdReset_Click" />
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
				<tr>
					<td valign="top" colspan="2" align="right" class="TableHeaderfont">
                    <ctlPaging:CustomPaging id="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
					</td>
                </tr>
				<tr>
					<td valign="top" colspan="2">
		            <asp:GridView ID="dbgAddressBook" runat="server" AutoGenerateColumns="False" 
                    Width="60%" SkinID="RegularGridView" onrowdatabound="dbgAddressBook_RowDataBound">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkHeader" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelect" runat="server" />
                                <asp:HiddenField ID="hinhUserId" runat="server" />
                            </ItemTemplate>
                            <HeaderStyle Width="6%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblUserId" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblUserName" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    </asp:GridView>
                    </td>
				</tr>
				<tr>
					<td class="trBgcolorFontWhite" colspan="2" height="0">
						<table cellspacing="0" cellpadding="2" width="100%" border="0">
							<tr valign="top">
								<td class="trBgcolorFontWhite" style="width: 486px" colspan="3"></TD>
							</tr>
							<tr valign="top">
								<td class="mand" style="WIDTH: 476px" width="476" colspan="3" >
                                    <asp:Label ID="lblWildcardSearch" runat="server" SkinID="Mandatory"></asp:Label>
								</td>
								<td class="trBgcolorFontWhite" align="left">
                                <a href="#top"><img border="0" src="\Images\icon_back2top.gif" /></a>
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
    </form>
</body>
</html>

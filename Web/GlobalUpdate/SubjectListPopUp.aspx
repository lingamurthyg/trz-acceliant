<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SubjectListPopUp.aspx.cs" Inherits="Acceliant.GlobalUpdate.SubjectListPopUp" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
    <script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
    <script language="javascript" type="text/javascript">
        var TotalChkBx=0;
        var Counter = '<%=intChecked%>';
        function HeaderClick(chkHeader, dbgList) {
            //Get target base & child control.
            var UserIds = document.getElementById('hinhCrfobjectIds').value;
            var UserSubjects = document.getElementById('hinhUserSubjects').value;
            var grid = document.getElementById(dbgList);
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

        function firstTimeAssignUser() {
            if (document.getElementById('hinhValueLoadType').value == "OnLoad") {
                document.getElementById('hinhValueLoadType').value = 'Inside';
            }
            var HeaderCheckBox = document.getElementById('<%=strHeaderCheckBoxName%>');
            var ChildCheckCount = 0;
            var UserIds = document.getElementById('hinhCrfobjectIds').value;
            var UserNames = document.getElementById('hinhUserSubjects').value;
            var dbgAddressBook = '<%=dbgSubjectList.ClientID%>'
            var grid = document.getElementById(dbgAddressBook);
            TotalChkBx = parseInt(grid.rows.length) - 1;
            var TargetChildControl = "chkSelect";
            var UserId;
            var UserName;
            var lPosition = -1;
            var ChildCheckBox;
            //Get all the control of the type INPUT in the base control.
            if (document.getElementById('hinhCrfobjectIds').value.length > 0) {
                var objChkBox = document.getElementsByTagName("input");
                var i = 0;
                for (i = 0; i < objChkBox.length; ++i) {
                    if (objChkBox.item(i).type == "hidden") {
                        lPosition = UserIds.search(objChkBox.item(i).value);
                        //if (objChkBox.item(i).value == strTemp) {
                        if (lPosition != -1) {
                            var strCtrlName = objChkBox.item(i).id;
                            strCtrlName = strCtrlName.replace("hinhCrfobjectId", "chkSelect");
                            var objChkBox1 = document.getElementById(strCtrlName);
                            if (objChkBox1 != null) {
                                objChkBox1.checked = true;
                                ChildCheckCount++;
                            }
                            lPosition = -1;
                        }
                    }
                }
            }
            if (ChildCheckCount < TotalChkBx)
                HeaderCheckBox.checked = false;
            else if (ChildCheckCount == TotalChkBx)
                HeaderCheckBox.checked = true;
            Counter = ChildCheckCount;
        }

        function UpdateUser(UserId, UserName, objChecked) {
            var UserIds = document.getElementById('hinhCrfobjectIds').value;
            var UserSubjects = document.getElementById('hinhUserSubjects').value;
            var UseIdToRemove = UserId + ',';
            var UserNameToRemove = UserName + ',';
            if (document.getElementById('hinhCrfobjectIds').value != ' ') {
                if (objChecked) {
                    lPosition = document.getElementById('hinhCrfobjectIds').value.search(UserId);
                    if (lPosition == -1) {
                        document.getElementById('hinhCrfobjectIds').value = document.getElementById("hinhCrfobjectIds").value + UserId + ',';
                        document.getElementById('hinhUserSubjects').value = document.getElementById("hinhUserSubjects").value + UserName + ',';
                    }
                }
                else {
                    document.getElementById('hinhCrfobjectIds').value = UserIds.replace(UseIdToRemove, '');
                    document.getElementById('hinhUserSubjects').value = UserSubjects.replace(UseIdToRemove, '');
                }
            }
            ShowAssignedUsers();
        }

        function ChildClick(chkSelect, HCheckBox, dbgList) {
            var TargetBaseControl = document.getElementById(dbgList);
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

        function AddUser(UserId, UserName, objSelect, objChkHeader, dbgList) {
            var arrUserId;
            var arrUserName;
            var lPosition = -1;
            var UseIdToRemove = UserId + ',';
            var UserNameToRemove = UserName + ',';
            var UserIds = document.getElementById('hinhCrfobjectIds').value;
            var UserSubjects = document.getElementById('hinhUserSubjects').value;
            if (document.getElementById('hinhCrfobjectIds').value != ' ') {
                if (document.getElementById(objSelect).checked) {
                    lPosition = document.getElementById('hinhCrfobjectIds').value.search(UserId);
                    if (lPosition == -1) {
                        document.getElementById('hinhCrfobjectIds').value = document.getElementById("hinhCrfobjectIds").value + UserId + ',';
                        document.getElementById('hinhUserSubjects').value = document.getElementById("hinhUserSubjects").value + UserName + ',';
                    }
                }
                else {
                    document.getElementById('hinhCrfobjectIds').value = UserIds.replace(UseIdToRemove, '');
                    document.getElementById('hinhUserSubjects').value = UserSubjects.replace(UseIdToRemove, '');
                }
            }
            ChildClick(objSelect, objChkHeader, dbgList);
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
            var SelectedMode = document.getElementById('hinhSelectionMode').value;
            if (SelectedMode != "S") {
                if (Type == "OnLoad") {
                    strUsers = parent.document.getElementById(txtField).value;
                    strUserIds = parent.document.getElementById(valueField).value;
                    document.getElementById('hinhCrfobjectIds').value = strUserIds;
                    document.getElementById('hinhUserSubjects').value = strUsers;
                }
                else {
                    strUsers = rtrim(document.getElementById('hinhUserSubjects').value);
                    strUserIds = rtrim(document.getElementById('hinhCrfobjectIds').value);
                }
                if (document.getElementById('hinhCrfobjectIds').value != '') {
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

            document.getElementById('hinhCrfobjectIds').value = LoginID + ',';
            document.getElementById('hinhUserSubjects').value = UserName + ',';
            document.getElementById('hinhSelectionMode').value = 'S';
            document.getElementById("divUsers").style.display = 'none';
            document.getElementById('divSelectedUsers').innerHTML = "";
        }

        function fnAdd(strMsgNoUser) {
            var strUsers;
            var strUserIds;
            var txtField;
            var valueField;
            txtField = document.getElementById('hinhText').value;
            valueField = document.getElementById('hinhValue').value;
            strUsers = rtrim(document.getElementById('hinhUserSubjects').value);
            strUserIds = rtrim(document.getElementById('hinhCrfobjectIds').value);
            if (strUserIds != '') {
                //strUsers = strUsers.substr(0, strUsers.length - 1);
                strUserIds = strUserIds.substr(0, strUserIds.length - 1);
            }
            else {
                alert(strMsgNoUser);
                return false;
            }
            //window.opener.document.getElementById(txtField).value = strUsers;
            parent.document.getElementById(txtField).value = strUserIds;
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
            strUsers = document.getElementById('hinhUserSubjects').value;
            strUserIds = document.getElementById('hinhCrfobjectIds').value;
            if (strUserIds != '') {
                if(confirm(MsgCancel))
                {
                    //window.opener.document.getElementById(txtField).value = '';
                    //window.opener.document.getElementById(valueField).value = '';
                    ClosePopup();
                }
            }
            else
                ClosePopup();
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
                <asp:GridView ID="dbgSubjectList" runat="server" Width="99%" SkinID="RegularGridView" 
                    OnRowDataBound="dbgSubjectList_RowDataBound" ShowHeaderWhenEmpty="True">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkHeader" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelect" runat="server" />
                                <asp:RadioButton ID="radSelect" runat="server" />
                                <asp:HiddenField ID="hinhCrfobjectId" runat="server" />
                            </ItemTemplate>
                            <HeaderStyle Width="3%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblSubject" runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="30%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblSite" runat="server"></asp:Label>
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
    <asp:HiddenField ID="hinhCrfobjectIds" runat="server" />
    <asp:HiddenField ID="hinhUserSubjects" runat="server" />
    <asp:HiddenField ID="hinhText" runat="server" />
    <asp:HiddenField ID="hinhValue" runat="server" />
    <asp:HiddenField ID="hinhRowCount" runat="server" />
    <asp:HiddenField ID="hinhSelectionMode" runat="server" />
    <asp:HiddenField ID="hinhValueLoadType" runat="server" />
    </form>
</body>
</html>

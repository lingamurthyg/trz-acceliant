<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SubjectListPopUp.aspx.cs" Inherits="Acceliant.Subjects.SubjectListPopUp" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            $(".dyn-color").css("background-color", "<%=strColor%>");
            $(".dyn-fore-color").css("color", "<%=strColor%>");
        });
        var TotalChkBx = 0;
        var Counter = '<%=intChecked%>';
        var FrameName = '<%=strFrameName%>';
        function HeaderClick(chkHeader, dbgList) {
            //Get target base & child control.
            document.getElementById('hinhCrfobjectIds').value = '';
            document.getElementById('hinhUserSubjects').value = '';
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
            //Get all the control of the type INPUT in the base control.//hinhCrfobjectId
            if (document.getElementById('hinhCrfobjectIds').value.length > 0) {
                var objChkBox = document.getElementsByTagName("input");
                var i = 0;
                for (i = 0; i < objChkBox.length; ++i) {
                    lPosition = -1;
                    lUserIdCheck = objChkBox.item(i).id.search("hinhCrfobjectId");
                    if (objChkBox.item(i).type == "hidden" && lUserIdCheck != -1) {
                        lPosition = UserIds.search(objChkBox.item(i).value);
                        if (lPosition != -1) {
                            var strCtrlName = objChkBox.item(i).id;
                            strCtrlName = strCtrlName.replace("hinhCrfobjectId", "chkSelect");
                            var objChkBox1 = document.getElementById(strCtrlName);
                            if (objChkBox1 != null) {
                                objChkBox1.checked = true;
                                ChildCheckCount++;
                            }
                        }
                    }
                }
            }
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
          //  alert(UserId);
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
                        if (document.getElementById("hinhUserSubjects").value == 'undefined' || document.getElementById("hinhUserSubjects").value == "Select Subjects")
                                document.getElementById('hinhUserSubjects').value = UserName + ',';                          
                            else 
                                document.getElementById('hinhUserSubjects').value = document.getElementById("hinhUserSubjects").value + UserName + ',';                         
                    }
                }
                else {                   
                    document.getElementById('hinhCrfobjectIds').value = UserIds.replace(UseIdToRemove, '');
                    document.getElementById('hinhUserSubjects').value = UserSubjects.replace(UserNameToRemove, '');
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
            if (FrameName != "") {
                objtxtField = parent.document.getElementById(FrameName).contentWindow.document.getElementById(txtField);
                objvalueField = parent.document.getElementById(FrameName).contentWindow.document.getElementById(valueField);
            }
            else {
                objtxtField = parent.document.getElementById(txtField);
                objvalueField = parent.document.getElementById(valueField);
            }
            Type = document.getElementById('hinhValueLoadType').value;
            var SelectedMode = document.getElementById('hinhSelectionMode').value;
            if (SelectedMode != "S") {
                if (Type == "OnLoad") {
                    if (document.getElementById('hinhFromPage').value == 'UserList')
                        strUsers = objtxtField.innerText;
                    else
                        strUsers = objtxtField.value;                   
                    strUserIds = objvalueField.value;
                    if (strUserIds.length > 0) {
                        if (strUserIds.substr(strUserIds.length - 1, 1) != ',') {
                            strUserIds = strUserIds + ",";
                            strUsers = strUsers + ",";
                        }
                    }
                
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
                    document.getElementById('divSelectedUsers').innerHTML = strUsers + "<br />";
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
                strUsers = strUsers.substr(0, strUsers.length - 1);
                strUserIds = strUserIds.substr(0, strUserIds.length - 1);
            }
            else {
                alert(strMsgNoUser);
                return false;
            }
            //window.opener.document.getElementById(txtField).value = strUsers;
            var objtxtField;
            var objvalueField;
            if (FrameName != "") {              
                objtxtField = parent.document.getElementById(FrameName).contentWindow.document.getElementById(txtField);
                objvalueField = parent.document.getElementById(FrameName).contentWindow.document.getElementById(valueField);
            }
            else {               
                objtxtField = parent.document.getElementById(txtField);
                objtxtField = parent.document.getElementById(txtField);
                objvalueField = parent.document.getElementById(valueField);
            }
            if (document.getElementById('hinhFromPage').value == 'UserList')
                objtxtField.innerText = strUsers;
            else
                objtxtField.value = strUsers;
            objvalueField.value = strUserIds;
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
    <table style="width:100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height:30px;">
        <td>
            &nbsp;
        </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"> 
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                            <td class="pageImage dyn-color" style="width:1%" nowrap>
                            <img src="../images/ListPageIcon.png" style="width:20px;height:20px;" />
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
                    <tr style="height:5px;">
                    <td>
                    </td>
                    </tr>  
                    <tr>
                    <td>
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                    <tr>
                    <td>
                        <div id="divUsers" style="display:none;width:100%;">
                            <fieldset class="table_border">
                                <legend>
                                    <asp:Label ID="lblSelectedUsers" runat="server" SkinID="FieldText"></asp:Label></legend>
                                <div id="divSelectedUsers" class="field-text" style="width:99%;">
                                </div>
                            </fieldset>
                        </div>
                    </td>
                    </tr>
                    </table>
                    </td>
                    </tr>   
                    <tr style="height:5px;">
                    <td>
                    </td>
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
                                        <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click"/>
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
                    <td>
                    </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center">
                            <asp:GridView ID="dbgSubjectList" runat="server" Width="100%" SkinID="RegularGridView"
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
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSubject" runat="server" Width="180px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblSubjectHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSubject" runat="server" SkinId="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="30%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        &#160;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblSiteHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSite" runat="server" SkinId="GridRowLabel"></asp:Label>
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
                    <tr style="height:30px;">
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
    <asp:HiddenField ID="hinhCrfobjectIds" runat="server" />
    <asp:HiddenField ID="hinhUserSubjects" runat="server" />
    <asp:HiddenField ID="hinhText" runat="server" />
    <asp:HiddenField ID="hinhValue" runat="server" />
    <asp:HiddenField ID="hinhRowCount" runat="server" />
    <asp:HiddenField ID="hinhSelectionMode" runat="server" />
    <asp:HiddenField ID="hinhValueLoadType" runat="server" />
        <asp:HiddenField ID="hinhFromPage" runat="server" />
    </form>
</body>
</html>

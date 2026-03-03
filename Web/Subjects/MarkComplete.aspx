<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MarkComplete.aspx.cs" Inherits="Acceliant.Subjects.MarkComplete" %>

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
        });
</script>
<script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
<script language="javascript" type="text/javascript">
    function GetConfirmation() {
        if (document.getElementById('hinhQueryStatus').value.length > 0)

            cnt = parseInt(document.getElementById('hinhQueryStatus').value);
        else
            cnt = parseInt(0);
        if (cnt > 0) {
            alert("Selected subject(s) have open queries and cannot be mark completed.");
            return false;
        }
        return true;
    }
    var TotalChkBx = 0;
    var Counter = '<%=intChecked%>';
        function HeaderClick(chkHeader, dbgSubjectList) {
            //Get target base & child control.
            var UserIds = document.getElementById('hinhCRFObjectIDs').value;
            var UserNames = document.getElementById('hinhSubjects').value;
            var grid = document.getElementById(dbgSubjectList);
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
                    cell1 = grid.rows[i].cells[2];
                    //loop according to the number of childNodes in the cell
                    for (j = 0; j < cell.childNodes.length; j++) {
                        //if childNode type is CheckBox                 
                        if (cell.childNodes[j].type == "checkbox") {
                            //assign the status of the Select All checkbox to the cell checkbox within the grid
                            cell.childNodes[j].checked = CheckBox.checked;
                        }
                        if (cell.childNodes[j].type == "hidden") {
                            UpdateSubject(cell.childNodes[j].value, cell1.innerText, CheckBox.checked);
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
            var UserIds = document.getElementById('hinhCRFObjectIDs').value;
            var UserNames = document.getElementById('hinhSubjects').value;
            var dbgSubjectList = '<%=dbgSubjectList.ClientID%>'
            var grid = document.getElementById(dbgSubjectList);
            TotalChkBx = parseInt(grid.rows.length) - 1;
            var TargetChildControl = "chkSelect";
            var UserId;
            var UserName;
            var lPosition = -1;
            var ChildCheckBox;
            var lUserIdCheck = -1;
            if (document.getElementById('hinhCRFObjectIDs').value.length > 0) {
                var objChkBox = document.getElementsByTagName("input");
                var i = 0;
                for (i = 0; i < objChkBox.length; ++i) {
                    lPosition = -1;
                    lUserIdCheck = objChkBox.item(i).id.search("hinhCRFObjectID");
                    if (objChkBox.item(i).type == "hidden" && lUserIdCheck != -1) {
                        lPosition = UserIds.search(objChkBox.item(i).value);
                        if (lPosition != -1) {
                            var strCtrlName = objChkBox.item(i).id;
                            strCtrlName = strCtrlName.replace("hinhCRFObjectID", "chkSelect");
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

        function UpdateSubject(UserId, UserName, objChecked) {
            var UserIds = document.getElementById('hinhCRFObjectIDs').value;
            var UserNames = document.getElementById('hinhSubjects').value;
            var UseIdToRemove = UserId + ',';
            var UserNameToRemove = UserName + ',';
            if (document.getElementById('hinhCRFObjectIDs').value != ' ') {
                if (objChecked) {
                    lPosition = document.getElementById('hinhCRFObjectIDs').value.search(UserId);
                    if (lPosition == -1) {
                        document.getElementById('hinhCRFObjectIDs').value = document.getElementById("hinhCRFObjectIDs").value + UserId + ',';
                        document.getElementById('hinhSubjects').value = document.getElementById("hinhSubjects").value + UserName + ',';
                    }
                }
                else {
                    document.getElementById('hinhCRFObjectIDs').value = UserIds.replace(UseIdToRemove, '');
                    document.getElementById('hinhSubjects').value = UserNames.replace(UseIdToRemove, '');
                }
            }
            ShowAssignedUsers();
        }

        function ChildClick(chkSelect, HCheckBox, dbgSubjectList, lstrQueryCount) {
            var TargetBaseControl = document.getElementById(dbgSubjectList);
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
            if (document.getElementById('hinhQueryStatus').value.length > 0)

                cnt = parseInt(document.getElementById('hinhQueryStatus').value);
            else
                cnt = parseInt(0);
            if (CheckBox.checked) {
                cnt = parseInt(cnt) + parseInt(lstrQueryCount);
                document.getElementById('hinhQueryStatus').value = parseInt(cnt);
            }
            else {
                cnt = parseInt(cnt) - parseInt(lstrQueryCount);
                document.getElementById('hinhQueryStatus').value = parseInt(cnt);
            }
        }

        function AddSubject(UserId, UserName, objSelect, objChkHeader, dbgSubjectList, lstrQueryCount) {
            var arrUserId;
            var arrUserName;
            var lPosition = -1;
            var UseIdToRemove = UserId + ',';
            var UserNameToRemove = UserName + ',';
            var UserIds = document.getElementById('hinhCRFObjectIDs').value;
            var UserNames = document.getElementById('hinhSubjects').value;
            if (document.getElementById('hinhCRFObjectIDs').value != ' ') {
                if (document.getElementById(objSelect).checked) {
                    lPosition = document.getElementById('hinhCRFObjectIDs').value.search(UserId);
                    if (lPosition == -1) {
                        document.getElementById('hinhCRFObjectIDs').value = document.getElementById("hinhCRFObjectIDs").value + UserId + ',';
                        document.getElementById('hinhSubjects').value = document.getElementById("hinhSubjects").value + UserName + ',';
                    }
                }
                else {
                    document.getElementById('hinhCRFObjectIDs').value = UserIds.replace(UseIdToRemove, '');
                    document.getElementById('hinhSubjects').value = UserNames.replace(UseIdToRemove, '');
                }
            }

            ChildClick(objSelect, objChkHeader, dbgSubjectList, lstrQueryCount);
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
                //if (Type == "OnLoad") {
                //    strUsers = parent.document.getElementById(txtField).value;
                //    strUserIds = parent.document.getElementById(valueField).value;
                //    strUserIds = strUsers;
                //    if (strUserIds.length > 0) {
                //        if (strUserIds.substr(strUserIds.length - 1, 1) != ',') {
                //            strUserIds = strUserIds + ",";
                //            strUsers = strUserIds;
                //        }
                //    }
                //    document.getElementById('hinhCRFObjectIDs').value = strUserIds;
                //    document.getElementById('hinhSubjects').value = strUsers;
                //}
                //else {
                strUsers = rtrim(document.getElementById('hinhSubjects').value);
                strUserIds = rtrim(document.getElementById('hinhCRFObjectIDs').value);
                //}

                if (document.getElementById('hinhCRFObjectIDs').value != ' ') {
                    //document.getElementById("divSubjects").style.display = 'block';
                    if (strUsers.substr(strUsers.length - 1, 1) == ',') {
                        strUsers = strUsers.substr(0, strUsers.length - 1);
                        strUserIds = strUserIds.substr(0, strUserIds.length - 1);
                    }
                    document.getElementById('divSelectedSubjects').innerHTML = strUsers + "<br />";
                }
                else {
                    document.getElementById("divSubjects").style.display = 'none';
                }
            }
            else {
                document.getElementById("divSubjects").style.display = 'none';
            }
            if (document.getElementById('hinhValueLoadType').value == "OnLoad") {
                //firstTimeAssignUser();
            }
        }

        function SelectSingleSubject(rdbtnid, LoginID, UserName) {
            var rdBtn = document.getElementById(rdbtnid);
            var rdBtnList = document.getElementsByTagName("input");
            for (i = 0; i < rdBtnList.length; i++) {
                if (rdBtnList[i].type == "radio" && rdBtnList[i].id != rdBtn.id) {
                    rdBtnList[i].checked = false;
                }
            }

            document.getElementById('hinhCRFObjectIDs').value = LoginID + ',';
            document.getElementById('hinhSubjects').value = UserName + ',';
            document.getElementById('hinhSelectionMode').value = 'S';
            document.getElementById("divSubjects").style.display = 'none';
            document.getElementById('divSelectedSubjects').innerHTML = "";
        }

        function fnMarkComplete(strMsgNoSubject) {
            var strSubjects;
            var strCrfObjectIDs;
            var txtField;
            var valueField;
            txtField = document.getElementById('hinhText').value;
            valueField = document.getElementById('hinhValue').value;
            strSubjects = rtrim(document.getElementById('hinhSubjects').value);
            strCrfObjectIDs = rtrim(document.getElementById('hinhCRFObjectIDs').value);
            /*if (strCrfObjectIDs != '') {
                //strUsers = strUsers.substr(0, strUsers.length - 1);
                strCrfObjectIDs = strCrfObjectIDs.substr(0, strCrfObjectIDs.length - 1);
            }
            else {
                alert(strMsgNoSubject);
                return false;
            }*/
            //window.opener.document.getElementById(txtField).value = strUsers;

            //parent.document.getElementById(txtField).value = strCrfObjectIDs;
            //parent.document.getElementById(valueField).value = strCrfObjectIDs;
            //ClosePopup();
            return true;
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
            strUsers = document.getElementById('hinhSubjects').value;
            strUserIds = document.getElementById('hinhCRFObjectIDs').value;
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
        function divexpandcollapse(divname, imgname) {
            var div = document.getElementById(divname);
            var img = document.getElementById(imgname);
            if (div.style.display == "none") {
                div.style.display = "inline";
                img.src = "../Images/nodeopen.png";
            } else {
                div.style.display = "none";
                img.src = "../Images/nodeclose.png";
            }
        }
</script>
<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px"
    onload="javascript:ShowAssignedUsers();">
    <form id="hfrmAddressBook" runat="server">
        <asp:Panel ID="pnlMessage" runat="server">
            <asp:Label ID="lblMsgStatus" runat="server" SkinID="MandatoryText"></asp:Label>
        </asp:Panel>
        <asp:Panel ID="pnlSubject" runat="server">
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
                                                <asp:Label ID="lblMarkCompleteHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                    <div id="divSubjects" style="display: none; width: 100%;">
                                        <fieldset class="table_border">
                                            <legend>
                                                <asp:Label ID="lblSelectedSubjects" runat="server" SkinID="FieldText"></asp:Label></legend>
                                            <div id="divSelectedSubjects" class="field-text" style="width: 99%;">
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
                        <table style="width: 50%;" align="center" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                                <td>
                                    <asp:RadioButton ID="radInComplete" runat="server" GroupName="MarkComplete" Checked="True" />
                                </td>
                                <td>
                                    <asp:RadioButton ID="radRestore" runat="server" GroupName="MarkComplete" />
                                </td>
                            </tr>
                        </table>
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
                                                <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                            </td>
                                            <td>
                                                <asp:Button ID="cmdMarkComplete" runat="server" OnClick="cmdMarkComplete_Click" OnClientClick="return GetConfirmation();" />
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
                                    <asp:GridView ID="dbgSubjectList" runat="server" Width="100%" SkinID="RegularGridView"
                                        OnRowDataBound="dbgSubjectList_RowDataBound" ShowHeaderWhenEmpty="True">
                                        <Columns>
                                            <asp:TemplateField ItemStyle-Width="10%">
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="chkHeader" runat="server" />
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelect" runat="server" />
                                                    <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
                                                    <asp:Image ID="imgDivSubject" runat="server" />
                                                </ItemTemplate>
                                                <HeaderStyle Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-Width="20%">
                                                <HeaderTemplate>
                                                    <table cellspacing="4" border="0">
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtSearchSite" runat="server" Width="180px"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="left" valign="baseline">
                                                                <asp:Label ID="lblSiteIdentifierHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSiteIdentifier" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    <asp:HiddenField ID="hinhSiteID" runat="server" />
                                                </ItemTemplate>
                                                <HeaderStyle Width="20%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-Width="30%">
                                                <HeaderTemplate>
                                                    <table cellspacing="4" border="0">
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtSearchSubject" runat="server" Width="180px"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="left" valign="baseline">
                                                                <asp:Label ID="lblSubjectIDHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSubjectID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle Width="30%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-Width="15%">
                                                <HeaderTemplate>
                                                    <table cellspacing="4" border="0">
                                                        <tr>
                                                            <td>&#160;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="left" valign="baseline">
                                                                <asp:Label ID="lblSubjectInitialHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSubjectInitials" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle Width="15%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-Width="25%">
                                                <HeaderTemplate>
                                                    <table cellspacing="4" border="0">
                                                        <tr>
                                                            <td>&#160;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="left" valign="baseline">
                                                                <asp:Label ID="lblSubjectStatusHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSubjectStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle Width="25%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-Width="0.1%">
                                                <ItemTemplate>
                                                    <tr>
                                                        <td colspan="100%">
                                                            <div id='div<%# Eval("CRFOBJECTID") %>' style="display: none; position: relative; left: -20px; overflow: auto">
                                                                <asp:GridView ID="dbgVisits" HorizontalAlign="Right" runat="server" OnRowDataBound="dbgVisits_RowDataBound"
                                                                    SkinID="RegularGridView" Width="70%" CellPadding="2">
                                                                    <Columns>
                                                                        <asp:TemplateField ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                                                            <ItemTemplate>
                                                                                <asp:CheckBox ID="chkVisit" runat="server" />
                                                                                <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
                                                                                <asp:HiddenField ID="hinhVisitID" runat="server" />
                                                                                <asp:Image ID="imgDivVisit" runat="server" />
                                                                            </ItemTemplate>
                                                                            <ItemStyle Width="10%"></ItemStyle>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField ItemStyle-Width="15%">
                                                                            <HeaderTemplate>
                                                                                <table cellspacing="4" border="0">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="lblVisitHeader" runat="server"></asp:Label>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </HeaderTemplate>
                                                                            <ItemTemplate>
                                                                                <table cellspacing="4" border="0">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="lblVisitName" runat="server"></asp:Label>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </ItemTemplate>
                                                                            <ItemStyle Width="10%"></ItemStyle>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField ItemStyle-Width="0.1%">
                                                                            <ItemTemplate>
                                                                                <tr>
                                                                                    <td colspan="100%">
                                                                                        <div id='div<%# Eval("CRFOBJECTID") %><%# Eval("VISITID") %>' style="display: none; position: relative; left: -20px; overflow: auto">
                                                                                            <asp:GridView ID="dbgSections" HorizontalAlign="Right" runat="server" OnRowDataBound="dbgSections_RowDataBound"
                                                                                                SkinID="RegularGridView" Width="70%" CellPadding="2">
                                                                                                <Columns>
                                                                                                    <asp:TemplateField ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:CheckBox ID="chkSection" runat="server" />
                                                                                                            <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
                                                                                                            <asp:HiddenField ID="hinhVisitID" runat="server" />
                                                                                                            <asp:HiddenField ID="hinhSectionID" runat="server" />
                                                                                                        </ItemTemplate>
                                                                                                        <ItemStyle Width="10%"></ItemStyle>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField ItemStyle-Width="15%">
                                                                                                        <HeaderTemplate>
                                                                                                            <table cellspacing="4" border="0">
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblSectionHeader" runat="server"></asp:Label>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                            </table>
                                                                                                        </HeaderTemplate>
                                                                                                        <ItemTemplate>
                                                                                                            <table cellspacing="4" border="0">
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblSectionName" runat="server"></asp:Label>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                            </table>
                                                                                                        </ItemTemplate>
                                                                                                        <ItemStyle Width="10%"></ItemStyle>
                                                                                                    </asp:TemplateField>
                                                                                                </Columns>
                                                                                            </asp:GridView>
                                                                                        </div>
                                                                                    </td>
                                                                                </tr>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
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
        </asp:Panel>
        <asp:HiddenField ID="hinhCRFObjectIDs" runat="server" />
        <asp:HiddenField ID="hinhSubjects" runat="server" />
        <asp:HiddenField ID="hinhText" runat="server" />
        <asp:HiddenField ID="hinhValue" runat="server" />
        <asp:HiddenField ID="hinhRowCount" runat="server" />
        <asp:HiddenField ID="hinhSelectionMode" runat="server" />
        <asp:HiddenField ID="hinhValueLoadType" runat="server" />
        <asp:HiddenField ID="hinhQueryStatus" runat="server" />
    </form>
</body>
</html>

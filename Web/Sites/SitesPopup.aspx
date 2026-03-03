<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SitesPopup.aspx.cs" Inherits="Acceliant.Sites.SitesPopup" %>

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
<script type="text/javascript" language="javascript">
    var TotalChkBx = 0;
    var Counter = 0;
    function HeaderClick(chkHeader, dbgSiteList) {
        document.getElementById('hinhSiteIdentifiers').value = '';
        document.getElementById('hinhSiteIds').value = '';
        //Get target base & child control.
        var SiteIds = document.getElementById('hinhSiteIds').value;
        var SiteNames = document.getElementById('hinhSiteIdentifiers').value;
        var grid = document.getElementById(dbgSiteList);
        TotalChkBx = parseInt(grid.rows.length) - 1;
        var CheckBox = document.getElementById(chkHeader);
        var TargetChildControl = "chkSiteID";
        var cell;
        var cell1;
        var SiteId;
        var SiteName;
        //Get all the control of the type INPUT in the base control.
        if (grid.rows.length > 0) {
            for (i = 1; i < grid.rows.length; i++) {
                //get the reference of first column
                cell = grid.rows[i].cells[0];
                cell1 = grid.rows[i].cells[1];
                // cell2 = grid.rows[i].cells[3];
                //loop according to the number of childNodes in the cell
                for (j = 0; j < cell.childNodes.length; j++) {
                    //if childNode type is CheckBox                 
                    if (cell.childNodes[j].type == "checkbox") {
                        //assign the status of the Select All checkbox to the cell checkbox within the grid
                        cell.childNodes[j].checked = CheckBox.checked;
                        UpdateSite(cell.childNodes[j].value, cell1.textContent, CheckBox.checked);
                    }
                    if (cell.childNodes[j].type == "hidden") {
                        //UpdateSite(cell.childNodes[j].value, cell1.innerText, CheckBox.checked);
                    }
                }
            }
        }
        //Reset Counter
        Counter = CheckBox.checked ? TotalChkBx : 0;
    }

    function UpdateSite(SiteId, SiteName, objChecked) {
        var SiteIds = document.getElementById('hinhSiteIds').value;
        var SiteNames = document.getElementById('hinhSiteIdentifiers').value;
        SiteName = SiteName.replace(/\s?$/, '');
        var SiteIdToRemove = SiteId + ',';
        var SiteNameToRemove = SiteName + ',';
        var a = document.getElementById('hinhSiteIdentifiers').value.split(",")
        if (document.getElementById('hinhSiteIdentifiers').value != ' ') {
            if (objChecked) {
                //lPosition = document.getElementById('hinhSiteIdentifiers').value.search(SiteName);
                //if (lPosition == -1) {             
                document.getElementById('hinhSiteIds').value = Trim(document.getElementById("hinhSiteIds").value) + Trim(SiteId) + ',';
                document.getElementById('hinhSiteIdentifiers').value = Trim(document.getElementById("hinhSiteIdentifiers").value) + Trim(SiteName) + ',';
                //}
            }
            else {
                document.getElementById('hinhSiteIds').value = SiteIds.replace(SiteIdToRemove, '');
                document.getElementById('hinhSiteIdentifiers').value = SiteNames.replace(SiteNameToRemove, '');
            }
        }

        ShowAssignedSites();
    }

    function ChildClick(chkSiteID, HCheckBox, dbgSiteList) {
        var TargetBaseControl = document.getElementById(dbgSiteList);
        TotalChkBx = parseInt(TargetBaseControl.rows.length) - 1;
        //get target control.
        var HeaderCheckBox = document.getElementById(HCheckBox);
        var CheckBox = document.getElementById(chkSiteID);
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
    //Function to remove string value during uncheck
    Array.prototype.remove = function () {
        var what, a = arguments, L = a.length, ax;
        while (L && this.length) {
            what = a[--L];
            while ((ax = this.indexOf(what)) != -1) {
                this.splice(ax, 1);
            }
        }
        return this;
    }
    function Trim(s) {
        var m = s.match(/^\s*(\S+(\s+\S+)*)\s*$/);
        return (m == null) ? "" : m[1];
    }
    function AddSiteID(SiteID, SiteIdentifier, objSelect, objChkHeader, dbgSiteList) {
        var arrSiteID;
        var arrSiteIdentifier;
        var lPosition = -1;
        var SiteNameToRemove = SiteIdentifier;
      
        var SiteIdToRemove = SiteID;
        var SiteIds = document.getElementById('hinhSiteIds').value;
        var SiteNames = document.getElementById('hinhSiteIdentifiers').value;
        if (document.getElementById('hinhSiteIdentifiers').value != ' ') {
            if (document.getElementById(objSelect).checked) {
                lPosition = document.getElementById('hinhSiteIdentifiers').value.search(SiteIdentifier);
                //if (lPosition == -1) {
                document.getElementById('hinhSiteIds').value = document.getElementById("hinhSiteIds").value + SiteID + ',';
                document.getElementById('hinhSiteIdentifiers').value = document.getElementById("hinhSiteIdentifiers").value + SiteIdentifier + ',';
                //}
            }
            else {
                var lstrSiteName = SiteNames.split(",");
                var lstrSiteIds = SiteIds.split(",");
                var lstrSite, lstrSiteId;
                lstrSite = ''; lstrSiteId = '';
                var i;
               // alert(SiteNameToRemove);
                for (i = 0; i < lstrSiteName.length; i++) {
                    if (Trim(lstrSiteName[i]) != Trim(SiteNameToRemove)) {
                        lstrSite = lstrSite + lstrSiteName[i] + ",";
                    }
                }
                for (i = 0; i < lstrSiteIds.length; i++) {
                    if (Trim(lstrSiteIds[i]) != Trim(SiteIdToRemove)) {
                        lstrSiteId = lstrSiteId + lstrSiteIds[i] + ",";
                    }
                }
                if (lstrSite != '') {
                    lstrSite = lstrSite.substr(0, lstrSite.length - 1);
                    lstrSiteId = lstrSiteId.substr(0, lstrSiteId.length - 1);
                }
                document.getElementById('hinhSiteIds').value = lstrSiteId;
                document.getElementById('hinhSiteIdentifiers').value = lstrSite;
            }
        }
        ChildClick(objSelect, objChkHeader, dbgSiteList);
        ShowAssignedSites();
    }

    function ShowAssignedSites() {
        var strSiteNames;
        var strSiteIds;
        var SelectedMode = document.getElementById('hinhSelectionMode').value;
        if (SelectedMode == "M") {
            strSiteNames = document.getElementById('hinhSiteIdentifiers').value;
            strSiteIds = document.getElementById('hinhSiteIds').value;
            if (document.getElementById('hinhSiteIdentifiers').value != '') {
                document.getElementById("divSites").style.display = 'block';                
                strSiteNames = strSiteNames.substr(0, strSiteNames.length - 1);               
                strSiteIds = strSiteIds.substr(0, strSiteIds.length - 1);
                document.getElementById('divSelectedSites').innerHTML = strSiteNames + "<br />";
            }
            else {
                document.getElementById("divSites").style.display = 'none';
            }
        }
        else {
            document.getElementById("divSites").style.display = 'none';
        }
    }
    function SelectSingleSite(rdbtnid, SiteID, SiteIdentifier, sitetype) {
        var rdBtn = document.getElementById(rdbtnid);
        var rdBtnList = document.getElementsByTagName("input");
        for (i = 0; i < rdBtnList.length; i++) {
            if (rdBtnList[i].type == "radio" && rdBtnList[i].id != rdBtn.id) {
                rdBtnList[i].checked = false;
            }
        }

        document.getElementById('hinhSiteIds').value = SiteID;
        document.getElementById('hinhSiteIdentifiers').value = SiteIdentifier;
        document.getElementById('hinhSelectionMode').value = 'S';
        document.getElementById("divSites").style.display = 'none';
        document.getElementById('divSelectedSites').innerHTML = "";

        var strSiteIdentifiers;
        var strSiteIds;
        var txtField;
        var valueField;
        var Sequence;
        var strFromPage;
        txtField = document.getElementById('hinhText').value;
        valueField = document.getElementById('hinhValue').value;
        strSiteIdentifiers = document.getElementById('hinhSiteIdentifiers').value;
        strSiteIds = document.getElementById('hinhSiteIds').value;
        strFromPage = document.getElementById('hinhFromPage').value;

        if (strFromPage == "CreateSubject") {
            Sequence = document.getElementById('hinhSitesSequence').value;
            parent.document.getElementById(Sequence).value = document.getElementById('hinhSitesSeqCount').value;
            var arrSiteDet = parent.document.getElementById(Sequence).value.split("~");
            var sitetype;
            for (var intIndex = 0; intIndex < arrSiteDet.length; intIndex++) {
                var arrSiteType = arrSiteDet[intIndex].split(":");
                if (strSiteIds == arrSiteType[0]) {
                    sitetype = arrSiteType[3];
                }
            }
            parent.GetSubjectCount1(strSiteIdentifiers, strSiteIds, sitetype);
        }

        if (document.getElementById('hinhSiteIds').value != ' ') {
            if (document.getElementById('hinhSelectionMode').value == "S") {
                strSiteIdentifiers = strSiteIdentifiers.substr(0, strSiteIdentifiers.length);
                strSiteIds = strSiteIds.substr(0, strSiteIds.length);

            }
        }
        parent.document.getElementById(txtField).value = strSiteIdentifiers;
        parent.document.getElementById(valueField).value = strSiteIds;
        ClosePopup();

        return false;
    }
    function fnAdd(MsgAdd) {       
        var strSiteIdentifiers;
        var strSiteIds;
        var txtField;
        var valueField;
        var Sequence;
        var strFromPage;
        var saveButton;
        var strSiteIdsExist;     
        txtField = document.getElementById('hinhText').value;
        valueField = document.getElementById('hinhValue').value;
        strSiteIdentifiers = document.getElementById('hinhSiteIdentifiers').value;
        strSiteIds = document.getElementById('hinhSiteIds').value;
        strFromPage = document.getElementById('hinhFromPage').value;
        saveButton = document.getElementById('hinhSaveButton').value;
        strSiteIdsExist = document.getElementById('hinhSiteIdsExist').value;
        strSiteIdsExist = strSiteIdsExist.replace(/(^[,\s]+)|([,\s]+$)/g, '');
        if (strSiteIds == "") {
            alert(MsgAdd);
            return false;
        }
        if (document.getElementById('hinhSiteIds').value != ' ') {
            if (document.getElementById('hinhSelectionMode').value == "S") {
                strSiteIdentifiers = strSiteIdentifiers.substr(0, strSiteIdentifiers.length);
                strSiteIds = strSiteIds.substr(0, strSiteIds.length);
            }
            else {
                strSiteIdentifiers = strSiteIdentifiers.substr(0, strSiteIdentifiers.length - 1);
                strSiteIds = strSiteIds.substr(0, strSiteIds.length - 1);
            }

        }
        if (strFromPage == "CreateSubject") {
            Sequence = document.getElementById('hinhSitesSequence').value;
            parent.document.getElementById(Sequence).value = document.getElementById('hinhSitesSeqCount').value;
            parent.GetSubjectCount1(strSiteIdentifiers, strSiteIds);
        }
        if (strFromPage == "TrialList") {
            parent.document.getElementById(txtField).innerText = strSiteIdentifiers;          
        }
        else {   parent.document.getElementById(txtField).value = strSiteIdentifiers;   }
        parent.document.getElementById(valueField).value = strSiteIds;       
        ClosePopup();
        return false;
    }
    function fnClose(MsgCancel) {
        var strSiteIdentifiers;
        var strSiteIds;
        var txtField;
        var valueField;
        var valCancel;
        txtField = document.getElementById('hinhText').value;
        valueField = document.getElementById('hinhValue').value;
        strSiteIdentifiers = document.getElementById('hinhSiteIdentifiers').value;
        strSiteIds = document.getElementById('hinhSiteIds').value;
        if (strSiteIds != '') {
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
    onload="javascript:ShowAssignedSites();">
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
                                <div id="divSites" style="display: none">
                                    <fieldset class="table_border">
                                        <legend>
                                            <asp:Label ID="lblSelectedSites" runat="server"></asp:Label></legend>
                                        <div id="divSelectedSites">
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
                                <asp:GridView ID="dbgSiteList" runat="server" SkinID="RegularGridView" Width="100%"
                                    OnRowDataBound="dbgSiteList_RowDataBound" ShowHeaderWhenEmpty="True">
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
                                                <asp:CheckBox ID="chkSiteID" SkinID="GridRowLabel" runat="server" />
                                                <asp:RadioButton ID="rbSiteID" runat="server" />
                                                <asp:HiddenField ID="hinhSiteID" runat="server" />
                                                <asp:HiddenField ID="hinhSiteType" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtsiteid" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblHeaderSiteID" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblSiteIdentifier" SkinID="GridRowLabel" runat="server"></asp:Label>
                                                <asp:HiddenField ID="hinhSiteIdentifier" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtSiteType" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblHeaderType" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblSiteType" SkinID="GridRowLabel" runat="server"></asp:Label>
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
        <asp:HiddenField ID="hinhSiteIds" runat="server" />
        <asp:HiddenField ID="hinhSiteIdentifiers" runat="server" />
        <asp:HiddenField ID="hinhText" runat="server" />
        <asp:HiddenField ID="hinhValue" runat="server" />
        <asp:HiddenField ID="hinhSiteType" runat="server" />
        <asp:HiddenField ID="hinhFromPage" runat="server" />
        <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
        <asp:HiddenField ID="hinhSitesSeqCount" runat="server" />
        <asp:HiddenField ID="hinhSitesSequence" runat="server" />
        <asp:HiddenField ID="hinhBulkMode" runat="server" />
        <asp:HiddenField ID="hinhSaveButton" runat="server" />
        <asp:HiddenField ID="hinhSiteIdsExist" runat="server" />
         <asp:HiddenField ID="hinhTrialID" runat="server" />
    </form>
</body>
</html>

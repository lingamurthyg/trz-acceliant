<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SiteGroupListPopup.aspx.cs" Inherits="Acceliant.Sites.SiteGroupListPopup" %>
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
        function HeaderClick(chkHeader, dbgSiteGroupList) {

            //Get target base & child control.
            var GrpIds = document.getElementById('hinhGrpIds').value;
            var GrpNames = document.getElementById('hinhGrpNames').value;
            var grid = document.getElementById(dbgSiteGroupList);
            TotalChkBx = parseInt(grid.rows.length) - 1;
            var CheckBox = document.getElementById(chkHeader);
            var TargetChildControl = "chkSelect";
            var cell;
            var cell1;
            var GrpId;
            var GrpName;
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
                            UpdateGrp(cell.childNodes[j].value, cell1.innerText, CheckBox.checked);
                        }
                    }
                }
            }
            //Reset Counter
            Counter = CheckBox.checked ? TotalChkBx : 0;
        }
        function UpdateGrp(GrpId, GrpName, objChecked) {
            var GrpIds = document.getElementById('hinhGrpIds').value;
            var GrpNames = document.getElementById('hinhGrpNames').value;
            var GrpIdToRemove = GrpId + ',';
            var GrpNameToRemove = GrpName + "(G)" + ',';

            if (document.getElementById('hinhGrpNames').value != ' ') {
                if (objChecked) {
                    lPosition = document.getElementById('hinhGrpNames').value.search(GrpName);
                    if (lPosition == -1) {
                        document.getElementById('hinhGrpIds').value = document.getElementById("hinhGrpIds").value + GrpId + ',';
                        document.getElementById('hinhGrpNames').value = document.getElementById("hinhGrpNames").value + GrpName + "(G)" + ',';
                    }
                }
                else {
                    document.getElementById('hinhGrpIds').value = GrpIds.replace(GrpIdToRemove, '');
                    document.getElementById('hinhGrpNames').value = GrpNames.replace(GrpNameToRemove, '');
                }
            }
            ShowAssignedGroups();
        }

        function ChildClick(chkSelect, HCheckBox, dbgSiteGroupList) {
            var TargetBaseControl = document.getElementById(dbgSiteGroupList);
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

        function AddGroups(GrpId, GrpName, objSelect, objChkHeader, dbgSiteGroupList) {
            var arrGrpId;
            var arrGrpName;
            var lPosition = -1;
            var GrpIdToRemove = GrpId + ',';
            var GrpNameToRemove = GrpName + " (G)" + ',';
            var GrpIds = document.getElementById('hinhGrpIds').value;
            var GrpNames = document.getElementById('hinhGrpNames').value;

            if (document.getElementById('hinhGrpNames').value != ' ') {
                if (document.getElementById(objSelect).checked) {
                    lPosition = document.getElementById('hinhGrpNames').value.search(GrpName);
                    if (lPosition == -1) {
                        document.getElementById('hinhGrpIds').value = document.getElementById("hinhGrpIds").value + GrpId + ',';
                        document.getElementById('hinhGrpNames').value = document.getElementById("hinhGrpNames").value + GrpName + " (G)" + ',';
                    }
                }
                else {

                    document.getElementById('hinhGrpIds').value = GrpIds.replace(GrpIdToRemove, '');
                    document.getElementById('hinhGrpNames').value = GrpNames.replace(GrpNameToRemove, '');
                }
            }
            ChildClick(objSelect, objChkHeader, dbgSiteGroupList);
            ShowAssignedGroups();
        }
        function ShowAssignedGroups() {
            var strGrp;
            var strGrpIds;
            strGrpNames = document.getElementById('hinhGrpNames').value;
            strGrpIds = document.getElementById('hinhGrpIds').value;

            if (document.getElementById('hinhGrpNames').value != '') {
                document.getElementById("divGrp").style.display = 'block';
                strGrpNames = strGrpNames.substr(0, strGrpNames.length - 1);
                strGrpIds = strGrpIds.substr(0, strGrpIds.length - 1);
                document.getElementById('divSelectedGrp').innerHTML = strGrpNames + "<br />";
            }
            else
                document.getElementById("divGrp").style.display = 'none';
        }
        function fnAdd(MsgAdd) {
            var strGrp;
            var strGrpIds;
            var txtField;
            var valueField;
            txtField = document.getElementById('hinhText').value;
            valueField = document.getElementById('hinhValue').value;
            strGrp = document.getElementById('hinhGrpNames').value;
            strGrpIds = document.getElementById('hinhGrpIds').value;
            if (strGrpIds == "") {
                alert(MsgAdd);
                return false;
            }
            if (document.getElementById('hinhGrpIds').value != ' ') {
                strGrp = strGrp.substr(0, strGrp.length - 1);
                strGrpIds = strGrpIds.substr(0, strGrpIds.length - 1);
            }
            parent.document.getElementById(txtField).value = strGrp;
            parent.document.getElementById(valueField).value = strGrpIds;
            ClosePopup();
            return false;
        }
        function fnClose(MsgCancel) {
            var strGrpNames;
            var strGrpIds;
            var txtField;
            var valueField;
            var valCancel;
            txtField = document.getElementById('hinhText').value;
            valueField = document.getElementById('hinhValue').value;
            strGrpNames = document.getElementById('hinhGrpNames').value;
            strGrpIds = document.getElementById('hinhGrpIds').value;
            if (strGrpIds != '') {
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

<body style="margin-top: 0px; margin-bottom: 0px; margin-left: 0px; margin-right: 0px"
    onload="javascript:ShowAssignedGroups();">
    <form id="frmSiteGroupOperations" runat="server">
    <table cellspacing="0" cellpadding="0" width="100%" border="0" >
    <tr>
            <td class="tdnowrap">
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="tdnowrap" valign="bottom">
                            <!--<div class="page-icon" style="background:url('../images/users-icon.png');"></div>-->
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>                                   
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        &nbsp;<asp:Label ID="lblGroupsFound" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>									                                
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%" cellpadding="0" cellspacing="0" border="0" >
                    <tr>
                        <td  valign="top" colspan="2">
                            <div id="divGrp" style="display: none" >
                                <fieldset class="table_border">
                                    <legend>
                                        <asp:Label ID="lblSelectedSites" runat="server" ></asp:Label></legend>
                                    <div id="divSelectedGrp">
                                    </div>
                                </fieldset>
                            </div>
                        </td>
                    </tr>
                </table>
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
                                        <asp:Button ID="cmdAdd" runat="server" />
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
                            <asp:GridView ID="dbgSiteGroupList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgSiteGroupList_RowDataBound"  ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField>
                                    <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkHeader" runat="server" />
                                                    </td>
                                                </tr>
                                            </table>                                            
                                        </HeaderTemplate>                                       
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" SkinID="GridRowLabel" runat="server" />
                                            <asp:HiddenField ID="hinhGrpID" runat="server" />
                                            <asp:HiddenField ID="hinhGrpName" runat="server" />
                                            <asp:HiddenField ID="hinhSiteID" runat="server" />
                                        </ItemTemplate>                                        
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderGroup" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>                                            
                                        </HeaderTemplate>            
                                        <ItemTemplate>
                                            <asp:Label ID="lblGroupName" SkinID="GridRowLabel" runat="server"></asp:Label>                                            
                                        </ItemTemplate>                                                                             
                                    </asp:TemplateField>
                                     <asp:TemplateField>
                                         <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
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
                                            <asp:Label ID="lblSiteList" SkinID="GridRowLabel" runat="server"></asp:Label>                                            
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
                </table>
            </td>
        </tr>       
        
    </table>
    <asp:HiddenField ID="hinhGrpIds" runat="server" />
    <asp:HiddenField ID="hinhGrpNames" runat="server" />
    <asp:HiddenField ID="hinhText" runat="server" />
    <asp:HiddenField ID="hinhValue" runat="server" />
    </form>
</body>
</html>

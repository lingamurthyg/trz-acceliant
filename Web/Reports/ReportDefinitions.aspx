<%@ Page Title="" Language="C#" MasterPageFile="Reports.master" AutoEventWireup="true"
    CodeBehind="ReportDefinitions.aspx.cs" Inherits="Acceliant.Reports.ReportDefinitions" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="UserListContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function ClientCheck(gridView, strMsgCheckBox) {           
            var valid = false;
            var errorMessage = strMsgCheckBox.split('|');
            var gv = document.getElementById(gridView);
            TotalChkBx = parseInt(gv.rows.length) - 1;
            for (var i = 0; i <= TotalChkBx; i++) {
                cell = gv.rows[i].cells[0];
                for (j = 0; j < cell.childNodes.length; j++) {
                    if (cell.childNodes[j].type == "checkbox") {
                        if (cell.childNodes[j].checked) {
                            valid = true;
                        }
                    }
                }
            }
            if (!valid) {              
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = errorMessage[0];
            }
            if (valid) {               
                objMsg = confirm(errorMessage[1]);
                if (objMsg == false) {
                    valid = false;
                }
                else {
                    valid = true;
                }
            }
            return valid;
        }
        var TotalChkBx = 0;
        var Counter = 0;
        function SelectAll(gridView) {           
            var valid = false;
            var gv = document.getElementById(gridView);
            for (var i = 0; i < gv.all.length; i++) {
                var node = gv.all[i];
                if (node != null && node.type == "checkbox") {
                    node.checked = true;
                }
            }
            return true;
        }
        function ClearAll(gridView) {          
            var valid = false;
            var gv = document.getElementById(gridView);
            for (var i = 0; i < gv.all.length; i++) {
                var node = gv.all[i];
                if (node != null && node.type == "checkbox") {
                    node.checked = false;
                }
            }
            return true;
        }
       
        function HeaderClick(chkHeader, dbgReportList) {           
            var grid = document.getElementById(dbgReportList);
            TotalChkBx = parseInt(grid.rows.length) - 1;
            var CheckBox = document.getElementById(chkHeader);
            var TargetChildControl = "chkSelect";
            var cell;
            var cell1;
            var UserId;
            var UserName;
            if (grid.rows.length > 0) {
                for (i = 1; i < grid.rows.length; i++) {
                    cell = grid.rows[i].cells[0];
                    cell1 = grid.rows[i].cells[1];
                    for (j = 0; j < cell.childNodes.length; j++) {
                        if (cell.childNodes[j].type == "checkbox") {
                            cell.childNodes[j].checked = CheckBox.checked;
                        }
                    }
                }
            }
            Counter = CheckBox.checked ? TotalChkBx : 0;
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
       
    </script>
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0" align="center">
        <tr style="height: 20px">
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
                                    <td class="pageImage dyn-color" style="width: 1%">
                                        <img src="../images/ListPageIcon.png"  style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblReportListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                        <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 20px;">
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table style="width: 100%" cellpadding="0" cellspacing="0" border="0" class="table_border">
                                <tr class="subheader dyn-color">
                                    <td style="width: 88%" class="mandatoryText">
                                        <asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                    <td align="right">
                                        <table style="width: 100%" cellpadding="2" cellspacing="2" align="right" border="0">
                                            <tr>
                                                <td style="width: 4%">
                                                    <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                                </td>
                                                <td style="width: 4%">
                                                    <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                                </td>
                                                <td style="width: 4%">
                                                    <asp:Button ID="cmdDelete" runat="server" OnClick="cmdDelete_Click" />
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
                                    <td colspan="4" align="center">
                                        <asp:GridView ID="dbgReportDefnList" runat="server" SkinID="RegularGridView" Width="100%"
                                            OnRowDataBound="dbgReportDefnList_RowDataBound" AllowSorting="True" OnSorting="SortGrid"
                                            ShowHeaderWhenEmpty="True">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                           <asp:CheckBox ID="chkHeader" runat="server" />
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                      <asp:CheckBox ID="chkSelect" runat="server" /><asp:HiddenField ID="hinhSelectID" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField SortExpression="REPORTDEFNNAME">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4">
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtReportName" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:LinkButton ID="lnkReportName" runat="server" CommandName="Sort" CommandArgument="REPORTDEFNNAME" SkinID="GridHeaderLink"></asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDefinitionName" runat="server" SkinId="GridRowLabel"></asp:Label>
                                                        <asp:HiddenField ID="hinhReportID" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                <HeaderTemplate>
                                                        <table cellspacing="4">
                                                            <tr>
                                                                <td>
                                                                    &nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblReportDescription" runat="server" ></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescription" runat="server" SkinId="GridRowLabel"></asp:Label>
                                                        <asp:Label ID="lblDescriptionValues" runat="server" SkinId="GridRowLabel"></asp:Label><br />
                                                        <asp:Label ID="lblFilters" runat="server" SkinId="GridRowLabel"></asp:Label><br />
                                                        <asp:Label ID="lblFilterValues" runat="server" SkinId="GridRowLabel"></asp:Label>
                                                        <asp:BulletedList ID="bltFilterValues" runat="server">
                                                        </asp:BulletedList>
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
                                <tr style="height: 30px;">
                                    <td valign="middle" colspan="4">
                                        <table width="99%" cellpadding="2" cellspacing="0" align="center">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblReportSearchResult" SkinID="Note" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 50px;">
            <td colspan="4">
               &nbsp;
            </td>
            </tr>
    </table>
</asp:Content>

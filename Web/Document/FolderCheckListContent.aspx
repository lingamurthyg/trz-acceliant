<%@ Page Title="" Language="C#" MasterPageFile="Document.Master" AutoEventWireup="true"
    CodeBehind="FolderCheckListContent.aspx.cs" Inherits="Acceliant.Documents.FolderCheckListContent" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="FolderCheckListContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function ValidateSearch(txtReportName, strMsgUserSearchNoSpecialChars) {
            var ctlReportName;
            var strMsg = strMsgUserSearchNoSpecialChars.split('|');
            ctlReportName = document.getElementById(txtReportName);
            return IsValidWildCardSearch(ctlReportName, strMsg[0]);
        }

        function CopyCheckList(gridView, strMsgCheckBox) {
            var valid = false;
            var gv = document.getElementById(gridView);
            for (var i = 0; i < gv.all.length; i++) {
                var node = gv.all[i];
                if (node != null && node.type == "checkbox" && node.checked) {
                    valid = true;
                    break;
                }
            }
            if (!valid) {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsgCheckBox;
            }
            return valid;
        }

        function ClientCheck(gridView, strMsgCheckBox) {
            var valid = false;
            var strMsg = strMsgCheckBox.split("*");
            var gv = document.getElementById(gridView);
            for (var i = 0; i < gv.all.length; i++) {
                var node = gv.all[i];
                if (node != null && node.type == "checkbox" && node.checked) {
                    valid = true;
                    break;
                }
            }
            if (!valid) {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[0];
            }
            var objMsg;
            if (valid) {
                objMsg = confirm(strMsg[1]);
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
    </script>
    <%if (Convert.ToString(ViewState["GFNonePermission"]) == "0" && Convert.ToString(ViewState["SiteNonePermission"]) == "0")
      { %>
    <table style="width: 97%" border="0" cellpadding="0" cellspacing="0" align="center">
        <tr style="height: 20px">
            <td colspan="6">
                &#160;
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <table style="width: 100%" cellpadding="0" cellspacing="0" border="0" align="center"
                    class="table_border">
                    <tr>
                        <td colspan="5" class="mandatoryText">
                            <asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            <table style="width: 100%" cellpadding="4" cellspacing="0" border="0">
                                <tr class="subheader dyn-color">
                                    <td class="tdnowrap" align="center" style="width: 5%">
                                        <asp:Label ID="lblPath" SkinID="DashboardText" runat="server"></asp:Label>
                                    </td>
                                    <td align="left" class="tdnowrap" style="width: 80%">
                                        <asp:Panel ID="pnlPath" runat="server" Width="250px">
                                        </asp:Panel>
                                    </td>
                                    <td style="width: 5%">
                                        <asp:Button ID="cmdCreateCheckList" runat="server" OnClick="cmdCreateCheckList_Click" />
                                    </td>
                                    <td style="width: 5%">
                                        <asp:Button ID="cmdCopycheckList" runat="server" OnClick="cmdCopycheckList_Click" />
                                    </td>
                                    <td style="width: 2%">
                                        <asp:Button ID="cmdDelete" runat="server" OnClick="cmdDelete_Click" />
                                    </td>
                                    <td style="width: 5%">
                                        <asp:Button ID="cmdRename" runat="server" OnClick="cmdRename_Click" />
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
                        <td colspan="6" align="center">
                            <asp:GridView ID="dbgMasterContent" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgMasterContent_RowDataBound" ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeader" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                            <asp:HiddenField ID="hinhSelectID" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblName" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:Image ID="imgFolder" runat="server" />
                                                        <asp:HyperLink ID="lknName" runat="server"></asp:HyperLink>
                                                        <asp:HiddenField ID="hinhCheckListID" runat="server" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderClickTask" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblClickTask" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            <table width="100%" cellpadding="2" cellspacing="0" align="center">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblReportNameSearchResult" SkinID="Note" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <% 
      }
      else
      {
    %>
    <table cellpadding="10" cellspacing="10" border="0">
        <tr>
            <td align="center">
                <asp:Label ID="lblGlobalPermission" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <% } %>
    <asp:HiddenField ID="hinhFolderPath" runat="server" />
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="Document.master" AutoEventWireup="true"
    CodeBehind="MasterAuditLog.aspx.cs" Inherits="Acceliant.Documents.MasterAuditLog" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="MasterAuditLog" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function ValidateSearch(txtReportName, strMsgUserSearchNoSpecialChars) {
            var ctlReportName;
            var strMsg = strMsgUserSearchNoSpecialChars.split('|');
            ctlReportName = document.getElementById(txtReportName);
            return IsValidWildCardSearch(ctlReportName, strMsg[0]);
        }
        function ClientCheck(gridView, strMsgCheckBox) {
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
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 20px">
            <td>
                &#160;
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97.10%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%">
                                       <%-- <img src="../images/masterauditlogicon.png" style="width: 20px; height: 20px;" />--%>
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:label id="lblMasterauditLog" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                        &nbsp;<asp:label id="lblFolder" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                        <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 20px;">
                        <td style="width: 95%" class="mandatoryText">
                                        <asp:label id="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table style="width: 100%" cellpadding="2" cellspacing="0" border="0" class="table_border">
                                <tr class="subheader dyn-color">
                                    <td style="width: 95%">
                                    <table style="width:100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                    <td style="width: 10%" class="tdnowrap">
                                        <asp:label id="lblTrial" runat="server" skinid="DashboardText"></asp:label>
                                    </td>
                                    <td style="width: 10%" class="tdnowrap">
                                        <asp:label id="lblSite" runat="server" skinid="DashboardText"></asp:label>
                                    </td>
                                    <td style="width: 10%" class="tdnowrap">
                                        <asp:label id="lblInvestigator" runat="server" skinid="DashboardText"></asp:label>
                                    </td>
                                   
                                    <td style="width: 70%">&nbsp;</td>
                                     </tr>
                                    </table>
                                    </td>

                                    <td align="right" style="width: 5%">
                                        <table cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td style="width: 4%">
                                                    <asp:button id="cmdFilter" runat="server" onclick="cmdFilter_Click" />
                                                </td>
                                                <td style="width: 4%">
                                                    <asp:button id="cmdReset" runat="server" onclick="cmdReset_Click" />
                                                </td>
                                                <td style="width: 4%">
                                                    <asp:button id="cmdBack" runat="server" onclick="cmdBack_Click"  />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                   

                                </tr>
                                <tr style="height: 2px">
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <asp:gridview id="dbgMasterAuditLog" runat="server" skinid="RegularGridView" width="100%"
                                            onrowdatabound="dbgMasterAuditLog_RowDataBound" allowsorting="True" onsorting="SortGrid"
                                            showheaderwhenempty="True"> 
                             
                                    <Columns>
                                        <asp:TemplateField SortExpression="FOLDERNAME">
                                        <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:LinkButton ID="lnkName" runat="server" CommandName="Sort" CommandArgument="REPORTNAME" SkinID="GridHeaderLink"></asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            &nbsp;<asp:Image ID="imgFile" runat="server" />
                                            <asp:Label ID="lblName" runat="server"></asp:Label>
                                            <asp:HiddenField ID="hinhAuditFlag" runat="server" />
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                        <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>
                                                            &nbsp;
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblHeaderLocation" runat="server"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                               &nbsp;<asp:Label ID="lblLocation" runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                        <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    &nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblHederUser" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                            <ItemTemplate>
                                                &nbsp;<asp:Label ID="lblUser" runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-Wrap="True">
                                        <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    &nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblHeaderAction" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                            <ItemTemplate>
                                                &nbsp;<asp:Label ID="lblAction" runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                        <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    &nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblHeaderDateTime" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                            <ItemTemplate>
                                                &nbsp;<asp:Label ID="lblDateTime" runat="server" >&nbsp;</asp:Label>
                                            </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                            <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    &nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblHeaderComment" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblComment" runat="server"></asp:Label>
                                            </ItemTemplate>
                                            </asp:TemplateField>
                                    </Columns>
                                    </asp:gridview>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <table width="99%" cellpadding="2" cellspacing="0" align="center">
                                            <tr>
                                                <td>
                                                    <asp:label id="lblReportNameSearchResult" skinid="Note" runat="server"></asp:label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

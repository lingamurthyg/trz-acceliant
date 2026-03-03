<%@ Page Title="" Language="C#" MasterPageFile="Document.Master" AutoEventWireup="true"
    CodeBehind="CheckListContent.aspx.cs" Inherits="Acceliant.Documents.CheckListContent" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="CheckListContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function ValidateSearch(txtReportName, strMsgUserSearchNoSpecialChars) {
            var ctlReportName;
            var strMsg = strMsgUserSearchNoSpecialChars.split('|');
            ctlReportName = document.getElementById(txtReportName);
            return IsValidWildCardSearch(ctlReportName, strMsg[0]);
        }

        function ConfirmDelete(gridView, strDeleteErrMsg, strConfirmMsg) {
            var valid = false;
            var grid = document.getElementById(gridView);

            for (var i = 1; i < grid.rows.length; i++) {
                //get the reference of first column
                cell = grid.rows[i].cells[0];
                cell1 = grid.rows[i].cells[1];
                //loop according to the number of childNodes in the cell
                for (j = 0; j < cell.childNodes.length; j++) {
                    //if childNode type is CheckBox                 
                    if (cell.childNodes[j].type == "checkbox") {
                        //assign the status of the Select All checkbox to the cell checkbox within the grid  
                        if (cell.childNodes[j].checked) {
                            valid = true;
                            break;
                        }
                    }
                }
            }
            if (valid == false) {
                alert(strDeleteErrMsg);
                return false;
            }        
            if (confirm(strConfirmMsg))
                return true;
            else
                return false;
        }
        function ClientCheck(gridView, strMsgCheckBox) {
            var valid = false;
            var grid = document.getElementById(gridView);

            for (var i = 1; i < grid.rows.length; i++) {
                //get the reference of first column
                cell = grid.rows[i].cells[0];
                cell1 = grid.rows[i].cells[1];
                //loop according to the number of childNodes in the cell
                for (j = 0; j < cell.childNodes.length; j++) {
                    //if childNode type is CheckBox                 
                    if (cell.childNodes[j].type == "checkbox") {
                        //assign the status of the Select All checkbox to the cell checkbox within the grid  
                        if (cell.childNodes[j].checked) {
                            valid = true;
                            break;
                        }
                    }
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
                        <td colspan="5" class="mandatoryText">                           
                            <asp:Label ID="lblUserMessage" SkinID="Note" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <table style="width: 100%" cellpadding="4" cellspacing="0" border="0">
                                <tr class="subheader dyn-color">
                                    <td style="width: 65%">
                                        <asp:Label ID="lblMasterContentHeader" runat="server" SkinID="DashboardText"></asp:Label>
                                    </td>
                                    <td style="width: 5%">
                                        <asp:Button ID="cmdAddTask" runat="server" OnClick="cmdAddTask_Click" />
                                    </td>
                                    <td style="width: 5%">
                                        <asp:Button ID="cmdDeleteTask" runat="server" OnClick="cmdDeleteTask_Click" />
                                    </td>
                                    <td style="width: 5%">
                                        <asp:Button ID="cmdCopyCheckListTo" runat="server" OnClick="cmdCopyCheckListTo_Click" />
                                    </td>
                                    <td style="width: 5%">
                                        <asp:Button ID="cmdAssignMultipleTasks" runat="server" OnClick="cmdAssignMultipleTasks_Click" />
                                    </td>                                  
                                    <td style="width: 5%">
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
                            <asp:GridView ID="dbgMasterContent" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgMasterContent_RowDataBound" ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                                 <asp:CheckBox ID="chkHeader" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                           <asp:CheckBox ID="chkSelect" runat="server" /><asp:HiddenField ID="hinhSelectID"
                                                            runat="server" />
                                                  
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                     <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderTask" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:HyperLink ID="lnkName" runat="server"></asp:HyperLink>
                                                        <asp:HiddenField ID="hinhTaskID" runat="server" />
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
                                                        <asp:Label ID="lblHeaderDesc" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblDescription" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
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
    <asp:HiddenField ID="hinhFolderPath" runat="server" />
</asp:Content>

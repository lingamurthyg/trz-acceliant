<%@ Page Title="" Language="C#" MasterPageFile="Reports.master" AutoEventWireup="true"
    CodeBehind="CreateReportList.aspx.cs" Inherits="Acceliant.Reports.CreateReportList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="UserListContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function CheckOtherIsCheckedByGVID(spanChk) {
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=dbgCreateReport.ClientID%>");
            var items = Parent.getElementsByTagName('input');
            for (i = 0; i < items.length; i++) {
                if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                    if (items[i].checked) {
                        items[i].checked = false;
                    }
                }
            }
        }
        function ClientCheck(gridView, strMsgRadio) {
            var valid = false;
            var gv = document.getElementById("<%=dbgCreateReport.ClientID%>");
            var items = gv.getElementsByTagName('input');
            for (i = 0; i < items.length; i++) {
                if (items[i].type == "radio") {
                    if (items[i].checked) {
                        valid = true;
                        break;
                    }
                }
            }
            if (!valid) {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsgRadio;
                 return valid;
             }
             return valid;
         }

    </script>
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0" align="center">
        <tr style="height: 20px">
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="1" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%">
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">&nbsp;&nbsp;<asp:Label ID="lblReportListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                        <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 20px;">
                        <td></td>
                    </tr>
                    <tr>
                        <asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                    </tr>
                    <tr>
                        <td>
                            <table style="width: 100%" cellpadding="0" cellspacing="0" border="0" class="table_border">
                                <tr class="subheader dyn-color">
                                    <td style="width: 88%">
                                        <asp:Label ID="lblChoose" runat="server" SkinID="DashboardText"></asp:Label>
                                    </td>
                                    <td style="width: 45%" class="tdnowrap" align="left"></td>
                                    <td align="right">
                                        <table style="width: 100%" cellpadding="2" cellspacing="2" align="right" border="0">
                                            <tr>
                                                <td style="width: 4%">
                                                    <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                                </td>
                                                <td style="width: 4%">
                                                    <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                                </td>

                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 3px;">
                                    <td></td>
                                </tr>
                                <tr>
                                    <td colspan="4" align="center">
                                        <asp:GridView ID="dbgCreateReport" runat="server" SkinID="RegularGridView" Width="100%"
                                            OnRowDataBound="dbgCreateReport_RowDataBound" AllowSorting="True" OnSorting="SortGrid"
                                            ShowHeaderWhenEmpty="True" OnRowCommand="dbgCreateReport_RowCommand">
                                            <Columns>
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
                                                                    <asp:LinkButton ID="lnkReportName" runat="server" CommandName="Sort" CommandArgument="REPORTDEFNNAME"
                                                                        SkinID="GridHeaderLink"></asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:RadioButton ID="radSelectDefns" GroupName="radDefinition" runat="server" onclick="javascript:CheckOtherIsCheckedByGVID(this);" />
                                                        <asp:Label ID="lblDefinitionName" runat="server" CommandName="definitionName" SkinID="GridRowLabel"
                                                            CommandArgument='<%# Eval("REPORTDEFNNAME")%>'></asp:Label>
                                                        <asp:HiddenField ID="hinhReportDefID" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <table cellspacing="4">
                                                            <tr>
                                                                <td>&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblReportDescription" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescription" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                        <asp:Label ID="lblDescriptionValues" runat="server" SkinID="GridRowLabel"></asp:Label><br />
                                                        <asp:Label ID="lblFilters" runat="server" SkinID="GridRowLabel"></asp:Label><br />
                                                        <asp:Label ID="lblFilterValues" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                        <asp:BulletedList ID="bltFilterValues" runat="server" CssClass="PageText">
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
                    <tr style="height: 50px;">
                        <td colspan="4">
                            <asp:Button ID="cmdOk" runat="server" OnClick="cmdOk_Click" />
                            <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <td colspan="4">&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

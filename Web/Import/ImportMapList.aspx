<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="Import.Master" CodeBehind="ImportMapList.aspx.cs" Inherits="Acceliant.Import.ImportMapList" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="ContentImportMapList" runat="server" ContentPlaceHolderID="cphImport">
    <script type="text/javascript">
        function getConfirmation() {
            var Decision = confirm("Are you sure want to delete this Import MapList ?");
            if (Decision)
                return true;
            else
                return false;
        }
    </script>
    <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table width="97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
                      {
                    %>
                    <tr style="height: 30px;">
                        <td></td>
                    </tr>
                    <%} %>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="middle" align="left" style="width: 100%" colspan="4">
                                        <table style="width: 99%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td valign="bottom">
                                                    <br />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="bottom">
                                                    <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                                                <img src="../images/ListPageIcon.png" style="width: 22px; height: 22px;" />
                                                            </td>
                                                            <td valign="middle" align="left" style="width: 27%">
                                                                <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                            </td>
                                                             <td valign="bottom" align="right" style="width: 70%;">
                                        <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                    </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                               <%-- <td align="left" style="width: 19%">
                                                    <asp:Label ID="lblMsgMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
                                                </td>--%>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <span>
                                            <asp:ValidationSummary ID="vsumimport" runat="server" CssClass="mandatory" />
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <span>
                                            <asp:Label ID="lblMsgStatus" runat="server" SkinID="MandatoryText"></asp:Label>&nbsp;
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4" style="width: 45%" height="300px" valign="top">
                                        <table width="100%" cellpadding="0" border="0">
                                            <tr>
                                                <td style="width: 100%" valign="top">
                                                    <table width="100%" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblMaplist" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="fielddetails_content" style="width: 100%;" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top" align="center">
                                                                            <asp:GridView ID="dbgImportMapList" runat="server" SkinID="RegularGridView" Width="100%"
                                                                                AllowSorting="True" ShowHeaderWhenEmpty="True" EmptyDataText="No data found" OnRowDataBound="dbgImportMapList_RowDataBound" OnRowCommand="dbgImportMapList_RowCommand">
                                                                                <Columns>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHMapName" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <%--<asp:Label ID="lblMapName" runat="server" SkinID="GridRowLabel"></asp:Label>--%>
                                                                                            <asp:HyperLink ID="lnkMapName" runat="server" SkinID="GridLink"></asp:HyperLink>
                                                                                         </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHMapDescription" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblMapDescription" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHCreationdate" runat="server" SkinID="GridHeaderLabel" ></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblCreationdate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHDelimiter" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblDelimiter" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <%--  <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHFiletype" runat="server" SkinID="GridHeaderLabel" Text="File Type"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblFiletype" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>--%>
                                                                                    <asp:TemplateField SortExpression="DELETE">
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4" border="0">
                                                                                                 <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHeaderDelete" runat="server" ForeColor="White"> </asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:ImageButton ID="imgBtnDelete" runat="server" Height="20px" OnClientClick="return getConfirmation();"
                                                                                                ImageAlign="AbsBottom" ImageUrl="../Images/delete.png" ToolTip="" CommandArgument='<%# Eval("MAPID")%>' CommandName="DELETEMAPLIST" />
                                                                                        </ItemTemplate>
                                                                                        <HeaderStyle Width="10%" />
                                                                                    </asp:TemplateField>
                                                                                </Columns>
                                                                            </asp:GridView>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="box_footer"></td>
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
                </table>
            </td>
        </tr>
        <tr style="height: 30px;">
            <td></td>
        </tr>
    </table>
</asp:Content>



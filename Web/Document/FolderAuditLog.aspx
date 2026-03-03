<%@ Page Title="" Language="C#" MasterPageFile="Document.master" AutoEventWireup="true"
    CodeBehind="FolderAuditLog.aspx.cs" Inherits="Acceliant.Documents.FolderAuditLog" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="FolderAuditLog" ContentPlaceHolderID="cphAdmin" runat="server">
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 20px">
            <td colspan="2">
                &#160;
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
                                        <%--<img src="../images/folderauditlog.png" style="width: 20px; height: 20px;" />--%>
                                         <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblMasterauditLog" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        &nbsp;<asp:Label ID="lblFolder" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 20px;">
                        <td style="width: 95%" class="mandatoryText">
                            <asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table style="width: 100%" cellpadding="0" cellspacing="0" border="0" class="table_border">
                                <tr class="subheader dyn-color">
                                    <td style="width: 95%">
                                        <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td style="width: 10%" class="tdnowrap">
                                                    <asp:Label ID="lblTrial" runat="server" SkinID="DashboardText"></asp:Label>
                                                </td>
                                                <td style="width: 10%" class="tdnowrap">
                                                    <asp:Label ID="lblSite" runat="server" SkinID="DashboardText"></asp:Label>
                                                </td>
                                                <td style="width: 10%" class="tdnowrap">
                                                    <asp:Label ID="lblInvestigator" runat="server" SkinID="DashboardText"></asp:Label>
                                                </td>
                                                <td style="width: 70%">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td>&nbsp;</td>
                                    <td style="width: 5%">
                                        <table style="width:100%" cellpadding="4" cellspacing="0" border="0">
                                            <tr>
                                                <td style="width: 4%" align="right">
                                                    <asp:Button ID="cmdBack" runat="server" onclick="cmdBack_Click" />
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
                                    <td>
                                        <asp:GridView ID="dbgFolderAuditLog" runat="server" SkinID="RegularGridView" Width="100%"
                                            OnRowDataBound="dbgFolderAuditLog_RowDataBound" AllowSorting="True" ShowHeaderWhenEmpty="True">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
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
                                                                    <asp:Label ID="lblHeaderDateTime" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        &nbsp;<asp:Label ID="lblDateTime" runat="server">&nbsp;</asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblHeaderComment" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        &nbsp;<asp:Label ID="lblComment" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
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
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
    </table>
</asp:Content>

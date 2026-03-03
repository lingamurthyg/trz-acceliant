<%@ Page Title="" Language="C#" MasterPageFile="~/Users/Users.master" AutoEventWireup="true" CodeBehind="NotifyStatus.aspx.cs" Inherits="Acceliant.NotifyGroups.NotifyStatus" %>
<asp:Content ID="NotifyStatusContent" ContentPlaceHolderID="cphAdmin" runat="server">
<table width="100%" cellpadding="0" cellspacing="0" style="height: 510px;">
<tr>
<td>
<table align="center" width="97%" cellpadding="0" cellspacing="0">
        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
        {
        %>
        <tr style="height: 30px">
            <td>
            </td>
        </tr>
        <%} %>
        <tr>
            <td valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr valign="middle">
                        <td colspan="4" align="left">
                            <table style="width: 100%;" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom"><br /></td>
                                </tr>
                                <tr>
                                    <td valign="bottom" align="left">
                                        <table style="width: 70%;" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="pageImage dyn-color" style="width:1%" nowrap>
                                                <img src="../images/ListPageIcon.png" style="width:20px;height:20px;" />
                                                </td>
                                                <td style="width: 90%" valign="bottom">
                                                    <asp:label id="lblNotificationStatus" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td align="left" style="width: 19%">
                                        <asp:label id="lblMsgMandatory" runat="server" skinid="MandatoryText"></asp:label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height:20px;">
                        <td colspan="4" valign="middle">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="left">
                            <table cellpadding="0" cellspacing="0" width="40%" border="0">
                            <tr>
                            <td align="left">
                            <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                <tr>
                                    <td valign="top" align="left">
                                        <asp:GridView ID="dbgSection" runat="server" SkinID="RegularGridView" Width="100%"
                                            OnRowDataBound="dbgStatus_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelect" runat="server" /><asp:HiddenField ID="hinhSeqId" runat="server" />
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="2%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <asp:Label ID="lblHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNotifyStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="98%" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left">
                                        <asp:GridView ID="dbgVisit" runat="server" SkinID="RegularGridView" Width="100%"
                                            OnRowDataBound="dbgStatus_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelect" runat="server" /><asp:HiddenField ID="hinhSeqId" runat="server" />
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="2%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <asp:Label ID="lblHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNotifyStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="98%" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left">
                                        <asp:GridView ID="dbgSubject" runat="server" SkinID="RegularGridView" Width="100%"
                                            OnRowDataBound="dbgStatus_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelect" runat="server" /><asp:HiddenField ID="hinhSeqId" runat="server" />
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="2%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <asp:Label ID="lblHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNotifyStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="98%" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                            </td>
                            </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height:20px;">
                        <td colspan="4" valign="middle">
                            <span>
                            <asp:Label ID="lblMsgStatus" runat="server" SkinID="MandatoryText"></asp:Label>&nbsp;
                            </span>
                        </td>
                    </tr>
                    <tr style="height:50px;">
                        <td colspan="4" valign="middle">
                            <table cellpadding="2" cellspacing="0" width="12%" border="0">
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdSetNotifyStatus" runat="server" OnClick="cmdSetNotifyStatus_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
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

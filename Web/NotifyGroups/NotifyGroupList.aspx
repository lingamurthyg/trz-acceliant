<%@ Page Title="" Language="C#" MasterPageFile="~/Users/Users.master" AutoEventWireup="true" CodeBehind="NotifyGroupList.aspx.cs" Inherits="Acceliant.NotifyGroups.NotifyGroupList" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="GroupListContent" ContentPlaceHolderID="cphAdmin" runat="server">    
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
        {
        %>
        <tr style="height: 30px;">
            <td>
                &nbsp;
            </td>
        </tr>
        <%} %>
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width:1%" nowrap>
                                    <img src="../images/ListPageIcon.png" style="width:22px;height:22px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:label id="lblGroupListHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                        <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height:10px;">
        <td>
        </td>
        </tr> 
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table cellpadding="2" cellspacing="2">
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdShow" runat="server" OnClick="cmdShow_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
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
                            <asp:GridView ID="dbgGroupList" runat="server" Width="100%" SkinID="RegularGridView"
                                OnRowDataBound="dbgGroupList_RowDataBound" AllowSorting="True"
                                OnSorting="SortGrid" ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField SortExpression="NAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtGroupName" runat="server" Width="180px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbGroupName" runat="server" CommandName="Sort" CommandArgument="NAME"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HyperLink ID="lnkGroupName" runat="server"></asp:HyperLink><asp:HiddenField
                                                ID="hinhGroupId" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="40%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SMTPADDRESS">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="lkbUsers" runat="server" CommandName="Sort" CommandArgument="SMTPADDRESS" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblUsers" runat="server" SkinId="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="59%" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                    </td>
                    </tr>
                    <tr>
                    <td>
                        <div class="table_footer"></div>
                    </td>
                    </tr>
                    <tr style="height:30px;">
                        <td valign="middle">
                            <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td align="left" valign="middle">
                                        <asp:Label ID="lblUserNameSearchResult" runat="server" SkinID="Note"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height:40px;">
        <td>
        </td>
        </tr>
    </table>
</asp:Content>

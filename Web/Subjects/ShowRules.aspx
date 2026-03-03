<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true"
    CodeBehind="ShowRules.aspx.cs" Inherits="Acceliant.Subjects.ShowRules" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="RuleDetail" ContentPlaceHolderID="cphSubjects" runat="server">

    <table style="width:100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
        {
        %>
        <tr style="height:30px;">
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
                                    <td class="pageImage dyn-color" style="width: 1%">
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblRuleListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                            <table cellpadding="0" cellspacing="0" style="width:100%" border="0">
                                <tr class="subheader dyn-color">
                                    <td class="mandatoryText" style="width:88%">
                                        <asp:Label ID="lblErrorMessage" runat="server" SkinID="Mandatory"></asp:Label>
                                    </td>
                                    <td align="right" style="width:12%">
                                        <table cellpadding="3" cellspacing="0" align="right" border="0">
                                            <tr>
                                                <td style="width: 4%">
                                                    <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                                </td>
                                                <td style="width: 4%">
                                                    <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                                </td>
                                                <td style="width: 4%">
                                                    <asp:Button ID="cmdBack" runat="server" OnClick="cmdBack_Click" />
                                                </td>
                                            </tr>
                                        </table>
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
                        <td>
                            <table style="width: 100%" cellpadding="0" cellspacing="0" border="0" class="table_border">
                                
                                <tr>
                                    <td colspan="4" align="center">
                                        <asp:GridView ID="dbgRuleDetailList" runat="server" SkinID="RegularGridView" Width="100%"
                                            AllowSorting="True" OnSorting="SortGrid" ShowHeaderWhenEmpty="True" OnRowDataBound="dbgRuleDetailList_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField SortExpression="RULEID">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4">
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtRuleID" runat="server" Width="80%"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:LinkButton ID="lnkRuleID" runat="server" CommandName="Sort" CommandArgument="RULEID"
                                                                        SkinID="GridHeaderLink"></asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRuleID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="7%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField SortExpression="RULENAME">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4">
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtRuleName" runat="server" Width="80%"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:LinkButton ID="lnkRuleName" runat="server" CommandName="Sort" CommandArgument="RULENAME"
                                                                        SkinID="GridHeaderLink"></asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRuleName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="10%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField SortExpression="RULETEXT" ItemStyle-Wrap="True">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4">
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtRuleText" runat="server" Width="80%"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:LinkButton ID="lnkRuleText" runat="server" CommandName="Sort" CommandArgument="RULETEXT"
                                                                        SkinID="GridHeaderLink"></asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRuleText" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="20%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField SortExpression="RULEDESC" ItemStyle-Wrap="True">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4">
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtRuleDesc" runat="server" Width="80%"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:LinkButton ID="lnkRuleDesc" runat="server" CommandName="Sort" CommandArgument="RULEDESC"
                                                                        SkinID="GridHeaderLink"></asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRuleDescription" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="30%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField SortExpression="APPROVALREQ">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4">
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtAppReq" runat="server" Width="80%"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:LinkButton ID="lnkAppReq" runat="server" CommandName="Sort" CommandArgument="APPROVALREQ"
                                                                        SkinID="GridHeaderLink"></asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblApprovalRequired" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="15%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField SortExpression="ISRULERETIRED">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4">
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtRuleRetired" runat="server" Width="80%"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:LinkButton ID="lnkRuleRetired" runat="server" CommandName="Sort" CommandArgument="ISRULERETIRED"
                                                                        SkinID="GridHeaderLink"></asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIsRuleRetired" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="15%" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                
                            </table>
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
                                        <asp:Label ID="lblRuleSearchResult" runat="server" SkinID="Note"></asp:Label>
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

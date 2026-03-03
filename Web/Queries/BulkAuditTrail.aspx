<%@ Page Title="" Language="C#" MasterPageFile="Queries.master" AutoEventWireup="true" CodeBehind="BulkAuditTrail.aspx.cs" Inherits="Acceliant.Queries.BulkAuditTrail" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="QueriesListContent" ContentPlaceHolderID="cphPageContent" runat="server">
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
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
                                        <img src="../images/ListPageIcon.png" style="width:22px;height:22px;"  />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText" Visible="True"></asp:Label>
                        </td>
                    </tr>
                </table>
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
                                        
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdBack" runat="server" OnClick="cmdBack_Click" />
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
                        <asp:GridView ID="dbgQueryList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgQueryList_RowDataBound" AllowSorting="True" OnSorting="SortGrid"
                                ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField SortExpression="SITEIDENTIFIER">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkSiteIdentifier" runat="server" CommandName="Sort" CommandArgument="SITEIDENTIFIER" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSiteIdentifier" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="QUERYID">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkQueryID" runat="server" CommandName="Sort" CommandArgument="QUERYID" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblQueryID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SUBJECTID">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkSubjectID" runat="server" CommandName="Sort" CommandArgument="SUBJECTID" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSubjectID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SUBJECTINITIALS">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkSubjectInitials" runat="server" CommandName="Sort" CommandArgument="SUBJECTINITIALS" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSubjectInitials" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="STATUS">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkStatus" runat="server" CommandName="Sort" CommandArgument="STATUS" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="RULENAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkRuleName" runat="server" CommandName="Sort" CommandArgument="RULENAME" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblRuleName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="VISITNAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkVisitName" runat="server" CommandName="Sort" CommandArgument="VISITNAME" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblVisitName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SECTIONNAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkSectionName" runat="server" CommandName="Sort" CommandArgument="SECTIONNAME" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSectionName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="TIMESTAMP">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkTimestamp" runat="server" CommandName="Sort" CommandArgument="TIMESTAMP" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTimestamp" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="LOGINID">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkLoginID" runat="server" CommandName="Sort" CommandArgument="LOGINID" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblLoginID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="COMMENTS">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkComments" runat="server" CommandName="Sort" CommandArgument="COMMENTS" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblComments" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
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
        <tr style="height: 40px;">
            <td>
            </td>
        </tr>
    </table>
</asp:Content>

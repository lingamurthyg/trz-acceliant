<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="TrackAuditTrail.aspx.cs" Inherits="Acceliant.Subjects.TrackAuditTrail" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="cphAuditTrail" ContentPlaceHolderID="cphSubjects" runat="server">
   <style>
    .dashboard_text {    
    margin-left: 10px;
    font-size: 14px;
    color: #FFFFFF;   
	float:none;
}
 </style>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
        <tr>
            <td valign="top">
                <table width="99%" cellpadding="0" border="0" align="right">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <asp:ValidationSummary ID="vsumGroups" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="tdnowrap">
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table border="0" cellpadding="2" cellspacing="1" style="width: 100%">
                                <tr valign="middle">                                    
                                    <td class="tdnowrap" width="50%" align="left">
                                        <asp:Label ID="lblSubjecID" runat="server" SkinID="DashBoardText"></asp:Label>
                                        <asp:Label ID="lblSubjectIDVal" runat="server" SkinID="DashBoardText"></asp:Label>
                                        &nbsp;<asp:Label ID="lblSiteID" runat="server" SkinID="DashBoardText"></asp:Label>
                                        <asp:Label ID="lblSiteIDVal" runat="server" SkinID="DashBoardText"></asp:Label>
                                        &nbsp;<asp:Label ID="lblInitials" runat="server" SkinID="DashBoardText"></asp:Label>
                                        <asp:Label ID="lblInitialsVal" runat="server" SkinID="DashBoardText"></asp:Label>
                                    </td>
                                    <td width="20%">
                                        <asp:Button ID="cmdPrev" runat="server" Text="<<" OnClick="cmdPrev_Click" />
                                        <asp:Button ID="cmdNext" runat="server" Text=">>" OnClick="cmdNext_Click" />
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
                            <asp:GridView ID="dbgAuditList" runat="server" Width="100%" OnRowDataBound="dbgAuditList_RowDataBound"
                                AllowSorting="True" ShowHeaderWhenEmpty="True" SkinID="RegularGridView" OnSorting="SortGrid">
                                <Columns>
                                    <asp:TemplateField SortExpression="VISITNAME">
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lnkHeaderVisitName" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="VISITNAME"></asp:LinkButton>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblVisitName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                   <asp:TemplateField SortExpression="SECTIONNAME">
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lnkHeaderSectionName" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="SECTIONNAME"></asp:LinkButton>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSectionName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="ACTIONSTATUS">
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lnkHeaderActionStatus" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="ACTIONSTATUS"></asp:LinkButton>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblActionStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="ACTIONDATE">
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lnkHeaderActionDate" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="ACTIONDATE"></asp:LinkButton>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblActionDate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="8%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="APPLYDATE">
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lnkHeaderApplyDate" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="APPLYDATE"></asp:LinkButton>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblApplyDate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-Wrap="false" SortExpression="USERID">
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lnkHeaderUser" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="USERID"></asp:LinkButton>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblUser" runat="server" SkinID="GridRowLabel"></asp:Label>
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
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
</asp:Content>
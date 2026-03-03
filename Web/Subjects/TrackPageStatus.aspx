<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="TrackPageStatus.aspx.cs" Inherits="Acceliant.Subjects.TrackPageStatus" %>
<asp:Content ID="TrackPage" ContentPlaceHolderID="cphSubjects" runat="server">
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
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblRuleListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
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
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 50%;" align="left" cellpadding="0" cellspacing="0" class="table_border"
                                border="0">
                                <tr>
                                    <td class="subheader dyn-color" align="right">
                                        <table border="0" cellpadding="2" cellspacing="1" style="width: 100%">
                                            <tr valign="middle">
                                                <td align="left">
                                                    <asp:Button ID="cmdMarkDuplicate" runat="server" Width="114px" Visible="false" OnClick="cmdMarkDuplicate_Click" />
                                                    <asp:Button ID="cmdMarkReReceive" runat="server" Width="119px" Visible="false" OnClick="cmdMarkReReceive_Click" />
                                                    <asp:Button ID="cmdYes" runat="server" Width="52px" OnClick="cmdYes_Click" Visible="false" />
                                                    <asp:Button ID="cmdNo" runat="server" Width="49px" OnClick="cmdNo_Click" Visible="false" />
                                                    <asp:Button ID="cmdCancel" runat="server" Width="61px" Visible="false" OnClick="cmdCancel_Click" />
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
                                    <td colspan="4" align="left">
                                        <table width="99%" border="0" cellpadding="2" cellspacing="0">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblReceiveMessage" SkinID="Note" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left">
                                        <asp:GridView ID="dbgTrackPageNotAllowed" runat="server" SkinID="RegularGridView"
                                            Width="100%" ShowHeaderWhenEmpty="True" OnRowDataBound="dbgTrackPageNotAllowed_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                        <asp:HiddenField ID="hinhCurrentStatus" runat="server" />
                                                    </ItemTemplate>
                                                    <HeaderStyle />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSubjectID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSectionName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr style="height: 10px;">
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left">
                                        <asp:GridView ID="dbgTrackPage" runat="server" SkinID="RegularGridView" Width="100%"
                                            ShowHeaderWhenEmpty="True" OnRowDataBound="dbgTrackPage_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                        <asp:HiddenField ID="hinhSectionId" runat="server" />
                                                        <asp:HiddenField ID="hinhCrfObjectID" runat="server" />
                                                    </ItemTemplate>
                                                    <HeaderStyle />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSubjectID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSectionName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPageNo" runat="server" SkinID="GridRowLabel"></asp:TextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle />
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
            </td>
        </tr>
    </table>
</asp:Content>

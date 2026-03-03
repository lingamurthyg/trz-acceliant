<%@ Page Title="" Language="C#" MasterPageFile="AccePRO.master" AutoEventWireup="true" CodeBehind="EProSectionList.aspx.cs" Inherits="Acceliant.AccePRO.EProSectionList" %>
<asp:Content ID="SectionListContent" ContentPlaceHolderID="cphePRO" runat="server">
<table width="100%" cellpadding="0" cellspacing="0" style="height: 510px;">
<tr>
<td>
<table align="center" width="97%" cellpadding="0" cellspacing="0" style="height: 510px;">
        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
        {
        %>
        <tr style="height: 60px">
            <td>
            </td>
        </tr>
        <%} %>
        <tr>
                        <td valign="middle" align="left" style="width:100%" colspan="4">
                            <table style="width: 99%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom"><br /></td>
                                </tr>
                                <tr>
                                    <td valign="bottom">
                                        <table cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="pageImage dyn-color" style="width:1%" nowrap>
                                                <img src="../images/AddPageIcon.png" style="width:20px;height:20px;" />
                                                </td>
                                                <td style="width: 80%" valign="bottom">
                                                    &nbsp;&nbsp;<asp:label id="lblHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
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
        <tr>
            <td valign="top">
                <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
            </td>
        </tr>
        <tr style="height:10px;" valign="top">
            <td>
            </td>
        </tr>
        <tr>
        <td>
        <table align="center" width="100%" cellpadding="2" cellspacing="0" border="0">
        <tr>
            <td valign="top" style="width: 48%">
                <table style="width: 100%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                    <tr>
                        <td class="box_header">
                            <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 85%">
                                        <asp:Label ID="lblAvailableSections" SkinID="DashboardText" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 3px">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                cellpadding="0" border="0">
                                <tr class="dashboard_content">
                                    <td valign="top">
                                        <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                            <tr>
                                                <td style="height: 15px;">
                                                <asp:Label ID="lblSecMessage" runat="server" SkinId="MandatoryText"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    
                                                    <div id="SecDiv" style="overflow: auto; width: 100%; height: 380px;">
                                                        <asp:GridView ID="dbgSectionList" SkinID="RegularGridView" runat="server" Width="100%"
                                                            OnRowDataBound="dbgSectionList_RowDataBound">
                                                            <Columns>
                                                                <asp:TemplateField SortExpression="SECTION_NAME">
                                                                    <HeaderTemplate>
                                                                        <asp:Label ID="lblSectionHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblSectionName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle Width="85%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <HeaderTemplate>
                                                                        <asp:Label ID="lblSelect" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="chkSelect" runat="server" />
                                                                        <asp:HiddenField ID="hdSectionId" Value='<%#DataBinder.Eval(Container.DataItem,"SECTION_ID") %>'
                                                                            runat="server" />
                                                                    </ItemTemplate>
                                                                    <ItemStyle Width="10%" HorizontalAlign="Center" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>                                                   
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td class="box_footer">
                        </td>
                    </tr>
                </table>
            </td>
            <td style="width: 4%" align="center" valign="middle">
                <table>
                    <tr>
                        <td>
                            <asp:Button ID="cmdAssign" runat="server" OnClick="cmdAssign_Click" Text="&gt;&gt;"
                                CausesValidation="False" UseSubmitBehavior="False" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button ID="cmdRemove" runat="server" OnClick="cmdRemove_Click" Text="&lt;&lt;"
                                CausesValidation="False" UseSubmitBehavior="False" />
                        </td>
                    </tr>
                </table>
            </td>
            <td valign="top" style="width: 48%">
            <table style="width: 100%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                    <tr>
                        <td class="box_header">
                            <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 85%">
                                        <asp:Label ID="lblEproSections" SkinID="DashboardText" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 3px">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                cellpadding="0" border="0">
                                <tr class="dashboard_content">
                                    <td valign="top">
                                        <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                            <tr>
                                                <td style="height: 15px;">
                                                    <asp:Label ID="lblEproMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    
                                                    <div id="eProSecDiv" style="overflow: auto; width: 100%; height: 380px;">
                                                        <asp:GridView ID="dbgEPROSection" SkinID="RegularGridView" runat="server"  Width="100%"
                                                            OnRowDataBound="dbgEPROSection_RowDataBound">
                                                            <Columns>
                                                                <asp:TemplateField SortExpression="SECTION_NAME">
                                                                    <HeaderTemplate>
                                                                        <asp:Label ID="lblSectionHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblSectionName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle Width="85%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                                    <HeaderTemplate>
                                                                        <asp:Label ID="lblSelect" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="chkSelect" runat="server" />
                                                                        <asp:HiddenField ID="hdSectionId" Value='<%#DataBinder.Eval(Container.DataItem,"SECTION_ID") %>'
                                                                            runat="server" />
                                                                    </ItemTemplate>
                                                                    <ItemStyle Width="10%" HorizontalAlign="Center" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>                                                   
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td class="box_footer">
                        </td>
                    </tr>
                </table>
        </td>
        </tr>
        </table>
        </td>
        </tr>
        <tr style="height:10px;" valign="top">
            <td>
            </td>
        </tr>
        <tr style="height:20px;" valign="top">
        <td valign="top" align="left">
            <table width="10%" cellpadding="2" cellspacing="0" border="0">
                <tr valign="top">
                    <td valign="top">
                        <asp:Button ID="cmdSubmit" runat="server" OnClick="cmdSubmit_Click" />
                    </td>
                    <td valign="top">
                        <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" CausesValidation="False" />
                    </td>
                </tr>
            </table>
        </td>
        </tr>
        <tr style="height:10px;" valign="top">
            <td>
            </td>
        </tr>
    </table>
</td>
</tr>
</table>
</asp:Content>

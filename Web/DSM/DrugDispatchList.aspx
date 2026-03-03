<%@ Page Title="" Language="C#" MasterPageFile="DSM.Master" AutoEventWireup="true" CodeBehind="DrugDispatchList.aspx.cs" Inherits="Acceliant.DSM.DrugDispatchList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="DrugDispatchList" ContentPlaceHolderID="cphDSM" runat="server">
    <script type="text/javascript">
        function OpenAuditTrialPage(strURL) {
            return ShowPopup(930, 500, strURL);
        }
    </script>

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
                                    <td style="width: 1%" class="pageImage dyn-color">
                                        <img src="../images/ListPageIcon.png" style="width: 22px; height: 22px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblDrugDispatchListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                    <td>&nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 10px;">
            <td></td>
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
                                        <asp:Button ID="cmdFilter" runat="server" Text="Button" OnClick="cmdFilter_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdReset" runat="server" Text="Button" OnClick="cmdReset_Click" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 3px;">
                        <td></td>
                    </tr>
                    <tr>
                        <td valign="top" align="center">
                            <asp:GridView ID="dbgGridDataList" runat="server" SkinID="RegularGridView" Width="100%"
                                AllowSorting="True" OnSorting="SortGrid" OnRowDataBound="dbgGridDataList_RowDataBound" ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField SortExpression="SHIPMENTNO">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtShipmentNo" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lnkShipmentNoHeader" runat="server" CommandName="Sort" CommandArgument="SHIPMENTNO"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkShipmentNo" runat="server"
                                                SkinID="GridLink"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SHIPMENTDATE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblShipmentDateHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblShipmentDate" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="INVESTIGATOR">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblInvestigatorHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblInvestigator" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SITEID">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblSITEIDHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSITEID" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="NOOFCONTAINERS">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblNOOFCONTAINERSHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblNOOFCONTAINERS" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="DISPATCHCONFIRM">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblDispatchConfirmHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDispatchConfirm" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblAuditTrial" runat="server" SkinID="GridHeaderText" Text="Audit"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imbAuditTrail" runat="server" ImageUrl="~/Images/audit.png" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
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
        <tr style="height: 50px;">
            <td></td>
        </tr>
    </table>
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="DSM.Master" AutoEventWireup="true" CodeBehind="DrugMasterList.aspx.cs" Inherits="Acceliant.DSM.DrugMasterList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphDSM" runat="server">
    <script type="text/javascript">
        function btnEditShow(lblcomment, txtcomment, editBtn, saveBtn, CancelBtn) {
            document.getElementById(lblcomment).style.display = 'none';
            document.getElementById(editBtn).style.display = 'none';
            document.getElementById(CancelBtn).style.display = '';
            document.getElementById(saveBtn).style.display = '';
            document.getElementById(txtcomment).style.display = '';
            return false;
        }
        function btnCancel(lblcomment, txtcomment, editBtn, saveBtn, CancelBtn) {
            document.getElementById(lblcomment).style.display = '';
            document.getElementById(editBtn).style.display = '';
            document.getElementById(CancelBtn).style.display = 'none';
            document.getElementById(saveBtn).style.display = 'none';
            document.getElementById(txtcomment).style.display = 'none';
            return false;
        }
        function ShowAlert(message) {
            alert(message);
            return false;
        }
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
                                        <asp:Label ID="lblTitle" runat="server" SkinID="HeaderText"></asp:Label>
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
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border" border="0">

                    <tr style="height: 3px;">
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <table width="50%" cellpadding="0" cellspacing="0" align="left" class="table_border">
                                <tr>
                                    <td>
                                        <asp:GridView ID="dbgContainerDetails" runat="server" Width="100%" OnRowDataBound="dbgContainerDetails_RowDataBound"
                                            ShowHeaderWhenEmpty="True" SkinID="RegularGridView">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <asp:Label ID="lblHdrReceived" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblReceived" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="33%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <asp:Label ID="lblHdrDispatched" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDispatched" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="33%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <asp:Label ID="lblHdrRemaining" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRemaining" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="33%" />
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
                    <tr style="height: 3px;">
                        <td></td>
                    </tr>
                    <tr>
                        <td valign="top" align="center">

                            <asp:GridView ID="dbgGridDataList" runat="server" SkinID="RegularGridView" Width="100%"
                                AllowSorting="True" OnSorting="SortGrid"
                                OnRowDataBound="dbgGridDataList_RowDataBound" ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField SortExpression="PROJECT">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblHProject" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkProjectNo" runat="server" SkinID="GridLink"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="7%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="RECEIPTDATE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblHRecDate" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblRecDate" runat="server" SkinID="GridLink"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="7%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="DSMMASTERID" Visible="false">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblDrugID" runat="server" SkinID="GridHeaderText" Visible="false"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDrugID" runat="server" Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="7%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="DRUGNAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblHDrug" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDrug" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="5%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="MANUFACTURER">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblHManufaturer" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblManufaturer" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="MANUFACBATCHNO">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblHManufaBatNo" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblManufaBatno" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="12%" />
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
                                                        <asp:Label ID="lblHExpiryRetestDate" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblExpiryRetestDate" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="TOTALNOOFCONTAINERS">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblHContainers" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblContainers" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="REMAININGCONTAINERS">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblHRemngContainers" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblRemngContainers" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="DEPOTNAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblHDepotName" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDepotName" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="DEPOTLOCATION">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblHLocationDepot" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblLocationDepot" runat="server"></asp:Label>

                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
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
                                        <HeaderStyle Width="5%" />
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

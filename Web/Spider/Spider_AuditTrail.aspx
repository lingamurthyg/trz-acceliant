<%@ Page Title="" Language="C#" MasterPageFile="Spider.master" AutoEventWireup="true" CodeBehind="Spider_AuditTrail.aspx.cs" Inherits="Acceliant.Spider.Spider_AuditTrail" EnableSessionState="true" smartNavigation="True" %>
<asp:Content ID="UserListContent" ContentPlaceHolderID="cphSpider" runat="server">
<table style="width: 100%; height: 620px;" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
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
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 47%;">
                                        <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 50%;">
                                    &#160;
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
                <table style="width: 99%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            &#160;
                        </td>
                    </tr>
                    <tr style="height: 3px;">
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center">
                            <div style="overflow: auto; height: 460px;">
                            <table style="width: 100%;" cellpadding="0" cellspacing="0">
                            <tr>
                            <td>
                                <asp:GridView ID="dbgAuditList" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                    SkinID="RegularGridView" Width="100%" ShowHeaderWhenEmpty="True">
                                    <Columns>
                                        <asp:BoundField DataField="LOGINID" ReadOnly="True" />
                                        <asp:BoundField DataField="ACTION" ReadOnly="True" />
                                        <asp:BoundField DataField="SQLNAME" ReadOnly="True" />
                                        <asp:BoundField DataField="TIMESTAMP" ReadOnly="True" SortExpression="TIMESTAMP" />
                                        <asp:BoundField DataField="DESCRIPTION" ReadOnly="True" SortExpression="DESCRIPTION">
                                            <ItemStyle Width="45%" />
                                        </asp:BoundField>
                                    </Columns>
                                    <PagerSettings Visible="False" />
                                </asp:GridView>
                            </td>
                            </tr>
                            <tr style="height: 10px;">
                                <td>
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
                            <td>
                            <table style="width: 20%" align="left" cellpadding="2" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <asp:LinkButton ID="lnkFirst" runat="server" SkinID="LinkButton" Visible="False" Text="First" CommandName="First"
                                            OnCommand="Navigate"><<</asp:LinkButton>
                                    </td>
                                    <td>
                                        <asp:LinkButton ID="lnkPrevious" runat="server" SkinID="LinkButton" Visible="False" Text="Previous" CommandName="Previous"
                                            OnCommand="Navigate"><</asp:LinkButton>
                                    </td>
                                    <td>
                                        <asp:LinkButton ID="lnkNext" runat="server" SkinID="LinkButton" Visible="False" Text="Next" CommandName="Next"
                                            OnCommand="Navigate">></asp:LinkButton>
                                    </td>
                                    <td>
                                        <asp:LinkButton ID="lnkLast" runat="server" SkinID="LinkButton" OnCommand="Navigate" CommandName="Last"
                                            Text="Last" Visible="False">>></asp:LinkButton>
                                    </td>
                                </tr>
                            </table>
                            </td>
                            </tr>
                            </table>
                        </td>
                    </tr>
                            </table>
                            </div>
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
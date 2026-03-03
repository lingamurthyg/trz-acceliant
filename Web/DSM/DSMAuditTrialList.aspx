<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="DSMAuditTrialList.aspx.cs" Inherits="Acceliant.DSM.DSMAuditTrialList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
<script type="text/javascript" src="../Scripts/jquery.min.js"></script>


<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px">
    <form id="hfrmDSMAuditTrialList" runat="server">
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
                                            <asp:Label ID="lblDSMAuditTrialHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                    AllowSorting="True" OnRowDataBound="dbgGridDataList_RowDataBound" ShowHeaderWhenEmpty="True">
                                    <Columns>
                                        <asp:TemplateField SortExpression="SNO">
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>&nbsp;                                              
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left" valign="baseline">
                                                            <asp:Label ID="lblSNoHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="2%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="FIELD">
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtField" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left" valign="baseline">
                                                            <asp:Label ID="lblFieldHeader" runat="server" CommandName="Sort" CommandArgument="SHIPMENTNO"
                                                                SkinID="GridHeaderLink"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblField" runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="18%" />
                                        </asp:TemplateField>

                                        <asp:TemplateField SortExpression="OLDVALUE">
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtOldValue" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left" valign="baseline">
                                                            <asp:Label ID="lblOldValueHeader" runat="server" CommandName="Sort" CommandArgument="SHIPMENTNO"
                                                                SkinID="GridHeaderLink"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <div style="white-space: normal; word-break: break-all; word-wrap: break-word;">
                                                    <asp:Label ID="lblOldValue" runat="server"></asp:Label>
                                                </div>

                                            </ItemTemplate>
                                            <HeaderStyle Width="20%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="NEWVALUE">
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtNewValue" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left" valign="baseline">
                                                            <asp:Label ID="lblNewValueHeader" runat="server" CommandName="Sort" CommandArgument="SHIPMENTNO"
                                                                SkinID="GridHeaderLink"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <div style="white-space: normal; word-break: break-all; word-wrap: break-word;">
                                                    <asp:Label ID="lblNewValue" runat="server"></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                            <HeaderStyle Width="20%" />
                                        </asp:TemplateField>

                                        <asp:TemplateField SortExpression="MODIFIEDBY">
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>&nbsp;                                              
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left" valign="baseline">
                                                            <asp:Label ID="lblModifiedByHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblModifiedBy" runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="20%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="MODIFIEDDATE">
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>&nbsp;                                              
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left" valign="baseline">
                                                            <asp:Label ID="lblModifiedDateHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblModifiedDate" runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="20%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewTopicDetail.aspx.cs" Inherits="Acceliant.Forum.ViewTopicDetail" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px">
    <form id="hfrmViewTopicDetail" runat="server">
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
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblForumHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
        <tr style="height: 3px">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 70%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="tdnowrap" style="width: 70%" align="left">
                                        <table style="width: 70%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblHeading" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                <td class="tdnowrap">
                                                    <table class="userdetails_content" style="width: 100%; height: 100px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td class="tdnowrap">
                                                                <table style="width: 100%" cellpadding="5" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 1%;">
                                                                        </td>
                                                                        <td style="width: 1%">
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 35%">
                                                                            <asp:Label ID="lblCreatedBy" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 63%">
                                                                            <asp:Label ID="lblCreatedbyValue" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;">
                                                                        </td>
                                                                        <td style="width: 1%">
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 35%">
                                                                            <asp:Label ID="lblDescription" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 63%">
                                                                            <asp:Label ID="lblDescriptionVal" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;">
                                                                        </td>
                                                                        <td style="width: 1%">
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 35%">
                                                                            <asp:Label ID="lblType" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 63%">
                                                                            <asp:Label ID="lblTypeVal" runat="server" SkinID="FieldText"></asp:Label>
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
                </table>
            </td>
        </tr>
        <tr>
            <td height="5px">
            </td>
        </tr>
        <asp:Panel ID="pnlRepliesCount" runat="server">
            <tr>
                <td>
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td>
                                <table style="width: 70%" align="left" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="tdnowrap" style="width: 70%" align="left">
                                            <table style="width: 70%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td class="box_header">
                                                        <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                            <tr>
                                                                <td style="width: 85%">
                                                                    <asp:Label ID="lblRepliedText" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                    <td class="tdnowrap">
                                                        <table class="userdetails_content" style="width: 100%; height: 150px" cellspacing="0"
                                                            cellpadding="0" border="0">
                                                            <tr class="dashboard_content">
                                                                <td class="tdnowrap">
                                                                    <table style="width: 100%" cellpadding="5" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td>
                                                                                <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                                                    <asp:Repeater ID="rptEditReply" runat="server" OnItemDataBound="rptEditReply_ItemDataBound">
                                                                                        <HeaderTemplate>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <tr>
                                                                                                <td height="10px">
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td width="3%" align="left">
                                                                                                    &nbsp;&nbsp;<asp:Label ID="lblRepliedEntry" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td width="10%" align="left">
                                                                                                    &nbsp;&nbsp;<asp:Label ID="lblUser" runat="server" Font-Bold="true" SkinID="FieldText"></asp:Label>:
                                                                                                    <asp:Label ID="lblUserVal" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td width="10%" align="left">
                                                                                                    &nbsp;&nbsp;<asp:Label ID="lblPostedOn" runat="server" Font-Bold="true" SkinID="FieldText"></asp:Label>
                                                                                                    <asp:Label ID="lblPostedVal" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </ItemTemplate>
                                                                                        <FooterTemplate>
                                                                                        </FooterTemplate>
                                                                                    </asp:Repeater>
                                                                                </table>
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
                    </table>
                </td>
            </tr>
        </asp:Panel>
        <tr>
            <td>
                <table width="100%" cellpadding="5" cellspacing="1" border="0">
                    <tr>
                        <td style="width: 1%">
                        </td>
                        <td>
                            <asp:Label ID="lblNoReplyMsg" runat="server" SkinID="Note"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhArticleID" runat="server" />
    <asp:HiddenField ID="hinhUserName" runat="server" />
    </form>
</body>
</html>

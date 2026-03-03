<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="DisplayPubNews.aspx.cs" Inherits="Acceliant.News.DisplayPubNews" %>
<asp:Content ID="DisplayPubNewsContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <table width="100%" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td valign="top">
                <table align="center" width="97%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td style="width: 80%" valign="bottom">
                                        &nbsp;&nbsp;<asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="left" style="width: 19%">
                            &#160;
                        </td>
                    </tr>
                    <tr style="height:10px;">
                    <td>
                    </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                            </span>
                        </td>
                    </tr>
                    <asp:Panel ID="pnlNews" runat="server">
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td colspan="3" height="180px" valign="top">
                                        <table style="width: 90%" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 98%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 50%" align="left">
                                                                            <asp:Label ID="lblPublishedDateTime" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 50%" align="right">
                                                                            <asp:Label ID="lblSubmittedBy" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                                    <td style="height: 5px;">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 2%">
                                                                                    </td>
                                                                                    <td style="width: 98%" colspan="3">
                                                                                        <asp:Label ID="lblNewsTitle" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr height="28px">
                                                                                    <td style="width: 2%">
                                                                                    </td>
                                                                                    <td style="width: 98%" colspan="3">
                                                                                        &#160;
                                                                                    </td>
                                                                                </tr>

                                                                                <tr>
                                                                                    <td style="width: 2%">
                                                                                    </td>
                                                                                    <td style="width: 98%" colspan="3">
                                                                                        <asp:Label ID="lblNewsDesc" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="height: 5px;">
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
                                <tr style="height: 10px;" valign="top">
                                    <td>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    </asp:Panel>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

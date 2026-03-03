<%@ Page Title="" Language="C#" MasterPageFile="VisitReminder.master" AutoEventWireup="true"
    CodeBehind="VisitReminderReportView.aspx.cs" Inherits="Acceliant.Portal.VisitReminderReportView" %>

<asp:Content ID="ContentVisitReminder" ContentPlaceHolderID="cphVisitReminder" runat="server">
    <table width="100%" cellpadding="0" cellspacing="0" class="TableBorder" style="height: 510px;">
        <tr>
            <td class="RightTableHeaderTop" valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 28px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);"
                        valign="middle">
                        <td colspan="4" align="left">
                            <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                <tr>
                                    <td valign="middle" align="left" class="ImageColumnWidth">
                                        <img style="vertical-align: bottom" alt="" height="20px" src="../Images/lnb_users_n.png" />
                                    </td>
                                    <td valign="middle" align="left" style="width: 30%" class="RightTableHeaderTop">
                                        <asp:Label ID="lblHeading" runat="server" SkinID="HeaderText"></asp:Label>
                                    </td>
                                    <td align="right" style="width: 68%">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:Label ID="lblMessage" runat="server" SkinID="Mandatory"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:PlaceHolder ID="plcHolder" runat="server"></asp:PlaceHolder>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

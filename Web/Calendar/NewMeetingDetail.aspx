<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="NewMeetingDetail.aspx.cs" Inherits="Acceliant.Calendar.NewMeetingDetail" %>
<asp:Content ID="NewMeetingDetailContent" ContentPlaceHolderID="cphAdmin" runat="server">
<script language="javascript" type="text/javascript">
    function availDetails(statusURL) {
        //window.open(statusURL, "Status", "width=275,height=250,top=100,bottom=50,left=100,right=15,menubar=no,location=no,scrollbars=yes,resizable=yes");
        ShowPopup(400, 300, statusURL);
    }
</script>
<table width="100%" cellpadding="0" cellspacing="0" style="height: 510px;">
<tr>
<td>
<table align="center" width="97%" cellpadding="0" cellspacing="0" style="height: 510px;">
        <tr>
                <td valign="middle" align="left" style="width:100%" colspan="4">
                    <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td valign="bottom"><br /></td>
                        </tr>
                        <tr>
                            <td valign="bottom">
                                <table cellpadding="1" cellspacing="0" border="0">
                                    <tr>
                                        <td class="pageImage dyn-color" style="width:1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width:20px;height:20px;" />
                                        </td>
                                        <td style="width: 80%" valign="bottom">
                                            <asp:label id="lblHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="right" style="width: 19%">
                                <asp:label id="lblMsgMandatory" runat="server" skinid="MandatoryText"></asp:label>
                            </td>
                        </tr>
                    </table>
            </td>
        </tr>  
        <tr style="height:5px;" valign="top">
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
        <tr>
            <td valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td colspan="3" height="180px" valign="top">
                            <table style="width: 45%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblTableHeading" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                <table style="width: 100%;" align="left" cellpadding="3" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="height:5px;">
                                                                        </td>
                                                                    </tr>
                                                        <tr>
                                                            <td style="width: 1%">
                                                            &#160;
                                                            </td>
                                                            <td style="width: 20%">
                                                                <asp:Label ID="lblMeetingTitleLabel" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 9%">
                                                                :
                                                            </td>
                                                            <td style="width: 70%">
                                                            <asp:Label ID="lblMeetingTitle" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%">
                                                            &#160;
                                                            </td>
                                                            <td style="width: 20%">
                                                                <asp:Label ID="lblInviteesLabel" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 9%">
                                                                :
                                                            </td>
                                                            <td style="width: 70%">
                                                            <asp:Label ID="lblInvitees" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%">
                                                            &#160;
                                                            </td>
                                                            <td style="width: 20%">
                                                                <asp:Label ID="lblDateLabel" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 9%">
                                                                :
                                                            </td>
                                                            <td style="width: 70%">
                                                            <asp:Label ID="lblDate" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%">
                                                            &#160;
                                                            </td>
                                                            <td style="width: 20%">
                                                                <asp:Label ID="lblStrTimeLabel" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 9%">
                                                                :
                                                            </td>
                                                            <td style="width: 70%">
                                                            <asp:Label ID="lblStrTime" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%">
                                                            &#160;
                                                            </td>
                                                            <td style="width: 20%">
                                                                <asp:Label ID="lblDurationLabel" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 9%">
                                                                :
                                                            </td>
                                                            <td style="width: 70%">
                                                            <asp:Label ID="lblDuration" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%">
                                                            &#160;
                                                            </td>
                                                            <td style="width: 20%">
                                                                <asp:Label ID="lblDescLabel" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 9%">
                                                                :
                                                            </td>
                                                            <td style="width: 70%">
                                                            <asp:Label ID="lblDesc" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                        </tr>


                                            <tr style="height: 10px;" valign="top">
                                                <td>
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
                                    <asp:Button ID="cmdAccept" runat="server" OnClick="cmdAccept_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="cmdDecline" runat="server" OnClick="cmdDecline_Click" />
                                </td>
                                <td valign="top">
                                    <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="False" />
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
</td>
</tr>
</table>
</asp:Content>

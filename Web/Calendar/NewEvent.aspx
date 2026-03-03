<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="NewEvent.aspx.cs" Inherits="Acceliant.Calendar.NewEvent" %>
<asp:Content ID="NewEventContent" ContentPlaceHolderID="cphAdmin" runat="server">
<script language="javascript" type="text/javascript">
    function availDetails(statusURL) {
        //window.open(statusURL, "Status", "width=275,height=250,top=100,bottom=50,left=100,right=15,menubar=no,location=no,scrollbars=yes,resizable=yes");
        ShowPopup(400, 300, statusURL);
        return false;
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
                            <table style="width: 50%" cellspacing="0" cellpadding="0" border="0">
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
                                                                <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="height:5px;">
                                                                        </td>
                                                                    </tr>
                                            <tr>
                                                <td style="width: 1%">
                                                    &#160;
                                                </td>
                                                <td style="width: 20%">
                                                    <asp:Label ID="lblTitleLabel" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td style="width: 9%">
                                                    :
                                                </td>
                                                <td style="width: 70%">
                                                    <asp:Label ID="lblTitle" runat="server" SkinID="FieldText"></asp:Label>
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
                                                <table cellspacing="0" cellpadding="0" width="100%" align="left">
                                                <tr>
                                                <td valign="top">
                                                <asp:Label ID="lblInvitees" runat="server" SkinID="FieldText"></asp:Label>&#160;
                                                </td>
                                                <td valign="top">
                                                <asp:Button ID="cmdAvailability" runat="server" />
                                                </td>
                                                </tr>
                                                </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 1%">
                                                    &#160;
                                                </td>
                                                <td style="width: 20%">
                                                    <asp:Label ID="lblSenderLabel" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td style="width: 9%">
                                                    :
                                                </td>
                                                <td style="width: 70%">
                                                    <asp:Label ID="lblSender" runat="server" SkinID="FieldText"></asp:Label>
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
                                                    <asp:Label ID="lblStartTimeLabel" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td style="width: 9%">
                                                    :
                                                </td>
                                                <td style="width: 70%">
                                                    <asp:Label ID="lblStartTime" runat="server" SkinID="FieldText"></asp:Label>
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
                                            <tr>
                                                <td colspan="4" align="left">
                                                    <asp:Panel ID="pnlReminder" runat="server">
                                                        <table width="100%" border="0" cellspacing="1" cellpadding="0">
                                                            <tr>
                                                                <td style="width: 2%">
                                                                    &#160;
                                                                </td>
                                                                <td style="width: 22%">
                                                                    <asp:Label ID="lblReminderLabel" runat="server" SkinID="FieldText"></asp:Label>
                                                                </td>
                                                                <td style="width: 7%">
                                                                    :
                                                                </td>
                                                                <td style="width: 69%">
                                                                    <table style="width: 90%;" cellpadding="1" cellspacing="0" border="0">
                                                                    <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblSendAReminder" runat="server" SkinID="FieldText"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:dropdownlist id="cboReminder" runat="server">
															            <asp:ListItem Value="0">----</asp:ListItem>
															            <asp:ListItem Value="15">15 minutes</asp:ListItem>
															            <asp:ListItem Value="30">30 minutes</asp:ListItem>
															            <asp:ListItem Value="60">1 hour</asp:ListItem>
															            <asp:ListItem Value="120">2 hours</asp:ListItem>
															            <asp:ListItem Value="180">3 hours</asp:ListItem>
															            <asp:ListItem Value="360">6 hours</asp:ListItem>
															            <asp:ListItem Value="720">12 hours</asp:ListItem>
															            <asp:ListItem Value="1440">1 day</asp:ListItem>
															            <asp:ListItem Value="2880">2 days</asp:ListItem>
															            <asp:ListItem Value="4320">3 days</asp:ListItem>
															            <asp:ListItem Value="5760">4 days</asp:ListItem>
															            <asp:ListItem Value="7200">5 days</asp:ListItem>
															            <asp:ListItem Value="8640">6 days</asp:ListItem>
															            <asp:ListItem Value="10080">7 days</asp:ListItem>
															            <asp:ListItem Value="11520">8 days</asp:ListItem>
															            <asp:ListItem Value="12960">9 days</asp:ListItem>
															            <asp:ListItem Value="14400">10 days</asp:ListItem>
															            <asp:ListItem Value="15840">11 days</asp:ListItem>
															            <asp:ListItem Value="17280">12 days</asp:ListItem>
															            <asp:ListItem Value="18720">13 days</asp:ListItem>
															            <asp:ListItem Value="20160">14 days</asp:ListItem>
														                </asp:dropdownlist>
                                                                    </td>
                                                                    <td>
                                                                        <asp:Label ID="lblBeforeEvent" runat="server" SkinID="FieldText"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:button id="cmdReminder" Runat="server" onclick="cmdReminder_Click"></asp:button>
                                                                    </td>
                                                                    </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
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
                        <table width="15%" cellpadding="1" cellspacing="0" border="0">
                            <tr valign="top">
                                <td valign="top">
                                    <asp:Button ID="cmdUpdate" runat="server" onclick="cmdUpdate_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="cmdDelete" runat="server" onclick="cmdDelete_Click" />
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
<tr style="height:30px;">
    <td>
    </td>
</tr>
</table>
</asp:Content>

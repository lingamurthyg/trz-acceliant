<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="WeeklyEvents.aspx.cs" Inherits="Acceliant.Calendar.WeeklyEvents" %>
<asp:Content ID="WeeklyContent" ContentPlaceHolderID="cphAdmin" runat="server">
<script language="javascript" type="text/javascript">
    function CheckVisitReminder() {
        if (document.getElementById("<%=hinhVisitReminder.ClientID%>").value == "1") {
            //            var navurl;
            //            var navframe;
            //            navurl = '../CTForms/mainframe.asp?LoginID=<%=LoginId%>&TrialName=<%=Trialname%>&CRFObjectID=<%=CRFObjectId%>&TranID=CTW100&SiteID=<%=SiteId%>&SessionID=<%=SessionId%>';
            //            navframe = 'middle';
            //            window.open(navurl, navframe);
        }
    }
</script>
<table style="width:100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom"> 
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                            <td class="pageImage dyn-color" style="width:1%" nowrap>
                            <img src="../images/ListPageIcon.png" style="width:20px;height:20px;" />
                            </td>
                            <td valign="bottom" align="left" style="width: 67%;">
                                <table style="width: 40%" align="left" cellpadding="2" cellspacing="0" border="0">
                                <tr>
                                <td>
                                    <asp:Label ID="lblWeekOf" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblDate" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                </td>
                                <td>
                                    <asp:ImageButton ID="imbPrev" runat="server" ImageUrl="../images/medPrev1.png" OnClick="imbPrev_Click" />
                                </td>
                                <td>
                                    <asp:ImageButton ID="imbNext" runat="server" ImageUrl="../images/medNext1.png" OnClick="imbNext_Click" />
                                </td>
                                </tr>
                                </table>
                            </td>
                            <td valign="bottom" align="right" style="width: 30%;">
                                <asp:Label ID="lblOverlappedMeeting" runat="server" SkinID="MandatoryText"></asp:Label>
                            </td>
                            </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height:10px;">
        <td>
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
                                    <asp:button id="cmdCreateAppointment" runat="server" onclick="cmdCreateAppointment_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr style="height: 3px;">
                    <td>
                    </td>
                </tr>
            <tr>
            <td>
                <div style="overflow: auto; height: 480px;">
                    <table border="0" width="100%" cellspacing="0" cellpadding="2">
                        <tbody>
                            <tr>
                                <td style="height: 25px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);">
                                    <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click" SkinID="LinkButton"></asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td height="20" width="50%">
                                    <!-- Code for binding data using placeholder 
							<asp:placeholder id="PlaceHolder1" runat="server"></asp:placeholder>-->
                                    <!--Code for binding data using Repeater Control -->
                                    <asp:Repeater ID="MyRepeater11" runat="server" OnItemCommand="MyRepeater11_ItemCommand"
                                        OnItemDataBound="MyRepeater11_ItemDataBound">
                                        <ItemTemplate>
                                            <table width="100%" border="0" cellspacing="2" cellpadding="2">
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="pnl11" runat="server">
                                                            <asp:Label ID="lblmeet11" runat="server" SkinID="FieldText" Text='<%#DataBinder.Eval(Container.DataItem,"meeting")%>'>
                                                            </asp:Label>
                                                            <asp:Image ImageUrl="../Images/meeting.png" runat="server" ID="imgmeeting11"></asp:Image>
                                                            <asp:Image ImageUrl="../images/repeat.png" runat="server" ID="imgRepeat11"></asp:Image>
                                                            <asp:LinkButton ID="lbtnevntnm11" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventname")%>'
                                                                CommandName="details" SkinID="LinkButton">
                                                            </asp:LinkButton>&nbsp;&nbsp;
                                                            <asp:LinkButton ID="lbtDelete11" runat="server"
                                                                CommandName="delAppointment" SkinID="LinkButton">
                                                                <asp:Image ImageUrl="../Images/delete.png" runat="server" ID="imgDelete11" BorderStyle="None"></asp:Image>
                                                            </asp:LinkButton>
                                                            <asp:Label ID="lblf11" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"flag")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbleid11" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblid11" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"loginid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbltid11" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"trialname")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblType11" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetprivacytype")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblrepeat11" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetrepfreq")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                        </asp:Panel>
                                                    </td>
                                            </table>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <asp:Label ID="lblNothingscheduled11" runat="server" SkinID="Note"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 25px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);">
                                    <asp:LinkButton ID="LinkButton2" runat="server" OnClick="LinkButton2_Click" SkinID="LinkButton"></asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td height="20">
                                    <asp:Repeater ID="MyRepeater12" runat="server" OnItemCommand="MyRepeater12_ItemCommand"
                                        OnItemDataBound="MyRepeater12_ItemDataBound">
                                        <ItemTemplate>
                                            <table width="100%" border="0" cellspacing="2" cellpadding="2">
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="pnl12" runat="server">
                                                            <asp:Label ID="lblmeet12" runat="server" SkinID="FieldText" Text='<%#DataBinder.Eval(Container.DataItem,"meeting")%>'
                                                                >
                                                            </asp:Label>
                                                            <asp:Image ImageUrl="../Images/meeting.png" runat="server" ID="imgmeeting12"></asp:Image>
                                                            <asp:Image ImageUrl="../images/repeat.png" runat="server" ID="imgRepeat12"></asp:Image>
                                                            <asp:LinkButton ID="lbtnevntnm12" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventname")%>'
                                                                CommandName="details" SkinID="LinkButton">
                                                            </asp:LinkButton>&nbsp;&nbsp;
                                                            <asp:LinkButton ID="lbtDelete12" runat="server" 
                                                                CommandName="delAppointment" SkinID="LinkButton">
                                                                <asp:Image ImageUrl="../Images/delete.png" runat="server" ID="imgDelete12" BorderStyle="None"></asp:Image>
                                                            </asp:LinkButton>
                                                            <asp:Label ID="lblf12" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"flag")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbleid12" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblid12" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"loginid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbltid12" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"trialname")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblType12" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetprivacytype")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblrepeat12" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetrepfreq")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <asp:Label ID="lblNothingscheduled12" runat="server" SkinID="Note"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 25px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);">
                                    <asp:LinkButton ID="LinkButton3" runat="server" OnClick="LinkButton3_Click" SkinID="LinkButton"></asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td height="20">
                                    <asp:Repeater ID="MyRepeater13" runat="server" OnItemCommand="MyRepeater13_ItemCommand"
                                        OnItemDataBound="MyRepeater13_ItemDataBound">
                                        <ItemTemplate>
                                            <table width="100%" border="0" cellspacing="2" cellpadding="2">
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="pnl13" runat="server">
                                                            <asp:Label ID="lblmeet13" runat="server" SkinID="FieldText" Text='<%#DataBinder.Eval(Container.DataItem,"meeting")%>'
                                                                >
                                                            </asp:Label>
                                                            <asp:Image ImageUrl="../Images/meeting.png" runat="server" ID="imgmeeting13"></asp:Image>
                                                            <asp:Image ImageUrl="../images/repeat.png" runat="server" ID="imgRepeat13"></asp:Image>
                                                            <asp:LinkButton ID="lbtnevntnm13" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventname")%>'
                                                                CommandName="details" SkinID="LinkButton">
                                                            </asp:LinkButton>&nbsp;&nbsp;
                                                            <asp:LinkButton ID="lbtDelete13" runat="server" 
                                                                CommandName="delAppointment" SkinID="LinkButton">
                                                                <asp:Image ImageUrl="../Images/delete.png" runat="server" ID="imgDelete13" BorderStyle="None"></asp:Image>
                                                            </asp:LinkButton>
                                                            <asp:Label ID="lblf13" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"flag")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbleid13" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblid13" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"loginid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbltid13" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"trialname")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblType13" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetprivacytype")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblrepeat13" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetrepfreq")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <asp:Label ID="lblNothingscheduled13" runat="server" SkinID="Note"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 25px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);">
                                    <asp:LinkButton ID="LinkButton4" runat="server" OnClick="LinkButton4_Click" SkinID="LinkButton"></asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td height="20">
                                    <asp:Repeater ID="MyRepeater14" runat="server" OnItemCommand="MyRepeater14_ItemCommand"
                                        OnItemDataBound="MyRepeater14_ItemDataBound">
                                        <ItemTemplate>
                                            <table width="100%" border="0" cellspacing="2" cellpadding="2">
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="pnl14" runat="server">
                                                            <asp:Label ID="lblmeet14" runat="server" SkinID="FieldText" Text='<%#DataBinder.Eval(Container.DataItem,"meeting")%>'
                                                                >
                                                            </asp:Label>
                                                            <asp:Image ImageUrl="../Images/meeting.png" runat="server" ID="imgmeeting14"></asp:Image>
                                                            <asp:Image ImageUrl="../images/repeat.png" runat="server" ID="imgRepeat14"></asp:Image>
                                                            <asp:LinkButton ID="lbtnevntnm14" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventname")%>'
                                                                CommandName="details" SkinID="LinkButton">
                                                            </asp:LinkButton>&nbsp;&nbsp;
                                                            <asp:LinkButton ID="lbtDelete14" runat="server" 
                                                                CommandName="delAppointment" SkinID="LinkButton">
                                                                <asp:Image ImageUrl="../Images/delete.png" runat="server" ID="imgDelete14" BorderStyle="None"></asp:Image>
                                                            </asp:LinkButton>
                                                            <asp:Label ID="lblf14" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"flag")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbleid14" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblid14" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"loginid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbltid14" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"trialname")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblType14" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetprivacytype")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblrepeat14" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetrepfreq")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                        </asp:Panel>
                                                    </td>
                                            </table>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <asp:Label ID="lblNothingscheduled14" runat="server" SkinID="Note"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 25px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);">
                                    <asp:LinkButton ID="LinkButton5" runat="server" OnClick="LinkButton5_Click" SkinID="LinkButton"></asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td height="20">
                                    <asp:Repeater ID="MyRepeater15" runat="server" OnItemCommand="MyRepeater15_ItemCommand"
                                        OnItemDataBound="MyRepeater15_ItemDataBound">
                                        <ItemTemplate>
                                            <table width="100%" border="0" cellspacing="2" cellpadding="2">
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="pnl15" runat="server">
                                                            <asp:Label ID="lblmeet15" runat="server" SkinID="FieldText" Text='<%#DataBinder.Eval(Container.DataItem,"meeting")%>'
                                                                >
                                                            </asp:Label>
                                                            <asp:Image ImageUrl="../Images/meeting.png" runat="server" ID="imgmeeting15"></asp:Image>
                                                            <asp:Image ImageUrl="../images/repeat.png" runat="server" ID="imgRepeat15"></asp:Image>
                                                            <asp:LinkButton ID="lbtnevntnm15" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventname")%>'
                                                                CommandName="details" SkinID="LinkButton">
                                                            </asp:LinkButton>&nbsp;&nbsp;
                                                            <asp:LinkButton ID="lbtDelete15" runat="server" 
                                                                CommandName="delAppointment" SkinID="LinkButton">
                                                                <asp:Image ImageUrl="../Images/delete.png" runat="server" ID="imgDelete15" BorderStyle="None"></asp:Image>
                                                            </asp:LinkButton>
                                                            <asp:Label ID="lblf15" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"flag")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbleid15" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblid15" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"loginid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbltid15" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"trialname")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblType15" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetprivacytype")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblrepeat15" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetrepfreq")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                        </asp:Panel>
                                                    </td>
                                            </table>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <asp:Label ID="lblNothingscheduled15" runat="server" SkinID="Note"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 25px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);">
                                    <asp:LinkButton ID="LinkButton6" runat="server" OnClick="LinkButton6_Click" SkinID="LinkButton"></asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td height="20">
                                    <asp:Repeater ID="MyRepeater16" runat="server" OnItemCommand="MyRepeater16_ItemCommand"
                                        OnItemDataBound="MyRepeater16_ItemDataBound">
                                        <ItemTemplate>
                                            <table width="100%" border="0" cellspacing="2" cellpadding="2">
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="pnl16" runat="server">
                                                            <asp:Label ID="lblmeet16" runat="server" SkinID="FieldText" Text='<%#DataBinder.Eval(Container.DataItem,"meeting")%>'
                                                                >
                                                            </asp:Label>
                                                            <asp:Image ImageUrl="../Images/meeting.png" runat="server" ID="imgmeeting16"></asp:Image>
                                                            <asp:Image ImageUrl="../images/repeat.png" runat="server" ID="imgRepeat16"></asp:Image>
                                                            <asp:LinkButton ID="lbtnevntnm16" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventname")%>'
                                                                CommandName="details" SkinID="LinkButton">
                                                            </asp:LinkButton>&nbsp;&nbsp;
                                                            <asp:LinkButton ID="lbtDelete16" runat="server" 
                                                                CommandName="delAppointment" SkinID="LinkButton">
                                                                <asp:Image ImageUrl="../Images/delete.png" runat="server" ID="imgDelete16" BorderStyle="None"></asp:Image>
                                                            </asp:LinkButton>
                                                            <asp:Label ID="lblf16" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"flag")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbleid16" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblid16" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"loginid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbltid16" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"trialname")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblType16" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetprivacytype")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblrepeat16" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetrepfreq")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                        </asp:Panel>
                                                    </td>
                                            </table>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <asp:Label ID="lblNothingscheduled16" runat="server" SkinID="Note"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 25px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);">
                                    <asp:LinkButton ID="LinkButton7" runat="server" OnClick="LinkButton7_Click" SkinID="LinkButton"></asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td height="20">
                                    <asp:Repeater ID="MyRepeater17" runat="server" OnItemCommand="MyRepeater17_ItemCommand"
                                        OnItemDataBound="MyRepeater17_ItemDataBound">
                                        <ItemTemplate>
                                            <table width="100%" border="0" cellspacing="2" cellpadding="2">
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="pnl17" runat="server">
                                                            <asp:Label ID="lblmeet17" runat="server" SkinID="FieldText" Text='<%#DataBinder.Eval(Container.DataItem,"meeting")%>'
                                                                >
                                                            </asp:Label>
                                                            <asp:Image ImageUrl="../Images/meeting.png" runat="server" ID="ingmeeting17"></asp:Image>
                                                            <asp:Image ImageUrl="../images/repeat.png" runat="server" ID="imgRepeat17"></asp:Image>
                                                            <asp:LinkButton ID="lbtnevntnm17" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventname")%>'
                                                                CommandName="details" SkinID="LinkButton">
                                                            </asp:LinkButton>&nbsp;&nbsp;
                                                            <asp:LinkButton ID="lbtDelete17" runat="server" 
                                                                CommandName="delAppointment" SkinID="LinkButton">
                                                                <asp:Image ImageUrl="../Images/delete.png" runat="server" ID="imgDelete17" BorderStyle="None"></asp:Image>
                                                            </asp:LinkButton>
                                                            <asp:Label ID="lblf17" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"flag")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbleid17" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblid17" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"loginid")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lbltid17" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"trialname")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblType17" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetprivacytype")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                            <asp:Label ID="lblrepeat17" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetrepfreq")%>'
                                                                Visible="False">
                                                            </asp:Label>
                                                        </asp:Panel>
                                                    </td>
                                            </table>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <asp:Label ID="lblNothingscheduled17" runat="server" SkinID="Note"></asp:Label>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </td>
        </tr>
                <tr style="height: 3px;">
                    <td>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    </table>
    <asp:HiddenField ID="hinhEventId" runat="server" />
    <asp:HiddenField ID="hinhDate" runat="server" />
    <asp:HiddenField ID="hinhVisitReminder" runat="server" />
    <asp:HiddenField ID="hinhOne" runat="server" />
    <asp:HiddenField ID="hinhTwo" runat="server" />
    <asp:HiddenField ID="hinhThree" runat="server" />
    <asp:HiddenField ID="hinhFour" runat="server" />
    <asp:HiddenField ID="hinhFive" runat="server" />
    <asp:HiddenField ID="hinhSix" runat="server" />
    <asp:HiddenField ID="hinhSeven" runat="server" />
</asp:Content>

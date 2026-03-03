<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="CalendarYear.aspx.cs" Inherits="Acceliant.Calendar.CalendarYear" %>
<asp:Content ID="YearContent" ContentPlaceHolderID="cphAdmin" runat="server">
<table style="width:100%" align="center" cellpadding="0" cellspacing="0" border="0">
<tr>
<td>
<table cellpadding="0" cellspacing="0" width="97%" align="center" border="0">
        <tr>
            <td>
                <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom"> 
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                            <td class="pageImage dyn-color" style="width:1%" nowrap>
                            <img src="../images/ListPageIcon.png" style="width:22px;height:22px;" />
                            </td>
                            <td valign="bottom" align="left" style="width: 67%;">
                                <table style="width: 24%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                <td>
                                    <asp:Label ID="lblYourCalendar" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblColon" runat="server" Text=":" CssClass="page-heading dyn-fore-color"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblDate" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                </td>
                                <td>
                                    &#160;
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
                                <asp:Label ID="lblHighlightedDay" runat="server" SkinID="MandatoryText"></asp:Label>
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
             <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table cellpadding="2" cellspacing="2">
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdCreateAppointment" runat="server" OnClick="cmdCreateAppointment_Click" />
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
                     <td align="center">
                         <div style="overflow: auto; height: 500px;">
                             <table width="100%" cellspacing="2" cellpadding="5">
                                 <tbody>
                                     <tr>
                                         <td align="left" valign="top">
                                             <asp:calendar id="calJan" width="100%" runat="server" SkinID="CalendarStyle" shownextprevmonth="False" daynameformat="FirstLetter"
                                                 onselectionchanged="calJan_SelectionChanged"
                                                 height="156px" nextmonthtext="" selectionmode="DayWeekMonth" selectmonthtext=""
                                                 titleformat="Month" ondayrender="calJan_DayRender">
                                            </asp:calendar>
                                         </td>
                                         <td align="left" valign="top">
                                             <asp:calendar id="calFeb" width="100%" runat="server" SkinID="CalendarStyle" shownextprevmonth="False" daynameformat="FirstLetter"
                                                 onselectionchanged="calFeb_SelectionChanged"
                                                 height="156px" nextmonthtext="" selectionmode="DayWeekMonth" selectmonthtext=""
                                                 titleformat="Month" ondayrender="calFeb_DayRender">
                                            </asp:calendar>
                                         </td>
                                         <td align="left" valign="top">
                                             <asp:calendar id="calMar" width="100%" runat="server" SkinID="CalendarStyle" shownextprevmonth="False" daynameformat="FirstLetter"
                                                 onselectionchanged="calMar_SelectionChanged"
                                                 height="156px" nextmonthtext="" selectionmode="DayWeekMonth" selectmonthtext=""
                                                 titleformat="Month" ondayrender="calMar_DayRender">
                                            </asp:calendar>
                                         </td>
                                     </tr>
                                     <tr>
                                         <td align="left" valign="top">
                                             <asp:calendar id="calApr" width="100%" runat="server" SkinID="CalendarStyle" shownextprevmonth="False" daynameformat="FirstLetter"
                                                 onselectionchanged="calApr_SelectionChanged"
                                                 height="156px" nextmonthtext="" selectionmode="DayWeekMonth" selectmonthtext=""
                                                 titleformat="Month" ondayrender="calApr_DayRender">
                                            </asp:calendar>
                                         </td>
                                         <td align="left" valign="top">
                                             <asp:calendar id="calMay" width="100%" runat="server" SkinID="CalendarStyle" shownextprevmonth="False" daynameformat="FirstLetter"
                                                 onselectionchanged="calMay_SelectionChanged"
                                                 height="156px" nextmonthtext="" selectionmode="DayWeekMonth" selectmonthtext=""
                                                 titleformat="Month" ondayrender="calMay_DayRender">
                                            </asp:calendar>
                                         </td>
                                         <td align="left" valign="top">
                                             <asp:calendar id="calJun" width="100%" runat="server" SkinID="CalendarStyle" shownextprevmonth="False" daynameformat="FirstLetter"
                                                 onselectionchanged="calJun_SelectionChanged"
                                                 height="156px" nextmonthtext="" selectionmode="DayWeekMonth" selectmonthtext=""
                                                 titleformat="Month" ondayrender="calJun_DayRender">
                                            </asp:calendar>
                                         </td>
                                     </tr>
                                     <tr>
                                         <td align="left" valign="top">
                                             <asp:calendar id="calJul" width="100%" runat="server" SkinID="CalendarStyle" shownextprevmonth="False" daynameformat="FirstLetter"
                                                 onselectionchanged="calJul_SelectionChanged"
                                                 height="156px" nextmonthtext="" selectionmode="DayWeekMonth" selectmonthtext=""
                                                 titleformat="Month" ondayrender="calJul_DayRender">
                                            </asp:calendar>
                                         </td>
                                         <td align="left" valign="top">
                                             <asp:calendar id="calAug" width="100%" runat="server" SkinID="CalendarStyle" shownextprevmonth="False" daynameformat="FirstLetter"
                                                 onselectionchanged="calAug_SelectionChanged"
                                                 height="156px" nextmonthtext="" selectionmode="DayWeekMonth" selectmonthtext=""
                                                 titleformat="Month" ondayrender="calAug_DayRender">
                                            </asp:calendar>
                                         </td>
                                         <td align="left" valign="top">
                                             <asp:calendar id="calSep" width="100%" runat="server" SkinID="CalendarStyle" shownextprevmonth="False" daynameformat="FirstLetter"
                                                 onselectionchanged="calSep_SelectionChanged"
                                                 height="156px" nextmonthtext="" selectionmode="DayWeekMonth" selectmonthtext=""
                                                 titleformat="Month" ondayrender="calSep_DayRender">
                                            </asp:calendar>
                                         </td>
                                     </tr>
                                     <tr>
                                         <td align="left" valign="top">
                                             <asp:calendar id="calOct" width="100%" runat="server" SkinID="CalendarStyle" shownextprevmonth="False" daynameformat="FirstLetter"
                                                 onselectionchanged="calOct_SelectionChanged"
                                                 height="156px" nextmonthtext="" selectionmode="DayWeekMonth" selectmonthtext=""
                                                 titleformat="Month" ondayrender="calOct_DayRender">
                                            </asp:calendar>
                                         </td>
                                         <td align="left" valign="top">
                                             <asp:calendar id="calNov" width="100%" runat="server" SkinID="CalendarStyle" shownextprevmonth="False" daynameformat="FirstLetter"
                                                 onselectionchanged="calNov_SelectionChanged"
                                                 height="156px" nextmonthtext="" selectionmode="DayWeekMonth" selectmonthtext=""
                                                 titleformat="Month" ondayrender="calNov_DayRender">
                                            </asp:calendar>
                                         </td>
                                         <td align="left" valign="top">
                                             <asp:calendar id="calDec" width="100%" runat="server" SkinID="CalendarStyle" shownextprevmonth="False" daynameformat="FirstLetter"
                                                 onselectionchanged="calDec_SelectionChanged"
                                                 height="156px" nextmonthtext="" selectionmode="DayWeekMonth" selectmonthtext=""
                                                 titleformat="Month" ondayrender="calDec_DayRender">
                                            </asp:calendar>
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
        <tr>
            <td>
            </td>
        </tr>
    </table>
</td>
</tr>
</table>    
</asp:Content>

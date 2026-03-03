<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="CalendarMonth.aspx.cs" Inherits="Acceliant.Calendar.CalendarMonth" %>
<asp:Content ID="CalendarMonthContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function VerifyDel(eventid) {
            if (confirm("<%=strDeleteAppointment%>")) {
                document.getElementById("<%=hinhEventId.ClientID%>").value = eventid;
                return true;
            }
            else
                return false;
        }
</script>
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
                            <img src="../images/ListPageIcon.png" style="width:20px;height:20px;" />
                            </td>
                            <td valign="bottom" align="left" style="width: 67%;">
                                <asp:Label ID="lblMonthlyView" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                            <asp:Calendar ID="calSelect" runat="server" SkinID="CalendarStyle" Height="50%" Width="99%" SelectMonthText=" "
                                OnSelectionChanged="calSelect_SelectionChanged" 
                                ondayrender="calSelect_DayRender" 
                                onvisiblemonthchanged="calSelect_VisibleMonthChanged">
                            </asp:Calendar>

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
    <asp:HiddenField ID="hinhEventId" runat="server" />
    <asp:HiddenField ID="hinhDate" runat="server" />
    <asp:HiddenField ID="hinhMonth" runat="server" />
    <asp:HiddenField ID="hinhYear" runat="server" />
</asp:Content>

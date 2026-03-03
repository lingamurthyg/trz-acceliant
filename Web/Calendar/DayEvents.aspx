<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="DayEvents.aspx.cs" Inherits="Acceliant.Calendar.DayEvents" %>
<asp:Content ID="DayContent" ContentPlaceHolderID="cphAdmin" runat="server">
<script language="javascript" type="text/javascript">
    function MM_swapImgRestore() { //v3.0
        var i, x, a = document.MM_sr; for (i = 0; a && i < a.length && (x = a[i]) && x.oSrc; i++) x.src = x.oSrc;
    }

    function MM_preloadImages() { //v3.0
        var d = document; if (d.images) {
            if (!d.MM_p) d.MM_p = new Array();
            var i, j = d.MM_p.length, a = MM_preloadImages.arguments; for (i = 0; i < a.length; i++)
                if (a[i].indexOf("#") != 0) { d.MM_p[j] = new Image; d.MM_p[j++].src = a[i]; }
        }
    }

    function MM_findObj(n, d) { //v4.0
        var p, i, x; if (!d) d = document; if ((p = n.indexOf("?")) > 0 && parent.frames.length) {
            d = parent.frames[n.substring(p + 1)].document; n = n.substring(0, p);
        }
        if (!(x = d[n]) && d.all) x = d.all[n]; for (i = 0; !x && i < d.forms.length; i++) x = d.forms[i][n];
        for (i = 0; !x && d.layers && i < d.layers.length; i++) x = MM_findObj(n, d.layers[i].document);
        if (!x && document.getElementById) x = document.getElementById(n); return x;
    }

    function MM_swapImage() { //v3.0
        var i, j = 0, x, a = MM_swapImage.arguments; document.MM_sr = new Array; for (i = 0; i < (a.length - 2); i += 3)
            if ((x = MM_findObj(a[i])) != null) { document.MM_sr[j++] = x; if (!x.oSrc) x.oSrc = x.src; x.src = a[i + 2]; }
    }
    function CheckVisitReminder() {
        if (document.getElementById("<%=hinhVisitReminder.ClientID%>").value == "1") {
            var navurl;
            var navframe;
            //navurl = '';
            //navframe = 'middle';
            //window.open(navurl, navframe);
        }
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
                            <img src="../images/ListPageIcon.png" style="width:23px;height:24px;" />
                            </td>
                            <td valign="bottom" align="left" style="width: 67%;">
                                <table style="width: 40%" align="left" cellpadding="1" cellspacing="0" border="0">
                                <tr>
                                <td>
                                    <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                     <td>
                         <div style="overflow: auto; height: 500px;">
                             <asp:repeater id="MyRepeater" runat="server" onitemcommand="MyRepeater_ItemCommand"
                                 onitemdatabound="MyRepeater_ItemDataBound">
                    <ItemTemplate>
                        <table width="100%" border="0" cellspacing="2" cellpadding="2">
                            <tr>
                                <td width="10%">
                                    <asp:Label ID="lblapptime24" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"apptime24")%>'
                                        Visible="false">
                                    </asp:Label>
                                    <asp:LinkButton  ID="lbtnAT" Text='<%#DataBinder.Eval(Container.DataItem,"apptime")%>'
                                        runat="server" Width="5%" CommandName="NewApp" SkinID="LinkButton">
                                    </asp:LinkButton>
                                </td>
                                <td>
                                    <asp:Panel ID="pnl" runat="server">
                                        <asp:Label ID="lblmeet" runat="server" SkinID="FieldText" Text='<%#DataBinder.Eval(Container.DataItem,"meeting")%>'>
                                        </asp:Label>
                                        <asp:Image ImageUrl="../Images/meeting.png" runat="server" ID="Image1"></asp:Image>
                                        <asp:Image ImageUrl="../images/repeat.png" runat="server" ID="imgRepeat"></asp:Image>
                                        <asp:LinkButton  ID="lbtnevntnm" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventname")%>'
                                            CommandName="details"  SkinID="LinkButton">
                                        </asp:LinkButton>&nbsp;&nbsp;
                                        <asp:ImageButton ID="imgDelete" runat="server" ImageUrl="../Images/delete.png" CommandName="delApp">
                                        </asp:ImageButton>
                                        <asp:Label ID="lblf" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"flag")%>'
                                            Visible="False">
                                        </asp:Label>
                                        <asp:Label ID="lbleid" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"eventid")%>'
                                            Visible="False">
                                        </asp:Label>
                                        <asp:Label ID="lblid" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"loginid")%>'
                                            Visible="False">
                                        </asp:Label>
                                        <asp:Label ID="lbltid" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"trialname")%>'
                                            Visible="False">
                                        </asp:Label>
                                        <asp:Label ID="lblType" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetprivacytype")%>'
                                            Visible="False">
                                        </asp:Label>
                                        <asp:Label ID="lblRepeat" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"meetrepfreq")%>'
                                            Visible="False">
                                        </asp:Label>
                                    </asp:Panel>
                                </td>
                            </tr>
                            <tr>
                                <td width="10%" class="GridViewAlternatingRowStyle">
                                    <asp:Label runat="server" ID="Label2" Text=" " Width="5%"></asp:Label>
                                </td>
                                <td class="GridViewAlternatingRowStyle">
                                </td>
                            </tr>
                        </table>
                    </ItemTemplate>
                </asp:repeater>
                         </div>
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

    
    <asp:HiddenField ID="hinhDate" runat="server" />
    <asp:HiddenField ID="hinhVisitReminder" runat="server" />
</asp:Content>

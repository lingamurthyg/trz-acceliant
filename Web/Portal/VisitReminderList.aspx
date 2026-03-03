<%@ Page Title="" Language="C#" MasterPageFile="VisitReminder.master" AutoEventWireup="true"
    CodeBehind="VisitReminderList.aspx.cs" Inherits="Acceliant.Portal.VisitReminderList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="ContentVisitReminder" ContentPlaceHolderID="cphVisitReminder" runat="server">
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"> </script>
    <script language="javascript" type="text/javascript">
        function fnSetDateFormat(oDateFormat) {
            oDateFormat['FullYear']; 	//Example = 2007
            oDateFormat['Year']; 		//Example = 07
            oDateFormat['FullMonthName']; //Example = January
            oDateFormat['MonthName']; 	//Example = Jan
            oDateFormat['Month']; 		//Example = 01
            oDateFormat['Date']; 		//Example = 01
            oDateFormat['FullDay']; 		//Example = Sunday
            oDateFormat['Day']; 			//Example = Sun
            oDateFormat['Hours']; 		//Example = 01
            oDateFormat['Minutes']; 		//Example = 01
            oDateFormat['Seconds']; 		//Example = 01
            //alert(oGlobalDateFormat);
            var sDateString;

            //Example = 01/01/00  dd/mm/yy
            if (oGlobalDateFormat == "1") {
                sDateString = oDateFormat['Date'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['Year'];
            }
            //Example = 01/01/0000  dd/mm/yyyy
            if (oGlobalDateFormat == "2") {
                sDateString = oDateFormat['Date'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['FullYear'];
            }
            //Example = 0000-01-01 yyyy/mm/dd
            if (oGlobalDateFormat == "3") {
                sDateString = oDateFormat['FullYear'] + "-" + oDateFormat['Month'] + "-" + oDateFormat['Date'];
            }
            //Example = Jan-01-0000 Mmm/dd/yyyy
            if (oGlobalDateFormat == "4") {
                sDateString = oDateFormat['MonthName'] + "-" + oDateFormat['Date'] + "-" + oDateFormat['FullYear'];
            }
            if (oGlobalDateFormat == "5") {
                sDateString = oDateFormat['Date'] + "-" + oDateFormat['MonthName'] + "-" + oDateFormat['FullYear'];
            }
            //Example = 01/01/0000  mm/dd/yyyy
            if (oGlobalDateFormat == "6") {
                sDateString = oDateFormat['Month'] + "/" + oDateFormat['Date'] + "/" + oDateFormat['FullYear'];
            }
            return sDateString;
        }

        function PrintList(strUserFilter, strRoleId, strRole, strStatusId, strStatus) {
            var URLParams;
            URLParams = "PrintUserList.aspx?UserFilter=" + strUserFilter + "&RoleId=" + strRoleId + "&Role=" + strRole + "&StatusId=" + strStatusId + "&Status=" + strStatus;
            //window.open(URLParams, "USERLIST", "scrollbars=yes,resizable=yes,toolbar=no,menubar=0");
            ShowPopup(720, 400, URLParams);
            return false;
        }
        function AssignUsers(txtClientId, valClientId) {
            var UserIds;
            var UserNames;
            var fieldtest;
            var SelectionMode = 'S';
            UserIds = document.getElementById(valClientId).value;
            UserNames = document.getElementById(txtClientId).value;
            fieldtest = '../Users/Addressbook.aspx?SelectionMode=' + SelectionMode + '&ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&UserIds=' + UserIds + '&UserNames=' + UserNames;
            //var temp = open(fieldtest, '', 'width=550,height=400 ,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
            ShowPopup(700, 400, fieldtest);
            return false;
        }


    </script>
    <table style="width:100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
        {
        %>
        <tr style="height:30px;">
        <td>
            &nbsp;
        </td>
        </tr>
        <%} %>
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
                            <img src="../images/ListPageIcon.png" style="width:22px;height:22px;" />
                            </td>
                            <td valign="bottom" align="left" style="width: 27%;">
                                <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
        <tr style="height:10px;">
        <td>
        </td>
        </tr>
        <tr>
            <td>
            <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
            <tr>
            <td>
                <asp:Label ID="lblMessage" runat="server" skinid="MandatoryText" Style="word-wrap: normal;
                    word-break: break-all;"></asp:Label>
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
                                        <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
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
                        <td valign="top" align="center">
                                <asp:GridView ID="dbgVisitReminderList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgVisitReminderList_RowDataBound" AllowSorting="True" OnSorting="SortGrid"
                                ShowHeaderWhenEmpty="True" onrowcommand="dbgVisitReminderList_RowCommand">
                                <Columns>
                                    <asp:TemplateField SortExpression="SITEIDENTIFIER">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSiteIdentifier" runat="server" Width="60%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbSite" runat="server" CommandName="Sort" CommandArgument="SITEIDENTIFIER"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSiteIdentifier" runat="server" SkinId="GridRowLabel"></asp:Label>
                                            <asp:HiddenField ID="hinhSiteId" runat="server" />
                                            <asp:HiddenField ID="hinhCurrentDate" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SUBJECTID">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSubjectId" runat="server" Width="60%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbSubject" runat="server" CommandName="Sort" CommandArgument="SUBJECTID"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkSubjectId" runat="server" SkinID="GridRowLink" CommandName="NAVIGATE" CommandArgument='<%# Eval("CRFOBJECTID")%>'></asp:LinkButton>
                                            <asp:HiddenField ID="hinhcrfObjectIdId" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="VISITNAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtVisitName" runat="server" Width="60%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbVisitName" runat="server" CommandName="Sort" CommandArgument="VISITNAME"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblVisitName" runat="server"  SkinId="GridRowLabel"></asp:Label>
                                            <asp:HiddenField ID="hinVisitId" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="VISITDATE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtVisitDate" runat="server" MaxLength="12" Width="80px"></asp:TextBox>
                                                        &nbsp;
                                                        <asp:Image ID="imgVisitCal" runat="server" ImageUrl="../Images/cal.png" align='absmiddle'
                                                            Height="18px" Width="18px" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbVisitDate" runat="server" CommandName="Sort" CommandArgument="VISITDATE"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblVisitDate" runat="server"  SkinId="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="OVERDUEDAYS">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        &#160;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbOverDue" runat="server" CommandName="Sort" CommandArgument="OVERDUEDAYS"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblOverDue" runat="server" CssClass="mandatory"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="2" border="0">
                                                <tr>
                                                <td>
                                                <asp:TextBox ID="txtAppointmentDate" runat="server" MaxLength="12" Width="80px"></asp:TextBox>
                                                &nbsp;
                                                <asp:Image ID="imgAppCal" runat="server" ImageUrl="../Images/cal.png" align='absmiddle'
                                                    Height="18px" Width="18px" />
                                                </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblAppointmentDate" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkUpdateApp" runat="server" />
                                            <asp:TextBox ID="txtAppDate" runat="server" MaxLength="12" Width="80px"></asp:TextBox>
                                            &nbsp;
                                            <asp:Image ID="imgCal" runat="server" ImageUrl="../Images/cal.png" align='absmiddle'
                                                Height="18px" Width="18px" />
                                            <asp:Label ID="lblVisitCompleted" runat="server" Text="*" SkinID="Note"></asp:Label>
                                            <asp:HiddenField ID="hinhStatus" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="11%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        &#160;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblStateTime" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                        <table cellspacing="2" border="0">
                                        <tr>
                                        <td>
                                            <asp:DropDownList ID="cboStartHour" runat="server" AutoPostBack="False">
                                                <asp:ListItem Value="7">7 am</asp:ListItem>
                                                <asp:ListItem Value="8">8 am</asp:ListItem>
                                                <asp:ListItem Value="9">9 am</asp:ListItem>
                                                <asp:ListItem Value="10">10 am</asp:ListItem>
                                                <asp:ListItem Value="11">11 am</asp:ListItem>
                                                <asp:ListItem Value="12">12 pm</asp:ListItem>
                                                <asp:ListItem Value="13">1 pm</asp:ListItem>
                                                <asp:ListItem Value="14">2 pm</asp:ListItem>
                                                <asp:ListItem Value="15">3 pm</asp:ListItem>
                                                <asp:ListItem Value="16">4 pm</asp:ListItem>
                                                <asp:ListItem Value="17">5 pm</asp:ListItem>
                                                <asp:ListItem Value="18">6 pm</asp:ListItem>
                                                <asp:ListItem Value="19">7 pm</asp:ListItem>
                                                <asp:ListItem Value="20">8 pm</asp:ListItem>
                                                <asp:ListItem Value="21">9 pm</asp:ListItem>
                                                <asp:ListItem Value="22">10 pm</asp:ListItem>
                                                <asp:ListItem Value="23">11 pm</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="cboStartMin" runat="server" AutoPostBack="False">
                                                <asp:ListItem Value="00">:00</asp:ListItem>
                                                <asp:ListItem Value="30">:30</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        </tr>
                                        </table>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        &#160;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblDuration" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                        <table cellspacing="2" border="0">
                                        <tr>
                                        <td>
                                            <asp:DropDownList ID="cboDurationHour" runat="server" AutoPostBack="False">
                                                <asp:ListItem Value="0">0</asp:ListItem>
                                                <asp:ListItem Value="1">1</asp:ListItem>
                                                <asp:ListItem Value="2">2</asp:ListItem>
                                                <asp:ListItem Value="3">3</asp:ListItem>
                                                <asp:ListItem Value="4">4</asp:ListItem>
                                                <asp:ListItem Value="5">5</asp:ListItem>
                                                <asp:ListItem Value="6">6</asp:ListItem>
                                                <asp:ListItem Value="7">7</asp:ListItem>
                                                <asp:ListItem Value="8">8</asp:ListItem>
                                                <asp:ListItem Value="9">9</asp:ListItem>
                                                <asp:ListItem Value="10">10</asp:ListItem>
                                                <asp:ListItem Value="11">11</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="cboDurationMin" runat="server" AutoPostBack="False">
                                                <asp:ListItem Value="00">:00</asp:ListItem>
                                                <asp:ListItem Value="30">:30</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        </tr>
                                        </table>
                                        </ItemTemplate>
                                        <HeaderStyle Width="9%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="LOGINID">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtUser" runat="server" Width="60%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblUser" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hinhLoginId" runat="server" />
                                            <asp:TextBox ID="txtLoginId" runat="server" MaxLength="12" Width="80px"></asp:TextBox>
                                            &nbsp;
                                            <asp:Button ID="cmdSelectUser" runat="server" Text="..." />
                                        </ItemTemplate>
                                        <HeaderStyle Width="11%" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                    <td>
                        <div class="table_footer"></div>
                    </td>
                    </tr>
                    <tr style="height:30px;">
                        <td valign="middle">
                            <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td align="left" valign="middle">
                                        <asp:Label ID="lblNote" runat="server" SkinID="Note"></asp:Label>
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
        <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
        <tr>
        <td>
        <table style="width: 25%;" align="left" cellpadding="0" cellspacing="2">
        <tr>
        <td>
        <asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
        </td>
        <td>
        <asp:Button ID="cmdUpdate" runat="server" OnClick="cmdUpdate_Click" />
        </td>
        </tr>
        </table>
        </td>
        </tr>
        </table>
        </td>
        </tr>
        <tr style="height:40px;">
        <td>
        &#160;
        </td>
        </tr>
    </table>
</asp:Content>

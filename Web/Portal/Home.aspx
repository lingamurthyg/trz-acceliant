<%@ Page Title="" Language="C#" MasterPageFile="~/MasterFiles/Main.Master" AutoEventWireup="true"
    CodeBehind="Home.aspx.cs" Inherits="Acceliant.Portal.Home" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<%@ Register Src="~/UserControls/HeaderControl.ascx" TagName="HeaderControl" TagPrefix="uc1" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="HomePage" ContentPlaceHolderID="cphMain" runat="server">
    <script src="../Scripts/Chart.js"></script>
    <script src="../Scripts/highcharts.js"></script>
    <asp:HiddenField runat="server" ID="hdnFldQueries" />
    <asp:HiddenField runat="server" ID="hdnFldSites" />
    <asp:HiddenField runat="server" ID="hdnFldPatientEDC" />
    <asp:HiddenField runat="server" ID="hdnFldPatientPaper" />
    <asp:HiddenField runat="server" ID="hdnQueriesBySite" />
    <asp:HiddenField runat="server" ID="hdnEDCBySite" />
    <asp:HiddenField runat="server" ID="hdnIPMBySite" />
    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td class="<%=Convert.ToString(Session["ALLOWSCROLL"])%> dyn-color">
                <table style="width: 100%; margin-top: 0px;" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td style="width: 87%" align="left">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 1%">&nbsp;</td>
                                    <%if (strTeamSitePermission == "1")
                                      {
                                    %>
                                    <td class="<%=strMessagesBackColor%>" style="width: 11%" valign="middle">
                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td style="width: 2px"></td>
                                                <td valign="middle" style="width: 20px">
                                                    <asp:Image ID="imgMessages" runat="server" ImageAlign="AbsMiddle" ImageUrl="../images/mail_forward.png" />
                                                </td>
                                                <td style="width: 90px" align="left" class="tdnowrap" valign="middle">
                                                    <asp:LinkButton ID="lkbMessages" SkinID="SubHeader" runat="server"
                                                        OnClick="lkbMessages_Click"></asp:LinkButton>
                                                </td>
                                                <td style="width: 3px"></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td class="<%=strCalendarBackColor%>" style="width: 10.75%">
                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td style="width: 2px"></td>
                                                <td valign="middle" style="width: 20px">
                                                    <asp:Image ID="imgCalendar" runat="server" ImageAlign="Right" ImageUrl="../images/calendar.png" />
                                                </td>
                                                <td style="width: 90px" class="tdnowrap">
                                                    <asp:LinkButton ID="lkbCalendar" SkinID="SubHeader" NavigateUrl="Home.aspx" runat="server" Wrap="False"
                                                        OnClick="lkbCalendar_Click"></asp:LinkButton>
                                                </td>
                                                <td style="width: 3px"></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td class="<%=strTasksBackColor%>" style="width: 8.75%">
                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td style="width: 2px"></td>
                                                <td valign="middle" style="width: 20px">
                                                    <asp:Image ID="imgTasks" runat="server" ImageAlign="AbsMiddle" ImageUrl="../images/tasks.png" />
                                                </td>
                                                <td style="width: 90px" class="tdnowrap">
                                                    <asp:LinkButton ID="lkbTasks" SkinID="SubHeader" NavigateUrl="Home.aspx" runat="server" Wrap="False"
                                                        OnClick="lkbTasks_Click"></asp:LinkButton>
                                                </td>
                                                <td style="width: 3px"></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td class="<%=strForumBackColor%>" style="width: 8.75%">
                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td style="width: 2px"></td>
                                                <td valign="middle" style="width: 20px">
                                                    <asp:Image ID="imgForum" runat="server" ImageAlign="AbsMiddle" ImageUrl="../images/forum.png" />
                                                </td>
                                                <td style="width: 90px" class="tdnowrap">
                                                    <asp:LinkButton ID="lkbForum" SkinID="SubHeader" NavigateUrl="Home.aspx" runat="server" Wrap="False"
                                                        OnClick="lkbForum_Click"></asp:LinkButton>
                                                </td>
                                                <td style="width: 3px"></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td class="<%=strNewsBackColor%>" style="width: 8.25%">
                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td style="width: 2px"></td>
                                                <td valign="middle" style="width: 20px">
                                                    <asp:Image ID="imgNews" runat="server" ImageAlign="Right" ImageUrl="../images/news.png" />
                                                </td>
                                                <td style="width: 90px" align="left" class="tdnowrap" valign="middle">
                                                    <asp:LinkButton ID="lkbNews" SkinID="SubHeader" runat="server" Wrap="False"
                                                        OnClick="lkbNews_Click"></asp:LinkButton>
                                                </td>
                                                <td style="width: 3px"></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <%}%>
                                    <%if (strVisitReminderPermission == "1")
                                      {
                                    %>
                                    <td class="<%=strVisitReminderBackColor%>" style="width: 12%">
                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td style="width: 2px"></td>
                                                <td valign="middle" style="width: 20px">
                                                    <asp:Image ID="imgVisit" runat="server" ImageAlign="AbsMiddle" ImageUrl="../images/visitreminder.png" />
                                                </td>

                                                <td style="width: 90px" class="tdnowrap">
                                                    <asp:LinkButton ID="lkbVisitReminder" SkinID="SubHeader"
                                                        NavigateUrl="VisitReminderList.aspx?PageSelected=Normal&Module=VisitReminder" runat="server" OnClick="lkbVisitReminder_Click"></asp:LinkButton>
                                                </td>
                                                <td style="width: 3px"></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <%}%>
                                    <td style="width: 12%">
                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td style="width: 2px"></td>
                                                <td valign="middle" style="width: 20px"></td>

                                                <td style="width: 90px" class="tdnowrap"></td>
                                                <td style="width: 3px"></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td style="width: 37.25%">
                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td style="width: 2px"></td>
                                                <td valign="middle" style="width: 20px"></td>

                                                <td style="width: 90px" class="tdnowrap"></td>
                                                <td style="width: 5px"></td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="right" style="width: 13%">
                            <uc1:HeaderControl ID="HeaderControl1" runat="server" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
          {
        %>
        <tr style="height: 40px">
            <td>&nbsp;
            </td>
        </tr>
        <%} %>
        <tr style="height: 20px">
            <td>&#160;</td>
        </tr>
        <tr>
            <td>
                <table style="width: 98%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td style="width: 79%">
                            <asp:Label ID="lblPageHeading" CssClass="page-heading dyn-fore-color" runat="server"></asp:Label>
                        </td>
                        <td style="width: 6%" align="center">&nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td>
                <!---changes start---->
                <table style="width: 98%;" align="center" cellpadding="0" cellspacing="0" class="table_border" border="0">
                    <tr style="height: 30px">
                        <td class="subheader dyn-color">&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>

                                    <td style="width: 50%">
                                        <asp:Panel runat="server" ID="pnlQuerySitewise">
                                            <table align="left">
                                                <tr class="box_header">
                                                    <td>
                                                        <asp:Label ID="lblQuerySitewise" SkinID="DashboardText" runat="server">Queries by Site</asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Image ID="Image2" runat="server" ImageAlign="AbsMiddle" ImageUrl="../images/query.png" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%; background: #fff">
                                                        <table align="left" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    <asp:Panel ID="pnlQuerySitewiseChart" runat="server" Style="width: 650px; height: 350px;">
                                                                        <div id="divQuerySitewiseChart" style="width: 650px; height: 340px;"></div>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="box_footer"></td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </td>
                                    <td style="width: 50%">
                                        <asp:Panel runat="server" ID="pnlSite">
                                            <table style="width: 100%" align="center">
                                                <tr class="box_header">
                                                    <td>
                                                        <asp:Label ID="lblSiteStatus" SkinID="DashboardText" runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Image ID="imgSite" runat="server" ImageAlign="AbsMiddle" ImageUrl="../images/sitestatus.png" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%; background: #fff">
                                                        <table align="center">
                                                            <tr>
                                                                <td>

                                                                    <asp:Panel ID="pnlSiteStatus" runat="server" Style="width: 650px; height: 330px;">
                                                                        <div id="divSiteStatus" style="width: 550px; height: 250px;"></div>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr class="dashboard_content">
                                                    <td align="center">
                                                        <asp:Label ID="lblTotalSites" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="box_footer"></td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </td>
                                </tr>
                                <tr>

                                    <td style="width: 50%">
                                        <asp:Panel runat="server" ID="pnlEDCSitewise">
                                            <table align="left">
                                                <tr class="box_header">
                                                    <td>
                                                        <asp:Label ID="lblEDCSitewise" SkinID="DashboardText" runat="server">Patient summary – EDC by Site</asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Image ID="Image3" runat="server" ImageAlign="AbsMiddle" ImageUrl="../images/patientsummary.png" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%; background: #fff">
                                                        <table align="left" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    <asp:Panel ID="pnlEDCSitewiseChart" runat="server" Style="width: 650px; height: 350px;">
                                                                        <div id="divEDCSitewiseChart" style="width: 650px; height: 350px;"></div>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td class="box_footer"></td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </td>
                                    <td style="width: 50%">
                                        <asp:Panel runat="server" ID="pnlPaper">
                                            <table style="width: 100%" align="center">
                                                <tr class="box_header">
                                                    <td>
                                                        <asp:Label ID="lblPatientSummaryPaper" SkinID="DashboardText" runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Image ID="Image10" runat="server" ImageAlign="AbsMiddle" ImageUrl="../images/patientsummary.png" />
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 100%; background: #fff">
                                                        <table align="center">
                                                            <tr>
                                                                <td>
                                                                    <asp:Panel ID="pnlPatientSummaryPaper" runat="server">
                                                                        <canvas id="chartPatientPaper" style="width: 550px; height: 330px;"></canvas>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>

                                                </tr>
                                                <tr class="dashboard_content">
                                                    <td align="center">
                                                        <asp:Label ID="lblTotalPaperCount" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="box_footer"></td>
                                                </tr>

                                            </table>
                                        </asp:Panel>
                                    </td>

                                </tr>
                                <tr>
                                    <td style="width: 50%">
                                        <asp:Panel runat="server" ID="pnlIPMSitewise">
                                            <table style="width: 100%" align="left">
                                                <tr class="box_header">
                                                    <td>
                                                        <asp:Label ID="lblIPMSitewise" SkinID="DashboardText" runat="server">Drug Inventory – by Site</asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Image ID="Image4" runat="server" ImageAlign="AbsMiddle" ImageUrl="../images/patientsummary.png" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%; background: #fff">
                                                        <table align="left">
                                                            <tr>
                                                                <td>
                                                                    <asp:Panel ID="pnlIPMSitewiseChart" runat="server">
                                                                        <div id="divIPMSitewiseChart"></div>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="box_footer"></td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </td>

                                    <td style="width: 50%"></td>
                                </tr>
                            </table>
                        </td>
                        <!--- end of Clinical--->
                    </tr>
                    <tr>
                        <td style="width: 8%" align="center"></td>
                    </tr>
                    <tr>
                        <td style="width: 8%" align="center"></td>
                    </tr>
                </table>
            </td>

        </tr>
        <!---changes end---->
        <asp:Panel runat="server" ID="pnlSiteList" Visible="false">
            <tr>
                <td>
                    <table width="50%" style="margin-left: 25%">
                        <tr>
                            <td class="tdnowrap">
                                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="tdnowrap" valign="bottom">
                                            <!--<div class="page-icon" style="background:url('../images/users-icon.png');"></div>-->
                                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td valign="bottom" align="left" style="width: 50%;">
                                                        <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                    </td>
                                                    <td valign="bottom" align="right" style="width: 50%;">
                                                        <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                                    border="0">
                                    <tr>
                                        <td class="subheader dyn-color" align="right">
                                            <table cellpadding="1" cellspacing="2">
                                                <tr>
                                                    <td>
                                                        <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                                        <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />

                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr style="height: 3px;">
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="center">
                                            <asp:GridView ID="dbgSiteList" runat="server" SkinID="RegularGridView" Width="100%"
                                                OnRowDataBound="dbgSiteList_RowDataBound" ShowHeaderWhenEmpty="True" AllowSorting="true" OnSorting="SortGrid">
                                                <Columns>
                                                    <asp:TemplateField SortExpression="SITEIDENTIFIER">
                                                        <HeaderTemplate>
                                                            <table cellspacing="4">
                                                                <tr>
                                                                    <td>
                                                                        <asp:TextBox ID="txtsiteid" runat="server"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <asp:LinkButton ID="lnkHeaderSiteID" runat="server" CommandName="Sort" CommandArgument="SITEIDENTIFIER"
                                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:HyperLink ID="lnkSiteIdentifier" runat="server" SkinID="GridLink"></asp:HyperLink>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <div class="table_footer">
                                            </div>
                                        </td>
                                    </tr>
                                    <tr style="height: 20px;">
                                        <td valign="middle">
                                            <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                                <tr valign="middle">
                                                    <td align="left" valign="middle">
                                                        <asp:Label ID="lblWildcardSearch" runat="server" SkinID="Note"></asp:Label>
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
        <tr style="height: 30px;">
            <td>&nbsp;</td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhDisplayFlag" runat="server" />
    <asp:HiddenField ID="hinhQueries" runat="server" />
    <asp:HiddenField ID="hinhSiteStatus" runat="server" />
    <asp:HiddenField ID="hinhSubjectsEDC" runat="server" />
    <asp:HiddenField ID="hinhSubjectsPaper" runat="server" />
    <asp:HiddenField ID="hinhRoleID" runat="server" />
    <asp:HiddenField ID="hinhIPMInventory" runat="server" />

    <!--- End of Content Section---->
    <!-- Styles -->



    <!-- IPM -->
    <script language="JavaScript">

        var result = document.getElementById('<%=hdnIPMBySite.ClientID%>').value.split('|');
        var chartcategories = JSON.parse(result[0]);

        var chartname = JSON.parse(result[1]);
        var chartcolor = ['#058DC7', '#50B432', '#ED561B', '#DDDF00', '#24CBE5', '#64E572', '#FF9655', '#FFF263', '#6AF9C4'];
        var chart = { type: 'column', spacingRight: 100, spacingLeft: 0 };
        var title = { text: null };
        var credits = { text: '', enabled: false };
        var xAxis = {
            min: 0, categories: chartcategories,
            title: { text: null }
        };
        var yAxis = {
            min: 0,
            title: { text: '# of Containers' }, lineWidth: 1,
            stackLabels: {
                enabled: true,
                style: { fontWeight: 'normal' }
            }
        };
        var tooltip = {};
        var plotOptions = {
            column: { stacking: 'normal' }
        };
        var legend = {
            reversed: false,
            itemStyle: { fontWeight: 'normal' }, layout: 'vertical', align: 'right',
            x: 100, y: 20, floating: true, verticalAlign: 'top',
            title: { text: 'Site Identifier', align: 'center' }
        };
        var series = [];
        var json = {};
        json.chart = chart;
        json.title = title;
        json.credits = credits;
        json.tooltip = tooltip;
        json.xAxis = xAxis;
        json.yAxis = yAxis;
        json.series = series;
        json.plotOptions = plotOptions;
        json.legend = legend;
        $('#divIPMSitewiseChart').highcharts(json);
        var chart = $('#divIPMSitewiseChart').highcharts();

        for (var i = 2; i < result.length; i++) {
            var chartdata = JSON.parse(result[i]);
            chart.addSeries({
                name: chartname[i - 2],
                data: chartdata,
                color: chartcolor[i - 2]
            });
        }
    </script>

    <!-- QuerySitewiseChart -->
    <script language="JavaScript">
        var result = document.getElementById('<%=hdnQueriesBySite.ClientID%>').value.split('|');
        var chartcategories = JSON.parse(result[0]);
        var chartname = JSON.parse(result[1]);
        var chartcolor = ['#6412c7', '#6f4e37', '#0ac746', '#FFFF00', '#0ab4c7', '#cf2020'];
        var chart = { type: 'bar', spacingRight: 100, spacingLeft: 0, spacingBottom: 0 };
        var title = { text: null };
        var credits = { text: '', enabled: false };
        var xAxis = {
            min: 0, categories: chartcategories,
            title: { text: null }
        };
        var yAxis = {
            min: 0, title: { text: '# of Queries' }, lineWidth: 1,
            stackLabels: { enabled: true, style: { fontWeight: 'normal' } }
        };
        var tooltip = {};
        var plotOptions = {
            bar: { pointWidth: 12, pointPadding: 0 },
            series: {
                stacking: 'normal',
                cursor: 'pointer',
                events: {
                    click: function (event) {
                        var site = event.point.category;
                        var status = this.options.name;
                        if (site == "Total")
                            site = "ALL";
                        redirectUrl = "../Queries/QueryList.aspx?PageSelected=Sites&Module=Queries&SearchValue=" + site + "&STATUS=";
                        if (status == "Pending")
                            redirectUrl = redirectUrl + "A";
                        if (status == "Raised")
                            redirectUrl = redirectUrl + "P";
                        if (status == "Answered")
                            redirectUrl = redirectUrl + "U";
                        if (status == "Approved")
                            redirectUrl = redirectUrl + "R";
                        if (status == "Print Queue")
                            redirectUrl = redirectUrl + "Q";
                        if (status == "QC Pending")
                            redirectUrl = redirectUrl + "B";
                        window.location = redirectUrl;
                    }
                }
            },
            column: { colorByPoint: true }

        };
        var legend = {
            reversed: true,
            itemStyle: { fontWeight: 'normal' },
            layout: 'vertical', align: 'right', x: 100, y: 20, floating: true, verticalAlign: 'top',
            title: { text: 'Status', align: 'center' }
        };
        var series = [];
        var json = {};
        json.chart = chart;
        json.title = title;
        json.credits = credits;
        json.tooltip = tooltip;
        json.xAxis = xAxis;
        json.yAxis = yAxis;
        json.series = series;
        json.plotOptions = plotOptions;
        json.legend = legend;
        $('#divQuerySitewiseChart').highcharts(json);
        var chart = $('#divQuerySitewiseChart').highcharts();

        for (var i = 2; i < result.length; i++) {
            var chartdata = JSON.parse(result[i]);
            chart.addSeries({
                name: chartname[i - 2],
                data: chartdata,
                color: chartcolor[i - 2]
            });
        }
    </script>

    <!-- EDCSitewiseChart -->
    <script language="JavaScript">
        var result = document.getElementById('<%=hdnEDCBySite.ClientID%>').value.split('|');

        var chartcategories = JSON.parse(result[0]);
        var chartname = JSON.parse(result[1]);
        var chartcolor = ['#640a20', '#6412c7', '#0a1346', '#eca60e', '#cf2020', '#0ab4c7', '#0ac746'];
        var chart = { type: 'bar', spacingRight: 100, spacingLeft: 0, spacingBottom: 0 };
        var title = { text: null };
        var credits = { text: '', enabled: false };
        var xAxis = { min: 0, categories: chartcategories, title: { text: null } };
        var yAxis = {
            min: 0, tickInterval: 5,
            title: { text: '# of Patients' }, lineWidth: 1,
            stackLabels: {
                enabled: true,
                style: { fontWeight: 'normal' }
            }
        };
        var tooltip = {};
        var plotOptions = {
            bar: { pointWidth: 12, pointPadding: 0 },
            series: {
                stacking: 'normal',
                cursor: 'pointer',
                events: {
                    click: function (event) {

                        var site = event.point.category;
                        var status = this.options.name;

                        if (site == "Total") {
                            redirectUrl = "../Subjects/SubjectList.aspx?PageSelected=SubjectList&SearchStatus=-1000&Module=Subjects&SITETYPE=E&SearchValue=";
                        }
                        else {
                            redirectUrl = "../Subjects/SubjectList.aspx?FromPage=Home&SiteInfo=" + site + "&PageSelected=SubjectList&SearchStatus=-1000&Module=Subjects&SITETYPE=E&SearchValue=";
                        }
                        if (status == "Visit Reminder") {
                            if (site == "Total")
                                redirectUrl = "../Portal/VisitReminderList.aspx?PageSelected=Normal";
                            else
                                redirectUrl = "../Portal/VisitReminderList.aspx?PageSelected=Normal&SiteInfo=" + site;
                        }
                        else
                            redirectUrl = redirectUrl + "'" + status + "'";
                        window.location = redirectUrl;
                    }
                }
            },
            column: { colorByPoint: true }
        };
        var legend = {
            reversed: true,
            itemStyle: { fontWeight: 'normal' }, layout: 'vertical', align: 'right',
            x: 100, y: 20, floating: true, verticalAlign: 'top',
            title: { text: 'Status', align: 'center' }
        };
        var series = [
        ];
        var json = {};
        json.chart = chart;
        json.title = title;
        json.credits = credits;
        json.tooltip = tooltip;
        json.xAxis = xAxis;
        json.yAxis = yAxis;
        json.series = series;
        json.plotOptions = plotOptions;
        json.legend = legend;
        $('#divEDCSitewiseChart').highcharts(json);

        var chart = $('#divEDCSitewiseChart').highcharts();

        for (var i = 2; i < result.length; i++) {
            var chartdata = JSON.parse(result[i]);
            chart.addSeries({
                name: chartname[i - 2],
                data: chartdata,
                color: chartcolor[i - 2]
            });
        }
    </script>

    <!--SiteStatus-->

    <script>
        var result = document.getElementById('<%=hdnFldSites.ClientID%>').value.split('|');
        var chartcategories = JSON.parse(result[0]);
        var chartValues = JSON.parse(result[1]);
        var chartData = [];
        for (i = 0; i < chartValues.length; i += 1) {

            chartData.push([chartcategories[i], parseInt(chartValues[i])]);
        }
        var chart = { plotBackgroundColor: null, plotBorderWidth: 0, plotShadow: false, spacingRight: 100, spacingLeft: 0, spacingBottom: 0 };
        var title = { text: null };
        var plotOptions = {
            pie: {
                showInLegend: true,
                dataLabels: { enabled: false },
                center: ['50%', '50%'],
                point: {
                    events: {
                        click: function () {
                            var site = this.y;
                            var status = this.name;
                            redirectUrl = "../Sites/SiteList.aspx?Module=Site&SearchValue=";
                            if (status == "Active")
                                redirectUrl = redirectUrl + "'A'";
                            if (status == "Open")
                                redirectUrl = redirectUrl + "'O'";
                            if (status == "Site Closed")
                                redirectUrl = redirectUrl + "'C'";
                            if (status == "Enrollment Closed")
                                redirectUrl = redirectUrl + "'E'";
                            window.location = redirectUrl;
                        }
                    }
                }
            }
        };
        var credits = { text: '', enabled: false };
        var series = [{
            type: 'pie',
            innerSize: '50%',
            data: chartData
        }];
        var legend = {
            reversed: false,
            itemStyle: { fontWeight: 'normal' },
            layout: 'vertical', align: 'right', x: 100, y: 0, verticalAlign: 'middle',
            title: { text: 'Status', align: 'center' }
        };
        var xAxis = {
            min: 0,
            categories: chartcategories,
            title: { text: null }
        };
        var tooltip = {
            headerFormat: '',
            pointFormat: '<span style="color:{point.color}">\u25CF</span> {point.name}: <b>{point.y}</b><br/>'
        }
        var json = {};
        json.chart = chart;
        json.title = title;
        json.credits = credits;
        json.series = series;
        json.plotOptions = plotOptions;
        json.xAxis = xAxis
        json.tooltip = tooltip;
        json.legend = legend;
        $('#divSiteStatus').highcharts(json);
    </script>
    <script>
        var ctx = document.getElementById("chartPatientPaper");
        var result = document.getElementById('<%=hdnFldPatientPaper.ClientID%>').value.split('|');
        var chartData = JSON.parse(result[0]);
        var chartValues = JSON.parse(result[1]);
        //chartValues = [4, 8];
        var setMax = false;
        var maxVal;
        for (var i = 0; i < chartValues.length; i++) {
            if (parseInt(chartValues[i], 10) > 6) {
                setMax = true;
                break;
            }
        }
        if (setMax == false)
            maxVal = 20;
        //  alert(maxVal);
        var myChartPaper = new Chart(ctx, {
            type: 'bar',
            animation: {
                animateScale: true
            },
            data: {
                labels: chartData,
                datasets: [{
                    label: '# of Paper',
                    data: chartValues,
                    backgroundColor: [
                                 'rgba(10, 199, 70, 0.9)',
                                 'rgba(10, 180, 199, 0.9)'
                    ],
                    borderColor: [
                               'rgba(10, 199, 70, 0.9)',
                                 'rgba(10, 180, 199, 0.9)'
                    ],
                    borderWidth: 1
                }]
            },
            options: {
                scales: {
                    yAxes: [{
                        ticks: {
                            beginAtZero: true,
                            steps: 10,
                            stepValue: 5,
                            max: maxVal
                        }
                    }]
                },
            }
        });
        document.getElementById("chartPatientPaper").onclick = function (evt) {
            var activePoints = myChartPaper.getElementsAtEvent(evt);
            var firstPoint = activePoints[0];
            var label = myChartPaper.data.labels[firstPoint._index];
            var value = myChartPaper.data.datasets[firstPoint._datasetIndex].data[firstPoint._index];
            var redirectUrl = '#';
            if (firstPoint !== undefined) {
                redirectUrl = "../Subjects/SubjectList.aspx?PageSelected=SubjectList&Module=Subjects&SearchStatus=-1000&SITETYPE=P&SearchValue=";
                if (label == "Enrolled")
                    redirectUrl = redirectUrl + "'Enrolled'";
                if (label == "Completed")
                    redirectUrl = redirectUrl + "'Completed'";
            }
            window.location = redirectUrl;
        };
    </script>
</asp:Content>



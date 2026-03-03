<%@ Page title="" language="C#" masterpagefile="TrialManagement.Master" autoeventwireup="true" codebehind="DashBoard.aspx.cs" inherits="Acceliant.TrialManagement.DashBoard" %>

<%@ Register tagprefix="ctlPaging" tagname="CustomPaging" src="~/UserControls/WUCCustomPaging.ascx" %>

<%@ Register assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    namespace="System.Web.UI.DataVisualization.Charting" tagprefix="asp" %>


<asp:Content ID="DashBoardContent" ContentPlaceHolderID="cphTrialManagement" runat="server">
    
    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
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
                        <td style="width: 5%">
                            <asp:HyperLink ID="lnkPreferences" runat="server" SkinID="HomeLink" NavigateUrl="~/Portal/Preferences.aspx?Module=Preference&FromPage=ADMIN"></asp:HyperLink>
                        </td>
                        <td style="width: 8%" align="center">
                            <asp:HyperLink ID="lnkChangePassword" runat="server" SkinID="HomeLink" NavigateUrl="~/Portal/PreferencesChangePassword.aspx?Module=ChangePassword&FromPage=ADMIN"></asp:HyperLink>
                           
                        </td>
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
                <table style="width: 98%; height: 500px;" align="center" cellpadding="0" cellspacing="0" class="table_border" border="0">
                    <tr style="height: 30px">
                        <td class="subheader dyn-color">&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table style="width: 98%" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <asp:Panel ID="pnlTrialStatus" runat="server">
                                        <td style="width: 3%">&nbsp;</td>
                                        <td style="width: 25%" align="left">
                                            <!--- Trial Status---->
                                            <table style="width: 100%; height: 450px;" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td class="box_header">
                                                        <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                            <tr valign="middle">
                                                                <td style="width: 90%">
                                                                    <asp:Label ID="lblTrialStatus" SkinID="DashboardText" runat="server"></asp:Label>
                                                                </td>
                                                                <td style="width: 10%">
                                                                    <asp:Image ID="imgTrial" runat="server" ImageAlign="AbsMiddle" ImageUrl="../images/Trials.png" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr class="dashboard_content">
                                                    <td>
                                                        <table style="width: 97%" cellpadding="0" cellspacing="0" border="0">
                                                            <tr>
                                                                <td align="center" valign="middle">
                                                                    <asp:Chart ID="cTrialStatus" runat="server" ImageStorageMode="UseImageLocation" style="height: 360px; width: 360px;">
                                                                        <series>
                                                                        <asp:Series Name="sTrialStatus" ChartArea="ChartArea2" BorderColor="180, 26, 59, 105"
                                                                            Color="220, 65, 140, 240" YValueType="Int32" ChartType="Pie">
                                                                            <Points>
                                                                            </Points>
                                                                        </asp:Series>
                                                                    </series>
                                                                        <chartareas>
                                                                        <asp:ChartArea Name="ChartArea2" BorderColor="Transparent" BackSecondaryColor="White"
                                                                            BackColor="Transparent" ShadowColor="Transparent" 
                                                                            IsSameFontSizeForAllAxes="True" BorderWidth="0">
                                                                            <AxisX2 TitleFont="Arial Narrow, 8.25pt" LabelAutoFitStyle="None">
                                                                            </AxisX2>
                                                                            <AxisY2 TitleFont="Arial Narrow, 8.25pt" LabelAutoFitStyle="None">
                                                                            </AxisY2>
                                                                            <Area3DStyle PointGapDepth="100" PointDepth="100" Rotation="1" Enable3D="True" Inclination="15"
                                                                                IsRightAngleAxes="False" WallWidth="0" IsClustered="False" />
                                                                            <AxisY LineColor="64, 64, 64, 64" TitleFont="Arial Narrow, 8.25pt" LabelAutoFitStyle="None">
                                                                                <LabelStyle Font="Trebuchet MS, 8.25pt" />
                                                                                <MajorGrid LineColor="64, 64, 64, 64" />
                                                                            </AxisY>
                                                                            <AxisX LineColor="64, 64, 64, 64" TitleFont="Arial Narrow, 8.25pt" LabelAutoFitStyle="None">
                                                                                <LabelStyle Font="Trebuchet MS, 8.25pt" />
                                                                                <MajorGrid LineColor="64, 64, 64, 64" />
                                                                            </AxisX>
                                                                        </asp:ChartArea>
                                                                    </chartareas>
                                                                        <borderskin backcolor="Transparent" />
                                                                    </asp:Chart>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr align="center">
                                                                <td>
                                                                    <asp:Label ID="lblTotalSites" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>


                                                </tr>
                                                <tr>
                                                    <td class="box_footer"></td>
                                                </tr>
                                            </table>
                                            <!--- end of Trial Status--->
                                        </td>
                                        <td style="width: 2%">&nbsp;</td>
                                        <td>
                                            <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td>
                                                        <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                                                            <tr>
                                                                <td valign="bottom">
                                                                    <br />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="bottom">
                                                                    <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td style="width: 1%" class="pageImage dyn-color">
                                                                                <img src="../images/ListPageIcon.png" style="width: 22px; height: 22px;" />
                                                                            </td>
                                                                            <td valign="bottom" align="left" style="width: 27%;">
                                                                                <asp:Label ID="lblTrialListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                                            </td>
                                                                            <td valign="bottom" align="right" style="width: 70%;">
                                                                                <ctlpaging:custompaging id="ctlCustomPaging" runat="server"></ctlpaging:custompaging>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td valign="top">
                                                        <table width="99%" cellpadding="0" border="0" align="right">
                                                            <tr>
                                                                <td style="width: 50%" valign="top">
                                                                    <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td>&nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr style="height: 10px;">
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText" Visible="True"></asp:Label>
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
                                                                                <asp:Button ID="cmdFilter" runat="server" Text="Button" OnClick="cmdFilter_Click" />
                                                                            </td>
                                                                            <td>
                                                                                <asp:Button ID="cmdReset" runat="server" Text="Button" OnClick="cmdReset_Click" />
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr style="height: 3px;">
                                                                <td></td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="3">
                                                                    <asp:GridView ID="dbgGridDataList" runat="server" SkinID="RegularGridView" Width="100%"
                                                                        AllowSorting="True" OnSorting="SortGrid" OnRowCommand="dbgTrialList_RowCommand"
                                                                        OnRowDataBound="dbgTrialList_RowDataBound" ShowHeaderWhenEmpty="True">
                                                                        <Columns>
                                                                            <asp:TemplateField SortExpression="TRIALNAME">
                                                                                <HeaderTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtTrialName" runat="server"></asp:TextBox>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td align="left" valign="baseline">
                                                                                                <asp:LinkButton ID="lnkTrialNameHeader" runat="server" CommandName="Sort" CommandArgument="TRIALNAME"
                                                                                                    SkinID="GridHeaderLink"></asp:LinkButton>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:LinkButton ID="lnkTrialName" runat="server" CommandName="LOGINTRIAL"
                                                                                        SkinID="GridLink"></asp:LinkButton>
                                                                                </ItemTemplate>
                                                                                <HeaderStyle Width="15%" />
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField SortExpression="TRIALTYPE">
                                                                                <HeaderTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtTrialType" runat="server"></asp:TextBox>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td align="left" valign="baseline">
                                                                                                <asp:LinkButton ID="lnkTrialTypeHeader" runat="server" CommandName="Sort" CommandArgument="TRIALTYPE"
                                                                                                    SkinID="GridHeaderLink"></asp:LinkButton>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTrialType" runat="server"></asp:Label>
                                                                                </ItemTemplate>
                                                                                <HeaderStyle Width="15%" />
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField SortExpression="TRIALSTATUS">
                                                                                <HeaderTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtTrialStatus" runat="server"></asp:TextBox>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td align="left" valign="baseline">
                                                                                                <asp:LinkButton ID="lnkTrialStatusHeader" runat="server" CommandName="Sort" CommandArgument="TRIALSTATUS"
                                                                                                    SkinID="GridHeaderLink"></asp:LinkButton>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTrialStatus" runat="server"></asp:Label>
                                                                                </ItemTemplate>
                                                                                <HeaderStyle Width="15%" />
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
                                                            <tr style="height: 30px;">
                                                                <td valign="middle">
                                                                    <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td align="left" valign="middle">
                                                                                <asp:Label ID="lblUserNameSearchResult" runat="server" SkinID="Note"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr style="height: 40px;">
                                                    <td></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </asp:Panel>
                                    <td style="">&nbsp;</td>
                                    <td style="width: 3%">&nbsp;</td>

                                </tr>
                            </table>
                        </td>

                    </tr>
                </table>
            </td>
        </tr>
    </table>
  
</asp:Content>

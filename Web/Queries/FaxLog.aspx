<%@ Page Title="" Language="C#" MasterPageFile="Queries.master" AutoEventWireup="true" CodeBehind="FaxLog.aspx.cs" Inherits="Acceliant.Queries.FaxLog" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="FaxLogContent" ContentPlaceHolderID="cphPageContent" runat="server">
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
        function fnPrint() {
            window.print();
            return false;
        }
</script>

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
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table cellpadding="2" cellspacing="0">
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
                            <asp:GridView ID="dbgFaxLog" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgFaxLog_RowDataBound" AllowSorting="True" OnSorting="SortGrid"
                                ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField SortExpression="FAXLOGID">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkFaxLogID" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="FAXLOGID"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblFaxLogID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="FAXEDDATETIME">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtFaxedDateTime" runat="server" MaxLength="12" Width="80px"></asp:TextBox>
                                                        &nbsp;
                                                        <asp:Image ID="imgCal" runat="server" ImageUrl="../Images/cal.png" align='absmiddle'
                                                            Height="18px" Width="18px" />
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkFaxedDateTime" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="FAXEDDATETIME"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblFaxedDateTime" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="FAXTYPE">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="cboFaxType" runat="server">
                                                            <asp:ListItem Value="0"></asp:ListItem>
                                                            <asp:ListItem Value="1"></asp:ListItem>
                                                            <asp:ListItem Value="2"></asp:ListItem>
                                                            <asp:ListItem Value="3"></asp:ListItem>
                                                            <asp:ListItem Value="4"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkFaxType" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="FAXTYPE"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblFaxType" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="FAXEDQUERIES">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkFaxedQueries" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="FAXEDQUERIES"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblFaxedQueries" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="12%" />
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
            <td>
            </td>
        </tr>
    </table>
</asp:Content>

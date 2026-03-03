<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="Import.Master" CodeBehind="ImportSchedule.aspx.cs" Inherits="Acceliant.Import.ImportSchedule" %>

<asp:Content ID="ContentImportschedule" runat="server" ContentPlaceHolderID="cphImport">
    <link rel='stylesheet' href='../css/calendar.css' title='calendar'>
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"> </script>
    <script type="text/javascript">
        function getConfirmation() {
            var Decision = confirm("Are you sure want to delete this Import Schedule List ?");
            if (Decision)
                return true;
            else
                return false;
        }
        function ClientValidationFlatfile(val, args) {
            var errorMessage = document.getElementById('<%=hinhflatfile.ClientID%>').value.split('|');
            var objFuFlatfile = document.getElementById('<%=fuFlatfile.ClientID%>');
            var file = objFuFlatfile.value.toLowerCase();
            var Index = -1;
            if (file.length != 0 && objFuFlatfile.disabled == false) {
                var sFileExt = file.substring(file.lastIndexOf('.') + 1).toLowerCase();
                if ((sFileExt != 'txt') && (sFileExt != 'csv')) {
                    Index = 0;
                }
                else if (file.length > 256) {
                    Index = 1;
                }
            }
            else if (objFuFlatfile.disabled == false) {
                Index = 1;
            }
            if (Index == -1) {
                args.IsValid = true;
                objFuFlatfile.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objFuFlatfile.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationMapname(val, args) {
            var errorMessage = document.getElementById('<%=hinhmapname.ClientID%>').value.split('|');
            var objMapName = document.getElementById('<%=cboMapname.ClientID%>');
            var Index = -1;
            var MapName = args.Value;

            if (MapName.length == 0 && MapName == "") {
                Index = 0;
            }
            //else if (!ValidateName(MapName))
            //    Index = 2;
            // alert(Index);
            if (Index == -1) {
                args.IsValid = true;
                objMapName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objMapName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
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
        function HideRecurring(val) {
            if (val == "Show") {
                document.getElementById('<%=divRecur.ClientID%>').style.display = 'block';
        }
        else {
            document.getElementById('<%=divRecur.ClientID%>').style.display = 'none';
        }
    }
    function OnDemand(val) {
        document.getElementById('<%=divRecur.ClientID%>').style.display = 'none';
    }
   // var month_name = new Array("Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec");
    function Recurring(val) {
        document.getElementById('<%=divRecur.ClientID%>').style.display = 'block';
        document.getElementById('<%=radDaily.ClientID%>').checked = true;
        document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
        document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
    }
    function Daily(val) {
        document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
        document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
       }
    function Weekly(val) {
        document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'block';
        document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
        }
    function Monthly(val) {

        document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
        document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'block';
    }
        function IsValidDay(val, args) {
           
                if (document.getElementById('<%=radMonthly.ClientID%>').checked == true) {
                    var txtday = document.getElementById("<%=txtDay.ClientID%>").value;
                    var errorMessage = document.getElementById('<%=hinhSchErrorMsg.ClientID%>').value.split('|');
                    if (!(isNaN(txtday))) {
                        if (txtday < 1 || txtday > 31) {
                            val.errormessage = errorMessage[5];
                            txtday.className = 'ValidtionStyle';
                            args.IsValid = false;
                            document.getElementById("<%=txtDay.ClientID%>").value = '';
                            return;
                        }
                    }
                    else {
                        val.errormessage = errorMessage[5];
                        txtday.className = 'ValidtionStyle';
                        args.IsValid = false;
                        document.getElementById("<%=txtDay.ClientID%>").value = '';
                        return;
                    }
              
            }
            return false;
        }
    </script>
    <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table width="97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
                      {
                    %>
                    <tr style="height: 30px;">
                        <td></td>
                    </tr>
                    <%} %>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="middle" align="left" style="width: 100%" colspan="4">
                                        <table style="width: 99%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td valign="bottom">
                                                    <br />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="bottom">
                                                    <table cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                                                <img src="../images/ListPageIcon.png" style="width: 22px; height: 22px;" />
                                                            </td>
                                                            <td valign="middle" align="left" style="width: 50%">
                                                                <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td align="left" style="width: 19%">
                                                    <asp:Label ID="lblMsgMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <span>
                                            <asp:ValidationSummary ID="vsumimport" runat="server" CssClass="mandatory" />
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <span>
                                            <asp:Label ID="lblMsgStatus" runat="server" SkinID="MandatoryText"></asp:Label>&nbsp;
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4" style="width: 45%" height="300px" valign="top">
                                        <table width="100%" cellpadding="0" border="0">
                                            <tr>
                                                <td style="width: 100%" valign="top">
                                                    <table width="100%" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblMapschedule" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="importschedule_content" style="width: 100%;" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                                  
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="right" style="width: 10%">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblMapName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="cboMapname" runat="server" Height="24px" Width="212px" OnSelectedIndexChanged="cboMapname_SelectedIndexChanged" AutoPostBack="true">
                                                                                        </asp:DropDownList>
                                                                                        <asp:HiddenField ID="hinhmapname" runat="server" />

                                                                                    </td>
                                                                                    <td align="left">
                                                                                        <asp:CustomValidator ID="vcstMapname" runat="server" ClientValidationFunction="ClientValidationMapname"
                                                                                            ControlToValidate="cboMapname" CssClass="mandatory" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                    <td align="right">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblFileName" runat="server" SkinID="FieldText"></asp:Label>

                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtFileName" runat="server" Width="220px"></asp:TextBox></td>
                                                                                    <td align="left"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="right" style="width: 10%"></td>
                                                                                  
                                                                                        <td>
                                                                                            <asp:Label ID="lblStartDate" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>
                                                                                            <img src='../Images/cal.png' height="18px" align="middle" onmouseover="fnInitCalendar(this, '<%=txtStartDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '6')">
                                                                                        </td>
                                                                                        <td align="left">
                                                                                            <%-- <asp:CustomValidator ID="vcstStartDate" runat="server" ClientValidationFunction="ClientValidationRenewal"
                                                                                            ControlToValidate="txtStartDate" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>--%></td>
                                                                                        <td align="left"></td>
                                                                                        <td>
                                                                                            <asp:Label ID="lblTimeSpan" runat="server" SkinID="FieldText"></asp:Label></td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="cboHours" runat="server">
                                                                                                <asp:ListItem Selected="True">00</asp:ListItem>
                                                                                                <asp:ListItem>01</asp:ListItem>
                                                                                                <asp:ListItem>02</asp:ListItem>
                                                                                                <asp:ListItem>03</asp:ListItem>
                                                                                                <asp:ListItem>04</asp:ListItem>
                                                                                                <asp:ListItem>05</asp:ListItem>
                                                                                                <asp:ListItem>06</asp:ListItem>
                                                                                                <asp:ListItem>07</asp:ListItem>
                                                                                                <asp:ListItem>08</asp:ListItem>
                                                                                                <asp:ListItem>09</asp:ListItem>
                                                                                                <asp:ListItem>10</asp:ListItem>
                                                                                                <asp:ListItem>11</asp:ListItem>
                                                                                                <asp:ListItem>12</asp:ListItem>
                                                                                                <asp:ListItem>13</asp:ListItem>
                                                                                                <asp:ListItem>14</asp:ListItem>
                                                                                                <asp:ListItem>15</asp:ListItem>
                                                                                                <asp:ListItem>16</asp:ListItem>
                                                                                                <asp:ListItem>17</asp:ListItem>
                                                                                                <asp:ListItem>18</asp:ListItem>
                                                                                                <asp:ListItem>19</asp:ListItem>
                                                                                                <asp:ListItem>20</asp:ListItem>
                                                                                                <asp:ListItem>21</asp:ListItem>
                                                                                                <asp:ListItem>22</asp:ListItem>
                                                                                                <asp:ListItem>23</asp:ListItem>
                                                                                            </asp:DropDownList>
                                                                                            <asp:DropDownList ID="cboMinutes" runat="server">
                                                                                                <asp:ListItem Selected="True">00</asp:ListItem>
                                                                                                <asp:ListItem>30</asp:ListItem>
                                                                                            </asp:DropDownList>
                                                                                        </td>
                                                                                 
                                                                                    <td></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="right" style="width: 10%"></td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblFlatfile" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:FileUpload ID="fuFlatfile" runat="server" Width="210px" enctype="multipart/form-data" />
                                                                                        <asp:HiddenField ID="hinhflatfile" runat="server" />
                                                                                        <asp:CustomValidator ID="vcstFlatfile" runat="server" ClientValidationFunction="ClientValidationFlatfile"
                                                                                            ControlToValidate="fuFlatfile" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>

                                                                                    </td>
                                                                                    <td align="left"></td>
                                                                                    <td align="right"></td>
                                                                                    <td></td>
                                                                                    <td>
                                                                                        <asp:RadioButton ID="radDaily" GroupName="subgrpRecurring" runat="server" />
                                                                                        &nbsp;&nbsp;<asp:RadioButton ID="radWeekly" GroupName="subgrpRecurring" value="Weekly" runat="server" />
                                                                                        &nbsp;&nbsp;<asp:RadioButton ID="radMonthly" GroupName="subgrpRecurring" value="Monthly" runat="server" /></td>
                                                                                    <td align="left"></td>
                                                                                </tr>
                                                                                <tr class="dashboard_content">
                                                                                  
                                                                                    <div id="divRecur" runat="server">                                                                                                                                                                                                                                                                                                                                                                                                                                                                        <table width="100%" border="0" cellspacing="0" cellpadding="0" class="TableBorder">
                                                                            
                                                                            <tr style="height: 23px">
                                                                                <td colspan="3" ></td>
                                                                                <td colspan="2" style="width: 10%" align="right">
                                                                                    <asp:Panel ID="pnlWeekDays" style="display:none" runat="server">
                                                                                        <table style="width: 80%" border="0" align="center" cellpadding="0" cellspacing="0">
                                                                                            <tr>
                                                                                                <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                    <asp:CheckBox ID="chkSunday" runat="server" SkinID="CodingChkBox"  />
                                                                                                </td>
                                                                                                <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                    <asp:CheckBox ID="chkMonday" runat="server" SkinID="CodingChkBox" />
                                                                                                </td>
                                                                                                <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                    <asp:CheckBox ID="chkTuesday" runat="server" SkinID="CodingChkBox"  />
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                    <asp:CheckBox ID="chkWednesday" runat="server" SkinID="CodingChkBox" />
                                                                                                </td>
                                                                                                <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                    <asp:CheckBox ID="chkThursday" runat="server" SkinID="CodingChkBox" />
                                                                                                </td>
                                                                                                <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                    <asp:CheckBox ID="chkFriday" runat="server" SkinID="CodingChkBox" />
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                    <asp:CheckBox ID="chkSaturday" runat="server" SkinID="CodingChkBox" />
                                                                                                </td>
                                                                                                <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                    &nbsp;
                                                                                                </td>
                                                                                                <td style="width: 20%" class="trBgcolorFontBlue">
                                                                                                    &nbsp;
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </asp:Panel>
                                                                                    <asp:Panel ID="pnlMonth" style="display:none" runat="server">
                                                                                        <table border="0" width="100%" cellspacing="3" cellpadding="0">
                                                                                        <tr>
                                                                                        <td class="tdnowrap" width="8%" align="center">
                                                                                            <asp:Label ID="lblDay" runat="server" SkinID="FieldText"></asp:Label>
                                                                                           <asp:TextBox ID="txtDay"  runat="server" style="float:none;" Width="30px"></asp:TextBox>
                                                                                            <asp:Label ID="lblDayOfeveryMonth" runat="server" SkinID="FieldText"></asp:Label>
                                                                                            <asp:CustomValidator ID="vcstday" runat="server" ClientValidationFunction="IsValidDay"
                                                                                    ControlToValidate="txtDay" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                        </td>
                                                                                        </tr>
                                                                                        </table>
                                                                                        
                                                                                    </asp:Panel>
                                                                                </td>
                                                                            </tr>                                                                        
                                                                        </div>
                                                                                       
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 5%" align="right"></td>
                                                                                    <td style="width: 10%"></td>
                                                                                    <td style="width: 30%">
                                                                                        <asp:Button ID="cmdSchedule" runat="server" OnClick="cmdSchedule_Click" />
                                                                                        <asp:Button ID="cmdCancle" runat="server" OnClick="cmdCancle_Click" CausesValidation="False" />
                                                                                    </td>
                                                                                    <td style="width: 10%"></td>
                                                                                    <td></td>
                                                                                </tr>
                                                                               
                                                                            </table>
                                                                     
                                                                                        
                                                                                           
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td class="box_footer"></td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>

                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 100%" valign="top">
                                                    <table width="100%" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblSchedulelist" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="fielddetails_content" style="width: 100%;" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top" align="center">
                                                                            <asp:GridView ID="dbgImportscheduleList" runat="server" SkinID="RegularGridView" Width="100%"
                                                                                AllowSorting="True" ShowHeaderWhenEmpty="True" EmptyDataText="No data found" OnRowDataBound="dbgImportscheduleList_RowDataBound" OnRowCommand="dbgImportscheduleList_RowCommand">
                                                                                <Columns>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHFileName" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblFileName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                            <%--  <asp:HyperLink ID="lnkFileName" runat="server" SkinID="GridLink" CommandArgument='<%# Eval("ImportID")%>' CommandName="EDITSCHEDULELIST"></asp:HyperLink>
                                                                                            <asp:LinkButton ID="lnkFileName" runat="server" SkinID="GridLink" CommandName="EDITSCHEDULELIST"></asp:LinkButton>--%>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField Visible="false">
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHMapID" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblMapID" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField Visible="false">
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHImportID" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblImportID" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHStartDate" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblStartDate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHTimeStamp" runat="server" SkinID="GridHeaderLabel" ></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblTimeStamp" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHLanguage" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblLanguage" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField SortExpression="EDIT">
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4" border="0">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHeaderEdit" runat="server" ForeColor="White"> </asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:ImageButton ID="imgBtnEdit" runat="server" Height="20px" ImageAlign="AbsBottom" OnClientClick="" ImageUrl="../Images/i.png" ToolTip="" CommandName="EDITSCHEDULELIST" CausesValidation="False" />
                                                                                        </ItemTemplate>
                                                                                        <HeaderStyle Width="10%" />
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField SortExpression="DELETE">
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4" border="0">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblHeaderDelete" runat="server" ForeColor="White"> </asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:ImageButton ID="imgBtnDelete" runat="server" Height="20px" OnClientClick="return getConfirmation();"
                                                                                                ImageAlign="AbsBottom" ImageUrl="../Images/delete.png" ToolTip="" CommandArgument='<%# Eval("ImportID")%>' CommandName="DELETESCHEDULELIST" CausesValidation="False" />
                                                                                        </ItemTemplate>
                                                                                        <HeaderStyle Width="10%" />
                                                                                    </asp:TemplateField>
                                                                                </Columns>
                                                                            </asp:GridView>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td class="box_footer"></td>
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
                            </table>
                        </td>
                    </tr>
                </table>

            </td>
        </tr>
        <tr style="height: 30px;">
            <td></td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhModify" runat="server" />
     <asp:HiddenField ID="hinhSchErrorMsg" runat="server" />
</asp:Content>



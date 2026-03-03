<%@ Page Title="" Language="C#" MasterPageFile="Reports.master" AutoEventWireup="true"
    CodeBehind="CreateUpdateReport.aspx.cs" Inherits="Acceliant.Reports.CreateUpdateReport" %>

<asp:Content ID="ReportListContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <link rel='stylesheet' href='../css/calendar.css' title='calendar'>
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

        function ShowDaily(val) {
            document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
            document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
        }

        function ShowWeekDays(val) {
            document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
        }

        function ShowMonth(val) {
            document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'block';
             document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
         }



         function CheckRecurring() {
             Parent = document.getElementById("<%=radRecurring.ClientID%>");
            if (Parent.checked == true)
                document.getElementById("<%=radDaily.ClientID%>").checked = true;

        }

        function StopReportGenration(val) {

            document.getElementById('<%=divRecur.ClientID%>').style.display = 'none';
        }

        function OnDemand(val) {
            document.getElementById('<%=divRecur.ClientID%>').style.display = 'none';
            document.getElementById('<%=divFilter.ClientID%>').style.display = 'none';
        }

        function Recurring(val) {
            document.getElementById('<%=divRecur.ClientID%>').style.display = 'block';
            document.getElementById('<%=radDaily.ClientID%>').checked = true;
            document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
            document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
            document.getElementById('<%=pnlDate.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlFilter.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlGrid.ClientID%>').style.display = 'block';
            document.getElementById('<%=divFilter.ClientID%>').style.display = 'block';  
        }

        function Daily(val) {

            document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
            document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
            document.getElementById('<%=pnlDate.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlFilter.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlGrid.ClientID%>').style.display = 'block';
        }

        function Weekly(val) {

            document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
            document.getElementById('<%=pnlDate.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlFilter.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlGrid.ClientID%>').style.display = 'block';
        }
        function Monthly(val) {

            document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
            document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlDate.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlFilter.ClientID%>').style.display = 'block';
            document.getElementById('<%=pnlGrid.ClientID%>').style.display = 'block';
        }


        function ClientValidationReportDefName(val, args) {
            var objDefName = document.getElementById('<%=txtReportName.ClientID%>');
            var DefName = args.Value;
            var errorMessage = document.getElementById('<%=hinhDefnMsg.ClientID%>').value.split('|');
            var Index = -1;
            if (DefName.length == 0) {
                Index = 0;
            }
            else if (!IsAlphaNumeric(DefName))
                Index = 1;
            else if (!HasSpecialCharactersAndNumbers(DefName.charAt(0)))
                Index = 3;
            else if (DefName.length > 30)
                Index = 4;
            if (Index == -1) {
                args.IsValid = true;
                objDefName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objDefName.className = 'ValidtionStyle';
                args.IsValid = false;
            }

            return;
        }

        function ClientValidationPrivilege(val, args) {
            var objPrivList = document.getElementById('<%=lstPrivileges.ClientID%>');
            var Privilege = args.Value;
            var errorMessage = document.getElementById('<%=hinhSchErrorMsg.ClientID%>').value.split('|');
             var Index = -1;
             var b;
             var weekCheck = -1;

             for (i = 0; i < objPrivList.length; i++) {
                 if (objPrivList.options[i].selected) { var b = 1 }

             }
             if (!b) {
                 Index = 0;
             }
             if (Index == -1) {
                 args.IsValid = true;
             }
             else {
                 val.errormessage = errorMessage[Index];
                 args.IsValid = false;
             }
             return;
         }
         function ClientValidationRenewal(val, args) {

             var errorMessage = document.getElementById('<%=hinhSchErrorMsg.ClientID%>').value.split('|');
            var Index = -1;
            var b;
            var weekCheck = -1;
            var strappend = 'Validation';
            if (document.getElementById('<%=radRecurring.ClientID%>').checked == true) {
                 if (document.getElementById('<%=txtStartDate.ClientID%>').value == '') {
                     Index = 1;
                     if (strappend != 'Validation')
                         strappend = strappend + "<li>" + errorMessage[1] + "</br></li>";
                     else
                         strappend = errorMessage[1] + "</br>";
                 }
             }
             if (document.getElementById('<%=radWeekly.ClientID%>').checked == true) {

                if (document.getElementById('<%=chkSunday.ClientID%>').checked == true)
                    weekCheck = 1;
                if (document.getElementById('<%=chkMonday.ClientID%>').checked == true)
                    weekCheck = 1;
                if (document.getElementById('<%=chkTuesday.ClientID%>').checked == true)
                    weekCheck = 1;
                if (document.getElementById('<%=chkWednesday.ClientID%>').checked == true)
                    weekCheck = 1;
                if (document.getElementById('<%=chkThursday.ClientID%>').checked == true)
                    weekCheck = 1;
                if (document.getElementById('<%=chkFriday.ClientID%>').checked == true)
                    weekCheck = 1;
                if (document.getElementById('<%=chkSaturday.ClientID%>').checked == true)
                    weekCheck = 1;

                if (weekCheck == -1) {
                    Index = 3;
                    if (strappend != 'Validation')
                        strappend = strappend + "<li>" + errorMessage[3] + "</br></li>";
                    else
                        strappend = errorMessage[3] + "</br>";
                }

            }
            if (document.getElementById('<%=radMonthly.ClientID%>').checked == true) {
                if (document.getElementById('<%=txtDay.ClientID%>').value == '') {
                    Index = 4;
                    if (strappend != 'Validation')
                        strappend = strappend + "<li>" + errorMessage[4] + "</br></li>";
                    else
                        strappend = errorMessage[4] + "</br>";
                }
            }
            if (Index == -1) {
                if (document.getElementById('<%=hinhModify.ClientID%>').value == "1") {
                    var strEle = document.getElementById(val);
                    if (strEle.checked) {
                        strStatus = confirm(strMsg);
                        if (strStatus == false)
                            args.IsValid = false;
                        else
                            args.IsValid = true;
                    }
                }

            }
            else {
                //val.errormessage = errorMessage[Index];             
                val.errormessage = strappend;
                args.IsValid = false;
            }
            return;
        }
        function Validate(val, msg) {
            var t = true;
            if (document.getElementById('<%=radStopReportGeneration.ClientID%>').checked == true) {
                if (!confirm(msg)) {
                    t = false;
                }
            }
            return t;
        }
        function IsValidDay(val, args) {
            if (document.getElementById('<%=radRecurring.ClientID%>').checked == true) {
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
            }
            return false;
        }
    </script>
    <asp:HiddenField ID="hinhUTCTime" runat="server" />
    <asp:HiddenField ID="hinhFinalStartDate" runat="server" />
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 20px">
            <td colspan="6">&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td style="width: 2%">&nbsp;
                        </td>
                        <td class="pageImageIcon dyn-color" style="width: 2%">
                            <img src="../images/createreport.png" style="width: 20px; height: 20px;" />
                        </td>
                        <td class="tdnowrap" style="width: 95%;" colspan="4">
                            <asp:Label ID="lblCreateReport" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 20px">
            <td style="width: 2%" colspan="6">&nbsp;
            </td>
        </tr>

        <tr style="height: 210px">
            <td style="width: 2%">&nbsp;
            </td>
            <td align="left" valign="top" colspan="5">
                <table style="width: 90%" border="0" cellspacing="0" cellpadding="0" align="left">
                    <tr>
                        <td colspan="6">
                            <asp:Label ID="lblErrorMessage" runat="server" Visible="False" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            <asp:ValidationSummary ID="vsumImportDefinition" runat="server" CssClass="mandatory" />
                        </td>
                    </tr>

                    <tr>
                        <td colspan="6" class="box_header">
                            <asp:Label ID="lblDefineSchedule" SkinID="DashboardText" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 3px">
                        <td colspan="6"></td>
                    </tr>
                    <tr>
                        <td>
                            <table style="width: 100%" border="0" class="userdetails_content" cellspacing="0" cellpadding="0" align="left">

                                <tr style="height: 3px" class="dashboard_content">
                                    <td colspan="6"></td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td style="width: 1%">&nbsp;
                                    </td>
                                    <td style="width: 10%; height: 25px" align="left">
                                        <asp:Label ID="lblDefinition" runat="server" SkinID="FieldText"></asp:Label>
                                    </td>
                                    <td style="width: 2%"></td>
                                    <td align="left">
                                        <asp:Label ID="lblDefinitionName" runat="server" SkinID="FieldText"></asp:Label>
                                    </td>
                                    <td style="width: 2%">&nbsp;
                                    </td>
                                    <td style="width: 2%">&nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td style="width: 1%"></td>
                                    <td style="width: 10%; height: 25px" align="left">
                                        <asp:Label ID="lblReportName" runat="server" SkinID="FieldText"></asp:Label>
                                    </td>
                                    <td style="width: 2%"></td>
                                    <td align="left">
                                        <asp:TextBox ID="txtReportName" runat="server" Width="200px" SkinID="FieldText"></asp:TextBox>
                                    </td>
                                    <td style="width: 2%">
                                        <asp:CustomValidator ID="vcstRptDefName" runat="server" ClientValidationFunction="ClientValidationReportDefName"
                                            ControlToValidate="txtReportName" CssClass="mandatory" ValidateEmptyText="True"
                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                    </td>
                                    <td style="width: 2%">&nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content" style="height: 140px">
                                    <td style="width: 1%"></td>
                                    <td style="width: 10%; height: 25px" align="left">
                                        <asp:Label ID="lblViewPrivileges" runat="server" SkinID="FieldText"></asp:Label>
                                    </td>
                                    <td style="width: 2%"></td>
                                    <td align="left">
                                        <asp:ListBox ID="lstPrivileges" runat="server" SkinID="FieldText" Style="width: 205px; height: 90px"
                                            SelectionMode="Multiple"></asp:ListBox>
                                        <br />
                                        <br />
                                        <asp:Label ID="lblUserNote" runat="server" SkinID="FieldText"></asp:Label>
                                    </td>
                                    <td style="width: 2%">
                                        <asp:CustomValidator ID="vcstPrivilege" runat="server" ClientValidationFunction="ClientValidationPrivilege"
                                            ControlToValidate="lstPrivileges" CssClass="mandatory" ValidateEmptyText="True"
                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                    </td>
                                    <td style="width: 2%">&nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td colspan="3" style="width: 1%"></td>
                                    <td align="left" colspan="3">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="0" class="table_border">
                                            <tr style="width: 30%; height: 20px;" class="box_header">
                                                <td colspan="3" class="tdnowrap">
                                                    <asp:Label ID="lblRenewalFrequency" runat="server" SkinID="DashboardText"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3"></td>
                                            </tr>
                                            <tr style="height: 23px" class="RowColor2">
                                                <td style="width: 5%" align="left" class="tdnowrap">
                                                    <asp:RadioButton ID="radOnDemand" GroupName="grpRenFreq" runat="server" />
                                                </td>
                                                <td style="width: 5%" align="left" class="tdnowrap">
                                                    <asp:RadioButton ID="radRecurring" GroupName="grpRenFreq" runat="server" />
                                                </td>
                                                <td style="width: 10%" align="left" class="tdnowrap">
                                                    <asp:RadioButton ID="radStopReportGeneration" GroupName="grpRenFreq" runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td colspan="3" style="width: 1%"></td>
                                    <td align="left" colspan="3">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                            <tr>
                                                <td>&nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td colspan="3" style="width: 1%"></td>
                                    <td colspan="3">
                                        <div id="divRecur" runat="server">
                                            <table width="100%" border="0" cellspacing="0" cellpadding="0"  class="table_border">
                                                <tr style="height: 30px">
                                                    <td>&nbsp;</td>
                                                    <asp:Panel ID="pnlDate" runat="server">
                                                        <td style="width: 15%" class="tdnowrap">
                                                            <asp:Label ID="lblIfRecurringStart" runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>
                                                        <td style="width: 10%" align="center">
                                                            <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 10%">
                                                            <img src='../Images/cal.png' height="18px" align="middle" onmouseover="fnInitCalendar(this, '<%=txtStartDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '6')">
                                                            <asp:CustomValidator ID="vcstStartDate" runat="server" ClientValidationFunction="ClientValidationRenewal"
                                                                ControlToValidate="txtStartDate" CssClass="mandatory" ValidateEmptyText="True"
                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                        </td>
                                                        <td style="width: 5%">
                                                            <asp:Label ID="lblTime" runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>
                                                        <td style="width: 10%; vertical-align: middle;">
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
                                                            :
                                                  <%--      </td>
                                                        <td style="width: 5%;vertical-align:middle;">--%>
                                                            <asp:DropDownList ID="cboMinutes" runat="server">
                                                                <asp:ListItem Selected="True">00</asp:ListItem>
                                                                <asp:ListItem>30</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td style="width: 10%">
                                                            <asp:Label ID="lblTimeZone" runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>
                                                        <td class="tdnowrap" style="width: 45%" align="center">
                                                            <asp:RadioButton ID="radDaily" GroupName="subgrpRecurring" runat="server" />
                                                            &nbsp;&nbsp;<asp:RadioButton ID="radWeekly" GroupName="subgrpRecurring" runat="server" />
                                                            &nbsp;&nbsp;<asp:RadioButton ID="radMonthly" GroupName="subgrpRecurring" runat="server" />
                                                        </td>
                                                    </asp:Panel>

                                                </tr>
                                                <tr style="height: 20px">
                                                    <td colspan="2">&nbsp;</td>
                                                </tr>
                                                </table>

                                                 <table width="100%" border="0" cellspacing="0" cellpadding="0"  class="table_border">
                                                      <tr style="height: 20px">
                                                    <td colspan="2">&nbsp;</td>
                                                </tr>
                                                <tr style="height: 23px">
                                                    <td colspan="2">&nbsp;</td>
                                                    <td style="width: 80%" align="left">
                                                        <asp:Panel ID="pnlWeekDays" runat="server">
                                                            <table style="width: 100%" border="0" align="center" cellpadding="0" cellspacing="0">
                                                                <tr>
                                                                    <td style="width: 20%" class="trBgcolorFontBlue">
                                                                        <asp:CheckBox ID="chkSunday" runat="server" SkinID="CodingChkBox" />
                                                                    </td>
                                                                    <td style="width: 20%" class="trBgcolorFontBlue">
                                                                        <asp:CheckBox ID="chkMonday" runat="server" SkinID="CodingChkBox" />
                                                                    </td>
                                                                    <td style="width: 20%" class="trBgcolorFontBlue">
                                                                        <asp:CheckBox ID="chkTuesday" runat="server" SkinID="CodingChkBox" />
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
                                                                    <td style="width: 20%" class="trBgcolorFontBlue">&nbsp;
                                                                    </td>
                                                                    <td style="width: 20%" class="trBgcolorFontBlue">&nbsp;
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>

                                                    </td>
                                                </tr>
                                                <tr style="height: 20px">
                                                    <td colspan="2">&nbsp;</td>
                                                </tr>
                                                <tr>
                                                    <td>&nbsp;</td>
                                                    <td colspan="2">
                                                        <asp:Panel ID="pnlMonth" runat="server">
                                                            <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblDay" runat="server" SkinID="FieldText"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtDay" runat="server" Width="30px"></asp:TextBox>   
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
                                                <tr valign="top" style="height: 23px">
                                                    <td>&nbsp;</td>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td colspan="3" style="width: 1%"></td>
                                    <td colspan="3">
                                        <div id="divFilter" style="display: none" runat="server">
                                            <table width="100%" border="0" cellspacing="0" cellpadding="0" class="table_border">
                                                <tr valign="top" style="height: 23px">
                                                    <td>&nbsp;</td>
                                                    <td>
                                                        <asp:Panel ID="pnlFilter" runat="server">
                                                            <asp:Label ID="lblFilterOptional" runat="server" SkinID="FieldText"></asp:Label>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr valign="top">
                                                    <td>&nbsp;</td>
                                                    <td>
                                                        <table style="width: 100%" cellpadding="2" cellspacing="2" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Panel ID="pnlGrid" runat="server">
                                                                        <asp:GridView ID="dbgReportFilter" runat="server" Width="100%" SkinID="RegularGridView"
                                                                            OnRowDataBound="dbgReportFilter_RowDataBound" ShowHeader="False">
                                                                            <Columns>
                                                                                <asp:TemplateField>
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblField" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField>
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtFilter" Width="250" ReadOnly="true"  runat="server"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField>
                                                                                    <ItemTemplate>
                                                                                        <asp:DropDownList ID="cboDataType" runat="server">
                                                                                        </asp:DropDownList>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField>
                                                                                    <ItemTemplate>
                                                                                        <asp:DropDownList ID="cboOperator" runat="server">
                                                                                        </asp:DropDownList>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField>
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblValue" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField>
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtValue" Width="250" runat="server"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td colspan="6">&nbsp;
                                    </td>
                                </tr>

                                <tr>
                                    <td>&nbsp;
                                    </td>
                                    <td colspan="5">&nbsp;
                                    </td>
                                </tr>

                                <tr>
                                    <td>&nbsp;
                                    </td>
                                    <td colspan="5">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;
                                    </td>
                                    <td colspan="5">&nbsp;
                                    </td>
                                </tr>

                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="box_footer">&#160;</td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr style="height: 30px" valign="middle">
            <td style="width: 2%">&nbsp;
            </td>
            <td colspan="5">
                <table style="width: 100%" cellpadding="0" cellspacing="0" border="0" align="left">
                    <tr>
                        <td valign="middle">
                            <asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
                            &nbsp;<asp:Button ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 50px">
            <td colspan="6">&nbsp;</td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhDefnMsg" runat="server" />
    <asp:HiddenField ID="hinhSchErrorMsg" runat="server" />
    <asp:HiddenField ID="hinhCheck" Value="0" runat="server" />
    <asp:HiddenField ID="hinhModify" runat="server" />
</asp:Content>

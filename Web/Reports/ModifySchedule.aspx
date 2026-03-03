<%@ Page Title="" Language="C#" MasterPageFile="Reports.master" AutoEventWireup="true" CodeBehind="ModifySchedule.aspx.cs" Inherits="Acceliant.Reports.ModifySchedule" %>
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

    function CheckRecurring() {
        Parent = document.getElementById('<%=radRecurring.ClientID%>');
        if (Parent.checked == true)
            document.getElementById('<%=radDaily.ClientID%>').checked = true;
        
    }
    function OnDemand(val) {
        document.getElementById('<%=divRecur.ClientID%>').style.display = 'none';
       
    }

    function Recurring(val) {
        document.getElementById('<%=divRecur.ClientID%>').style.display = 'block';
        document.getElementById('<%=radDaily.ClientID%>').checked = true;
        document.getElementById('<%=pnlWeekDays.ClientID%>').style.display = 'none';
        document.getElementById('<%=pnlMonth.ClientID%>').style.display = 'none';
        document.getElementById('<%=pnlDate.ClientID%>').style.display = 'block';
        document.getElementById('<%=pnlFilter.ClientID%>').style.display = 'block';
        document.getElementById('<%=pnlGrid.ClientID%>').style.display = 'block';
      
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
   function StopReportGenration(val) {

       document.getElementById('<%=divRecur.ClientID%>').style.display = 'none';
   }

        function ClientValidationReportDefName(val, args) {
        var objDefName = document.getElementById('<%=txtReportName.ClientID%>');
        var DefName = args.Value;
        var errorMessage = document.getElementById('<%=hinhDefnMsg.ClientID%>').value.split('|');
        var Index = -1;
        if (DefName.length == 0) {
            Index = 0;
        }
        else if (!ValidateName(DefName))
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
        if (document.getElementById('<%=radRecurring.ClientID%>').checked == true) {
            if (document.getElementById('<%=txtStartDate.ClientID%>').value == '') {
                Index = 1;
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

            if (weekCheck == -1)
                Index = 3;
        }
        if (document.getElementById('<%=radMonthly.ClientID%>').checked == true) {
            if (document.getElementById('<%=txtDay.ClientID%>').value == '') {
                Index = 4;
            }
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
</script>
    <table width="100%" cellpadding="0" cellspacing="0" class="TableBorder" style="height: 510px;" border="0">
        <tr valign="top" style="height: 50px">
            <td colspan="2">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 28px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);" valign="middle">
                        <td colspan="4" align="left">
                            <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                <tr>
                                    <td valign="middle" style="width: 3%" align="left" class="ImageColumnWidth">
                                        <img style="vertical-align: bottom" alt="" height="25px" src="../Images/lnb_reportlist_n.png" />
                                    </td>
                                    <td valign="middle" align="left" style="width: 97%">
                                        <asp:Label ID="lblReportSchedule" runat="server" SkinID="HeaderText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 30px">
                        <td class="FilterTableBgColor">
                            &nbsp;<asp:Button ID="cmdSaveChanges" runat="server" OnClick="cmdSaveChanges_Click" />&nbsp;<asp:Button
                                ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 210px">
            <td style="width: 1%">
                &nbsp;
            </td>
            <td align="left" valign="top">
                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td colspan="5" class="mandatoryText">
                           &nbsp;&nbsp; <asp:Label ID="lblErrorMessage" runat="server" Visible="false" SkinId="Mandatory"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="mandatoryText">
                            <asp:ValidationSummary ID="vsumImportDefinition" runat="server" SkinId="Mandatory" />
                        </td>
                    </tr>
                </table>
                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                     <tr>
                        <td style="width: 1%">
                            &nbsp;
                        </td>
                        <td style="width: 10%; height: 25px" align="left">
                            &nbsp;&nbsp;<asp:Label ID="lblDefinition" runat="server" CssClass="PageText"></asp:Label>
                        </td>
                        <td style="width: 2%" class="PageText">
                            :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblDefinitionName" runat="server" CssClass="PageText"></asp:Label>
                        </td>
                        <td style="width: 2%">
                            &nbsp;
                        </td>
                        <td style="width: 2%">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 1%">
                        </td>
                        <td style="width: 10%; height: 25px" class="labelfont" align="left">
                            &nbsp;&nbsp;<asp:Label ID="lblReportName" runat="server" CssClass="PageText"></asp:Label>
                        </td>
                        <td style="width: 2%" class="PageText">
                            :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblReport" runat="server" CssClass="PageText"></asp:Label>
                            <asp:TextBox ID="txtReportName" runat="server" Visible="False"></asp:TextBox>
                        </td>
                        <td style="width: 2%">
                            <asp:CustomValidator ID="vcstRptDefName" runat="server" ClientValidationFunction="ClientValidationReportDefName"
                                ControlToValidate="txtReportName" CssClass="mandatory" ValidateEmptyText="True"
                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>
                        <td style="width: 2%">
                            &nbsp;
                        </td>
                    </tr>
                    <tr style="height: 140px">
                        <td style="width: 1%">
                        </td>
                        <td style="width: 10%; height: 25px" class="labelfont" align="left">
                            &nbsp;&nbsp;<asp:Label ID="lblViewPrivileges" runat="server" CssClass="PageText"></asp:Label>
                        </td>
                        <td style="width: 2%" class="PageText">
                            :
                        </td>
                        <td align="left">
                            <asp:ListBox ID="lstPrivileges" runat="server" CssClass="PageText" Style="width: 205px;
                                height: 90px" SelectionMode="Multiple"></asp:ListBox>
                            <br />
                            <br />
                            <asp:Label ID="lblUserNote" runat="server" CssClass="PageText"></asp:Label>
                        </td>
                        <td style="width: 2%">
                            <asp:CustomValidator ID="vcstPrivilege" runat="server" ClientValidationFunction="ClientValidationPrivilege"
                                ControlToValidate="lstPrivileges" CssClass="mandatory" ValidateEmptyText="True"
                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>
                        <td style="width: 2%">
                            &nbsp;
                        </td>
                       </tr>
                    <tr>
                        <td colspan="3" style="width: 1%">
                        </td>
                        <td align="left">
                            <table width="100%" border="0" cellspacing="0" cellpadding="0" class="TableBorder">
                                <tr style="width: 30%; height: 20px;" class="ContentHeader">
                                    <td colspan="3">
                                        &nbsp;<asp:Label ID="lblRenewalFrequency" runat="server" CssClass="PageText" Font-Bold="True"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                    </td>
                                </tr>
                                <tr style="height: 23px" class="RowColor2">
                                    <td style="width: 10%" align="left">
                                        &nbsp;
                                        <asp:RadioButton ID="radOnDemand" GroupName="grpRenFreq" runat="server" CssClass="PageText" />
                                    </td>
                                    <td style="width: 10%" align="left">
                                        &nbsp;
                                        <asp:RadioButton ID="radRecurring" GroupName="grpRenFreq" runat="server" CssClass="PageText" />
                                    </td>
                                    <td align="left">
                                        <asp:RadioButton ID="radStopReportGeneration" GroupName="grpRenFreq" runat="server" CssClass="PageText" />
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                            </td>
                  </tr>
                    <tr>
                        <td colspan="3" style="width: 1%">
                        </td>
                        <td align="left">
                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                  <td>&nbsp;</td>
                                </tr>
                            </table>
                            </td>
                  </tr>
                    <tr>
                        <td colspan="3" style="width: 1%">
                        </td>
                        <td align="left">
                        <div id="divRecur" runat="server">
                               <table width="100%" border="0" cellspacing="0" cellpadding="0" class="TableBorder">
                                <tr style="height: 30px">
                                    <td colspan="3" class="labelfont" align="left">
                                        <asp:Panel ID="pnlDate" runat="server">
                                          &nbsp;<asp:Label ID="lblIfRecurringStart"
                                                runat="server" CssClass="PageText"></asp:Label><asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>&nbsp;<img src='../Images/cal.gif' height="18px" align='absmiddle' onmouseover="fnInitCalendar(this, '<%=txtStartDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '6')">&nbsp;<asp:Label
                                                    ID="lblTime" runat="server" CssClass="PageText"></asp:Label><asp:DropDownList ID="cboHours"
                                                        runat="server">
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
                                            <asp:DropDownList ID="cboMinutes" runat="server">
                                                <asp:ListItem Selected="True">00</asp:ListItem>
                                                <asp:ListItem>30</asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:Label ID="lblTimeZone" runat="server" CssClass="PageText"></asp:Label>
                                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                            <asp:RadioButton ID="radDaily" GroupName="subgrpRecurring" runat="server" CssClass="PageText" />
                                            &nbsp;<asp:RadioButton ID="radWeekly" GroupName="subgrpRecurring" runat="server"
                                                CssClass="PageText" />
                                            &nbsp;<asp:RadioButton ID="radMonthly" GroupName="subgrpRecurring" runat="server"
                                                CssClass="PageText" />
                                        </asp:Panel>
                                    </td>
                                </tr>
                                <tr style="height: 23px">
                                    <td colspan="3" style="width: 10%" align="left">
                                        <asp:Panel ID="pnlWeekDays" runat="server">
                                            <table style="width: 80%" border="0" align="center" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td style="width: 20%" class="trBgcolorFontBlue">
                                                        <asp:CheckBox ID="chkSunday" runat="server" CssClass="PageText" />
                                                    </td>
                                                    <td style="width: 20%" class="trBgcolorFontBlue">
                                                        <asp:CheckBox ID="chkMonday" runat="server" CssClass="PageText" />
                                                    </td>
                                                    <td style="width: 20%" class="trBgcolorFontBlue">
                                                        <asp:CheckBox ID="chkTuesday" CssClass="PageText" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 20%" class="trBgcolorFontBlue">
                                                        <asp:CheckBox ID="chkWednesday" runat="server" CssClass="PageText" />
                                                    </td>
                                                    <td style="width: 20%" class="trBgcolorFontBlue">
                                                        <asp:CheckBox ID="chkThursday" runat="server" CssClass="PageText" />
                                                    </td>
                                                    <td style="width: 20%" class="trBgcolorFontBlue">
                                                        <asp:CheckBox ID="chkFriday" runat="server" CssClass="PageText" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 20%" class="trBgcolorFontBlue">
                                                        <asp:CheckBox ID="chkSaturday" runat="server" CssClass="PageText" />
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
                                        <asp:Panel ID="pnlMonth" runat="server">
                                            &nbsp;<asp:Label ID="lblDay" runat="server" CssClass="PageText" ></asp:Label><asp:TextBox
                                                ID="txtDay" runat="server" Width="30px"></asp:TextBox>&nbsp;<asp:Label ID="lblDayOfeveryMonth"
                                                    runat="server" CssClass="PageText" ></asp:Label>
                                        </asp:Panel>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" style="width: 40%" class="labelfont" align="left">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr valign="top" style="height: 23px">
                                    <td colspan="3" class="labelfont">
                                        <asp:Panel ID="pnlFilter" runat="server">
                                            &nbsp;<asp:Label ID="lblFilterOptional" runat="server" CssClass="PageText"></asp:Label></asp:Panel>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td colspan="3">
                                        <asp:Panel ID="pnlGrid" runat="server">
                                            <asp:GridView ID="dbgReportFilter" runat="server" Width="100%" SkinID="RegularGridView"
                                               OnRowDataBound="dbgReportFilter_RowDataBound" ShowHeader="False">
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblField" runat="server" Text="Label"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtFilter" Width="250" runat="server"></asp:TextBox>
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
                                                            <asp:Label ID="lblValue" runat="server" Text="Label"></asp:Label>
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
                        </div>
                        </td>
                    </tr>
                    <tr>
            <td>
                &nbsp;
            </td>
        </tr>
                </table>
                </td>
                </tr>
    </table>
    <asp:HiddenField ID="hinhDefnMsg" runat="server" />
    <asp:HiddenField ID="hinhSchErrorMsg" runat="server" />
</asp:Content>

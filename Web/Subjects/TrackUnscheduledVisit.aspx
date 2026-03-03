<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TrackUnscheduledVisit.aspx.cs" Inherits="Acceliant.Subjects.TrackUnscheduledVisit" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title></title>
 </head>
 <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            /*dialogue box center align code*/
            jQuery.fn.center = function () {

                this.css("position", "absolute");
                this.css("top", Math.max(0, (($(window).height() - $(this).outerHeight()) / 2) + $(window).scrollTop()) + "px");
                this.css("left", Math.max(0, (($(window).width() - $(this).outerWidth()) / 2) + $(window).scrollLeft()) + "px");
                return this;
            }
            $(".dyn-color").css("background-color", "<%=strColor%>");
            $(".dyn-fore-color").css("color", "<%=strColor%>");
        });
    </script>
    <script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
    <link rel='stylesheet' href='../css/calendar.css' title='calendar'/>
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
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

            //Example = 01/01/0000  dd/mm/yyyy

            if (oGlobalDateFormat == "1") {
                sDateString = oDateFormat['Date'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['FullYear'];
            }
            //Example = 0000-01-01 yyyy/mm/dd
            if (oGlobalDateFormat == "2") {
                sDateString = oDateFormat['FullYear'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['Date'];
            }
            //Example = Jan-01-0000 mm/dd/yyyy
            if (oGlobalDateFormat == "3") {
                sDateString = oDateFormat['Month'] + "/" + oDateFormat['Date'] + "/" + oDateFormat['FullYear'];
            }
            if (oGlobalDateFormat == "4") {
                sDateString = oDateFormat['Date'] + "-" + oDateFormat['MonthName'] + "-" + oDateFormat['FullYear'];
            }

            return sDateString;
        }
        function RowClick(chkRow, RowNum, SectionListCount) {
            var CheckBox = document.getElementById(chkRow);
            for (i = 0; i < SectionListCount; i++) {
                var chkSelect = "checkbox_" + i;
                document.getElementById(chkSelect).checked = CheckBox.checked;
            }
        }        
        function ClientValidationDate(val, args) 
        {
            var errorMessage = document.getElementById('hinhErrMsg').value.split('|');
            var objDate = document.getElementById('txtDate');
            var Index = -1;
            var Date = args.Value;
            if (Date == "DD-MON-YYYY") 
            {
                val.errormessage = errorMessage[0];
                objDate.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }            
            return;
        }
        function ClientValidationStatus(val, args) {
            var errorMessage = document.getElementById('hinhErrMsg').value.split('|');
            var objStatus = document.getElementById('ddlStatus');
            var Index = -1;
            var Status = args.Value;
            if (Status == "Select") {
                val.errormessage = errorMessage[1];
                objStatus.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function CloseWindow()
        {
            if(document.getElementById("ddlStatus") != null)
		    {
		        var strActionStatus = document.getElementById("ddlStatus").options[document.getElementById("ddlStatus").selectedIndex].text;
		        var strVisitName = document.getElementById("ddlVisitList").options[document.getElementById("ddlVisitList").selectedIndex].text;
                if (document.getElementById('hinhClose').value == 1) 
                {
                    parent.location.href = "TrackPageStatus.aspx?PageSelected=SubjectList&CRFOBJECTID=" + document.getElementById('hinhCRFObjectID').value + "&VISITNAME=" + strVisitName + "&VISITID=" + document.getElementById('ddlVisitList').value + "&STATUS=" + document.getElementById('ddlStatus').value + "&ACTIONSTATUS=" + strActionStatus;
                    ClosePopup();
                }           
            }
        }
    </script>
<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px"
    onload="CloseWindow()">
    <form id="frmTrackUnscheduledVisits" runat="server">
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="tdnowrap" valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom" align="left" style="width: 40%;">
                                        <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>                                   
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
                                    <td>
                                        <asp:ValidationSummary ID="vsumMessage" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr> 
		<asp:Panel ID="pnlUnscheduleVisit" runat="server">
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">                    
                        <asp:Panel ID="pnlNoPrivilege" runat="server">
                            <tr>
                                <td class="subheader dyn-color" align="right">
                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                        <tr valign="top">
                                            <td width="10%" align="left">
                                                <asp:Label ID="lblVisitList" runat="server" SkinID="DashBoardText"></asp:Label>
                                                <asp:DropDownList ID="ddlVisitList" runat="server" OnSelectedIndexChanged="ddlVisitList_SelectedIndexChanged"
                                                    AutoPostBack="true">
                                                </asp:DropDownList>
											</td>
											<td width="40%" align="left">                                                
                                                <asp:Label ID="lblDate" runat="server" SkinID="DashBoardText"></asp:Label>
                                                <asp:TextBox ID="txtDate" runat="server" ReadOnly="True" placeholder="DD-MON-YYYY"></asp:TextBox>
                                                &nbsp;<img src='../Images/cal.png' alt="" height="16px" align="middle" onmouseover="fnInitCalendar(this, '<%=txtDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '4')" />
                                                <asp:CustomValidator ID="vcstDate" runat="server" ClientValidationFunction="ClientValidationDate"
                                                    ControlToValidate="txtDate" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                            </td>
											<td width="30%" align="left">
                                                <asp:Label ID="lblMark" runat="server" SkinID="DashBoardText"></asp:Label>
                                                <asp:DropDownList ID="ddlStatus" runat="server">
                                                </asp:DropDownList>
                                                <asp:CustomValidator ID="vcstStatus" runat="server" ClientValidationFunction="ClientValidationStatus"
                                                    ControlToValidate="ddlStatus" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                <asp:Button ID="cmdApply" runat="server" OnClick="cmdApply_Click" />
                                            </td>
											<td width="20%" align="left">
											</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </asp:Panel>
                        <tr style="height: 3px;">
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="center">
                                <asp:GridView ID="dbgTrackList" runat="server" Width="100%" OnRowDataBound="dbgTrackList_RowDataBound"
                                    AllowSorting="True" ShowHeaderWhenEmpty="True" SkinID="RegularGridView">
                                    <Columns>
                                        <asp:TemplateField SortExpression="SITE">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkRowCheck" runat="server" />
                                                <asp:HiddenField ID="hinhTrackPageStatus" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle Width="5%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:Label ID="lblHeader" runat="server" SkinID="GridHeaderLink"></asp:Label>
                                                <asp:HiddenField ID="hinhSectionID" runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowCheck" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                <asp:HiddenField ID="hinhRowSectionID" runat="server" />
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
                        <tr>
                            <td style="background-color: white" height="5px" valign="top">
                                <table width="100%" cellpadding="5" border="0">
                                    <tr>
                                        <td style="width: 50%" valign="top">
                                            <table width="100%" cellpadding="0" cellspacing="5" border="0">
                                                <tr>
                                                    <td class="TrackReceive" style="width: 15px">
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblReceive" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackDuplicate" style="width: 15px">
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblDuplicate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackMissing" style="width: 15px">
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblMissing" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackNoEntry" style="width: 15px">
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblNoEntry" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackEntry" style="width: 15px">
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblEntry" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackEntered" style="width: 15px">
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblEntered" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackArchived" style="width: 15px">
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblArchived" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackDeleted" style="width: 15px">
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblDeleted" runat="server" SkinID="GridRowLabel"></asp:Label>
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
    </table>
    <asp:HiddenField ID="hinhErrMsg" runat="server" />
    <asp:HiddenField ID="hinhClose" runat="server" />
    <asp:HiddenField ID="hinhVisitID" runat="server" />
    <asp:HiddenField ID="hinhCRFObjectID" runat="server" />    
    </form>
</body>
</html>

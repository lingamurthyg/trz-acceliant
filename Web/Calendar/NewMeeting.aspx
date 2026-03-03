<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="NewMeeting.aspx.cs" Inherits="Acceliant.Calendar.NewMeeting" %>
<asp:Content ID="NewMeetingContent" ContentPlaceHolderID="cphAdmin" runat="server">
<script language="javascript" type="text/javascript">
    function AssignUsers(txtClientId, valClientId) {
        var UserIds;
        var UserNames;
        var fieldtest;
        UserIds = document.getElementById(valClientId).value;
        UserNames = document.getElementById(txtClientId).value;
        fieldtest = '../Users/Addressbook.aspx?FromPage=<%=strFromPageToAddressBook%>&ctlId=' + valClientId + '&ctlTxt=' + txtClientId;
        //var temp = open(fieldtest, '', 'width=550,height=400 ,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
        ShowPopup(700, 400, fieldtest);
        return false;
    }
    function callavail(strurl) {
        var curDate = document.getElementById("<%=ddlStartMon.ClientID%>").value + "/" + document.getElementById("<%=ddlStartDay.ClientID%>").value + "/" + document.getElementById("<%=ddlStartYear.ClientID%>").value;
        var addrlist = document.getElementById("<%=txtCalendarTo.ClientID%>").value;
        if (addrlist == "") {
            alert("<%=strEnterSomeAddress%>");
            return;
        }
        strurl = strurl + "?date=" + curDate + "&addrlist=" + addrlist;
        ShowPopup(900, 300, strurl);
        //window.open(strurl, "AttendeeAvailability", "width=730,height=250,top=100,bottom=50,left=100,right=15,menubar=no,location=no,scrollbars=yes,resizable=yes");
        return false;
    }
    function ClientValidationSendTo(val, args) {
        var errorMessage = document.getElementById('<%=hinhSendToErrMsg.ClientID%>').value;
        var objUsers = document.getElementById('<%=txtCalendarTo.ClientID%>');
        if (args.Value.length == 0) {
            val.errormessage = errorMessage;
            objUsers.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        else {
            args.IsValid = true;
            objUsers.className = 'textBox';
        }
        return;
    }

    function ClientValidationCalendarTitle(val, args) {
        var errorMessage = document.getElementById('<%=hinhTitleErrMsg.ClientID%>').value;
        var objTitle = document.getElementById('<%=txtCalendarTitle.ClientID%>');
        if (args.Value.length == 0) {
            val.errormessage = errorMessage;
            objTitle.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        else {
            args.IsValid = true;
            objTitle.className = 'textBox';
        }
        return;
    }

    function ClientValidationDesc(val, args) {
        var errorMessage = document.getElementById('<%=hinhDescErrMsg.ClientID%>').value;
        var objDesc = document.getElementById('<%=txtDescription.ClientID%>');
        if (args.Value.length == 0) {
            val.errormessage = errorMessage;
            objDesc.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        else {
            args.IsValid = true;
            objDesc.className = 'textBox';
        }
        return;
    }
</script>
<table width="100%" cellpadding="0" cellspacing="0" style="height: 510px;">
<tr>
<td>
<table align="center" width="97%" cellpadding="0" cellspacing="0" style="height: 510px;">
        <tr>
                <td valign="middle" align="left" style="width:100%" colspan="4">
                    <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td valign="bottom"><br /></td>
                        </tr>
                        <tr>
                            <td valign="bottom">
                                <table cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="pageImage dyn-color" style="width:1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width:20px;height:20px;" />
                                        </td>
                                        <td style="width: 80%" valign="bottom">
                                            <asp:label id="lblHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="right" style="width: 19%">
                                <asp:label id="lblMsgMandatory" runat="server" skinid="MandatoryText"></asp:label>
                            </td>
                        </tr>
                    </table>
            </td>
        </tr>  
        <tr style="height:5px;" valign="top">
            <td>
            </td>
        </tr>
        <tr valign="top">
            <td valign="top">
                <span>
                <asp:ValidationSummary ID="vsumCalendar" runat="server" CssClass="mandatory" />
                </span>
            </td>
        </tr>
        <tr valign="top">
            <td valign="top">
                <span>
                <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                </span>
            </td>
        </tr>              
        <tr>
            <td valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td colspan="3" height="180px" valign="top">
                            <table style="width: 55%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblTableHeading" SkinID="DashboardText" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 3px">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td valign="top">
                                                                <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="height:5px;">
                                                                        </td>
                                                                    </tr>
                                            <tr>
                                                <td>
                                                <span class="mandatory">*</span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCalendarTo" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b>
                                                </td>
                                                <td>
                                                <table>
                                                <tr>
                                                <td>
                                                    <asp:TextBox ID="txtCalendarTo" runat="server" Width="208px" MaxLength="60"></asp:TextBox>
                                                    <asp:HiddenField ID="hinhSendToErrMsg" runat="server" />
                                                    <asp:HiddenField ID="hinhCalendarToID" runat="server" />
                                                    <asp:CustomValidator ID="vcstCalendarTo" runat="server" ClientValidationFunction="ClientValidationSendTo"
                                                        ControlToValidate="txtCalendarTo" CssClass="mandatory" ValidateEmptyText="True" Display="Dynamic" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>                                                
                                                </td>
                                                <td align="left">
                                                    <asp:Button ID="cmdSelectCalendarTo" runat="server" />
                                                </td>
                                                </tr>
                                                </table>
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    &#160;
                                                </td>
                                                <td>
                                                    &#160;
                                                </td>
                                                <td>
                                                    &#160;
                                                </td>
                                                <td>
                                                    <asp:linkbutton id="lbtAvailability" runat="server" CausesValidation="False" 
                                                        SkinID="LinkButton"></asp:linkbutton>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                <span class="mandatory">*</span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCalendarTitle" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtCalendarTitle" runat="server" Width="208px" MaxLength="30"></asp:TextBox>
                                                    <asp:HiddenField ID="hinhTitleErrMsg" runat="server" />
                                                    <asp:CustomValidator ID="vcstCalendarTitle" runat="server" ClientValidationFunction="ClientValidationCalendarTitle"
                                                        ControlToValidate="txtCalendarTitle" CssClass="mandatory" ValidateEmptyText="True" Display="Dynamic" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>                                                
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                <span class="mandatory">*</span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblMeetingDate" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b>
                                                </td>
                                                <td>
                                                    <table style="width: 30%;" cellpadding="1" cellspacing="0" border="0">
                                                        <tr>
                                                            <td>
                                                                <asp:DropDownList ID="ddlStartDay" runat="server">
                                                                    <asp:ListItem Value=" ">Day</asp:ListItem>
                                                                    <asp:ListItem Value="01">1</asp:ListItem>
                                                                    <asp:ListItem Value="02">2</asp:ListItem>
                                                                    <asp:ListItem Value="03">3</asp:ListItem>
                                                                    <asp:ListItem Value="04">4</asp:ListItem>
                                                                    <asp:ListItem Value="05">5</asp:ListItem>
                                                                    <asp:ListItem Value="06">6</asp:ListItem>
                                                                    <asp:ListItem Value="07">7</asp:ListItem>
                                                                    <asp:ListItem Value="08">8</asp:ListItem>
                                                                    <asp:ListItem Value="09">9</asp:ListItem>
                                                                    <asp:ListItem Value="10">10</asp:ListItem>
                                                                    <asp:ListItem Value="11">11</asp:ListItem>
                                                                    <asp:ListItem Value="12">12</asp:ListItem>
                                                                    <asp:ListItem Value="13">13</asp:ListItem>
                                                                    <asp:ListItem Value="14">14</asp:ListItem>
                                                                    <asp:ListItem Value="15">15</asp:ListItem>
                                                                    <asp:ListItem Value="16">16</asp:ListItem>
                                                                    <asp:ListItem Value="17">17</asp:ListItem>
                                                                    <asp:ListItem Value="18">18</asp:ListItem>
                                                                    <asp:ListItem Value="19">19</asp:ListItem>
                                                                    <asp:ListItem Value="20">20</asp:ListItem>
                                                                    <asp:ListItem Value="21">21</asp:ListItem>
                                                                    <asp:ListItem Value="22">22</asp:ListItem>
                                                                    <asp:ListItem Value="23">23</asp:ListItem>
                                                                    <asp:ListItem Value="24">24</asp:ListItem>
                                                                    <asp:ListItem Value="25">25</asp:ListItem>
                                                                    <asp:ListItem Value="26">26</asp:ListItem>
                                                                    <asp:ListItem Value="27">27</asp:ListItem>
                                                                    <asp:ListItem Value="28">28</asp:ListItem>
                                                                    <asp:ListItem Value="29">29</asp:ListItem>
                                                                    <asp:ListItem Value="30">30</asp:ListItem>
                                                                    <asp:ListItem Value="31">31</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlStartMon" runat="server">
                                                                    <asp:ListItem Value=" ">Month</asp:ListItem>
                                                                    <asp:ListItem Value="01">January</asp:ListItem>
                                                                    <asp:ListItem Value="02">February</asp:ListItem>
                                                                    <asp:ListItem Value="03">March</asp:ListItem>
                                                                    <asp:ListItem Value="04">April</asp:ListItem>
                                                                    <asp:ListItem Value="05">May</asp:ListItem>
                                                                    <asp:ListItem Value="06">June</asp:ListItem>
                                                                    <asp:ListItem Value="07">July</asp:ListItem>
                                                                    <asp:ListItem Value="08">August</asp:ListItem>
                                                                    <asp:ListItem Value="09">September</asp:ListItem>
                                                                    <asp:ListItem Value="10">October</asp:ListItem>
                                                                    <asp:ListItem Value="11">November</asp:ListItem>
                                                                    <asp:ListItem Value="12">December</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlStartYear" runat="server">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                <span class="mandatory">*</span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblStartTime" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b>
                                                </td>
                                                <td>
                                                <table style="width: 20%;" cellpadding="1" cellspacing="0" border="0">
                                                <tr>
                                                <td>
                                                <asp:dropdownlist id="ddlStartHour" runat="server">
															<asp:ListItem Value="00">12 am</asp:ListItem>
															<asp:ListItem Value="01">1 am</asp:ListItem>
															<asp:ListItem Value="02">2 am</asp:ListItem>
															<asp:ListItem Value="03">3 am</asp:ListItem>
															<asp:ListItem Value="04">4 am</asp:ListItem>
															<asp:ListItem Value="05">5 am</asp:ListItem>
															<asp:ListItem Value="06">6 am</asp:ListItem>
															<asp:ListItem Value="07">7 am</asp:ListItem>
															<asp:ListItem Value="08">8 am</asp:ListItem>
															<asp:ListItem Value="09">9 am</asp:ListItem>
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
														</asp:dropdownlist>
                                                </td>
                                                <td>
                                                        <asp:dropdownlist id="ddlStartMin" runat="server">
															<asp:ListItem Value="00">:00</asp:ListItem>
															<asp:ListItem Value="30">:30</asp:ListItem>
														</asp:dropdownlist>
                                                </td>
                                                </tr>
                                                </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                <span class="mandatory">*</span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDuration" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b>
                                                </td>
                                                <td>
                                                <table style="width: 20%;" cellpadding="1" cellspacing="0" border="0">
                                                <tr>
                                                <td>
                                                        <asp:dropdownlist id="ddlDurationHour" runat="server">
															<asp:ListItem Value="01">1</asp:ListItem>
															<asp:ListItem Value="02">2</asp:ListItem>
															<asp:ListItem Value="03">3</asp:ListItem>
															<asp:ListItem Value="04">4</asp:ListItem>
															<asp:ListItem Value="05">5</asp:ListItem>
															<asp:ListItem Value="06">6</asp:ListItem>
															<asp:ListItem Value="07">7</asp:ListItem>
															<asp:ListItem Value="08">8</asp:ListItem>
															<asp:ListItem Value="09">9</asp:ListItem>
															<asp:ListItem Value="10">10</asp:ListItem>
															<asp:ListItem Value="11">11</asp:ListItem>
														</asp:dropdownlist>
                                                </td>
                                                <td>
                                                        <asp:dropdownlist id="ddlDurationMins" runat="server">
															<asp:ListItem Value="00">:00</asp:ListItem>
															<asp:ListItem Value="30">:30</asp:ListItem>
														</asp:dropdownlist>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDurationHours" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                </tr>
                                                </table>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                <span class="mandatory">&#160;</span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblPrivacy" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b>
                                                </td>
                                                <td>
                                                    <asp:radiobuttonlist id="rblPrivacy" runat="server"  RepeatDirection="Horizontal" SkinID="RadioButtonList">
                                                    </asp:radiobuttonlist>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                <span class="mandatory">*</span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b>
                                                </td>
                                                <td>
                                                    <asp:textbox id="txtDescription" runat="server" Rows="4" columns="50" TextMode="MultiLine" MaxLength="1000"></asp:textbox>
                                                    <asp:HiddenField ID="hinhDescErrMsg" runat="server" />
                                                    <asp:CustomValidator ID="vcstCalendarDesc" runat="server" ClientValidationFunction="ClientValidationDesc"
                                                        ControlToValidate="txtDescription" CssClass="mandatory" ValidateEmptyText="True" Display="Dynamic" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>                                                
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                <span class="mandatory">&#160;</span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblRepeatMeeting" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b>
                                                </td>
                                                <td valign="middle">
														<table style="width: 70%;" cellpadding="1" cellspacing="0" border="0">
															<tr>
																<td><asp:radiobuttonlist id="rblRepeatMeeting" runat="server" 
                                                                        RepeatDirection="Horizontal" AutoPostBack="True" 
                                                                        onselectedindexchanged="rblRepeatMeeting_SelectedIndexChanged" SkinID="RadioButtonList">
																	</asp:radiobuttonlist></td>
																<td>
																	<asp:dropdownlist id="ddlRepeatFreq" runat="server" width="78px">
																	</asp:dropdownlist>
                                                                </td>
                                                                <td>
                                                                    <asp:dropdownlist id="ddlRepeatFreUnit" runat="server">
																	</asp:dropdownlist>
                                                                </td>
															</tr>
														</table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                <span class="mandatory">&#160;</span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblUntilDuration" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b>
                                                </td>
                                                <td>
                                                <table style="width: 40%;" cellpadding="1" cellspacing="0" border="0">
                                                <tr>
                                                <td>
                                                    <asp:Label ID="lblUntil" runat="server" SkinID="FieldText"></asp:Label>:
                                                </td>
                                                <td>
                                                <asp:dropdownlist id="ddlUntilDay" runat="server">
															<asp:ListItem Value="01">1</asp:ListItem>
															<asp:ListItem Value="02">2</asp:ListItem>
															<asp:ListItem Value="03">3</asp:ListItem>
															<asp:ListItem Value="04">4</asp:ListItem>
															<asp:ListItem Value="05">5</asp:ListItem>
															<asp:ListItem Value="06">6</asp:ListItem>
															<asp:ListItem Value="07">7</asp:ListItem>
															<asp:ListItem Value="08">8</asp:ListItem>
															<asp:ListItem Value="09">9</asp:ListItem>
															<asp:ListItem Value="10">10</asp:ListItem>
															<asp:ListItem Value="11">11</asp:ListItem>
															<asp:ListItem Value="12">12</asp:ListItem>
															<asp:ListItem Value="13">13</asp:ListItem>
															<asp:ListItem Value="14">14</asp:ListItem>
															<asp:ListItem Value="15">15</asp:ListItem>
															<asp:ListItem Value="16">16</asp:ListItem>
															<asp:ListItem Value="17">17</asp:ListItem>
															<asp:ListItem Value="18">18</asp:ListItem>
															<asp:ListItem Value="19">19</asp:ListItem>
															<asp:ListItem Value="20">20</asp:ListItem>
															<asp:ListItem Value="21">21</asp:ListItem>
															<asp:ListItem Value="22">22</asp:ListItem>
															<asp:ListItem Value="23">23</asp:ListItem>
															<asp:ListItem Value="24">24</asp:ListItem>
															<asp:ListItem Value="25">25</asp:ListItem>
															<asp:ListItem Value="26">26</asp:ListItem>
															<asp:ListItem Value="27">27</asp:ListItem>
															<asp:ListItem Value="28">28</asp:ListItem>
															<asp:ListItem Value="29">29</asp:ListItem>
															<asp:ListItem Value="30">30</asp:ListItem>
															<asp:ListItem Value="31">31</asp:ListItem>
														</asp:dropdownlist>
                                                </td>
                                                <td>
                                                        <asp:dropdownlist id="ddlUntilMonth" runat="server">
															<asp:ListItem Value="01">January</asp:ListItem>
															<asp:ListItem Value="02">February</asp:ListItem>
															<asp:ListItem Value="03">March</asp:ListItem>
															<asp:ListItem Value="04">April</asp:ListItem>
															<asp:ListItem Value="05">May</asp:ListItem>
															<asp:ListItem Value="06">June</asp:ListItem>
															<asp:ListItem Value="07">July</asp:ListItem>
															<asp:ListItem Value="08">August</asp:ListItem>
															<asp:ListItem Value="09">September</asp:ListItem>
															<asp:ListItem Value="10">October</asp:ListItem>
															<asp:ListItem Value="11">November</asp:ListItem>
															<asp:ListItem Value="12">December</asp:ListItem>
														</asp:dropdownlist>
                                                </td>
                                                <td>
                                                        <asp:dropdownlist id="ddlUntilYear" runat="server">
														</asp:dropdownlist>  
                                                </td>
                                                </tr>
                                                </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                <span class="mandatory">&#160;</span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblReminder" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b>
                                                </td>
                                                <td>
                                                <table style="width: 70%;" cellpadding="1" cellspacing="0" border="0">
                                                <tr>
                                                <td>
                                                    <asp:Label ID="lblSendAReminder" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:dropdownlist id="ddlReminder" runat="server">
															<asp:ListItem Value="0">----</asp:ListItem>
															<asp:ListItem Value="15">15 minutes</asp:ListItem>
															<asp:ListItem Value="30">30 minutes</asp:ListItem>
															<asp:ListItem Value="60">1 hour</asp:ListItem>
															<asp:ListItem Value="120">2 hours</asp:ListItem>
															<asp:ListItem Value="180">3 hours</asp:ListItem>
															<asp:ListItem Value="360">6 hours</asp:ListItem>
															<asp:ListItem Value="720">12 hours</asp:ListItem>
															<asp:ListItem Value="1440">1 day</asp:ListItem>
															<asp:ListItem Value="2880">2 days</asp:ListItem>
															<asp:ListItem Value="4320">3 days</asp:ListItem>
															<asp:ListItem Value="5760">4 days</asp:ListItem>
															<asp:ListItem Value="7200">5 days</asp:ListItem>
															<asp:ListItem Value="8640">6 days</asp:ListItem>
															<asp:ListItem Value="10080">7 days</asp:ListItem>
															<asp:ListItem Value="11520">8 days</asp:ListItem>
															<asp:ListItem Value="12960">9 days</asp:ListItem>
															<asp:ListItem Value="14400">10 days</asp:ListItem>
															<asp:ListItem Value="15840">11 days</asp:ListItem>
															<asp:ListItem Value="17280">12 days</asp:ListItem>
															<asp:ListItem Value="18720">13 days</asp:ListItem>
															<asp:ListItem Value="20160">14 days</asp:ListItem>
														</asp:dropdownlist>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblBeforeTheMeeting" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                </tr>
                                                </table>
														
                                                </td>
                                            </tr>


                                            <tr style="height: 10px;" valign="top">
                                                <td>
                                                </td>
                                            </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="box_footer">
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height:10px;" valign="top">
                        <td>
                        </td>
                    </tr>
                    <tr style="height:20px;" valign="top">
                    <td valign="top" align="left">
                        <table width="10%" cellpadding="2" cellspacing="0" border="0">
                            <tr valign="top">
                                <td valign="top">
                                    <asp:Button ID="cmdSave" runat="server" OnClick="cmdSave_Click" />
                                </td>
                                <td valign="top">
                                    <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="False" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    </tr>
                    <tr style="height:10px;" valign="top">
                        <td>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</td>
</tr>
</table>
    <asp:HiddenField ID="hinhEventId" runat="server" />
    <asp:HiddenField ID="hinhMeetingId" runat="server" />
    <asp:HiddenField ID="hinhSelectedAppTime" runat="server" />
    <asp:HiddenField ID="hinhSelectedAppDate" runat="server" />
    <asp:HiddenField ID="hinhMode" runat="server" />
</asp:Content>

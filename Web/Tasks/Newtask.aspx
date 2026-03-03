<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="Newtask.aspx.cs" Inherits="Acceliant.Tasks.Newtask" %>

<asp:Content ID="ComposeContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"> </script>
    <script language="javascript" type="text/javascript">
        //***** Function formating the Date for inputbox *****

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

        function ClientValidationSendTo(val, args) {
            var errorMessage = document.getElementById('<%=hinhSendToErrMsg.ClientID%>').value;
        var objUsers = document.getElementById('<%=txtTaskTo.ClientID%>');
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

    function ClientValidationTaskTitle(val, args) {
        var errorMessage = document.getElementById('<%=hinhTitleErrMsg.ClientID%>').value;
        var objTitle = document.getElementById('<%=txtTaskTitle.ClientID%>');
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


    </script>

    <table width="100%" cellpadding="0" cellspacing="0" style="height: 510px;">
        <tr>
            <td>
                <table align="center" width="97%" cellpadding="0" cellspacing="0" style="height: 510px;">
                    <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
                      {
                    %>
                    <tr style="height: 60px">
                        <td></td>
                    </tr>
                    <%} %>
                    <tr>
                        <td valign="middle" align="left" style="width: 100%" colspan="4">
                            <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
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
                                                    <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                                </td>
                                                <td style="width: 80%" valign="bottom">&nbsp;&nbsp;<asp:Label ID="lblTaskHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td align="right" style="width: 19%">
                                        <asp:Label ID="lblMsgMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 5px;" valign="top">
                        <td></td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:ValidationSummary ID="vsumTask" runat="server" CssClass="mandatory" />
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
                                                                            <asp:Label ID="lblNewTaskMsg" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblTaskTo" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <b>:</b>
                                                                                    </td>
                                                                                    <td>
                                                                                        <table style="width: 60%;" cellpadding="0" cellspacing="0" border="0">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtTaskTo" runat="server" Width="208px"></asp:TextBox>
                                                                                                    <asp:HiddenField ID="hinhSendToErrMsg" runat="server" />
                                                                                                    <asp:HiddenField ID="hinhSendToID" runat="server" />
                                                                                                    <asp:CustomValidator ID="vcstSendTo" runat="server" ClientValidationFunction="ClientValidationSendTo"
                                                                                                        ControlToValidate="txtTaskTo" CssClass="mandatory" ValidateEmptyText="True" Display="Dynamic" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                                </td>
                                                                                                <td align="left">
                                                                                                    <asp:Button ID="cmdSelectSendTo" runat="server" />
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
                                                                                        <asp:Label ID="lblTaskTitle" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <b>:</b>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTaskTitle" runat="server" Width="208px" MaxLength="30"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhTitleErrMsg" runat="server" />
                                                                                        <asp:CustomValidator ID="vcstTaskTitle" runat="server" ClientValidationFunction="ClientValidationTaskTitle"
                                                                                            ControlToValidate="txtTaskTitle" CssClass="mandatory" ValidateEmptyText="True" Display="Dynamic" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblPriority" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <b>:</b>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:RadioButtonList ID="rdlPriority" runat="server"
                                                                                            RepeatDirection="Horizontal" SkinID="RadioButtonList">
                                                                                            <asp:ListItem Value="H"></asp:ListItem>
                                                                                            <asp:ListItem Value="M"></asp:ListItem>
                                                                                            <asp:ListItem Value="L"></asp:ListItem>
                                                                                        </asp:RadioButtonList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblDueDate" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <b>:</b>
                                                                                    </td>
                                                                                    <td>
                                                                                        <table style="width: 80%;" cellpadding="0" cellspacing="0" border="0">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:RadioButtonList ID="rdlDueDate" runat="server"
                                                                                                        RepeatDirection="Horizontal" SkinID="RadioButtonList" AutoPostBack="True"
                                                                                                        OnSelectedIndexChanged="rdlDueDate_SelectedIndexChanged">
                                                                                                        <asp:ListItem Value="0"></asp:ListItem>
                                                                                                        <asp:ListItem Value="1"></asp:ListItem>
                                                                                                    </asp:RadioButtonList>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <table id="tblDueDate" style="width: 100%;" cellpadding="0" cellspacing="0" runat="server" border="0">
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtDueDate" runat="server" MaxLength="12"></asp:TextBox>
                                                                                                                &nbsp;<img src='../Images/cal.png' height='18px' align='absmiddle' onmouseover="fnInitCalendar(this, '<%=txtDueDate.ClientID%>', 'instance=single,close=true', '5')">
                                                                                                                <asp:Label ID="lblDateFormat1" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                                <td></td>
                                                                                                <td>&nbsp;
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblRepeat" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <b>:</b>
                                                                                    </td>
                                                                                    <td>
                                                                                        <table style="width: 60%;" cellpadding="0" cellspacing="0" border="0">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:RadioButtonList ID="rdlRepeat" runat="server"
                                                                                                        RepeatDirection="Horizontal" SkinID="RadioButtonList" AutoPostBack="True"
                                                                                                        OnSelectedIndexChanged="rdlRepeat_SelectedIndexChanged">
                                                                                                        <asp:ListItem Value="0"></asp:ListItem>
                                                                                                        <asp:ListItem Value="1"></asp:ListItem>
                                                                                                    </asp:RadioButtonList>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="cboEvery" runat="server">
                                                                                                        <asp:ListItem Selected="True" Value="Every"></asp:ListItem>
                                                                                                        <asp:ListItem Value="Every 2"></asp:ListItem>
                                                                                                        <asp:ListItem Value="Every 3"></asp:ListItem>
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="cboDuration" runat="server">
                                                                                                        <asp:ListItem Selected="True" Value="Day"></asp:ListItem>
                                                                                                        <asp:ListItem Value="Week"></asp:ListItem>
                                                                                                        <asp:ListItem Value="Month"></asp:ListItem>
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblDuration" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <b>:</b>
                                                                                    </td>
                                                                                    <td>
                                                                                        <table style="width: 70%;" cellpadding="0" cellspacing="0" border="0">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:RadioButtonList ID="rdlDuration" runat="server"
                                                                                                        RepeatDirection="Horizontal" SkinID="RadioButtonList" AutoPostBack="True"
                                                                                                        OnSelectedIndexChanged="rdlDuration_SelectedIndexChanged">
                                                                                                        <asp:ListItem Value="0"></asp:ListItem>
                                                                                                        <asp:ListItem Value="1"></asp:ListItem>
                                                                                                    </asp:RadioButtonList>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <table id="tblUntilDate" style="width: 100%;" cellpadding="0" cellspacing="0" runat="server" border="0">
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtUntilDate" runat="server"></asp:TextBox>
                                                                                                                &nbsp;<img src='../Images/cal.png' height='18px' align='absmiddle' onmouseover="fnInitCalendar(this, '<%=txtUntilDate.ClientID%>', 'instance=single,close=true', '5')">
                                                                                                                <asp:Label ID="lblDateFormat2" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                                <td></td>
                                                                                                <td>&nbsp;
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblMsgBody" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <b>:</b>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtMsgBody" runat="server" Width="400px" MaxLength="64000"
                                                                                            TextMode="MultiLine" Rows="4"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr style="height: 10px;" valign="top">
                                                                                    <td></td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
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
                                <tr style="height: 10px;" valign="top">
                                    <td></td>
                                </tr>
                                <tr style="height: 20px;" valign="top">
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
                                <tr style="height: 10px;" valign="top">
                                    <td></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

</asp:Content>

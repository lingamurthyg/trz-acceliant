<%@ Page Title="" Language="C#" MasterPageFile="Document.Master" AutoEventWireup="true"
    CodeBehind="NewTask.aspx.cs" Inherits="Acceliant.Documents.NewTask" %>

<asp:Content ID="AddNewTask" ContentPlaceHolderID="cphAdmin" runat="server">
    <link rel='stylesheet' href='../css/calendar.css' title='calendar'>
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"> </script>
    <script language="javascript" type="text/javascript">
        function fnSetDateFormat(oDateFormat) {
            oDateFormat['FullYear']; 	    //Example = 2007
            oDateFormat['Year']; 		    //Example = 07
            oDateFormat['FullMonthName'];   //Example = January
            oDateFormat['MonthName']; 	    //Example = Jan
            oDateFormat['Month']; 		    //Example = 01
            oDateFormat['Date']; 		    //Example = 01
            oDateFormat['FullDay']; 		//Example = Sunday
            oDateFormat['Day']; 			//Example = Sun
            oDateFormat['Hours']; 		    //Example = 01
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
            fieldtest = '../Users/Addressbook.aspx?FromPage=<%=strFromPageToAddressBook%>&ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&UserIds=' + UserIds + '&UserNames=' + UserNames;
            // var temp = open(fieldtest, '', 'width=550,height=400 ,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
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
    <table width="100%" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td valign="top">
                <table align="center" width="97%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td style="width: 80%" valign="bottom">
                                        &nbsp;&nbsp;<asp:label id="lblHeader" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="right" style="width: 19%">
                            <asp:label id="lblMsgMandatory" runat="server" skinid="MandatoryText"></asp:label>
                        </td>
                    </tr>
                    <tr style="height: 10px;">
                        <td>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:validationsummary id="vsumTask" runat="server" cssclass="mandatory" />
                            </span>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:label id="lblMessage" runat="server" skinid="MandatoryText"></asp:label>
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td colspan="3" height="100px" valign="top">
                                        <table style="width: 60%" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 98%; height: 100px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:label id="lblNewTaskMsg" skinid="DashboardText" runat="server"></asp:label>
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
                                                                <table class="userdetails_content" style="width: 100%; height: 80px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <span>*</span>
                                                                                    </td>
                                                                                    <td class="tdnowrap">
                                                                                        <asp:label id="lblTaskTo" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td class="tdnowrap">
                                                                                        <asp:textbox id="txtTaskTo" runat="server" width="208px"></asp:textbox>
                                                                                        <asp:hiddenfield id="hinhSendToErrMsg" runat="server" />
                                                                                        <asp:hiddenfield id="hinhSendToID" runat="server" />
                                                                                        <asp:customvalidator id="vcstSendTo" runat="server" clientvalidationfunction="ClientValidationSendTo"
                                                                                            controltovalidate="txtTaskTo" cssclass="mandatory" validateemptytext="True" display="Dynamic"
                                                                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                                     </td>
                                                                                    <td class="tdnowrap"><asp:button id="cmdSelectSendTo" runat="server" />
                                                                                        
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <span>*</span>
                                                                                    </td>
                                                                                    <td class="tdnowrap">
                                                                                        <asp:label id="lblTaskTitle" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td class="tdnowrap">
                                                                                        <asp:textbox id="txtTaskTitle" runat="server" width="208px" maxlength="30"></asp:textbox>
                                                                                        <asp:hiddenfield id="hinhTitleErrMsg" runat="server" />
                                                                                        <asp:customvalidator id="vcstTaskTitle" runat="server" clientvalidationfunction="ClientValidationTaskTitle"
                                                                                            controltovalidate="txtTaskTitle" cssclass="mandatory" validateemptytext="True"
                                                                                            display="Dynamic" text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td class="tdnowrap">
                                                                                        <asp:label id="lblPriority" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td class="tdnowrap">
                                                                                                    <asp:radiobuttonlist id="rdlPriority" runat="server" repeatdirection="Horizontal"
                                                                                                        skinid="RadioButtonList">
                                                                                                                        <asp:ListItem Value="H" SkinID="ListText"></asp:ListItem>
                                                                                                                        <asp:ListItem Value="M" SkinID="ListText"></asp:ListItem>
                                                                                                                        <asp:ListItem Value="L" SkinID="ListText"></asp:ListItem>
                                                                                                                    </asp:radiobuttonlist>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td class="tdnowrap">
                                                                                        <asp:label id="lblDueDate" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td class="tdnowrap">
                                                                                                    <asp:radiobuttonlist id="rdlDueDate" runat="server" repeatdirection="Horizontal"
                                                                                                        skinid="RadioButtonList" autopostback="True" onselectedindexchanged="rdlDueDate_SelectedIndexChanged">
                                                        <asp:ListItem Value="0"></asp:ListItem>
                                                        <asp:ListItem Value="1"></asp:ListItem>
                                                    </asp:radiobuttonlist>
                                                                                                </td>
                                                                                                <td class="tdnowrap">
                                                                                                    <asp:textbox id="txtDueDate" runat="server"></asp:textbox>
                                                                                                    &nbsp;<img src='../Images/cal.png' height="18px" align='absmiddle' onmouseover="fnInitCalendar(this, '<%=txtDueDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '5')">
                                                                                                </td>
                                                                                                <td class="tdnowrap">
                                                                                                    <asp:label id="lblDateFormat1" runat="server" skinid="FieldText"></asp:label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    &nbsp;
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td class="tdnowrap">
                                                                                        <asp:label id="lblRepeat" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td class="tdnowrap">
                                                                                                    <asp:radiobuttonlist id="rdlRepeat" runat="server" repeatdirection="Horizontal" skinid="RadioButtonList"
                                                                                                        autopostback="True" onselectedindexchanged="rdlRepeat_SelectedIndexChanged">
                                                        <asp:ListItem Value="0"></asp:ListItem>
                                                        <asp:ListItem Value="1"></asp:ListItem>
                                                    </asp:radiobuttonlist>
                                                                                                </td>
                                                                                                <td class="tdnowrap">
                                                                                                    <asp:dropdownlist id="cboEvery" runat="server">
                                                        <asp:ListItem Selected="True" Value="Every"></asp:ListItem>
                                                        <asp:ListItem Value="Every 2"></asp:ListItem>
                                                        <asp:ListItem Value="Every 3"></asp:ListItem>
                                                    </asp:dropdownlist>
                                                                                                </td>
                                                                                                <td class="tdnowrap">
                                                                                                    <asp:dropdownlist id="cboDuration" runat="server">
                                                        <asp:ListItem Selected="True" Value="Day"></asp:ListItem>
                                                        <asp:ListItem Value="Week"></asp:ListItem>
                                                        <asp:ListItem Value="Month"></asp:ListItem>
                                                    </asp:dropdownlist>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td class="tdnowrap">
                                                                                        <asp:label id="lblDuration" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td class="tdnowrap">
                                                                                                    <asp:radiobuttonlist id="rdlDuration" runat="server" repeatdirection="Horizontal"
                                                                                                        skinid="RadioButtonList" autopostback="True" onselectedindexchanged="rdlDuration_SelectedIndexChanged">
                                                        <asp:ListItem Value="0"></asp:ListItem>
                                                        <asp:ListItem Value="1"></asp:ListItem>
                                                    </asp:radiobuttonlist>
                                                                                                </td>
                                                                                                <td class="tdnowrap">
                                                                                                    <asp:textbox id="txtUntilDate" runat="server"></asp:textbox>
                                                                                                    &nbsp;<img src='../Images/cal.png' height="18px" align='absmiddle' onmouseover="fnInitCalendar(this, '<%=txtUntilDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '5')">
                                                                                                </td>
                                                                                                <td class="tdnowrap">
                                                                                                    <asp:label id="lblDateFormat2" runat="server" skinid="FieldText"></asp:label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    &nbsp;
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td class="tdnowrap">
                                                                                        <asp:label id="lblMsgBody" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td class="tdnowrap">
                                                                                        <asp:textbox id="txtMsgBody" runat="server" width="400px" maxlength="64000" textmode="MultiLine"
                                                                                            rows="4"></asp:textbox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="height: 5px;">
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
                                <tr style="height: 10px;" valign="top">
                                    <td>
                                    </td>
                                </tr>
                                <tr style="height: 20px;" valign="top">
                                    <td valign="top" align="left">
                                        <table width="10%" cellpadding="2" cellspacing="0" border="0">
                                            <tr valign="top">
                                                <td valign="top">
                                                    <asp:button id="cmdSave" runat="server" onclick="cmdSave_Click" />
                                                </td>
                                                <td valign="top">
                                                    <asp:label id="lblSpacerCancel" runat="server" text=" "></asp:label>
                                                </td>
                                                <td valign="top">
                                                    <asp:button id="cmdCancel" runat="server" onclick="cmdCancel_Click" causesvalidation="False" />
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
    </table>
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="TrialManagement.Master" AutoEventWireup="true" CodeBehind="CreateUpdateTrial.aspx.cs" Inherits="Acceliant.TrialManagement.CreateTrial" %>

<asp:Content ID="CreateTrialContent" ContentPlaceHolderID="cphTrialManagement" runat="server">
    <link rel='stylesheet' href='../css/calendar.css' title='calendar'>
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"></script>
    <script type="text/javascript">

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
        function ClientValidationUserName(val, args) {
            var errorMessage = document.getElementById('<%=hinhUserNameErrMsg.ClientID%>').value;
            var objUserName = document.getElementById('txtUserName');
            var Index = -1;
            var UserName = args.Value;
            if (UserName.length == 0) {
                Index = 0;
                val.errormessage = errorMessage;
                //objUserName.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationPassword(val, args) {
            var errorMessage = document.getElementById('<%=hinhPasswordErrMsg.ClientID%>').value;
            var objPassword = document.getElementById('txtpassword');
            var Index = -1;
            var Password = args.Value;
            if (Password.length == 0) {
                Index = 0;
                val.errormessage = errorMessage;
                //objPassword.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationTrialName(val, args) {
            var errorMessage = document.getElementById('<%=hinhTrialNameErrMsg.ClientID%>').value.split('|');
            var objTrialName = document.getElementById('txtTrialName');
            var Index = -1;
            var TrialName = args.Value;
            if (TrialName.length == 0) 
                Index = 0;
            else if (!ValidateTrialName(TrialName))
                Index = 1;
                if (Index == -1) {
                    args.IsValid = true;
                    //objFirstName.className = 'textBox';
                }
                else {
                    val.errormessage = errorMessage[Index];
                    //objFirstName.className = 'ValidtionStyle';
                    args.IsValid = false;
                }
                return;
        }

        function ValidateTrialName(pValue) {
            pattern = /[&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\*\,\[\]\\\{\}\/\:\@\~\^\|\s]/gi;
            var temp = pValue;
            var result;
            if (pattern.test(pValue)) {
                return false;
            }
            else {
                return true;
            }
        }
        
        function ClientValidationQueue(val, args) {
            var errorMessage = document.getElementById('<%=hinhQueueServerErrMsg.ClientID%>').value;
            var objQueue = document.getElementById('txtQueueServer');
            var Index = -1;
            var Queue = args.Value;
            if (Queue.length == 0) {
                Index = 0;
                val.errormessage = errorMessage;
                //objQueue.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationtrialtype(val, args) {
            var errorMessage = document.getElementById('<%=Hiddentrialtypemsg.ClientID%>').value;
            var errorMessages = errorMessage.split('|');
            var chkbutton = document.getElementById("<%=chkTrialType.ClientID%>");
            var radio = chkbutton.getElementsByTagName("input");
            var counter = 0;
            var atLeast = 1
            for (var i = 0; i < radio.length; i++) {
                if (radio[i].checked) {
                    counter++;
                }
            }
            if (atLeast > counter) {
                val.errormessage = errorMessages[0];
                args.IsValid = false;
                return;
            }
            var hinhSiteType = document.getElementById('<%=hinhSiteType.ClientID%>').value
            var hinhSiteTypelist=hinhSiteType.split(',');
            if (hinhSiteTypelist.length > 0)
            {
                for (var index = 0; index < hinhSiteTypelist.length; index++) {
                    var Sitetype = hinhSiteTypelist[index];
                    if (Sitetype == 'E') {
                        if (radio[0].defaultValue == "EDC"&&radio[0].checked==false) {
                            val.errormessage = errorMessages[1];
                            args.IsValid = false;
                            return;
                        }
                    }
                    else if (Sitetype == 'P') {
                        if (radio[1].defaultValue == "Paper" && radio[1].checked == false) {
                            val.errormessage = errorMessages[2];
                            args.IsValid = false;
                            return;
                        }
                    }
                }
            }
            return;          
        }
        
        function ClientValidationAccessCode(val, args) {
            var errorMessage = document.getElementById('<%=hinhaccesscode.ClientID%>').value;
            var objacesscode = document.getElementById('txtaccesscode');
            var Index = -1;
            var AccessCode = args.Value;
            if (AccessCode.length == 0) {
                Index = 0;
                val.errormessage = errorMessage;
                //objQueue.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
       

        function LanguageSelection(strStatus) {
            var e = document.getElementById(strStatus);
            var Val = e.options[e.selectedIndex].value
            return false;
        }
        function UniqueSequenceChange(strStatus, strappendsiteid) {
            var e = document.getElementById(strStatus);
            var Val = e.options[e.selectedIndex].value;
            var element = document.getElementById('<%=ddlAppendSiteID.ClientID%>').value;
            if (Val == "Yes") {
                element.value = "Yes";
                element.disabled = true;
            }
            else if (Val == "No") { element.disabled = false; }
            if (Val == "No" && element == "No")
                document.getElementById('<%=trappendtext.ClientID%>').style.display = "";
            else
                document.getElementById('<%=trappendtext.ClientID%>').style.display = "none";

        }

        function AppendSiteIDChange(sitevalue, strunique) {
            var e = document.getElementById(sitevalue);
            var Val = e.options[e.selectedIndex].value;
            var unseq = document.getElementById(strunique);
            var valunseq = unseq.options[unseq.selectedIndex].value;
            if (Val == "No" && valunseq == "No")
                document.getElementById('<%=trappendtext.ClientID%>').style.display = "";
            else
                document.getElementById('<%=trappendtext.ClientID%>').style.display = "none";

        }
        function PaperClick(chkPaper) {
            var CheckBox = document.getElementById(chkPaper);
            var radio = CheckBox.getElementsByTagName("input");
            for (var i = 0; i < radio.length; i++) {
                if (radio[i].checked && radio[i].value == "Paper") {
                    document.getElementById('<%=trpapertype.ClientID%>').style.display = "";
                }
                else {
                    document.getElementById('<%=trpapertype.ClientID%>').style.display = "none";
                }
            }
        }
        function AddOption(text, value) {
            var option = document.createElement('option');
            option.value = value;
            option.innerHTML = text;
            sel.options.add(option);
        }


    </script>
    <%--<table width="100%" border="0" cellpadding="0" cellspacing="0" style="height: 520px">
        <tr>
            <td valign="top">--%>
    <table width="99%" cellpadding="0" cellspacing="10" border="0">
        <tr style="height: 28px;" valign="middle">
            <td colspan="8">
                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                    <tr>
                        <td></td>
                        <td class="pageImage dyn-color" style="width: 1%">
                            <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                        </td>
                        <td valign="middle" align="left" style="width: 50%">
                            <asp:Label ID="lblTitle" runat="server" SkinID="HeaderText"></asp:Label>
                        </td>
                        <td valign="middle" align="right" style="width: 50%">
                            <asp:Label ID="lblMandatory" runat="server" SkinID="MandatoryText"></asp:Label>&nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td colspan="8" style="height: 20px" valign="top">

                <table width="100%" cellpadding="0" border="0">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="mandatoryText" colspan="8">
                                        <span>
                                            <asp:ValidationSummary ID="vsumGroups" runat="server" SkinID="Mandatory" ForeColor="Red" />
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="mandatoryText">
                                        <asp:Label ID="lblStatusMsg" runat="server" Font-Bold="true" SkinID="Mandatory" ForeColor="Red"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>

            </td>
            </span>
        </tr>
        <tr>
            <td colspan="4" style="height: 150px" valign="top">
                <table width="100%" cellpadding="10" border="0">

                    <%-- <tr align="center" class="ContentHeader">
                                    <td class="PageText" style="width: 38%" align="left">
                                        <b>
                                            <asp:Label ID="lbllegend" runat="server" SkinID="DashboardText"></asp:Label></b>
                                    </td>
                                </tr>--%>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td class="box_header" style="width: 10%">
                                <table cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td style="width: 1%;"></td>
                                        <td style="width: 700px">
                                            <asp:Label ID="lblUserDetails" SkinID="DashboardText" runat="server" ></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="height: 1px"></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>

                            <td style="width: 10%" valign="top">
                                <table class="userdetails_content" cellpadding="3" cellspacing="0" border="0">
                                    <tr class="dashboard_content">
                                        <%--<tr>
                                            <td style="height: 10px"></td>
                                        </tr>--%>
                                        <asp:Panel ID="pnlOracle" runat="server" Visible="false">
                                            <tr>
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr style="height: 10px">
                                                            <td style="width: 1%;">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width: 25%" align="left" class="tdnowrap">

                                                                <asp:Label ID="lblUserName" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 55%" align="left" class="tdnowrap">
                                                                <asp:TextBox ID="txtUserName" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhUserNameErrMsg" runat="server" />
                                                                <asp:CustomValidator ID="vcstUserName" runat="server" ClientValidationFunction="ClientValidationUserName"
                                                                    ControlToValidate="txtUserName" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td>
                                                            <%--<td style="width: 20%; height: 56px;"></td>--%>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%"></td>
                                                            <td style="width: 14%"></td>

                                                            <td style="width: 55%" align="left">
                                                                <asp:Label ID="lblExample1" runat="server" SkinID="Mandatory" ForeColor="Red"></asp:Label></td>
                                                            <%--<td style="width: 20%"></td>--%>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr style="height: 10px">
                                                            <td style="width: 1%;">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width: 25%" align="left" class="tdnowrap">
                                                                <asp:Label ID="lblPassword" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>

                                                            <td style="width: 55%" align="left" class="tdnowrap">
                                                                <asp:TextBox ID="txtpassword" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhPasswordErrMsg" runat="server" />
                                                                <asp:CustomValidator ID="vcstPassword" runat="server" ClientValidationFunction="ClientValidationPassword"
                                                                    ControlToValidate="txtpassword" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td>
                                                           <%-- <td style="width: 20%; height: 56px;"></td>--%>
                                                        </tr>
                                                        <tr >
                                                            <td style="width: 1%"></td>
                                                            <td style="width: 14%"></td>
                                                            <td style="width: 55%" align="left">
                                                                <asp:Label ID="lblExample2" runat="server" SkinID="Mandatory" ForeColor="Red"></asp:Label></td>
                                                           <%-- <td style="width: 20%"></td>--%>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </asp:Panel>
                                        <tr>
                                            <td>
                                                <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                                                    <tr>
                                                        <td style="width: 2%;">
                                                             <%--<span class="mandatory"> </span>--%>
                                                        </td>
                                                        <td style="width: 25%;" align="left">
                                                            <asp:Label ID="lblClientName" runat="server" SkinID="FieldText" ></asp:Label>
                                                        </td>

                                                        <td style="width: 55%; height: 20px;" align="left" class="tdnowrap">
                                                            <asp:TextBox ID="txtClientName" runat="server" Width="208px" MaxLength="50" Enabled="false"></asp:TextBox>
                                                            <%--<asp:HiddenField ID="HiddenField1" runat="server" />
                                                            <asp:CustomValidator ID="CustomValidator2" runat="server" ClientValidationFunction="ClientValidationTrialName"
                                                                ControlToValidate="txtTrialName" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>--%>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>

                                        </tr>
                                        <tr>
                                            <td>
                                                <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                                                    <tr>
                                                        <td style="width: 2%;">
                                                            <span class="mandatory">*</span>
                                                        </td>
                                                        <td style="width: 25%;" align="left">
                                                            <asp:Label ID="lblTrialName" runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%;" align="left" class="tdnowrap">
                                                            <asp:TextBox ID="txtTrialName" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                            <asp:HiddenField ID="hinhTrialNameErrMsg" runat="server" />
                                                            <asp:CustomValidator ID="vcstTrialName" runat="server" ClientValidationFunction="ClientValidationTrialName"
                                                                ControlToValidate="txtTrialName" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%;">
                                                           <%-- <span class="mandatory">*</span>--%>
                                                        </td>
                                                        <td style="width: 25%;" align="left" class="tdnowrap">
                                                            <asp:Label ID="lblPaceServer" runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%;" align="left" class="tdnowrap">
                                                            <asp:TextBox ID="txtPaceServer" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                            <asp:HiddenField ID="hinhPaceServerErrMsg" runat="server" />
                                                            <%-- <asp:CustomValidator ID="vcstPaceServer" runat="server" ClientValidationFunction="ClientValidationPace"
                                                                ControlToValidate="txtPaceServer" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidat--%>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 1%"></td>
                                                        <td style="width: 21%"></td>

                                                        <td style="width: 55%" align="left">
                                                            <asp:Label ID="lblExample3" runat="server" SkinID="Mandatory" ForeColor="Red"></asp:Label></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%">
                                                            <span class="mandatory">*</span>
                                                        </td>
                                                        <td style="width: 25%" align="left" class="PageText">
                                                            <asp:Label ID="lblQueueServer" runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%" align="left">
                                                            <asp:TextBox ID="txtQueueServer" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                            <asp:HiddenField ID="hinhQueueServerErrMsg" runat="server" />
                                                            <asp:CustomValidator ID="vcstQueue" runat="server" ClientValidationFunction="ClientValidationQueue"
                                                                ControlToValidate="txtQueueServer" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 1%"></td>
                                                        <td style="width: 21%"></td>

                                                        <td style="width: 55%" align="left">
                                                            <asp:Label ID="lblExample4" runat="server" SkinID="Mandatory" ForeColor="Red"></asp:Label></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%">
                                                            <span class="mandatory">*</span>
                                                        </td>
                                                        <td style="width: 25%" align="left" class="PageText">
                                                            <asp:Label ID="lblaccesscode"  runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%" align="left">
                                                            <asp:TextBox ID="txtaccesscode" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                            <asp:HiddenField ID="hinhaccesscode" runat="server" />
                                                            <asp:CustomValidator ID="vcstaccesscode" runat="server" ClientValidationFunction="ClientValidationAccessCode"
                                                                ControlToValidate="txtaccesscode" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>

                                                        </td>

                                                    </tr>

                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%">
                                                            <span class="mandatory">*</span>
                                                        </td>
                                                        <td style="width: 25%" align="left" class="PageText">
                                                            <asp:Label ID="lbltriallanguage"  runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%" align="left">
                                                            <asp:DropDownList runat="server" ID="ddltriallanguage">
                                                                <asp:ListItem Selected="True" Value="English"></asp:ListItem>
                                                                <asp:ListItem Value="Chinese"></asp:ListItem>
                                                                <asp:ListItem Value="Japnese"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>

                                                    </tr>

                                                </table>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%"></td>
                                                        <td style="width: 25%" align="left" class="PageText">
                                                            <asp:Label ID="lblUserSubID"  runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%" align="left">
                                                            <asp:DropDownList ID="ddlUserSubID" runat="server">
                                                                <asp:ListItem Selected="True" Value="No"></asp:ListItem>
                                                                <asp:ListItem Value="Yes"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>

                                                    </tr>

                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%"></td>
                                                        <td style="width: 25%" align="left" class="PageText">
                                                            <asp:Label ID="lblGEnUniqSeq"  runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%" align="left">


                                                            <asp:DropDownList ID="ddlGEnUniqSeq" runat="server">

                                                                <asp:ListItem Selected="True" Value="Yes"></asp:ListItem>
                                                                <asp:ListItem Value="No"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>

                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%"></td>
                                                        <td style="width: 25%" align="left" class="PageText">
                                                            <asp:Label ID="lblAppendSiteID"  runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%" align="left">


                                                            <asp:DropDownList ID="ddlAppendSiteID" runat="server">
                                                                <asp:ListItem Selected="True" Value="Yes"></asp:ListItem>
                                                                <asp:ListItem Value="No"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>

                                                    </tr>

                                                </table>
                                            </td>
                                        </tr>

                                        <tr id="trappendtext" runat="server" style="display: none;">
                                            <td>
                                                <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%"></td>
                                                        <td style="width: 25%" align="left" class="PageText">
                                                            <asp:Label ID="lblAppendText"  runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%" align="left">
                                                            <asp:TextBox ID="txtAppendText" runat="server" Width="208px" MaxLength="50"></asp:TextBox>

                                                        </td>

                                                    </tr>

                                                </table>
                                            </td>
                                        </tr>
                                        <%--</div>--%>
                                        <tr>
                                            <td>
                                                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%"></td>
                                                        <td style="width: 25%" align="left" class="PageText">
                                                            <asp:Label ID="lblSubIDLen"  runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%" align="left">
                                                            <asp:TextBox ID="txtSubIDLen" runat="server" Text="5" Width="208px" MaxLength="2"></asp:TextBox>
                                                            <asp:RangeValidator ID="RngSubIDLen" runat="server" Type="Integer" MinimumValue="1" MaximumValue="15" ControlToValidate="txtSubIDLen" ErrorMessage="Should be between 1 to 15"></asp:RangeValidator>

                                                        </td>

                                                    </tr>

                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%"></td>
                                                        <td style="width: 25%" align="left" class="PageText">
                                                            <asp:Label ID="lblAppendTextDelimiter"  runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%" align="left">
                                                            <asp:DropDownList ID="ddlAppendTextDelimiter" runat="server">
                                                                <asp:ListItem Selected="True" Value="-"></asp:ListItem>
                                                                <asp:ListItem Value="_"></asp:ListItem>                                                                
                                                            </asp:DropDownList>
                                                        </td>

                                                    </tr>

                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%"></td>
                                                        <td style="width: 25%" align="left" class="PageText">
                                                            <asp:Label ID="lblDateFormat"  runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%" align="left">
                                                            <asp:DropDownList ID="ddlDateFormat" runat="server">
                                                                <asp:ListItem Selected="True" Value="DD-MON-YYYY"></asp:ListItem>
                                                                <asp:ListItem Value="DD/MM/YYYY"></asp:ListItem>
                                                                <asp:ListItem Value="YYYY/MM/DD"></asp:ListItem>
                                                                <asp:ListItem Value="MM/DD/YYYY"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>

                                                    </tr>

                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%"></td>
                                                        <td style="width: 25%" align="left" class="PageText">
                                                            <asp:Label ID="lblshowmreassre"  runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%" align="left">
                                                            <asp:DropDownList ID="ddlmreassre" runat="server">
                                                                <asp:ListItem Selected="True" Value="No"></asp:ListItem>
                                                                <asp:ListItem Value="Yes"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>

                                                    </tr>

                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                    <tr>
                                                        <td style="width: 2%"></td>
                                                        <td style="width: 25%" align="left" class="PageText">
                                                            <asp:Label ID="lblcase"  runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>

                                                        <td style="width: 55%" align="left">
                                                            <asp:DropDownList ID="ddlCaseConversion" runat="server">
                                                                <asp:ListItem Selected="True" Value="Normal"></asp:ListItem>
                                                                <asp:ListItem Value="UPPER"></asp:ListItem>
                                                                <asp:ListItem Value="LOWER"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>

                                                    </tr>

                                                </table>
                                            </td>
                                        </tr>
                                        <asp:Panel ID="pnlcoding" runat="server" Visible="true">
                                            <tr>
                                                <td>
                                                    <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 2%">
                                                               <%-- <span class="mandatory">*</span>--%>
                                                            </td>
                                                            <td style="width: 25%" align="left" class="PageText">
                                                                <asp:Label ID="lblcoding" Text="Create Coding Database" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>

                                                            <td style="width: 55%" align="left">
                                                                <asp:CheckBox ID="chkCodDB" runat="server" />
                                                            </td>

                                                        </tr>

                                                    </table>
                                                </td>
                                            </tr>
                                        </asp:Panel>
                                    </tr>
                                    <tr>
                                        <td style="height:1px;width:100%;background:#dddddd;" ></td>
                                    </tr>
                                </table>
                    </table>
            </td>

            <td rowspan="2" colspan="2" style="width: 50%" height="300px"
                valign="top">

                <table width="100%" cellpadding="0" border="0">
                    <tr>
                        <td style="width: 100%" valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td class="box_header">
                                        <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td style="width: 85%">
                                                    <asp:Label ID="lblTrialProperties" SkinID="DashboardText" runat="server" ></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 1px"></td>
                                            </tr>
                                        </table>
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
                                                            <td style="width: 1%; height: 30px;">
                                                               <%-- <span class="mandatory">*</span>--%>
                                                            </td>
                                                            <td style="width: 25%; height: 25px;" align="left">
                                                                <asp:Label ID="lblDrugName" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 55%; height: 20px;" align="left">
                                                                <asp:TextBox ID="txtdrugname" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhdrugname" runat="server" />
                                                               
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%; height: 30px;">
                                                               <%-- <span class="mandatory">*</span>--%>
                                                            </td>
                                                            <td style="width: 25%; height: 25px;" align="left">
                                                                <asp:Label ID="lblSponsor" runat="server" SkinID="FieldText" ></asp:Label>
                                                            </td>
                                                            <td style="width: 55%; height: 20px;" align="left">
                                                                <asp:TextBox ID="txtsponsor" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhsponsor" runat="server" />
                                                            
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%; height: 30px;">
                                                               <%-- <span class="mandatory">*</span>--%>
                                                            </td>
                                                            <td style="width: 25%; height: 25px;" align="left">
                                                                <asp:Label ID="lblstartDate" runat="server" SkinID="FieldText" ></asp:Label>
                                                            </td>
                                                            <td style="width: 55%; height: 20px;" align="left">
                                                                <asp:TextBox ID="txtStartDate" runat="server" Width="208px" MaxLength="50"></asp:TextBox>&nbsp;
                                                                            <img src='../Images/cal.png'
                                                                                height="18px" onmouseover="fnInitCalendar(this, '<%=txtStartDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '6')">
                                                                <asp:HiddenField ID="hinhstartdate" runat="server" />
                                                               
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%; height: 30px;">
                                                               <%-- <span class="mandatory">*</span>--%>
                                                            </td>
                                                            <td style="width: 25%; height: 25px;" align="left">
                                                                <asp:Label ID="lblCompletionDate" runat="server" SkinID="FieldText" ></asp:Label>
                                                            </td>
                                                            <td style="width: 55%; height: 20px;" align="left">
                                                                <asp:TextBox ID="txtCompletionDate" runat="server" Width="208px" MaxLength="50"></asp:TextBox>&nbsp;
                                                                            <img src='../Images/cal.png'
                                                                                height="18px" onmouseover="fnInitCalendar(this, '<%=txtCompletionDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '6')">
                                                                <asp:HiddenField ID="hinhCompletionDate" runat="server" />
                                                               
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%; height: 30px;">
                                                              <%--  <span class="mandatory">*</span>--%>
                                                            </td>
                                                            <td style="width: 25%; height: 25px;" align="left">
                                                                <asp:Label ID="lblpatients" runat="server" SkinID="FieldText" ></asp:Label>
                                                            </td>
                                                            <td style="width: 55%; height: 20px;" align="left">
                                                                <asp:TextBox ID="txtpatients" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhpatients" runat="server" />
                                                             
                                                                <asp:RangeValidator ID="rangepatients" runat="server" Type="Integer" MinimumValue="0" MaximumValue="1500" ControlToValidate="txtpatients" ErrorMessage="Should be Integer"></asp:RangeValidator>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%; height: 30px;">
                                                                <%--<span class="mandatory">*</span>--%>
                                                            </td>
                                                            <td style="width: 25%; height: 25px;" align="left">
                                                                <asp:Label ID="lblSites" runat="server" SkinID="FieldText" ></asp:Label>
                                                            </td>
                                                            <td style="width: 55%; height: 20px;" align="left">
                                                                <asp:TextBox ID="txtsites" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhsites" runat="server" />
                                 
                                                                <asp:RangeValidator ID="rangesites" runat="server" Type="Integer" MinimumValue="0" MaximumValue="1500" ControlToValidate="txtsites" ErrorMessage="Should be Integer"></asp:RangeValidator>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%; height: 30px;">
                                                               <%-- <span class="mandatory">*</span>--%>
                                                            </td>
                                                            <td style="width: 25%; height: 25px;" align="left">
                                                                <asp:Label ID="lblProtocol" runat="server" SkinID="FieldText" ></asp:Label>
                                                            </td>
                                                            <td style="width: 55%; height: 20px;" align="left">
                                                                <asp:TextBox ID="txtProtocol" runat="server" Width="208px" MaxLength="20"></asp:TextBox>
                                                                <%--  <asp:RangeValidator ID="rangeprotocol" runat="server" Type="Integer"  MinimumValue="0"  MaximumValue="1500"   ControlToValidate="txtProtocol" ErrorMessage="Should be Integer"></asp:RangeValidator>--%>
                                                                <asp:HiddenField ID="hinhprotocol" runat="server" />
                                                              
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%; height: 30px;">
                                                               <%-- <span class="mandatory">*</span>--%>
                                                            </td>
                                                            <td style="width: 25%; height: 25px;" align="left">
                                                                <asp:Label ID="lblProtocolDate" runat="server" SkinID="FieldText" ></asp:Label>
                                                            </td>
                                                            <td style="width: 55%; height: 20px;" align="left">
                                                                <asp:TextBox ID="txtProtocolDate" runat="server" Width="208px" MaxLength="50"></asp:TextBox>&nbsp;
                                                                            <img src='../Images/cal.png'
                                                                                height="18px" onmouseover="fnInitCalendar(this, '<%=txtProtocolDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '6')">
                                                                <asp:HiddenField ID="hinhProtocolDate" runat="server" />
                                                              
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%; height: 30px;">
                                                                <%--<span class="mandatory">*</span>--%>
                                                            </td>
                                                            <td style="width: 25%; height: 25px;" align="left">
                                                                <asp:Label ID="lblProtocolVer" runat="server" SkinID="FieldText" ></asp:Label>
                                                            </td>
                                                            <td style="width: 55%; height: 20px;" align="left">
                                                                <asp:TextBox ID="txtProtocolVer" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhprotocolver" runat="server" />                           
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%; height: 30px;">
                                                               <%-- <span class="mandatory">*</span>--%>
                                                            </td>
                                                            <td style="width: 25%; height: 25px;" align="left">
                                                                <asp:Label ID="lblPhaseNumber" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 55%; height: 20px;" align="left">
                                                                <asp:TextBox ID="txtPhaseNumber" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhphase" runat="server" />
                                                               
                                                                <asp:RangeValidator ID="rangePhase" runat="server" Type="Integer" MinimumValue="0" MaximumValue="4" ControlToValidate="txtPhaseNumber" ErrorMessage="Enter between 1 to 4"></asp:RangeValidator>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 1%; height: 30px;">
                                                                 <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width: 25%; height: 25px;" align="left">
                                                                <asp:Label ID="lblTrialType" runat="server" SkinID="FieldText" ></asp:Label>
                                                            </td>
                                                            <td style="height: 20px;" align="left">
                                                                <asp:CheckBoxList ID="chkTrialType" runat="server" RepeatDirection="Horizontal">
                                                                    <asp:ListItem Text="EDC" ></asp:ListItem>
                                                                    <asp:ListItem Text="Paper"></asp:ListItem>                                                                    
                                                                </asp:CheckBoxList>
                                                                <asp:CustomValidator ID="custtrialtype" runat="server" ClientValidationFunction="ClientValidationtrialtype"
                                                                 CssClass="mandatory"   Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                 <asp:HiddenField ID="Hiddentrialtypemsg" runat="server" />   
                                                                <asp:HiddenField ID="hinhSiteType" runat="server" />                              
                                                            </td>
                                                        </tr>
                                                        <tr id="trpapertype" runat="server" style="display: none">
                                                            <td style="width: 1%; height: 30px;">
                                                                <%-- <span class="mandatory">*</span>--%>
                                                            </td>
                                                            <td style="width: 25%" align="left" class="PageText">
                                                                <asp:Label ID="lblpapertype"  runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 55%" align="left">
                                                                <asp:DropDownList ID="ddlpapertype" runat="server">
                                                                    <asp:ListItem Value="Single"></asp:ListItem>
                                                                    <asp:ListItem Value="DualInteractive"></asp:ListItem>
                                                                    <asp:ListItem Value="DualBlinded"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <asp:Panel ID="pnltrialstatus" runat="server" Visible="false">
                                                            <tr>
                                                                <td style="width: 1%">
                                                                    <%-- <span class="mandatory">*</span>--%>
                                                                </td>
                                                                <td style="width: 25%" align="left" class="PageText">
                                                                    <asp:Label ID="lbltrialstatus"  runat="server" SkinID="FieldText"></asp:Label>
                                                                </td>

                                                                <td style="width: 55%" align="left">
                                                                    <asp:DropDownList runat="server" ID="ddltrialstatus">
                                                                    </asp:DropDownList>
                                                                </td>

                                                            </tr>
                                                        </asp:Panel>
                                                    </table>
                                                </td>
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

        <tr align="left">
            <td colspan="4">
                <table width="81%" cellpadding="10" cellspacing="2" border="0">
                    <tr>
                        <td align="left">&nbsp;&nbsp;<asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
                            <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="false" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

</asp:Content>

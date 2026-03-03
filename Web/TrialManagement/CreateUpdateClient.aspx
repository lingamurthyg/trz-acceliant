<%@ Page Title="" Language="C#" MasterPageFile="TrialManagement.Master" AutoEventWireup="true" CodeBehind="CreateUpdateClient.aspx.cs" Inherits="TrialManagement.ClientMaster" %>

<asp:Content ID="ClientMasterContent" ContentPlaceHolderID="cphTrialManagement" runat="server">
    <style type="text/css">
        .test {
            display: block;
        }
    </style>
    <script type="text/javascript">
        function ClientValidationClientName(val, args) {
            var errorMessage = document.getElementById('<%=hinhclientnameErrmsg.ClientID%>').value;
            var objInstance = document.getElementById('txtClientName');
            var Index = -1;
            var Instance = args.Value;
            if (Instance.length == 0) {
                Index = 0;
                val.errormessage = errorMessage;
                //objInstance.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            if (Instance.length > 0 && Instance.length < 5) {
                Index = 0;
                val.errormessage = "Client name should be of minimum 5 characters";
                //objInstance.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }
        function ClientValidationCode(val, args) {
            var errorMessage = document.getElementById('<%=hinhclientCode.ClientID%>').value;
            var objInstance = document.getElementById('txtClientCode');
            var Index = -1;
            var Instance = args.Value;
            if (Instance.length == 0) {
                Index = 0;
                val.errormessage = errorMessage;
                //objInstance.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            if (Instance.length > 0 && Instance.length < 5) {
                Index = 0;
                val.errormessage = "Client Code should be of minimum 5 characters";
                //objInstance.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            return;
        }

        function ClientValidationUsername(val, args) {
            var errorMessage = document.getElementById('<%=hinusername.ClientID%>').value;
            var objInstance = document.getElementById('txtusername');
            var Index = -1;
            var Instance = args.Value;
            if (Instance.length == 0) {
                Index = 0;
                val.errormessage = errorMessage;
                //objInstance.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            if (Instance.length > 0 && Instance.length < 5) {
                Index = 0;
                val.errormessage = "Admin User ID cannot contain less than 5 characters or more than 50 characters";
                //objInstance.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }

            return;
        }
        function ClientValidationPassword(val, args) {
            var errorMessage = document.getElementById('<%=hinpassword.ClientID%>').value.split('|');
            var objPassword = document.getElementById('<%=txtpassword.ClientID%>');
            var Password = args.Value;
            if ('<%=strMode%>' != '' && Password.length == 0) {
                args.IsValid = true;
                return;
            }
            var Index = -1;
            if (Password.length == 0)
                Index = 0;
            else if (!isNumberInBag(Password, '0123456789'))
                Index = 2;
            else if (Password.length > 50 || Password.length < 8)
                Index = 3;
            if (Index == -1) {
                args.IsValid = true;
                objPassword.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                //objPassword.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationConfirmPassword(val, args) {
            var errorMessage = document.getElementById('<%=hinconpassword.ClientID%>').value.split('|');
            var objPassword = document.getElementById('<%=txtpassword.ClientID%>');
            var objConfirmPassword = document.getElementById('<%=txtconfpassword.ClientID%>');
            var Password = args.Value;
            if (('<%=strMode%>' != '' && objPassword.value.length == 0 && objConfirmPassword.value.length == 0)) {
                args.IsValid = true;
                return;
            }
            var Index = -1;
            if (objPassword.value != objConfirmPassword.value)
                Index = 0;
            if (Index == -1) {
                args.IsValid = true;
                objConfirmPassword.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                //objConfirmPassword.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationPhoto(val, args) {
            var errorMessage = document.getElementById('<%=hinhPhotoErrMsg.ClientID%>').value.split('|');
            var objFuPicture = document.getElementById('<%=fuPicture.ClientID%>');
            var picture = objFuPicture.value.toLowerCase();
            var Index = -1;
            if (picture.length != 0) {
                var sFileExt = picture.substring(picture.lastIndexOf('.') + 1).toLowerCase();
                if ((sFileExt != 'gif') && (sFileExt != 'jpg') && (sFileExt != 'jpeg') && (sFileExt != 'jpe') && (sFileExt != 'bmp')) {
                    Index = 0;
                }
                else if (picture.length > 256) {
                    Index = 1;
                }
            }
            if (Index == -1) {
                args.IsValid = true;
                objFuPicture.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                //objFuPicture.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationEMail(val, args) {
            var errorMessage = document.getElementById('<%=hinhEMailErrMsg.ClientID%>').value.split('|');
            var objEMail = document.getElementById('<%=txtEMail.ClientID%>');
            var Index = -1;
            var Email = objEMail.value.toLowerCase();
            if (Email.length == 0)
                Index = 5;
            else if (IsEmailValid(Email) == false)
                Index = 0;
            else if (!HasSpecialCharactersAndNumbers(Email.charAt(0)))
                Index = 4;
            if (Index == -1) {
                args.IsValid = true;
                objEMail.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objEMail.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationMobilePhone(val, args) {
            var errorMessage = document.getElementById('<%=hinhMobilePhoneErrMsg.ClientID%>').value.split('|');
             var objMobilePhone = document.getElementById('<%=txtMobilePhone.ClientID%>');
             var Index = -1;
             var MobilePhone = args.Value;
             if (MobilePhone.length == 0)
                 Index = 1;
             else if (IsValidPhone(MobilePhone) == false)
                 Index = 0;
             if (Index == -1) {
                 args.IsValid = true;
                 objMobilePhone.className = 'textBox';
             }
             else {
                 val.errormessage = errorMessage[Index];
                 objMobilePhone.className = 'ValidtionStyle';
                 args.IsValid = false;
             }
             return;
         }
    </script>

    <table width="99%" cellpadding="0" cellspacing="10" border="0">
        <tr style="height: 28px;" valign="middle">
            <td colspan="8" style="width: 1163px">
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
            <td colspan="8" style="height: 20px; width: 1163px;" valign="top">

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
        </tr>
        <tr>
            <td colspan="2" style="height: 150px;" valign="top">

                <table cellpadding="0" cellspacing="0" style="width: 33%">
                    <tr>
                        <td class="box_header" style="width: 10%">
                            <table cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 1%;"></td>
                                    <td style="width: 526px">
                                        <asp:Label ID="lblClientdetails" SkinID="DashboardText" runat="server" Text="Client Details"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 1px"></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <table class="userdetails_content" cellpadding="0" cellspacing="0" border="0" style="width: 33%">
                    <tr class="dashboard_content">
                        <td style="width: 1%; height: 20px;">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 38%; height: 40px;" align="left" class="PageText">
                            <asp:Label ID="lblClientName" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <%--<td style="width: 1%" align="left">:
                                </td>--%>
                        <td style="width: 30%; height: 40px;" align="left">
                            <asp:TextBox ID="txtClientName" runat="server" Width="220px" MaxLength="100"></asp:TextBox>
                            <asp:HiddenField ID="hinhclientnameErrmsg" runat="server" />
                            <%--<asp:HiddenField ID="hinClientNameErrMsg" runat="server" />--%>
                        </td>
                        <td>
                            <asp:CustomValidator ID="vcstUserName" runat="server" ClientValidationFunction="ClientValidationClientName"
                                ControlToValidate="txtClientName" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>

                    </tr>
                    <tr>
                        <td style="width: 1%; height: 20px;">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 38%; height: 40px;" align="left" class="PageText">
                            <asp:Label ID="lblClientcode" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <%--<td style="width: 1%" align="left">:
                                </td--%>
                        <td style="width: 30%; height: 40px;" align="left">
                            <asp:TextBox ID="txtClientCode" runat="server" Width="220px" MaxLength="50"></asp:TextBox>
                            <asp:HiddenField ID="hinhclientCode" runat="server" />
                        </td>
                        <td>
                            <asp:CustomValidator ID="vcstxtclientcode" runat="server" ClientValidationFunction="ClientValidationCode"
                                ControlToValidate="txtClientCode" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>
                    </tr>

                    <tr>
                        <td style="width: 1%; height: 20px;">
                            <%--<span class="mandatory">*</span>--%>
                        </td>
                        <td style="width: 38%; height: 40px;" align="left" class="PageText">
                            <asp:Label ID="lblContact" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <%--<td style="width: 1%" align="left">:
                                </td>--%>
                        <td style="width: 30%; height: 40px;" align="left">
                            <asp:TextBox ID="txtContactPerson" runat="server" Width="220px" MaxLength="20"></asp:TextBox>
                            <%--<asp:HiddenField ID="hinClientInfoErrMsg" runat="server" />--%>
                        </td>
                        <%-- <td>
                            <asp:CustomValidator ID="vcsContactPerson" runat="server" ClientValidationFunction="ClientValidationCustomerInfo"
                                ControlToValidate="txtContactPerson" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>--%>
                    </tr>
                    <tr>
                        <td style="width: 1%; height: 20px;">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 38%; height: 40px;" align="left" class="PageText">
                            <asp:Label ID="lblusername" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <%--<td style="width: 1%" align="left">:
                                </td>--%>
                        <td style="width: 30%; height: 40px;" align="left">
                            <asp:TextBox ID="txtusername" runat="server" Width="220px" MaxLength="50"></asp:TextBox>
                            <asp:HiddenField ID="hinusername" runat="server" />
                        </td>
                        <td>
                            <asp:CustomValidator ID="vcsusername" runat="server" ClientValidationFunction="ClientValidationUsername"
                                ControlToValidate="txtusername" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 1%; height: 20px;">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 38%; height: 40px;" align="left" class="PageText">
                            <asp:Label ID="lblPassword" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <%--<td style="width: 1%" align="left">:
                                </td>--%>
                        <td style="width: 30%; height: 40px;" align="left">
                            <asp:TextBox ID="txtpassword" runat="server" Width="220px" MaxLength="50" TextMode="Password"></asp:TextBox>
                            <asp:HiddenField ID="hinpassword" runat="server" />
                        </td>
                        <td>
                            <asp:CustomValidator ID="vcspatxtPassword" runat="server" ClientValidationFunction="ClientValidationPassword"
                                ControlToValidate="txtPassword" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 1%; height: 20px;">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 38%; height: 40px;" align="left" class="PageText">
                            <asp:Label ID="lblconpassword" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 30%; height: 40px;" align="left">
                            <asp:TextBox ID="txtconfpassword" runat="server" Width="220px" MaxLength="50" TextMode="Password"></asp:TextBox>
                            <asp:HiddenField ID="hinconpassword" runat="server" />
                        </td>
                        <td>
                            <asp:CustomValidator ID="vcsconfpassword" runat="server" ClientValidationFunction="ClientValidationConfirmPassword"
                                ControlToValidate="txtconfpassword" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 1%; height: 20px;">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 38%; height: 40px;" align="left" class="PageText">
                            <asp:Label ID="lblEMail" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 30%; height: 40px;" align="left">
                            <asp:TextBox ID="txtEMail" runat="server" Width="208px" MaxLength="255"></asp:TextBox>
                            <asp:HiddenField ID="hinhEMailErrMsg" runat="server" />
                        </td>
                        <td>
                            <asp:CustomValidator ID="vcstEMail" runat="server" ClientValidationFunction="ClientValidationEMail" ControlToValidate="txtEMail"
                                CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />">
                            </asp:CustomValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 1%; height: 20px;">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 38%; height: 40px;" align="left" class="PageText">
                            <asp:Label ID="lblMobileNo" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 30%; height: 40px;" align="left">
                            <asp:TextBox ID="txtMobilePhone" runat="server" Width="208px" MaxLength="20"></asp:TextBox>
                            <br />
                            <asp:HiddenField ID="hinhMobilePhoneErrMsg" runat="server" />
                        </td>
                        <td>
                            <asp:CustomValidator ID="vcstMobilePhone" runat="server" ClientValidationFunction="ClientValidationMobilePhone"
                                ControlToValidate="txtMobilePhone" CssClass="mandatory" ValidateEmptyText="True"
                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 1%">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 38%; height: 40px;" align="left" class="PageText">
                            <asp:Label ID="lblStatus" runat="server" SkinID="FieldText"></asp:Label>
                        </td>

                        <td style="width: 30%; height: 40px;" align="left">
                            <asp:DropDownList runat="server" ID="ddlStatus">
                                <asp:ListItem Selected="True" Value="Active"></asp:ListItem>
                                <asp:ListItem Value="InActive"></asp:ListItem>
                            </asp:DropDownList>
                        </td>


                    </tr>
                    <tr>
                        <td></td>
                        <td style="width: 38%; height: 40px;" class="PageText">
                            <asp:Label ID="lbllogo" runat="server" SkinID="FieldText" class="PageText"></asp:Label>
                        </td>
                        <td style="width: 30%; height: 40px;">
                            <asp:FileUpload ID="fuPicture" runat="server" Width="212px" />
                            <asp:HiddenField ID="hinhPhotoErrMsg" runat="server" />
                        </td>
                        <td colspan="" align="left">
                            <asp:CustomValidator ID="vcstPhoto" runat="server" ClientValidationFunction="ClientValidationPhoto"
                                ControlToValidate="fuPicture" CssClass="mandatory" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>
                        <td>
                            <asp:Panel ID="pnlClientLogo" runat="server">
                                <table style="width: 100%; height: 100px" cellspacing="0"
                                    cellpadding="0" border="0">
                                    <tr>
                                        <td valign="middle">
                                            <asp:Image Visible="false" ID="imgPicture" runat="server" BorderWidth="1px" Height="77px" Width="111px" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;</td>
                    </tr>
                </table>

            </td>
        </tr>

        <tr>
            <td></td>
        </tr>
        <tr>
            <%--<td colspan="0" ">--%>
            <%--<table  cellpadding="0" cellspacing="0" border="0">
                    <tr>--%>
            <td align="left">&nbsp<asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" CausesValidation="true" />
                <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="false" />
            </td>
            <%--</tr>
                </table>--%>
            <%--</td>--%>
        </tr>
    </table>


</asp:Content>

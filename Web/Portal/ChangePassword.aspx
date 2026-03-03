<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs"
    Inherits="Acceliant.Portal.ChangePassword" ViewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/ctlLoginTopMenu.ascx" TagName="LoginTopMenu" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/ctlLoginFooter.ascx" TagName="LoginFooter" TagPrefix="uc2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="../Scripts/jquery.min.js" type="text/javascript"></script>
    <script src='../Scripts/Common.js' language="javascript" type="text/javascript"></script>
</head>
<script language="javascript" type="text/javascript">
    var errorMsgSplChr = '<%=strSpecialCharactersNotAllowed%>';
    function onload() {
        var strmessage = '<%=strPasswordExpiredPlsChange%>';
        if (strmessage.length > 0)
            alert('<%=strPasswordExpiredPlsChange%>');

    }
    $(document).ready(function () {
        $("input[type='submit']").on("click", function () {
            if (Page_IsValid) {
                EncryptedPassword();
            }
        });
    });
    function ClientValidationOldPassword(val, args) {
        var objOldPassword = document.getElementById('<%=txtOldPassword.ClientID%>');
        var objPasswordOld = args.Value;
        if (objPasswordOld.length != 0) {
            Index = 0;
            args.IsValid = true;
            objOldPassword.className = 'textBox';

        }
        else {
            val.errormessage = '<%=strAlertEnterValidOldPwd%>';
            objOldPassword.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
    }

    function ClientValidationNewPassword(val, args) {
        var objNewPassword = document.getElementById('<%=txtNewPassword.ClientID%>');
        var objOldPassword = document.getElementById('<%=txtOldPassword.ClientID%>');
        var errorMessage = document.getElementById("hinhErrorMsg").value.split('|');
        var objPasswordNew = args.Value;
        if (objPasswordNew.length != 0) {
            Index = 0;
            args.IsValid = true;
            objNewPassword.className = 'textBox';

        }
        else {
            val.errormessage = errorMessage[0];
            objNewPassword.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        if (!isNumberInBag(objPasswordNew, "0123456789")) {
            val.errormessage = errorMessage[2];
            objNewPassword.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        else if (objPasswordNew.length > 50 || objPasswordNew.length < 8) {
            val.errormessage = errorMessage[3];
            objNewPassword.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        else if (objPasswordNew == objOldPassword.value) {

            val.errormessage = errorMessage[4];
            objNewPassword.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }

    }

    function ClientValidationConfirmPassword(val, args) {
        var objNewPassword = document.getElementById('<%=txtNewPassword.ClientID%>');
        var objConfirmPassword = document.getElementById('<%=txtConfirmPassword.ClientID%>');
        var objPasswordConfirm = args.Value;
        if (objPasswordConfirm.length != 0) {
            Index = 0;
            args.IsValid = true;
            objConfirmPassword.className = 'textBox';
        }
        else {
            val.errormessage = '<%=strAlertEnterValidConfirmPwd%>';
            objConfirmPassword.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        if ((objNewPassword.value != objConfirmPassword.value) && (objNewPassword != "")) {
            val.errormessage = '<%=strAlertNewPwdConfirmNotMatch%>';
            objConfirmPassword.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
    }

    function ClientValidationSecretAnswer1(val, args) {
        var objSecretAnswer1 = document.getElementById('<%=txtSecretAnswer1.ClientID%>');
        var objSecretAnswer = args.Value;
        if (objSecretAnswer.length != 0) {
            Index = 0;
            args.IsValid = true;
            objSecretAnswer1.className = 'textBox';

        }
        else {
            val.errormessage = '<%=strAlertSecretAnswerForForgotPwd%>';
            objSecretAnswer1.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        if (!FieldValidationForSpecialCharacters(objSecretAnswer)) {
            val.errormessage = '<%=strSpecialCharactersNotAllowed%>';
            objSecretAnswer1.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
    }

    function ClientValidationSecretAnswer2(val, args) {
        var objSecretAnswer2 = document.getElementById('<%=txtSecretAnswer2.ClientID%>');
        var objSecretAnswer = args.Value;
        if (objSecretAnswer.length != 0) {
            Index = 0;
            args.IsValid = true;
            objSecretAnswer2.className = 'textBox';
        }
        else {
            val.errormessage = '<%=strAlertSecretAnswerForForgotPwd%>';
            objSecretAnswer2.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        if (!FieldValidationForSpecialCharacters(objSecretAnswer)) {
            val.errormessage = '<%=strSpecialCharactersNotAllowed%>';
            objSecretAnswer2.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
    }

    function EncryptedPassword() {
        var objOldPassword = document.getElementById('<%=txtOldPassword.ClientID%>');
        var objNewPassword = document.getElementById('<%=txtNewPassword.ClientID%>');
        var objConfirmPassword = document.getElementById('<%=txtConfirmPassword.ClientID%>');


        var encryptedOldPswd = encryptValue(objOldPassword.value);
        document.getElementById('<%=txtOldPassword.ClientID%>').value = encryptedOldPswd;

        var encryptedNewPswd = encryptValue(objNewPassword.value);
        document.getElementById('<%=txtNewPassword.ClientID%>').value = encryptedNewPswd;

        var encryptedPswd = encryptValue(objConfirmPassword.value);
        document.getElementById('<%=txtConfirmPassword.ClientID%>').value = encryptedPswd;

    }
</script>
<body style="margin-left: 0px; margin-top: 0px; margin-right: 0px; margin-bottom: 0px; background-image: url('../Images/loginbackground.png')"
    onload="javascript:onload();">
    <form id="hfrmChangePassword" name="hfrmForgotPassword" runat="server">
        <table width="100%" border="0" cellspacing="0" cellpadding="0" align="center">
            <tr>
                <td colspan="7">
                    <uc1:LoginTopMenu ID="LoginTopMenu1" runat="server" />
                </td>
            </tr>
            <tr style="height: 10px">
                <td colspan="7">&#160;
                </td>
            </tr>
            <tr>
                <td>
                    <table style="width: 30%" cellpadding="0" cellspacing="0" border="0" align="center">
                        <tr>
                            <td colspan="7">
                                <asp:Label ID="lblErrorMessage" runat="server" Visible="False" SkinID="MandatoryText"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 20px" colspan="7">
                                <asp:ValidationSummary ID="vsumChangePassword" runat="server" CssClass="mandatory" />
                            </td>
                        </tr>
                        <tr class="box_header">
                            <td colspan="7">
                                <asp:Label ID="lblChangePassword" runat="server" SkinID="DashboardText"></asp:Label>
                            </td>
                        </tr>
                        <tr style="height: 3px">
                            <td colspan="7"></td>
                        </tr>
                        <tr class="dashboard_content">
                            <td style="height: 20px" colspan="7">&#160;
                            </td>
                        </tr>
                        <tr class="dashboard_content">
                            <td style="width: 2%">&nbsp;
                            </td>
                            <td style="width: 40%; height: 32px" class="tdnowrap">
                                <asp:Label ID="lblOldPassword" runat="server" SkinID="FieldText"></asp:Label>
                            </td>
                            <td style="width: 1%"></td>
                            <td align="left">
                                <asp:TextBox ID="txtOldPassword" runat="server" Style="width: 160px" MaxLength="50"
                                    TextMode="Password"></asp:TextBox>
                            </td>
                            <td style="width: 2%">&nbsp;
                            </td>
                            <td style="width: 2%">
                                <asp:CustomValidator ID="vcstOldPassword" runat="server" ClientValidationFunction="ClientValidationOldPassword"
                                    ControlToValidate="txtOldPassword" CssClass="mandatory" ValidateEmptyText="True"
                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                            </td>
                            <td style="width: 2%">&nbsp;
                            </td>
                        </tr>
                        <tr class="dashboard_content">
                            <td style="width: 2%"></td>
                            <td style="width: 40%; height: 32px" class="tdnowrap">
                                <asp:Label ID="lblNewPassword" runat="server" SkinID="FieldText"></asp:Label>
                            </td>
                            <td style="width: 1%"></td>
                            <td align="left">
                                <asp:TextBox ID="txtNewPassword" runat="server" Style="width: 160px" MaxLength="50"
                                    TextMode="Password"></asp:TextBox>
                            </td>
                            <td style="width: 2%">&nbsp;
                            </td>
                            <td style="width: 2%">
                                <asp:CustomValidator ID="vcstNewPassword" runat="server" ClientValidationFunction="ClientValidationNewPassword"
                                    ControlToValidate="txtNewPassword" CssClass="mandatory" ValidateEmptyText="True"
                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                            </td>
                            <td style="width: 2%">&nbsp;
                            </td>
                        </tr>
                        <tr class="dashboard_content">
                            <td style="width: 2%"></td>
                            <td style="width: 40%; height: 32px" class="tdnowrap">
                                <asp:Label ID="lblConfirmPassword" runat="server" SkinID="FieldText"></asp:Label>
                            </td>
                            <td style="width: 1%"></td>
                            <td align="left">
                                <asp:TextBox ID="txtConfirmPassword" runat="server" Style="width: 160px" MaxLength="50"
                                    TextMode="Password"></asp:TextBox>
                            </td>
                            <td style="width: 2%">&nbsp;
                            </td>
                            <td style="width: 2%">
                                <asp:CustomValidator ID="vcstConfirmPassword" runat="server" ClientValidationFunction="ClientValidationConfirmPassword"
                                    ControlToValidate="txtConfirmPassword" CssClass="mandatory" ValidateEmptyText="True"
                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                            </td>
                            <td style="width: 2%">&nbsp;
                            </td>
                        </tr>
                        <tr class="dashboard_content">
                            <td colspan="7">
                                <table width="100%" cellspacing="0" cellpadding="0" border="0">
                                    <asp:Panel ID="pnlQuestion" runat="server">
                                        <tr style="height: 32px" class="dashboard_content">
                                            <td style="width: 2%"></td>
                                            <td style="height: 32px" class="tdnowrap">
                                                <asp:Label ID="lblSecretQuestion1" runat="server" SkinID="FieldText"></asp:Label>
                                            </td>
                                            <td style="width: 15%"></td>
                                            <td align="right">
                                                <asp:DropDownList ID="cboSecretQuestion1" runat="server" Height="19px" Width="129px">
                                                </asp:DropDownList>
                                            </td>
                                            <td style="width: 2%">&nbsp;
                                            </td>
                                            <td style="width: 2%">&nbsp;
                                            </td>
                                            <td style="width: 2%">&nbsp;
                                            </td>
                                        </tr>
                                        <tr style="height: 32px" class="dashboard_content">
                                            <td style="width: 2%"></td>
                                            <td style="height: 32px" class="tdnowrap">
                                                <asp:Label ID="lblSecretAnswer1" runat="server" SkinID="FieldText"></asp:Label>
                                            </td>
                                            <td style="width: 2%"></td>
                                            <td align="left">
                                                <asp:TextBox ID="txtSecretAnswer1" runat="server" Style="width: 160px" MaxLength="20"></asp:TextBox>
                                            </td>
                                            <td style="width: 2%">&nbsp;
                                            </td>
                                            <td style="width: 2%">
                                                <asp:CustomValidator ID="vsumSecretAnswer1" runat="server" ClientValidationFunction="ClientValidationSecretAnswer1"
                                                    ControlToValidate="txtSecretAnswer1" CssClass="mandatory" ValidateEmptyText="True"
                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                            </td>
                                            <td style="width: 2%">&nbsp;
                                            </td>
                                        </tr>
                                        <tr style="height: 32px" class="dashboard_content">
                                            <td style="width: 2%"></td>
                                            <td style="height: 32px" class="tdnowrap">
                                                <asp:Label ID="lblSecretQuestion2" runat="server" SkinID="FieldText"></asp:Label>
                                            </td>
                                            <td style="width: 2%"></td>
                                            <td align="right">
                                                <asp:DropDownList ID="cboSecretQuestion2" runat="server" Height="19px" Width="129px">
                                                </asp:DropDownList>
                                            </td>
                                            <td style="width: 2%">&nbsp;
                                            </td>
                                            <td style="width: 2%">&nbsp;
                                            </td>
                                            <td style="width: 2%">&nbsp;
                                            </td>
                                        </tr>
                                        <tr style="height: 32px" class="dashboard_content">
                                            <td style="width: 2%"></td>
                                            <td style="height: 32px" class="tdnowrap">
                                                <asp:Label ID="lblSecretAnswer2" runat="server" SkinID="FieldText"></asp:Label>
                                            </td>
                                            <td style="width: 2%"></td>
                                            <td align="left">
                                                <asp:TextBox ID="txtSecretAnswer2" runat="server" Style="width: 160px" MaxLength="20"></asp:TextBox>
                                            </td>
                                            <td style="width: 2%">&nbsp;
                                            </td>
                                            <td style="width: 2%">
                                                <asp:CustomValidator ID="vsumSecretAnswer2" runat="server" ClientValidationFunction="ClientValidationSecretAnswer2"
                                                    ControlToValidate="txtSecretAnswer2" CssClass="mandatory" ValidateEmptyText="True"
                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                            </td>
                                            <td style="width: 2%">&nbsp;
                                            </td>
                                        </tr>
                                        <tr style="height: 22px" class="dashboard_content">
                                            <td colspan="7"></td>
                                        </tr>
                                    </asp:Panel>
                                </table>
                            </td>
                        </tr>
                        <tr class="dashboard_content" style="height: 50px" valign="middle">
                            <td></td>
                            <td colspan="6">
                                <asp:Button ID="cmdSubmit" runat="server" SkinID="LoginButton"
                                    OnClick="cmdSubmit_Click" />
                                <asp:Button ID="cmdCancel" runat="server" SkinID="LoginButton"
                                    CausesValidation="False" OnClick="cmdCancel_Click" />
                            </td>

                        </tr>
                        <tr style="height: 10px" class="dashboard_content">
                            <td colspan="7">&#160;</td>
                        </tr>
                        <tr>
                            <td colspan="7">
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
            <tr style="height: 50px">
                <td colspan="7"></td>
            </tr>
            <tr>
                <td colspan="7">
                    <uc2:LoginFooter ID="LoginFooter1" runat="server" />
                </td>
            </tr>
        </table>
        <asp:HiddenField ID="hinhLoadFlag" runat="server" />
        <asp:HiddenField ID="hinhSecretQuestion1" runat="server" />
        <asp:HiddenField ID="hinhSecretQuestion2" runat="server" />
        <asp:HiddenField ID="hinhErrorMsg" runat="server" />
    </form>
</body>
</html>

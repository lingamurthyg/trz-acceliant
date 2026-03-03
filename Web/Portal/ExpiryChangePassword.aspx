<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ExpiryChangePassword.aspx.cs" Inherits="Acceliant.Portal.ExpiryChangePassword" %>

<%@ Register Src="~/UserControls/ctlLoginTopMenu.ascx" TagName="LoginTopMenu" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/ctlLoginFooter.ascx" TagName="LoginFooter" TagPrefix="uc2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script src='../Scripts/Common.js' language="javascript" type="text/javascript"> </script>
</head>
<script language="javascript" type="text/javascript">
    var errorMsgSplChr = '<%=strSpecialCharactersNotAllowed%>';
    function onload() {
        var objMsg;
       // alert(document.getElementById('hinhLoadFlag').value);
        if (document.getElementById('hinhLoadFlag').value != "1") {
            objMsg = confirm('<%=strMessage%>');
            if (objMsg == false) {
                var hinhValue = document.getElementById('hinhOTPStatus').value.split("|");             
                if (hinhValue[0] == "YES")
                    window.location = "../Portal/Login.aspx?set=q246yop45f0nnmsr0340&accVal=2";
                else if (hinhValue[1] == "12")
                    window.location = "../Subjects/SubjectList.aspx";
                else
                    window.location = "../TrialManagement/DashBoard.aspx?Module=Home";
            }
        }
        document.getElementById('hinhLoadFlag').value = "1";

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
        var objOldPswdErrMsg = document.getElementById('<%=hinhErrorMsg.ClientID%>').value; 
        var objPasswordNew = args.Value;
        if (objPasswordNew.length != 0) {
            Index = 0;
            args.IsValid = true;
            objNewPassword.className = 'textBox';

        }
        else {
            val.errormessage = '<%=strAlertPasswordCannotBeEmpty%>';
            objNewPassword.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }       
        if (!isNumberInBag(objPasswordNew, "0123456789")) {
            val.errormessage = '<%=strAlertPwdShouldContainOneNumber%>';
            objNewPassword.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        else if (objPasswordNew.length > 50 || objPasswordNew.length < 8) {
            val.errormessage = '<%=strAlertPwdChar6to50%>';
                objNewPassword.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
        }
        else if (objPasswordNew == objOldPassword.value) {
            val.errormessage = objOldPswdErrMsg;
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
            val.errormessage = '<%=strAlertValueForConfirmPassword%>';
            objConfirmPassword.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        if ((objNewPassword.value != objConfirmPassword.value) && (objNewPassword != "")) {
            val.errormessage = '<%=strAlertPwdNotCorrectlyConfirmed%>';
            objConfirmPassword.className = 'ValidtionStyle';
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
<body style="margin-left: 0px; margin-top: 0px; margin-right: 0px; margin-bottom: 0px;background-image:url('../Images/loginbackground.png')" onload="javascript:onload();">
    <form id="hfrmRestPassword" name="frmResetPassword" runat="server">
    <table style="width: 100%" cellspacing="0" cellpadding="0" align="center" border="0">
        <tr>
            <td colspan="5">
                <uc1:LoginTopMenu ID="LoginTopMenu1" runat="server" />
            </td>
        </tr>
        <tr style="height:50px"><td></td></tr>
        <tr>
            <td>
                <table style="width:30%" cellpadding="0" cellspacing="0" border="0" align="center">
                    <tr>
                        <td colspan="5">
                            <asp:Label ID="lblErrorMessage" runat="server" class="mandatory" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="height:20px" colspan="5">
                            <asp:ValidationSummary ID="vsumResetPassword" runat="server" CssClass="mandatory" />
                        </td>
                    </tr>
                    <tr>
                       <td colspan="5" class="box_header">
                            <asp:Label ID="lblInformation" runat="server" SkinID="DashboardText"></asp:Label>
                        </td>
                    </tr>
                    <tr style="height:3px"><td colspan="5"></td></tr>
                    <tr class="dashboard_content">
                        <td style="height: 20px" colspan="5">
                            &#160;
                        </td>
                    </tr>
                    <tr class="dashboard_content">
                        <td style="width: 2%">
                            &nbsp;
                        </td>
                        <td style="width: 40%;height:32px" class="tdnowrap">
                            <asp:Label ID="lblOldPassword" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 2%">
                        </td>
                        <td>
                            <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password" Style="width: 122px"
                                ></asp:TextBox>
                        </td>
                        <td style="width: 2%">
                            <asp:CustomValidator ID="vcstOldPassword" runat="server" ClientValidationFunction="ClientValidationOldPassword"
                                ControlToValidate="txtOldPassword" CssClass="mandatory" ValidateEmptyText="True"
                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>
                    </tr>
                    <tr class="dashboard_content">
                        <td style="width: 2%">
                            &nbsp;
                        </td>
                        <td style="width: 40%;height:32px" class="tdnowrap">
                            <asp:Label ID="lblNewPassword" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 2%">
                        </td>
                        <td>
                            <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" Style="width: 122px"
                                ></asp:TextBox>
                        </td>
                        <td style="width: 2%">
                            <asp:CustomValidator ID="vcstNewPassword" runat="server" ClientValidationFunction="ClientValidationNewPassword"
                                ControlToValidate="txtNewPassword" CssClass="mandatory" ValidateEmptyText="True"
                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>
                    </tr>
                    <tr class="dashboard_content">
                        <td style="width: 2%">
                            &nbsp;
                        </td>
                        <td style="width: 40%;height:32px" class="tdnowrap">
                            <asp:Label ID="lblConfirmPassword" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 2%">
                        </td>
                        <td>
                            <asp:TextBox ID="txtConfirmPassword" runat="server" Style="width: 122px" TextMode="Password"
                                ></asp:TextBox>
                        </td>
                        <td style="width: 2%">
                            <asp:CustomValidator ID="vcstConfirmPassword" runat="server" ClientValidationFunction="ClientValidationConfirmPassword"
                                ControlToValidate="txtConfirmPassword" CssClass="mandatory" ValidateEmptyText="True"
                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>
                    </tr>
                    <tr class="dashboard_content" style="height:50px" valign="middle">
                    <td></td>
                     <td colspan="4">
                         <asp:Button ID="cmdSubmit" runat="server" SkinID="LoginButton" 
                             onclick="cmdSubmit_Click" />
                         <asp:Button ID="cmdCancel" runat="server" SkinID="LoginButton" 
                             CausesValidation="False" onclick="cmdCancel_Click" />
                     </td>
                    </tr>
                    <tr style="height:10px" class="dashboard_content">
                        <td colspan="5">&#160;</td>
                    </tr>
                     <tr>
                        <td colspan="5">
                         <table style="width:100%" cellpadding="0" cellspacing="0" border="0">
                         <tr>
                         <td class="box_footer">&#160;</td>
                         </tr>
                         </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height:120px"><td></td></tr>
        <tr>
            <td>
                <uc2:LoginFooter ID="LoginFooter1" runat="server" />
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhLoadFlag" runat="server" />
    <asp:HiddenField ID="hinhErrorMsg" runat="server" />
    <asp:HiddenField ID="hinhOTPStatus" runat="server" />         
    </form>
</body>
</html>

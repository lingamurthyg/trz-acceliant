<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ResetPassword.aspx.cs"
    Inherits="Acceliant.Portal.ResetPassword" %>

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

    function ClientValidationNewPassword(val, args) {
        var objNewPassword = document.getElementById('<%=txtNewPassword.ClientID%>');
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
   
    function EncryptedValue() {
        try {          
            var objNewPassword = document.getElementById('<%=txtNewPassword.ClientID%>').value;
            var objConfirmPassword = document.getElementById('<%=txtConfirmPassword.ClientID%>').value;        
            if (objNewPassword == "") {
                alert('<%=strAlertPasswordCannotBeEmpty%>');
                return false;
            }
            if (objConfirmPassword == "") {
                alert('<%=strAlertValueForConfirmPassword%>');
                return false;
            }            
            var encryptedNewPswd = encryptValue(objNewPassword);
            document.getElementById('<%=txtNewPassword.ClientID%>').value = encryptedNewPswd;         
           
            var encryptedPswd = encryptValue(objConfirmPassword);
            document.getElementById('<%=txtConfirmPassword.ClientID%>').value = encryptedPswd;          
        }
        catch (err) { }
    }
 
</script>
<body style="margin-left: 0px; margin-top: 0px; margin-right: 0px; margin-bottom: 0px;background-image:url('../Images/loginbackground.png')">
    <form id="hfrmRestPassword" name="frmResetPassword" runat="server">
    <table style="width: 100%" border="0" cellspacing="0" cellpadding="0" align="center">
        <tr>
            <td colspan="5">
                <uc1:LoginTopMenu ID="LoginTopMenu1" runat="server" />
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <table style="width: 30%" cellpadding="0" cellspacing="0" border="0" align="center">
                    <tr style="height:30px"><td></td></tr>
                    <tr>
                        <td align="center" class="mandatory" colspan="5">
                            <asp:Label ID="lblErrorMessage" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 20px" colspan="5">
                            <asp:ValidationSummary ID="vsumResetPassword" runat="server" CssClass="mandatory" />
                        </td>
                    </tr>
                    <tr style="width: 70%; height: 20px;">
                       
                        <td colspan="5" class="box_header">
                            &nbsp;<asp:Label ID="lblInformation" runat="server" SkinID="DashboardText"></asp:Label>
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
                        <td height="32" style="width: 40%">
                            <asp:Label ID="lblNewPassword" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 2%">
                        </td>
                        <td>
                            <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" Style="width: 122px"></asp:TextBox>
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
                        <td height="32" style="width: 40%">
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
                    <<tr style="height:10px" class="dashboard_content">
                        <td colspan="5">&#160;</td>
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
        <tr style="height:150px"><td></td></tr>
        <tr>
            <td colspan="5">
                <uc2:LoginFooter ID="LoginFooter1" runat="server" />
            </td>
        </tr>
    </table>
    </form>
</body>
</html>

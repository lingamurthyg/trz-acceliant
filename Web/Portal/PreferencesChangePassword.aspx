<%@ Page Title="" Language="C#" MasterPageFile="~/MasterFiles/Main.Master" AutoEventWireup="true"
    CodeBehind="PreferencesChangePassword.aspx.cs" Inherits="Acceliant.Portal.PreferencesChangePassword" %>

<%@ Register Src="~/UserControls/HeaderControl.ascx" TagName="HeaderControl" TagPrefix="uc1" %>
<asp:Content ID="HomeContent" ContentPlaceHolderID="cphMain" runat="server">

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $("input[type='submit']").on("click", function () {               
                if (Page_IsValid) {
                    EncryptedPassword();
                }
            });
        });
        var errorMsgSplChr = '<%=strSpecialCharactersNotAllowed%>';        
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
            var objPasswordNew = args.Value;
            if (objPasswordNew.length != 0) {
                Index = 0;
                args.IsValid = true;
                objNewPassword.className = 'textBox';                
            }
            else {
                val.errormessage = '<%=strAlertEnterValidNewPwd%>';
                objNewPassword.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }           
            if (!isNumberInBag(objPasswordNew, "0123456789")) {
                val.errormessage = '<%=strAlertPwdShouldHaveOneNumber%>';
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

                val.errormessage = '<%=strAlertOldPwdAndNewPwdShouldNotBeSame%>';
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

            //After validation encrypted the password          
            
            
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
            return;

        }

    </script>
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td colspan="2">
                 <table style="width:100%" cellpadding="0" cellspacing="0" border="0">
                    <tr class="header dyn-color">
                        <td style="width: 96%" align="left">
                            &nbsp;
                        </td>
                        <td align="right" style="width:10%">
                            <uc1:HeaderControl ID="HeaderControl1" runat="server" />
                        </td>
                    </tr>
                </table> 
            </td>
            
        </tr>
        <tr style="height: 30px">
            <td style="width:2%">
                &#160;
            </td>
            <td>
                &#160;
            </td>
        </tr>
        <tr>
            <td style="width:2%">
                &#160;
            </td>
            <td valign="top">
                <table style="width:30%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width:100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                   <td class="pageImage dyn-color" style="width: 2%">
                                        <img src="../images/prefchnpwdicon.png"  style="width: 20px; height: 20px;" />
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;<asp:Label ID="lblChangePasswordHeader" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height:10px">
                        <td>
                            <table border="0" cellspacing="0" cellpadding="0" align="left">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblErrorMessage" runat="server" Visible="False"
                                            SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:ValidationSummary ID="vsumChangePassword" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        <table style="width:100%" cellpadding="0" cellspacing="0" align="left" border="0">
                        <tr>
                            <td colspan="6" class="box_header">
                                <asp:Label ID="lblChangePassword" SkinID="DashboardText" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr style="height:3px">
                        <td>
                        </td>
                        </tr>
                        <tr>
                        <td>
                            <table style="width:100%" class="userdetails_content" cellpadding="3" cellspacing="0" align="left" border="0">
                                
                                <tr class="dashboard_content">
                                    <td colspan="4">
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td style="width: 40%">
                                        <asp:Label ID="lblOldPassword" runat="server" SkinID="FieldText"></asp:Label>
                                    </td>
                                    <td style="width: 2%" class="PageText">
                                       
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtOldPassword" runat="server" CssClass="PageText" TextMode="Password"
                                            CausesValidation="True"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:CustomValidator ID="vcstOldPassword" runat="server" ClientValidationFunction="ClientValidationOldPassword"
                                            ControlToValidate="txtOldPassword" CssClass="mandatory" ValidateEmptyText="True"
                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td style="width: 40%">
                                        <asp:Label ID="lblNewPassword" runat="server" SkinID="FieldText"></asp:Label>
                                    </td>
                                    <td style="width: 2%" class="PageText">
                                        
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtNewPassword" runat="server" CssClass="PageText" TextMode="Password"
                                            CausesValidation="True"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:CustomValidator ID="vcstNewPassword" runat="server" ClientValidationFunction="ClientValidationNewPassword"
                                            ControlToValidate="txtNewPassword" CssClass="mandatory" ValidateEmptyText="True"
                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td>
                                    </td>
                                    <td style="width: 40%">
                                        <asp:Label ID="lblConfirmPassword" runat="server" SkinID="FieldText"></asp:Label>
                                    </td>
                                    <td style="width: 2%" class="PageText">
                                        
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="PageText" TextMode="Password"
                                            CausesValidation="True"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:CustomValidator ID="vcstConfirmPassword" runat="server" ClientValidationFunction="ClientValidationConfirmPassword"
                                            ControlToValidate="txtConfirmPassword" CssClass="mandatory" ValidateEmptyText="True"
                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td colspan="6">
                                        &nbsp;
                                    </td>
                                   
                                </tr>
                                 <tr>   
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td colspan="5">
                                        &nbsp;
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
                    <tr>
                    <td>&nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            <asp:Button ID="cmdSavePassword" runat="server" OnClick="cmdSavePassword_Click"/>
                            <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

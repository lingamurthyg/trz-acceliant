<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Acceliant.Portal.Login" ViewStateEncryptionMode="Always" %>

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
    var TranId = "<%=Convert.ToString(Session["TranId"])%>";
    function ClientValidationUserName() {
        if (TranId != "CTP009") {
            var errorMessage = '<%=strAlertEnterValidUserName%>';
            var objUserName = document.getElementById('<%=txtLoginID.ClientID%>');
            var objClientCode = document.getElementById('<%=txtClientCode.ClientID%>');
            var objPassword = document.getElementById('<%=txtPassword.ClientID%>');
            var UserName = objUserName.value;
            if (UserName.length > 0) {
                objUserName.className = 'username';
                if (!FieldValidationForSpecialCharacters(UserName)) {
                    objUserName.value = "";
                    objPassword.value = "";
                    objClientCode.value = "";
                    alert(errorMsgSplChr);
                    return false;
                }
            }
            else {
                alert(errorMessage);
                objPassword.value = "";
                objClientCode.value = "";
                objUserName.focus();
                return false;
            }
        }

        //validation for Password
        var errorMessage = '<%=strAlertEnterValidPwd%>';
        var objPassword = document.getElementById('<%=txtPassword.ClientID%>');
        var objClientCode = document.getElementById('<%=txtClientCode.ClientID%>');
        var Password = objPassword.value;
        if (Password.length > 0) {
            objPassword.className = 'password';           
            var encryptedPswd = encryptValue(Password);
            document.getElementById('<%=txtPassword.ClientID%>').value = encryptedPswd;
        }
        else {
            alert(errorMessage);
            objPassword.value = "";
            objClientCode.value = "";
            objPassword.focus();
            return false;
        }
        //validation for clientCode
        if (TranId != "CTP009") {
            var errorMessage = '<%=strAlertEnterValidClientCode%>';
            var objClientCode = document.getElementById('<%=txtClientCode.ClientID%>');
            var objPassword = document.getElementById('<%=txtPassword.ClientID%>');
            var Index = -1;
            var ClientCode = objClientCode.value;
            if (ClientCode.length == 0)
                Index = 0;
            if (Index == -1) {
                objClientCode.className = 'password';
                if (!FieldValidationForSpecialCharacters(ClientCode)) {
                    objClientCode.value = "";
                    objPassword.value = "";
                    objPassword.focus();
                    alert(errorMsgSplChr);
                    return false;
                }
                var encryptedClientCode = encryptValue(ClientCode);
                document.getElementById('<%=txtClientCode.ClientID%>').value = encryptedClientCode;
             }
             else {
                 alert(errorMessage);
                 objPassword.value = "";
                 objClientCode.value = "";
                 if (objUserName.value.length == 0)
                     objUserName.focus();
                 else if (objPassword.value.length == 0)
                     objPassword.focus();
                 else
                     objClientCode.focus();
                 return false;
             }
         }
     }
     function RestoreImage(objectName, id) {
         if (id.value != "") {
             if (objectName == "user") {
                 id.className = "username";
             }
             else {
                 id.className = "password";
             }
         }
     }

</script>

<body style="margin-left: 0px; margin-top: -7px; margin-right: 0px; margin-bottom: 0px; background-image: url('../Images/loginbackground.png')">
    <form id="hfrmLogin" name="hfrmLogin" runat="server" method="post">
        <noscript>
            <br />
            <p align="center"><b>This site is best viewed with Javascript. Please turn on Javascript</b></p>
            <style>
                input[type=submit] {
                    cursor: not-allowed;
                    pointer-events: none;
                    color: #c0c0c0;
                    background-color: #ffffff;
                }
            </style>
        </noscript>
        <table style="width: 100%" cellspacing="0" cellpadding="0" border="0">
            <tr>
                <td>
                    <uc1:LoginTopMenu ID="LoginTopMenu1" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                    <table width="100%" cellspacing="0" cellpadding="0" border="0">
                        <tr>
                            <td height="45" colspan="2">&nbsp;
                            </td>
                            <td height="45" colspan="2">
                                <asp:Label ID="lblSessionInfo" SkinID="MandatoryText" runat="server" Visible="False"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Panel ID="pnlLoginControl" runat="server">
                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                        <tr align="center">
                                            <td>
                                                <table style="width: 20%" cellpadding="0" cellspacing="0" border="0" class="loginwindow">
                                                    <tr style="height: 50px">
                                                        <td align="center">
                                                            <asp:Label ID="lblLoginHeader" runat="server" SkinID="LoginHeader"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <asp:Panel ID="pnlMessage" runat="server">
                                                        <tr class="color2">
                                                            <td>
                                                                <table style="width: 80%" cellpadding="0" cellspacing="0" border="0" align="center">
                                                                    <tr>
                                                                        <td>&#160;</td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td width="255" height="33" colspan="2">
                                                                            <asp:Label ID="lblMessage" SkinID="MandatoryText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </asp:Panel>
                                                    <asp:Panel ID="pnlOTPVerify" runat="server">
                                                        <asp:Panel ID="pnlUserID" runat="server">
                                                            <tr class="color2" style="height: 60px">
                                                                <td align="center">
                                                                    <asp:TextBox ID="txtLoginID" SkinID="UserName" runat="server" MaxLength="100" onblur="RestoreImage('user',this)" placeholder="<%=strUserName%>"
                                                                        Width="100px" Height="20px"></asp:TextBox>
                                                                    <%-- <asp:CustomValidator ID="vcstUserName" runat="server" ClientValidationFunction="ClientValidationUserName"
                                                                    ControlToValidate="txtLoginID" CssClass="mandatory" ValidateEmptyText="True"></asp:CustomValidator>--%>
                                                                </td>
                                                            </tr>
                                                        </asp:Panel>
                                                        <tr class="color2" style="height: 60px">
                                                            <td align="center">
                                                                <asp:TextBox ID="txtPassword" SkinID="Password" runat="server" MaxLength="50" onblur="RestoreImage('pwd',this)" TextMode="Password" Width="100px" Height="20px" placeholder="<%=strPassword%>"
                                                                    UseSubmitBehavior="True"></asp:TextBox>
                                                                <%-- <asp:CustomValidator ID="vcstPassword" runat="server" ClientValidationFunction="ClientValidationPassword"
                                                                ControlToValidate="txtPassword" CssClass="mandatory" ValidateEmptyText="True"></asp:CustomValidator>--%>

                                                            </td>
                                                        </tr>
                                                        <asp:Panel ID="pnlClientCode" runat="server">
                                                            <tr class="color2" style="height: 60px">
                                                                <td align="center">
                                                                    <asp:TextBox ID="txtClientCode" SkinID="Password" runat="server" MaxLength="50" onblur="RestoreImage('pwd',this)" TextMode="Password" Width="100px" Height="20px" placeholder="<%=strClientCode%>"
                                                                        UseSubmitBehavior="True"></asp:TextBox>
                                                                    <%-- <asp:CustomValidator ID="vcstClientCode" runat="server" ClientValidationFunction="ClientValidationClientCode"
                                                                    ControlToValidate="txtClientCode" CssClass="mandatory" ValidateEmptyText="True"></asp:CustomValidator>--%>
                                                                </td>
                                                            </tr>
                                                        </asp:Panel>
                                                    </asp:Panel>
                                                    <asp:Panel ID="pnlOTP" runat="server">
                                                        <tr class="color2" style="height: 60px">
                                                            <td align="center">
                                                                <asp:TextBox ID="txtOTP" SkinID="UserName" runat="server" MaxLength="5" onblur="RestoreImage('user',this)"
                                                                    Width="100px" Height="20px" placeholder="<%=strOTPCode%>"></asp:TextBox>
                                                                &nbsp; 
                                                    <asp:LinkButton runat="server" ID="lnkRegenOTP" OnClick="lnkRegenOTP_Click">  </asp:LinkButton>
                                                            </td>
                                                        </tr>
                                                    </asp:Panel>
                                                    <tr class="color2">
                                                        <td align="center" class="labelfont">
                                                            <asp:Button ID="imbLogin" runat="server" SkinID="LoginButton"
                                                                OnClick="imbLogin_Click" />
                                                            <asp:Button ID="imbCancel" Visible="False" SkinID="LoginButton" runat="server"
                                                                CausesValidation="False" OnClick="imbCancel_Click" />
                                                        </td>
                                                    </tr>
                                                    <tr class="color2" style="height: 50px">
                                                        <td>&#160;
                                                        </td>
                                                    </tr>
                                                    <tr style="height: 30px">
                                                        <td>
                                                            <div align="center">
                                                                <asp:LinkButton ID="lkbForgotPassword" runat="server" SkinID="ForgotPasword" OnClick="lkbForgotPassword_Click"
                                                                    CausesValidation="False"></asp:LinkButton>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                                <asp:Panel ID="pnlInvalidTrial" runat="server">
                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                        <tr align="center">
                                            <td>
                                                <table style="width: 20%" cellpadding="0" cellspacing="0" border="0">
                                                    <tr class="color2" style="height: 180px">
                                                        <td align="center">
                                                            <asp:Label ID="lblInvalidTrial" SkinID="LoginTrialName" runat="server"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </td>
                        </tr>
                        <tr style="height: 40px">
                            <td>&#160;
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr align="center">
                <td>
                    <table style="width: 14%" cellpadding="0" cellspacing="0" border="0" align="center">
                        <tr>
                            <td align="left" style="width: 7%" class="tdnowrap">
                                <asp:Label ID="lblQueriesContact" runat="server" SkinID="ContactQqueries"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr align="left">
                <td>
                    <table style="width: 15%" cellpadding="0" cellspacing="0" border="0" align="center">
                        <tr>
                            <td align="left" style="width: 2%">
                                <asp:Image ID="imgPhoneIcon" ImageUrl="~/Images/phone_icon.png" runat="server" ImageAlign="AbsMiddle" />
                            </td>
                            <td style="width: 11%" class="tdnowrap" align="left">
                                <asp:Label ID="lblContactNumber" runat="server" SkinID="Phone"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>

            </tr>
            <tr align="left">
                <td>
                    <table style="width: 15%" cellpadding="0" cellspacing="0" border="0" align="center">
                        <tr>
                            <td style="width: 2%" align="left">
                                <asp:Image ID="imgEmail" ImageUrl="../Images/email_icon.png" runat="server" ImageAlign="AbsMiddle" />
                            </td>
                            <td style="width: 11%" class="tdnowrap">
                                <asp:HyperLink ID="lnkHelpDeskEMail" runat="server" SkinID="EMail"></asp:HyperLink>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style="height: 63px;">
                <td>&#160;</td>
            </tr>
            <tr align="center">
                <td class="policy" align="left">
                    <uc2:LoginFooter ID="LoginFooter1" runat="server" />
                </td>
            </tr>
        </table>
    </form>
</body>
</html>

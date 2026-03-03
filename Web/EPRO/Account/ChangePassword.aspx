<%--//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : ChangePassword.aspx
//   CLASS NAME(S)	    : 
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 18-Sep-2010
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//////////////////////////////////////////////////////////////////////////////////--%>
<%@ Page Title="Change Password" Language="C#" MasterPageFile="../EproSite.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.Account.ChangePassword" Codebehind="ChangePassword.aspx.cs" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
    <script language="javascript" type="text/javascript">

    var isFirstTimeLogin = '<%= Session["FirstTimeLogin"] %>';
    var isPwdExp = '<%= Session["PwdExp"] %>';
    var isPwdExpWarning = '<%= Session["PwdExpWarning"] %>';
    var PwdExpWarningDays = '<%= Session["PwdExpWarningDays"] %>';

    var warningMessage = '<%= PWDEXPIRYWARNMSG %>';
    var oldpwdrequired = '<%= OLDPWDREQUIRED %>';
    var pwdshldhavnumber = '<%= PWDSHLDHAVNUMBER %>';
    var oldandnewpwdshldntsame = '<%= OLDANDNEWPWDSHLDNTSAME %>';
    var pwdwithnumbers = '<%= PWDWITHNUMBERS %>';
    var newpwdrequired = '<%= NEWPWDREQUIRED %>';
    var confirmpwdshldmatchwithnewpwd = '<%= CONFIRMPWDSHLDMATCHWITHNEWPWD %>';
    var confirmpwdrequired = '<%= CONFIRMPWDREQUIRED %>';
    var secanswersrequired = '<%= SECANSWERSREQUIRED %>';

    window.onload = function () {
        if (isPwdExpWarning == "True") {
            warningMessage = warningMessage.replace("#", PwdExpWarningDays);
            //warningMessage = "Your password will expire in " + PwdExpWarningDays + " days. Do you want to change it now.";
            if (confirm(warningMessage) == false) {
                window.location = "../PatientHome.aspx?PwdChangeCancel=true";
            }
        }
    }


    var controlPrefix = "MainContent_";
    var Numbers = "0123456789";
    //var pwd = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789._";
    var pwd = "&?'%<>+().`=;!#$*,[]_\"{}-/:@~^|\\";




    function isNumberExistInstring(s) {
        var i;

        for (i = 0; i < s.length; i++) {
            var c = s.charAt(i);
            if (Numbers.indexOf(c) >= 0) {
                return true;
            }
        }
        return false;
    }
    function PasswordValidation(s) {
        var i;
        if (s.length >= 6 && s.length <= 30) {
            for (i = 0; i < s.length; i++) {
                var c = s.charAt(i);
                if (pwd.indexOf(c) >= 0) {
                    return false;
                }
            }          
            return true;
        }
        else {
            return false;
        }
    } 
    function ValidatePage() {
        var message = "";
        var number = 0;
        if (document.getElementById(controlPrefix + "hdnMenu").value != "ChangeSecQuestion" || isFirstTimeLogin == "true" || isPwdExp == "True") {
            if (document.getElementById(controlPrefix + "CurrentPassword").value == "") {
                //number = parseInt(number) + 1;
                message = message + oldpwdrequired + "\r\n";
            }
            if (document.getElementById(controlPrefix + "txtNewPassword").value != "") {
                if (PasswordValidation(document.getElementById(controlPrefix + "txtNewPassword").value)) {
                    if (!isNumberExistInstring(document.getElementById(controlPrefix + "txtNewPassword").value)) {
                        if (message == "") {
                            document.getElementById(controlPrefix + "txtNewPassword").focus();
                        }

                        message = message + pwdshldhavnumber + "\r\n";

                    }
                    else {
                        if (document.getElementById(controlPrefix + "CurrentPassword").value == document.getElementById(controlPrefix + "txtNewPassword").value) {
                            message = message + oldandnewpwdshldntsame + "\r\n";
                        }
                    }
                }
                else {
                    if (message == "") {
                        document.getElementById(controlPrefix + "txtNewPassword").focus();
                    }
                    message = message + pwdwithnumbers + "\r\n";

                }
            }
            else {
                if (message == "") {
                    document.getElementById(controlPrefix + "txtNewPassword").focus();
                }
                //number = parseInt(number) + 1;
                message = message + newpwdrequired + "\r\n";
            }

            if (document.getElementById(controlPrefix + "ConfirmNewPassword").value != "") {
                if (document.getElementById(controlPrefix + "txtNewPassword").value != document.getElementById(controlPrefix + "ConfirmNewPassword").value) {
                    if (message == "") {
                        document.getElementById(controlPrefix + "ConfirmNewPassword").focus();
                    }
                    message = message + confirmpwdshldmatchwithnewpwd + "\r\n";
                }
            }
            else {
                if (message == "") {
                    document.getElementById(controlPrefix + "ConfirmNewPassword").focus();
                }
                //number = parseInt(number) + 1;
                message = message + confirmpwdrequired + "\r\n";
            }
        }
        if (document.getElementById(controlPrefix + "hdnMenu").value == "ChangeSecQuestion" || isFirstTimeLogin == "True") {
            var secretQuereq = false;
            if (document.getElementById(controlPrefix + "txtSecretAns1").value == "") {

                if (message == "") {
                    document.getElementById(controlPrefix + "txtSecretAns1").focus();
                }
                //message = message + "Secret answer is required.This will help in resetting the password in case the password is forgotten.\r\n";
                secretQuereq = true;
            }

            if (document.getElementById(controlPrefix + "txtSecretAns2").value == "") {
                if (message == "" && !secretQuereq) {
                    document.getElementById(controlPrefix + "txtSecretAns2").focus();
                }
                secretQuereq = true;
                //message = message + "Secret answer is required.This will help in resetting the password in case the password is forgotten.\r\n";
            }
            if (secretQuereq) {

                message = message + secanswersrequired + "\r\n";
            }
        }
        if (message != "") {
            document.getElementById(controlPrefix + "msgHdn").value = message;
            alert(message);
            // return false;
        }
        // return true;
    }
</script>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <div style="width:100%">
        <table style="width:100%">
            <tr>
                <td>
                    <asp:Label ID="lblMessage" runat="server" visable="false"></asp:Label>
                </td>
            </tr>
            <tr align="center">
                <td>
                    <table width="50%">
                        <tr align="center">
                            <td>
                                <fieldset class="changePassword">
                                    <legend>
                                        <asp:Label ID="spnChangePassword" runat="server"></asp:Label></legend>
                                    <table width="75%">
                                        <tr>
                                            <td colspan="2">
                                                <table width="100%" id="tblChngPwd" runat="server">
                                                     <tr>
                                                        <td style="width:50%" align="left">
                                                            <asp:Label ID="CurrentPasswordLabel" runat="server" AssociatedControlID="CurrentPassword" CssClass="label"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                            <asp:TextBox ID="CurrentPassword" runat="server" TextMode="Password" Width="87%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left">
                                                            <asp:Label ID="NewPasswordLabel" runat="server" AssociatedControlID="txtNewPassword" CssClass="label"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                            <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" Width="87%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left">
                                                            <asp:Label ID="ConfirmNewPasswordLabel" runat="server" AssociatedControlID="ConfirmNewPassword"  CssClass="label"></asp:Label>
                                                        </td>
                                                        <td align="left">                                                
                                                            <asp:TextBox ID="ConfirmNewPassword" runat="server" TextMode="Password" Width="87%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <table width="100%" id="tblSecQuestions" runat="server">
                                                    <tr>
                                                        <td colspan="2" align="left">
                                                            <asp:Label ID="lblSecQuestins" runat="server" CssClass="label-view"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width:50%" align="left">
                                                            <asp:Label ID="lblSecretQuestion1" runat="server"  CssClass="label"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                
                                                            <asp:DropDownList ID="drpdnlSecretQuestion1" runat="server">
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left">
                                                            <asp:Label ID="lblSecretAns1" runat="server" AssociatedControlID="txtSecretAns1" CssClass="label"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                
                                                            <asp:TextBox ID="txtSecretAns1" runat="server"  Width="87%"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="SecretAns1Required" runat="server" ControlToValidate="txtSecretAns1"
                                                                CssClass="failureNotification" ErrorMessage="Secret Answer 1 is required." ToolTip="Secret Answer 1 is required."
                                                                ValidationGroup="ChangeUserPasswordValidationGroup">*</asp:RequiredFieldValidator>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left">
                                                            <asp:Label ID="lblSecretQuestion2" runat="server" CssClass="label"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                
                                                            <asp:DropDownList ID="drpdnlSecretQuestion2" runat="server">
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left">
                                                            <asp:Label ID="lblSecretAns2" runat="server" AssociatedControlID="txtSecretAns2" CssClass="label"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                 
                                                            <asp:TextBox ID="txtSecretAns2" runat="server"  Width="87%"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtSecretAns2"
                                                                CssClass="failureNotification" ErrorMessage="Secret Answer 2 is required." ToolTip="Secret Answer 2 is required."
                                                                ValidationGroup="ChangeUserPasswordValidationGroup">*</asp:RequiredFieldValidator>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                       
                                        
                                        
                                        <tr  class="submitButton">
                                            <td align="right" style="width:50%">
                                                
                                             &nbsp; &nbsp; 
                                            </td>
                                           
                                            <td align="left">
                                            <asp:Button ID="ChangePasswordPushButton" runat="server" Text="Change Password" OnClick="ChangePasswordPushButton_Click" OnClientClick="ValidatePage();"
                                                ValidationGroup="ChangeUserPasswordValidationGroup" />&nbsp; &nbsp;&nbsp; 
                                             <asp:Button ID="CancelPushButton" runat="server" CausesValidation="False" CommandName="Cancel"
                                                Text="Cancel" onclick="CancelPushButton_Click" />
                                               
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <input type="hidden" id="hdnMenu" runat="server" />
          <input type="hidden" id="msgHdn" runat="server" />
    </div>
     
</asp:Content>
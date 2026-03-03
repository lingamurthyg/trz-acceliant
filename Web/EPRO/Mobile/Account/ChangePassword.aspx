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

<%@ Page Title="Change Password" Language="C#" MasterPageFile="../MobilePage.master"
    AutoEventWireup="true" Inherits="Acceliant.EPRO.Mobile.Account.ChangePassword" Codebehind="ChangePassword.aspx.cs" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
    <script language="javascript" type="text/javascript">

    var isFirstTimeLogin = '<%= Session["FirstTimeLogin"] %>';
    var isPwdExp = '<%= Session["PwdExp"] %>';

    var warningMessage = '<%= PWDEXPIRYWARNMSG %>';
    var oldpwdrequired = '<%= OLDPWDREQUIRED %>';
    var pwdshldhavnumber = '<%= PWDSHLDHAVNUMBER %>';
    var oldandnewpwdshldntsame = '<%= OLDANDNEWPWDSHLDNTSAME %>';
    var pwdwithnumbers = '<%= PWDWITHNUMBERS %>';
    var newpwdrequired = '<%= NEWPWDREQUIRED %>';
    var confirmpwdshldmatchwithnewpwd = '<%= CONFIRMPWDSHLDMATCHWITHNEWPWD %>';
    var confirmpwdrequired = '<%= CONFIRMPWDREQUIRED %>';
    var secanswersrequired = '<%= SECANSWERSREQUIRED %>';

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
                message = message + oldpwdrequired + "#";
            }
            if (document.getElementById(controlPrefix + "txtNewPassword").value != "") 
            {
                if (PasswordValidation(document.getElementById(controlPrefix + "txtNewPassword").value)) 
                {
                    if (!isNumberExistInstring(document.getElementById(controlPrefix + "txtNewPassword").value)) {
                        if (message == "") {
                            document.getElementById(controlPrefix + "txtNewPassword").focus();
                        }
                        message = message + pwdshldhavnumber + "#";
                    }
                    else {
                        if (document.getElementById(controlPrefix + "CurrentPassword").value == document.getElementById(controlPrefix + "txtNewPassword").value) {
                            message = message + oldandnewpwdshldntsame + "#";
                        }
                    }
                }
                else 
                {
                    if (message == "") 
                    {
                        document.getElementById(controlPrefix + "txtNewPassword").focus();
                    }
                    message = message + pwdwithnumbers + "#";

                }
            }
            else {
                if (message == "") {
                    document.getElementById(controlPrefix + "txtNewPassword").focus();
                }
                message = message + newpwdrequired + "#";
            }

            if (document.getElementById(controlPrefix + "ConfirmNewPassword").value != "") {
                if (document.getElementById(controlPrefix + "txtNewPassword").value != document.getElementById(controlPrefix + "ConfirmNewPassword").value) {
                    if (message == "") {
                        document.getElementById(controlPrefix + "ConfirmNewPassword").focus();
                    }
                    message = message + confirmpwdshldmatchwithnewpwd + "#";
                }
            }
            else {
                if (message == "") {
                    document.getElementById(controlPrefix + "ConfirmNewPassword").focus();
                }
                message = message + confirmpwdrequired + "#";
            }
        }
        if (document.getElementById(controlPrefix + "hdnMenu").value == "ChangeSecQuestion" || isFirstTimeLogin == "True") {
            var secretQuereq = false;
            if (document.getElementById(controlPrefix + "txtSecretAns1").value == "") {

                if (message == "") {
                    document.getElementById(controlPrefix + "txtSecretAns1").focus();
                }
                secretQuereq = true;
            }

            if (document.getElementById(controlPrefix + "txtSecretAns2").value == "") {
                if (message == "" && !secretQuereq) {
                    document.getElementById(controlPrefix + "txtSecretAns2").focus();
                }
                secretQuereq = true;
            }
            if (secretQuereq) {
                message = message + secanswersrequired + "#";
            }
        }
        if (message != "") 
        {
            document.getElementById(controlPrefix + "hdnValMessage").value = message;
        }
        else 
        {
            document.getElementById(controlPrefix + "hdnValMessage").value = "";
        }
        return true;
    }
    </script>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
    <asp:ValidationSummary ID="ChangeUserPasswordValidationSummary" runat="server" CssClass="failureNotification"
        ValidationGroup="ChangeUserPasswordValidationGroup" />
    <div style="width: 100%">
        <table style="width: 100%">
            <tr align="center">
                <td>
                    <table width="100%">
                        <tr align="center">
                            <td>
                                <fieldset class="changePassword">
                                    <legend><asp:Label ID="spnChangePassword" runat="server"></asp:Label></legend>
                                    <table>
                                        <tr>
                                            <td colspan="2">
                                                <table id="tblChngPwd" runat="server">
                                                    <tr>
                                                        <td style="width: 50%" align="left">
                                                            <asp:Label ID="CurrentPasswordLabel" CssClass="label" runat="server" AssociatedControlID="CurrentPassword"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                            <asp:TextBox ID="CurrentPassword" runat="server" CssClass="textbox" TextMode="Password"
                                                                Width="87%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left">
                                                            <asp:Label ID="NewPasswordLabel" runat="server" CssClass="label" AssociatedControlID="txtNewPassword"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                            <asp:TextBox ID="txtNewPassword" runat="server" CssClass="textbox" TextMode="Password"
                                                                Width="87%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left">
                                                            <asp:Label ID="ConfirmNewPasswordLabel" runat="server" CssClass="label" AssociatedControlID="ConfirmNewPassword"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                            <asp:TextBox ID="ConfirmNewPassword" runat="server" CssClass="textbox" TextMode="Password"
                                                                Width="87%"></asp:TextBox>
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
                                                <table id="tblSecQuestions" runat="server">
                                                    <tr>
                                                        <td colspan="2" align="left">
                                                            <asp:Label ID="lblSecQuestins" runat="server" CssClass="label-view"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 50%" align="left">
                                                            <asp:Label ID="lblSecretQuestion1" CssClass="label" runat="server"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                            <asp:DropDownList ID="drpdnlSecretQuestion1" runat="server" CssClass="dropdown">
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left">
                                                            <asp:Label ID="lblSecretAns1" runat="server" CssClass="label" AssociatedControlID="txtSecretAns1"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                            <asp:TextBox ID="txtSecretAns1" runat="server" CssClass="textbox" Width="87%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left">
                                                            <asp:Label ID="lblSecretQuestion2" runat="server" CssClass="label"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                            <asp:DropDownList ID="drpdnlSecretQuestion2" CssClass="dropdown" runat="server">
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left">
                                                            <asp:Label ID="lblSecretAns2" runat="server" CssClass="label" AssociatedControlID="txtSecretAns2"></asp:Label>
                                                        </td>
                                                        <td align="left">
                                                            <asp:TextBox ID="txtSecretAns2" runat="server" CssClass="textbox" Width="87%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr class="submitButton">
                                            <td>
                                                <asp:Button ID="ChangePasswordPushButton" runat="server" Text="Change Password" OnClick="ChangePasswordPushButton_Click"
                                                    OnClientClick="return ValidatePage();" ValidationGroup="ChangeUserPasswordValidationGroup" />
                                            </td>
                                            <td>
                                                <asp:Button ID="CancelPushButton" runat="server" CausesValidation="False" CommandName="Cancel"
                                                    Text="Cancel" OnClick="CancelPushButton_Click" />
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
        <input type="hidden" id="hdnValMessage" runat="server" />
    </div>
</asp:Content>

<%--//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : ForgotPassword.aspx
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

<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="../EproSite.master" Inherits="Acceliant.EPRO.Account.ForgotPassword" Codebehind="ForgotPassword.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <title></title>
    <script language="javascript" type="text/javascript">
        var userNameReq = '<%= usernamereq %>';
        var controlPrefix = "MainContent_";
        function PageValidation() {
            var validationValue = document.getElementById(controlPrefix + "txtUserName").value;
            if (Trim(validationValue) == "") {
                //alert("Please enter user name.");
                alert(userNameReq);
                return false;
            }
        }

        function Trim(s) {
            var m = s.match(/^\s*(\S+(\s+\S+)*)\s*$/);
            return (m == null) ? "" : m[1];
        }

    </script>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <h2>
        <asp:Label ID="lblHeaderForgotPwd" runat="server"></asp:Label>
    </h2>
    <table width="100%">
        <tr>
            <td>
                <span class="failureNotification">
                    <asp:Literal ID="FailureText" runat="server"></asp:Literal>
                </span>
            </td>
        </tr>
        <tr>
            <td align="center" id="tblResetPassword" runat="server">
                <div class="accountInfo">
                    <fieldset class="login">
                        <legend>
                            <asp:Label ID="lblResetInfo" runat="server"></asp:Label></legend>
                        <table width="80%">
                            <tr>
                                <td style="width: 40%" align="left">
                                    <asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="txtUserName" CssClass="label"></asp:Label>
                                </td>
                                <td align="left">
                                    <asp:TextBox ID="txtUserName" runat="server" CssClass="EPROTextBox"></asp:TextBox> &nbsp;&nbsp;<span id="Span3" style="color:red;">*</span><br clear="all"/>
                                </td>
                            </tr>
                            <tr id="trSecQuestion" runat="server" visible="false">
                                <td colspan="2">
                                    <table>
                                        <tr>
                                            <td align="left" style="width: 48%">
                                                <asp:Label ID="lblSecretQuestion1" runat="server" CssClass="label"></asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:DropDownList ID="drpdnlSecretQuestion1" runat="server" CssClass="EPRODropDownBox">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">
                                                <asp:Label ID="lblSecretAns1" runat="server" AssociatedControlID="txtSecretAns1"
                                                    CssClass="label"></asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox ID="txtSecretAns1" runat="server" CssClass="EPROTextBox"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="SecretAns1Required" runat="server" ControlToValidate="txtSecretAns1"
                                                    CssClass="failureNotification" ErrorMessage="Secret Answer 1 is required." ToolTip="Secret Answer 1 is required."
                                                    ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">
                                                <asp:Label ID="lblSecretQuestion2" runat="server" CssClass="label"></asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:DropDownList ID="drpdnlSecretQuestion2" runat="server" CssClass="EPRODropDownBox">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">
                                                <asp:Label ID="lblSecretAns2" runat="server" AssociatedControlID="txtSecretAns2"
                                                    CssClass="label"></asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox ID="txtSecretAns2" runat="server" CssClass="EPROTextBox"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtSecretAns2"
                                                    CssClass="failureNotification" ErrorMessage="Secret Answer 2 is required." ToolTip="Secret Answer 2 is required."
                                                    ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 40%" align="left">
                                    &nbsp;
                                </td>
                                <td align="left">
                                    <asp:Button ID="ResetButton" runat="server" OnClick="ResetButton_Click" OnClientClick="return PageValidation();" />
                                   <%-- <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="txtUserName"
                                        CssClass="failureNotification" ErrorMessage="User Name is required." ToolTip="User Name is required."
                                        ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>--%>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

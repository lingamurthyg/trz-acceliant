<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="MobilePage.master"  Inherits="Acceliant.EPRO.Mobile.ForgotPassword" Codebehind="ForgotPassword.aspx.cs" %>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <h4>
       <asp:Label ID="lblHeaderForgotPwd" runat="server"></asp:Label>
    </h4>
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
                    <legend><asp:Label ID="lblResetInfo" runat="server"></asp:Label></legend>
                      <table width="80%">
                            <tr>
                                <td align="left" valign="middle">
                                    <asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="txtUserName" CssClass="label" Text="Username:"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtUserName" runat="server" CssClass="EPROTextBox"></asp:TextBox>&nbsp;
                                </td>
                            </tr>
                            
                            <tr id="trSecQuestion" runat="server" visible="false">
                                <td colspan="2" Width="100%">
                                    <table>
                                        <tr>
                                            <td align="left" Width="54%">
                                                <asp:Label ID="lblSecretQuestion1" runat="server"  CssClass="label"></asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:DropDownList ID="drpdnlSecretQuestion1" runat="server" CssClass="EPRODropDownBox">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">
                                                <asp:Label ID="lblSecretAns1" runat="server" AssociatedControlID="txtSecretAns1" CssClass="label"></asp:Label>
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
                                                <asp:Label ID="lblSecretAns2" runat="server" AssociatedControlID="txtSecretAns2" CssClass="label"></asp:Label>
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
                                <td>
                                    
                                </td>
                                <td align="left">
                                    <asp:Button ID="ResetButton" runat="server" Text="Reset" 
                                        onclick="ResetButton_Click" />
                                    <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="txtUserName"
                                        CssClass="failureNotification" ErrorMessage="User Name is required." ToolTip="User Name is required."
                                        ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
            </div>
            </td>
        </tr>
    </table>
     
</asp:Content>

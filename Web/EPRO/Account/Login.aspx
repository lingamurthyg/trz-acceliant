<%@ Page Title="Log In" Language="C#" MasterPageFile="../EproSite.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.Account.Login" Codebehind="Login.aspx.cs" %>

<script runat="server">

    
</script>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <h2>
        <asp:Label ID="lblHeaderLogInInfo" runat="server"></asp:Label>
    </h2>
    <p>
        <%--Please enter your username and password.--%>
        <asp:Label ID="spnUserNameMessage" runat="server"></asp:Label>
        <asp:HyperLink ID="RegisterHyperLink" runat="server" EnableViewState="false"></asp:HyperLink> <asp:Label ID="spnRegisterMessage" runat="server"></asp:Label> <%--if you don't have an account.--%>
    </p>
    <asp:Login ID="LoginUser" runat="server" EnableViewState="false" 
        RenderOuterTable="false" onauthenticate="LoginUser_Authenticate" 
        onloggedin="LoginUser_LoggedIn">
        <LayoutTemplate>
            <span class="failureNotification">
                <asp:Literal ID="FailureText" runat="server"></asp:Literal>
            </span>
            <asp:ValidationSummary ID="LoginUserValidationSummary" runat="server" CssClass="failureNotification" 
                 ValidationGroup="LoginUserValidationGroup"/>
            <div class="accountInfo">
                <fieldset class="login">
                    <legend><asp:Label ID="lblAccountInfo" runat="server"></asp:Label></legend>
                    <p>
                        <asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="UserName" CssClass="label"></asp:Label>
                        <asp:TextBox ID="UserName" runat="server" CssClass="textEntry"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="UserName" 
                             CssClass="failureNotification" ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>
                    </p>
                    <p>
                        <asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="Password" CssClass="label"></asp:Label>
                        <asp:TextBox ID="Password" runat="server" CssClass="passwordEntry" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="Password" 
                             CssClass="failureNotification" ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>
                    </p>
                    <%--<p>
                        <asp:CheckBox ID="RememberMe" runat="server" CssClass="label"/>
                        <asp:Label ID="RememberMeLabel" runat="server" AssociatedControlID="RememberMe" CssClass="label"></asp:Label>
                    </p>--%>
                </fieldset>
                <p class="submitButton">
                    <asp:Button ID="LoginButton" runat="server" CommandName="Login" ValidationGroup="LoginUserValidationGroup"/>
                </p>
               <%-- <p>
                    <em style="color:green"> Please login with any of the following Username and Password</em><br />
                    <br />
                    <b>Patient UserName &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:</b> Admin1 &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <b>Password :</b> Admin123
                    <br />
                </p>--%>
               

            </div>
        </LayoutTemplate>
    </asp:Login>
     <p>
                    <asp:LinkButton  ID="lnkForgotPassword" runat="server" 
                        onclick="lnkForgotPassword_Click"></asp:LinkButton>
                </p>
</asp:Content>
<%@ Page Title="" Language="C#" MasterPageFile="Users.master" AutoEventWireup="true" CodeBehind="LMSForcePass.aspx.cs" Inherits="Acceliant.Users.LMSForcePass" %>
<asp:Content ID="LMSForcePassContent" ContentPlaceHolderID="cphAdmin" runat="server">
<script language="javascript" type="text/javascript">
    function AssignUsers(txtClientId, valClientId) {
        var UserIds;
        var UserNames;
        var fieldtest;
        UserIds = document.getElementById(valClientId).value;
        UserNames = document.getElementById(txtClientId).value;
        fieldtest = 'Addressbook.aspx?FromPage=LMSFORCEPASS&ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&UserIds=&UserNames=';
        ShowPopup(700, 400, fieldtest);
        return false;
    }
    function VerifyUsers(txtUsersClientId, MsgSelectUser) {
        if (document.getElementById(txtUsersClientId).value == '') {
            alert(MsgSelectUser);
            return false;
        }
        return true;
    }


    function ClientValidationUsers(val, args) {
        var errorMessage = document.getElementById('<%=hinhUsersErrMsg.ClientID%>').value;
        var objUsers = document.getElementById('<%=txtUsers.ClientID%>');
        if (args.Value.length == 0) {
            val.errormessage = errorMessage;
            objUsers.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        else {
            args.IsValid = true;
            objUsers.className = 'textBox';
        }
        return;
    }
</script>
<table width="100%" cellpadding="0" cellspacing="0" style="height: 510px;">
<tr>
<td>
<table align="center" width="97%" cellpadding="0" cellspacing="0" style="height: 510px;">
        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
        {
        %>
        <tr style="height: 60px">
            <td>
            </td>
        </tr>
        <%} %>
        <tr>
                <td valign="middle" align="left" style="width:100%" colspan="4">
                    <table style="width: 99%;" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td valign="bottom"><br /></td>
                        </tr>
                        <tr>
                            <td valign="bottom">
                                <table cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="pageImage dyn-color" style="width:1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width:20px;height:20px;" />
                                        </td>
                                        <td style="width: 80%" valign="bottom">
                                            &nbsp;&nbsp;<asp:label id="lblLMSForcePassHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="left" style="width: 19%">
                                <asp:label id="lblMsgMandatory" runat="server" skinid="MandatoryText"></asp:label>
                            </td>
                        </tr>
                    </table>
            </td>
        </tr>        
        <tr>
            <td valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td colspan="3">
                            <asp:ValidationSummary ID="vsumUser" runat="server" CssClass="mandatory" />
                        </td>
                    </tr>
                    <tr style="height: 20px;" valign="top">
                        <td colspan="3" valign="top">
                            <table width="28%" cellpadding="2" cellspacing="0" border="0">
                                <tr valign="top">
                                    <td valign="top">
                                        &nbsp;
                                        <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" height="180px" valign="top">
                            <table style="width: 50%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblUserList" SkinID="DashboardText" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 3px">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td valign="top">
                                                                <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="height:5px;">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%">
                                                                            &#160;
                                                                        </td>
                                                                        <td style="width: 15%">
                                                                            &#160;
                                                                        </td>
                                                                        <td style="width: 84%">
                                                                            <asp:HiddenField ID="hinhUsersErrMsg" runat="server" />
                                                                            <asp:HiddenField ID="hinhUserId" runat="server" />
                                                                            <asp:TextBox ID="txtUsers" runat="server" Rows="7" TextMode="MultiLine" Width="369px" SkinID="FieldText"></asp:TextBox>
                                                                            <asp:CustomValidator ID="vcstUsers" runat="server" ClientValidationFunction="ClientValidationUsers"
                                                                                ControlToValidate="txtUsers" CssClass="mandatory" ValidateEmptyText="True"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                        </td>
                                                                        <td>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td>
                                                                            <asp:Button ID="cmdSelectUsers" runat="server" />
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
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height:10px;" valign="top">
                        <td>
                        </td>
                    </tr>
                    <tr style="height:20px;" valign="top">
                        <td valign="top" align="left">
                            <table width="10%" cellpadding="2" cellspacing="0" border="0">
                                <tr valign="top">
                                    <td valign="top">
                                        <asp:Button ID="cmdSave" runat="server" OnClick="cmdSave_Click" />
                                    </td>
                                    <td valign="top">
                                        <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="False" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</td>
</tr>
</table>
    

</asp:Content>

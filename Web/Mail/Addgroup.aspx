<%@ Page Title="" Language="C#" MasterPageFile="TeamSite.master" AutoEventWireup="true" CodeBehind="Addgroup.aspx.cs" Inherits="Acceliant.Mail.Addgroup" %>
<asp:Content ID="AddGroupContent" ContentPlaceHolderID="cphAdmin" runat="server">
<script language="javascript" type="text/javascript">
    function AssignUsers(txtClientId, valClientId) {
        var UserIds;
        var UserNames;
        var fieldtest;
        UserIds = document.getElementById(valClientId).value;
        UserNames = document.getElementById(txtClientId).value;
        fieldtest = '../Users/Addressbook.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&UserIds=' + UserIds + '&UserNames=' + UserNames;
        //var temp = open(fieldtest, '', 'width=550,height=400 ,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
        ShowPopup(700, 600, fieldtest);
        return false;
    }


    function ClientValidationGroupName(val, args) {
        var errorMessage = document.getElementById('<%=hinhGroupNameErrMsg.ClientID%>').value.split('|');
        var objGroupName = document.getElementById('<%=txtGroupName.ClientID%>');
        var Index = -1;
        var GroupName = args.Value;
        if (GroupName.length == 0)
            Index = 0;
        else if (!IsAlphaNumeric(GroupName))
            Index = 1;
        if (Index == -1) {
            args.IsValid = true;
            objGroupName.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage[Index];
            objGroupName.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }



    function ClientValidationUsers(val, args) {
        var errorMessage = document.getElementById('<%=hinhUsersErrMsg.ClientID%>').value.split('|');
        var objUsers = document.getElementById('<%=txtUsers.ClientID%>');
        var Index = -1;
        var UserIds = args.Value;
        if (UserIds.length == 0)
            Index = 0;
        else if (!HasSpecialCharactersWithoutComma(UserIds))
            Index = 1;
        if (Index == -1) {
            args.IsValid = true;
            objUsers.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage[Index];
            objUsers.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }
    function CheckChange(lblMessage, ExistGroupName, ExistGroupUsers, msgAlertNoChange) {
        var NewGroupName = document.getElementById('<%=txtGroupName.ClientID%>').value;
        var NewGroupUsers = document.getElementById('<%=txtUsers.ClientID%>').value;
        if (ExistGroupName == NewGroupName && ExistGroupUsers == NewGroupUsers) {
            document.getElementById(lblMessage).innerHTML = msgAlertNoChange;
            return false;
        }
        return true;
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
                    <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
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
                                            &nbsp;&nbsp;<asp:label id="lblNotifyGroupHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="right" style="width: 19%">
                                <asp:label id="lblMsgMandatory" runat="server" skinid="MandatoryText"></asp:label>
                            </td>
                        </tr>
                    </table>
            </td>
        </tr>  
        <tr style="height:5px;" valign="top">
            <td>
            </td>
        </tr>
        <tr valign="top">
            <td valign="top">
                <span>
                <asp:ValidationSummary ID="vsumNotifyGroup" runat="server" CssClass="mandatory" />
                </span>
            </td>
        </tr>
        <tr valign="top">
            <td valign="top">
                <span>
                <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                </span>
            </td>
        </tr>              
        <tr>
            <td valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td colspan="3" height="180px" valign="top">
                            <table style="width: 40%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblTableHeading" SkinID="DashboardText" runat="server"></asp:Label>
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
                                            <tr>
                                                <td style="width: 1%">
                                                    <span class="mandatory">*</span>
                                                </td>
                                                <td style="width: 20%">
                                                    <asp:Label ID="lblGroupName" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td style="width: 45%">
                                                    <asp:TextBox ID="txtGroupName" runat="server" Width="225px" MaxLength="60"></asp:TextBox>
                                                    <asp:HiddenField ID="hinhGroupNameErrMsg" runat="server" />
                                                </td>
                                                <td style="width: 34%" align="left">
                                                    <asp:CustomValidator ID="vcstGroupName" runat="server" ClientValidationFunction="ClientValidationGroupName"
                                                        ControlToValidate="txtGroupName" CssClass="mandatory" ValidateEmptyText="True"
                                                        Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 1%">
                                                    <span class="mandatory">*</span>
                                                </td>
                                                <td style="width: 20%">
                                                    <asp:Label ID="lblUserIds" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td style="width: 45%">
                                                    <asp:HiddenField ID="hinhUsersErrMsg" runat="server" />
                                                    <asp:TextBox ID="txtUsers" runat="server" Rows="5" TextMode="MultiLine" Width="225px"></asp:TextBox>
                                                    <asp:HiddenField ID="hinhSelectUsersErrMsg" runat="server" />
                                                </td>
                                                <td style="width: 34%" valign="bottom" align="left">
                                                    <asp:CustomValidator ID="vcstUsers" runat="server" ClientValidationFunction="ClientValidationUsers"
                                                        ControlToValidate="txtUsers" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                    <asp:HiddenField ID="hinhAddressID" runat="server" />
                                                    <asp:Button ID="cmdSelectUsers" runat="server" />
                                                </td>
                                            </tr>                                                                    </tr>


                                                                <tr style="height: 10px;" valign="top">
                                                                    <td>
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
                                    <asp:Button ID="cmdAdd" runat="server" OnClick="cmdAdd_Click" /><asp:HiddenField
                                            ID="hinhExistingValue" runat="server" />
                                </td>
                                <td valign="top">
                                    <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="False" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    </tr>
                    <tr style="height:10px;" valign="top">
                        <td>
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

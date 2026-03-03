<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="UpdateInviteList.aspx.cs" Inherits="Acceliant.Forum.UpdateInviteList" %>
<asp:Content ID="ForumContent" ContentPlaceHolderID="cphAdmin" runat="server">
<script language="javascript" type="text/javascript">
    function SelectUsers(txtClientId) {
        var UserIds;
        var UserNames;
        var fieldtest;
        UserIds = document.getElementById(txtClientId).value;
        UserNames = document.getElementById(txtClientId).value;
        fieldtest = '../Users/Addressbook.aspx?ctlId=' + txtClientId + '&ctlTxt=' + txtClientId + '&UserIds=' + UserIds + '&UserNames=' + UserNames;
        //var temp = open(fieldtest, '', 'width=550,height=400 ,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
        ShowPopup(700, 400, fieldtest)
        return false;
    }
    function ClientValidationInvite(val, args) {
        var errorMessage = document.getElementById('<%=hinhInviteErrMsg.ClientID%>').value.split('|');
        var objInvite = document.getElementById('<%=txtInvitees.ClientID%>');
        var Index = -1;
        var Invite = args.Value;
        if (Invite.length == 0) {
            Index = 0;
            val.errormessage = errorMessage[0];
            objInvite.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        } 
        return;
    }
    </script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>
        <tr>
            <td class="tdnowrap">
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblForumHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table width="99%" cellpadding="0" border="0" align="right">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <asp:ValidationSummary ID="vsumMessages" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 45%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="tdnowrap" style="width: 25%" align="left">
                                        <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblHeading" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                <td class="tdnowrap">
                                                    <table class="userdetails_content" style="width: 100%; height: 150px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td class="tdnowrap">
                                                                <table style="width: 100%" cellpadding="5" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 1%;">
                                                                        </td>
                                                                        <td style="width: 1%">
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblTitle" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 50%">
                                                                            <asp:Label ID="lblTitleValue" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 23%">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;">
                                                                        </td>
                                                                        <td style="width: 1%">
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblDescription" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 50%">
                                                                            <asp:Label ID="lblDescriptionVal" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 23%">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;">
                                                                        </td>
                                                                        <td style="width: 1%">
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblInvitees" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 50%">
                                                                            <asp:TextBox ID="txtInvitees" runat="server" TextMode="MultiLine" Width="250px" Height="75px"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhInviteErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstInvite" runat="server" ClientValidationFunction="ClientValidationInvite"
                                                                                ControlToValidate="txtInvitees" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                        <td valign="bottom" style="width: 23%">
                                                                            <asp:Button ID="cmdInvite" runat="server" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;">
                                                                        </td>
                                                                        <td style="width: 1%">
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                        </td>
                                                                        <td style="width: 50%">
                                                                            <asp:Label ID="lblRemoveMsg" runat="server" SkinID="Note"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 23%">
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
                </table>
            </td>
        </tr>
        <tr>
            <td class="tdnowrap">
                <table width="100%" cellpadding="5" cellspacing="1" border="0">
                    <tr>
                        <td style="width: 1%">
                        </td>
                        <td>
                            <asp:Button ID="cmdSubmit" runat="server" OnClick="cmdSubmit_Click" />
                            <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="false" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhArticleID" runat="server" />
    <asp:HiddenField ID="hinhUserName" runat="server" />
    <asp:HiddenField ID="hinhTopic" runat="server" />    
    <asp:HiddenField ID="hinhAuthor" runat="server" />
</asp:Content>

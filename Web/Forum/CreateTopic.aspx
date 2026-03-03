<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="CreateTopic.aspx.cs" Inherits="Acceliant.Forum.CreateTopic" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="CreateTopic" ContentPlaceHolderID="cphAdmin" runat="server">
<script language="javascript" type="text/javascript">
    function SelectedPublic(val, Txt, Invite, SelectedPublic, SelectedVal) {
        document.getElementById(SelectedPublic).checked = true;           
        document.getElementById(Txt).disabled = true;
        document.getElementById(Invite).disabled = true;
        document.getElementById(Txt).value = "";
        document.getElementById(SelectedVal).value = "F";
      }
    function SelectedPrivate(val, Txt, Invite, SelectedPrivate, SelectedVal) {
        document.getElementById(SelectedPrivate).checked = true;
        document.getElementById(Txt).disabled = false;
        document.getElementById(Invite).disabled = false;
        document.getElementById(SelectedVal).value = "T";
    }    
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
    function ClientValidationTitle(val, args) {
        var errorMessage = document.getElementById('<%=hinhTopicTitleErrMsg.ClientID%>').value.split('|');
        var objTitle = document.getElementById('<%=txtTopicTitle.ClientID%>');
        var Index = -1;
        var Title = args.Value;
        if (Title.length == 0) {
            Index = 0;
            val.errormessage = errorMessage[0];
            objTitle.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        else if (Index == -1) {
            args.IsValid = true;
            objTitle.className = 'textBox';
        }     
        return;
    }
    function ClientValidationText(val, args) {
        var errorMessage = document.getElementById('<%=hinhTopicTextErrMsg.ClientID%>').value.split('|');
        var objText = document.getElementById('<%=txtTopicText.ClientID%>');
        var Index = -1;
        var Text = args.Value;
        if (Text.length == 0) {
            Index = 0;
            val.errormessage = errorMessage[0];
            objText.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        else if (Text.length > 65533) {
            Index = 1;
            val.errormessage = errorMessage[1];
            objText.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        
        return;
    }
    function ClientValidationInvite(val, args) {
        var errorMessage = document.getElementById('<%=hinhInviteErrMsg.ClientID%>').value.split('|');
        var objInvite = document.getElementById('<%=txtUsers.ClientID%>');
        var Index = -1;
        var Invite = args.Value;
        if (document.getElementById("<%=hinhSelectedVal.ClientID%>").value == "T") {
            if (Invite.length == 0) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objInvite.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
        }
        else if (Index == -1)
        { 
            args.IsValid = true;
            objInvite.className = 'textBox';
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
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        &nbsp;<asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                        <asp:ValidationSummary ID="vsumGroups" runat="server" CssClass="mandatory" />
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
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblTopicTitle" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 50%">
                                                                            <asp:TextBox ID="txtTopicTitle" runat="server" Width="250px" MaxLength="50"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhTopicTitleErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstTitle" runat="server" ClientValidationFunction="ClientValidationTitle"
                                                                                ControlToValidate="txtTopicTitle" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                        <td style="width: 23%">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;">
                                                                        </td>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 25%">
                                                                            <asp:Label ID="lblTopicText" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 50%">
                                                                            <asp:TextBox ID="txtTopicText" runat="server" Height="100px" Width="250px" TextMode="MultiLine"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhTopicTextErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstTopicText" runat="server" ClientValidationFunction="ClientValidationText"
                                                                                ControlToValidate="txtTopicText" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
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
                                                                        </td>
                                                                        <td style="width: 50%">
                                                                            <asp:RadioButton ID="rbPublic" runat="server" GroupName="Topic" Checked="true" />
                                                                            <asp:RadioButton ID="rbPrivate" runat="server" GroupName="Topic" />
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
                                                                        </td>
                                                                        <td style="width: 50%">
                                                                            <asp:Label ID="lblInvite" runat="server" SkinID="FieldText"></asp:Label>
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
                                                                        </td>
                                                                        <td style="width: 50%">
                                                                            <asp:TextBox ID="txtUsers" runat="server" TextMode="MultiLine" Height="75px" Width="250px"
                                                                                Enabled="false"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhInviteErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstInvite" runat="server" ClientValidationFunction="ClientValidationInvite"
                                                                                ControlToValidate="txtUsers" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                        <td valign="bottom" style="width: 23%">
                                                                            <asp:Button ID="cmdInvite" runat="server" Enabled="false" />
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
            <td>
                <table width="100%" cellpadding="5" cellspacing="1" border="0">
                    <tr>
                        <td style="width: 1%">
                        </td>
                        <td>
                            <asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
                            <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhUsersIds" runat="server" />
    <asp:HiddenField ID="hinhAuthorLogin" runat="server" />
    <asp:HiddenField ID="hinhTopic" runat="server" />
    <asp:HiddenField ID="hinhSelectedVal" runat="server" />
</asp:Content>

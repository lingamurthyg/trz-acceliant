<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="DeleteReply.aspx.cs" Inherits="Acceliant.Forum.DeleteReply" %>
<asp:Content ID="ForumContent" ContentPlaceHolderID="cphAdmin" runat="server">
<script language="javascript" type="text/javascript">
    function ClientValidationDelete(val, args) {
        var errorMessage = document.getElementById('<%=hinhDeleteErrMsg.ClientID%>').value.split('|');
        var objDelete = document.getElementById('<%=txtDelete.ClientID%>');
        var Index = -1;
        var Delete = args.Value;
        if (Delete.length == 0) {
            Index = 0;
            val.errormessage = errorMessage[0];
            objDelete.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        else if (Delete.length > 500) {
            Index = 1;
            val.errormessage = errorMessage[1];
            objDelete.className = 'ValidtionStyle';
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
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                        <asp:ValidationSummary ID="vsummsg" runat="server" CssClass="mandatory" />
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
                            <table style="width: 70%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="tdnowrap" style="width: 70%" align="left">
                                        <table style="width: 70%" align="left" cellpadding="0" cellspacing="0" border="0">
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
                                                                        <td class="tdnowrap" width="90%" align="left">
                                                                            <asp:Label ID="lblDelete" runat="server" SkinID="Note"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="bottom">
                                                                        <td class="tdnowrap" valign="middle" width="90%" align="left">
                                                                            <asp:TextBox ID="txtDelete" runat="server" Height="75px" Width="350px" TextMode="MultiLine"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhDeleteErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstDelete" runat="server" ClientValidationFunction="ClientValidationDelete"
                                                                                ControlToValidate="txtDelete" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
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
                            <asp:Button ID="cmdSubmit" runat="server" OnClick="cmdSubmit_Click" />
                            <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhArticleID" runat="server" />
    <asp:HiddenField ID="hinhUserName" runat="server" />
    <asp:HiddenField ID="hinhSelectedArticleID" runat="server" />
    <asp:HiddenField ID="hinhAuthorLogin" runat="server" />
    <asp:HiddenField ID="hinhTopic" runat="server" />
    <asp:HiddenField ID="hinhRepliedText" runat="server" />
</asp:Content>

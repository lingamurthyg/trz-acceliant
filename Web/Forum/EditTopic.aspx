<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="EditTopic.aspx.cs" Inherits="Acceliant.Forum.EditTopic" %>

<asp:Content ID="ForumContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function SelectedReply(RepliedID, chkSelect, chkSelectedVal, AuthorLoginID, RepliedText) {
            var SelectedVal, Authors, SelectedReplyText;
            SelectedVal = RepliedID + ",";
            Authors = AuthorLoginID + ",";
            SelectedReplyText = RepliedText + ",";

            if (document.getElementById(chkSelect).checked == true) {
                chkSelectVal = true;
                document.getElementById("<%=hinhArticleIDSelected.ClientID%>").value = document.getElementById("<%=hinhArticleIDSelected.ClientID%>").value + SelectedVal;
                document.getElementById("<%=hinhAuthorSelected.ClientID%>").value = document.getElementById("<%=hinhAuthorSelected.ClientID%>").value + Authors;
                document.getElementById("<%=hinhRepliedText.ClientID%>").value = document.getElementById("<%=hinhRepliedText.ClientID%>").value + SelectedReplyText;
            }
            else {
                chkSelectVal = false;
                document.getElementById(chkSelect).checked = false;
                document.getElementById("<%=hinhArticleIDSelected.ClientID%>").value = document.getElementById("<%=hinhArticleIDSelected.ClientID%>").value.replace(SelectedVal, '');
                document.getElementById("<%=hinhAuthorSelected.ClientID%>").value = document.getElementById("<%=hinhAuthorSelected.ClientID%>").value.replace(Authors, '');
                document.getElementById("<%=hinhRepliedText.ClientID%>").value = document.getElementById("<%=hinhRepliedText.ClientID%>").value.replace(SelectedReplyText, '');
            }
        }
        function ClientValidationReply(val, args) {
            var errorMessage = document.getElementById('<%=hinhReplyErrMsg.ClientID%>').value.split('|');
            var objReply = document.getElementById('<%=txtReply.ClientID%>');
            var Index = -1;
            var Reply = args.Value;
            if (Reply.length == 0) {
                Index = 0;
                val.errormessage = errorMessage[0];
                objReply.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            else if (Reply.length > 65533) {
                Index = 1;
                val.errormessage = errorMessage[1];
                objReply.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            else if (SpecialCharacterValidation(Reply) == false) {
                Index = 2;
                val.errormessage = errorMessage[2];
                objReply.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            //return;
        }
        function OpenNewWindow() {
            var ArticleIDVal = document.getElementById("<%=hinhArticleID.ClientID%>").value;
            var strUserName = document.getElementById("<%=hinhUserName.ClientID%>").value;
            fieldtest = 'ViewTopicDetail.aspx?ArticleID=' + ArticleIDVal + '&UserName=' + strUserName;
            var temp = open(fieldtest, '', 'width=900,height=600 ,screenX=150,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
            return false;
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
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        &nbsp;<asp:Label ID="lblForumHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                <table width="100%" cellpadding="5" cellspacing="1" border="0">
                    <tr>
                        <td style="width: 1%">
                        </td>
                        <td>
                            <asp:Label ID="lblNoReplyMsg" runat="server" SkinID="Note"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 3px;">
            <td>
            </td>
        </tr>
        <tr>
            <td class="tdnowrap">
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="tdnowrap">
                            <table style="width: 30%;" align="left" cellpadding="0" cellspacing="0" class="table_border"
                                border="0">
                                <tr>
                                    <td class="subheader dyn-color" align="right">
                                        <table border="0" cellpadding="0" cellspacing="3" style="width: 100%">
                                            <tr valign="middle">
                                                <td align="right">
                                                    <asp:Button ID="cmdReply" runat="server" class="ButtonStyle" OnClick="cmdReply_Click" />
                                                    <asp:Button ID="cmdInvite" runat="server" class="ButtonStyle" OnClick="cmdInvite_Click" />
                                                    <asp:Button ID="cmdDeleteReply" runat="server" OnClick="cmdDeleteReply_Click" class="ButtonStyle" />
                                                    <asp:Button ID="cmdDeleteTopic" runat="server" OnClick="cmdDeleteTopic_Click" class="ButtonStyle"
                                                        CausesValidation="false" />
                                                    <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" class="ButtonStyle"
                                                        CausesValidation="false" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 3px;">
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td class="tdnowrap" style="width: 70%" align="left">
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
                                                                            <table class="userdetails_content" style="width: 100%; height: 100px" cellspacing="0"
                                                                                cellpadding="0" border="0">
                                                                                <tr class="dashboard_content">
                                                                                    <td class="tdnowrap">
                                                                                        <table style="width: 100%" cellpadding="5" cellspacing="0" border="0">
                                                                                            <tr>
                                                                                                <td style="width: 1%;">
                                                                                                </td>
                                                                                                <td style="width: 1%">
                                                                                                </td>
                                                                                                <td class="tdnowrap" style="width: 35%">
                                                                                                    <asp:Label ID="lblCreatedBy" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                </td>
                                                                                                <td style="width: 63%">
                                                                                                    <asp:Label ID="lblCreatedbyValue" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td style="width: 1%;">
                                                                                                </td>
                                                                                                <td style="width: 1%">
                                                                                                </td>
                                                                                                <td class="tdnowrap" style="width: 35%">
                                                                                                    <asp:Label ID="lblDescription" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                </td>
                                                                                                <td style="width: 63%">
                                                                                                    <asp:Label ID="lblDescriptionVal" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td style="width: 1%;">
                                                                                                </td>
                                                                                                <td style="width: 1%">
                                                                                                </td>
                                                                                                <td class="tdnowrap" style="width: 35%">
                                                                                                    <asp:Label ID="lblType" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                </td>
                                                                                                <td style="width: 63%">
                                                                                                    <asp:Label ID="lblTypeVal" runat="server" SkinID="FieldText"></asp:Label>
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
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="10px">
                        </td>
                    </tr>
                    <asp:Panel ID="pnlReply" runat="server">
                        <tr>
                            <td class="tdnowrap">
                                <table style="width: 30%;" align="left" cellpadding="0" cellspacing="0" class="table_border"
                                    border="0">
                                    <tr>
                                        <td>
                                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td class="tdnowrap" style="width: 70%" align="left">
                                                        <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                            <tr>
                                                                <td class="box_header">
                                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td style="width: 85%">
                                                                                <asp:Label ID="lblReplyText" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                    <table class="userdetails_content" style="width: 100%; height: 100px" cellspacing="0"
                                                                        cellpadding="0" border="0">
                                                                        <tr class="dashboard_content">
                                                                            <td class="tdnowrap">
                                                                                <table style="width: 100%" cellpadding="5" cellspacing="0" border="0">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                                                                <tr>
                                                                                                    <td style="width: 1%;">
                                                                                                    </td>
                                                                                                    <td style="width: 1%">
                                                                                                    </td>
                                                                                                    <td class="tdnowrap" style="width: 70%">
                                                                                                        <asp:TextBox ID="txtReply" runat="server" TextMode="MultiLine" Width="260px" Height="75px"></asp:TextBox>
                                                                                                        <asp:HiddenField ID="hinhReplyErrMsg" runat="server" />
                                                                                                        <asp:CustomValidator ID="vcstReply" runat="server" ClientValidationFunction="ClientValidationReply"
                                                                                                            ControlToValidate="txtReply" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td style="width: 1%;">
                                                                                                    </td>
                                                                                                    <td style="width: 1%">
                                                                                                    </td>
                                                                                                    <td class="tdnowrap" style="width: 70%">
                                                                                                        <asp:Button ID="cmdReplySubmit" runat="server" OnClick="cmdReplySubmit_Click" />
                                                                                                        <asp:Button ID="cmdReplyCancel" runat="server" OnClick="cmdReplyCancel_Click" CausesValidation="false" />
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
                    </asp:Panel>
                    <tr>
                        <td height="10px">
                        </td>
                    </tr>
                    <asp:Panel ID="pnlRepliesCount" runat="server">
                        <tr>
                            <td class="tdnowrap">
                                <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="tdnowrap">
                                            <table style="width: 43%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td class="tdnowrap" style="width: 70%" align="left">
                                                        <table style="width: 70%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                            <tr>
                                                                <td class="box_header">
                                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td style="width: 85%">
                                                                                <asp:Label ID="lblRepliedText" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                                        <td>
                                                                                            <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                                                                <asp:Repeater ID="rptEditReply" runat="server" OnItemDataBound="rptEditReply_ItemDataBound">
                                                                                                    <HeaderTemplate>
                                                                                                    </HeaderTemplate>
                                                                                                    <ItemTemplate>
                                                                                                        <tr>
                                                                                                            <td height="5px">
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td width="3%" align="left">
                                                                                                                &nbsp;<asp:CheckBox ID="chkReplied" runat="server" />
                                                                                                                <asp:HiddenField ID="hinhRepliedArticelID" runat="server" />
                                                                                                                <asp:HiddenField ID="hinhAuthorLoginID" runat="server" />
                                                                                                                <asp:Label ID="lblRepliedEntry" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td width="10%" align="left">
                                                                                                                &nbsp;&nbsp;<asp:Label ID="lblUser" runat="server" Font-Bold="true" SkinID="FieldText"></asp:Label>:
                                                                                                                <asp:Label ID="lblUserVal" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td width="10%" align="left">
                                                                                                                &nbsp;&nbsp;<asp:Label ID="lblPostedOn" runat="server" Font-Bold="true" SkinID="FieldText"></asp:Label>
                                                                                                                <asp:Label ID="lblPostedVal" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                                &nbsp;<asp:Label ID="lblTimeZone" runat="server" SkinID="FieldText"></asp:Label>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </ItemTemplate>
                                                                                                    <FooterTemplate>
                                                                                                    </FooterTemplate>
                                                                                                </asp:Repeater>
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
                    </asp:Panel>
                    <tr>
                        <td>
                            <table width="100%" cellpadding="0" cellspacing="1" border="0">
                                <tr>
                                    <td>
                                        <asp:LinkButton ID="lnkDownloadText" runat="server" SkinID="SubMenu" OnClientClick="OpenNewWindow();"></asp:LinkButton>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <tr style="height: 100px;">
        <td>
        </td>
    </tr>
    <asp:HiddenField ID="hinhArticleID" runat="server" />
    <asp:HiddenField ID="hinhUserName" runat="server" />
    <asp:HiddenField ID="hinhArticleIDSelected" runat="server" />
    <asp:HiddenField ID="hinhAuthorSelected" runat="server" />
    <asp:HiddenField ID="hinhTopic" runat="server" />
    <asp:HiddenField ID="hinhRepliedText" runat="server" />
    <asp:HiddenField ID="hinhAuthor" runat="server" />
</asp:Content>

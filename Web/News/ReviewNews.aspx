<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="ReviewNews.aspx.cs" Inherits="Acceliant.News.ReviewNews" %>
<asp:Content ID="CreateArticleContent" ContentPlaceHolderID="cphAdmin" runat="server">
<script language="javascript" type="text/javascript">
    function BreakitUp() {
        var errorMessage = document.getElementById('<%=hinhArticleBodyErrMsg.ClientID%>').value.split('|');
        var objArticleBody = document.getElementById('<%=txtArticleBody.ClientID%>');
        var objlblMessage = document.getElementById('<%=lblMessage.ClientID%>');
        lblMessage
        //var FormLimit      = 65536;
        var FormLimit = 4000;
        var TempDesc = new String;
        TempDesc = objArticleBody.value;
        var browserName = navigator.appName;
        if (browserName == "Netscape") {
            k = DnEvents.which;
            m = DnEvents.target.name;
        } else {

            k = window.event.keyCode;
            m = window.event.srcElement.name;
        }
        if ((k >= 48 && k <= 90) || (k >= 96 && k <= 123) || (k >= 186 && k <= 222)) {
            if (TempDesc.length > FormLimit) {
                //Modified by manju p for localization on 10th feb, 2011
                var msg;
                var arr = new Array();
                arr[0] = FormLimit;
                objlblMessage.value = errorMessage[1];
                //alert("The body of the article cannot exceed 64K"); 
                objArticleBody.value = TempDesc.substring(0, FormLimit);
                return false;
            }
        }
    }
    function ClientValidationHeadLine(val, args) {
        var errorMessage = document.getElementById('<%=hinhHeadLineErrMsg.ClientID%>').value.split('|');
        var objHeadLine = document.getElementById('<%=txtHeadLine.ClientID%>');
        var Index = -1;
        var HeadLine = args.Value;
        if (HeadLine.length == 0)
            Index = 0;
        else if (HeadLine.length>75)
            Index = 1;
        if (Index == -1) {
            args.IsValid = true;
            objHeadLine.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage[Index];
            objHeadLine.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }
    function ClientValidationArticleBody(val, args) {
        var errorMessage = document.getElementById('<%=hinhArticleBodyErrMsg.ClientID%>').value.split('|');
        var objArticleBody = document.getElementById('<%=txtArticleBody.ClientID%>');
        var Index = -1;
        var ArticleBody = args.Value;
        if (ArticleBody.length == 0)
            Index = 0;
        else if (ArticleBody.length > 4000)
            Index = 1;
        if (Index == -1) {
            args.IsValid = true;
            objArticleBody.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage[Index];
            objArticleBody.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }
</script>
    <table width="100%" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td valign="top">
                <table align="center" width="97%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td style="width: 80%" valign="bottom">
                                        &nbsp;&nbsp;<asp:Label ID="lblCreateArticleHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="right" style="width: 19%">
                            <asp:Label ID="lblMsgMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                    <tr style="height:10px;">
                    <td>
                    </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:ValidationSummary ID="vsumCreateArticle" runat="server" CssClass="mandatory" />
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
                                        <table style="width: 60%" cellspacing="0" cellpadding="0" border="0">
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
                                                                                    <td style="height: 5px;">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 1%">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 20%">
                                                                                        <asp:Label ID="lblHeadLine" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 70%">
                                                                                        <asp:TextBox ID="txtHeadLine" runat="server" Width="400px" MaxLength="75"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhHeadLineErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td style="width: 9%" align="left" valign="middle">
                                                                                        <asp:CustomValidator ID="vcstHeadLine" runat="server" ClientValidationFunction="ClientValidationHeadLine"
                                                                                            ControlToValidate="txtHeadLine" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 1%">
                                                                                        &#160;
                                                                                    </td>
                                                                                    <td style="width: 20%">
                                                                                        <asp:label id="lblSubmittedBy" style="display: none;" runat="server" cssclass="PageText"></asp:label>
                                                                                    </td>
                                                                                    <td style="width: 70%">
                                                                                        <asp:label id="lblSubmittedUser"  runat="server" cssclass="PageText"></asp:label>
                                                                                    </td>
                                                                                    <td style="width: 9%">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <tr>
                                                                                    <td style="width: 1%">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 20%">
                                                                                        <asp:Label ID="lblArticleBody" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 70%">
                                                                                        <asp:TextBox ID="txtArticleBody" runat="server" Rows="5" TextMode="MultiLine" Width="400px"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhArticleBodyErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td valign="middle" align="left" style="width: 9%">
                                                                                        <asp:CustomValidator ID="vcstArticleBody" runat="server" ClientValidationFunction="ClientValidationArticleBody"
                                                                                            ControlToValidate="txtArticleBody" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="height: 5px;">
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
                                <tr style="height: 10px;" valign="top">
                                    <td>
                                    </td>
                                </tr>
                                <tr style="height: 20px;" valign="top">
                                    <td valign="top" align="left">
                                        <table width="10%" cellpadding="2" cellspacing="0" border="0">
                                            <tr valign="top">
                                                <td valign="top">
                                                    <asp:Button ID="cmdSubmit" runat="server" OnClick="cmdSubmit_Click" />
                                                </td>
                                                <td valign="top">
                                                    <asp:Button ID="cmdSaveAsDraft" runat="server" OnClick="cmdSaveAsDraft_Click" />
                                                </td>
                                                <td>
                                                    <asp:button id="cmdDelete" runat="server" onclick="cmdDelete_Click" causesvalidation="False" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="False" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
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
    </table>
</asp:Content>

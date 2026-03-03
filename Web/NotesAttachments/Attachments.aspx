<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Attachments.aspx.cs" Inherits="Acceliant.NotesAttachments.Attachments" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title></title>
 </head>
 <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            /*dialogue box center align code*/
            jQuery.fn.center = function () {

                this.css("position", "absolute");
                this.css("top", Math.max(0, (($(window).height() - $(this).outerHeight()) / 2) + $(window).scrollTop()) + "px");
                this.css("left", Math.max(0, (($(window).width() - $(this).outerWidth()) / 2) + $(window).scrollLeft()) + "px");
                return this;
            }
            $(".dyn-color").css("background-color", "<%=strColor%>");
            $(".dyn-fore-color").css("color", "<%=strColor%>");
        });
    </script>
    <script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
<script type="text/javascript" language="javascript">
    function fnCancel() {
        ClosePopup();
    }
    function ClientValidationReason(val, args) {
        var errorMessage = document.getElementById('hinhErrMsg').value.split('|');
        var objReason = document.getElementById('txtResonValue');
        var Index = -1;
        var Reason = args.Value;
        if (Reason.length == 0) {
            Index = 0;
            val.errormessage = errorMessage[0];
            objReason.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        else if (Reason.length > 1000) {
            Index = 1;
            val.errormessage = errorMessage[1];
            objReason.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        return;
    }
    function SetAttachImage(imgNotesID, NotesCount) {
        if (NotesCount > 0)
            window.parent.document.getElementById("img" + imgNotesID).style.visibility = "visible";
        else
            window.parent.document.getElementById("img" + imgNotesID).style.visibility = "hidden";
    }
    function SetSectionAttachImage(NotesCount) {
        if (NotesCount > 0)
            window.parent.document.getElementById("cphMain_cphPageContent_imbAttachments").src = "../images/secattach.png";
        else
            window.parent.document.getElementById("cphMain_cphPageContent_imbAttachments").src = "../images/secnoattach.png";
    }
    function DeleteConfirmation() {
        var result = confirm("<%=strAttachmentMsg%>");
         return result;
     }
</script>

<body>
    <form id="frmAttachments" runat="server">
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="tdnowrap" valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>&nbsp;
                                        <asp:Label ID="lblSubjectID" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label><asp:Label
                                            ID="lblSubjectIDVal" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        &nbsp;<asp:Label ID="lblInitials" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label><asp:Label
                                            ID="lblInitailsVal" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                        <asp:ValidationSummary ID="vsumMessage" runat="server" CssClass="mandatory" />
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
            <td colspan="4">
                <table width="100%" cellpadding="2" cellspacing="1" align="center">
                    <tr>
                        <td class="tdnowrap">
                            <asp:GridView ID="dbgAttachmentsList" runat="server" Width="100%" OnRowDataBound="dbgAttachmentsList_RowDataBound"
                                ShowHeaderWhenEmpty="True" SkinID="RegularGridView" OnRowCommand="dbgAttachmentsList_RowCommand">
                                <Columns>
                                    <asp:TemplateField SortExpression="LOGINID">
                                        <HeaderTemplate>
                                            <table cellspacing="1">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblUserName" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblLoginID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="TIMESTAMP">
                                        <HeaderTemplate>
                                            <table cellspacing="1">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblDateTime" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="25%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="1">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFile" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblFileName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="18%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="1">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblDownLoad" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HyperLink ID="lnkViewDownloads" runat="server" SkinID="GridLink"></asp:HyperLink>
                                            <asp:HiddenField ID="hinhFileNamewithPath" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="1">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblDesc" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescription" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="30%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        &#160;
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgDelete" runat="server" ImageAlign="Left" CommandName="DeleteAttachment" CommandArgument='<%# Eval("ATTACHMENTID")%>'  CausesValidation="False" OnClientClick="return DeleteConfirmation();"/>
                                            <asp:HiddenField ID="hinhAttachmentId" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="4%" />
                                    </asp:TemplateField>  
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <asp:Panel ID="pnlAttachments" runat="server">
            <tr>
                <td>
                    <table style="width: 100%;" align="center" cellpadding="2" cellspacing="0" border="0">
                        <tr>
                            <td>
                                <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="tdnowrap" style="width: 100%" align="left">
                                            <table style="width: 70%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td class="box_header">
                                                        <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                            <tr>
                                                                <td style="width: 85%">
                                                                    <asp:Label ID="lblResonHeading" SkinID="DashboardText" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <table class="userdetails_content" style="width: 100%; height: 75px" cellspacing="0"
                                                            cellpadding="0" border="0">
                                                            <tr class="dashboard_content">
                                                                <td class="tdnowrap">
                                                                    <table style="width: 100%" cellpadding="5" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td class="tdnowrap" width="100%" align="left">
                                                                                <asp:Label ID="lblFile" runat="server" SkinID="FieldText"></asp:Label>
                                                                                &nbsp;:&nbsp;<asp:FileUpload ID="fuFileUpload" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="tdnowrap" width="100%" align="left">
                                                                                <asp:TextBox ID="txtResonValue" runat="server" TextMode="MultiLine" Rows="5" Width="330px"></asp:TextBox>
                                                                                <asp:HiddenField ID="hinhErrMsg" runat="server" />
                                                                                <asp:CustomValidator ID="vcstReason" runat="server" ClientValidationFunction="ClientValidationReason"
                                                                                    ControlToValidate="txtResonValue" CssClass="mandatory" ValidateEmptyText="True"
                                                                                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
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
                    <table width="100%" cellpadding="2" cellspacing="1" border="0">
                        <tr>
                            <td>
                                <asp:Button ID="cmdSubmit" runat="server" CausesValidation="true" OnClick="cmdSubmit_Click" />                                
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </asp:Panel>
    </table>
       <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
       <asp:HiddenField ID="hinhVisitID" runat="server" /> 
       <asp:HiddenField ID="hinhSectionID" runat="server" />
       <asp:HiddenField ID="hinhFieldID" runat="server" />
       <asp:HiddenField ID="hinhRowID" runat="server" />
       <asp:HiddenField ID="hinhComments" runat="server" />      
       <asp:HiddenField ID="hinhDirPath" runat="server" /> 
       <asp:HiddenField ID="hinhDocID" runat="server" />
       <asp:HiddenField ID="hinhFileName" runat="server" />
    </form>
</body>
</html>

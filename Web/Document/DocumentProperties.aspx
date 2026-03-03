<%@ Page Title="" Language="C#" MasterPageFile="Document.Master" AutoEventWireup="true"
    CodeBehind="DocumentProperties.aspx.cs" Inherits="Acceliant.Documents.DocumentProperties" %>

<asp:Content ID="DocumentProperties" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function ValidateSearch(txtReportName, strMsgUserSearchNoSpecialChars) {
            var ctlReportName;
            var strMsg = strMsgUserSearchNoSpecialChars.split('|');
            ctlReportName = document.getElementById(txtReportName);
            return IsValidWildCardSearch(ctlReportName, strMsg[0]);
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
                                        &nbsp;&nbsp;<asp:Label ID="lblHeader" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="right" style="width: 19%">
                            &nbsp;
                        </td>
                    </tr>
                    <tr style="height:10px;">
                    <td>
                    </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:ValidationSummary ID="vsumCRFUpLoad" runat="server" CssClass="mandatory" />
                            </span>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td colspan="3" height="100px" valign="top">
                                        <table style="width: 60%" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 98%; height: 100px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblProperties" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                <table class="userdetails_content" style="width: 100%; height: 80px" cellspacing="0"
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
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td style="width: 30%; height: 25px" align="left">
                                                                                        <asp:Label ID="lblName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 1%">
                            
                                                                                    </td>
                                                                                    <td align="left">
                                                                                        <asp:TextBox ID="txtFileName" runat="server" Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td style="width: 1%">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td style="width: 30%; height: 25px" align="left">
                                                                                        <asp:Label ID="lblCurrentVersion" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 1%">
                            
                                                                                    </td>
                                                                                    <td align="left">
                                                                                       <asp:Label ID="lblDBCurrentVersion" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td style="width: 1%">
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td style="width: 30%; height: 25px" align="left">
                                                                                    <asp:Label ID="lblLastModified" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                                <td style="width: 1%">
                            
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:Label ID="lblDBLastModified" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                                <td style="width: 2%">
                                                                                </td>
                                                                                <td style="width: 2%">
                                                                                    &nbsp;
                                                                                </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td style="width: 1%">
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td style="width: 30%; height: 25px" align="left">
                                                                                    <asp:Label ID="lblModifiedBy" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                                <td style="width: 1%">
                            
                                                                                </td>
                                                                                <td align="left">
                                                                                     <asp:Label ID="lblDBModifiedBy" runat="server" SkinID="FieldText" ></asp:Label>
                                                                                </td>
                                                                                <td style="width: 2%">
                                                                                </td>
                                                                                <td style="width: 2%">
                                                                                    &nbsp;
                                                                                </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td style="width: 1%">
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td style="width: 30%; height: 25px" align="left">
                                                                                    <asp:Label ID="lblVersion" runat="server" SkinID="FieldText"></asp:Label>&nbsp;
                                                                                </td>
                                                                                <td style="width: 1%">
                           
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:Label ID="lblCreatedOnDetails" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                                <td style="width: 2%">
                                                                                </td>
                                                                                <td style="width: 2%">
                                                                                    &nbsp;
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
                                                   <asp:Button ID="cmdSaveChanges" runat="server" CausesValidation="False" OnClick="cmdSaveChanges_Click" />
                                                </td>
                                                <td valign="top">
                                                    <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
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

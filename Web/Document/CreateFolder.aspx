<%@ Page Title="" Language="C#" MasterPageFile="Document.Master" AutoEventWireup="true"
    CodeBehind="CreateFolder.aspx.cs" Inherits="Acceliant.Documents.CreateFolder" %>

<asp:Content ID="CreateFolder" ContentPlaceHolderID="cphAdmin" runat="server">
    <script src='../Scripts/Common.js' language="javascript" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        function ClientValidationCreateFolder(val, args) {
            var errorMessage = document.getElementById('<%=hinhErrorMesg.ClientID%>').value.split('|');
            var objFolderName = document.getElementById('<%=txtFolderName.ClientID%>');
            var Index = -1;
            var Folder = args.Value;
            if (Folder.length == 0)
                Index = 0;
            else if (Folder.length > 30)
                Index = 1;
            else if (!SpecialCharacterValidation(Folder))
                Index = 2;
            if (Index == -1) {
                args.IsValid = true;
                objFolderName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objFolderName.className = 'ValidtionStyle';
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
                                        &nbsp;&nbsp;<asp:Label ID="lblHeader" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                <asp:ValidationSummary ID="vsumCreateFolder" runat="server" CssClass="mandatory" />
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
                                                                            <asp:Label ID="lblCreateFolderIn" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                                    <td style="width: 25%; height: 25px" align="left">
                                                                                        <asp:label id="lblName" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td style="width: 1%" class="PageText">
                                                                                    </td>
                                                                                    <td align="left">
                                                                                        <asp:textbox id="txtFolderName" runat="server" width="200px" causesvalidation="True"></asp:textbox>
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        <asp:customvalidator id="vcstFolderName" runat="server" clientvalidationfunction="ClientValidationCreateFolder"
                                                                                            controltovalidate="txtFolderName" cssclass="mandatory" validateemptytext="True"
                                                                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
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
                                                    <asp:button id="cmdCreate" runat="server" onclick="cmdCreate_Click" />
                                                </td>
                                                <td valign="top">
                                                    <asp:button id="cmdCancel" runat="server" causesvalidation="False" onclick="cmdCancel_Click" />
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
    <asp:HiddenField ID="hinhErrorMesg" runat="server" />
</asp:Content>

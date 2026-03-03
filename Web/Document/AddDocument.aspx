<%@ Page Title="" Language="C#" MasterPageFile="Document.Master" AutoEventWireup="true"
    CodeBehind="AddDocument.aspx.cs" Inherits="Acceliant.Documents.AddDocument" %>

<asp:Content ID="AddDocument" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function ClientValidationDescription(val, args) {
            var errorMessage = document.getElementById('<%=hinhErrorMesgForDesc.ClientID%>').value.split('|');
            var objFolderName = document.getElementById('<%=txtDescription.ClientID%>');
            var Index = -1;
            var Folder = args.Value;
            if (Folder.length == 0)
                Index = 0;
            else if (Folder.length > 150)
                Index = 1;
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

        function ClientValidationFileName(val, args) {
            var errorMessage = document.getElementById('<%=hinhErrorMesgForFile.ClientID%>').value.split('|');
            var objFileName = document.getElementById('<%=fuGlobalFile.ClientID%>');
            var FileName = args.Value;
            var Index = -1;
            if (FileName.length == 0)
                Index = 0;
            else if (FileName.length > 250)
                Index = 1;

            if (Index == -1) {
                args.IsValid = true;
                objFileName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objFileName.className = 'ValidtionStyle';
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
                                                                            <asp:Label ID="lblImportDocument" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                                            <span class="mandatory">*</span>
                                                                                        </td>
                                                                                        <td style="width: 25%; height: 35px" align="left">
                                                                                            <asp:Label ID="lblName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        </td>
                                                                                        <td style="width: 1%" class="PageText">
                            
                                                                                        </td>
                                                                                        <td align="left">
                                                                                           <asp:FileUpload ID="fuGlobalFile" runat="server" Width="290px" />
                                                                                        </td>
                                                                                        <td style="width: 2%">
                                                                                            <asp:CustomValidator ID="vcstFileName" runat="server" ClientValidationFunction="ClientValidationFileName"
                                                                                                ControlToValidate="fuGlobalFile" CssClass="mandatory" ValidateEmptyText="True"
                                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                        </td>
                                                                                        <td style="width: 2%">
                                                                                            &nbsp;
                                                                                        </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td style="width: 1%">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 25%; height: 35px" align="left">
                                                                                        <asp:Label ID="lblDescription" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 1%" class="PageText">
                           
                                                                                    </td>
                                                                                    <td align="left">
                                                                                          <asp:TextBox ID="txtDescription" runat="server" Width="300px" Height="90px" TextMode="MultiLine"></asp:TextBox>
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        <asp:CustomValidator ID="vcstImport" runat="server" ClientValidationFunction="ClientValidationDescription"
                                                                                            ControlToValidate="txtDescription" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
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
                                                   <asp:Button ID="cmdImport" runat="server" OnClick="cmdImport_Click" />
                                                </td>
                                                <td valign="top">
                                                   <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td style="height: 10px">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhErrorMesgForFile" runat="server" />
    <asp:HiddenField ID="hinhErrorMesgForDesc" runat="server" />
</asp:Content>

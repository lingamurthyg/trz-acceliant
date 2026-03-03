<%@ Page Title="" Language="C#" MasterPageFile="TrialManagement.Master" AutoEventWireup="true" CodeBehind="SDTMImport.aspx.cs" Inherits="TrialManagement.SDTMImport" %>

<asp:Content ID="SDTMImportContent" ContentPlaceHolderID="cphTrialManagement" runat="server">
    <script type="text/javascript" language="javascript">
        function ClientValidationPhoto(val, args) {
        
             var errorMessage = document.getElementById('<%=hinFileErrMsg.ClientID%>').value.split('|');
            var objFuPicture = document.getElementById('<%=fuReportFile.ClientID%>');
            var picture = objFuPicture.value.toLowerCase();
            var Index = -1;
            if (picture.length == 0) {
                Index = 1;
            }
            else if (picture.length != 0) {
                var sFileExt = picture.substring(picture.lastIndexOf('.') + 1).toLowerCase();
                if ((sFileExt != 'xls') && (sFileExt != 'xsl') && (sFileExt != '.xsd')) {
                    Index = 0;
                }
            }
            if (Index == -1) {
                args.IsValid = true;
                objFuPicture.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objFuPicture.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
    </script>
    <table width="99%" cellpadding="0" cellspacing="10" border="0">
        <tr style="height: 28px;" valign="middle">
            <td colspan="8" style="width: 1163px">
                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                    <tr>
                        <td></td>
                        <td class="pageImage dyn-color" style="width: 1%">
                            <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                        </td>
                        <td valign="middle" align="left" style="width: 50%">
                            <asp:Label ID="lblTitle" runat="server" Text="Import SDTM Specs and Control Terminology" SkinID="HeaderText"></asp:Label>
                        </td>
                        <td valign="middle" align="right" style="width: 50%">
                            <asp:Label ID="lblMandatory" runat="server" SkinID="MandatoryText"></asp:Label>&nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="8" style="height: 20px; width: 1163px;" valign="top">

                <table width="100%" cellpadding="0" border="0">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="mandatoryText" colspan="8">
                                        <span>
                                            <asp:ValidationSummary ID="vsumGroups" runat="server" SkinID="Mandatory" ForeColor="Red" />
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="mandatoryText">
                                        <asp:Label ID="lblStatusMsg" runat="server" Font-Bold="true" SkinID="Mandatory" ForeColor="Red"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>

            </td>
        </tr>
        <tr>
            <td colspan="2" style="height: 150px;" valign="top">
                <table cellpadding="0" cellspacing="0" style="width: 33%">
                    <tr>
                        <td class="box_header" style="width: 10%">
                            <table cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 1%;"></td>
                                    <td style="width: 526px">
                                        <asp:Label ID="lblSDTMImport" SkinID="DashboardText" runat="server" Text="SDTM Import SPEC"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 1px"></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <table class="userdetails_content" cellpadding="0" cellspacing="0" border="0" style="width: 33%">
                    <tr class="dashboard_content">
                        <td style="width: 1%"></td>
                        <td style="width: 25%; height: 25px">
                            <asp:Label ID="lblFileLocation" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        
                        <td>
                            <asp:FileUpload ID="fuReportFile" runat="server"  Width="400px" />
                            <asp:HiddenField ID="hinFileErrMsg" runat="server" />
                        </td>
                        <td style="width: 2%">
                            <asp:CustomValidator ID="vcstImpFileName" runat="server" ClientValidationFunction="ClientValidationPhoto"
                                ControlToValidate="fuReportFile" CssClass="mandatory" ValidateEmptyText="True"
                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                        </td>

                    </tr>
                    <tr>
                         <td style="width: 1%">&nbsp;</td>
                        <td style="width: 1%">&nbsp;</td>
                        <td style="width: 1%">&nbsp;</td>
                        <td style="width: 1%">&nbsp;</td>
                        
                    </tr>
                        
                            <tr>
                                <td style="width: 1%">&nbsp;</td> 
                               

                                <td><asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" Text="Import" CausesValidation="true" />  </td>
                                    
                                <td ><asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" Text="Cancel" CausesValidation="false" /></td>
                                <td style="width: 1%"></td> 

                              

                            </tr>

                        
                   
                </table>

            </td>
        </tr>

    </table>
</asp:Content>

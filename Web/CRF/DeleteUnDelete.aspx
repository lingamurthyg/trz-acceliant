<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DeleteUnDelete.aspx.cs" Inherits="Acceliant.CRF.DeleteUnDelete" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
    <script type="text/javascript" language="javascript">
        function ClientValidationReason(val, args) {
            var errorMessage = document.getElementById('hinhErrMsg').value.split('|');
            var objReason = document.getElementById('txtResonValue');
            var objComment = args.Value;
            var Index = -1;
            if (objComment.length == 0)
                Index = 0;
            else if (objComment.length > 150)
                Index = 1;
            if (Index == -1) {
                args.IsValid = true;
                objReason.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objReason.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }       
    </script>
</head>
<body>
<form id="hfrmDeleteUnDelete" runat="server">
<table width="100%" cellpadding="0" cellspacing="0" class="TableBorder" style="height: 200px">
        <tr>
            <td class="RightTableHeaderTop" valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 28px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);"
                        valign="middle">
                        <td>
                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td valign="middle" align="left" class="ImageColumnWidth">
                                        &nbsp;&nbsp;<img style="vertical-align: bottom" alt="" height="22px" src="../Images/lnb_subjdetails.png" />
                                    </td>
                                    <td valign="middle" align="left" width="98%">
                                        &nbsp;&nbsp; <asp:Label ID="lblHeading" runat="server" SkinID="HeaderText"></asp:Label>
                                        &nbsp;&nbsp;|
                                        <asp:Label ID="lblSubjectID" runat="server" SkinID="HeaderText"></asp:Label> : <asp:Label ID="lblSubjectIDVal" runat="server" SkinID="HeaderText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="background-color: white" height="10px" valign="top">
                            <table width="100%" cellpadding="5" border="0">
                                <tr>
                                    <td style="width: 50%" valign="top">
                                        <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td>
                                                    <asp:ValidationSummary ID="vsumMessage" runat="server" class="mandatoryText" />
                                                    <asp:Label ID="lblStatusMsg" runat="server" SkinID="Mandatory"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="background-color: white" valign="top">
                            <table width="100%" cellpadding="5" border="0">
                                <tr>
                                    <td style="width: 50%" valign="top">
                                        <table width="20%" cellpadding="0" cellspacing="0" border="0" class="TableBorder">
                                            <tr class="ContentHeader">
                                                <td class="PageText" width="38%" align="left">
                                                    <b>
                                                        <asp:Label ID="lblResonHeading" runat="server" SkinID="Legend"></asp:Label></b>
                                                </td>
                                                <td style="width: 2%">
                                                    <img src="../Images/info.png" alt="" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>                                                            
                                                            <td width="20%">
                                                                <asp:TextBox ID="txtResonValue" runat="server" TextMode="MultiLine" Rows="5" 
                                                                    Width="279px"></asp:TextBox>
                                                            </td>
                                                            <td height="1px">
                                                            <asp:CustomValidator ID="vcstReason" runat="server" 
                                                            ClientValidationFunction="ClientValidationReason" 
                                                            ControlToValidate="txtResonValue" CssClass="mandatory" 
                                                            Text="&lt;img src='../Images/Alert.png' style='height:15px;width:15px'" 
                                                            ValidateEmptyText="True"></asp:CustomValidator>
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
                    <table width="98%" cellpadding="5" cellspacing="0" border="0">     
                    <tr>
                    <td>                    
                        <asp:Button ID="cmdDelete" runat="server" onclick="cmdDelete_Click" />
                        <asp:Button ID="cmdUnDelete" runat="server" onclick="cmdUnDelete_Click" />
                        <asp:Button ID="cmdCancel" runat="server" onclick="cmdCancel_Click" />
                    </td>
                    </tr>
                    </table>

                    </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
<asp:HiddenField ID="hinhCRFObjectID" runat="server" />
<asp:HiddenField ID="hinhSubjectID" runat="server" />
<asp:HiddenField ID="hinhScreeningID" runat="server" />
<asp:HiddenField ID="hinhSiteType" runat="server" />
<asp:HiddenField ID="hinhErrMsg" runat="server" />
</form>
</body>
</html>

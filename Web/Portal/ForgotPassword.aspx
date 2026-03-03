<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs"
    Inherits="Acceliant.Portal.ForgotPassword" ViewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/ctlLoginTopMenu.ascx" TagName="LoginTopMenu" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/ctlLoginFooter.ascx" TagName="LoginFooter" TagPrefix="uc2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script src='../Scripts/Common.js' language="javascript" type="text/javascript"> </script>
</head>
<script language="javascript" type="text/javascript">
    var errorMsgSplChr = '<%=strSpecialCharactersNotAllowed%>';
    function ClientValidationForgotPassword() {
        var objUserName = document.getElementById('<%=txtUserName.ClientID%>');
        var objClientCode = document.getElementById('<%=txtClientCode.ClientID%>');  
        var UserName = objUserName.value;
        if (UserName.length != 0) {                    
            objUserName.className = 'textBox';
            if (!FieldValidationForSpecialCharacters(UserName)) {
                objUserName.value = "";
                objClientCode.value = "";
                objUserName.focus();
                alert(errorMsgSplChr);
                return false;
            }
        }
        else {
            alert('<%=strAlertUserNameEmpty%>');
            objUserName.className = 'ValidtionStyle';
            objUserName.focus();
            objClientCode.value = "";
            return false;
        }

    //ClientCode Validation   
      
        var ClientCode = objClientCode.value;      
        if (ClientCode.length != 0) {            
            objClientCode.className = 'textBox';
            if (!FieldValidationForSpecialCharacters(ClientCode)) {
                objClientCode.value = "";
                objClientCode.focus();
                alert(errorMsgSplChr);
                return false;
            }           
            var encryptedClientCode = encryptValue(ClientCode);
            document.getElementById('<%=txtClientCode.ClientID%>').value = encryptedClientCode;
        }
        else {
            alert('<%=strAlertClientCodeEmpty%>');
            objClientCode.focus();
            objClientCode.className = 'ValidtionStyle';            
           return false;
        }        
    }
</script>
<body style="margin-left: 0px; margin-top: 0px; margin-right: 0px; margin-bottom: 0px;background-image:url('../Images/loginbackground.png')">
    <form id="frmForgotPassword" name="frmForgotPassword" runat="server">
    <table style="width: 100%" cellspacing="0" cellpadding="0" align="center" border="0">
        <tr>
            <td colspan="5">
                <uc1:LoginTopMenu ID="LoginTopMenu1" runat="server" />
            </td>
        </tr>
        <tr style="height: 50px">
            <td colspan="5">
                &#160;
            </td>
        </tr>
        
        <tr style="width: 80%; height: 20px;">
            <td>
                <table style="width:30%" cellpadding="0" cellspacing="0" border="0" align="center">
                    <tr>
                        <td colspan="5">
                            <asp:Label ID="lblMsgMandatory" runat="server" Visible="False" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                    <tr align="left">
                        <td style="height:20px" colspan="5">
                            <asp:ValidationSummary ID="vsumForgot" runat="server" CssClass="mandatory" />
                        </td>
                    </tr>
                    <tr>
                        <td class="box_header" colspan="5">
                            <asp:Label ID="lblForgotPassword" runat="server" SkinID="DashboardText"></asp:Label>
                        </td>
                    </tr>
                    <tr style="height:3px"><td colspan="5"></td></tr>
                    <tr class="dashboard_content">
                        <td style="height: 20px" colspan="5">
                            &#160;
                        </td>
                    </tr>
                    <tr class="dashboard_content">
                        <td style="width: 2%">
                            &nbsp;
                        </td>
                        <td style="width:45%;height:32px" class="tdnowrap">
                            <asp:Label ID="lblUserName" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 2%" >
                            &#160;
                        </td>
                        <td style="width: 60%" align="left">
                            <asp:TextBox ID="txtUserName" runat="server"></asp:TextBox>
                        </td>
                        <td style="width: 2%">
                          <%--  <asp:CustomValidator ID="vcstLoginName" runat="server" ClientValidationFunction="ClientValidationUserName"
                                ControlToValidate="txtUserName" CssClass="mandatory" ValidateEmptyText="True"
                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>--%>
                        </td>
                    </tr>
                    <tr class="dashboard_content">
                        <td style="width: 2%">
                            &nbsp;
                        </td>
                        <td style="width:45%;height:32px" class="tdnowrap">
                            <asp:Label ID="lblClientCode" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 2%" >
                            &#160;
                        </td>
                        <td style="width: 60%" align="left">
                            <asp:TextBox ID="txtClientCode" runat="server" TextMode="Password"></asp:TextBox>
                        </td>
                        <td style="width: 2%">
                         <%--   <asp:CustomValidator ID="vcstClientCode" runat="server" ClientValidationFunction="ClientValidationClientCode"
                                ControlToValidate="txtClientCode" CssClass="mandatory" ValidateEmptyText="True"></asp:CustomValidator>--%>
                        </td>
                    </tr>
                    <tr style="height:10px" class="dashboard_content">
                        <td colspan="5">&#160;</td>
                    </tr>
                    <tr class="dashboard_content" style="height:50px" valign="middle">
                    <td></td>
                     <td colspan="4">
                         <asp:Button ID="cmdSubmit" runat="server" SkinID="LoginButton" 
                             onclick="cmdSubmit_Click" />
                         <asp:Button ID="cmdCancel" runat="server" SkinID="LoginButton" 
                             CausesValidation="False" onclick="cmdCancel_Click" />
                         </td>
                    
                    </tr>
                    <tr style="height:10px" class="dashboard_content">
                        <td colspan="5">&#160;</td>
                    </tr>
                     <tr>
                        <td colspan="5">
                         <table style="width:100%" cellpadding="0" cellspacing="0" border="0">
                         <tr>
                         <td class="box_footer">&#160;</td>
                         </tr>
                         </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height:200px">
        <td>&#160;</td>
        </tr>
        <tr>
            <td colspan="4">
                <uc2:LoginFooter ID="LoginFooter1" runat="server" />
            </td>
        </tr>
    </table>
    </form>
</body>
</html>

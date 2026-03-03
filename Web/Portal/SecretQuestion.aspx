<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SecretQuestion.aspx.cs"
    Inherits="Acceliant.Portal.SecretQuestion" %>

<%@ Register Src="~/UserControls/ctlLoginTopMenu.ascx" TagName="LoginTopMenu" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/ctlLoginFooter.ascx" TagName="LoginFooter" TagPrefix="uc2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="../Scripts/jquery.min.js" type="text/javascript"></script>
   <script src='../Scripts/Common.js' language="javascript" type="text/javascript"></script>
</head>
<script language="javascript" type="text/javascript">
    var specialCharNotAllowed = '<%=strSpecialCharactersNotAllowed%>';
    function ClientValidationSecretQuestion1(val, args) {
        var objSecretAnswer1 = document.getElementById('<%=txtSecretAnswer1.ClientID%>');
        var objAnswer1 = args.Value;       
        if (objAnswer1.length != 0) {
            if (!SpecialCharacterValidation(objAnswer1)) {
                document.getElementById('<%=txtSecretAnswer1.ClientID%>').value = "";
                alert(specialCharNotAllowed);
                return;
            }
            Index = 0;
            args.IsValid = true;
            objSecretAnswer1.className = 'textBox';
        }
        else {
            val.errormessage = '<%=strAlertEnterSecretAnswer1%>';
            objSecretAnswer1.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }
    function ClientValidationSecretQuestion2(val, args) {
        var objSecretAnswer2 = document.getElementById('<%=txtSecretAnswer2.ClientID%>');
        var objAnswer2 = args.Value;
        if (objAnswer2.length != 0) {
            if (!SpecialCharacterValidation(objAnswer2)) {
                document.getElementById('<%=txtSecretAnswer2.ClientID%>').value = "";
                alert(specialCharNotAllowed);
                return;
            }
            Index = 0;
            args.IsValid = true;
            objSecretAnswer2.className = 'textBox';
        }
        else {            
            val.errormessage = '<%=strAlertEnterSecretAnswer2%>';
            objSecretAnswer2.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }
    function EncryptedValue() {
        try {            
            var objSecretAnswer1 = document.getElementById('<%=txtSecretAnswer1.ClientID%>').value;
            var objSecretAnswer2 = document.getElementById('<%=txtSecretAnswer2.ClientID%>').value;
            if (objSecretAnswer1 == "") {
                alert('<%=strAlertEnterSecretAnswer1%>');
                return false;
            }
            if (objSecretAnswer2 == "") {
                alert('<%=strAlertEnterSecretAnswer2%>');
                 return false;
            }
            var encryptedSecretAnswer1 = encryptValue(objSecretAnswer1);            
            document.getElementById('<%=txtSecretAnswer1.ClientID%>').value = "";
            document.getElementById('<%=hdnFldSecAnswer1.ClientID%>').value = encryptedSecretAnswer1;           
            var encryptedSecretAnswer2 = encryptValue(objSecretAnswer2);
            document.getElementById('<%=txtSecretAnswer2.ClientID%>').value = "";
            document.getElementById('<%=hdnFldSecAnswer2.ClientID%>').value = encryptedSecretAnswer2;
        }
        catch (err) { }
    }
</script>
<body style="margin-left: 0px; margin-top: 0px; margin-right: 0px; margin-bottom: 0px;background-image:url('../Images/loginbackground.png')">
    <form id="hfrmSecretQuestion" name="hfrmForgotPassword" runat="server">
    <table style="width: 100%" border="0" cellspacing="0" cellpadding="0" align="center">
        <tr>
            <td colspan="6">
                <uc1:LoginTopMenu ID="LoginTopMenu1" runat="server" />
            </td>
        </tr>
        <tr>
        <td>
        <table style="width:30%" cellpadding="0" cellspacing="0" border="0" align="center">
         <tr>
            <td class="mandatoryText" colspan="6">
                <asp:Label ID="lblErrorMessage" runat="server" Visible="False" SkinID="MandatoryText"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="height:20px" colspan="6">
                <asp:ValidationSummary ID="vsumSecret" runat="server" CssClass="mandatory"/>
            </td>
        </tr>
        <tr class="box_header">
            <td colspan="6">
                <asp:Label ID="lblForgotPassword" runat="server" SkinID="DashboardText"></asp:Label>
            </td>
           
        </tr>
        <tr style="height:3px"><td colspan="6"></td></tr>
        <tr class="dashboard_content">
          <td style="height: 20px" colspan="6">
             &#160;
          </td>
        </tr>
        <tr class="dashboard_content">
            <td>
                &nbsp;
            </td>
            <td style="width:35%;height:32px" class="tdnowrap">
               <asp:Label ID="lblUserName" runat="server" SkinID="FieldText"></asp:Label>
            </td>
            <td>
                &#160;
            </td>
            <td style="height:32px">
                <asp:TextBox ID="txtUserName" runat="server" ReadOnly="True" Width="122px"></asp:TextBox>
            </td>
            <td>
                &nbsp;
            </td>
            <td style="width: 2%">
                &nbsp;
            </td>
        </tr>
        <tr class="dashboard_content">
            <td style="width: 2%">
                &nbsp;
            </td>
            <td style="width: 35%;height:32px" class="tdnowrap">
                <asp:Label ID="lblSecretQuestion1" runat="server" SkinID="FieldText"></asp:Label>
            </td>
            <td>
               
            </td>
            <td style="height:32px">
                <asp:DropDownList ID="cboSecretQuestion1" runat="server" Height="19px" Width="129px" Enabled="False">
                </asp:DropDownList>
            </td>
            <td>
                &nbsp;
            </td>
            <td style="width: 2%">
                &nbsp;
            </td>
        </tr>
        <tr class="dashboard_content">
            <td style="width: 2%">
                &nbsp;
            </td>
            <td style="width: 35%;height:32px" class="tdnowrap">
                <asp:Label ID="lblSecretAnswer1" runat="server" SkinID="FieldText"></asp:Label>
            </td>
            <td>
                
            </td>
            <td>
               <asp:TextBox ID="txtSecretAnswer1" runat="server" MaxLength="20" Width="122px" ></asp:TextBox>
            </td>
            <td style="width: 2%">
                <asp:CustomValidator ID="vcstSecretAnswer1" runat="server" ClientValidationFunction="ClientValidationSecretQuestion1"
                    ControlToValidate="txtSecretAnswer1" CssClass="mandatory" ValidateEmptyText="True"
                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
            </td>
            <td style="width: 2%">
                &nbsp;
            </td>
        </tr>
        <tr class="dashboard_content">
            <td style="width: 2%">
                &nbsp;
            </td>
            <td style="height:32px;width: 35%" class="tdnowrap">
                <asp:Label ID="lblSecretQuestion2" runat="server" SkinID="FieldText"></asp:Label>
            </td>
            <td>
                
            </td>
            <td>
                <asp:DropDownList ID="cboSecretQuestion2" runat="server" Height="19px" Width="129px" Enabled="False">
                </asp:DropDownList>
            </td>
            <td style="width: 2%">
                &nbsp;
            </td>
            <td style="width: 2%">
                &nbsp;
            </td>
        </tr>
        <tr class="dashboard_content">
            <td style="width: 2%">
                &nbsp;
            </td>
            <td style="width: 35%;height:32" class="tdnowrap">
                <asp:Label ID="lblSecretAnswer2" runat="server" SkinID="FieldText"></asp:Label>
            </td>
            <td>
                
            </td>
            <td>
                <asp:TextBox ID="txtSecretAnswer2" runat="server" MaxLength="20"  Width="122px"></asp:TextBox>
            </td>
            <td style="width: 2%">
                <asp:CustomValidator ID="vcstSecretAnswer2" runat="server" ClientValidationFunction="ClientValidationSecretQuestion2"
                    ControlToValidate="txtSecretAnswer2" CssClass="mandatory" ValidateEmptyText="True"
                    Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
            </td>
            <td style="width: 2%">
                &nbsp;
            </td>
        </tr>
       
        <tr class="dashboard_content" style="height:50px" valign="middle">
        <td></td>
                     <td colspan="5">
                         <asp:Button ID="cmdSubmit" runat="server" SkinID="LoginButton" 
                             onclick="cmdSubmit_Click" />
                         <asp:Button ID="cmdCancel" runat="server" SkinID="LoginButton" 
                             CausesValidation="False" onclick="cmdCancel_Click" />
                         </td>
                    
        </tr>
         <tr class="dashboard_content"><td colspan="6">&#160;</td></tr>
        <tr>
                        <td colspan="6">
                         <table style="width:100%" cellpadding="0" cellspacing="0" border="0">
                         <tr>
                         <td class="box_footer">&#160;</td>
                         </tr>
                         </table>
                        </td>
        </tr>
        <tr style="height:130px">
            <td colspan="6">
                &#160;
            </td>
        </tr>
        
        </table>
        </td>
        </tr>
        <tr>
            <td colspan="6">
                <uc2:LoginFooter ID="LoginFooter1" runat="server" />
            </td>
        </tr>  
    </table>   
        <asp:HiddenField runat="server" ID="hdnFldSecAnswer1" />
        <asp:HiddenField runat="server" ID="hdnFldSecAnswer2" />
    </form>
</body>
</html>

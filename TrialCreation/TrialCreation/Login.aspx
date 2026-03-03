<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="TrialCreation.Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script language="javascript" type="text/javascript">
        function ValidateLogin(ErrMsg) 
        {
            var errorMessage = ErrMsg.split('|');
            if (document.getElementById('txtLoginID').value == "") {
                alert(errorMessage[0]);
                return false;
            }
            else if (document.getElementById('txtPassword').value == "") {
                alert(errorMessage[1]);
                return false;
            }           
        }
</script>
</head>
<body style="margin-top:0px; margin-bottom: 0px; margin-left: 0px; margin-right: 0px">
    <form id="frmLogin" runat="server">
    <table style="height:500px; width: 84%;" border="0" cellspacing="0" 
        cellpadding="0">          
        <tr>
            <td>
                <table width="100%" border="0" cellspacing="0" cellpadding="5">                    
                    <tr>
                        <td colspan="2" style="background-color: white;height:20px" valign="top">
                            <table width="100%" cellpadding="0" border="0">
                                <tr>
                                    <td style="width: 50%" valign="top">
                                        <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                            <tr align="center">
                                            <td width="35%"></td>                                            
                                            <td class="mandatoryText" align="left">
                                                <asp:ValidationSummary ID="vsumGroups" runat="server" SkinID="Mandatory" 
                                                    DisplayMode="List"/>
                                                </td>
                                            </tr>
                                            <tr align="center">
                                            <td width="35%"></td>  
                                            <td class="mandatoryText">
                                                &nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" Font-Bold="true" SkinID="Mandatory"></asp:Label>
                                            </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>        
                    <tr align="center">
                        <td colspan="4" style="background-color: white; height: 150px" valign="top">
                            <table width="30%" cellpadding="10" border="0" >
                                <tr align="center">
                                    <td valign="top" class="style2">
                                        <table cellpadding="3" cellspacing="0" border="0" class="TableBorder">
                                            <tr class="ContentHeader">
                                                <td class="PageText" style="width: 38%" align="left">                                                    
                                                        <asp:Label ID="lblTrialName" runat="server" Font-Size="Large" SkinID="Legend"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 10px">
                                                </td>
                                            </tr>
                                            <asp:Panel ID="pnlMessage" runat="server">
                                                <tr>
                                                    <td class="mandatory">
                                                        <asp:Label ID="lblMessage" runat="server" SkinId="Mandatory"></asp:Label>
                                                    </td>
                                                </tr>
                                            </asp:Panel>
                                            <tr>
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width:1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width:35%" align="left" class="PageText">
                                                                <asp:Label ID="lblUserName" runat="server" Text="User Name"></asp:Label>
                                                            </td>
                                                            <td style="width:1%" align="left">
                                                                :
                                                            </td>
                                                            <td style="width:55%" align="left">
                                                                <asp:TextBox ID="txtLoginID" CssClass="TextBoxStyle" runat="server" MaxLength="100" Width="130px"></asp:TextBox>
                                                            </td>  
                                                            <td style="width:20%"></td>                                                      
                                                        </tr>                                                        
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width:1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width:35%" align="left" class="PageText">
                                                               <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label>
                                                            </td>
                                                            <td style="width:1%" align="left">
                                                                :
                                                            </td>
                                                            <td style="width:55%" align="left">
                                                                <asp:TextBox ID="txtPassword" runat="server" MaxLength="50" TextMode="Password" Width="130px"
                                                                UseSubmitBehavior="True"></asp:TextBox>                                                            
                                                           </td>  
                                                            <td style="width:20%"></td>                                                      
                                                        </tr>                                                        
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                            <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width:1%">                                                                
                                                            </td>
                                                            <td style="width:35%" align="left" class="PageText">                                                                
                                                            </td>
                                                            <td style="width:1%" align="left">
                                                            </td>
                                                            <td style="width:55%" align="left">
                                                                &nbsp;&nbsp;<asp:Button ID="cmdLoginIn" runat="server" Text="LogIn" 
                                                                    onclick="cmdLoginIn_Click" />
                                                            </td>  
                                                            <td style="width:20%"></td>                                                      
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
    </table>
    </form>
</body>
</html>

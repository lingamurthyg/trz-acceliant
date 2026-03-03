<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateTrial.aspx.cs" Inherits="TrialCreation.CreateTrial" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title></title>
    <script language="javascript" type="text/javascript">
    function ClientValidationUserName(val, args) {
        var errorMessage = document.getElementById('hinhUserNameErrMsg').value;
        var objUserName = document.getElementById('txtUserName');
        var Index = -1;
        var UserName = args.Value;
        if (UserName.length == 0) {
            Index = 0;
            val.errormessage = errorMessage;
            objUserName.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }        
        return;
    }
    function ClientValidationPassword(val, args) {
        var errorMessage = document.getElementById('hinhPasswordErrMsg').value;
        var objPassword = document.getElementById('txtpassword');
        var Index = -1;
        var Password = args.Value;
        if (Password.length == 0) {
            Index = 0;
            val.errormessage = errorMessage;
            objPassword.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        return;
    }
    function ClientValidationTrialName(val, args) {
        var errorMessage = document.getElementById('hinhTrialNameErrMsg').value;
        var objTrialName = document.getElementById('txtTrialName');
        var Index = -1;
        var TrialName = args.Value;
        if (TrialName.length == 0) {
            Index = 0;
            val.errormessage = errorMessage;
            objTrialName.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        return;
    }
    function ClientValidationPace(val, args) {
        var errorMessage = document.getElementById('hinhPaceServerErrMsg').value;
        var objPace = document.getElementById('txtPaceServer');
        var Index = -1;
        var Pace = args.Value;
        if (Pace.length == 0) {
            Index = 0;
            val.errormessage = errorMessage;
            objPace.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        return;
    }
    function ClientValidationQueue(val, args) {
        var errorMessage = document.getElementById('hinhQueueServerErrMsg').value;
        var objQueue = document.getElementById('txtQueueServer');
        var Index = -1;
        var Queue = args.Value;
        if (Queue.length == 0) {
            Index = 0;
            val.errormessage = errorMessage;
            objQueue.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        return;
    }
    function ClientValidationDataPath(val, args) {
        var errorMessage = document.getElementById('hinhAccDataPathErrMsg').value;
        var objDataPath = document.getElementById('txtAccDataPath');
        var Index = -1;
        var DataPath = args.Value;
        if (DataPath.length == 0) {
            Index = 0;
            val.errormessage = errorMessage;
            objDataPath.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        return;
    }
    function ClientValidationFolderPath(val, args) {
        var errorMessage = document.getElementById('hinhAccFolderPathErrMsg').value;
        var objFolderPath = document.getElementById('txtAccFolderPath');
        var Index = -1;
        var FolderPath = args.Value;
        if (FolderPath.length == 0) {
            Index = 0;
            val.errormessage = errorMessage;
            objFolderPath.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        return;
    }
    function ClientValidationPath(val, args) {
        var errorMessage = document.getElementById('hinhPathErrMsg').value;
        var objPath = document.getElementById('txtPath');
        var Index = -1;
        var Path = args.Value;
        if (Path.length == 0) {
            Index = 0;
            val.errormessage = errorMessage;
            objPath.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        return;
    }
    function ClientValidationInstance(val, args) {
        var errorMessage = document.getElementById('hinhInstanceErrMsg').value;
        var objInstance = document.getElementById('txtInstanceName');
        var Index = -1;
        var Instance = args.Value;
        if (Instance.length == 0) {
            Index = 0;
            val.errormessage = errorMessage;
            objInstance.className = 'ValidtionStyle';
            args.IsValid = false;
            return;
        }
        return;
    }

    </script>
</head>
<body>
    <form id="frmCreateTrial" runat="server">
    <table width="100%" border="0" cellpadding="0" cellspacing="0" class="TableBorder" style="height: 493px">
        <tr>
            <td class="RightTableHeaderTop" valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 28px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);" valign="middle">
                        <td colspan="2">
                            <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                <tr>                                    
                                    <td valign="middle" align="left" style="width:50%">
                                        <asp:Label ID="lblTitle" runat="server" SkinID="HeaderText"></asp:Label>
                                    </td>
                                    <td valign="middle" align="right" style="width:50%" >
                                        <asp:Label ID="lblMandatory" runat="server" SkinID="Mandatory"></asp:Label>&nbsp;&nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="height:5%">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="background-color: white;height:20px" valign="top">
                            <table width="100%" cellpadding="0" border="0">
                                <tr>
                                    <td style="width: 50%" valign="top">
                                        <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                            <tr >
                                            <td class="mandatoryText">
                                                <asp:ValidationSummary ID="vsumGroups" runat="server" SkinID="Mandatory"/>
                                                </td>
                                            </tr>
                                            <tr>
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
                    <tr>
                        <td colspan="4" style="background-color: white;height:150px" valign="top">
                            <table width="100%" cellpadding="10" border="0">
                                <tr align="center">
                                    <td style="width: 50%" valign="top">
                                        <table width="60%" cellpadding="3" cellspacing="0" border="0" class="TableBorder">
                                            <tr class="ContentHeader" >
                                                <td class="PageText" style="width:38%" align="left">
                                                    <b>
                                                        <asp:Label ID="lbllegend" runat="server" SkinId="Legend"></asp:Label></b>
                                                </td>                                                
                                            </tr>
                                            <tr>
                                                <td style="height:10px">
                                                </td>
                                            </tr>
                                            <asp:Panel ID="pnlOracle" runat="server" Visible="false">
                                            <tr class="FilterTableBgColor">
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width:1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width:35%" align="left" class="PageText">
                                                                <asp:Label ID="lblUserName" runat="server"></asp:Label>
                                                            </td>
                                                            <td style="width:1%" align="left">
                                                                :
                                                            </td>
                                                            <td style="width:55%" align="left">
                                                                <asp:TextBox ID="txtUserName" runat="server" Width="220px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhUserNameErrMsg" runat="server" />
                                                                <asp:CustomValidator ID="vcstUserName" runat="server" ClientValidationFunction="ClientValidationUserName"
                                                        ControlToValidate="txtUserName" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td>  
                                                            <td style="width:20%"></td>                                                      
                                                        </tr>
                                                        <tr>
                                                           <td style="width:1%"></td>
                                                            <td style="width:35%"></td>
                                                            <td style="width:1%"></td>
                                                            <td style="width:55%" align="left"><asp:Label ID="lblExample1" runat="server" SkinID="Mandatory"></asp:Label></td>
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr class="GridViewRowStyle">
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width:1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width:35%" align="left" class="PageText">
                                                                <asp:Label ID="lblPassword" runat="server"></asp:Label>
                                                            </td>
                                                            <td style="width:1%" align="left">
                                                                :
                                                            </td>
                                                            <td style="width:55%" align="left">
                                                                <asp:TextBox ID="txtpassword" runat="server" Width="220px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhPasswordErrMsg" runat="server" />
                                                                <asp:CustomValidator ID="vcstPassword" runat="server" ClientValidationFunction="ClientValidationPassword"
                                                        ControlToValidate="txtpassword" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td> 
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width:1%"></td>
                                                            <td style="width:35%"></td>
                                                            <td style="width:1%"></td>
                                                            <td style="width:55%" align="left"><asp:Label ID="lblExample2" runat="server" SkinID="Mandatory"></asp:Label></td>
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            </asp:Panel>
                                            <tr class="FilterTableBgColor">
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width:1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width:35%" align="left" class="PageText">
                                                                <asp:Label ID="lblTrialName" runat="server"></asp:Label>
                                                            </td>
                                                            <td style="width:1%" align="left">
                                                                :
                                                            </td>
                                                            <td style="width:55%" align="left">
                                                                <asp:TextBox ID="txtTrialName" runat="server" Width="220px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhTrialNameErrMsg" runat="server" />
                                                                <asp:CustomValidator ID="vcstTrialName" runat="server" ClientValidationFunction="ClientValidationTrialName"
                                                        ControlToValidate="txtTrialName" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td>
                                                            <td style="width:20%"></td>                                                  
                                                        </tr>
                                                        <tr>
                                                            <td style="height:5px">
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr class="GridViewRowStyle">
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0" >
                                                        <tr>
                                                            <td style="width:1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width:35%" align="left" class="PageText">
                                                                <asp:Label ID="lblPaceServer" runat="server"></asp:Label>
                                                            </td>
                                                            <td style="width:1%" align="left">
                                                                :
                                                            </td>
                                                            <td style="width:55%" align="left">
                                                                <asp:TextBox ID="txtPaceServer" runat="server" Width="220px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhPaceServerErrMsg" runat="server" />
                                                                <asp:CustomValidator ID="vcstPaceServer" runat="server" ClientValidationFunction="ClientValidationPace"
                                                        ControlToValidate="txtPaceServer" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td> 
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width:1%"></td>
                                                            <td style="width:35%"></td>
                                                            <td style="width:1%"></td>
                                                            <td style="width:55%" align="left"><asp:Label ID="lblExample3" runat="server" SkinID="Mandatory"></asp:Label></td>
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr class="FilterTableBgColor">
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width:1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width:35%" align="left" class="PageText">
                                                                <asp:Label ID="lblQueueServer" runat="server"></asp:Label>
                                                            </td>
                                                            <td style="width:1%" align="left">
                                                                :
                                                            </td>
                                                            <td style="width:55%" align="left">
                                                                <asp:TextBox ID="txtQueueServer" runat="server" Width="220px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhQueueServerErrMsg" runat="server" />
                                                                <asp:CustomValidator ID="vcstQueue" runat="server" ClientValidationFunction="ClientValidationQueue"
                                                        ControlToValidate="txtQueueServer" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td> 
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width:1%"></td>
                                                            <td style="width:35%"></td>
                                                            <td style="width:1%"></td>
                                                            <td style="width:55%" align="left"><asp:Label ID="lblExample4" runat="server" SkinID="Mandatory"></asp:Label></td>
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr class="GridViewRowStyle">
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width:1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width:35%" align="left" class="PageText">
                                                                <asp:Label ID="lblacceliantDataPath" runat="server"></asp:Label>
                                                            </td>
                                                            <td style="width:1%" align="left">
                                                                :
                                                            </td>
                                                            <td style="width:55%" align="left">
                                                                <asp:TextBox ID="txtAccDataPath" runat="server" Width="220px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhAccDataPathErrMsg" runat="server" />
                                                                <asp:CustomValidator ID="vcstAccDataPath" runat="server" ClientValidationFunction="ClientValidationDataPath"
                                                        ControlToValidate="txtAccDataPath" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td> 
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width:1%"></td>
                                                            <td style="width:35%"></td>
                                                            <td style="width:1%"></td>
                                                            <td style="width:55%" align="left"><asp:Label ID="lblExample5" runat="server" SkinID="Mandatory"></asp:Label></td>
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr class="FilterTableBgColor">
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width:1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width:35%" align="left" class="PageText">
                                                                <asp:Label ID="lblAcceliantFolderPath" runat="server"></asp:Label>
                                                            </td>
                                                            <td style="width:1%" align="left">:</td>
                                                            <td style="width:55%" align="left">
                                                                <asp:TextBox ID="txtAccFolderPath" runat="server" Width="220px" MaxLength="100"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhAccFolderPathErrMsg" runat="server" />
                                                                <asp:CustomValidator ID="vcstAccFolderPath" runat="server" ClientValidationFunction="ClientValidationFolderPath"
                                                        ControlToValidate="txtAccFolderPath" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td> 
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                        <tr>                                                           
                                                            <td style="width:1%"></td>
                                                            <td style="width:35%"></td>
                                                            <td style="width:1%"></td>
                                                            <td style="width:55%" align="left"><asp:Label ID="lblExample6" runat="server" SkinID="Mandatory"></asp:Label></td>  
                                                            <td style="width:20%"></td>                                                      
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr class="GridViewRowStyle">
                                                <td>
                                                    <table style="width:100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width:1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width:35%" align="left" class="PageText">
                                                                <asp:Label ID="lblPath" runat="server"></asp:Label>
                                                            </td>
                                                            <td style="width:1%" align="left">
                                                                :
                                                            </td>
                                                            <td style="width:55%" align="left">
                                                                <asp:TextBox ID="txtPath" runat="server" Width="220px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhPathErrMsg" runat="server" />
                                                                <asp:CustomValidator ID="vcstPath" runat="server" ClientValidationFunction="ClientValidationPath"
                                                        ControlToValidate="txtPath" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td>
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width:1%"></td>
                                                            <td style="width:35%"></td>
                                                            <td style="width:1%"></td>
                                                            <td style="width:55%" align="left"><asp:Label ID="pathexample" runat="server" SkinID="Mandatory"></asp:Label></td>
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr class="FilterTableBgColor">
                                                <td>
                                                    <table style="width:100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width:1%">
                                                                <span class="mandatory">*</span>
                                                            </td>
                                                            <td style="width:35%" align="left" class="PageText">
                                                                <asp:Label ID="lblInstanceName" runat="server"></asp:Label>
                                                            </td>
                                                            <td style="width:1%" align="left">
                                                                :
                                                            </td>
                                                            <td style="width:55%" align="left">
                                                                <asp:TextBox ID="txtInstanceName" runat="server" Width="220px" MaxLength="50"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhInstanceErrMsg" runat="server" />
                                                                <asp:CustomValidator ID="vcstInstance" runat="server" ClientValidationFunction="ClientValidationInstance"
                                                        ControlToValidate="txtInstanceName" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                            </td>
                                                            <td style="width:20%"></td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height:5px">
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
                        <td style="height:5%">
                        </td>
                    </tr>
                    <tr align="right">
                        <td colspan="4" class="FilterTableBgColor">
                            <table width="81%" cellpadding="10" cellspacing="2" border="0">
                                <tr>
                                    <td align="left">
                                        &nbsp;&nbsp;<asp:Button ID="cmdCreate" runat="server" onclick="cmdCreate_Click"/>
                                        <asp:Button ID="cmdCancel" runat="server" onclick="cmdCancel_Click" CausesValidation="false" />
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

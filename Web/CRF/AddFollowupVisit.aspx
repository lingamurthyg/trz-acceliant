<%@ Page Title="" Language="C#" MasterPageFile="~/CRF/CRF.Master" AutoEventWireup="true"
    CodeBehind="AddFollowupVisit.aspx.cs" Inherits="Acceliant.CRF.AddFollowupVisit" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="cphPageContent" runat="server">
    <script src='../Scripts/Common.js' language="javascript" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        function TextEnable() {
            var objNewVisitName;
            if (document.getElementById('<%=radCurVisitName.ClientID%>').checked == true) {
                objNewVisitName = document.getElementById('<%=txtNewVisitName.ClientID%>');
                objNewVisitName.disabled = true;
                objNewVisitName.value = '';

            }
            if (document.getElementById('<%=radNewVisitName.ClientID%>').checked == true) {
                objNewVisitName = document.getElementById('<%=txtNewVisitName.ClientID%>');
                objNewVisitName.disabled = false;
            }
        }
        function ClientValidation(val, args) {
            if (document.getElementById('<%=radNewVisitName.ClientID%>').checked == true) {
                var txtNewVisitName;
                var errorMessage = document.getElementById('<%=hinhErrMsg.ClientID%>').value.split('|');
                var objNewVisitName = document.getElementById('<%=txtNewVisitName.ClientID%>');
                var NewName = args.Value;
                var Index = -1;
                if (NewName.length == 0)
                    Index = 0;
                else if (!HasSpecialCharactersAndNumbers(NewName.charAt(0)))
                    Index = 1;
                else if (!SpecialCharacterValidation(NewName))
                    Index = 2;

                if (Index == -1) {
                    args.IsValid = true;
                    objNewVisitName.className = 'textBox';
                }
                else {
                    val.errormessage = errorMessage[Index];
                    objNewVisitName.className = 'ValidtionStyle';
                    args.IsValid = false;
                }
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
                                        &nbsp;&nbsp;<asp:Label ID="lblCreateFollowupVisit" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                <asp:ValidationSummary ID="vsumfollowupvisit" runat="server" CssClass="mandatory" />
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
                                                                            <asp:Label ID="lblFollowupDetails" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                                        <td style="width: 30%; height: 25px"  align="left">
                                                                                            <asp:Label ID="lblFollowupvisit" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        </td>
                                                                                        <td style="width: 4%" >
                                                                                            
                                                                                        </td>
                                                                                        <td align="left">
                                                                                            <asp:DropDownList ID="cboFVisitList" SkinID="FieldText" runat="server" AutoPostBack="True"
                                                                                                OnSelectedIndexChanged="cboFVisitList_SelectedIndexChanged">
                                                                                            </asp:DropDownList>
                                                                                        </td>
                                                                                        <td style="width: 2%">
                                                                                            &nbsp;
                                                                                        </td>
                                                                                        <td style="width: 2%">
                                                                                            &nbsp;
                                                                                        </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td style="width: 1%">
                                                                                    </td>
                                                                                    <td style="width: 30%; height: 25px"  align="left">
                                                                                        <asp:Label ID="lblInsertVisitAfter" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 2%" >
                           
                                                                                    </td>
                                                                                    <td align="left">
                                                                                        <asp:DropDownList ID="cboInsertVisitList" runat="server">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td style="width: 1%">
                                                                                    </td>
                                                                                    <td style="width: 30%; height: 25px"  align="left">
                                                                                        <asp:RadioButton ID="radCurVisitName" GroupName="VisitName" runat="server" />
                                                                                    </td>
                                                                                    <td style="width: 2%" >
                                                                                        
                                                                                    </td>
                                                                                    <td align="left" >
                                                                                        <asp:TextBox ID="txtCurrentVisitName" Width="200px" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                
                                                                                </tr>
                                                                                <tr>
                                                                                 <td style="width: 1%">
                                                                                    </td>
                                                                                    <td style="width: 30%; height: 25px"  align="left">
                                                                                        <asp:RadioButton ID="radNewVisitName" GroupName="VisitName" 
                                                                                            runat="server" />
                                                                                    </td>
                                                                                    <td style="width: 2%" >
                                                                                        
                                                                                    </td>
                                                                                    <td align="left">
                                                                                        <asp:TextBox ID="txtNewVisitName" Width="200px" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        <asp:CustomValidator ID="vcstNewVisitName" runat="server" ClientValidationFunction="ClientValidation"
                                                                                            ControlToValidate="txtNewVisitName" CssClass="mandatory" ValidateEmptyText="True"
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
                                                    <asp:Button ID="cmdOk" runat="server" OnClick="cmdOk_Click" />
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
    <asp:HiddenField ID="hinhErrMsg" runat="server" />
</asp:Content>

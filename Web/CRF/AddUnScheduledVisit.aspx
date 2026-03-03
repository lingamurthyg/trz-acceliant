<%@ Page Title="" Language="C#" MasterPageFile="~/CRF/CRF.Master" AutoEventWireup="true" CodeBehind="AddUnScheduledVisit.aspx.cs" Inherits="Acceliant.CRF.AddUnScheduledVisit" %>
<asp:Content  ID="TitleContent" ContentPlaceHolderID="cphPageContent" runat="server"> 
    <script src='../Scripts/Common.js' language="javascript" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        function ClientValidationVisitName(val, args) {
                var errorMessage = document.getElementById('<%=hinhErrMsg.ClientID%>').value.split('|');
                var objNewVisitName = document.getElementById('<%=txtVisitName.ClientID%>');
                var NewName = args.Value;
                var Index = -1;
                if (NewName.length == 0)
                    Index = 0;
                else if (NewName.length > 30)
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
            return;

        }
        function ClientValidationReason(val, args) {
            var errorMessage = document.getElementById('<%=hinhErrMsgReason.ClientID%>').value.split('|');
            var objReason = document.getElementById('<%=txtReason.ClientID%>');
            var NewName = args.Value;
            var Index = -1;
            if (NewName.length == 0)
                Index = 0;
            else if (NewName.length > 100)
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
                                <asp:ValidationSummary ID="vsumunscheduledvisit" runat="server" CssClass="mandatory" />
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
                                                                            <asp:Label ID="lblCreateUnScheduledVisit" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                <div style="height: 570px; width: 600px; overflow: auto;">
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
                                                                                            <asp:Label ID="lblVisitName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        </td>
                                                                                        <td style="width: 2%" >
                                                                                            
                                                                                        </td>
                                                                                        <td align="left">
                                                                                            <asp:TextBox ID="txtVisitName" runat="server"></asp:TextBox>
                                                                                        </td>
                                                                                        <td style="width: 2%">
                                                                                              <asp:CustomValidator ID="vcstVisitName" runat="server" ClientValidationFunction="ClientValidationVisitName"
                                                                                                ControlToValidate="txtVisitName" CssClass="mandatory" ValidateEmptyText="True"
                                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                        </td>
                                                                                        <td style="width: 2%">
                                                                                            &nbsp;
                                                                                        </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td style="width: 1%">
                                                                                    </td>
                                                                                    <td style="width: 30%; height: 25px"  align="left">
                                                                                        <asp:Label ID="lblReason" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 2%" >
                                                                                        
                                                                                    </td>
                                                                                    <td align="left">
                                                                                        <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Width="257px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                            <asp:CustomValidator ID="vcstReason" runat="server" ClientValidationFunction="ClientValidationReason"
                                                                                            ControlToValidate="txtReason" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td style="width: 1%">
                                                                                    </td>
                                                                                    <td style="width: 30%; height: 25px"  align="left">
                                                                                        &nbsp;</td>
                                                                                    <td style="width: 2%" >
                                                                                        &nbsp;</td>
                                                                                    <td align="left" >
                                                                                     <table cellpadding="0" cellspacing="0" border="0" width="80%">
                                                                                     <tr style="height: 18px">
                                                                                        <td>
                                                                                            <asp:Label ID="lblSectionList" runat="server" SkinID="FieldText" ></asp:Label></td>
                                                                                     </tr>
                                                                                     <tr>
                                                                                     <td>&nbsp;</td>
                                                                                     </tr>
                                                                                           <tr>
                                                                                                <td colspan="3">
                                                                                                    <asp:GridView ID="dbgSectionList" runat="server" Width="90%" OnRowDataBound="dbgSectionList_RowDataBound"
                                                                                                        ShowHeader="False" BorderStyle="None" AutoGenerateColumns="False" GridLines="None">
                                                                                                        <Columns>
                                                                                                            <asp:TemplateField>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:CheckBox ID="chkSection" runat="server" CssClass="checkbox" />
                                                                                                                    <asp:HiddenField ID="hinhSectionID" runat="server" />
                                                                                                                    <asp:HiddenField ID="hinhSectionName" runat="server" />
                                                                                                                </ItemTemplate>
                                                                                                            </asp:TemplateField>
                                                                                                        </Columns>
                                                                                                    </asp:GridView>
                                                                                                </td>
                                                                                            </tr>
                                                                                    </table>
                                                                                        </td>
                                                                                    <td style="width: 2%">
                                                                                        &nbsp;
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
                                                                    </div>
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
                                    &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 20px;" valign="top">
                                    <td valign="top" align="left">
                                        <table width="10%" cellpadding="2" cellspacing="0" border="0">
                                            <tr valign="top">
                                                <td valign="top">
                                                    <asp:Button ID="cmdCreate" runat="server"  onclick="cmdCreate_Click"  />
                                                </td>
                                                <td valign="top">
                                                    <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" onclick="cmdCancel_Click" />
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
    <asp:HiddenField ID="hinhErrMsgReason" runat="server" />
</asp:Content>

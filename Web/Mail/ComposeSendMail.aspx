<%@ Page Title="" Language="C#" MasterPageFile="TeamSite.master" AutoEventWireup="true"   CodeBehind="ComposeSendMail.aspx.cs" Inherits="Acceliant.Mail.ComposeSendMail" %>
<asp:Content ID="ComposeContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function AssignUsers(txtClientId, valClientId) {
            var UserIds;
            var UserNames;
            var fieldtest;
            UserIds = document.getElementById(valClientId).value;
            UserNames = document.getElementById(txtClientId).value;
            fieldtest = '../Users/Addressbook.aspx?FromPage=TEAMSITE&ctlId=' + valClientId + '&ctlTxt=' + txtClientId;
            //var temp = open(fieldtest, '', 'width=550,height=400 ,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
            ShowPopup(700, 400, fieldtest);
            return false;
        }

        function ClientValidationSendTo(val, args) {
            var errorMessage = document.getElementById('<%=hinhSendToErrMsg.ClientID%>').value;
            var objUsers = document.getElementById('<%=txtSendTo.ClientID%>');
            if (args.Value.length == 0) {
                val.errormessage = errorMessage;
                objUsers.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            else {
                args.IsValid = true;
                objUsers.className = 'textBox';
            }
            return;
        }
        function Encode() {         
            var value = (document.getElementById('<%=txtMailMessage.ClientID%>').value);
            value = value.replace('<', "&lt;");
            value = value.replace('>', "&gt;");
            document.getElementById('<%=txtMailMessage.ClientID%>').value = value;
        }
        function EscapeField() {          
            document.getElementById('<%=txtMailMessage.ClientID%>').value = window.escape(document.getElementById('<%=txtMailMessage.ClientID%>').value);           
        }       
        function makeDangerous() {          
            document.getElementById('<%=txtMailMessage.ClientID%>').value = window.unescape(document.getElementById('<%=txtMailMessage.ClientID%>').value);
        };
</script>
<%--<form id="form1" runat="server" onsubmit="makeSafe();">--%>
<table width="100%" cellpadding="0" cellspacing="0" style="height: 510px;">
<tr>
<td>
<table align="center" width="97%" cellpadding="0" cellspacing="0" style="height: 510px;">
        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
        {
        %>
        <tr style="height: 60px">
            <td>
            </td>
        </tr>
        <%} %>
        <tr>
                <td valign="middle" align="left" style="width:100%" colspan="4">
                    <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td valign="bottom"><br /></td>
                        </tr>
                        <tr>
                            <td valign="bottom">
                                <table cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="pageImage dyn-color" style="width:1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width:20px;height:20px;" />
                                        </td>
                                        <td style="width: 80%" valign="bottom">
                                            &nbsp;&nbsp;<asp:label id="lblComposeHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="right" style="width: 19%">
                                <asp:label id="lblMsgMandatory" runat="server" skinid="MandatoryText"></asp:label>
                            </td>
                        </tr>
                    </table>
            </td>
        </tr>  
        <tr style="height:5px;" valign="top">
            <td>
            </td>
        </tr>
        <tr valign="top">
            <td valign="top">
                <span>
                <asp:ValidationSummary ID="vsumCompose" runat="server" CssClass="mandatory" />
                </span>
            </td>
        </tr>
        <tr valign="top">
            <td valign="top">
                <span>
                <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                </span>
            </td>
        </tr>              
        <tr>
            <td valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td colspan="3" height="180px" valign="top">
                            <table style="width: 45%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblComposeMsg" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                    <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td valign="top">
                                                                <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="height:5px;">
                                                                        </td>
                                                                    </tr>
                                                                                                                <tr>
                                                <td>
                                                <span class="mandatory">*</span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblSendTo" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b>
                                                </td>
                                                <td>
                                                <table>
                                                <tr>
                                                <td>
                                                    <asp:TextBox ID="txtSendTo" runat="server" Width="208px"></asp:TextBox>
                                                    <asp:HiddenField ID="hinhSendToErrMsg" runat="server" />
                                                    <asp:HiddenField ID="hinhSendToID" runat="server" />
                                                    <asp:CustomValidator ID="vcstSendTo" runat="server" ClientValidationFunction="ClientValidationSendTo"
                                                        ControlToValidate="txtSendTo" CssClass="mandatory" ValidateEmptyText="True" Display="Dynamic" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>                                                
                                                </td>
                                                <td align="left">
                                                    <asp:Button ID="cmdSelectSendTo" runat="server" />
                                                </td>
                                                </tr>
                                                </table>
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                &nbsp;
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblSendCC" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b>
                                                </td>
                                                <td>
                                                <table>
                                                <tr>
                                                <td>
                                                    <asp:TextBox ID="txtSendCC" runat="server" Width="208px"></asp:TextBox>
                                                    <asp:HiddenField ID="hinhSendCCErrMsg" runat="server" />
                                                    <asp:HiddenField ID="hinhSendCCID" runat="server" />
                                                </td>
                                                <td align="left">
                                                    <asp:Button ID="cmdSelectSendCC" runat="server" />
                                                </td>
                                                </tr>
                                                </table>
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                &nbsp;
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblSendBcc" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b></td>
                                                <td>
                                                <table>
                                                <tr>
                                                <td>
                                                    <asp:TextBox ID="txtSendBcc" runat="server" Width="208px"></asp:TextBox>
                                                    <asp:HiddenField ID="hinhSendBccErrMsg" runat="server" />
                                                    <asp:HiddenField ID="hinhSendBccID" runat="server" />
                                                </td>
                                                <td align="left">
                                                    <asp:Button ID="cmdSelectSendBcc" runat="server" />
                                                </td>
                                                </tr>
                                                </table>
                                                </td>
                                            </tr>
                                                <tr>
                                                <td>
                                                &nbsp;
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblSubject" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b></td>
                                                <td>
                                                <table>
                                                <tr>
                                                <td>
                                                    <asp:TextBox ID="txtSubject" runat="server" Width="283px" MaxLength="70"></asp:TextBox>
                                                    <asp:HiddenField ID="hinhSubjectErrMsg" runat="server" />
                                                </td>
                                                </tr>
                                                </table>
                                                </td>
                                            </tr>
                                                <tr>
                                                <td>
                                                &nbsp;
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblMailMessage" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b></td>
                                                <td>
                                                <table>
                                                <tr>
                                                <td>
                                                    <asp:TextBox ID="txtMailMessage" runat="server" Width="494px" MaxLength="64000" 
                                                        TextMode="MultiLine" Rows="4"></asp:TextBox>
                                                </td>
                                                </tr>
                                                </table>
                                                </td>
                                            </tr>
                                            <tr>
                                            <td colspan="4">
                                            <asp:Panel ID="pnlAttachment" runat="server">
                                            <table width="100%" cellpadding="1" cellspacing="0" border="0">
                                                <tr>
                                                <td style="width: 2%">
                                                </td>
                                                <td style="width: 6%">
                                                </td>
                                                <td style="width: 1%">
                                                </td>
                                                <td style="width: 82%" align="left">
                                                <table width="45%" cellpadding="3" cellspacing="0" border="0">
                                                <tr>
                                                <td>
                                                    <asp:Label ID="lblSendAReceipt" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:RadioButtonList ID="rdlSendReceipt" runat="server" 
                                                        RepeatDirection="Horizontal" SkinID="RadioButtonList">
                                                        <asp:ListItem Value="t"></asp:ListItem>
                                                        <asp:ListItem Value="f" Selected="True"></asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                                </tr>
                                                </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 2%">
                                                </td>
                                                <td align="left" style="width: 6%">
                                                    <asp:Label ID="lblAttachment" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td style="width: 1%">
                                                    <asp:Label ID="lblbAttachColon" runat="server" Text=":"></asp:Label>
                                                </td>
                                                <td style="width: 81%">
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:FileUpload ID="fuAttach1" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblAttach1" runat="server" SkinID="FieldText"></asp:Label>
                                                                            <asp:HiddenField ID="hinhAttachedId1" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imbAttach1" runat="server" 
                                                                                ImageUrl="../Images/delete.gif" />
                                                                            <asp:HiddenField ID="hinhAttachedId2" runat="server" />
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:FileUpload ID="fuAttach2" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblAttach2" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imbAttach2" runat="server" 
                                                                                ImageUrl="../Images/delete.gif" />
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
                                                        &nbsp;
                                                    </td>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblAttachNotes" runat="server" SkinID="Note"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                            </asp:Panel>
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
                    <tr style="height:10px;" valign="top">
                        <td>
                        </td>
                    </tr>
                    <tr style="height:20px;" valign="top">
                    <td valign="top" align="left">
                        <table width="10%" cellpadding="2" cellspacing="0" border="0">
                            <tr valign="top">
                                <td valign="top">
                                    <asp:Button ID="cmdSave" runat="server" OnClick="cmdSave_Click"  />
                                </td>
                                <td valign="top">
                                    <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="False" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    </tr>
                    <tr style="height:10px;" valign="top">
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
</asp:Content>

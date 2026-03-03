<%@ Page Title="" Language="C#" MasterPageFile="EproSite.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.ComposeMessage" Codebehind="ComposeMessage.aspx.cs" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" Runat="Server">
    <script type="text/javascript" src="Scripts/jquery.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            /*dialogue box center align code*/
            jQuery.fn.center = function () {

                this.css("position", "absolute");
                this.css("top", Math.max(0, (($(window).height() - $(this).outerHeight()) / 2) + $(window).scrollTop()) + "px");
                this.css("left", Math.max(0, (($(window).width() - $(this).outerWidth()) / 2) + $(window).scrollLeft()) + "px");
                return this;
            }
            $(".dyn-color").css("background-color", "<%=strColor%>");
            $(".dyn-fore-color").css("color", "<%=strColor%>");
        });
    </script>
    <script language="javascript" src="Scripts/Common.js" type="text/javascript"> </script>
    <script language="javascript" type="text/javascript">
        function AssignUsers(txtClientId, valClientId) {
            var UserIds;
            var UserNames;
            var fieldtest;
            var radSelectUser = document.getElementById('<%=radSelectUser.ClientID%>');
            if (radSelectUser.checked) {
                UserIds = document.getElementById(valClientId).value;
                UserNames = document.getElementById(txtClientId).value;
                fieldtest = 'Addressbook.aspx?PageType=EPRO&FromPage=TEAMSITE&ctlId=' + valClientId + '&ctlTxt=' + txtClientId;
                //var temp = open(fieldtest, '', 'width=550,height=400 ,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
                ShowPopup(700, 400, fieldtest);
            }
            return false;
        }
        function ClientValidationSendTo(val, args) {
            var errorMessage = document.getElementById('<%=hinhSendToErrMsg.ClientID%>').value;
            var objUsers = document.getElementById('<%=txtSendTo.ClientID%>');
            var radSelectUser = document.getElementById('<%=radSelectUser.ClientID%>');
            if (radSelectUser.checked) {
                if (args.Value.length == 0) {
                    val.errormessage = errorMessage;
                    objUsers.className = 'ValidtionStyle';
                    args.IsValid = false;
                }
                else {
                    args.IsValid = true;
                    objUsers.className = 'textBox';
                }
            }
            return;
        }
        function ClientValidationSubject(val, args) {
            var errorMessage = document.getElementById('<%=hinhSubjectErrMsg.ClientID%>').value;
            var objSubject = document.getElementById('<%=txtSubject.ClientID%>');
            if (args.Value.length == 0) {
                val.errormessage = errorMessage;
                objSubject.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            else {
                args.IsValid = true;
                objSubject.className = 'textBox';
            }
            return;
        }
        function ClientValidationMailMessage(val, args) {
            var errorMessage = document.getElementById('<%=hinhMessageErrMsg.ClientID%>').value;
            var objMailMessage = document.getElementById('<%=txtMailMessage.ClientID%>');
            if (args.Value.length == 0) {
                val.errormessage = errorMessage;
                objMailMessage.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            else {
                args.IsValid = true;
                objMailMessage.className = 'textBox';
            }
            return;
        }
</script>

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
                            <td valign="bottom" >
                                <table cellpadding="0" cellspacing="0" border="0" style="display:none;">
                                    <tr>
                                        <td class="pageImage dyn-color" style="width:1%" nowrap>
                                        <img src="images/AddPageIcon.png" style="width:20px;height:20px;" />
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
                                                <td align="left">
                                                <table>
                                                <tr>
                                                    <td colspan="2" align="left">
                                                        <asp:RadioButton ID="radAll" runat="server" GroupName="Users" />&#160;
                                                        <asp:RadioButton ID="radSelectUser" runat="server" GroupName="Users" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                <td align="left">
                                                    <asp:TextBox ID="txtSendTo" runat="server" Width="208px"></asp:TextBox>
                                                    <asp:HiddenField ID="hinhSendToID" runat="server" />
                                                    <asp:HiddenField ID="hinhSendToErrMsg" runat="server" />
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
                                                    <asp:Label ID="lblSubject" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b></td>
                                                <td align="left">
                                                <table>
                                                <tr>
                                                <td>
                                                    <asp:TextBox ID="txtSubject" runat="server" Width="283px" MaxLength="70"></asp:TextBox>
                                                    <asp:HiddenField ID="hinhSubjectErrMsg" runat="server" />
                                                    <asp:CustomValidator ID="vcstSubject" runat="server" ClientValidationFunction="ClientValidationSubject"
                                                        ControlToValidate="txtSubject" CssClass="mandatory" ValidateEmptyText="True" Display="Dynamic" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>                                                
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
                                                <td align="left">
                                                    <asp:TextBox ID="txtMailMessage" runat="server" Width="448px" MaxLength="64000" 
                                                        TextMode="MultiLine" Rows="4"></asp:TextBox>
                                                    <asp:HiddenField ID="hinhMessageErrMsg" runat="server" />
                                                    <asp:CustomValidator ID="vcstMailMessage" runat="server" ClientValidationFunction="ClientValidationMailMessage"
                                                        ControlToValidate="txtMailMessage" CssClass="mandatory" ValidateEmptyText="True" Display="Dynamic" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>                                                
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
                                                    <asp:Label ID="lblAttachment" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td>
                                                    <b>:</b></td>
                                                <td align="left">
                                                <table>
                                                <tr>
                                                <td align="left">
                                                    <asp:FileUpload ID="fuAttach" runat="server" />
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
                                            <tr>
                                                <td class="box_footer">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr style="height: 10px;" valign="top">
                                                <td>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Button ID="cmdSend" runat="server" OnClick="cmdSend_Click" />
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
                                    &nbsp;</td>
                                <td valign="top">
                                    &nbsp;</td>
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


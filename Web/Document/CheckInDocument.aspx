<%@ Page Title="" Language="C#" MasterPageFile="Document.Master" AutoEventWireup="true"
    CodeBehind="CheckInDocument.aspx.cs" Inherits="Acceliant.Documents.CheckInDocument" %>

<asp:Content ID="CheckIndocument" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function CancelCheckOut(strConfirmMsg) {
            if (confirm(strConfirmMsg))
                return true;
            else
                return false;
        }
        function AssignUsers(txtClientId, valClientId) {
            var UserIds;
            var UserNames;
            var fieldtest;
            UserIds = document.getElementById(valClientId).value;
            UserNames = document.getElementById(txtClientId).value;
            fieldtest = '../Users/Addressbook.aspx?FromPage=<%=strFromPage%>&ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&UserIds=' + UserIds + '&UserNames=' + UserNames;
            // var temp = open(fieldtest, '', 'width=550,height=400 ,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
            ShowPopup(700, 400, fieldtest);
            return false;
        }
        function ClientValidationFileName(val, args) {
            var errorMessage = document.getElementById('<%=hinhErrorMesgForFile.ClientID%>').value.split('|');
            var objFileName = document.getElementById('<%=fuGlobalFile.ClientID%>');
            var FileName = args.Value;
            var Index = -1;
            if (FileName.length == 0)
                Index = 0;
            else if (FileName.length > 150)
                Index = 1;

            if (Index == -1) {
                args.IsValid = true;
                objFileName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objFileName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }

        function Notification(strMsg, strVer, strDocName) {
            var strVal;
            var radFirst = document.getElementById('<%=radFirstVersion.ClientID%>');
            var radSecond = document.getElementById('<%=radSecondVersion.ClientID%>');

            if (radFirst.checked == true) {
                strVal = strMsg.replace("%%1%%", strVer);
                strVal = strVal.replace("%%2%%", strDocName);

            }
            if (radSecond.checked == true) {
                strVal = strMsg.replace("%%1%%", strVer);
                strVal = strVal.replace("%%2%%", strDocName);
            }
            document.getElementById('<%=txtNotificationText.ClientID%>').value = strVal;  //txtNotificationText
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
                                       <%-- <img src="../images/checkindocument.png" style="width: 20px; height: 20px;" />--%>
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
                                <asp:ValidationSummary ID="vsumCRFUpLoad" runat="server" CssClass="mandatory" />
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
                                                                            <asp:Label ID="lblCheckInDocumentTo" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                                     <td>
                                                                                            &nbsp;
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lblFileName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                             &nbsp;
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lblDBFileName" runat="server" skinid="FieldText"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            &nbsp;
                                                                                        </td>
                                                                                        <td>
                                                                                            &nbsp;
                                                                                        </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td>
                                                                                    <asp:Label ID="lblVersion" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                        &nbsp;
                                                                                </td>
                                                                                <td>
                                                                                    <asp:Label ID="lblDBVersion" runat="server" skinid="FieldText"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td>
                                                                                        &nbsp; 
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblModified" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                         &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblModifiedDate" runat="server" skinid="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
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
                                                                                        <asp:LinkButton ID="lkbClickCancel" runat="server" SkinID="FieldText"
                                                                                            CausesValidation="False" OnClick="lkbClickCancel_Click"></asp:LinkButton>
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                 <td>
                                                                                       <span>*</span>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                         &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:FileUpload ID="fuGlobalFile" runat="server" Width="290px" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:CustomValidator ID="vcstFileName" runat="server" ClientValidationFunction="ClientValidationFileName"
                                                                                            ControlToValidate="fuGlobalFile" CssClass="mandatory" ValidateEmptyText="True"
                                                                                            Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                
                                                                                </tr>
                                                                                <tr>
                                                                                <td>
                                                                                      <span>*</span>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblCheckInAsVersion" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                         &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:RadioButton ID="radFirstVersion" GroupName="radVersion" runat="server" />
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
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
                                                                                    <asp:RadioButton ID="radSecondVersion" GroupName="radVersion" runat="server" />
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                </tr>
                                                                                <tr>
                                                                                 <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td>
                                                                                   <asp:Label ID="lblDescription" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                     &nbsp;
                                                                                </td>
                                                                                <td>
                                                                                   <asp:TextBox ID="txtDescription" runat="server" Width="300px" Height="50px" TextMode="MultiLine"></asp:TextBox>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td>
                                                                                      &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblSendNotification" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                         &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                         <asp:TextBox ID="txtNotification" runat="server"></asp:TextBox>&nbsp;<asp:Button
                                                                                            ID="cmdSelectUsers" runat="server" Text="Button" />
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:Label ID="lblNotification" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                   &nbsp;
                                                                                </td>
                                                                                <td>
                                                                                     <asp:TextBox ID="txtNotificationText" runat="server" Width="300px" Height="50px"
                                                                                        TextMode="MultiLine"></asp:TextBox>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td>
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
                                                   <asp:Button ID="cmdCheckIndocument" runat="server" OnClick="cmdCheckIndocument_Click" />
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
    <asp:HiddenField ID="hinhErrorMesgForFile" runat="server" />
    <asp:HiddenField ID="hinhErrorMesgForDesc" runat="server" />
    <asp:HiddenField ID="hinhCheckIn" runat="server" />
    <asp:HiddenField ID="hinhCancelCheck" runat="server" />
    <asp:HiddenField ID="hinhSendToID" runat="server" />
</asp:Content>

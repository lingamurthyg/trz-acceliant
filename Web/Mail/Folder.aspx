<%@ Page Title="" Language="C#" MasterPageFile="TeamSite.master" AutoEventWireup="true" CodeBehind="Folder.aspx.cs" Inherits="Acceliant.Mail.Folder" %>
<asp:Content ID="FolderContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script type="text/javascript" language="javascript">
        function ClientValidationCreateFolder() {
            var errorMessage = document.getElementById('<%=hinhCreateFolderErrMsg.ClientID%>').value.split('|');
            var objFolderName = document.getElementById('<%=txtCreateFolderName.ClientID%>');
            var objlblMessage = document.getElementById('<%=lblMessage.ClientID%>');
            var objimgCreateAlert = document.getElementById('<%=imgCreateAlert.ClientID%>');
            var Index = -1;
            var FolderName = objFolderName.value;
            if (FolderName.length == 0)
                Index = 0;
            else if (!IsSpaceValidation(FolderName))
                Index = 0;
            else if (!IsAlphaNumeric(FolderName))
                Index = 1;
            if (Index == -1) {
                objFolderName.className = 'textBox';
                objlblMessage.value = '';
                objlblMessage.style.visibility = 'hidden';
                objimgCreateAlert.style.visibility = 'hidden';
                return true;
            }
            else {
                objlblMessage.style.visibility = 'visible';
                objimgCreateAlert.style.visibility = 'visible';
                objlblMessage.innerHTML = errorMessage[Index];
                objFolderName.className = 'ValidtionStyle';
                return false;
            }
        }
        function ClientValidationReNameFolder() {
            var errorMessage = document.getElementById('<%=hinhReNameFolderErrMsg.ClientID%>').value.split('|');
            var objFolderName = document.getElementById('<%=txtFolderReName.ClientID%>');
            var objExistFolderName = document.getElementById('<%=cboEditMailFolder.ClientID%>');
            var objlblMessage = document.getElementById('<%=lblMessage.ClientID%>');
            var objimgReNameAlert = document.getElementById('<%=imgReNameAlert.ClientID%>');
            var Index = -1;
            var FolderName = objFolderName.value;
            if (objExistFolderName.length == 0)
                Index = 0;
            else if (FolderName.length == 0)
                Index = 1;
            else if (!IsSpaceValidation(FolderName))
                Index = 1;
            else if (!IsAlphaNumeric(FolderName))
                Index = 2;
            if (Index == -1) {
                objFolderName.className = 'textBox';
                objlblMessage.value = '';
                objlblMessage.style.visibility = 'hidden';
                objimgReNameAlert.style.visibility = 'hidden';
                return true;
            }
            else {
                objlblMessage.style.visibility = 'visible';
                objimgReNameAlert.style.visibility = 'visible';
                objlblMessage.innerHTML = errorMessage[Index];
                objFolderName.className = 'ValidtionStyle';
                return false;
            }
        }


        function ClientValidationDeleteFolder() {
            //var errorMessage = document.getElementById('<%=lblMessage.ClientID%>');
            var errorMessage = document.getElementById('<%=hinhDeleteFolderErrMsg.ClientID%>').value.split('|');
            var objDeleteFolderName = document.getElementById('<%=cboDeleteMailFoder.ClientID%>');
            var objlblMessage = document.getElementById('<%=lblMessage.ClientID%>');
            var objimgDeleteAlert = document.getElementById('<%=imgDeleteAlert.ClientID%>');
            if (objDeleteFolderName.value != '') {
                objDeleteFolderName.className = 'textBox';
                if (confirm(errorMessage[1]) == false)
                    return false;
                else
                    return true;
            }
            else {
                objlblMessage.style.visibility = 'visible';
                objimgDeleteAlert.style.visibility = 'visible';
                objlblMessage.innerHTML = errorMessage[0];
                objDeleteFolderName.className = 'ValidtionStyle';

                return false;
            }
            return true;
        }
</script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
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
                                            &nbsp;&nbsp;<asp:label id="lblFolderHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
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
        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText" Visible="True"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="width: 50%;">
                        <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td colspan="3" height="180px" valign="top">
                            <table style="width: 90%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblCreateFolder" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td style="width: 25%">
                                                                            <asp:label id="lblCreateFolderName" runat="server" SkinID="FieldText"></asp:label>
                                                                            &#160;<asp:label id="lblCreateFolderColon" runat="server" SkinID="FieldText" Text=":"></asp:label>
                                                                        </td>
                                                                        <td style="width: 44%">
                                                                            <asp:textbox id="txtCreateFolderName" runat="server" width="220px" maxlength="30"></asp:textbox>
                                                                            <asp:hiddenfield id="hinhCreateFolderErrMsg" runat="server" />
                                                                        </td>
                                                                        <td style="width: 30%" align="left">
                                                                            <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:image id="imgCreateAlert" runat="server" height="15px" width="15px" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:button id="cmdAdd" runat="server" onclick="cmdAdd_Click" />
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
                </table>
                    </td>
                    <td style="width: 50%;">
                        <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td colspan="3" height="180px" valign="top">
                            <table style="width: 90%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblReNameFolder" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                        <td style="height: 5px;">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%">
                                                                        </td>
                                                                        <td style="width: 25%">
                                                                            <asp:label id="lblEditFolder" runat="server" SkinID="FieldText"></asp:label>
                                                                            &#160;<asp:label id="lblEditFolderColon" runat="server" SkinID="FieldText" Text=":"></asp:label>
                                                                        </td>
                                                                        <td style="width: 44%">
                                                                            <asp:dropdownlist id="cboEditMailFolder" runat="server" width="222px">
                                                                            </asp:dropdownlist>
                                                                        </td>
                                                                        <td style="width: 30%" align="left">
                                                                            <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td>
                                                                                        &#160;
                                                                                    </td>
                                                                                    <td>
                                                                                        &#160;
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td style="width: 25%">
                                                                            <asp:label id="lblReNameFolderName" runat="server" SkinID="FieldText"></asp:label>
                                                                            &#160;<asp:label id="lblRenameFolderColon" runat="server" SkinID="FieldText" Text=":"></asp:label>
                                                                        </td>
                                                                        <td style="width: 44%">
                                                                            <asp:textbox id="txtFolderReName" runat="server" width="220px" maxlength="30"></asp:textbox>
                                                                            <asp:hiddenfield id="hinhReNameFolderErrMsg" runat="server" />
                                                                        </td>
                                                                        <td style="width: 30%" align="left">
                                                                            <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:image id="imgReNameAlert" runat="server" height="15px" width="15px" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:button id="cmdReName" runat="server" onclick="cmdReName_Click" />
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
                </table>
                    </td>
                </tr>
                <tr>
                    <td style="width: 50%;">
                        <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td colspan="3" height="180px" valign="top">
                            <table style="width: 90%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblDeleteFolder" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                        <td style="height: 5px;">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%">
                                                                            &#160;
                                                                        </td>
                                                                        <td style="width: 25%">
                                                                            <asp:label id="lblDelete" runat="server" SkinID="FieldText"></asp:label>
                                                                            &#160;<asp:label id="lblDeleteColon" runat="server" SkinID="FieldText" Text=":"></asp:label>
                                                                        </td>
                                                                        <td style="width: 44%">
                                                                            <asp:dropdownlist id="cboDeleteMailFoder" runat="server" width="220px" validationgroup="DeleteFolderGroup">
                                                                            </asp:dropdownlist>
                                                                            <asp:hiddenfield id="hinhDeleteFolderErrMsg" runat="server" />
                                                                        </td>
                                                                        <td style="width: 30%" align="left">
                                                                            <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:image id="imgDeleteAlert" runat="server" height="15px" width="15px" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:button id="cmdDelete" runat="server" onclick="cmdDelete_Click" />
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
                </table>
                    </td>
                    <td style="width: 50%;">
                        &#160;
                    </td>
                </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
    </table>
</asp:Content>

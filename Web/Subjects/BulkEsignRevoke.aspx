<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="BulkEsignRevoke.aspx.cs" Inherits="Acceliant.Subjects.BulkEsignRevoke" %>

<asp:Content ID="BulkEsignRevokeContent" ContentPlaceHolderID="cphSubjects" runat="server">
    <script type="text/javascript" src="../Scripts/Common.js"></script>
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td></td>
        </tr>
        <tr>
            <td>
                <table style="width: 98%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td class="tdnowrap" valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;"></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table width="99%" cellpadding="0" border="0" align="right">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <asp:ValidationSummary ID="vsumGroups" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 5px"></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblStatusMsg" runat="server" Font-Bold="true" SkinID="Mandatory" ForeColor="Red"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 10px"></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 60%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 25%" align="left">
                                        <table style="width: 65%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="Label1" SkinID="DashboardText" Text="Bulk Esign/Revoke" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 3px"></td>
                                            </tr>
                                            <tr>
                                                <td class="tdnowrap">
                                                    <table class="userdetails_content" style="width: 100%; height: 150px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td>
                                                                <table style="width: 96%" cellpadding="5" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td width="1%"></td>
                                                                        <td class="tdnowrap" width="25%" align="left">
                                                                            <asp:Label ID="lblChooseOption" SkinID="FieldText" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" width="71%" align="left">
                                                                            <asp:RadioButton ID="rbEsign" runat="server" Checked="true"
                                                                                GroupName="EsignRevoke" AutoPostBack="True"
                                                                                OnCheckedChanged="rbEsign_CheckedChanged" />
                                                                            <asp:RadioButton ID="rbRevoke" runat="server" AutoPostBack="True"
                                                                                GroupName="EsignRevoke" OnCheckedChanged="rbRevoke_CheckedChanged" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td width="1%"></td>
                                                                        <td class="tdnowrap" width="25%" align="left">
                                                                            <asp:RadioButton ID="rbSites" runat="server" GroupName="Site"
                                                                                AutoPostBack="True"
                                                                                OnCheckedChanged="rbSitesSubjects_CheckedChanged" />
                                                                        </td>
                                                                        <td class="tdnowrap" width="71%" align="left">
                                                                            <asp:TextBox ID="txtSiteIDs" runat="server" Height="75px" Width="200px" TextMode="MultiLine"
                                                                                Rows="3" ReadOnly="true"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhErrMsg1" runat="server" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="top">
                                                                        <td width="1%"></td>
                                                                        <td class="tdnowrap" width="25%" align="left"></td>
                                                                        <td class="tdnowrap" width="71%" align="left">
                                                                            <asp:Button ID="cmdSelectSites" runat="server" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td width="1%"></td>
                                                                        <td class="tdnowrap" width="25%" align="left">
                                                                            <asp:RadioButton ID="rbSubjects" runat="server" GroupName="Site" AutoPostBack="True"
                                                                                OnCheckedChanged="rbSitesSubjects_CheckedChanged" />
                                                                        </td>
                                                                        <td class="tdnowrap" width="71%" align="left">
                                                                            <asp:TextBox ID="txtSubjectIDs" runat="server" Height="75px" Width="200px" TextMode="MultiLine"
                                                                                Rows="3" ReadOnly="true"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhErrMsg" runat="server" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="top">
                                                                        <td width="1%"></td>
                                                                        <td class="tdnowrap" width="25%" align="left"></td>
                                                                        <td class="tdnowrap" width="71%" align="left">
                                                                            <asp:Button ID="cmdSelectSubjects" runat="server" />
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td width="1%"></td>
                                                                        <td class="tdnowrap" width="25%" align="left">
                                                                            <asp:Label ID="lblLoginID" SkinID="FieldText" runat="server"></asp:Label>
                                                                            <asp:Label ID="Label2" runat="server" Font-Bold="true" SkinID="Mandatory" ForeColor="Red">*</asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" width="71%" align="left">
                                                                            <asp:TextBox ID="txtLoginID" SkinID="UserName" runat="server" MaxLength="100" Width="100px" Height="20px"></asp:TextBox>
                                                                            <asp:CustomValidator ID="vcstLoginid" runat="server" ClientValidationFunction="ClientValidationLoginid"
                                                                                ControlToValidate="txtLoginID" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                            <asp:HiddenField ID="hinhLoginID" runat="server" />
    
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td width="1%"></td>
                                                                        <td class="tdnowrap" width="25%" align="left">
                                                                            <asp:Label ID="lblPassword" SkinID="FieldText" runat="server"></asp:Label>
                                                                            <asp:Label ID="Label4" runat="server" Font-Bold="true" SkinID="Mandatory" ForeColor="Red">*</asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" width="71%" align="left">
                                                                            <asp:TextBox ID="txtPassword" SkinID="Password" runat="server" MaxLength="50" TextMode="Password" Width="100px" Height="20px"></asp:TextBox>
                                                                            <asp:CustomValidator ID="vcstPassword" runat="server" ClientValidationFunction="ClientValidationPassword"
                                                                                ControlToValidate="txtPassword" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                            <asp:HiddenField ID="hinhPassword" runat="server" />
                                                                        </td>
                                                                    </tr>

                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="box_footer"></td>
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
            <td style="height: 10px"></td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <asp:Button ID="cmdEsign" runat="server" CausesValidation="true" OnClick="cmdEsign_Click" />
                            <asp:Button ID="cmdRevoke" runat="server" CausesValidation="true" OnClick="cmdRevoke_Click" />
                            <asp:Button ID="cmdCancel" runat="server" CausesValidation="false" OnClick="cmdCancel_Click" />
                        </td>
                    </tr>

                </table>
            </td>
        </tr>

        <tr>
            <td style="height: 20px"></td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhConfirmMsg" runat="server" />
    <asp:HiddenField ID="hinhSiteIDs" runat="server" />
    <asp:HiddenField ID="hinhMode" runat="server" />
    <asp:HiddenField ID="hinhCRFObjectIDs" runat="server" />

    <script language="javascript" type="text/javascript">

        function ClientValidationLoginid(val, args) {
            var errorMessage = document.getElementById('hinhLoginID').value;
            var objUserName = document.getElementById('txtLoginID');
            var objLogin = args.Value;
            var Index = -1;
            if (objLogin.length == 0)
                Index = 0;
            if (Index == -1) {
                args.IsValid = true;
                objUserName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage;
                objUserName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationPassword(val, args) {
            var errorMessage = document.getElementById('hinhPassword').value;
            var objUserPassword = document.getElementById('txtPassword');
            var objPassword = args.Value;
            var Index = -1;
            if (objPassword.length == 0)
                Index = 0;
            if (Index == -1) {
                args.IsValid = true;
                objUserPassword.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage;
                objUserPassword.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }

        function SelectSites(txtsites, hinhsites, hinhFreezeMode) {
            var strTxtSites = document.getElementById(txtsites).value;
            var strSiteIDs = document.getElementById(hinhsites).value;
            if (strTxtSites == "")
                strSiteIDs = "";
            var fieldtest = '../Sites/SitesPopup.aspx?SelectionMode=M&FromPage=BulkEsignRevoke&ctlId=' + hinhsites + '&ctlTxt=' + txtsites + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites + '&BulkEsignMode=' + document.getElementById('<%=hinhMode.ClientID%>').value;
            ShowPopup(700, 400, fieldtest)
            return false;
        }

        function SelectSubjects(txtsubjects, hinhsubjects) {
            var strTxtSubjectIds = document.getElementById(txtsubjects).value;
            var strCRFObjectIDs = document.getElementById(hinhsubjects).value;
            fieldtest = '../Subjects/SubjectListPopUp.aspx?ctlId=' + hinhsubjects + '&ctlTxt=' + txtsubjects + '&CrfObjectIds=' + strCRFObjectIDs + '&SubjectIDs=' + strTxtSubjectIds + '&BulkEsignMode=' + document.getElementById('<%=hinhMode.ClientID%>').value;
            //var temp = open(fieldtest, '', 'width=700,height=400 ,screenX=100,screenY=150,left=50,top=150,toolbar=1,scrollbars=1');
            ShowPopup(700, 400, fieldtest)
            return false;
        }
        function Enable(obj, txtSites, cmdSites) {
            if (document.getElementById(obj).value == "rbSites") {
                document.getElementById(txtSites).value = "";
                document.getElementById(obj).checked = true;
                document.getElementById(cmdSites).disabled = false;
                document.getElementById('<%=cmdSelectSubjects.ClientID%>').disabled = true;
                document.getElementById('<%=txtSubjectIDs.ClientID%>').value = "";
                document.getElementById('<%=hinhCRFObjectIDs.ClientID%>').value = "";
            }
            else {
                document.getElementById(txtSites).value = "";
                document.getElementById(obj).checked = true;
                document.getElementById(cmdSites).disabled = false;
                document.getElementById('<%=cmdSelectSites.ClientID%>').disabled = true;
                document.getElementById('<%=txtSiteIDs.ClientID%>').value = "";
                document.getElementById('<%=hinhSiteIDs.ClientID%>').value = "";
            }
            document.getElementById('<%=txtLoginID.ClientID%>').value = "";
            document.getElementById('<%=txtPassword.ClientID%>').value = "";
        }

        function Validate() {
            var t = true;
            var message = "";
            var status = document.getElementById('<%=hinhMode.ClientID%>').value;
            var errorMessage1 = document.getElementById('<%=hinhErrMsg.ClientID%>').value.split('|');
            var errorMessage2 = document.getElementById('<%=hinhErrMsg1.ClientID%>').value.split('|');
            var errorMessage3 = document.getElementById('<%=hinhConfirmMsg.ClientID%>').value.split('|');
            document.getElementById('<%=lblStatusMsg.ClientID%>').innerHTML = "";


            if (document.getElementById('<%=rbSites.ClientID%>').checked == false && document.getElementById('<%=rbSubjects.ClientID%>').checked == false) {
                if (status == "E")
                    document.getElementById('<%=lblStatusMsg.ClientID%>').innerHTML = errorMessage1[0];
                    
                else
                    document.getElementById('<%=lblStatusMsg.ClientID%>').innerHTML = errorMessage1[1];
                return false;
            }

            if (document.getElementById('<%=rbSites.ClientID%>').checked == true && document.getElementById('<%=txtSiteIDs.ClientID%>').value == "") {
                if (status == "E")
                    document.getElementById('<%=lblStatusMsg.ClientID%>').innerHTML = errorMessage2[0];
                else
                    document.getElementById('<%=lblStatusMsg.ClientID%>').innerHTML = errorMessage2[1];
                return false;
            }
            if (document.getElementById('<%=rbSubjects.ClientID%>').checked == true && document.getElementById('<%=txtSubjectIDs.ClientID%>').value == "") {
                if (status == "E")
                    document.getElementById('<%=lblStatusMsg.ClientID%>').innerHTML = errorMessage2[2];
                else
                    document.getElementById('<%=lblStatusMsg.ClientID%>').innerHTML = errorMessage2[3];
                return false;
            }
            if (document.getElementById('<%=txtLoginID.ClientID%>').value == "") {
                document.getElementById('<%=lblStatusMsg.ClientID%>').innerHTML = document.getElementById('<%=hinhLoginID.ClientID%>').value;
                return false;
            }
            if (document.getElementById('<%=txtPassword.ClientID%>').value == "") {
                document.getElementById('<%=lblStatusMsg.ClientID%>').innerHTML = document.getElementById('<%=hinhPassword.ClientID%>').value;
                return false;
            }

            if (document.getElementById('<%=rbSubjects.ClientID%>').checked == true) {
                if (status == "E")
                    message = errorMessage3[2];
                else
                    message = errorMessage3[3]
            }
            else if (document.getElementById('<%=rbSites.ClientID%>').checked == true) {
                if (status == "E")
                    message = errorMessage3[0];
                else
                    message = errorMessage3[1];
            }
            if (!confirm(message)) {
                t = false;
            }
            else {
                t = true;
            }





            return t;
        }

    </script>
</asp:Content>

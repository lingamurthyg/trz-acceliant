<%@ Page Title="" Language="C#" MasterPageFile="SDTM.Master" AutoEventWireup="true" CodeBehind="SdtmExport.aspx.cs" Inherits="Acceliant.SDTM.SdtmExport" %>

<asp:Content ID="ContentSdtmExport" ContentPlaceHolderID="cphSDTM" runat="server">
    <script type="text/javascript" src="../Scripts/jquery-2.1.3.js"></script>
    <script language="javascript" type="text/javascript">
        function ValidateCodelist() {
            var selectdrpdown = "<%=cboFileType.ClientID%>";
            var e = document.getElementById(selectdrpdown);
            var strUser = e.options[e.selectedIndex].text;
            if (strUser != "sas") {
                alert("Codelists can be able to export only in sas format.");
                return false;
            }
        }
        function SiteSelected() {
            if (document.getElementById("<%=radExportBySite.ClientID%>").checked == true) {
                document.getElementById("<%=txtSubjectIDs.ClientID%>").value = '';
                document.getElementById("<%=txtSubjectIDs.ClientID%>").readOnly = true;
                document.getElementById("<%=txtSiteIDs.ClientID%>").readOnly = false;
                document.getElementById("<%=cmdSelectSite.ClientID%>").disabled = false;
            }
        }
        function SubjectSelected() {
            if (document.getElementById("<%=radExportBySubject.ClientID%>").checked == true) {
                document.getElementById("<%=txtSiteIDs.ClientID%>").value = '';
                document.getElementById("<%=hinhSiteIDs.ClientID%>").value = '';
                document.getElementById("<%=txtSiteIDs.ClientID%>").readOnly = true;
                document.getElementById("<%=txtSubjectIDs.ClientID%>").readOnly = false;
                document.getElementById("<%=cmdSelectSite.ClientID%>").disabled = true;
            }
        }

        function openSiteWindow(txtClientId, valClientId) {
            var SiteIds;
            var SiteIdentifier;
            var fieldtest;
            SiteIds = document.getElementById(valClientId).value;
            SiteIdentifier = document.getElementById(txtClientId).value;
            fieldtest = '../Sites/SitesPopup.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&SiteIDs=' + SiteIds + '&SiteIdentifiers=' + SiteIdentifier + '&SelectionMode=M';
            ShowPopup(720, 400, fieldtest);
            return false;
        }
        function ClientValidationSiteIDs(val, args) {
            var objSiteIDs = document.getElementById('<%=txtSiteIDs.ClientID%>');
                var errorMessage = document.getElementById('<%=hinhSiteIDsErrMsg.ClientID%>').value.split('|');
                var Index = -1;
                var givenSiteID = objSiteIDs.value;
                var arrgivenSiteID = givenSiteID.split(",");
                if (givenSiteID.length > 0) {
                    var arr = givenSiteID;
                    var arr1 = arr.split(",");
                    var unique1 = $.unique(arr1.sort());
                    objSiteIDs.value = unique1;
                    if (arr1 != unique1) {
                        Index = 0;
                    }
                }

                if (Index == -1) {
                    args.IsValid = true;
                    objSiteIDs.className = 'textBox';
                }
                else {
                    val.errormessage = errorMessage[Index];
                    objSiteIDs.className = 'ValidtionStyle';
                    args.IsValid = false;
                }
                return;
        }
        function ClientValidationSubjectIDs(val, args) {
            var objSubjectIDs = document.getElementById('<%=txtSubjectIDs.ClientID%>');
            var errorMessage = document.getElementById('<%=hinhSubjectIDsErrMsg.ClientID%>').value.split('|');
            var Index = -1;
            var givenSubID = objSubjectIDs.value;
            var arrgivenSubID = givenSubID.split(",");
            if (givenSubID.length > 0) {

                var arr = givenSubID;

                var arr1 = arr.split(",");
                var unique1 = $.unique(arr1.sort());
                objSubjectIDs.value = unique1;
                if (arr1 != unique1) {
                    Index = 0;
                }
            }

            if (!HasSpecialCharactersWithoutComma(objSubjectIDs.value))
                Index = 1;

            if (Index == -1) {
                args.IsValid = true;
                objSubjectIDs.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objSubjectIDs.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }

    </script>
    <asp:Panel ID="pnlMessage" runat="server">
        <table width="100%" cellpadding="0" cellspacing="0" style="height: 30px;">
            <tr valign="middle">
                <td align="left" valign="middle">
                    <asp:Label ID="lblDeployedMsg" runat="server" Style="font-size: 21px" SkinID="Note"></asp:Label><br />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlPageDetail" runat="server">
        <table width="100%" cellpadding="0" cellspacing="0" style="height: 510px;">
            <tr>
                <td>
                    <table align="center" width="97%" cellpadding="0" cellspacing="0" style="height: 510px;">
                        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
                          {
                        %>
                        <tr style="height: 60px">
                            <td></td>
                        </tr>
                        <%} %>
                        <tr>
                            <td>
                                <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td valign="bottom">
                                            <table cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td valign="bottom">
                                                        <br />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                                    </td>
                                                    <td style="width: 80%" valign="bottom">&nbsp;&nbsp;<asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td align="left" style="width: 19%">
                                            <asp:Label ID="lblMsgMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <span>
                                    <asp:ValidationSummary ID="vsumExport" runat="server" CssClass="mandatory" />
                                </span>
                            </td>
                        </tr>
                        <tr valign="top">
                            <td valign="top">
                                <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td align="left" valign="middle" align="center">
                                            <!--<div style="overflow: auto; height: 390px;">-->
                                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                <tr style="height: 20px;">
                                                    <td></td>
                                                </tr>
                                                <tr style="height: 20px;">
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table width="99%" border="0" cellspacing="0" cellpadding="0">
                                                            <tr style="width: 30%; height: 20px;">
                                                                <td colspan="2" class="box_header">&nbsp;<asp:Label ID="lblFileType" runat="server" SkinID="DashboardText"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="45%">
                                                                    <asp:Label ID="lblSelectFileType" runat="server" Style="float: left" SkinID="FieldText"></asp:Label>
                                                                    &nbsp;&nbsp; &nbsp;&nbsp;
                                                        <asp:DropDownList ID="cboFileType" Style="float: none" runat="server"></asp:DropDownList>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr style="height: 20px;">
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table width="99%" border="0" cellspacing="0" cellpadding="2">
                                                            <tr style="width: 30%; height: 20px;">
                                                                <td class="box_header">&nbsp;<asp:Label ID="lblExportBy" runat="server" SkinID="DashboardText"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <table>
                                                                        <tr>
                                                                            <td width="15%">
                                                                    <asp:RadioButton ID="radExportBySite" GroupName="grpExportBy" runat="server" Checked="True" />
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtSiteIDs" runat="server" Width="200px"></asp:TextBox>
                                                                    <asp:HiddenField ID="hinhSiteIDs" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:CustomValidator ID="vcstSiteIDs" runat="server" ClientValidationFunction="ClientValidationSiteIDs"
                                                                        ControlToValidate="txtSiteIDs" CssClass="mandatory" ValidateEmptyText="True"
                                                                        Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                    <asp:HiddenField ID="hinhSiteIDsErrMsg" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Button ID="cmdSelectSite" runat="server" CausesValidation="False" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="20%">
                                                                    <asp:RadioButton ID="radExportBySubject" GroupName="grpExportBy" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtSubjectIDs" runat="server" Width="200px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:CustomValidator ID="vcstSubjectIDs" runat="server" ClientValidationFunction="ClientValidationSubjectIDs"
                                                                        ControlToValidate="txtSubjectIDs" CssClass="mandatory" ValidateEmptyText="True"
                                                                        Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                </td>
                                                                <td>
                                                                    <asp:HiddenField ID="hinhSubjectIDsErrMsg" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="4">&nbsp;<asp:Label ID="lblExportFilterMessage" runat="server" SkinID="Note"></asp:Label>
                                                                </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>                                                                
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr style="height: 20px;">
                                                    <td></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="height: 20px;" valign="top">
                            <td valign="top">
                                <table width="20%" cellpadding="2" cellspacing="0" border="0">
                                    <tr valign="top">
                                        <td valign="top">
                                            <asp:Button ID="cmdSave" runat="server" OnClick="cmdSave_Click" />
                                            <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="False" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="height: 50px;">
                            <td></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>

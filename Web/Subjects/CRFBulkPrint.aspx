<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="CRFBulkPrint.aspx.cs" Inherits="Acceliant.Subjects.CRFBulkPrint" %>
<asp:Content ID="CRFBulkPrintContent" ContentPlaceHolderID="cphSubjects" runat="server">
<script language="javascript" type="text/javascript">
    function Enable(obj, txtSites, cmdSites) {
        if (document.getElementById(obj).value == "rbAll") {
            document.getElementById(txtSites).value = "";
            document.getElementById(obj).checked = true;
            document.getElementById(txtSites).value = "";
            document.getElementById(cmdSites).disabled = true;
            document.getElementById('<%=cmdSelectSubjects.ClientID%>').disabled = true; 
            document.getElementById('<%=cmdSelectSites.ClientID%>').disabled = true; 
            document.getElementById('<%=txtSiteIDs.ClientID%>').value = "";
            document.getElementById('<%=hinhSiteIDs.ClientID%>').value = "";
            document.getElementById('<%=txtSubjectIDs.ClientID%>').value = "";
            document.getElementById('<%=hinhCRFObjectIDs.ClientID%>').value = "";
        }
        else if (document.getElementById(obj).value == "rbSites") {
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
    }
    function SelectSites(txtsites, hinhsites) {
        var strTxtSites = document.getElementById(txtsites).value;
        var strSiteIDs = document.getElementById(hinhsites).value;
        var fieldtest = '../Sites/SitesPopup.aspx?SelectionMode=M&ctlId=' + hinhsites + '&ctlTxt=' + txtsites + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites;
        //var temp = open(fieldtest, '', 'width=700,height=400 ,screenX=100,screenY=150,left=50,top=150,toolbar=1,scrollbars=1');
        ShowPopup(700, 400, fieldtest)
        return false;
    }
    function SelectSubjects(txtsubjects, hinhsubjects) {
        var strTxtSubjectIds = document.getElementById(txtsubjects).value;
        var strCRFObjectIDs = document.getElementById(hinhsubjects).value;
        fieldtest = '../Subjects/SubjectListPopUp.aspx?ctlId=' + hinhsubjects + '&ctlTxt=' + txtsubjects + '&CrfObjectIds=' + strCRFObjectIDs + '&SubjectIDs=' + strTxtSubjectIds + '&FromPage=CRFBulkPrint';
        //var temp = open(fieldtest, '', 'width=700,height=400 ,screenX=100,screenY=150,left=50,top=150,toolbar=1,scrollbars=1');
        ShowPopup(700, 400, fieldtest)
        return false;
    }

</script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width:22px;height:22px;" />
                                    </td>
                                    <td class="tdnowrap" valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                    </td>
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
                                    <td>
                                        &nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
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
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 25%;" align="left" cellpadding="0" cellspacing="0" class="table_border"
                                border="0">
                                <tr>
                                    <td class="subheader dyn-color" align="right">
                                        <table border="0" cellpadding="0" cellspacing="3" style="width: 20%">
                                            <tr valign="middle">
                                                <td align="right">
                                                    <asp:Button ID="cmdPrintLog" runat="server" OnClick="cmdPrintLog_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 3px;">
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 45%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td class="tdnowrap" style="width: 25%" align="left">
                                                                <!--- Site Status---->
                                                                <table style="width: 70%" align="left" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td class="box_header">
                                                                            <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="width: 85%">
                                                                                        <asp:Label ID="lbllegend" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                        <td class="tdnowrap">
                                                                            <table class="userdetails_content" style="width: 100%; height: 150px" cellspacing="0"
                                                                                cellpadding="0" border="0">
                                                                                <tr class="dashboard_content">
                                                                                    <td class="tdnowrap">
                                                                                        <table style="width: 100%" cellpadding="5" cellspacing="0" border="0">
                                                                                            <tr>
                                                                                                <td class="tdnowrap" width="35%" align="left">
                                                                                                    <asp:RadioButton ID="rbAll" runat="server" Checked="true" GroupName="Site" />
                                                                                                </td>
                                                                                                <td class="tdnowrap" width="40%" align="left">
                                                                                                </td>
                                                                                                <td class="tdnowrap" width="25%" valign="middle" align="left">
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr valign="bottom">
                                                                                                <td class="tdnowrap" valign="middle" width="35%" align="left">
                                                                                                    <asp:RadioButton ID="rbSites" runat="server" GroupName="Site" />
                                                                                                </td>
                                                                                                <td class="tdnowrap" width="40%" valign="middle" align="left">
                                                                                                    <asp:TextBox ID="txtSiteIDs" runat="server" Height="70px" Width="200px" TextMode="MultiLine"
                                                                                                        Rows="5" ReadOnly="true"></asp:TextBox>
                                                                                                </td>
                                                                                                <td class="tdnowrap" width="25%" valign="bottom" align="left">
                                                                                                    <asp:Button ID="cmdSelectSites" runat="server" Enabled="false" />
                                                                                                </td>
                                                                                            </tr>
                                                                                                 <tr valign="bottom">
                                                                                                <td class="tdnowrap" valign="middle" width="35%" align="left">
                                                                                                    <asp:RadioButton ID="rbSubjects" runat="server" GroupName="Site" />
                                                                                                </td>
                                                                                                <td class="tdnowrap" width="40%" valign="middle" align="left">
                                                                                                    <asp:TextBox ID="txtSubjectIDs" runat="server" Height="70px" Width="200px" TextMode="MultiLine"
                                                                                                        Rows="5" ReadOnly="true"></asp:TextBox>
                                                                                                </td>
                                                                                                <td class="tdnowrap" width="25%" valign="bottom" align="left">
                                                                                                    <asp:Button ID="cmdSelectSubjects" runat="server" Enabled="false" />
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr valign="bottom">
                                                                                                <td class="tdnowrap" width="35%" valign="middle" align="left">
                                                                                                </td>
                                                                                                <td class="tdnowrap" width="40%" align="left">
                                                                                                    <asp:CheckBox ID="chkAudit" runat="server" SkinID="CodingChkBox" />
                                                                                                </td>
                                                                                                <td class="tdnowrap" width="25%" valign="middle" align="left">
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
                                                                <!--- end of Site Status--->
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
                                        <table width="100%" cellpadding="3" cellspacing="1" border="0">
                                            <tr>
                                                <td>
                                                    <asp:Button ID="cmdPrint" runat="server" OnClick="cmdPrint_Click" />
                                                    <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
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
    <asp:HiddenField ID="hinhSiteIDs" runat="server"/>
      <asp:HiddenField ID="hinhCRFObjectIDs" runat="server"/>
</asp:Content>

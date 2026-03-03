<%@ Page Title="" Language="C#" MasterPageFile="Document.master" AutoEventWireup="true" CodeBehind="CopyCheckList.aspx.cs" Inherits="Acceliant.Documents.CopyCheckList" %>
<asp:Content ID="CopyCheckList" ContentPlaceHolderID="cphAdmin" runat="server">
    <script src='../Scripts/Common.js' language="javascript" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        function SelectSites(txtsites, hinhsites) {
            var strTxtSites = document.getElementById(txtsites).value;
            var strSiteIDs = document.getElementById(hinhsites).value;
            var fieldtest = '../Sites/SitesPopup.aspx?SelectionMode=M&ctlId=' + hinhsites + '&ctlTxt=' + txtsites + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites;
            ShowPopup(720, 400, fieldtest);
            return false;
        }
        function ClientValidationCreateCheckList(val, args) {
            var objCheckListName = document.getElementById('<%=txtSiteList.ClientID%>');
            var Index = -1;
            var Folder = args.Value;
            if (Folder.length == 0)
                Index = 0;
            if (Index == -1) {
                args.IsValid = true;
                objCheckListName.className = 'textBox';
            }
            else {
                val.errormessage = '<%=strErrorMsg%>';
                objCheckListName.className = 'ValidtionStyle';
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
                                        <img src="../images/copychecklist.png" style="width: 20px; height: 20px;" />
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
                                <asp:ValidationSummary ID="vsumCreateFolder" runat="server" CssClass="mandatory" />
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
                                                                            <asp:Label ID="lblCreateCheckListIn" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                                    </td>
                                                                                    <td class="tdnowrap" colspan="5">
                                                                                        <asp:label id="lblCopySelected" runat="server" SkinID="FieldText"></asp:label>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                 <td style="width: 1%">
                                                                                        </td>
                                                                                        <td colspan="5" class="tdnowrap">
                                                                                            <asp:label id="lblDuplicateCheckList" runat="server" SkinID="FieldText"></asp:label>
                                                                                        </td>
                                                                                
                                                                                </tr>
                                                                                <tr>
                                                                                <td style="width: 1%">
                                                                                        <span class="mandatoryText">*</span>
                                                                                    </td>
                                                                                    <td style="width: 25%; height: 25px" class="tdnowrap" align="left">
                                                                                        <asp:label id="lblCopyTo" runat="server" SkinID="FieldText"></asp:label>
                                                                                        <asp:label id="lblSiteID" runat="server" SkinID="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td style="width: 1%">
                                                                                        <asp:textbox id="txtSiteList" runat="server" width="200px" causesvalidation="True"></asp:textbox>
                                                                                    </td>
                                                                                    <td valign="middle" class="tdnowrap">
                        
                                                                                        <asp:button id="cmdSelectSites" runat="server" text="Button" />
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        <asp:customvalidator id="vcstCheckListName" runat="server" clientvalidationfunction="ClientValidationCreateCheckList"
                                                                                            controltovalidate="txtSiteList" cssclass="mandatory" validateemptytext="True"
                                                                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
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
                                                      <asp:button id="cmdCopy" runat="server" onclick="cmdCopy_Click" />
                                                </td>
                                                <td valign="top">
                                                    <asp:button id="cmdCancel" runat="server" causesvalidation="False" onclick="cmdCancel_Click" />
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
    <asp:hiddenfield id="hinhErrorMesg" runat="server" />
    <asp:hiddenfield id="hinhSiteIDs" runat="server" />
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="Sites.Master" AutoEventWireup="true" CodeBehind="SiteCRFConfigure.aspx.cs" Inherits="Acceliant.Sites.SiteCRFConfigure" %>
<asp:Content ID="SiteCRFConfigureContent" ContentPlaceHolderID="cphSite" runat="server">
<script language="javascript" type="text/javascript">   
    function Reset(TxtID, SiteIDs) {
        document.getElementById("<%=lblStatusMsg.ClientID%>").innerHTML = "";
        document.getElementById(TxtID).value = "";
        document.getElementById(SiteIDs).value = "";
        return false;
    }
    function SelectAll(VersionID, hinhSiteIdentifiers, TxtID, SiteIDs, PriorVersionMsg, SitesNullMsg) {
        document.getElementById("<%=lblStatusMsg.ClientID%>").innerHTML = "";
        var strSites = hinhSiteIdentifiers;
        document.getElementById(SiteIDs).value = "";
        t = confirm(PriorVersionMsg);
        if (t == true) {
            if (strSites == '') {
                alert(SitesNullMsg);                
            }
            strSites = strSites.substring(0, strSites.length);
            document.getElementById(TxtID).value = strSites;
            return false;
        }
        return false;
    }
    function SelectSites(VersionID, TxtID, SiteIDs) {
        document.getElementById("<%=lblStatusMsg.ClientID%>").innerHTML = "";
        var strTxtSites = document.getElementById(TxtID).value;
        var strSiteIDs = document.getElementById(SiteIDs).value;
        var URL = '../Sites/SiteListCRFConfigPopup.aspx?SelectedVersion=' + VersionID + '&ctlId=' + SiteIDs + '&ctlTxt=' + TxtID + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites;
        ShowPopup(700, 500, URL)
        return false;
    }
    function Checked(CheckVal) {
        if (CheckVal == true) {
            document.getElementById("<%=hinhMigration.ClientID%>").value = 1;
        }
        else {
            document.getElementById("<%=hinhMigration.ClientID%>").value = 0;
        }
        return false;
    }
    function Apply(VersionID, MigrationFlag, QueryFlag, hinhSiteIdentifiers, TxtID, SelectedRow) {
        var strTxtSites = document.getElementById(TxtID).value;        
        document.getElementById("<%=hinhSelectedSites.ClientID%>").value = strTxtSites;
        document.getElementById("<%=hinhSelectedVersion.ClientID%>").value = VersionID;
        document.getElementById("<%=hinhMigration.ClientID%>").value = 1;
        document.getElementById("<%=hinhQuery.ClientID%>").value = QueryFlag;
        document.getElementById("<%=hinhUpdateSiteIdentifier.ClientID%>").value = hinhSiteIdentifiers;
        document.getElementById("<%=hinhSelectedRow.ClientID%>").value = SelectedRow;
        
        return true;  
    }
</script>
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/sitecrfconfig.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        &nbsp;<asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                        <asp:ValidationSummary ID="vsumGroups" runat="server" class="mandatory" />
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
                            <table style="width: 60%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 25%" align="left">
                                        <table style="width: 80%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblHeader" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                            <td valign="top">
                                                                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                                                                    <asp:Panel ID="pnlNoVersions" runat="server">
                                                                        <tr valign="top" align="left">
                                                                            <td width="25%" valign="top">
                                                                                <asp:Label ID="lblNoVersions" runat="server" SkinID="FieldText"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </asp:Panel>
                                                                    <asp:Repeater ID="rptSiteCRFConfigure" runat="server" OnItemDataBound="rptSiteCRFConfigure_ItemDataBound">
                                                                        <HeaderTemplate>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <tr>
                                                                                <td height="10px">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td width="15%" align="center">
                                                                                    <asp:Label ID="lblVersionID" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                                <td width="32%">
                                                                                    <asp:TextBox ID="txtSelectSites" runat="server" TextMode="MultiLine" Height="75px"
                                                                                        Width="400px" ReadOnly="true"></asp:TextBox>
                                                                                </td>
                                                                                <td width="1%">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td width="15%">
                                                                                </td>
                                                                                <td width="32%">
																					<table style="width: 100%" cellpadding="1" cellspacing="0" border="0">
																						<tr>
																							<td align="left">
																								<asp:Button ID="cmdApply" runat="server" OnClick="cmdApply_Click" />
																							</td>
																							<td align="right">
																								<asp:Button ID="cmdSelectAll" runat="server" />
																								<asp:Button ID="cmdSelectSites" runat="server" />                                                                                    
																								<asp:Button ID="cmdReset" runat="server" />
																								<asp:HiddenField ID="hinhSiteIdentifiers" runat="server" />
																								<asp:HiddenField ID="hinhSiteIDs" runat="server" />
																							</td>
																						</tr>
																					</table>																				
                                                                                    
                                                                                </td>
                                                                                <td width="1%">
                                                                                </td>
                                                                            </tr>
                                                                            <asp:Panel ID="pnlStatus" runat="server">
                                                                                <tr>
                                                                                    <td width="15%">
                                                                                    </td>
                                                                                    <td width="32%">
                                                                                        <asp:Label ID="lblMigrate" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        <asp:RadioButton ID="rbMigrateyes" runat="server" Text="Yes" GroupName="Migration" />
                                                                                        <asp:RadioButton ID="rbMigrateno" runat="server" Text="No" GroupName="Migration" />
                                                                                    </td>
                                                                                    <td width="1%">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td width="15%">
                                                                                    </td>
                                                                                    <td width="32%" align="left">
                                                                                        <asp:Label ID="lblForceQuery" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        <asp:RadioButton ID="rbforceyes" runat="server" Text="Yes" GroupName="ForceQuery" />
                                                                                        <asp:RadioButton ID="rbforceno" runat="server" Text="No" GroupName="ForceQuery" />
                                                                                    </td>
                                                                                    <td width="1%">
                                                                                    </td>
                                                                                </tr>
                                                                            </asp:Panel>
                                                                        </ItemTemplate>
                                                                        <FooterTemplate>
                                                                        </FooterTemplate>
                                                                    </asp:Repeater>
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
                </table>
            </td>
        </tr>
        <tr>
            <td style="width: 50%" valign="top">
                <table width="60%" cellpadding="2" cellspacing="0" border="0">
                    <tr>
                        <td>
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="lblMsg" runat="server" SkinID="Note"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table width="100%" cellpadding="3" cellspacing="1" border="0">
        <tr>
            <td width="1%">
            </td>
            <td>
                <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
            </td>
        </tr>
    </table>    
 <asp:HiddenField ID="hinhSites" runat="server" />
 <asp:HiddenField ID="hinhVersions" runat="server" />
 <asp:HiddenField ID="hinhMigration" runat="server" />
 <asp:HiddenField ID="hinhQuery" runat="server" />
 <asp:HiddenField ID="hinhSelectedVersion" runat="server" />
 <asp:HiddenField ID="hinhUpdateSiteIdentifier" runat="server" />
 <asp:HiddenField ID="hinhSelectedSites" runat="server" />
<asp:HiddenField ID="hinhSelectedRow" runat="server" />
</asp:Content>

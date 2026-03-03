<%@ Page Title="" Language="C#" MasterPageFile="AccePRO.master" AutoEventWireup="true" CodeBehind="EProImportPatients.aspx.cs" Inherits="Acceliant.AccePRO.EProImportPatients" %>
<asp:Content ID="EProImportPatientsContent" ContentPlaceHolderID="cphePRO" runat="server">
<script type="text/javascript" language="javascript">
        function DownloadFile(filepath) {
            url = "../DownloadFile.aspx?FilePath=" + filepath;
            var obtemp = open(url, '', 'width=400,height=400,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
        }
    </script>
<table width="100%" cellpadding="0" cellspacing="0" style="height: 100%;">
<tr>
<td>
<table align="center" width="97%" cellpadding="0" cellspacing="0" style="height: 100%;">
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
                    <table style="width: 99%;" align="center" cellpadding="0" cellspacing="0" border="0">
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
                                            &nbsp;&nbsp;<asp:label id="lblHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="left" style="width: 19%">
                                <asp:label id="lblMsgMandatory" runat="server" skinid="MandatoryText"></asp:label>
                            </td>
                        </tr>
                    </table>
            </td>
        </tr>        
        <tr>
            <td valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 20px;" valign="top">
                        <td colspan="3" valign="top">
                            <table width="28%" cellpadding="2" cellspacing="0" border="0">
                                <tr valign="top">
                                    <td valign="top">
                                        &nbsp;
                                        <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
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
                                                                <asp:Label ID="lblImportLegend" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                        <td style="width: 14%">
                                                                            <asp:Label ID="lblImport" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 2%">
                                                                            <asp:Label ID="lblSeperator1" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 84%">
                                                                            <asp:HiddenField ID="hinhImportErrMsg" runat="server" />
                                                                            <asp:FileUpload ID="hinfExcelImport" runat="server" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                        </td>
                                                                        <td>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td>
                                                                            <asp:Button ID="cmdImport" runat="server" onclick="cmdImport_Click" />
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
                                <tr>
                                <td align="left">
                                    <table width="60%" border="0" cellspacing="0" cellpadding="0">
                                        <tr>
                                            <td class="fonth">
                                                <asp:Label ID="lblDownloadTemplate" runat="server" CssClass="PageText"></asp:Label>
                                                <asp:LinkButton ID="lkbImportFile" runat="server" CssClass="LinkStyleBold"></asp:LinkButton>
                                            </td>
                                            <tr>
	                                        <td align="left">
                                            <asp:Label ID="lblReadBefImport" runat="server" SkinId="Note"></asp:Label>
                                            </td>
                                            </tr>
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
<asp:HiddenField ID="hinhTranId" runat="server" />
</asp:Content>

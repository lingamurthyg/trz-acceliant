<%@ Page Title="" Language="C#" MasterPageFile="Reports.master" AutoEventWireup="true"
    CodeBehind="ViewReport.aspx.cs" Inherits="Acceliant.Reports.ViewReport" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="ReportListContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function Close() {
            window.parent.close();
        }
        function SelectSites(txtsites, hinhsites) {
            var strTxtSites = document.getElementById(txtsites).value;
            var strSiteIDs = document.getElementById(hinhsites).value;
            var fieldtest = '../Sites/SitesPopup.aspx?SelectionMode=M&ctlId=' + hinhsites + '&ctlTxt=' + txtsites + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites;
            ShowPopup(720, 400, fieldtest);
            return false;
        }
        function ClearSites(txtsites, hinhsites) {
            document.getElementById(txtsites).value = "";
            document.getElementById(hinhsites).value = "";
        }
        function ClientValidation(val, cboFormat) {
            var objFormat;
            objFormat = document.getElementById(cboFormat);
            var sv = objFormat.options[objFormat.selectedIndex].value;
            if (sv == "Select") {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = val;
                return false;
            }
            else {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = '';
            }

            return true;
        }
    </script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 20px">
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%">
                                        <img src="../images/reportschedule.png" style="width: 20px; height: 20px;" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 29%;">
                                        <asp:Label ID="lblReportSchedule" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>                  
                    <tr>
                        <td>
                            <table width="100%" cellpadding="2" cellspacing="2" border="0">
                                <tr>
                                    <td align="left">
                                        &nbsp;<asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                    <td style="width: 10%" align="left">
                                        <asp:Button ID="cmdBack" runat="server" Text="Back" OnClick="cmdBack_Click" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 33px;">
                            &nbsp;<asp:Label ID="lblFormat" runat="server" SkinID="FieldText"></asp:Label>&nbsp;<asp:DropDownList
                                ID="cboFormat" runat="server">
                            </asp:DropDownList>
                            <asp:Button ID="cmdExport" runat="server" OnClick="cmdExport_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 350px; width: 70%">
                            &nbsp;<asp:PlaceHolder ID="plcHolder" runat="server"></asp:PlaceHolder>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="Reports.master" AutoEventWireup="true"
    CodeBehind="ReportDetails.aspx.cs" Inherits="Acceliant.Reports.ReportDetails" %>

<asp:Content ID="ReportListContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 20px">
            <td colspan="6">
                &#160;
            </td>
        </tr>
        <tr>
            <td style="width: 2%">
                &nbsp;
            </td>
            <td align="left" colspan="5">
                <table cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="pageImageIcon dyn-color">
                            <img src="../images/reportdetails.png" style="width: 20px; height: 20px;" />
                        </td>
                        <td colspan="3" class="tdnowrap">
                            &nbsp;&nbsp;<asp:Label ID="lblReportListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                            <asp:Label ID="lblReportName" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 20px">
            <td style="width: 2%">
                &nbsp;
            </td>
            <td colspan="5">
                &#160;
            </td>
        </tr>
        <tr style="height: 150px">
            <td colspan="6">
            <table style="width: 50%" border="0" cellspacing="0" cellpadding="0">
            <tr>
             <td style="width: 4%">
                            &nbsp;
                        </td>
                     <td colspan="5" class="box_header">
                            <asp:Label ID="lblEditSchedule" runat="server" SkinID="DashboardText"></asp:Label>
                        </td>
            </tr>
            <tr style="height:3px">
                <td colspan="6">
                </td>
            </tr>
                 
            <tr>

            <td style="width: 2%">
                &nbsp;
            </td>
            <td align="left" valign="top">
                <table style="width: 100%" class="userdetails_content" border="0" cellspacing="0" cellpadding="0">
                    
                    <tr style="height: 23px" class="dashboard_content">
                        <td style="width: 1%">
                            &nbsp;
                        </td>
                        <td style="width: 30%" align="left">
                            <asp:Label ID="lblFieldReportName" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 2%" class="PageText">
                        </td>
                        <td align="left" style="width: 70%">
                            <asp:Label ID="lblDBReportName" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 2%" colspan="2">
                            &nbsp;
                        </td>
                    </tr>
                    <tr style="height: 23px" class="dashboard_content">
                        <td style="width: 1%">
                        </td>
                        <td style="width: 30%" align="left">
                            <asp:Label ID="lblReportDefinition" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 2%">
                        </td>
                        <td align="left" style="width: 70%">
                            <asp:Label ID="lblDBReportDefinition" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 2%">
                            &nbsp;
                        </td>
                    </tr>
                    <tr style="height: 23px" class="dashboard_content">
                        <td style="width: 1%">
                        </td>
                        <td style="width: 30%" align="left">
                            <asp:Label ID="lblRenewalFrequency" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 2%">
                        </td>
                        <td align="left" style="width: 70%">
                            <asp:Label ID="lblDBRenewalFrequency" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 2%" colspan="2">
                            &nbsp;
                        </td>
                    </tr>
                    <tr class="dashboard_content">
                        <td style="width: 1%">
                        </td>
                        <td colspan="5" style="width: 40%" align="left">
                            <asp:Label ID="lblFilters" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr valign="top" style="height: 23px" class="dashboard_content">
                        <td style="width: 1%">
                        </td>
                        <td colspan="4" style="width: 40%; height: 32px" align="left">
                            <asp:BulletedList ID="bltFilterValues" SkinID="Bullet" runat="server">
                            </asp:BulletedList>
                        </td>
                        <td style="width: 1%">
                        </td>
                    </tr>
                    <tr valign="top" class="dashboard_content">
                        <td colspan="6">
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
            <tr>
         <td style="width: 2%">
                &nbsp;
            </td>
          <td class="box_footer">
                    &#160;
          </td>
        </tr>
            </table>
            </td>
        </tr>
        
        <tr valign="top">
        <td style="width: 1%">
                &nbsp;
            </td>
            <td colspan="4">
                <table border="0" style="width: 100%">
                    <tr valign="top">
                        <td style="width: 20%">
                            <asp:Button ID="cmdEditSchedule" runat="server" OnClick="cmdEditSchedule_Click" />
                            <asp:Button ID="cmdBack" runat="server" OnClick="cmdBack_Click" />
                        </td>
                        <td colspan="5">
                            &nbsp;
                        </td>
                         </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

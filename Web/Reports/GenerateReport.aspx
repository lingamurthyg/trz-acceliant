<%@ Page Title="" Language="C#" MasterPageFile="Reports.master" AutoEventWireup="true"
    CodeBehind="GenerateReport.aspx.cs" Inherits="Acceliant.Reports.GenerateReport" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="ReportListContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function DownloadFile() {
            var _objPath;
            _objPath = document.getElementById('<%=hinhFilePath.ClientID%>').value;
            window.open('../DownloadFile.aspx?FilePath=' + _objPath, 'DownloadWindow', 'width=530,height=450,scrollbars,resizable');
            return;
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
    <script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
    <table style="width: 100%; height: 400px" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 20px">
            <td>&nbsp;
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
                                    <td valign="bottom" align="right" style="width: 70%;">&nbsp;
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
                            <table style="width: 100%" cellpadding="0" cellspacing="0" border="0" class="table_border">
                                <tr class="subheader dyn-color">
                                    <td>
                                        <table cellpadding="2" cellspacing="2" align="left" border="0">
                                            <tr>
                                                <td style="width: 10%" class="tdnowrap">
                                                    <asp:Label ID="lblFilterOptional" runat="server" SkinID="DashboardText"></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 3px;">
                                    <td></td>
                                </tr>
                                <asp:Panel ID="pnlFilter" runat="server">
                                    <tr valign="top">
                                        <td>
                                            <table width="100%" style="margin-top: 1px" cellpadding="4" cellspacing="1" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:GridView ID="dbgReportFilter" runat="server" SkinID="RegularGridView" Width="100%"
                                                            EmptyDataRowStyle-CssClass="SearchMsg" OnRowDataBound="dbgReportFilter_RowDataBound"
                                                            ShowHeader="False">
                                                            <Columns>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblField" Width="50" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="25%" HorizontalAlign="Left" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtFilter" Width="225" ReadOnly="true" runat="server"></asp:TextBox><asp:HiddenField
                                                                            ID="hinhParameterID" runat="server" />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="25%" HorizontalAlign="Left" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="cboDataType" runat="server">
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="10%" HorizontalAlign="Left" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="cboOperator" runat="server">
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="10%" HorizontalAlign="Left" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblValue" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="10%" HorizontalAlign="Left" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtValue" Width="150" runat="server"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="20%" HorizontalAlign="Left" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Button ID="cmdSelectSites" runat="server" />&nbsp;&nbsp;<asp:Button ID="cmdClear"
                                                                            runat="server" />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="10%" HorizontalAlign="Left" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                            <FooterStyle BorderStyle="None" />
                                                            <RowStyle CssClass="RowColor1" />
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="height: 19px;">&nbsp;<asp:Label ID="lblDateFormat" runat="server" SkinID="FieldText"></asp:Label>
                                        </td>
                                    </tr>
                                </asp:Panel>
                                <tr>
                                    <td align="left">
                                        <asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table style="width: 100%" cellpadding="2" cellspacing="2" border="0">
                                            <tr>
                                                <td style="width: 5%">
                                                    <asp:Button ID="cmdGenerateReport" runat="server" OnClick="cmdGenerateReport_Click" />
                                                </td>
                                                <td style="width: 7%">
                                                    <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
                                                </td>
                                                <td style="width: 65%">&nbsp;
                                                </td>
                                                <td align="right" style="width: 25%">
                                                    <asp:Label ID="lblFormat" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                                <td style="width: 5%">
                                                    <asp:DropDownList ID="cboFormat" runat="server">
                                                    </asp:DropDownList>
                                                </td>
                                                <td style="width: 5%">
                                                    <asp:Button ID="cmdExport" runat="server" OnClick="cmdExport_Click" />
                                                    <CR:CrystalReportViewer ID="crystalReportView" runat="server" AutoDataBind="true"
                                                        Visible="false" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 300px; width: 100%">
                                        <asp:PlaceHolder ID="plcHolder" runat="server"></asp:PlaceHolder>
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                </td>
            </tr>
        </table>
                <asp:HiddenField ID="hinhSiteIDs" runat="server" />
                <asp:HiddenField ID="hinhFilePath" runat="server" />
</asp:Content>

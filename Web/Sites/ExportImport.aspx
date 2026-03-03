<%@ Page Title="" Language="C#" MasterPageFile="Sites.Master" AutoEventWireup="true" CodeBehind="ExportImport.aspx.cs" Inherits="Acceliant.Sites.ExportImport" %>
<asp:Content ID="ExpImpContent" ContentPlaceHolderID="cphSite" runat="server">
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 98%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/exportimport.png" style="width: 20px; height: 20px;" alt="" />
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
                                        <asp:Label ID="lblSummary" runat="server"></asp:Label>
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
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 25%; height: 50px" align="left">
                                        <table style="width: 50%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 80%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblLegend" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                    <table class="userdetails_content" style="width: 100%; height: 100px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td>
                                                                <table style="width: 96%" cellpadding="8" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td width="1%">
                                                                            <asp:RadioButton ID="rbexport" runat="server" GroupName="ExportImport1" />
                                                                        </td>
                                                                        <td class="tdnowrap" align="left">
                                                                            <asp:Label ID="lblExport" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="bottom">
                                                                        <td width="1%">
                                                                            <asp:RadioButton ID="rbimport" runat="server" GroupName="ExportImport1" />
                                                                        </td>
                                                                        <td class="tdnowrap" valign="center" align="left">
                                                                            <asp:Label ID="lblImport" runat="server" SkinID="FieldText"></asp:Label>
                                                                            &nbsp;<asp:FileUpload ID="FileUpload" runat="server" />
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
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%" cellpadding="0" cellspacing="4" border="0">
                    <tr>
                        <td style="width: 1%">
                        </td>
                        <td>
                            <asp:Label ID="lblNote" runat="server" SkinID="Note"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%" cellpadding="0" cellspacing="4" border="0">
                    <tr>
                        <td style="width: 1%">
                        </td>
                        <td>
                            <asp:Button ID="cmdSubmit" runat="server" OnClick="cmdSubmit_Click" />
                            <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

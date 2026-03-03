<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CRFPrint.aspx.cs" Inherits="Acceliant.CRF.CRFPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script language="javascript" type="text/javascript">
    </script>
</head>
<body>
    <form id="hfrmCRFPrint" runat="server">
    <table width="100%" cellpadding="0" cellspacing="0" class="TableBorder" style="height: 570px"
        border="0">
        <tr>
            <td class="RightTableHeaderTop" valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 28px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);"
                        valign="middle">
                        <td align="left">
                            <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                <tr>
                                    <td valign="middle" align="left" class="RightTableHeaderTop">
                                        &nbsp; &nbsp;<asp:Label ID="lblPrintCRFOption" runat="server" SkinID="HeaderText"></asp:Label>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <asp:Panel ID="pnlNoDefinition" runat="server">
                            <td>
                                <table cellpadding="5" cellspacing="2" width="100%" border="0">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblNoDefinitionFound" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </asp:Panel>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <asp:Panel ID="pnlTemplates" runat="server">
                        <tr style="height: 15px">
                            <td class="FilterTableBgColor">
                                &nbsp;&nbsp;<asp:Button ID="cmdPrint" runat="server" OnClick="cmdPrint_Click" />&nbsp;<asp:Button
                                    ID="cmdCancel" runat="server" />
                            </td>
                        </tr>
                        <tr style="height: 10px">
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr style="height: 10px">
                            <td>
                                &nbsp;&nbsp;<asp:Label ID="lblSubjectID" runat="server" SkinID="HeaderText"></asp:Label>
                            </td>
                        </tr>
                        <tr style="height: 10px">
                            <td>
                                &nbsp;&nbsp;<asp:Label ID="lblErrorMsg" runat="server" SkinID="Mandatory"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left">
                                <table cellpadding="4" cellspacing="2" width="100%" border="0">
                                    <tr>
                                        <td>
                                            <table style="width: 60%" cellpadding="1" cellspacing="1" border="0" class="TableBorder">
                                                <tr class="ContentHeader" style="height: 15px">
                                                    <td style="width: 10%">
                                                        <asp:Label ID="lblClinicalName" runat="server" SkinID="Legend"></asp:Label>
                                                    </td>
                                                    <td style="width: 10%">
                                                        <asp:Label ID="lblInitials" runat="server" SkinID="Legend"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 10%">
                                                        <asp:Label ID="lblDBClinicalName" runat="server" CssClass="PageText"></asp:Label>
                                                    </td>
                                                    <td style="width: 10%">
                                                        <asp:Label ID="lblDBInitial" runat="server" CssClass="PageText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="left">
                                <table cellpadding="4" cellspacing="2" width="100%" border="0">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblAvailableTemplates" runat="server" SkinID="Legend"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:DropDownList ID="cboTemplates" runat="server" OnSelectedIndexChanged="cboTemplates_SelectedIndexChanged"
                                                AutoPostBack="True">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblFilterOptional" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table cellpadding="0" style="margin-top: 1px" cellspacing="0" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:GridView ID="dbgReportFilter" runat="server" SkinID="RegularGridView" Width="100%"
                                                            EmptyDataRowStyle-CssClass="SearchMsg" OnRowDataBound="dbgReportFilter_RowDataBound"
                                                            ShowHeader="False">
                                                            <Columns>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblField" runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="25%" HorizontalAlign="Left" CssClass="ContentHeader" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtFilter" Width="250" runat="server"></asp:TextBox><asp:HiddenField
                                                                            ID="hinhParameterID" runat="server" />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="45%" HorizontalAlign="Left" CssClass="ContentHeader" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="cboDataType" runat="server">
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="10%" HorizontalAlign="Left" CssClass="ContentHeader" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="cboOperator" runat="server">
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="10%" HorizontalAlign="Left" CssClass="ContentHeader" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblValue" runat="server" Text="Label"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="4%" HorizontalAlign="Left" CssClass="ContentHeader" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtValue" Width="150" runat="server"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="25%" HorizontalAlign="Left" CssClass="ContentHeader" />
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
                                </table>
                            </td>
                        </tr>
                    </asp:Panel>
                </table>
            </td>
        </tr>
        <tr>
            <td style="height: 376px; width: 100%">
                &nbsp;<asp:PlaceHolder ID="plcHolder" runat="server"></asp:PlaceHolder>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>

<%@ Page Title="" Language="C#" MasterPageFile="Document.Master" AutoEventWireup="true"
    CodeBehind="ClipboardContent.aspx.cs" Inherits="Acceliant.Documents.ClipboardContent" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="ClippboardContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <table style="width: 97%" border="0" cellpadding="0" cellspacing="0" align="center">
        <tr style="height: 20px">
            <td colspan="4">
                &#160;
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <table style="width: 100%" cellpadding="0" cellspacing="0" border="0" align="center">
                    <tr>
                        <td align="left" colspan="4">
                            <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 2%">
                                        <img src="../images/clipboard.png" class="pageImage dyn-color" style="width: 20px;
                                            height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 98%;" class="tdnowrap">
                                        <asp:Label ID="lblClippboard" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="width: 50%" class="mandatoryText">
                            <asp:Label ID="lblUserMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                            <asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table style="width: 100%" cellpadding="3" cellspacing="0" border="0" class="table_border">
                                <tr class="subheader dyn-color">
                                    <td style="width: 80%">
                                        &nbsp;
                                    </td>
                                    <td style="width: 10%">
                                        &nbsp;
                                    </td>
                                    <td style="width: 5%">
                                        <asp:Button ID="cmdBack" runat="server" OnClick="cmdBack_Click" />
                                    </td>
                                    <td style="width: 5%">
                                        <asp:Button ID="cmdClearContent" runat="server" OnClick="cmdClearContent_Click" />
                                    </td>
                                </tr>
                                <tr style="height: 3px;">
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4" align="center">
                                        <asp:GridView ID="dbgClippboardContent" runat="server" SkinID="RegularGridView" Width="100%"
                                            OnRowDataBound="dbgClippboardContent_RowDataBound" ShowHeaderWhenEmpty="True">
                                            <Columns>
                                                <asp:TemplateField ItemStyle-Width="30%">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblHeaderName" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        &nbsp;<asp:Image ID="imgImageType" runat="server" />&nbsp;
                                                        <asp:Label ID="lblName" runat="server"></asp:Label>
                                                        <asp:HiddenField ID="hinhFolderId" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblHeaderVersion" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        &nbsp;<asp:Label ID="lblVersion" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="30%">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblHeaderLocation" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        &nbsp;<asp:Label ID="lblLocation" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:GridView ID="dbgFileContent" runat="server" SkinID="RegularGridView" Width="100%"
                                            OnRowDataBound="dbgFileContent_RowDataBound" ShowHeaderWhenEmpty="True">
                                            <Columns>
                                                <asp:TemplateField ItemStyle-Width="30%">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblDocHeaderName" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        &nbsp;<asp:Image ID="imgImage" runat="server" />&nbsp;
                                                        <asp:Label ID="lblDocName" runat="server"></asp:Label>
                                                        <asp:HiddenField ID="hinhDocId" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblDocHeaderVersion" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        &nbsp;<asp:Label ID="lblDocVersion" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="30%">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblDocHeaderLocation" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        &nbsp;<asp:Label ID="lblDocLocation" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhFolderPath" runat="server" />
</asp:Content>

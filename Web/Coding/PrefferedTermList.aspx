<%@ Page Title="" Language="C#" MasterPageFile="Coding.Master" AutoEventWireup="true" CodeBehind="PrefferedTermList.aspx.cs" Inherits="Acceliant.Coding.PrefferedTermList" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="PrefferedTermListContent" ContentPlaceHolderID="cphCoding" runat="server">
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td align="left">
                <div class="filters">
                    <table style="width: 99%;" align="left" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td class="tdnowrap" align="left" valign="bottom">
                                <div class="filters-active">
                                    <asp:Label ID="lblShowHide" runat="server" SkinID="ListStatus"></asp:Label></div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkNotCoded" runat="server" AutoPostBack="true" Checked="true" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkReview" runat="server" AutoPostBack="true" Checked="true" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkProvisional" runat="server" AutoPostBack="true" Checked="true" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkCompleted" runat="server" AutoPostBack="true" Checked="true" />
                                </div>
                                <div class="filters-border">
                                </div>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td class="tdnowrap" valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                        <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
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
                                        <asp:ValidationSummary ID="vsumMessages" runat="server" CssClass="mandatory" />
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
        <tr style="height: 5px;">
            <td>
            </td>
        </tr>
        <tr style="height: 5px;">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <table style="width: 50%;" align="left" cellpadding="0" cellspacing="0" class="table_border"
                                border="0">
                                <tr>
                                    <td class="subheader dyn-color" align="right">
                                        <table border="0" cellpadding="2" cellspacing="2" style="width: 100%">
                                            <tr valign="middle">
                                                <td valign="bottom">
                                                </td>
                                                <td valign="bottom" align="right">
                                                    <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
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
                                    <td valign="top" align="center">
                                        <asp:GridView ID="dbgPrefferedTermList" runat="server" Width="100%" OnRowDataBound="dbgPrefferedTermList_RowDataBound"
                                            ShowHeaderWhenEmpty="True" SkinID="RegularGridView">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="lnkLLTTerm" runat="server" SkinID="GridLink"></asp:HyperLink>
                                                        <asp:HiddenField ID="hinhDictID" runat="server" />
                                                        <asp:HiddenField ID="hinhDictCode" runat="server" />
                                                        <asp:HiddenField ID="hinhDictClass" runat="server" />
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="8%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="10%" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <div class="table_footer">
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

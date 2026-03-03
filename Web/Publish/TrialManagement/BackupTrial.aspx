<%@ Page Title="" Language="C#" MasterPageFile="TrialManagement.Master" AutoEventWireup="true" CodeBehind="BackupTrial.aspx.cs" Inherits="Acceliant.TrialManagement.BackupTrial" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>

<asp:Content ID="BackupTrialContent" ContentPlaceHolderID="cphTrialManagement" runat="server">

    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <asp:Panel ID="pnlCodingFilter" runat="server">

            <tr>
                <td height="10px"></td>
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
                                            <img src="../images/ListPageIcon.png" style="width: 22px; height: 22px;" alt="" />
                                        </td>
                                        <td valign="bottom" align="left" style="width: 27%;">
                                            <asp:Label ID="lblJobListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        </td>
                                        <td valign="bottom" align="right" style="width: 70%;">
                                            <ctlpaging:custompaging id="ctlCustomPaging" runat="server"></ctlpaging:custompaging>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </asp:Panel>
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
                                    <td>&nbsp;&nbsp;<asp:Label ID="lblStatusMsg" Style="font-size: 21px" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr style="height: 5px;">
            <td></td>
        </tr>
        <asp:Panel ID="pnlBackupTrial" runat="server">
            <tr>
                <td>
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                        border="0">

                        <tr>
                            <td class="subheader dyn-color" align="right">
                                <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                    <tr valign="middle">
                                        <td valign="bottom" align="right">
                                            <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click"/>
                                            <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr style="height: 3px;">
                            <td></td>
                        </tr>
                        <tr>
                            <td valign="top" align="center">
                                <asp:GridView ID="dbgGridDataList" runat="server" Width="100%" OnRowDataBound="dbgJobList_RowDataBound"
                                    AllowSorting="True" ShowHeaderWhenEmpty="True" SkinID="RegularGridView" OnSorting="SortGrid">
                                    <Columns>
                                        <asp:TemplateField SortExpression="JOBID" Visible="false">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:TextBox ID="txtjobid" runat="server" Width="90%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:LinkButton ID="lnkHeaderjobID" runat="server" CommandName="Sort" CommandArgument="JOBID"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblJobID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                <asp:HiddenField ID="hinhJobID" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle Width="5%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="JOBNAME">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:TextBox ID="txtjobname" runat="server" Width="90%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:LinkButton ID="lnkHeaderjobName" runat="server" CommandName="Sort" CommandArgument="JOBNAME"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:HyperLink ID="lnkJobName" runat="server" SkinID="GridLink"></asp:HyperLink>
                                                <asp:Label ID="lblJobName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="20%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="JOBTYPE">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:TextBox ID="txtjobtype" runat="server" Width="90%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:LinkButton ID="lnkHeaderjobType" runat="server" CommandName="Sort" CommandArgument="FREQUENCYTYPE"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblJobType" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="20%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="JOBSTATUS">
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">

                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:TextBox ID="txtjobStatus" runat="server" Width="90%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:LinkButton ID="lnkHeaderJobStatus" runat="server" CommandName="Sort" CommandArgument="BACKUPSTATUS"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblJobStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="20%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:LinkButton ID="lnkBackupDate" runat="server" CommandName="Sort"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblBackupDate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="20%" />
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
                        <tr style="height: 30px;">
                            <td valign="middle">
                                <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td align="left" valign="middle">
                                            <asp:Label ID="lblJobNameSearchResult" runat="server" SkinID="Note"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr height='40px'>
                <td></td>
            </tr>
        </asp:Panel>
    </table>
    <asp:HiddenField ID="hinhPaceJobID" runat="server" />
    <asp:HiddenField ID="hinhJobID" runat="server" />
</asp:Content>

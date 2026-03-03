<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="SubjectTotals.aspx.cs" Inherits="Acceliant.Subjects.SubjectTotals" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphSubjects" runat="server">
<script type="text/javascript" language="javascript">
    function SelectSites(txtsites, hinhsites) {
        var strTxtSites = document.getElementById(txtsites).value;
        var strSiteIDs = document.getElementById(hinhsites).value;
        var fieldtest = 'SitesOperations.aspx?SelectionMode=M&ctlId=' + hinhsites + '&ctlTxt=' + txtsites + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites;
        var temp = open(fieldtest, '', 'width=700,height=400 ,screenX=100,screenY=150,left=50,top=150,toolbar=1,scrollbars=1');
        return false;
    }   
</script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width:22px;height:22px;" alt="" />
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
        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table border="0" cellpadding="0" cellspacing="3" style="width: 20%">
                                <tr valign="middle">
                                    <td align="right">
                                        <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                        <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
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
                            <asp:GridView ID="dbgSubjectTotals" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgSubjectTotals_RowDataBound" ShowFooter="True" ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSiteIDs" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderSite" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSiteName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotals" runat="server" SkinID="GridRowLabel" Font-Bold="true"></asp:Label>
                                        </FooterTemplate>
                                        <ControlStyle Width="25px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderScreening" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblScreening" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblScreeningTotal" runat="server" SkinID="GridRowLabel" Font-Bold="true"></asp:Label>
                                        </FooterTemplate>
                                        <ControlStyle Width="75px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderScreenFailure" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblScreenFailure" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblScreenFailureTotal" runat="server" SkinID="GridRowLabel" Font-Bold="true"></asp:Label>
                                        </FooterTemplate>
                                        <ControlStyle Width="150px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderEnrolled" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblEnrolled" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblEnrolledTotal" runat="server" SkinID="GridRowLabel" Font-Bold="true"></asp:Label>
                                        </FooterTemplate>
                                        <ControlStyle Width="75px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderCompleted" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCompleted" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblCompletedTotal" runat="server" SkinID="GridRowLabel" Font-Bold="true"></asp:Label>
                                        </FooterTemplate>
                                        <ControlStyle Width="75px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderSignRequired" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSignRequired" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblSignRequiredTotal" runat="server" SkinID="GridRowLabel" Font-Bold="true"></asp:Label>
                                        </FooterTemplate>
                                        <ControlStyle Width="150px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderSigned" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSigned" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblSignedTotal" runat="server" SkinID="GridRowLabel" Font-Bold="true"></asp:Label>
                                        </FooterTemplate>
                                        <ControlStyle Width="75px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10%">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderQueries" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblOutStandingQueries" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblOutStandingQueriesTotal" runat="server" SkinID="GridRowLabel" Font-Bold="true"></asp:Label>
                                        </FooterTemplate>
                                        <ControlStyle Width="250px" />
                                    </asp:TemplateField>
                                </Columns>
                                <FooterStyle CssClass="GridViewFooterStyle" />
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
    <asp:HiddenField ID="hinhSiteIDs" runat="server"/>
</asp:Content>

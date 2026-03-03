<%@ Page Title="" Language="C#" MasterPageFile="Queries.master" AutoEventWireup="true" CodeBehind="GlobalUpdateList.aspx.cs" Inherits="Acceliant.Queries.GlobalUpdateList" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="QueriesListContent" ContentPlaceHolderID="cphPageContent" runat="server">
<script language="javascript" type="text/javascript">
    function fnPrint() {
        window.print();
        return false;
    }
    function UpdateDetail(URLParams) {
        ShowPopup(720, 400, URLParams);
        return false;
    }   
</script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width:22px;height:22px;"  />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText" Visible="True"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table cellpadding="2" cellspacing="2">
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdFilter" runat="server" Text="Button" OnClick="cmdFilter_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdReset" runat="server" Text="Button" OnClick="cmdReset_Click" />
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
                            <asp:GridView ID="dbgGlobalUpdateList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgGlobalUpdateList_RowDataBound" AllowSorting="True" OnSorting="SortGrid"
                                ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField SortExpression="GLOBALUPDATEID">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtGlobalUpdateID" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lkbGlobalUpdateID" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="GLOBALUPDATEID"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hinhGlobalUpdateID" runat="server" />
                                            <asp:LinkButton ID="lkbGlobalUpdateDetail" runat="server" SkinID="GridRowLink"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="LOGINID">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtLoginID" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lkbLoginID" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="GLOBALUPDATEJOBLIST.LOGINID"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>

                                        <ItemTemplate>
                                            <asp:Label ID="lblLoginID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="TIMESTAMP">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lkbUpdateDateTime" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="TIMESTAMP"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblUpdateDateTime" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="ALLORSOMESITES">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lkbSites" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="ALLORSOMESITES"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSites" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="STATUS">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="cboStatus" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lkbStatus" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="STATUS"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="DESCRIPTION">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lkbDescription" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="DESCRIPTION"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescription" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imbUndo" Height="22px" Width="22px" runat="server" />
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
                                        <asp:Label ID="lblUserNameSearchResult" runat="server" SkinID="Note"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 40px;">
            <td>
            </td>
        </tr>
    </table>
</asp:Content>

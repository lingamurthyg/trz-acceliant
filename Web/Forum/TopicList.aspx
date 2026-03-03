<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="TopicList.aspx.cs" Inherits="Acceliant.Forum.TopicList" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="ForumContent" ContentPlaceHolderID="cphAdmin" runat="server">
<script language="javascript" type="text/javascript">
    function SelectTopic(ArticleID, chkSelect, chkSelectVal, TopicText, AuthorLogin) {
        var SelectedVal, Authors, SelectedTopicText;
        SelectedVal = ArticleID + ",";
        Authors = AuthorLogin + ",";
        SelectedTopicText = TopicText + ",";
        if (document.getElementById(chkSelect).checked == true) {
            chkSelectVal = true;
            document.getElementById("<%=hinhArticleIDSelected.ClientID%>").value = document.getElementById("<%=hinhArticleIDSelected.ClientID%>").value + SelectedVal;
            document.getElementById("<%=hinhAuthorSelected.ClientID%>").value = document.getElementById("<%=hinhAuthorSelected.ClientID%>").value + Authors;
            document.getElementById("<%=hinhTopicText.ClientID%>").value = document.getElementById("<%=hinhTopicText.ClientID%>").value + SelectedTopicText;
        }
        else {
            chkSelectVal = false;
            document.getElementById(chkSelect).checked = false;
            document.getElementById("<%=hinhArticleIDSelected.ClientID%>").value = document.getElementById("<%=hinhArticleIDSelected.ClientID%>").value.replace(SelectedVal, '');
            document.getElementById("<%=hinhAuthorSelected.ClientID%>").value = document.getElementById("<%=hinhAuthorSelected.ClientID%>").value.replace(Authors, '');
            document.getElementById("<%=hinhTopicText.ClientID%>").value = document.getElementById("<%=hinhTopicText.ClientID%>").value.replace(SelectedTopicText, '');
         }

     }
</script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td align="left">
                <div class="filters">
                    <table style="width: 99%;" align="left" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td align="left" valign="bottom">
                                <div class="filters-active">
                                    <asp:Label ID="lblStatus" runat="server" SkinID="ListStatus"></asp:Label></div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkAll" runat="server" OnCheckedChanged="chkAll_CheckedChanged"
                                        AutoPostBack="True" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkPublic" runat="server" OnCheckedChanged="chkPublic_CheckedChanged"
                                        AutoPostBack="True" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkPrivate" runat="server" OnCheckedChanged="chkPrivate_CheckedChanged"
                                        AutoPostBack="True" />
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
            <td class="tdnowrap">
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
                                        <img src="../images/ListPageIcon.png" class="imgListPageIcon" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblForumHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                        <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server">
                                        </ctlPaging:CustomPaging>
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
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table border="0" cellpadding="2" cellspacing="0" style="width: 100%">
                                <tr valign="middle">
                                    <td align="left">
                                    </td>
                                    <td align="right">
                                        <asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
                                        <asp:Button ID="cmdDelete" runat="server" OnClick="cmdDelete_Click" />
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
                        <td class="tdnowrap" valign="top" align="center">
                            <asp:GridView ID="dbgTopicList" runat="server" Width="100%" OnRowDataBound="dbgTopicList_RowDataBound"
                                AllowSorting="True" OnSorting="SortGrid" ShowHeaderWhenEmpty="True" SkinID="RegularGridView">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" AutoPostBack="true" />
                                            <asp:HiddenField ID="hinhArticleID" runat="server" />
                                            <asp:HiddenField ID="hinhAuthorLogin" runat="server" />
                                            <asp:HiddenField ID="hinhTopicText" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="2%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SUMMARY">
                                        <ItemTemplate>
                                            <asp:HyperLink ID="lnkTopicID" runat="server" SkinID="GridLink"></asp:HyperLink>
                                        </ItemTemplate>
                                        <HeaderStyle Width="16%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="REPLIESCOUNT">
                                        <ItemTemplate>
                                            <asp:Label ID="lblrepliescount" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="16%" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="LASTREPLYDATE" SortExpression="LASTREPLYDATE">
                                        <ItemStyle Width="16%" />
                                        <HeaderStyle Width="16%" />
                                    </asp:BoundField>
                                    <asp:TemplateField SortExpression="USERFULLNAME">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUserName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="16%" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CREATIONTIMESTAMP" SortExpression="CREATIONTIMESTAMP">
                                        <ItemStyle Width="16%" />
                                        <HeaderStyle Width="16%" />
                                    </asp:BoundField>
                                    <asp:TemplateField SortExpression="TYPE">
                                        <ItemTemplate>
                                            <asp:Label ID="lblType" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="16%" />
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
    <asp:HiddenField ID="hinhArticleIDSelected" runat="server" />
    <asp:HiddenField ID="hinhAuthorSelected" runat="server" />
    <asp:HiddenField ID="hinhTopicText" runat="server" />
</asp:Content>

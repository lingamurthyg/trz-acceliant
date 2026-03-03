<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="PublishedNewsList.aspx.cs" Inherits="Acceliant.News.PublishedNewsList" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="NotifyMailListContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        var TotalChkBx=0;
        var Counter = 0;
        function HeaderClick(chkHeader, dbgList) {
            //Get target base & child control.
            var grid = document.getElementById(dbgList);
            TotalChkBx = parseInt(grid.rows.length) - 1;
            var CheckBox = document.getElementById(chkHeader);
            var TargetChildControl = "chkSelect";
            var cell;
            var cell1;
            var UserId;
            var UserName;
            //Get all the control of the type INPUT in the base control.
            if (grid.rows.length > 0) {
                //loop starts from 1. rows[0] points to the header.
                for (i = 1; i < grid.rows.length; i++) {
                    //get the reference of first column
                    cell = grid.rows[i].cells[0];
                    cell1 = grid.rows[i].cells[1];
                    //loop according to the number of childNodes in the cell
                    for (j = 0; j < cell.childNodes.length; j++) {
                        //if childNode type is CheckBox                 
                        if (cell.childNodes[j].type == "checkbox") {
                            //assign the status of the Select All checkbox to the cell checkbox within the grid
                            cell.childNodes[j].checked = CheckBox.checked;
                        }
                        //if (cell.childNodes[j].type == "hidden") {
                        //    UpdateUser(cell.childNodes[j].value, cell1.innerText, CheckBox.checked);
                        //}
                    }
                }
            }
            //Reset Counter
            Counter = CheckBox.checked ? TotalChkBx : 0;
        }

        function ChildClick(chkSelect, HCheckBox, dbgList) {
            var TargetBaseControl = document.getElementById(dbgList);
            TotalChkBx = parseInt(TargetBaseControl.rows.length) - 1;
            //get target control.
            var HeaderCheckBox = document.getElementById(HCheckBox);
            var CheckBox = document.getElementById(chkSelect);
            //Modifiy Counter;
            if (CheckBox.checked && Counter < TotalChkBx)
                Counter++;
            else if (Counter > 0)
                Counter--;

            //Change state of the header CheckBox.
            if (Counter < TotalChkBx)
                HeaderCheckBox.checked = false;
            else if (Counter == TotalChkBx)
                HeaderCheckBox.checked = true;
        }

        function CheckSelect(lblMessage, strAlertNewsArticleToDelete, strAlertDeleteArticles) {
            if (Counter == 0) {
                document.getElementById(lblMessage).style.visibility = 'visible';
                document.getElementById(lblMessage).innerHTML = strAlertNewsArticleToDelete;
                return false;
            }
            else {
                document.getElementById(lblMessage).style.visibility = 'hidden';
                document.getElementById(lblMessage).innerHTML = '';
                var t = confirm(strAlertDeleteArticles);
                if (t == true) {
                    return true;
                }
                else {
                    return false;
                }
            }
        }
        function checkEditBoxStatus(lblMessage, strAlertSelectNewsArticleToEdit, strAlertSelectNewsArticle) {
            if (Counter == 0) {
                document.getElementById(lblMessage).style.visibility = 'visible';
                document.getElementById(lblMessage).innerHTML = strAlertSelectNewsArticleToEdit;
                return false;
            }
            else {
                if (Counter > 1) {
                    document.getElementById(lblMessage).style.visibility = 'visible';
                    document.getElementById(lblMessage).innerHTML = strAlertSelectNewsArticle;
                    return false;
                }
                else {
                    document.getElementById(lblMessage).innerHTML = '';
                    document.getElementById(lblMessage).style.visibility = 'hidden';
                    return true;
                }
            }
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
                                        <img src="../images/ListPageIcon.png" class="imgListPageIcon" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblReadNewsHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                        <asp:Button ID="cmdCreateArticle" runat="server" PostBackUrl="~/News/CreateNews.aspx?PageSelected=News&MenuItem=CreateArticle" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdEdit" runat="server" Text="Button" OnClick="cmdEdit_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdDelete" runat="server" Text="Button" OnClick="cmdDelete_Click" />
                                    </td>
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
                            <asp:GridView ID="dbgReadNewsList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgReadNewsList_RowDataBound" AllowSorting="True" OnSorting="SortGrid"
                                ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkHeader" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        &#160;
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" /><asp:HiddenField ID="hinhNewsId" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="4%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="NEWSTITLE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtNewsTitle" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbNewsTitle" runat="server" CommandName="Sort" CommandArgument="NEWSTITLE"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HyperLink ID="lnkNewsTitle" runat="server"></asp:HyperLink>
                                        </ItemTemplate>
                                        <HeaderStyle Width="40%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="LOGINID">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtNewsCreatedBy" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbLoginID" runat="server" CommandName="Sort" CommandArgument="LOGINID"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblLoginId" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="30%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="PUBLISHDATE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        &#160;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbPublishedDate" runat="server" CommandName="Sort" CommandArgument="PUBLISHDATE"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblPublishedDate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="30%" />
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

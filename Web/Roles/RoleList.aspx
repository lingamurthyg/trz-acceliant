<%@ Page Title="" Language="C#" MasterPageFile="~/Users/Users.master" AutoEventWireup="true" CodeBehind="RoleList.aspx.cs" Inherits="Acceliant.Roles.RoleList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="RoleListContent" ContentPlaceHolderID="cphAdmin" runat="server">
     <script>
         function AssignSections(txtClientId, valClientId) {
             var SectionIds;
             var SectionNames;
             var fieldtest;
             SectionIds = document.getElementById(valClientId).value;
             SectionNames = document.getElementById(txtClientId).innerText;
             if (SectionIds == "") {
                 SectionNames = "";
             }
             fieldtest = '../Roles/SectionListPopUp.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&SectionNames=' + SectionNames + '&SectionIds=' + SectionIds + '&FromPage=RoleList';
             ShowPopup(700, 400, fieldtest);
             return false;
         }
         function btnSaveCancelShow(lblSections, lnkSections, saveBtn, cancelBtn, editBtn) {
             document.getElementById(lnkSections).style.display = '';
             document.getElementById(saveBtn).style.display = '';
             document.getElementById(cancelBtn).style.display = '';
             document.getElementById(editBtn).style.display = 'none';
             document.getElementById(lblSections).style.display = 'none';
             return false;
         }
         function btnEditShow(lblSections, lnkSections, saveBtn, cancelBtn, editBtn) {
             document.getElementById(lnkSections).style.display = 'none';
             document.getElementById(saveBtn).style.display = 'none';
             document.getElementById(cancelBtn).style.display = 'none';
             document.getElementById(editBtn).style.display = '';
             document.getElementById(lblSections).style.display = '';
             return false;
         }
    </script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
          {
        %>
        <tr style="height: 30px;">
            <td>&nbsp;
            </td>
        </tr>
        <%} %>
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
                                        <img src="../images/ListPageIcon.png" style="width: 22px; height: 22px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblRoleListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
            <td></td>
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
                                        <asp:Button ID="cmdShow" runat="server" OnClick="cmdShow_Click" />
                                    </td>
                                    <td>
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
                            <asp:GridView ID="dbgRoleList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgRoleList_RowDataBound" OnRowCommand="dbgRoleList_RowCommand" AllowSorting="True" OnSorting="SortGrid"
                                ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField SortExpression="ROLENAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSearchRole" runat="server" Width="180px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbRole" runat="server" CommandName="Sort" CommandArgument="ROLENAME"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HyperLink ID="lnkRole" runat="server"></asp:HyperLink>
                                            <asp:Label ID="lblRole" runat="server"></asp:Label>                                            
                                            <asp:HiddenField ID="hinhRoleId"
                                                runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="30%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblFormAccess" runat="server" SkinID="GridHeaderLink"> </asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="max-width: 500px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis;">
                                                <asp:LinkButton ID="lnkSections" runat="server"></asp:LinkButton>
                                                <asp:Label ID="lblSections" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                <asp:HiddenField ID="hinhSectionIds" runat="server" />
                                                <asp:HiddenField ID="hinhExistingSectionIds" runat="server" />
                                                <asp:HiddenField ID="hinhSectionIdsValue" runat="server" />
                                            </div>
                                        </ItemTemplate>
                                        <HeaderStyle Width="60%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SAVE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp; 
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblAction" runat="server" SkinID="GridHeaderLink"> </asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            &nbsp;
                                                            <asp:ImageButton ID="imgBtnEdit" runat="server" Height="20px"
                                                                ImageAlign="AbsBottom" ImageUrl="../Images/editimg.png" ToolTip="Edit" />
                                            &nbsp;
                                                            <asp:ImageButton ID="imgBtnCancel" runat="server" Height="20px"
                                                                Style="display: none" ImageAlign="AbsBottom" ImageUrl="../Images/cancellimg.png" ToolTip="Cancel" />
                                            &nbsp; &nbsp;
                                                            <asp:ImageButton ID="imgBtnSave" runat="server" Height="20px"
                                                                Style="display: none" ImageAlign="AbsBottom" ImageUrl="../Images/updimage.png" ToolTip="Save" CommandArgument='<%# Eval("ROLEID")%>' CommandName="ALLOCATE" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="table_footer"></div>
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
            <td></td>
        </tr>
    </table>
</asp:Content>

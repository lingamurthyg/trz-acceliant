<%@ Page Title="" Language="C#" MasterPageFile="Users.master" AutoEventWireup="true" CodeBehind="UserList.aspx.cs" Inherits="Acceliant.Users.UserList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="UserListContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">       
        function PrintList(strUserFilter, strRoleId, strRole, strStatusId, strStatus) {
            var URLParams;
            URLParams = "PrintUserList.aspx?UserFilter=" + strUserFilter + "&RoleId=" + strRoleId + "&Role=" + strRole + "&StatusId=" + strStatusId + "&Status=" + strStatus;
            //window.open(URLParams, "USERLIST", "scrollbars=yes,resizable=yes,toolbar=no,menubar=0");
            ShowPopup(720, 400, URLParams);
            return false;
        }
        function AssignSubjects(txtClientId, valClientId) {
            var CrfObjectIds;
            var SubjectNames;
            var fieldtest;
            CrfObjectIds = document.getElementById(valClientId).value;
            SubjectNames = document.getElementById(txtClientId).innerText;
            if (CrfObjectIds == "") {
                SubjectNames = "";
            }
            fieldtest = '../Subjects/SubjectListPopUp.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&SubjectIDs=' + SubjectNames + '&CrfObjectIds=' + CrfObjectIds + '&FromPage=UserList';
            ShowPopup(700, 400, fieldtest);
            return false;
        }
        function btnSaveCancelShow(lblSubjects, lnkSubjects, saveBtn, cancelBtn, editBtn) {
            document.getElementById(lnkSubjects).style.display = '';
            document.getElementById(saveBtn).style.display = '';
            document.getElementById(cancelBtn).style.display = '';
            document.getElementById(editBtn).style.display = 'none';
            document.getElementById(lblSubjects).style.display = 'none';
            return false;
        }
        function btnEditShow(lblSubjects, lnkSubjects, saveBtn, cancelBtn, editBtn) {
            document.getElementById(lnkSubjects).style.display = 'none';
            document.getElementById(saveBtn).style.display = 'none';
            document.getElementById(cancelBtn).style.display = 'none';
            document.getElementById(editBtn).style.display = '';
            document.getElementById(lblSubjects).style.display = '';
            return false;
        }
    </script>
    <script type="text/javascript">
        function openTrialWindow(txtClientId, valClientId, imgBtn, trialNames) {
            // alert(1);
            var TrialIds;
            var TrialName;

            var fieldtest;
            TrialName = document.getElementById(txtClientId).innerText;
            TrialIds = document.getElementById(valClientId).value;

            if (TrialIds == "") {
                TrialName = "";
            }
            fieldtest = '../TrialManagement/UserTrialsPopup.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&TrialIDs=' + TrialIds + '&TrialName=' + TrialName + '&SelectionMode=M' + '&imgBtn=' + imgBtn + '&FromPage=UserList' + '&trialList=' + trialNames;
            ShowPopup(720, 400, fieldtest);
            return false;
        }
    </script>
    <style type="text/css">
        .txtProperty {
            text-overflow: ellipsis;
            white-space: nowrap;
            overflow: hidden;
        }
    </style>
    
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
          {
        %>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
        </tr>
        <%} %>
        <tr>
            <td align="left">
                <div class="filters">
                    <table style="width: 99%;" align="left" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td align="left" valign="bottom">
                                <div class="filters-active">
                                    <asp:Label ID="lblStatus" runat="server" SkinID="ListStatus"></asp:Label>
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkAll" runat="server"
                                        OnCheckedChanged="chkAll_CheckedChanged" AutoPostBack="True" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkActive" runat="server"
                                        OnCheckedChanged="chkActive_CheckedChanged" AutoPostBack="True" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkSuspended" runat="server"
                                        OnCheckedChanged="chkSuspended_CheckedChanged" AutoPostBack="True" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkDeleted" runat="server"
                                        OnCheckedChanged="chkDeleted_CheckedChanged" AutoPostBack="True" />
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
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width: 22px; height: 22px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblUsers" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                        <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdLMSForcePass" runat="server" OnClick="cmdLMSForcePass_Click" />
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
                            <asp:GridView ID="dbgUserList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgUserList_RowDataBound" AllowSorting="True" OnSorting="SortGrid"
                                ShowHeaderWhenEmpty="True" OnRowCommand="dbgUserList_RowCommand">
                                <Columns>
                                    <asp:TemplateField SortExpression="LASTNAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtUserName" runat="server" Width="180px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbLastName" runat="server" CommandName="Sort" CommandArgument="LASTNAME" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HyperLink ID="lnkUserName" runat="server" SkinID="GridLink"></asp:HyperLink>
                                            <asp:HiddenField ID="hinhUserId" runat="server" />
                                            <asp:Label ID="lblUserName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="ROLENAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="cboRole" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="lkbRoleName" runat="server" CommandName="Sort" CommandArgument="ROLENAME" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HyperLink ID="lnkRole" runat="server" SkinID="GridLink"></asp:HyperLink><asp:HiddenField ID="hinhRoleId"
                                                runat="server" />
                                            <asp:Label ID="lblRole" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="LOGGEDIN">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="cboLoggedInStatus" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="lkbLoggedInStatus" runat="server" CommandName="Sort" CommandArgument="LOGGEDIN" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblLoggedInStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="USERTYPE">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="lkbUserType" runat="server" CommandName="Sort" CommandArgument="USERTYPE" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblUserType" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="ISACTIVE">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="lkbStatus" runat="server" CommandName="Sort" CommandArgument="ISACTIVE" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="5%" />
                                    </asp:TemplateField>

                                    <asp:TemplateField SortExpression="SITELIST" ItemStyle-Wrap="True">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="lkbSiteList" runat="server" CommandName="Sort" CommandArgument="SITELIST" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="max-width: 300px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis;">
                                                <asp:Label ID="lblSites" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </div>

                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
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
                                                        <asp:Label ID="lblTrialsHeader" runat="server" ForeColor="White"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="max-width: 300px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis;">
                                                <asp:Label ID="lblTrials" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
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
                                                        <asp:Label ID="lblSubjectsHeader" runat="server" ForeColor="White"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkSubjects" runat="server"></asp:LinkButton>
                                            <asp:Label ID="lblSubjects" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            <asp:HiddenField ID="hinhCrfObjectIds" runat="server" />
                                            <asp:HiddenField ID="hinhCrfObjectIdsValue" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SAVE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp; 
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderSave" runat="server" ForeColor="White"> </asp:Label>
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
                                                Style="display: none" ImageAlign="AbsBottom" ImageUrl="../Images/updimage.png" ToolTip="Save" CommandArgument='<%# Eval("LOGINID")%>' CommandName="ALLOCATE" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="5%" />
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
            <td>&#160;
            </td>
        </tr>
    </table>
     <link href="../Scripts/jquery-ui.css" rel="stylesheet" />
    <script src="../Scripts/jquery-ui.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(document).tooltip({
                position: {
                    my: "center bottom-10",
                    at: "center top",
                    using: function (position, feedback) {
                        $(this).css(position);
                        $("<div>")
            .addClass("arrow")
            .addClass(feedback.vertical)
            .addClass(feedback.horizontal)
            .appendTo(this);
                    }
                }
            });
        });
    </script>
</asp:Content>

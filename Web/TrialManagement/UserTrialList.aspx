<%@ Page Title="" Language="C#" MasterPageFile="TrialManagement.Master" AutoEventWireup="true" CodeBehind="UserTrialList.aspx.cs" Inherits="Acceliant.TrialManagement.UserTrialList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="UserTrialListContent" ContentPlaceHolderID="cphTrialManagement" runat="server">

    <script type="text/javascript">
        function openSiteWindow(txtClientId, valClientId, hinhTrialID) {
            var SiteIds;
            var SiteIdentifier;
            var fieldtest;
            var TrialID;
            SiteIdentifier = document.getElementById(txtClientId).innerText;
            SiteIds = document.getElementById(valClientId).value;
            TrialID = document.getElementById(hinhTrialID).value;
            // alert(1);
            if (SiteIdentifier == 'Select sites')
                SiteIdentifier = '';
            if (SiteIds == '')
                SiteIdentifier = "";
            fieldtest = '../Sites/SitesPopup.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&SiteIDs=' + SiteIds + '&SiteIdentifiers=' + SiteIdentifier + '&SelectionMode=M' + '&FromPage=TrialList' + '&TrialID=' + TrialID;
            ShowPopup(720, 400, fieldtest);
            return false;
        }
        function AssignUsers(txtClientId, valClientId, imgBtn) {
            var UserIds;
            var UserNames;
            var fieldtest;
            UserNames = document.getElementById(txtClientId).innerText;
            UserIds = document.getElementById(valClientId).value;
            if (UserIds == '') {
                UserNames = "";
            }
            fieldtest = '../Users/Addressbook.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&UserIds=' + UserIds + '&UserNames=' + UserNames + '&imgBtn=' + imgBtn + '&FromPage=TrialList';
            ShowPopup(700, 400, fieldtest);
            return false;
        }
        function btnEditShow(lblSites, lnkSites, lblUsers, lnkUsers, saveBtn, cancelBtn, editBtn, sitePermission, UserPermission) {
            if (sitePermission == "1") {
                document.getElementById(lnkSites).style.display = '';
                document.getElementById(lblSites).style.display = 'none';
            }
            else {
                document.getElementById(lnkSites).style.display = 'none';
                document.getElementById(lblSites).style.display = '';
            }
            if (UserPermission == "1") {
                document.getElementById(lnkUsers).style.display = '';
                document.getElementById(lblUsers).style.display = 'none';
            }
            else {
                document.getElementById(lnkUsers).style.display = 'none';
                document.getElementById(lblUsers).style.display = '';
            }
            document.getElementById(saveBtn).style.display = '';
            document.getElementById(cancelBtn).style.display = '';
            document.getElementById(editBtn).style.display = 'none';
            return false;
        }
        function btnCancelSaveShow(lblSites, lnkSites, lblUsers, lnkUsers, saveBtn, cancelBtn, editBtn) {
            document.getElementById(lnkSites).style.display = 'none';
            document.getElementById(lnkUsers).style.display = 'none';
            document.getElementById(saveBtn).style.display = 'none';
            document.getElementById(cancelBtn).style.display = 'none';
            document.getElementById(editBtn).style.display = '';
            document.getElementById(lblSites).style.display = '';
            document.getElementById(lblUsers).style.display = '';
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
                                    <td style="width: 1%" class="pageImage dyn-color">
                                        <img src="../images/ListPageIcon.png" style="width: 22px; height: 22px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblTrialListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                    <td>&nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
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
                        <td></td>
                    </tr>
                    <tr>
                        <td valign="top" align="center">
                            <asp:GridView ID="dbgGridDataList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowCommand="dbgTrialList_RowCommand" AllowSorting="True" OnSorting="SortGrid"
                                OnRowDataBound="dbgTrialList_RowDataBound" ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField SortExpression="TRIALNAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtTrialName" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lnkTrialNameHeader" runat="server" CommandName="Sort" CommandArgument="TRIALNAME"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkTrialName" runat="server"
                                                SkinID="GridLink"></asp:LinkButton>
                                            <asp:Label ID="lblTrialName" runat="server"></asp:Label>
                                            <asp:HiddenField runat="server" ID="hinhTrialID" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="TRIALTYPE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtTrialType" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lnkTrialTypeHeader" runat="server" CommandName="Sort" CommandArgument="TRIALTYPE"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTrialType" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="TRIALSTATUS">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtTrialStatus" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lnkTrialStatusHeader" runat="server" CommandName="Sort" CommandArgument="TRIALSTATUS"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTrialStatus" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="Sites">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblSitesHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="max-width: 300px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis;">
                                                <asp:LinkButton ID="lnkSites" runat="server"></asp:LinkButton>
                                                <asp:Label ID="lblSites" runat="server" Style="display: block"></asp:Label>
                                                <asp:HiddenField ID="hinhSiteIds" runat="server" />
                                                <asp:HiddenField ID="hinhExistingSiteIds" runat="server" />
                                                            <asp:HiddenField ID="hinhPlannedNoSites" runat="server" />
                                            </div>
                                        </ItemTemplate>
                                        <HeaderStyle Width="25%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="Users">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblUserNameHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="max-width: 300px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis;">
                                                <asp:LinkButton ID="lnkUsers" runat="server"></asp:LinkButton>
                                                <asp:Label ID="lblUsers" runat="server" Style="display: block"></asp:Label>
                                                <asp:HiddenField ID="hinhUserIds" runat="server" />
                                                <asp:HiddenField ID="hinhExistingUserIds" runat="server" />

                                            </div>
                                        </ItemTemplate>
                                        <HeaderStyle Width="25%" />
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
                                                Style="display: none" ImageAlign="AbsBottom" ImageUrl="../Images/updimage.png" ToolTip="Save" CommandArgument='<%# Eval("TRIALID")%>' CommandName="ALLOCATE" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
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
                                                        <asp:Label ID="lblBackupScheduler" runat="server" SkinID="GridHeaderText" Text="Backup Scheduler"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgBtnScheduler" runat="server" Height="20px" ImageAlign="AbsBottom"
                                                CommandArgument='<%# Eval("TRIALID")%>' CommandName="BACKUP" ImageUrl="~/Images/Schedule.png" ToolTip="Backup not schedule"></asp:ImageButton>
                                            <asp:ImageButton ID="imgBtnScheduled" runat="server" Height="20px" ImageAlign="AbsBottom"
                                                CommandArgument='<%# Eval("TRIALID")%>' CommandName="BACKUP" ImageUrl="~/Images/Scheduled.png" ToolTip="Backup Scheduled"></asp:ImageButton>
                                            <asp:HiddenField runat="server" ID="hinhBackupCnt" />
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

<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="SubjectList.aspx.cs" Inherits="Acceliant.Subjects.SubjectList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="SubjectListContent" ContentPlaceHolderID="cphSubjects" runat="server">
    <script type="text/javascript" language="javascript">
        function OpenPopUp(crfobjectid, subjectid, screeningid, sitetype, siteid, status, lockstatus, subquerystatus, deletestatus, codingstatus, type, versionid, lstrSiteStatus) {
            if (lstrSiteStatus == "C") {
                alert(document.getElementById('<%=hinhSiteClosedMsg.ClientID%>').value);
                return false;
            }
            else {
                var fieldtest = 'DeleteUnDelete.aspx?CRFOBJECTID=' + crfobjectid + '&SUBJECTID=' + subjectid + '&SCREENINGID=' + screeningid + '&SITETYPE=' + sitetype + '&SITEID=' + siteid + '&STATUS=' + status + '&LOCKSTATUS=' + lockstatus + '&SUBQUERYSTATUS=' + subquerystatus + '&DELETESTATUS=' + deletestatus + '&CODINGSTATUS=' + codingstatus + '&TYPE=' + type + '&VERSIONID=' + versionid;
                ShowPopup(500, 250, fieldtest)
                return false;
            }
        }
        function OpenNotes(crfobjectid, subjectid, screeningid, lockstatus, freezestatus, initials, lstrSiteStatus) {
            if (lstrSiteStatus == "C") {
                alert(document.getElementById('<%=hinhSiteClosedMsg.ClientID%>').value);
                return false;
            }
            else {
                var fieldtest = '../NotesAttachments/Notes.aspx?FROMPAGE=Subject&CRFOBJECTID=' + crfobjectid + '&SUBJECTID=' + subjectid + '&SCREENINGID=' + screeningid + '&LOCKSTATUS=' + lockstatus + '&INITIALS=' + initials + '&VISITID=&SECTIONID=&FREEZESTATUS=' + freezestatus;
                ShowPopup(800, 500, fieldtest)
                return false;
            }
        }
        function OpenAttachments(crfobjectid, subjectid, screeningid, lockstatus, freezestatus, initials, lstrSiteStatus) {
            if (lstrSiteStatus == "C") {
                alert(document.getElementById('<%=hinhSiteClosedMsg.ClientID%>').value);
                return false;
            }
            else {
                var fieldtest = '../NotesAttachments/Attachments.aspx?FROMPAGE=Subject&CRFOBJECTID=' + crfobjectid + '&SUBJECTID=' + subjectid + '&SCREENINGID=' + screeningid + '&LOCKSTATUS=' + lockstatus + '&INITIALS=' + initials + '&VISITID=&SECTIONID=&FREEZESTATUS=' + freezestatus;
                ShowPopup(800, 500, fieldtest)
                return false;
            }
        }
        function OpenLockUnLock(crfobjectid, subjectid, screeningid, lockstatus, initials, QryProcess, sitetype, lstrSiteStatus) {
            if (lstrSiteStatus == "C") {
                alert(document.getElementById('<%=hinhSiteClosedMsg.ClientID%>').value);
                return false;
            }
            else {
                var fieldtest = '../LockUnLock/LockUnLock.aspx?FROMPAGE=Subject&CRFOBJECTID=' + crfobjectid + '&SUBJECTID=' + subjectid + '&SCREENINGID=' + screeningid + '&FORMLOCKSTATUS=' + lockstatus + '&INITIALS=' + initials + '&QUERYPROGRESS=' + QryProcess + '&SITETYPE=' + sitetype + '&VISITID=&SECTIONID=';
                ShowPopup(800, 500, fieldtest)
                return false;
            }
        }
        function OpenFreezeUnFreeze(crfobjectid, subjectid, screeningid, freezestatus, initials, QryProcess, sitetype, lstrSiteStatus) {
            if (lstrSiteStatus == "C") {
                alert(document.getElementById('<%=hinhSiteClosedMsg.ClientID%>').value);
                return false;
            }
            else {
                var fieldtest = '../FreezeUnFreeze/FreezeUnFreeze.aspx?FROMPAGE=Subject&CRFOBJECTID=' + crfobjectid + '&SUBJECTID=' + subjectid + '&SCREENINGID=' + screeningid + '&FORMFREEZESTATUS=' + freezestatus + '&INITIALS=' + initials + '&QUERYPROGRESS=' + QryProcess + '&SITETYPE=' + sitetype + '&VISITID=&SECTIONID=';
                ShowPopup(800, 500, fieldtest)
                return false;
            }
        }
        function SelectSubjects() {
            var fieldtest = 'MarkComplete.aspx?FROMPAGE=Subject';
            ShowPopup(800, 500, fieldtest)
            return false;
        }
    </script>    
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <asp:Panel ID="pnlDeployedfilter" runat="server">
            <tr>
                <td align="left" >
                    <div class="filters">
                        <asp:Panel ID="pnlFilters" Visible="false" runat="server">
                            <table style="width: 99%;" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td align="left" valign="bottom">
                                        <div class="filters-active">
                                            <asp:Label ID="lblStatus" runat="server" SkinID="ListStatus"></asp:Label>
                                        </div>
                                        <div class="filters-border">
                                        </div>
                                        <div class="filters-active">
                                            <asp:CheckBox ID="chkAll" runat="server" OnCheckedChanged="chkAll_CheckedChanged"
                                                AutoPostBack="True" />
                                        </div>
                                        <div class="filters-border">
                                        </div>
                                        <div class="filters-active">
                                            <asp:CheckBox ID="chkScreening" runat="server" OnCheckedChanged="chkScreening_CheckedChanged"
                                                AutoPostBack="True" />
                                        </div>
                                        <div class="filters-border">
                                        </div>
                                        <div class="filters-active">
                                            <asp:CheckBox ID="chkScreenfailure" runat="server" OnCheckedChanged="chkScreenfailure_CheckedChanged"
                                                AutoPostBack="True" />
                                        </div>
                                        <div class="filters-border">
                                        </div>
                                        <div class="filters-active">
                                            <asp:CheckBox ID="chkEnrollment" runat="server" OnCheckedChanged="chkEnrollment_CheckedChanged"
                                                AutoPostBack="True" />
                                        </div>
                                        <div class="filters-border">
                                        </div>
                                        <div class="filters-active">
                                            <asp:CheckBox ID="chkCompleted" runat="server" OnCheckedChanged="chkCompleted_CheckedChanged"
                                                AutoPostBack="True" />
                                        </div>
                                        <div class="filters-border">
                                        </div>
                                        <div class="filters-active">
                                            <asp:CheckBox ID="chkSigRequired" runat="server" OnCheckedChanged="chkSigRequired_CheckedChanged"
                                                AutoPostBack="True" />
                                        </div>
                                        <div class="filters-border">
                                        </div>
                                        <div class="filters-active">
                                            <asp:CheckBox ID="chkSigned" runat="server" OnCheckedChanged="chkSigned_CheckedChanged"
                                                AutoPostBack="True" />
                                        </div>
                                        <div class="filters-border">
                                        </div>
                                        <div class="filters-active">
                                            <asp:CheckBox ID="chkDeleted" runat="server" OnCheckedChanged="chkDeleted_CheckedChanged"
                                                AutoPostBack="True" />
                                        </div>
                                         <div class="filters-border">
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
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
                                        <td style="width: 1%" class="pageImage dyn-color">
                                            <img src="../images/ListPageIcon.png" style="width: 22px; height: 22px;" />
                                        </td>
                                        <td valign="bottom" align="left" style="width: 27%;">
                                            <asp:Label ID="lblSubjectListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                            <asp:ValidationSummary ID="vsumMessage" runat="server" CssClass="mandatory" />
                                        </td>
                                    </tr>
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
            <tr>
                <td valign="top">
                    <table width="97%" cellpadding="0" border="0" align="center">
                        <tr>
                            <td style="width: 50%" valign="top">
                                <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblIndicatesScreening" runat="server" SkinID="MandatoryText" Font-Bold="true"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </asp:Panel>
        <tr style="height: 5px;">
            <td></td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <asp:Panel ID="pnlDeployed" runat="server">
                        <tr>
                            <td class="subheader dyn-color" align="right">
                                <table border="0" cellpadding="2" cellspacing="0" style="width: 100%">
                                    <tr valign="middle">
                                        <td align="left"></td>
                                        <td align="right">
                                            <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                            <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                            <asp:Button ID="cmdMarkComplete" runat="server" />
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
                                <asp:GridView ID="dbgSubjectList" runat="server" Width="100%" OnRowCommand="dbgSubjectList_RowCommand"
                                    OnRowDataBound="dbgSubjectList_RowDataBound" AllowSorting="True" OnSorting="SortGrid"
                                    ShowHeaderWhenEmpty="True" SkinID="RegularGridView">
                                    <Columns>
                                        <asp:TemplateField SortExpression="SITEIDENTIFIER">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtsite" runat="server" Width="70%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkSite" runat="server" CommandName="Sort" CommandArgument="SITEIDENTIFIER"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblSite" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
                                                <asp:HiddenField ID="hinhSiteType" runat="server" />
                                                <asp:HiddenField ID="hinhSiteID" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle Width="7%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="INVNAME">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtinvname" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkInvName" runat="server" CommandName="Sort" CommandArgument="INVNAME"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvestigatorName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="SUBJECTID">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtsubjectid" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:LinkButton ID="lnkSubjectID" runat="server" CommandName="Sort" CommandArgument="SUBJECTID"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkSubjectID" runat="server" CommandName="NAVIGATE" CommandArgument='<%# Eval("CRFOBJECTID")%>'
                                                    SkinID="GridLink"></asp:LinkButton>

                                                <asp:Label ID="lblVersionID" runat="server"   SkinID="GridHeaderLink" ></asp:Label>
                                                <asp:HiddenField ID="hinhScreeningID" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle Width="10%" />
                                        </asp:TemplateField>
                                         <asp:TemplateField SortExpression="SCREENINGID">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtScreeningID" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:LinkButton ID="lnkScreeningID" runat="server" CommandName="Sort" CommandArgument="SCREENINGID"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblScreeningID" runat="server" SkinID="GridHeaderLink"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="SUBJECTINITIALS">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtinitials" runat="server" Width="90%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:LinkButton ID="lnkInitials" runat="server" CommandName="Sort" CommandArgument="SUBJECTINITIALS"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblInitials" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="5%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="SUBJECTSTATUS">
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:LinkButton ID="lnkStatus" runat="server" CommandName="Sort" CommandArgument="SUBJECTSTATUS"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <table cellspacing="2" border="0" width="100%">
                                                    <tr>
                                                        <td class="tdnowrap" width="60%">
                                                            <asp:Label ID="lblStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                            <asp:HiddenField ID="hinhStatus" runat="server" />
                                                        </td>
                                                        <td class="tdnowrap" width="40%">
                                                            <asp:ImageButton ID="imgDelete" runat="server" ImageAlign="Left" />
                                                            <asp:ImageButton ID="imgUnDelete" runat="server" ImageAlign="Left" />
                                                            <asp:ImageButton ID="imbViewDeleted" runat="server" ImageAlign="Left" CommandName="ViewDeleted"
                                                                CommandArgument='<%# Eval("CRFOBJECTID")%>' />
                                                            <asp:ImageButton ID="imgFreeze" runat="server" ImageAlign="Left" CommandName="Notes"
                                                                CommandArgument='<%# Eval("CRFOBJECTID")%>' />
                                                            <asp:ImageButton ID="imgUnFreeze" runat="server" ImageAlign="Left" CommandName="Notes"
                                                                CommandArgument='<%# Eval("CRFOBJECTID")%>' />
                                                            <asp:ImageButton ID="imgLock" runat="server" ImageAlign="Left" CommandName="Notes"
                                                                CommandArgument='<%# Eval("CRFOBJECTID")%>' />
                                                            <asp:ImageButton ID="imgUnLock" runat="server" ImageAlign="Left" CommandName="Notes"
                                                                CommandArgument='<%# Eval("CRFOBJECTID")%>' />
                                                            <asp:HyperLink ID="lnkDisQualify" runat="server"></asp:HyperLink>
                                                            <asp:HyperLink ID="lnkReinstate" runat="server"></asp:HyperLink>
                                                            <asp:HiddenField ID="hinhSubQryStatus" runat="server" />
                                                            <asp:HiddenField ID="hinhCodingStatus" runat="server" />
                                                            <asp:HiddenField ID="hinhDeleteStatus" runat="server" />
                                                        </td>
                                                        <td></td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                            <HeaderStyle Width="17%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="QUERYSTATUS">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10%"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:LinkButton ID="lnkQryStatus" runat="server" CommandName="Sort" CommandArgument="QUERYSTATUS"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblQueryProcess" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                <asp:HyperLink ID="lnkQueryProcess" runat="server" SkinID="GridLink"></asp:HyperLink>
                                            </ItemTemplate>
                                            <HeaderStyle Width="12%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="ENROLLMENTDATE">
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblHeaderEnrollmentDate" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="tdnowrap">
                                                            <asp:LinkButton ID="lnkEDate" runat="server" CommandName="Sort" CommandArgument="ENROLLMENTDATE"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblEnrollmentDate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <table width="100%" cellspacing="2" cellpadding="0" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:ImageButton ID="imgNotes" runat="server" ImageAlign="Left" CommandName="Notes"
                                                                CommandArgument='<%# Eval("CRFOBJECTID")%>' />
                                                        </td>
                                                        <td>
                                                            <asp:ImageButton ID="imgAttachments" runat="server" ImageAlign="Left" CommandName="Attachments"
                                                                CommandArgument='<%# Eval("CRFOBJECTID")%>' />
                                                        </td>
                                                        <td>
                                                            <asp:ImageButton ID="imgAuditTrail" runat="server" ImageAlign="Left" CommandName="AuditTrail"
                                                                CommandArgument='<%# Eval("CRFOBJECTID")%>' />
                                                            <asp:HiddenField ID="hinhNotes" runat="server" />
                                                            <asp:HiddenField ID="hinhAttachments" runat="server" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                            <HeaderStyle Width="5%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblHeaderScreenFailure" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgScreenFailure" runat="server" style="margin-left:30px"
                                                    CommandArgument='<%# Eval("CRFOBJECTID")%>' Visible="false" Tooltip="Screen Failure"/>
                                                <asp:ImageButton ID="imgReinstate" runat="server" ImageAlign="Middle" style="margin-left:30px"
                                                    CommandArgument='<%# Eval("CRFOBJECTID")%>' Visible="false" Tooltip="Reinstate"/>
                                            </ItemTemplate>
                                            <HeaderStyle Width="7%" />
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
                    </asp:Panel>
                    <asp:Panel ID="pnlCRFDeployed" runat="server">
                        <tr style="height: 40px;">
                            <td valign="middle">
                                <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                    <tr valign="middle">
                                        <td align="left" valign="middle">
                                            <asp:Label ID="lblDeployedMsg" runat="server" Style="font-size: 21px" SkinID="Note"></asp:Label><br />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </asp:Panel>
                </table>
            </td>
        </tr>
        <tr style="height: 80px;">
            <td></td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhSiteClosedMsg" runat="server" />
    <input id="hinhRefreshWindow" type="hidden" value="1"/>
    <input id="hinhRefreshURL" type="hidden" value="../Subjects/SubjectList.aspx?PageSelected=SubjectList&TRANID=CTP006&Module=Subjects" />
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="Coding.Master" AutoEventWireup="true" CodeBehind="JobList.aspx.cs" Inherits="Acceliant.Coding.JobList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="JobListContent" ContentPlaceHolderID="cphCoding" runat="server">
    <script language="javascript" type="text/javascript">
        function OpenJobStatus(intJobID) {
            var fieldtest = '../Coding/JobAuditLog.aspx?JobID=' + intJobID;
            //window.open(fieldtest, '', 'width=700,height=400 ,screenX=100,screenY=150,left=50,top=150,toolbar=1,scrollbars=1');
            ShowPopup(700, 400, fieldtest)
            return false;
        }
        function DeleteStatus(intJobID, intPaceJobID, DeleteMsg) {
            document.getElementById("<%=hinhJobID.ClientID%>").value = intJobID;
            document.getElementById("<%=hinhPaceJobID.ClientID%>").value = intPaceJobID;
            var Msg = DeleteMsg + ": " + intJobID;
            if (confirm(Msg)) {
                return true;
            }
            else {
                return false;
            }
        }      
    </script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <asp:panel id="pnlCodingFilter" runat="server">
        <tr>
            <td align="left">
                <div class="filters">
                    <table style="width: 99%;" align="left" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td class="tdnowrap" align="left" valign="bottom">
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
                                    <asp:CheckBox ID="chkPending" runat="server" OnCheckedChanged="chkPending_CheckedChanged"
                                        AutoPostBack="True" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkQueued" runat="server" OnCheckedChanged="chkQueued_CheckedChanged"
                                        AutoPostBack="True" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkScheduled" runat="server" OnCheckedChanged="chkScheduled_CheckedChanged"
                                        AutoPostBack="True" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkRunning" runat="server" OnCheckedChanged="chkRunning_CheckedChanged"
                                        AutoPostBack="True" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkErrored" runat="server" OnCheckedChanged="chkErrored_CheckedChanged"
                                        AutoPostBack="True" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkCompleted1" runat="server" OnCheckedChanged="chkCompleted1_CheckedChanged"
                                        AutoPostBack="True" />
                                </div>
                                <div class="filters-border">
                                </div>
                            </td>
                            </tr>                             
                    </table>
                </div>
                <div class="filters">
                    <table style="width: 99%;" align="left" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td class="tdnowrap" align="left" valign="bottom">
                                <div class="filters-active">
                                    <asp:Label ID="lblCodingStatus" runat="server" SkinID="ListStatus"></asp:Label></div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="ChkCodingAll" runat="server" AutoPostBack="True"  OnCheckedChanged="ChkCodingAll_CheckedChanged" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkReview" runat="server" AutoPostBack="True" OnCheckedChanged="chkReview_CheckedChanged" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkProvisional" runat="server" AutoPostBack="True" OnCheckedChanged="chkProvisional_CheckedChanged" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:CheckBox ID="chkCompleted" runat="server" AutoPostBack="True" OnCheckedChanged="chkCompleted_CheckedChanged" />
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
            <td height="10px">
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
                                        <img src="../images/ListPageIcon.png" style="width:22px;height:22px;" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblCodingHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
         </asp:panel>
        <tr>
            <td valign="top">
                <table width="99%" cellpadding="0" border="0" align="right">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <asp:validationsummary id="vsumMessages" runat="server" cssclass="mandatory" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;&nbsp;<asp:label id="lblStatusMsg" style="font-size: 21px" runat="server" skinid="MandatoryText"></asp:label>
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
        <asp:panel id="pnlCodingStatus" runat="server">
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    
                        <tr>
                            <td class="subheader dyn-color" align="right">
                                <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                    <tr valign="middle">
                                        <td valign="bottom">
                                            <asp:Label ID="lblDictionary" runat="server" SkinID="DashboardText"></asp:Label>
                                            <asp:DropDownList ID="ddlDictionary" runat="server" OnSelectedIndexChanged="ddlDictionary_SelectedIndexChanged"
                                                AutoPostBack="true">
                                            </asp:DropDownList>
                                        </td>
                                        <td valign="bottom" align="right">
                                            <asp:Button ID="cmdViewAllTerms" runat="server" OnClick="cmdViewAllTerms_Click" />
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
                            <asp:GridView ID="dbgJobList" runat="server" Width="100%" OnRowDataBound="dbgJobList_RowDataBound"
                                AllowSorting="True" OnSorting="SortGrid" ShowHeaderWhenEmpty="True" SkinID="RegularGridView">
                                <Columns>
                                    <asp:TemplateField SortExpression="JOBID">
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
                                            <asp:HyperLink ID="lnkJobID" runat="server" SkinID="GridLink"></asp:HyperLink>
                                            <asp:HiddenField ID="hinhJobID" runat="server" />
                                            <asp:HiddenField ID="hinhPaceID" runat="server" />
                                            <asp:HiddenField ID="hinhDictIDs" runat="server" />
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
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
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
                                                        <asp:LinkButton ID="lnkHeaderjobType" runat="server" CommandName="Sort" CommandArgument="JOBTYPE"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblJobType" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="6%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="DATEOFCREATION">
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
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderCreatedDate" runat="server" CommandName="Sort" CommandArgument="DATEOFCREATION"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCreatedDate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="JOBSTATUS">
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
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderJobStatus" runat="server" CommandName="Sort" CommandArgument="JOBSTATUS"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkJobStatus" runat="server" SkinID="GridLink"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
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
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderTermsCount" runat="server" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTermsCount" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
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
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderCodingStatus" runat="server" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodingStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            <asp:HiddenField ID="hinhUpdateStatus" runat="server" />
                                            <asp:Label ID="lblUpdateStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            <asp:HiddenField ID="hinhFreqWeek" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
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
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderDeleteStatus" runat="server" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hinhDeleteStatus" runat="server" />
                                            <asp:LinkButton ID="lnkDeleteStatus" runat="server" OnClick="lnkDeleteStatus_Click"
                                                SkinID="GridLink"></asp:LinkButton>
                                            <asp:Label ID="lblDeleteStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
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
	<tr height='40px'>
	<TD>
            </td>
        </tr>
        </asp:panel>
    </table>
    <asp:hiddenfield id="hinhPaceJobID" runat="server" />
    <asp:hiddenfield id="hinhJobID" runat="server" />
    <asp:hiddenfield id="hinhDictID" runat="server" />
    <asp:hiddenfield id="hinhCodingStatus" runat="server" />
</asp:Content>

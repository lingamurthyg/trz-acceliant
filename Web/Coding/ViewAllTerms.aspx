<%@ Page Title="" Language="C#" MasterPageFile="Coding.Master" AutoEventWireup="true" CodeBehind="ViewAllTerms.aspx.cs" Inherits="Acceliant.Coding.ViewAllTerms" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="ViewContent" ContentPlaceHolderID="cphCoding" runat="server">
    <script language="javascript" type="text/javascript">
        function OpenLLTName(intJobID, intPaceJobID, intVTermID, intFieldValue, strFieldName) {
            var fieldtest = '../Coding/PrefTerm.aspx?JobID=' + intJobID + '&PaceJobID=' + intPaceJobID + '&VTermID=' + intVTermID + '&FieldValue=' + intFieldValue + '&FieldName=' + strFieldName;
            ShowPopup(700, 400, fieldtest)
            return false;
        }
        function OpenAuditTrial(intJobID, intPaceJobID, intVTermID, strVTermValue) {
            var fieldtest = '../Coding/AuditTerm.aspx?JobID=' + intJobID + '&PaceJobID=' + intPaceJobID + '&VTermID=' + intVTermID + '&VTerm=' + strVTermValue;
            ShowPopup(700, 400, fieldtest)
            return false;
        }
        function SelectStatus(intJobID, intPaceJobID, intVTermID, strUID, strStatus, strSubject, strVisitname, strSectionname, strterm, strFieldname, strDictCode, strDictClass, strDictID) {
            var e = document.getElementById(strStatus);
            var Val = e.options[e.selectedIndex].value
            var strDictCode = document.getElementById('<%=hinhDictCode.ClientID%>').value;
            var strDictClass = document.getElementById('<%=hinhDictClass.ClientID%>').value
            window.location.href = "ViewAllTerms.aspx?PageSelected=ViewTerms&FromPage=UpdateStatus&JobID=" + intJobID + "&PaceJobID=" + intPaceJobID + "&VTermID=" + intVTermID + "&UID=" + strUID + "&Status=" + Val + "&SubjectIDs=" + strSubject + "&VisitName=" + strVisitname + "&SectionName=" + strSectionname + "&FieldName=" + strFieldname + "&Term=" + strterm + "&DictCode=" + strDictCode + "&DictClass=" + strDictClass + "&DictID=" + strDictID + "&Val=" + strDictID;
            return false;
        }

    </script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td align="left">
                <div class="filters">
                    <table style="width: 99%;" align="left" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td class="tdnowrap" align="left" valign="bottom">
                                <div class="filters-active">
                                    <asp:label id="lblShowHide" runat="server" skinid="ListStatus"></asp:label>Fsu
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:checkbox id="chkNotCoded" runat="server" autopostback="true" checked="true"
                                        oncheckedchanged="chkNotCoded_CheckedChanged" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:checkbox id="chkReview" runat="server" autopostback="true" checked="true" oncheckedchanged="chkReview_CheckedChanged" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:checkbox id="chkProvisional" runat="server" autopostback="true" checked="true"
                                        oncheckedchanged="chkProvisional_CheckedChanged" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:checkbox id="chkCompleted" runat="server" autopostback="true" checked="true"
                                        oncheckedchanged="chkCompleted_CheckedChanged" />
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
                        <td class="tdnowrap" valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:label id="lblCodingHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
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
                                        <asp:validationsummary id="vsumMessages" runat="server" cssclass="mandatory" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;&nbsp;<asp:label id="lblStatusMsg" runat="server" skinid="MandatoryText"></asp:label>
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
        <tr>
            <td class="RightTableHeaderTop" valign="top"> 
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td colspan="4">
                            <table width="75%" cellpadding="0" cellspacing="0" align="left" class="table_border">
                                <tr>
                                    <td>
                                        <asp:gridview id="dbgTermCount" runat="server" width="100%" onrowdatabound="dbgTermCount_RowDataBound"
                                            showheaderwhenempty="True" skinid="RegularGridView">
                                            
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotal" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="5%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNotCoded" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="5%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblReview" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="5%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProvisional" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="5%" />
                                                </asp:TemplateField>                                               
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCompleted" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="5%" />
                                                </asp:TemplateField>
                                                 <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDeleted" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="5%" />

                                                 </asp:TemplateField>
                                               
                                            </Columns>
                                        </asp:gridview>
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
            </td>
        </tr>
        <tr style="height: 5px;">
            <td></td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table border="0" cellpadding="2" cellspacing="1" style="width: 100%">
                                <tr valign="middle">
                                    <td valign="bottom" align="right">
                                        <asp:button id="cmdUpdateCRF" runat="server" onclick="cmdUpdateCRF_Click" />
                                        <asp:button id="cmdShowSubject" runat="server" onclick="cmdShowSubject_Click" />
                                        <asp:button id="cmdHideSubject" runat="server" onclick="cmdHideSubject_Click" />
                                        <%--<asp:Button ID="cmdSubject" runat="server" OnClick="cmdSubject_Click" />
                                        <asp:Button ID="cmdPreffered" runat="server" OnClick="cmdPreffered_Click" />
                                        <asp:Button ID="cmdVerbatim" runat="server" OnClick="cmdVerbatim_Click" />--%>
                                        <asp:button id="cmdFilter" runat="server" onclick="cmdFilter_Click" />
                                        <asp:button id="cmdReset" runat="server" onclick="cmdReset_Click" />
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
                            <asp:gridview id="dbgJobList" runat="server" width="100%" onrowdatabound="dbgJobList_RowDataBound"
                                showheaderwhenempty="True" skinid="RegularGridView"   AllowSorting="True" OnSorting="SortGrid" onrowcommand="dbgJobList_RowCommand">
                                <Columns>
                                    <asp:TemplateField SortExpression="acceliant-job-id">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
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
                                                        <asp:LinkButton ID="lnkHeaderjobID"  CommandName="Sort" CommandArgument="acceliant-job-id" runat="server" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblJobID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            <asp:HiddenField ID="hinhPaceID" runat="server" />
                                            <asp:HiddenField ID="hinhDictCode" runat="server" />
                                            <asp:HiddenField ID="hinhDictClass" runat="server" />
                                            <asp:HiddenField ID="hinhUID" runat="server" />
                                            <asp:HiddenField ID="hinhVTermID" runat="server" />
                                            <asp:HiddenField ID="hinhFieldName" runat="server" />
                                            <asp:HiddenField ID="HinhVisitID" runat="server" />
                                             <asp:HiddenField ID="HinhSectionID" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="7%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="subject-id">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:TextBox ID="txtsubjectid" runat="server" Width="90%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderSubjectid" runat="server"  CommandName="Sort" CommandArgument="subject-id" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkSubjectID" runat="server" CommandName="CRF" CommandArgument='<%# Eval("JOBID")%>' SkinID="GridLink"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">                                               
                                                <tr>
                                                    <td height="10%">
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderVisitName" runat="server" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblVisitName" runat="server" SkinID="GridRowLabel"></asp:Label>                                             
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                             <table cellspacing="4">
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:TextBox ID="txtSectionName" runat="server" Width="90%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderSectionName" runat="server" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSectionName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                           
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>

                                        <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td class="tdnowrap">
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderMrRowID" runat="server" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblMrRowId" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>

                                    <asp:TemplateField SortExpression="v-term">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:TextBox ID="txtterm" runat="server" Width="98%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderTerm" runat="server"  CommandName="Sort" CommandArgument="v-term" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTerm" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="c-term">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:TextBox ID="txtlltname" runat="server" Width="98%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderLLTTerm" runat="server" CommandName="Sort" CommandArgument="c-term" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkLLTName" runat="server" SkinID="GridLink"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="confidence">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                               
                                                <tr>
                                                    <td height="10%">
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderScore" runat="server" CommandName="Sort" CommandArgument="confidence"  SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblScore" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="5%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="coded-by">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:TextBox ID="txtcodedby" runat="server" Width="90%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderCodedBy" runat="server" CommandName="Sort" CommandArgument="coded-by" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodedBy" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="8%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="coding-date">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">                                                
                                                <tr>
                                                    <td height="10%">
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderDate" runat="server" CommandName="Sort" CommandArgument="coding-date"  SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">                                                
                                                <tr>
                                                    <td height="10%">
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderAuditTrial" runat="server" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkAuditTrial" runat="server" SkinID="GridLink"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField  SortExpression="coding-status">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">                                               
                                                <tr>
                                                    <td height="10%">
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdnowrap">
                                                        <asp:LinkButton ID="lnkHeaderStatus" CommandName="Sort" CommandArgument="coding-status" runat="server" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hinhStatus" runat="server" />
                                            <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgSuggestion" runat="server" CommandName="Suggestion" CommandArgument='<%# Eval("JobID") + "|" + Eval("PaceJobID") + "|" + Eval("VTermID") + "|" + Eval("LLTName") + "|" + Eval("UID") + "|" + Eval("Term") + "|" + Eval("DictCode") + "|" + Eval("SubjectID") + "|ViewTerms" %>' />
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:gridview>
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
        <tr style="height: 40px;">
            <td></td>
        </tr>
    </table>
    <asp:hiddenfield id="hinhPaceJobID" runat="server" />
    <asp:hiddenfield id="hinhJobID" runat="server" />
    <asp:hiddenfield id="hinhDictID" runat="server" />
    <asp:hiddenfield id="hinhVTermsID" runat="server" />
    <asp:hiddenfield id="hinhUIDs" runat="server" />
    <asp:hiddenfield id="hinhStatus" runat="server" />
    <asp:hiddenfield id="hinhSubjectID" runat="server" />
    <asp:hiddenfield id="hinhVisitName" runat="server" />
    <asp:hiddenfield id="hinhSectionName" runat="server" />
    <asp:hiddenfield id="hinhTerm" runat="server" />
    <asp:hiddenfield id="hinhFieldNames" runat="server" />
    <asp:hiddenfield id="hinhDictClass" runat="server" />
    <asp:hiddenfield id="hinhDictCode" runat="server" />
    <asp:hiddenfield id="hinhUpdateStatus" runat="server" />
</asp:Content>

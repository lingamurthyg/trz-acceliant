<%@ Page Title="" Language="C#" MasterPageFile="Coding.Master" AutoEventWireup="true" CodeBehind="Suggestion.aspx.cs" Inherits="Acceliant.Coding.Suggestion" %>
<asp:Content ID="SuggestionContent" ContentPlaceHolderID="cphCoding" runat="server">
    <script type="text/javascript" language="javascript">
    function SelectedValue(SelectedVal, chkbox) {
        var arrGrpId;
        var arrGrpName;
        var lPosition = -1;
        var GrpIdToRemove = ',' + SelectedVal;
        var GrpIds = document.getElementById('<%=hinhSelectedVal.ClientID%>').value;
        if (document.getElementById('<%=hinhSelectedVal.ClientID%>').value != ' ') {
            if (document.getElementById(chkbox).checked) {
                lPosition = document.getElementById('<%=hinhSelectedVal.ClientID%>').value.search(SelectedVal);
                if (lPosition == -1) {
                   document.getElementById('<%=hinhSelectedVal.ClientID%>').value = document.getElementById('<%=hinhSelectedVal.ClientID%>').value + ',' + SelectedVal;
                }
            }
            else {
                document.getElementById('<%=hinhSelectedVal.ClientID%>').value = GrpIds.replace(GrpIdToRemove, '');
            }
        }
        return true;
    }
        function Test(jobid, pacejobid, vtermid, ctermid, ctermcode, lltname, vterm, DictCode, SubId)
    {
        var Values = jobid + "|" + pacejobid + "|" + vtermid + "|" + lltname + "|" + ctermcode + "|" + vterm + "|" + DictCode + "|" + SubId + "|ViewTerms";
        window.location.href = "Suggestion.aspx?PageSelected=Suggestion&FromPage=Accept&SelectedValue=" + Values + "&CTermID="+ctermid;       
        return true;
    }
    function AssignQry(strCRFObjectID, strVisitID, strSectionID, strFieldID, strMRRowID) {
        var fieldtest = '../CRF/RaiseManualQuery.aspx?FROMPAGE=CODING&CRFOBJECTID=' + strCRFObjectID + '&VISITID=' + strVisitID + '&SECTIONID=' + strSectionID + '&FIELDID=' + strFieldID + '&MRROWID=' + strMRRowID;
        ShowPopup(700, 400, fieldtest)
        return false;
    }
    function QuickManualCoding(jobid, pacejobid, vtermid, lltname, ctermcode, vterm, DictCode, lltval) {
        var lltname = document.getElementById(lltname).value;
        var ctermcode = document.getElementById(ctermcode).value;
        var fieldtest = "QuickManualCoding.aspx?FROMPAGE=Suggestion&JOBID=" + jobid + "&PACEJOBID=" + pacejobid + "&VTERMID=" + vtermid + "&LLTNAME=" + lltname + "&CTERMCODE=" + ctermcode + "&VTERM=" + vterm + "&DICTCODE=" + DictCode;
        ShowPopup(500, 200, fieldtest)
        return false;        
    }
    function QuickManualCodingSubmit(Values, EnteredTerm) {
        window.location.href = "Suggestion.aspx?PageSelected=Suggestion&FromPage=QuickManualCoding&SelectedValue=" + Values + "&TERMENTERED=" + EnteredTerm;
        return false;        
    }
    function TermList(jobid, pacejobid, DictCode) {
        window.location.href = "ViewAllTerms.aspx?JobID=" + jobid + "&PaceJobID=" + pacejobid + "&DictCode=" + DictCode;
        return false;
    }
</script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">       
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="tdnowrap" valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblCodingHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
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
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 70px" valign="top">
                        <td style="width: 40%">
                            <table style="width: 100%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%; height: 70px" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;border-color:White;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td class="tdnowrap" style="width: 18%;">
                                                                <asp:Label ID="lblHideTerm" SkinID="DashboardText" runat="server"></asp:Label>
                                                            </td> 
                                                            <td class="tdnowrap" align="right">
                                                                <asp:Button ID="cmdRefreshHide" runat="server" OnClick="cmdRefreshHide_Click" />
                                                            </td>                                                          
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 3px">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="tdnowrap">
                                                    <table class="userdetails_content" style="width: 100%; height: 30px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td valign="top">
                                                                <table style="width: 80%;" cellpadding="3" cellspacing="0" border="0">                                                                    
                                                                    <tr align="left">                                                                        
                                                                            <asp:Repeater ID="rptHideTerms" runat="server" OnItemDataBound="rptHideTerms_ItemDataBound">
                                                                                <HeaderTemplate>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>                                                                                        
                                                                                        <td>
                                                                                            <asp:Panel ID="pnlChk" runat="server">
                                                                                                <asp:CheckBox ID="chkTerm" runat="server" />
                                                                                                <asp:HiddenField ID="hinhChkVal" runat="server" />
                                                                                                <asp:Label ID="lblTerms" runat="server" SkinID="FieldText"></asp:Label>
                                                                                            </asp:Panel>
                                                                                        </td>                                                                                        
                                                                                </ItemTemplate>
                                                                                <FooterTemplate>
                                                                                </FooterTemplate>
                                                                            </asp:Repeater>                                                                        
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="box_footer">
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
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table width="97%" align="center" cellpadding="0" cellspacing="0" border="0" >
                    <tr >
                        <td valign="top">
                            <table width="98%" align="left" cellpadding="0" cellspacing="0" border="0" >
                                <tr>
                        <td valign="top">
                            <table width="100%" align="left" cellpadding="1" cellspacing="1" border="0" class="userdetails_content" >
                        <tr class="box_header">
                            <td width="10%" >
                                &nbsp;<asp:Label ID="lblDictionary" runat="server" SkinID="GridHeaderText"></asp:Label>
                            </td>
                            <td width="10%">
                                &nbsp;<asp:Label ID="lblVTermName" runat="server" SkinID="GridHeaderText"></asp:Label>
                            </td>
                            <td width="5%">
                                &nbsp;<asp:Label ID="lblUID" runat="server" SkinID="GridHeaderText"></asp:Label>
                            </td>
                            <td width="10%">
                                &nbsp;<asp:Label ID="lblLLTName" runat="server" SkinID="GridHeaderText"></asp:Label>
                            </td>
                            <td width="5%">
                                &nbsp;<asp:Label ID="lblAction" runat="server" SkinID="GridHeaderText"></asp:Label>
                            </td>
                            <td width="60%">
                                &nbsp;<asp:Button ID="cmdSearchDictionary" runat="server" 
                                    onclick="cmdSearchDictionary_Click" />
                                <asp:Button ID="cmdQuickManualCoding" runat="server" />
                                <asp:Button ID="cmdAssignDNC" runat="server" OnClick="cmdAssignDNC_Click" />
                                <asp:Button ID="cmdAssignQuery" runat="server" OnClick="cmdAssignQuery_Click"/>
                                <asp:Button ID="cmdTermList" runat="server"/>                      
                            </td>
                            </tr>
                        <tr>
                            <td style="height: 3px">
                            </td>
                        </tr>
                        <tr >
                            <td width="10%">
                                &nbsp;<asp:Label ID="lblDictVal" runat="server" SkinID="FieldText"></asp:Label>
                            </td>
                            <td width="10%">
                                &nbsp;<asp:Label ID="lblVTermVal" runat="server" SkinID="FieldText"></asp:Label>
                            </td>
                            <td width="5%">
                                &nbsp;<asp:Label ID="lblUIDValue" runat="server" SkinID="FieldText"></asp:Label>
                            </td>
                            <td width="10%">
                                &nbsp;<asp:Label ID="lblLLTValue" runat="server" SkinID="FieldText"></asp:Label>
                            </td>
                            <td width="5%">
                            <asp:Panel ID="pnlReject" runat="server">
                                &nbsp;<asp:Button ID="cmdReject" runat="server" OnClick="cmdReject_Click" />
                            </asp:Panel>
                            </td>
                            <td width="60%">            
                            </td>
                            </tr>        
                        </table>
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
                            &nbsp;
                        </td>
                    </tr>
    <tr>
            <td style="height: 8px">
            </td>
        </tr>        
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 70px" valign="top">
                        <td style="width: 40%">
                            <table style="width: 100%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 98%; height: 70px" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;border-color:White;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td class="tdnowrap" style="width: 18%;">
                                                                <asp:Label ID="lblPrefHeading" SkinID="DashboardText" runat="server"></asp:Label>
                                                            </td>
                                                            <td class="tdnowrap" style="width: 15%;">
                                                                <asp:RadioButton ID="rbTopSuggestion" runat="server" SkinID="DashboardText" GroupName="Suggestion" AutoPostBack="true"
                                                                    OnCheckedChanged="rbTopSuggestion_CheckedChanged" />
                                                            </td>
                                                            <td class="tdnowrap" style="width: 18%;">
                                                                <asp:RadioButton ID="rbStrongSuggestion" runat="server" SkinID="DashboardText" GroupName="Suggestion" AutoPostBack="true"
                                                                    OnCheckedChanged="rbStrongSuggestion_CheckedChanged" />
                                                            </td>
                                                            <td class="tdnowrap" style="width: 12%;">
                                                                <asp:RadioButton ID="rbAllSuggestion" runat="server" SkinID="DashboardText" GroupName="Suggestion" AutoPostBack="true"
                                                                OnCheckedChanged="rbAllSuggestion_CheckedChanged" />
                                                            </td>
                                                            <td class="tdnowrap" style="width: 12%;">
                                                                <asp:Label ID="lblFilterKeyPhrase" SkinID="DashboardText" runat="server"></asp:Label>                                                                
                                                            </td>
                                                            <td class="tdnowrap" style="width: 9%;">
                                                            <asp:DropDownList ID="ddlKeyPhrase" runat="server" 
                                                                    onselectedindexchanged="ddlKeyPhrase_SelectedIndexChanged" AutoPostBack="true" >
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td class="tdnowrap" style="width: 9%;">
                                                                <asp:Label ID="lblPhrase" SkinID="DashboardText" runat="server"></asp:Label>                                                                
                                                            </td>
                                                            <td class="tdnowrap" style="width: 7%;">
                                                                <asp:DropDownList ID="ddlPhrase" runat="server" 
                                                                    onselectedindexchanged="ddlPhrase_SelectedIndexChanged" AutoPostBack="true">
                                                                </asp:DropDownList>
                                                            </td>                                                            
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 3px">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table class="userdetails_content" style="width: 100%; height: 70px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td valign="top">
                                                                <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td height="3%">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblPrefTerm" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="box_footer">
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
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>        
    </table>
    <asp:HiddenField ID="hinhJobID" runat="server" />
    <asp:HiddenField ID="hinhPaceJobID" runat="server"/>
    <asp:HiddenField ID="hinhVTermID" runat="server" />
    <asp:HiddenField ID="hinhLLTName" runat="server" />
    <asp:HiddenField ID="hinhUID" runat="server" />
    <asp:HiddenField ID="hinhCTermID" runat="server" />
    <asp:HiddenField ID="hinhMultiTermCode" runat="server" />
    <asp:HiddenField ID="hinhVTerm" runat="server" />
    <asp:HiddenField ID="hinhSelectedVal" runat="server" />
    <asp:HiddenField ID="hinhAccept" runat="server" />
    <asp:HiddenField ID="hinhDictCode" runat="server" />
    <asp:HiddenField ID="hinhKeyPhrase" runat="server" />
    <asp:HiddenField ID="hinhAssignDNC" runat="server" />
    <asp:HiddenField ID="hinhName" runat="server" />
    <asp:HiddenField ID="hinhPhrase" runat="server" />
    <asp:HiddenField ID="hinhSubjectID" runat="server" />    
</asp:Content>

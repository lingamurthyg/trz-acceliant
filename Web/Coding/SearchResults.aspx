<%@ Page Title="" Language="C#" MasterPageFile="Coding.Master" AutoEventWireup="true" CodeBehind="SearchResults.aspx.cs" Inherits="Acceliant.Coding.SearchResults" %>
<asp:Content ID="SearchResultsContent" ContentPlaceHolderID="cphCoding" runat="server">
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
    function Test(jobid, pacejobid, vtermid, ctermid, LLtName, UID, vterm, strDictCode, strFieldNamesAndValues,obj) {
        
        ctermid = $(obj).attr('CTermValue');                
        window.location.href = "SearchResults.aspx?FromPage=Accept&JobID=" + jobid + "&PaceJobID=" + pacejobid + "&VTermID=" + vtermid + "&CTermID=" + ctermid + "&UID=" + UID + "&LLTName=" + LLtName + "&VTerm=" + vterm + "&DictCode=" + strDictCode + "&FieldNamesAndValues=" + strFieldNamesAndValues;
        return true;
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
                        <td class="tdnowrap" valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>                                    
                                    <td valign="bottom" align="left" style="width: 27%;">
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
        <tr style="height: 5px;">
            <td>                
            </td>
        </tr>
        <asp:Panel ID="pnlSearchResult" runat="server">
        <tr>
            <td class="tdnowrap" valign="top">
                <table width="97%" align="center" cellpadding="0" cellspacing="0" border="0" >
                    <tr >
                        <td class="tdnowrap" valign="top">
                            <table width="50%" align="left" cellpadding="0" cellspacing="0" border="0" >
                                <tr>
                        <td valign="top">
                            <table width="50%" align="left" cellpadding="1" cellspacing="1" border="0" class="userdetails_content" >
                        <tr class="box_header">
                            <td width="10%" >
                                &nbsp;<asp:Label ID="lblDictionary" runat="server" SkinID="GridHeaderText"></asp:Label>
                            </td>
                            <td width="10%">
                                &nbsp;<asp:Label ID="lblVTermName" runat="server" SkinID="GridHeaderText"></asp:Label>
                            </td>
                            <td width="10%">
                                &nbsp;<asp:Label ID="lblUID" runat="server" SkinID="GridHeaderText"></asp:Label>
                            </td>
                            <td width="10%">
                                &nbsp;<asp:Label ID="lblLLTName" runat="server" SkinID="GridHeaderText"></asp:Label>
                            </td>
                            <td width="10%">
                                &nbsp;<asp:Label ID="lblAction" runat="server" SkinID="GridHeaderText"></asp:Label>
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
                            <td width="10%">
                                &nbsp;<asp:Label ID="lblUIDValue" runat="server" SkinID="FieldText"></asp:Label>
                            </td>
                            <td width="10%">
                                &nbsp;<asp:Label ID="lblLLTValue" runat="server" SkinID="FieldText"></asp:Label>
                            </td>
                            <td width="10%">
                            <asp:Panel ID="pnlReject" runat="server">
                                &nbsp;<asp:Button ID="cmdReject" runat="server" OnClick="cmdReject_Click" />
                            </asp:Panel>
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
        </asp:Panel>
        <tr style="height: 5px;">
            <td>                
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
                                                                            <asp:CheckBox ID="chkTerm" runat="server"/>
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
        <tr style="height: 5px;">
            <td>
                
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
                                                            <td class="tdnowrap" align="right" style="width: 15%;"> 
                                                                <asp:Button ID="cmdNewSearch" runat="server" OnClick="cmdNewSearch_Click" />
                                                                <asp:Button ID="cmdSuggestion" runat="server" OnClick="cmdSuggestion_Click" />                                                               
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


<table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        
        <tr>
            <td>
                <table width="99%" cellpadding="5" cellspacing="2" border="0" align="center">
                    <tr>
						<td>
                            
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
</table>
    <asp:HiddenField ID="hinhJobID" runat="server" />
    <asp:HiddenField ID="hinhPaceJobID" runat="server" />
    <asp:HiddenField ID="hinhVTermID" runat="server" />
    <asp:HiddenField ID="hinhLLTName" runat="server" />
    <asp:HiddenField ID="hinhUID" runat="server" />
    <asp:HiddenField ID="hinhCTermID" runat="server" />
    <asp:HiddenField ID="hinhMultiTermCode" runat="server" />
    <asp:HiddenField ID="hinhVTerm" runat="server" />
    <asp:HiddenField ID="hinhCTermCode" runat="server" />
    <asp:HiddenField ID="hinhSelectedVal" runat="server" />
    <asp:HiddenField ID="hinhAccept" runat="server" />
    <asp:HiddenField ID="hinhFieldValuesAndNames" runat="server" />
    <asp:HiddenField ID="hinhDictCode" runat="server" />  
    <asp:HiddenField ID="hinhCtermValue" runat="server" />   
    <asp:HiddenField ID="hinhName" runat="server" /> 
</asp:Content>

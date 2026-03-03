<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="BulkFreezeUnFreeze.aspx.cs" Inherits="Acceliant.Subjects.BulkFreezeUnFreeze" %>
<asp:Content ID="BulkFreezeUnFreezeContent" ContentPlaceHolderID="cphSubjects" runat="server">
    <script language="javascript" type="text/javascript">
    function SelectSites(txtsites, hinhsites,hinhFreezeMode) {
        var strTxtSites = document.getElementById(txtsites).value;
        var strSiteIDs = document.getElementById(hinhsites).value;
        if (strTxtSites == "")
            strSiteIDs = "";
        var fieldtest = '../Sites/SitesPopup.aspx?SelectionMode=M&FromPage=BulkFreezeUnFreeze&ctlId=' + hinhsites + '&ctlTxt=' + txtsites + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites + '&BulkFreezeMode=' + document.getElementById('<%=hinhMode.ClientID%>').value;
        ShowPopup(700, 400, fieldtest)
        return false;
    }
    function SelectAll(txtsites, hinhsites, hinhFreezeMode) {
        document.getElementById('<%=txtSiteIDs.ClientID%>').value = "All";
        document.getElementById('<%=hinhSiteIDs.ClientID%>').value = "";       
        return false;
    }   
    function Validate() {
                var t = true;
                var qrycount = 0;
                qrycount = document.getElementById('<%=hdnOpenQueriesCnt.ClientID%>').value;
                var status = document.getElementById('<%=hinhMode.ClientID%>').value;
                var errorMessage1 = document.getElementById('<%=hinhErrMsg1.ClientID%>').value.split('|');                
                var objSites = document.getElementById('<%=txtSiteIDs.ClientID%>');

                if (document.getElementById('<%=txtResonValue.ClientID%>').value == "") {
                    alert(errorMessage1[5]);
                    return false;
                }

                if (document.getElementById('<%=txtSiteIDs.ClientID%>').value == "") {
                    if (status == "Z") {
                        alert(errorMessage1[0]);
                        return false;
                    }
                    else {
                        alert(errorMessage1[1]);
                        return false;
                    }
                }

               if (status == "Z") 
                {
                    if (qrycount != "0") 
                    {
                        if (!confirm(errorMessage1[3]))
                        {
                            t = false;                            
                        }
                        else
                        {
                            t = true;
                        }
                    }

                    if (t == true) 
                    {
                        if (!confirm(errorMessage1[2])) 
                        {
                            t = false;
                        }
                    }                    
                    return t;         
                }
                else 
                {
                    if (!confirm(errorMessage1[4])) 
                    {
                        t = false;
                    }
                    else 
                    {
                        t = true;
                    }
                }        
        return t;
    }    
</script>
<table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
		<tr style="height: 10px">
            <td>
            </td>
        </tr> 
        <tr>
            <td>
                <table style="width: 98%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td class="tdnowrap" valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                        <asp:ValidationSummary ID="vsumGroups" runat="server" CssClass="mandatory" />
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
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 60%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 25%" align="left">
                                        <table style="width: 65%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="Label1" SkinID="DashboardText" Text = "Bulk Freeze/UnFreeze" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
											<tr><td style="height: 3px"></td></tr>  
											 <tr>
                                            <td class="tdnowrap">
                                                <table class="userdetails_content" style="width: 100%; height: 150px" cellspacing="0" cellpadding="0" border="0">     
												<tr class="dashboard_content">
                                                <td>
                                                    <table style="width: 96%" cellpadding="5" cellspacing="0" border="0">
                                                        <tr>
                                                            <td width="1%">
                                                            </td>
                                                            <td class="tdnowrap" width="25%" align="left">
                                                                <asp:Label ID="lblChooseOption" SkinID="FieldText" runat="server"></asp:Label>
                                                            </td>
                                                            <td class="tdnowrap" width="71%" align="left">
                                                                <asp:RadioButton ID="rbFreezeSites" runat="server" Checked="true"
                                                                 GroupName="FreezeUnFreeze" AutoPostBack="True"
                                                                 oncheckedchanged="rbFreezeSites_CheckedChanged"/>
                                                                <asp:RadioButton ID="rbUnFreezeSites" runat="server" AutoPostBack="True"
                                                                    GroupName="FreezeUnFreeze" oncheckedchanged="rbUnFreezeSites_CheckedChanged" />
                                                            </td>                                                           
                                                        </tr>
                                                        <tr>
                                                            <td width="1%">
                                                            </td>
                                                            <td class="tdnowrap" width="25%" align="left">
                                                                <asp:Label ID="lblChooseSites" SkinID="FieldText" runat="server"></asp:Label>
                                                            </td>
                                                            <td class="tdnowrap" width="71%" align="left">
                                                                <asp:TextBox ID="txtSiteIDs" runat="server" Height="75px" Width="200px" TextMode="MultiLine"
                                                                    Rows="3" ></asp:TextBox>
                                                                    <asp:HiddenField ID="hinhErrMsg1" runat="server" />  
                                                            </td>                                                           
                                                        </tr>
                                                        <tr valign="top">
                                                            <td width="1%">
                                                            </td>
                                                            <td class="tdnowrap" width="25%" align="left">                                                                
                                                            </td>
                                                            <td class="tdnowrap" width="71%" align="left">
                                                                <asp:Button ID="cmdAll" runat="server"/>
                                                                <asp:Button ID="cmdSelectSites" runat="server"/>                                                                
                                                            </td>                                                           
                                                        </tr>
                                                        <tr>
                                                            <td width="1%">
                                                            </td>
                                                            <td class="tdnowrap" width="25%" align="left">
                                                                <asp:Label ID="lblReasonHeading" SkinID="FieldText" runat="server"></asp:Label>
                                                            </td>
                                                            <td class="tdnowrap" width="71%" align="left">
                                                                <asp:TextBox ID="txtResonValue" runat="server" TextMode="MultiLine" Rows="5" Width="200px"></asp:TextBox>
                                                                <asp:HiddenField ID="hinhErrMsg" runat="server" /> 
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
                </table>
            </td>
        </tr>        
        <tr><td style="height: 10px"></td></tr>
		<tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>						
                        <td>
                            <asp:Button ID="cmdFreeze" runat="server" CausesValidation="true" onclick="cmdFreeze_Click" />                                           
                            <asp:Button ID="cmdUnFreeze" runat="server" CausesValidation="true" onclick="cmdUnFreeze_Click" />                                           
                            <asp:Button ID="cmdCancel" runat="server" CausesValidation="false" onclick="cmdCancel_Click"/>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr><td style="height: 20px"></td></tr>
        <tr>
            <td colspan="4">
                <table width="97%" cellpadding="0" cellspacing="0" align="center" border="0">
                    <tr>
                        <td>
                            <asp:GridView ID="dbgAuditList" runat="server" Width="80%" OnRowDataBound="dbgAuditList_RowDataBound"
                                ShowHeaderWhenEmpty="True" SkinID="RegularGridView">
                                <Columns>                                     
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="1">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="HeaderUserName" runat="server" SkinID="GridHeaderText"></asp:Label>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblLoginID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="25%"/>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="1">                                                          
                                                <tr>
                                                    <td>
                                                    <asp:Label ID="HeaderDateTime" runat="server" SkinID="GridHeaderText"></asp:Label>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDateTime" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%"/>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="1">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="HeaderSiteList" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSiteList" runat="server" SkinID="GridRowLabel"></asp:Label>                                                        
                                        </ItemTemplate>
                                        <HeaderStyle Width="30%"/>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="1">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="HeaderActionType" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblActionType" runat="server" SkinID="GridRowLabel"></asp:Label>                                                        
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%"/>
                                    </asp:TemplateField>        
                                    <asp:TemplateField >
                                        <HeaderTemplate>
                                            <table cellspacing="1">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="HeaderComments" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblComments" runat="server" SkinID="GridRowLabel"></asp:Label>                                                        
                                        </ItemTemplate>
                                        <HeaderStyle Width="30%"/>
                                    </asp:TemplateField>                                                
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhSiteIDs" runat="server"/>
    <asp:HiddenField ID="hinhMode" runat="server" />
    <asp:HiddenField ID="hdnOpenQueriesCnt" runat="server" />
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true"
    CodeBehind="RulesRerun.aspx.cs" Inherits="Acceliant.Subjects.RulesRerun" %>

<asp:Content ID="ctnRules" ContentPlaceHolderID="cphSubjects" runat="server">
    <script language="javascript" type="text/javascript">

        function TextEnable() {
            var objSubjectID;
            var objSiteID;

            if (document.getElementById('<%=radRunRulesForOne.ClientID%>').checked == true) {
                objSubjectID = document.getElementById('<%=txtSubjectID.ClientID%>');
                objSiteID = document.getElementById('<%=txtSiteID.ClientID%>');
                objSubjectID.disabled = false;
                objSiteID.disabled = true;
                objSiteID.value = '';
            }
            if (document.getElementById('<%=radRunRulesForAll.ClientID%>').checked == true) {
                objSubjectID = document.getElementById('<%=txtSubjectID.ClientID%>');
                objSiteID = document.getElementById('<%=txtSiteID.ClientID%>');
                objSubjectID.disabled = true;
                objSubjectID.value = '';
                objSiteID.disabled = false;
            }
        }


        function DisableSection() {
            if (document.getElementById('<%=radRunRuleForAllSec.ClientID%>').checked == true) {
                var gv = document.getElementById('<%=dbgSectionList.ClientID%>');
                var elements = gv.getElementsByTagName('input');
                for (var i = 0; i < elements.length; i++) {
                    if (elements[i].type == "checkbox") {
                        elements[i].disabled = true;
                    }
                }
            }
        }

        function EnableSection() {
            if (document.getElementById('<%=radRunRuleForSelect.ClientID%>').checked == true) {
                var gv = document.getElementById('<%=dbgSectionList.ClientID%>');
                var elements = gv.getElementsByTagName('input');
                for (var i = 0; i < elements.length; i++) {
                    if (elements[i].type == "checkbox") {
                        elements[i].disabled = false;
                    }
                }
            }
        }

        function Validate(txtSubjectID, strMsgUserSearchNoSpecialChars) {
            var ctlSubjectId;
            var strMsg = strMsgUserSearchNoSpecialChars.split('|');
            ctlSubjectId = document.getElementById(txtSubjectID);
            if (document.getElementById('<%=radRunRulesForOne.ClientID%>').checked == true && ctlSubjectId.value == '') {
                document.getElementById('<%=lblStatusMsg.ClientID%>').innerHTML = strMsg[0];
                return false;
            }
            if (document.getElementById('<%=radRunRuleForSelect.ClientID%>').checked == true) {
                if (!ClientCheck()) {
                    document.getElementById('<%=lblStatusMsg.ClientID%>').innerHTML = strMsg[1];
                    return false;
                }
            }
            alert(strMsg[2]);
        }

        function ClientCheck() {
            var valid = false;
            var gv = document.getElementById('<%=dbgSectionList.ClientID%>');
            var gvInputs = gv.getElementsByTagName("input")
            for (var i = 0; i < gvInputs.length; i++) {
                if (gvInputs[i] != null && gvInputs[i].type == "checkbox" && gvInputs[i].checked) {
                    valid = true;
                    break;
                }
            }
            return valid;
        }

        function SelectSites(txtClientId, valClientId) {
            var SiteIds;
            var SiteIdentifier;
            var fieldtest;
            SiteIds = document.getElementById(valClientId).value;
            SiteIdentifier = document.getElementById(txtClientId).value;
            fieldtest = '../Sites/SitesPopup.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&SiteIDs=' + SiteIds + '&SiteIdentifiers=' + SiteIdentifier + '&SelectionMode=M';
            ShowPopup(720, 400, fieldtest);
            return false;
        }
    </script>
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 20px">
            <td colspan="6">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <table style="width: 100%" cellpadding="0" cellspacing="0" border="0" align="center">
                    <tr>
                        <td style="width: 2%">
                            &nbsp;
                        </td>
                        <td style="width: 2%">
                            <img src="../images/rulesrerun.png" class="pageImageIcon dyn-color" style="width: 20px;
                                height: 20px;" />
                        </td>
                        <td class="tdnowrap" style="width: 90%">
                            <asp:label id="lblHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                        </td>
                        <td style="width: 5%;">
                            <asp:button id="cmdShowRules" runat="server" onclick="cmdShowRules_Click" />
                        </td>
                        <td style="width: 1%;">
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 20px">
            <td colspan="6">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td style="width: 1.60%">
                &nbsp;
            </td>
            <td align="left" valign="top" colspan="5">
                <table style="width: 50%" border="0" cellspacing="0" cellpadding="0" align="left">
                    <tr>
                        <td colspan="6">
                            <asp:label id="lblMandatory" runat="server" visible="False" skinid="Mandatory"></asp:label>
                            <asp:label id="lblStatusMsg" runat="server" skinid="Mandatory"></asp:label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            <asp:validationsummary id="vsumGroups" runat="server" cssclass="mandatory" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            <table width="100%" class="userdetails_content" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="box_header" style="width: 38%" align="left">
                                        <asp:label id="lblSubHeaderWRTR" runat="server" skinid="DashboardText"></asp:label>
                                    </td>
                                </tr>
                                <tr style="height:5px">
                                    <td>
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td>
                                        <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                            <tr>
                                                <td>
                                                    <asp:radiobutton id="radRunallrules" cssclass="PageText" groupname="radWhichRulesToRun"
                                                        runat="server" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:radiobutton id="radDonNot" cssclass="PageText" groupname="radWhichRulesToRun"
                                                        runat="server" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:radiobutton id="radRerun" cssclass="PageText" groupname="radWhichRulesToRun"
                                                        runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>

                                <tr style="height:10px">
                                    <td>
                                    &nbsp;
                                    </td>
                                </tr>
                                  <tr>
                                        <td class="box_footer">
                                        </td>
                                    </tr> 
                                </table>
                                </td>
                           </tr> 
                               <tr style="height:20px">
                                    <td>
                                    </td>
                                </tr>   
                               
                                 <tr>
                                    <td>
                                        <table style="width:100%" class="userdetails_content" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                   <asp:label id="lblSubHeaderWTRR" runat="server" skinid="DashboardText"></asp:label>
                                                </td>
                                            </tr>
                                             <tr>
                                                <td style="height: 3px">
                                                </td>
                                            </tr>
                                            <tr class="dashboard_content">
                                                <td style="height: 10px">
                                                </td>
                                            </tr>
                                            <tr class="dashboard_content">
                                                <td>
                                                    <table style="width:100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                        <td>
                                                        <table style="width:100%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td class="tdnowrap" style="width:90%">
                                                                <asp:radiobutton id="radRunRulesForOne" groupname="radWhereToRun"
                                                                    runat="server" />
                                                            </td>
                                                            <td class="tdnowrap" style="width:10%">
                                                                <asp:textbox id="txtSubjectID" runat="server"></asp:textbox>
                                                                </td>
                                                              </tr>
                                                          </table>
                                                        </td>

                                                        </tr>
                                                        <tr>
                                                            <td class="tdnowrap">
                                                                <asp:radiobutton id="radRunRulesForAll" groupname="radWhereToRun"
                                                                    runat="server" />
                                                            </td>
                                                            <td>
                                                                 <asp:textbox id="txtSiteID" runat="server"></asp:textbox>
                                                            </td>
                                                            <td>
                                                                 <asp:button id="cmdSelectSite" runat="server" />
                                                            </td>
                                                            
                                                            
                                                        </tr>
                                                         <tr class="dashboard_content">
                                                <td style="height: 10px">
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
                                  <tr style="height:20px">
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table style="width:100%" class="userdetails_content" cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                       <asp:label id="lblSubHeaderSTRR" runat="server" skinid="DashboardText"></asp:label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height:2px">
                                                </td>
                                            </tr>
                                            <tr class="dashboard_content">
                                                <td style="height: 10px">
                                                </td>
                                            </tr>
                                            <tr class="dashboard_content">
                                                <td>
                                                    <table width="100%" cellpadding="3" cellspacing="0" border="0">
                                                        <tr>
                                                            <td>
                                                                <asp:radiobutton id="radRunRuleForAllSec" cssclass="PageText" groupname="radWhichSection"
                                                                    runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:radiobutton id="radRunRuleForSelect" cssclass="PageText" groupname="radWhichSection"
                                                                    runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="3">
                                                                <asp:gridview id="dbgSectionList" runat="server" width="80%" onrowdatabound="dbgSectionList_RowDataBound"
                                                                    showheader="False" borderstyle="None" autogeneratecolumns="False" gridlines="None">
                                                                    <Columns>
                                                                        <asp:TemplateField>
                                                                            <ItemTemplate>
                                                                                <asp:CheckBox ID="chkSection" runat="server" CssClass="checkbox" />
                                                                                <asp:HiddenField ID="hinhSectionID" runat="server" />
                                                                                <asp:HiddenField ID="hinhSectionName" runat="server" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:gridview>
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
                                <tr style="height:10px">
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table width="100%" cellpadding="0" cellspacing="2" border="0">
                                            <tr>
                                                <td align="left">
                                                    <asp:button id="cmdSubmit" runat="server" cssclass="ButtonStyle" onclick="cmdSubmit_Click" />
                                                    <asp:button id="cmdCancel" runat="server" causesvalidation="False" cssclass="ButtonStyle"
                                                        onclick="cmdCancel_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                  <tr style="height:40px">
                                    <td>
                                    </td>
                                </tr>
                            </table>
            </td>
        </tr>
     </table>
     
    <asp:hiddenfield id="hinhSiteIDs" runat="server" />
</asp:Content>

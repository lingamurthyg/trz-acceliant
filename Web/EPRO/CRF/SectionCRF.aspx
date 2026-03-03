<%@ Page Title="" Language="C#" MasterPageFile="~/EproSite.master" AutoEventWireup="true" CodeBehind="SectionCRF.aspx.cs" Inherits="Acceliant.EPRO.CRF.SectionCRF" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../Styles/CRFCalendar.css" rel="Stylesheet" type="text/css" />
    <script language="javascript" src="..\scripts\Common.js" type="text/javascript"></script>
    <script language="javascript" src="scripts\CRF.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\calendar.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\partialdatecalendar.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <div  id="divCRF" runat="server" style="overflow:auto;">  
    <div id="divScript" runat="server"></div>    
    <table width="100%" cellpadding="0" cellspacing="0" class="TableBorder" style="height: 510px;" border="0">
        <tr>
        <td>
        <span>
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </span>
        </td>
        </tr>
        <tr style="height: 28px;">
            <td valign="top">
            
              </td>
        </tr>
        <tr >
        <td valign="top" style="height: 28px;" nowrap="nowrap">
        <table border="0" style="width:100%" cellpadding="3" cellspacing="0">
            <tr style="height:28px;" class="trHeaderLight" valign="top">
                        <td style="width:70%">
                            <asp:Button ID="cmdPrev" runat="server" 
                                Visible="False" onclick="cmdPrev_Click" />
                            <asp:Button ID="cmdNext" runat="server"
                                Visible="False" onclick="cmdNext_Click" />
                            <asp:Button ID="cmdSave" runat="server" onclick="cmdSave_Click" 
                                Visible="False" />
                            <asp:Button ID="cmdSubmit" runat="server" 
                                onclick="cmdSubmit_Click" Visible="False" />
                            <asp:Button ID="cmdCancel" runat="server" onclick="cmdCancel_Click" />
                        </td>
                        <td style="width:30%" align="right">
                            &nbsp;</td>
            </tr>
        </table>    
        </td>
        </tr> 
         <tr><td style="height: 30px;" align="left" nowrap="nowrap">
                 <table border="0" cellpadding="2" cellspacing="2"><tr><td>
                     <asp:Label ID="lblVisitName" runat="server" SkinID="HeaderTextBig"></asp:Label></td>
                     <td><asp:Image ID="imgNextArrow1" runat="server" ImageUrl="~/images/next.png" 
                             Visible="False" /></td>
                     <td><asp:Label ID="lblSectionLabel" runat="server" SkinID="HeaderTextBig"></asp:Label>
                  </td>
                  <td>
                    (<asp:Label ID="lblStatusVal" runat="server"   SkinID="HeaderText"></asp:Label>)
                  </td>
                  </tr></table>
              </td>
         </tr>  
        <tr>
            <td valign="top" >
                <div  id="divSRE" runat="server">
                    <table border="0" width="100%" cellpadding="2" cellspacing="0">
                    <tr><td>
                        <asp:Xml ID="xmlSRECRF" runat="server"></asp:Xml>
                    </td></tr>
                </table>
                </div>
            </td>
        </tr>

        <tr>
        <td valign="top"><asp:Panel ID="pnlMRESRE" runat="server" Visible="false">
            <table border="0" width="100%" cellpadding="2" cellspacing="0">
                <tr>
                    <td>
                        <table border="0" width="30%" cellpadding="2" cellspacing="0"><tr>
                            <td style="width:5%">
                                <asp:Button ID="cmdAddRowSR" runat="server"/>
                            </td>
                            <td style="width:5%">
                                <asp:Button ID="cmdTableView" runat="server" onclick="cmdTableView_Click"/>
                                </td>
                             <td style="width:90%">
                                <asp:Button ID="cmdResetSR" runat="server"/>
                              </td>
                        </tr></table></td>
                </tr>
                <tr>
                    <td>
                        <table border="0" width="100%" cellpadding="2" cellspacing="0"><tr><td>
                        <div>
                                <asp:Xml ID="xmlMRESRECRF" runat="server"></asp:Xml>
                         </div>
                         </td></tr>
                        </table>
                    </td>
                </tr>
            </table>   
           </asp:Panel>
        </td>
        </tr>

        <tr>
        <td valign="top"><asp:Panel ID="pnlMRE" runat="server" Visible="false">
            <table border="0" width="100%" cellpadding="2" cellspacing="0">
                <tr>
                    <td>
                        <table border="0" width="97%" cellpadding="2" cellspacing="0"><tr>
                            <td style="width:50%">
                                <asp:Button ID="cmdAddRowMR" runat="server" onclick="cmdAddRow_Click"/>
                                <asp:Button ID="cmdSREView" runat="server" />
                                <asp:Button ID="cmdDeleteRow" runat="server" onclick="cmdDeleteRow_Click"/>
                                <asp:Button ID="cmdSearchMR" runat="server" onclick="cmdSearchMR_Click"/>
                                <asp:Button ID="cmdResetMR" runat="server" onclick="cmdResetMR_Click" 
                                    Visible="False"/>
                            </td>
                            <td style="width:50%" class="RightTableHeaderTop" align="right">
                            <asp:Panel ID="pnlPaging" runat="server" Visible="false">
                            <table><tr><td>
                                <asp:Label ID="lblPages" width="180px" runat="server" nowrap="nowrap" SkinID="HeaderText"></asp:Label></td>
                                <td><asp:Label ID="lblPagesVal" runat="server" nowrap="nowrap" SkinID="HeaderText"></asp:Label></td>
                                 <td><ctlpaging:custompaging id="ctlCustomPaging" runat="server"></ctlpaging:custompaging></td>
                                 </tr></table>
                                 </asp:Panel>
                             </td>
                                
                        </tr></table></td>
                </tr>
                <tr>
                    <td>
                        <table border="0" width="100%" cellpadding="2" cellspacing="0"><tr><td>
                        <div class="mroverflowdiv" style="width:1100px; height:250px"">
                                <asp:Xml ID="xmlMRECRF" runat="server"></asp:Xml>
                         </div>
                         </td></tr>
                            <tr>
                                <td>
                                   
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>   
           </asp:Panel>
        </td>
        </tr>
        <tr style="height:20px">
        <td> <asp:Panel ID="pnlAggFormula" runat="server" Visible="False">
                                    </asp:Panel></td>
        </tr>
        <tr style="height:20px">
        <td></td>
        </tr>
    </table></div>
    <input type="hidden" id="hdnFieldInfo" name="hdnFieldInfo"/>
    <input type="hidden" id="hdnFieldValues" name="hdnFieldValues"/>
    <input type="hidden" id="hdnExitChk" name="hdnExitChk" value="0"/>
    <input type="hidden" id="hdnMRRowCount" name="hdnMRRowCount"/>
    <input type="hidden" id="hdnChangeDataFlag" name="hdnChangeDataFlag"/>
    <input type="hidden" id="hdnChangeDataReason" name="hdnChangeDataReason"/>
    <input type="hidden" id="hdnPropertyPage" name="hdnPropertyPage"/>
    <input type="hidden" id="hdnHeaderSubmiFlag" name="hdnHeaderSubmiFlag"/>
    <input type="hidden" id="hdnDelFlag" name="hdnDelFlag"/>
    <input type="hidden" id="hdnDelReason" name="hdnDelReason"/>
    <input type="hidden" id="hdnRowsToDelete" name="hdnRowsToDelete"/>
    <input type="hidden" id="hdnCRFObjectID" name="hdnCRFObjectID" runat="server"/>
    <asp:HiddenField ID="hinhSatifiedSourceFieldIds" runat="server" />
    <%if (ViewState["DELETEDVIEW"].ToString() == "N")
      {%>
    <input type="hidden" id="VisitID" name="VisitID" value="<%=ViewState["VISITID"].ToString()%>"/>    
    <input type="hidden" id="hinhMREasSRE" name="hinhMREasSRE" value="<%=intMREasSRE%>"/>
    <input type="hidden" id="hinhCurrentPage" name="hinhCurrentPage" value="<%=intCurrentPage%>"/>
    <input type="hidden" id="hinhmrsrtablename" name="hinhmrsrtablename" value="<%=strHTMLMRSRTableName%>"/>
    <input type="hidden" id="hinhmrtype" name="hinhmrsrtablename" value="<%=ViewState["MRFixed"].ToString()%>"/>
    <input type="hidden" id="hinhmrtablename" name="hinhmrtablename" value="<%=strHTMLMRTableName%>"/>
    <input type="hidden" id="hinhsaveflag" name="hinhsaveflag"/>
    <input type="hidden" id="hinhHideCols" name="hinhHideCols"/>
    <input type="hidden" id="hinhGlobalUpdateMessage" name="hinhGlobalUpdateMessage" value="<%=strGlobalUpdateMessage%>"/>
     <div id="tooltipper" style="display:none" class="tooltip"></div>
    <script language="javascript" type="text/javascript">
    <%if (strShowUIRule=="1") {%>
        UIRuleFunctions(<%=ViewState["VISITID"].ToString()%>);
        <%} %>
    </script>
    <script language="javascript" type="text/javascript">
        function SelectedFieldsUIRule(lstrSourceFieldName, lstrRuleType, lstrRuleText, lstrDisabledFieldnames, lstrDisabledFieldType, lstrSpanIds, lstrControlType, lstrSourceFieldID) {
            var disctrl = lstrDisabledFieldnames.split(","), i;
            var disabletype = lstrDisabledFieldType.split(",");
            var SpanIds = lstrSpanIds.split(",");
            var SpanId;
            var ctrlid;
            var rulecheck;
            var radioval = '';
            var radioIndex = -1;
            var sourceExists=false;
            var hdnSourceFieldStatus;
            hdnSourceFieldStatus = document.getElementById("<%=hinhSatifiedSourceFieldIds.ClientID%>");
            var sourceFieldsSatisfied = hdnSourceFieldStatus.value.split(",");
            if (lstrControlType == "radio") {
                if(sourceFieldsSatisfied.length>0)
                {
                    for (si = 0; si < sourceFieldsSatisfied.length; si++) {
                        if (parseInt(lstrSourceFieldID) == parseInt(sourceFieldsSatisfied[si])) {
                            sourceExists = true;
                        }
                    }
                }
                if (!sourceExists) {
                    if (hdnSourceFieldStatus.value == "")
                        hdnSourceFieldStatus.value = lstrSourceFieldID;
                    else
                        hdnSourceFieldStatus.value = hdnSourceFieldStatus.value + "," + lstrSourceFieldID;
                }
                for (radSource = 0; radSource < eval("document.forms[0]." + lstrSourceFieldName).length; radSource++) {
                    if (eval("document.forms[0]." + lstrSourceFieldName)[radSource].checked == true) {
                        radioIndex = radSource;
                        radioval = eval("document.forms[0]." + lstrSourceFieldName)[radSource].value;
                    }
                }
            }
            lstrRuleText = eval(lstrRuleText);
            if (lstrRuleText) {
                
                for (i = 0; i < disctrl.length; i++) {
                    ctrlid = disctrl[i];
                    SpanId = SpanIds[i];
                    if (document.getElementById(ctrlid) != null) {
                        if (lstrRuleType == "2") {
                            eval(SpanId).style.display = "none";
                        }
                        if (disabletype[i] == "edit" || disabletype[i] == "multiline") {
                            document.getElementById(ctrlid).setAttribute('disabled', true);
                            document.getElementById(ctrlid).value = "";
                        }
                        if (disabletype[i] == "check") {
                            document.getElementById(ctrlid).setAttribute('disabled', true);
                            document.getElementById(ctrlid).checked = false;
                        }
                        if (disabletype[i] == "radio" || disabletype[i] == "check") {
                            for (iradio = 0; iradio < eval("document.forms[0]." + ctrlid).length; iradio++) {
                                eval("document.forms[0]." + ctrlid)[iradio].setAttribute('disabled', true);
                                eval("document.forms[0]." + ctrlid)[iradio].checked = false;
                            }
                        }
                        if (disabletype[i] == "listbox" || disabletype[i] == "combobox") {
                            document.getElementById(ctrlid).selectedIndex = 0;
                            document.getElementById(ctrlid).setAttribute('disabled', true);
                        }
                    }
                }
            }
            else {
                var SourceRemovedList = '';
                if (sourceFieldsSatisfied.length > 0) {
                    for (si = 0; si < sourceFieldsSatisfied.length; si++) {
                        if (parseInt(lstrSourceFieldID) != parseInt(sourceFieldsSatisfied[si]) && sourceFieldsSatisfied[si]!="") {
                            if (parseInt(si) == 0) {
                                SourceRemovedList = lstrSourceFieldID;
                            }
                            else {
                                SourceRemovedList = SourceRemovedList + "," + lstrSourceFieldID;
                            }
                        }
                    }
                    hdnSourceFieldStatus.value = SourceRemovedList;
                }
                for (i = 0; i < disctrl.length; i++) {
                    ctrlid = disctrl[i];
                    SpanId = SpanIds[i];
                    if (document.getElementById(ctrlid) != null) {
                        if (lstrRuleType == "2") {
                            eval(SpanId).style.display = "block";
                        }
                        if (disabletype[i] == "edit" || disabletype[i] == "multiline") {
                            if (document.getElementById(ctrlid).disabled == true) {
                                document.getElementById(ctrlid).removeAttribute("disabled");
                                document.getElementById(ctrlid).value = "";
                            }
                        }
                        if (disabletype[i] == "check") {
                            document.getElementById(ctrlid).removeAttribute("disabled");
                            document.getElementById(ctrlid).checked = false;
                        }
                        if (disabletype[i] == "radio") {
                            for (iradio = 0; iradio < eval("document.forms[0]." + ctrlid).length; iradio++) {
                                if (eval("document.forms[0]." + ctrlid)[iradio].disabled == true) {
                                    eval("document.forms[0]." + ctrlid)[iradio].removeAttribute("disabled");
                                    eval("document.forms[0]." + ctrlid)[iradio].checked = false;
                                }
                            }
                        }
                        if (disabletype[i] == "listbox" || disabletype[i] == "combobox") {
                            if (document.getElementById(ctrlid).disabled == true) {
                                document.getElementById(ctrlid).selectedIndex = 0;
                                document.getElementById(ctrlid).removeAttribute("disabled");
                            }
                        }
                    }
                }
            }
        }
    </script>
    <script language="javascript" type="text/javascript">
    <%=Convert.ToString(ViewState["FieldEventAttach"])%>
    <%=Convert.ToString(ViewState["lstrPageStartUpUIRule"])%>
    <%=Convert.ToString(ViewState["lstrPageStartUpUIRuleforOtherSourceFields"])%>
    </script>
    <%} %>  

</asp:Content>

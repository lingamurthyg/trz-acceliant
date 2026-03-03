<%@ Page Title="" Language="C#" MasterPageFile="CRF.Master" AutoEventWireup="true" CodeBehind="SectionCRF.aspx.cs" Inherits="Acceliant.CRF.SectionCRF" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="TitleContent" ContentPlaceHolderID="cphPageContent" runat="server">
    <script language="javascript" src="..\scripts\calendar.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\partialdatecalendar.js" type="text/javascript"></script>
    <link rel='stylesheet' href='../css/calendar.css' title='calendar' />
    <script type="text/javascript" language="javascript">window.onbeforeunload = confirmExit;</script>
    <script>

        $("form").bind("keypress", function (e) {
            if (e.keyCode == 13) return false;
        });
    </script>
    <div id="divScript" runat="server"></div>
    <table width="99%" cellpadding="0" cellspacing="0" style="height: 220px;" border="0">
        <tr style="height: 28px;">
            <td valign="top">
                <asp:Panel ID="pnlHeader" runat="server">
                    <table border="0" style="width: 100%;" cellpadding="0" cellspacing="0">
                        <tr>
                            <td style="width: 20%" nowrap="nowrap">
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 29%">
                                            <asp:Label ID="lblSubjectID" runat="server" CssClass="textbold"></asp:Label>
                                        </td>
                                        <td style="width: 5px">-</td>
                                        <td style="width: 66%">
                                            <asp:Label ID="lblSubjectIDVal" runat="server" CssClass="textbold dyn-fore-color"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td style="width: 1%">
                                <img alt="" src="../images/crfsplitbar.png" />
                            </td>
                            <td style="width: 10%" nowrap="nowrap">
                                <table border="0" cellpadding="0" cellspacing="0" width="100%" style="width: 100%">
                                    <tr>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblSite" runat="server" CssClass="textbold"></asp:Label>
                                        </td>
                                        <td style="width: 5px">-</td>
                                        <td style="width: 65%">
                                            <asp:Label ID="lblSiteVal" runat="server" CssClass="textbold dyn-fore-color"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td style="width: 1%" valign="middle">
                                <img alt="" src="../images/crfsplitbar.png" />
                            </td>
                            <td style="width: 16%" nowrap="nowrap">
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblStatus" runat="server" CssClass="textbold"></asp:Label>
                                        </td>
                                        <td style="width: 15px">-
                                        </td>
                                        <td style="width: 67%">
                                            <asp:Label ID="lblStatusVal" runat="server" CssClass="textbold   dyn-fore-color"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td style="width: 1%" valign="middle">
                                <img alt="" src="../images/crfsplitbar.png" />
                            </td>
                            <td style="width: 16%" nowrap="nowrap">
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblInitials" runat="server" CssClass="textbold"></asp:Label>
                                        </td>
                                        <td style="width: 15px">-
                                        </td>
                                        <td style="width: 67%">
                                            <asp:Label ID="lblInitialsVal" runat="server" CssClass="textbold   dyn-fore-color"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <asp:Panel runat="server" ID="pnlVisitDate">
                                <td style="width: 1%" valign="middle">
                                    <img alt="" src="../images/crfsplitbar.png" />
                                </td>
                                <td style="width: 22%" nowrap="nowrap">
                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td style="width: 28%">
                                                <asp:Label ID="lblVisitDate" runat="server" CssClass="textbold"></asp:Label>
                                            </td>
                                            <td style="width: 5px">&nbsp; - &nbsp;
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtVisitDate" runat="server" onfocus="blur()" SkinID="CrfTextBoxSmall"></asp:TextBox>
                                            </td>
                                            <td style="width: 15%" align="center">
                                                <img src="../images/cal.png" style="width: 16px; height: 16px" align="absmiddle"
                                                    onmouseover="fnInitCalendar(this, '<%=txtVisitDate.ClientID%>', 'instance=single,close=true', '5')" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </asp:Panel>
                            <td style="width: 1%" valign="middle">
                                <img alt="" src="../images/crfsplitbar.png" />
                            </td>
                            <td style="width: 28%" nowrap="nowrap">
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 100%" align="left" valign="middle">
                                            <asp:Label ID="lblVisitName" runat="server" CssClass="textbold"></asp:Label>
                                            <asp:Label ID="lblArrow" runat="server" SkinID="TextBold" CssClass=" dyn-fore-color">>></asp:Label>
                                            <asp:Label ID="lblSectionLabel1" runat="server" CssClass="textbold   dyn-fore-color"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td valign="top" style="height: 28px;">
                <table border="0" style="width: 100%" cellpadding="0" cellspacing="0" class="dyn-color">
                    <tr style="height: 38px;">
                        <td style="width: 70%;" valign="middle" nowarp>
                            <table cellspacing="1" cellpadding="0" style="width: 100%;" border="0">
                                <tr>
                                    <td style="width: 1%"></td>
                                    <td>
                                        <asp:Button ID="cmdSave" runat="server" OnClick="cmdSave_Click"
                                            Visible="False" SkinID="CRFButtonStyle" />
                                        <asp:Button ID="cmdSubmit" runat="server"
                                            OnClick="cmdSubmit_Click" Visible="False" SkinID="CRFButtonStyle" />
                                        <asp:Button ID="cmdSign" runat="server" Visible="False"
                                            SkinID="CRFButtonStyle" />
                                        <asp:Button ID="cmdMonitor" runat="server" Visible="False"
                                            SkinID="CRFButtonStyle" />
                                        <asp:Button ID="cmdChangeData" runat="server" OnClick="cmdChangeData_Click"
                                            Visible="False" SkinID="CRFButtonStyle" />
                                        <asp:Button ID="cmdDelete" runat="server" Visible="False"
                                            SkinID="CRFButtonStyle" />
                                        <asp:Button ID="cmdPrint" runat="server" Visible="False"
                                            SkinID="CRFButtonStyle" />
                                        <asp:Button ID="cmdEditHeader" runat="server" Visible="False"
                                            SkinID="CRFButtonStyle" />
                                        <asp:Button ID="cmdQueries" runat="server" Visible="False"
                                            OnClick="cmdQueries_Click" SkinID="CRFButtonStyle" />
                                        <asp:Button ID="cmdSpecificPrint" runat="server" Visible="False"
                                            SkinID="CRFButtonStyle" />
                                        <asp:Button ID="cmdRevoke" runat="server" Visible="False"
                                            SkinID="CRFButtonStyle" OnClick="cmdRevoke_Click" />
                                        <asp:Button ID="cmdDrugAllocate" runat="server" Visible="False" SkinID="CRFButtonStyle" />                                      
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td style="width: 30%" align="right">
                            <table cellpadding="2" cellspacing="0" width="100%" border="0">
                                <tr>
                                    <td align="right" style="width: 30%">&nbsp;</td>
                                    <td align="left" style="width: 20%">&nbsp;</td>
                                    <td align="left" style="width: 10%">&nbsp;</td>
                                    <td style="width: 40%" align="right">
                                        <asp:ImageButton ID="imbNotes" runat="server" Visible="false" Style="height: 16px" />
                                        <asp:ImageButton ID="imbAttachments" runat="server" Visible="false" />
                                        <asp:ImageButton ID="imbFreeze" runat="server" Visible="false" />
                                        <asp:ImageButton ID="imbLock" runat="server" Visible="false" />
                                        <asp:ImageButton ID="imbAuditTrail" runat="server" Visible="false" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="height: 3px"></td>
        </tr>
        <tr>
            <td style="height: 30px;" align="left">
                <table border="0" width="100%" cellpadding="0" cellspacing="0" class="dashboard_content">
                    <tr>
                        <td align="left" class="crfbox_header">
                            <asp:Label ID="lblSectionLabel" runat="server" SkinID="DashboardText"></asp:Label>
                            &#160;&#160;<asp:Label ID="lblMessage" runat="server" SkinID="DashboardText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" colspan="2">
                            <div id="divSRE" runat="server" onclick="checkMREdisp();">
                                <table border="0" width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td>
                                            <asp:Xml ID="xmlSRECRF" runat="server"></asp:Xml>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 20px"></td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:Panel ID="pnlMRESRE" runat="server" Visible="false">
                                <table border="0" width="100%" cellpadding="2" cellspacing="0">
                                    <tr>
                                        <td>
                                            <table border="0" width="30%" cellpadding="2" cellspacing="0">
                                                <tr>
                                                    <td style="width: 5%">
                                                        <asp:Button ID="cmdAddRowSR" runat="server" SkinID="CRFButtonStyle" />
                                                    </td>
                                                    <td style="width: 5%">
                                                        <asp:Button ID="cmdTableView" runat="server" OnClick="cmdTableView_Click" SkinID="CRFButtonStyle" />
                                                    </td>
                                                    <td style="width: 90%">
                                                        <asp:Button ID="cmdResetSR" runat="server" SkinID="CRFButtonStyle" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table border="0" width="100%" cellpadding="2" cellspacing="0">
                                                <tr>
                                                    <td>
                                                        <div>
                                                            <asp:Xml ID="xmlMRESRECRF" runat="server"></asp:Xml>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>

                    <tr>
                        <td valign="top">
                            <asp:Panel ID="pnlMRE" runat="server" Visible="false">
                                <table border="0" width="100%" cellpadding="2" cellspacing="0" id="tblMREAction">
                                    <tr>
                                        <td>
                                            <table border="0" width="97%" cellpadding="2" cellspacing="0">
                                                <tr>
                                                    <td style="width: 60%" nowrap="nowrap">
                                                        <asp:Button ID="cmdAddRowMR" runat="server" OnClick="cmdAddRow_Click" SkinID="CRFButtonStyle" />
                                                        <asp:Button ID="cmdSREView" runat="server" SkinID="CRFButtonStyle" />
                                                        <asp:Button ID="cmdDeleteRow" runat="server" OnClick="cmdDeleteRow_Click" SkinID="CRFButtonStyle" />
                                                        <asp:Button ID="cmdSearchMR" runat="server" OnClick="cmdSearchMR_Click" SkinID="CRFButtonStyle" />
                                                        <asp:Button ID="cmdResetMR" runat="server" OnClick="cmdResetMR_Click" SkinID="CRFButtonStyle"
                                                            Visible="False" />
                                                        <asp:Button ID="cmdShowAll" runat="server" SkinID="CRFButtonStyle"
                                                            Visible="False" OnClientClick="return ShowAllCols()" />
                                                        <asp:Button ID="cmdSavePref" runat="server" SkinID="CRFButtonStyle"
                                                            Visible="False" OnClick="cmdSavePref_Click" />
                                                    </td>
                                                    <td style="width: 40%" class="RightTableHeaderTop" align="right">
                                                        <asp:Panel ID="pnlPaging" runat="server" Visible="false">
                                                            <table>
                                                                <tr>
                                                                    <td style="width: 25%;">
                                                                         <%if (cmdDeleteRow.Visible == true)
                                                                          {%>
                                                                              <asp:HyperLink ID="lnkDeletedRows" runat="server" style="color:#4A9BD6;"></asp:HyperLink>
                                                                          <%} %>
                                                                    </td>
                                                                    <td>
                                                                        <asp:Label ID="lblPages" Width="180px" runat="server" nowrap="nowrap" SkinID="HeaderText"></asp:Label></td>
                                                                    <td>
                                                                        <asp:Label ID="lblPagesVal" runat="server" nowrap="nowrap" SkinID="HeaderText"></asp:Label></td>
                                                                    <td>
                                                                        <ctlpaging:custompaging id="ctlCustomPaging" runat="server"></ctlpaging:custompaging>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                    </td>

                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table border="0" width="100%" cellpadding="2" cellspacing="0">
                                                <tr>
                                                    <td>
                                                        <div class="mroverflowdiv" style="width: 1100px; height: 450px">
                                                            <asp:Xml ID="xmlMRECRF" runat="server"></asp:Xml>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr style="height: 20px">
                        <td>
                            <asp:Panel ID="pnlAggFormula" runat="server" Visible="False">
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Panel ID="pnlSign" runat="server" Visible="false">
                                <table cellpadding="4" cellspacing="0" style="width: 100%" class="dashboard_content" border="0">
                                    <tr valign="middle">
                                        <td colspan="3" align="left" class="tbl_header">
                                            <asp:Label ID="lblEsigHeader" runat="server" SkinID="FieldBoldText"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr class="crfbgcolor">
                                        <td colspan="3" align="left">
                                            <asp:Label ID="lblEsigText" runat="server" SkinID="FieldBoldText"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 10px;">
                                        <td colspan="3" align="left"></td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="width: 15%">
                                            <asp:Label ID="lblSignedBy" runat="server" CssClass="textbold dyn-fore-color"></asp:Label>
                                        </td>
                                        <td align="left" style="width: 5%">:
                                        </td>
                                        <td align="left" style="width: 80%">
                                            <asp:Label ID="lblSignedByVal" runat="server" SkinID="FieldBoldText"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 10px;">
                                        <td colspan="3" align="left"></td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="width: 15%">
                                            <asp:Label ID="lblSignedTimeStamp" runat="server" CssClass="textbold dyn-fore-color"></asp:Label>
                                        </td>
                                        <td align="left" style="width: 5%">:
                                        </td>
                                        <td align="left" style="width: 80%">
                                            <asp:Label ID="lblSignedTimeStampVal" runat="server" SkinID="FieldBoldText"></asp:Label>
                                        </td>

                                    </tr>

                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 30px" colspan="3"></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <input type="hidden" id="hdnFieldInfo" name="hdnFieldInfo" />
    <input type="hidden" id="hdnFieldValues" name="hdnFieldValues" />
    <input type="hidden" id="hdnExitChk" name="hdnExitChk" value="0" />
    <input type="hidden" id="hdnSubmitSection" name="hdnSubmitSection" value="0" />
    <input type="hidden" id="hdnMRRowCount" name="hdnMRRowCount" />
    <input type="hidden" id="hdnChangeDataFlag" name="hdnChangeDataFlag" value="<%=Convert.ToString(ViewState["ChangeDataFlag"])%>" />
    <input type="hidden" id="hdnChangeDataReason" name="hdnChangeDataReason" />
    <input type="hidden" id="hdnPropertyPage" name="hdnPropertyPage" />
    <input type="hidden" id="hdnHeaderSubmiFlag" name="hdnHeaderSubmiFlag" />
    <input type="hidden" id="hdnDelFlag" name="hdnDelFlag" />
    <input type="hidden" id="hdnDelReason" name="hdnDelReason" />
    <input type="hidden" id="hdnRowsToDelete" name="hdnRowsToDelete" />
    <input type="hidden" id="hdnCRFObjectID" name="hdnCRFObjectID" runat="server" />
    <input type="hidden" id="hinhHeaderSubmitStatus" name="hinhHeaderSubmitStatus" value="<%=Convert.ToString(ViewState["HeaderSubmitStatus"])%>" />
    <input type="hidden" id="hinhSiteType" name="hinhSiteType" value="<%=ViewState["SITETYPE"].ToString()%>" />
    <input type="hidden" id="hinhSiteStatus" name="hinhSiteStatus" value="<%=ViewState["SITESTATUS"].ToString()%>" />
    <input type="hidden" id="hinhSiteClosedMsg" name="hinhSiteClosedMsg" value="<%=Convert.ToString(ViewState["SITECLOSEDMSG"])%>" />
    <input type="hidden" id="VisitID" name="VisitID" value="<%=Convert.ToString(ViewState["VISITID"])%>" />
    <%if (ViewState["DELETEDVIEW"].ToString() == "N")
      {%>
    <input type="hidden" id="hinhMREasSRE" name="hinhMREasSRE" value="<%=intMREasSRE%>" />
    <input type="hidden" id="hinhCurrentPage" name="hinhCurrentPage" value="<%=intCurrentPage%>" />
    <input type="hidden" id="hinhmrsrtablename" name="hinhmrsrtablename" value="<%=strHTMLMRSRTableName%>" />
    <input type="hidden" id="hinhmrtype" name="hinhmrsrtablename" value="<%=ViewState["MRFixed"].ToString()%>" />
    <input type="hidden" id="hinhmrtablename" name="hinhmrtablename" value="<%=strHTMLMRTableName%>" />
    <input type="hidden" id="hinhsrtype" name="hinhsrtype" value="<%=Convert.ToString(ViewState["SRFixed"])%>" />
    <input type="hidden" id="hinhsrtablename" name="hinhsrtablename" value="<%=strHTMLSRTableName%>" />
    <input type="hidden" id="hinhsaveflag" name="hinhsaveflag" />
    <input type="hidden" id="hinhHideCols" name="hinhHideCols" />
    <input type="hidden" id="hinhTableview" name="hinhTableview" value="0" runat="server" />
    <input type="hidden" id="hinhGlobalUpdateMessage" name="hinhGlobalUpdateMessage" value="<%=strGlobalUpdateMessage%>" />
    <input type="hidden" id="hinDateVisit" name="hinDateVisit" value="<%=strDateVisit%>" />
    <input type="hidden" id="hinTrialName" name="hinTrialName" value="<%=strTrialName%>" />
    <input type="hidden" id="hinSectionID" name="hinSectionID" value="<%=strSectionID%>" />
    <input type="hidden" id="hinRNDMNUM" runat="server" value="" />
    <script language="javascript" type="text/javascript">
        if("<%=strDateVisit.ToString()%>" != "")
            UIRuleFunctions(<%=ViewState["VISITID"].ToString()%>,"<%=strDateVisit.ToString()%>");
        else
            UIRuleFunctions(<%=ViewState["VISITID"].ToString()%>);
        ResetTabIndex(2); 
    </script>
    <%} %>
    <input type="hidden" id="hinDrugAllocateDetails" runat="server" value="" /> 
    <input type="hidden" id="hinMREDis" name="hinMREDis" runat="server" value="" /> 
    <input type="hidden" id="hinMREDisID" name="hinMREDisID" value="<%=strhinMREID%>"/>  

    
   <script>
       function DisableButton() {
           document.getElementById("<%=cmdSubmit.ClientID %>").disabled = true;
       }
       window.onbeforeunload = DisableButton; 

       var MrTable="";      
       if("<%=strHTMLMRTableName.ToString()%>" !="")
           MrTable="<%=strHTMLMRTableName.ToString()%>";         
       window.onload=function(){   
           if(MrTable!="")
           {
               if(document.getElementById(MrTable).style.display == 'none')          
                   document.getElementById("tblMREAction").style.display="none";  
           }
           $(window).scrollTop(0);
        }         
       function checkMREdisp()
       {  
           if(MrTable!="")
           {
               if(document.getElementById(MrTable).style.display == "")          
                   document.getElementById("tblMREAction").style.display=""; 
               else  if(document.getElementById(MrTable).style.display == 'none')          
                   document.getElementById("tblMREAction").style.display="none";
           }
       }
    </script>
</asp:Content>

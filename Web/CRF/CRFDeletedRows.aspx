<%@ Page Language="C#" MasterPageFile="CRF.Master" AutoEventWireup="true" CodeBehind="CRFDeletedRows.aspx.cs" Inherits="Acceliant.CRF.CRFDeletedRows" %>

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
                                        <asp:Button ID="cmdBack" runat="server" OnClick="cmdBack_Click"
                                            SkinID="CRFButtonStyle" />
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
                        <td style="height: 20px"></td>

                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblNoRecords" Width="180px" runat="server" nowrap="nowrap" Style="padding-left: 10px;" SkinID="HeaderText"></asp:Label>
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
                                                        <asp:Label ID="lblDeletedRows" runat="server" nowrap="nowrap" SkinID="HeaderText"></asp:Label>
                                                    </td>
                                                    <td style="width: 40%" class="RightTableHeaderTop" align="right">
                                                        <asp:Panel ID="pnlPaging" runat="server">
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblPages" Width="180px" runat="server" nowrap="nowrap" SkinID="HeaderText"></asp:Label></td>
                                                                    <td>
                                                                        <asp:Label ID="lblPagesVal" runat="server" nowrap="nowrap" SkinID="HeaderText"></asp:Label></td>
                                                                    <td>
                                                                        <ctlPaging:custompaging id="ctlCustomPaging" runat="server"></ctlPaging:custompaging>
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
                    <tr>
                        <td style="height: 30px" colspan="3"></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <input type="hidden" id="hdnCRFObjectID" name="hdnCRFObjectID" runat="server" />
    <input type="hidden" id="VisitID" name="VisitID" value="<%=Convert.ToString(ViewState["VISITID"])%>" />
    <%if (ViewState["DELETEDVIEW"].ToString() == "N")
      {%>
    <input type="hidden" id="hinhCurrentPage" name="hinhCurrentPage" value="<%=intCurrentPage%>" />
    <input type="hidden" id="hinhmrtablename" name="hinhmrtablename" value="<%=strHTMLMRTableName%>" />
    <input type="hidden" id="hinhHideCols" name="hinhHideCols" />
    <input type="hidden" id="hinhTableview" name="hinhTableview" value="0" runat="server" />
    <input type="hidden" id="hinDateVisit" name="hinDateVisit" value="<%=strDateVisit%>" />
    <input type="hidden" id="hinTrialName" name="hinTrialName" value="<%=strTrialName%>" />
    <input type="hidden" id="hinSectionID" name="hinSectionID" value="<%=strSectionID%>" />
    <script language="javascript" type="text/javascript">
        if("<%=strDateVisit.ToString()%>" != "")
            UIRuleFunctions(<%=ViewState["VISITID"].ToString()%>,"<%=strDateVisit.ToString()%>");
        else
            UIRuleFunctions(<%=ViewState["VISITID"].ToString()%>);
        ResetTabIndex(2); 
    </script>
    <%} %>
    <input type="hidden" id="hinMREDis" name="hinMREDis" runat="server" value="" />

    <script>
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

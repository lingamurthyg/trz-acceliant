<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ResolveAdjudication.aspx.cs" Inherits="Acceliant.CRF.ResolveAdjudication" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title runat="server" id="pageTitle"></title>
    <script language="javascript" src="..\scripts\calendar.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\partialdatecalendar.js" type="text/javascript"></script>
    <script language="javascript" src="scripts\CRF.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\Common.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script language="javascript" src="../Scripts/ImageMapping.js" type="text/javascript"> </script>
    <script language="javascript" src="../Scripts/Smileys.js" type="text/javascript"> </script>
    <script language="javascript" type="text/javascript">
        function ClosePage(crfid, visitid, secid,mode) {
            parent.document.location.href = "SectionCRF.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + secid;
            ClosePopup();
        }
    
        function ResetThirdOption(ctrlid) {
            if (document.getElementById(ctrlid) != null)
                ResetCtrl(document.getElementById(ctrlid));
        }
        function ResolveData(radFinal, txtid, ctrlid, message1,message2) 
        {
            if (document.getElementById(ctrlid) != null) {
                if (CheckCtrlValue(document.getElementById(ctrlid)) && document.getElementById(radFinal).checked == false) 
                {
                    ShowAlert(message1);
                    return false;
                }
            }

            if (document.getElementById(txtid).value == "") {
                ShowAlert(message2);
                return false;
            }
        }

    </script>
</head>
<script type="text/javascript">
    $(document).ready(function () {
        /*dialogue box center align code*/
        jQuery.fn.center = function () {

            this.css("position", "absolute");
            this.css("top", Math.max(0, (($(window).height() - $(this).outerHeight()) / 2) + $(window).scrollTop()) + "px");
            this.css("left", Math.max(0, (($(window).width() - $(this).outerWidth()) / 2) + $(window).scrollLeft()) + "px");
            return this;
        }
        $(".dyn-color").css("background-color", "<%=strColor%>");
        $(".dyn-fore-color").css("color", "<%=strColor%>");
    });
    </script>
<body style="margin:0">
    <form id="frmChangeData" runat="server">
    <table id="changedatatable" cellpadding="3" cellspacing="0" width="100%" style="height:150px" class="crfTreeBackGroundColor">
        <tr valign="middle">
            <td>
                <asp:Label ID="lblHeader" runat="server" CssClass="textbold dyn-fore-color"></asp:Label>
            </td>
        </tr>
           <tr>
            <td style="height:20px">
               <table cellpadding="0" cellspacing="3"><tr><td>
                <asp:Button ID="cmdResolve" runat="server" onclick="cmdResolve_Click"  SkinID="CRFButtonStyle"
                       Visible="False" />
               </td>
               <td><asp:Button ID="cmdPrint" runat="server" OnClientClick="window.print()"  SkinID="CRFButtonStyle"/></td>
               <td><asp:Button ID="cmdClose" runat="server" onclick="cmdClose_Click"   SkinID="CRFButtonStyle"
                       Visible="False" /></td>
               </tr></table>
            </td>
        </tr>
        <tr>
        <td nowrap="nowrap">
            <table style="width:60%" cellpadding="2" cellspacing="2"><tr>
            <td style="width:30%">
                <asp:Label ID="lblSubjectText" runat="server" SkinID="FieldBoldText"></asp:Label></td>
            <td>:</td>
            <td><asp:Label ID="lblSubjectVal" runat="server" CssClass="textbold dyn-fore-color"></asp:Label></td>

              <td style="width:30%" align="right">
                <asp:Label ID="lblVisitText" runat="server" SkinID="FieldBoldText"></asp:Label></td>
            <td>:</td>
            <td><asp:Label ID="lblVisitVal" runat="server"  CssClass="textbold dyn-fore-color"></asp:Label></td>

              <td style="width:40%" align="right">
                <asp:Label ID="lblSectionText" runat="server" SkinID="FieldBoldText"></asp:Label></td>
            <td>:</td>
            <td><asp:Label ID="lblSectionVal" runat="server"  CssClass="textbold dyn-fore-color"></asp:Label></td>
            </tr></table>
        </td>
        </tr>
           <tr>
          <td>
            <asp:Panel ID="pnlSRE" runat="server" Visible="False" Width="100%">
                <asp:GridView ID="dbgADJSREList" SkinID="RegularGridView" runat="server"  
                    Width="100%" AutoGenerateColumns="False" 
                    onrowdatabound="dbgADJSREList_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="FIELDLABEL" >
                        <ItemStyle Width="20%" />
                        </asp:BoundField>
                        <asp:BoundField DataField="FIRSTENTRY" />
                        <asp:BoundField DataField="SECONDENTRY" />
                        <asp:BoundField DataField="FINAL" />
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblFieldID" runat="server" Text='<%#DataBinder.Eval (Container.DataItem, "FIELDID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                </asp:Panel>
            </td>
        </tr>
        <tr><td style="height:20px">
        </td></tr>
          <tr>
          <td>
            <asp:Panel ID="pnlMRE" runat="server" Visible="false">
                <asp:GridView ID="dbgADJMREList" runat="server" SkinID="RegularGridView" 
                    AutoGenerateColumns="False" Width="100%" 
                    onrowdatabound="dbgADJMREList_RowDataBound">
                  <Columns>
                        <asp:BoundField DataField="ROW_ID" />
                        <asp:BoundField DataField="FIELDLABEL" />
                        <asp:BoundField DataField="FIRSTENTRY" />
                        <asp:BoundField DataField="SECONDENTRY" />
                          <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblFieldID" runat="server" Text='<%#DataBinder.Eval (Container.DataItem, "FIELDID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="FINAL" />
                    </Columns>
                </asp:GridView>
                </asp:Panel>
            </td>
        </tr>
        <tr>
          <td>
          <asp:Panel ID="pnlResolve" runat="server" Visible="false">
            <table cellpadding="4" cellspacing="0" border="0" width="100%" class="crfTreeBackGroundColor">
                <tr class="crftreetopbg"  style="height:15px">
                    <td>
                        <asp:Label ID="lblResolve" runat="server" SkinID="FieldBoldText"></asp:Label>        
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="cmdNext1" runat="server" onclick="cmdNext_Click"  SkinID="CRFButtonStyle"></asp:Button>        
                    </td>
                </tr>
                <tr class="trHeaderLight"  style="height:15px">
                    <td>
                        <asp:Label ID="lblValues" runat="server" SkinID="FieldBoldText"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblFirst" runat="server" SkinID="FieldText"></asp:Label>
&nbsp;:&nbsp;
                        <asp:Label ID="lblFirstField" runat="server"></asp:Label>
&nbsp;:&nbsp;
                        <asp:Label ID="lblFirstVal" runat="server"  CssClass="textbold dyn-fore-color"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblSecond" runat="server" SkinID="FieldText"></asp:Label>
&nbsp;:&nbsp;
                        <asp:Label ID="lblSecondField" runat="server"></asp:Label>
&nbsp;:&nbsp;
                        <asp:Label ID="lblSecondVal" runat="server" CssClass="textbold dyn-fore-color"></asp:Label>
                    </td>
                </tr>
                <tr class="trHeaderLight"  style="height:15px">
                    <td>
                        <asp:Label ID="lblSelect" runat="server"  SkinID="FieldText"></asp:Label>
                    </td>
                </tr>
                       <tr  style="height:15px">
                           <td>
                               <asp:RadioButton ID="radFirst" Checked="true"  GroupName="radSelect" runat="server" />
                           </td>
                </tr>
                       <tr  style="height:15px">
                    <td>
                       <asp:RadioButton ID="radSecond"   GroupName="radSelect" runat="server" />
                    </td>
                </tr>
                       <tr   style="height:15px">
                    <td>
					    <table cellpadding="0" cellspacing="0" border="0">
						<tr>
						<td>
							<asp:RadioButton ID="radFinal"   GroupName="radSelect" runat="server" />
						</td>
						<td>
						<div id="divThirdField" runat="server"></div>
						</td>
						</tr>
						</table>
                        
                        
                    </td>
                </tr>
                       <tr   style="height:15px">
                    <td>
                        
                    </td>
                </tr>
        <tr>
          <td>
            
                    <asp:Label ID="lblReason" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
              <td>
                  <asp:DropDownList ID="cboReason" runat="server">
                  </asp:DropDownList>
                </td>
            </tr>
            <tr>
              <td>
                    <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Height="109px" 
                        width="38%"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td align="left">
                    <asp:Button ID="cmdNext2" runat="server" onclick="cmdNext_Click"  SkinID="CRFButtonStyle"/></td>
            </tr>
     
     </table>
        </asp:Panel>
     </td>
     </tr>
	 <tr style="height:40px">
	 <td>
     </td>
     </tr>
     </table>
     <input type="hidden" id="VisitID" name="VisitID" value="<%=ViewState["VISITID"].ToString()%>"/>
     <div id="overlay" class="overlay"></div> 
    <div id="popup" class="popup"> 
        <table cellpadding="0" cellspacing="0" class="popuptable">
            <tr>
                <td style="height:25px" align="right"><a href="#"><img src="../images/close.png" border="0" onclick="ClosePopup()"/></a>&nbsp;</td>
            </tr>
            <tr>
                <td><iframe id="ifrmPopup" frameborder="0" scrolling="auto"></iframe></td>
            </tr>
        </table>
    </div>
    <div id="tooltipper" style="display:none" class="tooltip"></div>
    </form>
</body>
    <script type="text/javascript">
        if (document.getElementById("radSecond") != null)            
            document.getElementById("radSecond").checked = false;

        if (document.getElementById("radFinal") != null)
            document.getElementById("radFinal").checked = false;

        if (document.getElementById("radFirst") != null)
        document.getElementById("radFirst").checked = true;
    </script>
</html>

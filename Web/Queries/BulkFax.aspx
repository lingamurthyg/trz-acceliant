<%@ Page Title="" Language="C#" MasterPageFile="Queries.master" AutoEventWireup="true" CodeBehind="BulkFax.aspx.cs" Inherits="Acceliant.Queries.BulkFax" %>
<asp:Content ID="QueriesListContent" ContentPlaceHolderID="cphPageContent" runat="server">
    <script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
<script language="javascript" type="text/javascript">
    function fnClose() {
        ClosePopup();
        return false;
    }
    function CheckCloseStatus() {
        var CloseStatus = document.getElementById('hinhCloseWindow').value;
        if (CloseStatus == "1") {
            fnClose();
        }
    }
    function openSiteWindow(txtClientId, valClientId) {
        var SiteIds;
        var SiteIdentifier;
        var fieldtest;
        SiteIds = document.getElementById(valClientId).value;
        SiteIdentifier = document.getElementById(txtClientId).value;
        fieldtest = '../Sites/SitesPopup.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&SiteIDs=' + SiteIds + '&SiteIdentifiers=' + SiteIdentifier + '&SelectionMode=M';
        ShowPopup(720, 400, fieldtest);
        return false;
    }

    function TextEnable() {
        radFaxAll = eval(document.getElementById("<%=radFaxAll.ClientID%>"));
        radFaxOneSubject = eval(document.getElementById("<%=radFaxOneSubject.ClientID%>"));
        radFaxSites = eval(document.getElementById("<%=radFaxSites.ClientID%>"));
        txtSiteID = eval(document.getElementById("<%=txtSiteID.ClientID%>"));
        txtSubjectID = eval(document.getElementById("<%=txtSubjectID.ClientID%>"));
        hinhSiteIDs = eval(document.getElementById("<%=hinhSiteIDs.ClientID%>"));

        txtSiteID.value = "";
        hinhSiteIDs.value = '';
        txtSubjectID.value = "";
        if (radFaxOneSubject.checked == true) {
            txtSubjectID.readOnly = false;
            txtSiteID.readOnly = true;
        }
        else if (radFaxSites.checked == true) {
            txtSiteID.readOnly = true;
            txtSubjectID.readOnly = true;
        }
        else {
            txtSiteID.readOnly = true;
            txtSubjectID.readOnly = true;
        }
    }

    function ClearSite(strMsgNoSiteClear, strIntClrAllSites) {
        radFaxSites = eval(document.getElementById("<%=radFaxSites.ClientID%>"));
        txtSiteID = eval(document.getElementById("<%=txtSiteID.ClientID%>"));
        var objlblMessage = document.getElementById('<%=lblMessage.ClientID%>');
        objlblMessage.innerHTML = '';
        if (radFaxSites.checked == true) {
            if (txtSiteID.value == "") {
                objlblMessage.innerHTML = strMsgNoSiteClear;
                return false;
            }
            if (confirm(strIntClrAllSites)) {
                objlblMessage.innerHTML = '';
                txtSiteID.value = "";
            }
        }
    }

    function Validate(strMsgEnterSubjectID, strMsgSpecialCharacterInSubjectID, strMsgSelSite, strMsgFaxQri) {
        radFaxAll = eval(document.getElementById("<%=radFaxAll.ClientID%>"));
        radFaxOneSubject = eval(document.getElementById("<%=radFaxOneSubject.ClientID%>"));
        radFaxSites = eval(document.getElementById("<%=radFaxSites.ClientID%>"));
        txtSiteID = eval(document.getElementById("<%=txtSiteID.ClientID%>"));
        txtSubjectID = eval(document.getElementById("<%=txtSubjectID.ClientID%>"));
        hinhSiteIDs = eval(document.getElementById("<%=hinhSiteIDs.ClientID%>"));
        var objlblMessage = document.getElementById('<%=lblMessage.ClientID%>');
        objlblMessage.innerHTML = '';

        if(radFaxOneSubject.checked==true)
		{
			if(txtSubjectID.value=="")
			{
				objlblMessage.innerHTML = strMsgEnterSubjectID;
				txtSubjectID.focus();
				return false;
			}
			if(IsAlphaNumeric(txtSubjectID.value) == false)
			{
				objlblMessage.innerHTML = strMsgSpecialCharacterInSubjectID;
				txtSubjectID.focus();                    				
				return false;								
			}
		}
		else if(document.bulkfax.faxqueries[2].checked==true)
		{
		    if (txtSiteID.value == "")
			{
			    objlblMessage.innerHTML = strMsgSelSite;
			    txtSiteID.focus();                    				
			  return false;
			}
		}
	    //alert("Queries will be faxed on the site id(s)/Subject id(s) that you have specified")
	    objlblMessage.innerHTML = strMsgFaxQri;
        return true;
    }

    function AllowOnlyArrowKey() {
        if (window.event.keyCode == "37" || window.event.keyCode == "39")
            return true;
        else
            return false;
    }
</script>
    <table width="100%" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td valign="top">
                <table align="center" width="97%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap="nowrap">
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td style="width: 80%" valign="bottom">
                                        &#160;&#160;<asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height:10px;">
                    <td>
                    </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                        <table style="width: 100%;" cellpadding="1" cellspacing="0" border="0">
                        <tr>
                        <td align="left">
                            <span>
                                <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                            </span>
                        </td>
                        </tr>
                        </table>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td colspan="3" height="180px" valign="top">
                                        <table style="width: 60%" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 98%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblTableHeading" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;">
                                                                                    </td>
                                                                                </tr>
                                                                                
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblChoose" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:RadioButton ID="radFaxAll" runat="server" GroupName="FaxQuery" 
                                                                                            Checked="True" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <table style="width: 60%;" cellpadding="0" cellspacing="0" border="0">
                                                                                        <tr>
                                                                                        <td>
                                                                                            <asp:RadioButton ID="radFaxOneSubject" runat="server" GroupName="FaxQuery" />
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtSubjectID" runat="server"></asp:TextBox>
                                                                                        </td>
                                                                                        </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:RadioButton ID="radFaxSites" runat="server" GroupName="FaxQuery" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td>
                                                                                <table style="width: 60%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                <td>
                                                                                    <asp:Label ID="lblSite" runat="server" SkinID="FieldText"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtSiteID" runat="server" Width="200px"></asp:TextBox>
                                                                                    <asp:HiddenField ID="hinhSiteIDs" runat="server" />
                                                                                </td>
                                                                                <td>
                                                                                    <asp:Button ID="cmdSelectSite" runat="server" />
                                                                                </td>
                                                                                <td>
                                                                                    <asp:Button ID="cmdClear" runat="server" />
                                                                                </td>
                                                                                </tr>
                                                                                </table>
                                                                                </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="left">
                                                                                        <table style="width: 40%;" cellpadding="0" cellspacing="0" border="0">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblSelectReportTemplate" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblTemplateColon" runat="server" Text=":" SkinID="FieldBoldText"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="cboReportTemplate" runat="server">
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="height: 5px;">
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
                                <tr style="height: 10px;" valign="top">
                                    <td>
                                    </td>
                                </tr>
                                <tr style="height: 20px;" valign="top">
                                    <td valign="top" align="left">
                                        <table width="10%" cellpadding="2" cellspacing="0" border="0">
                                            <tr valign="top">
                                                <td valign="top">
                                                    <asp:Button ID="cmdSubmit" runat="server" onclick="cmdSubmit_Click" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="cmdCancel" runat="server" onclick="cmdCancel_Click" />
                                                    <asp:HiddenField ID="hinhCloseWindow" runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 10px;" valign="top">
                                    <td>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
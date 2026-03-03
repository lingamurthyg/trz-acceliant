<%@ Page Title="" Language="C#" MasterPageFile="Coding.Master" AutoEventWireup="true" CodeBehind="SearchDictionary.aspx.cs" Inherits="Acceliant.Coding.SearchDictionary" %>
<asp:Content ID="SearchContent" ContentPlaceHolderID="cphCoding" runat="server">
    <script type="text/javascript" language="javascript">
        function SearchDict(ErrorMsg,DictType) {
            var textandValue = "";
            var arrFieldNames = new Array();
            j = 0;
            arrFieldNames = document.getElementById('<%=hinhTextNames.ClientID%>').value.split(",");
            if (DictType == "Drug Name") {               
                for (i = 0; i < arrFieldNames.length - 3; i++) {
                    var obj = eval(document.getElementsByName(arrFieldNames[i]).item(0));
                    textandValue = textandValue + arrFieldNames[i] + ":" + obj.type + "~" + obj.value + "^";
                    var TextField = obj.value;
                    if (obj.type == "text") {
                        if (obj.value == "") {
                            j = i;
                        }
                        else {
                            break;
                        }
                    }
                }
                if (j == 5) {
                    alert(ErrorMsg)
                    return false;
                }
            }
            else {
                for (i = 0; i < arrFieldNames.length - 1 ; i++) {
                    var obj = eval(document.getElementsByName(arrFieldNames[i]).item(0));
                    textandValue = textandValue + arrFieldNames[i] + ":" + obj.type + "~" + obj.value + "^";
                    var TextField = obj.value;
                    if (obj.type == "text") {
                        if (obj.value == "") {
                            j = i;
                        }
                        else {
                            break;
                        }
                    }
                }
                if (j == 3) {
                    alert(ErrorMsg)
                    return false;
                }
            }

            textandValue = "";
            var arrFieldValues = new Array();
            j = 0;
            arrFieldValues = document.getElementById('<%=hinhTextNames.ClientID%>').value.split(",");
               for (i = 0; i < arrFieldNames.length; i++) {
                   var obj = eval(document.getElementsByName(arrFieldValues[i]).item(0));
                   textandValue = textandValue + arrFieldValues[i] + ":" + obj.type + "~" + obj.value + "^";
                   var TextField = obj.value;
                   if (obj.type == "type") {
                       if (obj.value != "") {
                           j = 1;
                       }
                   }
               }
               document.getElementById('<%=hinhFieldName.ClientID%>').value = textandValue; 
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
        <asp:Panel ID="pnlSearchDict" runat="server">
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
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width:45%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="tdnowrap" style="width: 25%" align="left">
                                        <table style="width:70%" align="left" cellpadding="0" cellspacing="0" border="0">                                            
											<tr><td style="height: 3px"></td></tr>  
											<tr>
                                                <td>
                                                    <table class="userdetails_content" style="width: 100%; height: 200px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td valign="top">
                                                                <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td height="3%">
                                                                        </td>
                                                                    </tr>
                                                                   <tr>
                                                                        <td style="width: 2%;">
                                                                        </td>                                                                        
                                                                        <td class="tdnowrap" style="width: 35%">
                                                                           <asp:Label ID="lblTerms" runat="server" SkinID="FieldText"></asp:Label>      
                                                                        </td>                                                                        
                                                                    </tr>                                                                 
                                                                    <tr>
                                                                        <td height="10px">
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
        <tr>
            <td>
                <table width="98%" cellpadding="3" cellspacing="2" border="0" align="center">
                    <tr>
						<td>
                            <asp:Button ID="cmdSearch" runat="server" OnClick="cmdSearch_Click" />
                            <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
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
    <asp:HiddenField ID="hinhFieldName" runat="server" />
    <asp:HiddenField ID="hinhTextNames" runat="server" />
    <asp:HiddenField ID="hinhDictCode" runat="server" />
    <asp:HiddenField ID="hinhName" runat="server" />
</asp:Content>

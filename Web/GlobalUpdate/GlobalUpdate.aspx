<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GlobalUpdate.aspx.cs" Inherits="Acceliant.GlobalUpdate.ProcessGlobalUpdate" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
    <link rel="stylesheet" type="text/css" href="../css/codebase/dhtmlxslider.css"/> 
    <link rel='stylesheet' href='../css/site.css' title='sitecss'/>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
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
<script language="javascript" src="../Scripts/Calendar.js" type="text/javascript"> </script>
<script language="javascript" src="../Scripts/PartialDatecalendar.js" type="text/javascript"> </script>
<script language="javascript" src="../CRF/Scripts/CRF.js" type="text/javascript"> </script>
<script language="javascript" src="../Scripts/Smileys.js" type="text/javascript"> </script>
<script language="javascript" src="../Scripts/ImageMapping.js" type="text/javascript"> </script>
<script language="javascript" type="text/javascript">
    //***** Function formating the Date for inputbox *****

    function fnSetDateFormat(oDateFormat) {
        oDateFormat['FullYear']; 	//Example = 2007
        oDateFormat['Year']; 		//Example = 07
        oDateFormat['FullMonthName']; //Example = January
        oDateFormat['MonthName']; 	//Example = Jan
        oDateFormat['Month']; 		//Example = 01
        oDateFormat['Date']; 		//Example = 01
        oDateFormat['FullDay']; 		//Example = Sunday
        oDateFormat['Day']; 			//Example = Sun
        oDateFormat['Hours']; 		//Example = 01
        oDateFormat['Minutes']; 		//Example = 01
        oDateFormat['Seconds']; 		//Example = 01
        //alert(oGlobalDateFormat);
        var sDateString;

        //Example = 01/01/00  dd/mm/yy
        if (oGlobalDateFormat == "1") {
            sDateString = oDateFormat['Date'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['Year'];
        }
        //Example = 01/01/0000  dd/mm/yyyy
        if (oGlobalDateFormat == "2") {
            sDateString = oDateFormat['Date'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['FullYear'];
        }
        //Example = 0000-01-01 yyyy/mm/dd
        if (oGlobalDateFormat == "3") {
            sDateString = oDateFormat['FullYear'] + "-" + oDateFormat['Month'] + "-" + oDateFormat['Date'];
        }
        //Example = Jan-01-0000 Mmm/dd/yyyy
        if (oGlobalDateFormat == "4") {
            sDateString = oDateFormat['MonthName'] + "-" + oDateFormat['Date'] + "-" + oDateFormat['FullYear'];
        }
        if (oGlobalDateFormat == "5") {
            sDateString = oDateFormat['Date'] + "-" + oDateFormat['MonthName'] + "-" + oDateFormat['FullYear'];
        }
        //Example = 01/01/0000  mm/dd/yyyy
        if (oGlobalDateFormat == "6") {
            sDateString = oDateFormat['Month'] + "/" + oDateFormat['Date'] + "/" + oDateFormat['FullYear'];
        }
        return sDateString;
    }
    function fnPrint() {
        window.print();
        return false;
    }
    function fnClose() {
        ClosePopup();
        return false;
    }
    function ClientValidationComments(val, args) {
        var strFieldValue = "";
        var blnmissing = "";
        var e = document.getElementById('<%=strChangeMissingFieldId%>');

        if (e.type.toUpperCase() == "RADIO") {
            var radios = document.getElementsByName('<%=strChangeMissingFieldId%>');
            for (var i = 0, length = radios.length; i < length; i++) {
                if (radios[i].checked) {
                    strFieldValue = "1";
                }
            }
        }
        else if (e.type.toUpperCase() == "TEXT") {
            strFieldValue = e.value;
        }
        else if (e.type.toUpperCase() == "CHECKBOX") {
            var chkBox = document.getElementById('<%=strChangeMissingFieldId%>');
            if (chkBox.checked) {
                strFieldValue = "1";
            }
        }
        else {
            strFieldValue = e.options[e.selectedIndex].value;
        }
                
        if ('<%=strISMRASSRE%>' == "1")
            blnmissing = document.getElementById("hdnblnMissing_" + '<%=strMRASSREFieldID%>').value;
        else
            blnmissing = document.getElementById("hdnblnMissing_" + '<%=strChangeMissingFieldId%>').value;

         var errorMessage = document.getElementById('hinhCommentsErrMsg').value;
         var objComments = document.getElementById('txtComments');
         if (args.Value.length == 0) {
             val.errormessage = errorMessage;
             objComments.className = 'ValidtionStyle';
             args.IsValid = false;
         }
         else if (blnmissing == "1" && strFieldValue != "") {
             alert("Both field value and missing data value can't be set");
             args.IsValid = false;
         }
         else {
             args.IsValid = true;
             objComments.className = 'textBox';
         }
         return;
     }

    function AssignSubjects(txtClientId, valClientId, siteId, SectionID, VisitID, strType, strAllClientID, strSelectedClientID) {
        var CrfObjectIds;
        var SubjectIDs;
        var fieldtest;
        var FrameName;
        var radAll;
        var radSelected;
        radAll = eval(document.getElementById(strAllClientID));
        radSelected = eval(document.getElementById(strSelectedClientID));
        if (strType == "A") {
            document.getElementById(valClientId).value = "";
            document.getElementById(txtClientId).value = "";
        }
        else {
            FrameName = "<%=strFrameName%>";
            CrfObjectIds = document.getElementById(valClientId).value;
            SubjectIDs = document.getElementById(txtClientId).value;
            fieldtest = '../Subjects/SubjectListPopUp.aspx?FromPage=GLOBAPUPDATE&ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&SITEID=' + siteId + '&CrfObjectIds=' + CrfObjectIds + '&SubjectIDs=' + SubjectIDs + '&SECTIONID=' + SectionID + '&VISITID=' + VisitID + '&FRAMENAME=' + FrameName;
            ShowPopupInParent(700, 400, fieldtest);
        }
        return false;
    }
    function CheckCloseStatus() {
        var CloseStatus = document.getElementById('hinhCloseWindow').value;
        var tempVisitID = document.getElementById('hinhVisitID').value;
        var tempSectionID = document.getElementById('hinhSectionID').value;
        var tempCrfObjectID = document.getElementById('hinhCrfObjectID').value;
        var tempVersionID = document.getElementById('hinhVersionID').value;
        var strSectionType = document.getElementById('hinhSectionType').value;
        if (CloseStatus == "1") {
            if(strSectionType=="HEADER")
            {
                parent.location.href = "../CRF/CRFHeader.aspx?CRFOBJECTID="+tempCrfObjectID+"&VISITID=" + tempVisitID + "&SECTIONID=" + tempSectionID+ "&VERSIONID=" + tempVersionID;
            }
            else
            {
                parent.location.href = "../CRF/SectionCRF.aspx?VISITID=" + tempVisitID + "&SECTIONID=" + tempSectionID;
            }
            fnClose();
        }
    }
    function ClosePopup() {
        if (document.getElementById('hinhRefreshWindow') != null) {
            if (document.getElementById('hinhRefreshWindow').value == "1")
                parent.document.location.href = document.getElementById('hinhRefreshURL').value;
        }
        parent.document.documentElement.style.overflow = "auto";
        parent.document.getElementById("ifrmPopup").src = "";
        parent.document.getElementById("overlay").style.display = "none";
        parent.document.getElementById("popup").style.display = "none";
        return false;
    }

    function ShowPopupInParent(framewidth, frameheight, URL) {
        var bodyHeight = screen.height;
        var bodyWidth = screen.width + 350;
        var uagent = navigator.userAgent.toLowerCase();
        parent.document.documentElement.style.overflow = "hidden";
        if (uagent.search("windows") > -1) {
            bodyHeight = document.body.offsetHeight;
            bodyWidth = document.body.offsetWidth;
        }
        parent.document.getElementById("overlay").style.display = "block";
        parent.document.getElementById("overlay").style.width = bodyWidth + "px";
        parent.document.getElementById("overlay").style.height = bodyHeight + "px";


        parent.document.getElementById("popup").style.display = "block";
        parent.document.getElementById("popup").style.width = framewidth + "px";
        parent.document.getElementById("popup").style.height = frameheight + "px";

        parent.document.getElementById("ifrmPopup").style.width = framewidth + "px";
        parent.document.getElementById("ifrmPopup").style.height = frameheight + "px";

        parent.document.getElementById("ifrmPopup").src = URL;
        return false;
    }
</script>
<body style="margin-top:2px;margin-bottom:2px;margin-left:2px; margin-right:2px" onload="javascript:CheckCloseStatus();">
    <form id="hfrmConfirmGlobalUpdate" runat="server">
        <table style="width:100%" align="center" cellpadding="0" cellspacing="0" border="0">
            <tr style="height:30px;">
                <td>
                    &#160;
                </td>
            </tr>
            <tr>
                <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"> 
                            <table style="width: 100%" align="left" cellpadding="2" cellspacing="0" border="0">
                            <tr>
                            <td class="pageImage dyn-color" style="width:1%" nowrap>
                            <img src="../images/AddPageIcon.png" style="width:20px;height:20px;" />
                            </td>
                            <td valign="bottom" align="left" style="width: 87%;">
                                <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                            </td>
                            <td valign="bottom" align="right" style="width: 10%;">
                                &#160;
                            </td>
                            </tr>
                            </table>
                        </td>
                    </tr>
                </table>               
                </td>
            </tr>
            <tr style="height: 10px;">
            <td></td>
            </tr>
            <tr>
                <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                <tr>
                <td>
                    <asp:Label ID="lblMessage" runat="server" SkinId="MandatoryText"></asp:Label>
                </td>
                </tr>
                </table>
                </td>
            </tr>
            <tr>
                <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                <tr>
                <td>
                    <span>
                        <asp:ValidationSummary ID="vsumGlobalUpdate" runat="server" CssClass="mandatory" />
                    </span>
                </td>
                </tr>
                </table>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Panel ID="pnlHeaderDetail" runat="server">
                        <table style="width: 97%; height: 200px" align="center" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblHeaderDetail" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                            <td valign="top" align="left">
                                                                <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="height:5px;">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                          <td class="PrefTerm5">
                                                                            <asp:RadioButtonList ID="rdlHeaderFlag" runat="server" 
                                                                                onselectedindexchanged="rdlHeaderFlag_SelectedIndexChanged" 
                                                                                AutoPostBack="True">
                                                                                <asp:ListItem Value="1"></asp:ListItem>
                                                                                <asp:ListItem Value="2"></asp:ListItem>
                                                                                <asp:ListItem Value="3"></asp:ListItem>
                                                                            </asp:RadioButtonList>                                                                            
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            &#160;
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
                                        <tr style="height:40px;">
                                        <td>
                                        </td>
                                        </tr>
                                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Panel ID="pnlGlobalUpdate" runat="server">
                        <table style="width: 97%; height: 200px" align="center" cellspacing="0" cellpadding="0" border="0">
                            <tr>
                                <td class="box_header">
                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                        <tr>
                                            <td style="width: 85%">
                                                <asp:Label ID="lblGlobalUpdate" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                        <td colspan="2" style="height: 5px;">
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 10%;">
                                                            <asp:Label ID="lblNewValues" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                        </td>
                                                        <td style="width: 90%;">
                                                            <asp:DataList ID="dtlFields" runat="server" OnItemDataBound="dtlFields_ItemDataBound" Width="70%">
                                                                <ItemTemplate>
                                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Label ID="lblFieldLabel" runat="server" ForeColor="Black"></asp:Label>
                                                                                <asp:HiddenField ID="hinhFieldID" runat="server" />
                                                                                <asp:HiddenField ID="hinhSourceField" runat="server" />
                                                                                <asp:HiddenField ID="hinhFieldDataType" runat="server" />
                                                                                <asp:HiddenField ID="hinhFieldName" runat="server" />
                                                                                <asp:HiddenField ID="hinhFieldLabel" runat="server" />
                                                                                <asp:HiddenField ID="hinhFieldCodeList" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Label ID="lblNewValue" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </ItemTemplate>
                                                            </asp:DataList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:GridView ID="dbgSiteList" runat="server" SkinID="RegularGridView" Width="100%"
                                                                ShowHeaderWhenEmpty="True" OnRowDataBound="dbgSiteList_RowDataBound">
                                                                <Columns>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                                                            <asp:HiddenField ID="hinhSiteID" runat="server" />
                                                                            <asp:HiddenField ID="hinhSiteType" runat="server" />
                                                                            <asp:Label ID="lblSiteName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                        </ItemTemplate>
                                                                        <HeaderStyle Width="25%" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:RadioButtonList ID="rdlApprovalRequired" runat="server" RepeatDirection="Horizontal">
                                                                                <asp:ListItem Value="Y" Selected="True"></asp:ListItem>
                                                                                <asp:ListItem Value="N"></asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </ItemTemplate>
                                                                        <HeaderStyle Width="25%" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <table>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:RadioButton ID="radAll" runat="server" GroupName="Subject" Checked="True" />
                                                                                        &nbsp;
                                                                                        <asp:RadioButton ID="radSelected" GroupName="Subject" runat="server" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblSelectedSubjects" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                        &nbsp;
                                                                                        <asp:TextBox ID="txtSubjects" runat="server"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhCRFObjectIDs" runat="server" />
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </ItemTemplate>
                                                                        <HeaderStyle Width="50%" />
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </td>
                                                    </tr>
                                                    <tr style="height: 20px;">
                                                        <td colspan="2">
                                                            &#160;
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:Label ID="lblCommentsHeading" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2" align="left">
                                                           <table style="width: 100%" cellpadding="2" cellspacing="0"  border="0" >
                                                           <tr>
                                                           <td>
                                                                <asp:HiddenField ID="hinhCommentsErrMsg" runat="server" />
                                                                <asp:TextBox ID="txtComments" runat="server" Rows="3" TextMode="MultiLine" 
                                                                    Width="50%" MaxLength="1024"></asp:TextBox>
                                                           </td>
                                                            <td>
                                                                <asp:CustomValidator ID="vcstComments" runat="server" ClientValidationFunction="ClientValidationComments"
                                                                    ControlToValidate="txtComments" CssClass="mandatory" ValidateEmptyText="True" Display="Dynamic" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>                                                
                                                            </td>
                                                           </tr>
                                                           </table>
                                                        </td>
                                                    </tr>
                                                    <tr style="height: 20px;">
                                                        <td colspan="2">
                                                            &#160;
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2" align="left">
                                                            <table width="10%" cellpadding="2" cellspacing="0" border="0">
                                                                <tr>
                                                                    <td>
                                                                        <asp:Button ID="cmdAccept" runat="server" onclick="cmdAccept_Click" />
                                                                    </td>
                                                                    <td>
                                                                        <asp:Button ID="CmdCancelGlobalUpdate" runat="server" 
                                                                            CausesValidation="False" onclick="CmdCancelGlobalUpdate_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">
                                                            &#160;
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
                            <tr style="height:40px;">
                            <td>
                            </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                        <td>
                            <asp:Panel ID="pnlConfirm" runat="server">
                                <table style="width: 75%" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <table style="width: 97%; height: 200px" align="center" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblConfirmDetail" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                        <td style="height:5px;">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:BulletedList ID="blstMessage" runat="server" SkinID="Bullet">
                                                                            </asp:BulletedList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="height:5px;">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="left">
                                                                            <table width="10%" cellpadding="2" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Button ID="cmdContinue" runat="server" CausesValidation="False" 
                                                                                            onclick="cmdContinue_Click" />
                                                                                    </td>        
                                                                                    <td>
                                                                                        <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" 
                                                                                            onclick="cmdCancel_Click" />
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
                                                <td class="box_footer">
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                            </asp:Panel>
                        </td>
                    </tr>
            <tr style="height:30px;">
                <td>
                    &#160;
                </td>
            </tr>
        </table>

    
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
    <asp:HiddenField ID="hinhCloseWindow" runat="server" />
    <asp:HiddenField ID="hinhVisitID" runat="server" />
    <asp:HiddenField ID="hinhSectionID" runat="server" />
    <asp:HiddenField ID="hinhCrfObjectID" runat="server" />
    <asp:HiddenField ID="hinhVersionID" runat="server" />
    <asp:HiddenField ID="hinhSectionType" runat="server" />
    <input type="hidden" id="VisitID" name="VisitID" value="<%=ViewState["VISITID"].ToString()%>"/>
    </form>
</body>
</html>

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QueryWorkFlow.aspx.cs" Inherits="Acceliant.Queries.QueryWorkFlow" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link rel="stylesheet" type="text/css" href="../css/codebase/dhtmlxslider.css" />
    <link rel='stylesheet' href='../css/site.css' title='sitecss' />
    <script language="javascript" src="../Scripts/Smileys.js" type="text/javascript"> </script>
</head>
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
<script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
<script language="javascript" src="../Scripts/Calendar.js" type="text/javascript"> </script>
<script language="javascript" src="../Scripts/PartialDatecalendar.js" type="text/javascript"> </script>
<script language="javascript" src="../CRF/Scripts/CRF.js" type="text/javascript"> </script>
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
        if ('<%=strChangeMissingFieldId%>' != '') {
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
            
            if('<%=strISMRASSRE%>' == "1")
                blnmissing = document.getElementById("hdnblnMissing_" + '<%=strMRASSREFieldID%>').value;
            else
                blnmissing = document.getElementById("hdnblnMissing_" + '<%=strChangeMissingFieldId%>').value;
            if (blnmissing != undefined) {
                var errorMessage = document.getElementById('hinhCommentsErrMsg').value;
                var objComments = document.getElementById('txtComments');
                if (args.Value.length == 0) {
                    val.errormessage = errorMessage;
                    objComments.className = 'ValidtionStyle';
                    args.IsValid = false;
                }
                    //else if (document.getElementById(blnmissing).value == "1" && strFieldValue != "") {
                else if (blnmissing == "1" && strFieldValue != "") {
                    alert("Both field value and missing data value can't be set");
                    args.IsValid = false;
                }
                else {
                    args.IsValid = true;
                    objComments.className = 'textBox';
                    parent.document.getElementById("hinhRefreshWindow").value = "1";
                }
            }
        }
        else {

            var errorMessage = document.getElementById('hinhCommentsErrMsg').value;
            var objComments = document.getElementById('txtComments');
            if (args.Value.length == 0) {
                val.errormessage = errorMessage;
                objComments.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            else {
                args.IsValid = true;
                objComments.className = 'textBox';
                parent.document.getElementById("hinhRefreshWindow").value = "1";
            }
        }
        return;
    }

    function ClientValidationCommit(strMessage) {
        if (Page_ClientValidate("qa")) {
            if (confirm(strMessage))
                return true;
            else
                return false;
        }
        else
            return false;
    }

    function ChangeComments() {
        var URLParams;
        var SelectedQuerylist;
        var CommentsType;
        var SelText;
        var cboComments = document.getElementById('cboComments');
        var txtComments = document.getElementById('txtComments');
        SelText = cboComments.options[cboComments.selectedIndex].text;
        CommentsType = cboComments.value;       
        if (CommentsType == 'Select') {
            txtComments.value = ' ';
            return;
        }
        else {
            if (SelText == "If Other, Specify reason in comments below") {
                txtComments.value = '';
                txtComments.readOnly = false;
            }
            else {
                txtComments.value = SelText;
                txtComments.readOnly = true;
            }
            return;
        }
    }
    function UpdateParentStatus() {
        var UpdateStatus = document.getElementById('hinhCloseWindow').value;
        if (UpdateStatus == "1") {
            ClosePopup();
        }
    }
</script>

<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px" onload="javascript:UpdateParentStatus();">
    <form id="frmGlobalUpdateDetail" runat="server">
        <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
            <tr>
                <td>
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td valign="bottom">
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td valign="bottom">
                                <table cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                            <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                        </td>
                                        <td style="width: 80%" valign="bottom">&nbsp;&nbsp;<asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="right" style="width: 1%">&#160;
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
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td>
                                <table style="width: 100%;" align="left" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td>
                                            <span>
                                                <asp:ValidationSummary ID="vsumGlobalUpdate" runat="server" CssClass="mandatory" ValidationGroup="qa" />
                                            </span>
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
                    <table style="width: 97%; height: 200px" align="center" cellspacing="0" cellpadding="0" border="0">
                        <tr>
                            <td class="box_header">
                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td style="width: 85%">
                                            <asp:Label ID="lblSubHeading" SkinID="DashboardText" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 3px"></td>
                        </tr>
                        <tr>
                            <td>
                                <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                    cellpadding="0" border="0">
                                    <tr class="dashboard_content">
                                        <td valign="top">
                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                <tr>
                                                    <td style="height: 5px;"></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table style="width: 90%;" cellpadding="2" cellspacing="0" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblDescription" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Button ID="cmdEdit" runat="server" CausesValidation="False" OnClick="cmdEdit_Click" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:GridView ID="dbgFieldList" runat="server" Width="100%" SkinID="RegularGridView"
                                                            OnRowDataBound="dbgFieldList_RowDataBound" ShowHeaderWhenEmpty="True">
                                                            <Columns>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblFields" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                        <asp:HiddenField ID="hinhFieldID" runat="server" />
                                                                        <asp:HiddenField ID="hinhVisitID" runat="server" />
                                                                        <asp:HiddenField ID="hinhSectionID" runat="server" />
                                                                        <asp:HiddenField ID="hinhSourceField" runat="server" />
                                                                        <asp:HiddenField ID="hinhFieldDataType" runat="server" />
                                                                        <asp:HiddenField ID="hinhFieldName" runat="server" />
                                                                        <asp:HiddenField ID="hinhFieldLabel" runat="server" />
                                                                        <asp:HiddenField ID="hinhFieldCodeList" runat="server" />
                                                                        <asp:HiddenField ID="hinhMRROWID" runat="server" />
                                                                        <asp:HiddenField ID="hinhGlobalUpdateID" runat="server" />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="20%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblOriginalValue" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                        <asp:HiddenField ID="hinhOriginalValue" runat="server" />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="20%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblNewValue" runat="server"></asp:Label>
                                                                        <asp:HiddenField ID="hinhNewValue" runat="server" />
                                                                        <asp:PlaceHolder ID="plhField" runat="server"></asp:PlaceHolder>
                                                                        <asp:PlaceHolder ID="plhDerivedField" runat="server"></asp:PlaceHolder>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="25%" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblValueChangedMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblwarningMonitor" Visible="false" runat="server" SkinID="MandatoryText"></asp:Label>
                                                    </td>
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="pnlApproval" runat="server">
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblApprovalRequired" runat="server" SkinID="FieldText"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:RadioButtonList ID="rdlApprovalRequired" runat="server"
                                                                            RepeatDirection="Horizontal" SkinID="RadioButtonList">
                                                                            <asp:ListItem Value="1" Selected="True"></asp:ListItem>
                                                                            <asp:ListItem Value="0"></asp:ListItem>
                                                                        </asp:RadioButtonList>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table border="0" cellspacing="0" cellpadding="2" width="70%">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblComments" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:DropDownList ID="cboComments" runat="server">
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:HiddenField ID="hinhCommentsErrMsg" runat="server" />
                                                                    <asp:TextBox ID="txtComments" runat="server" TextMode="MultiLine" Rows="3"
                                                                        Width="50%" MaxLength="1024"></asp:TextBox>
                                                                    <asp:CustomValidator ID="vcstComments" runat="server" ValidationGroup="qa" ClientValidationFunction="ClientValidationComments"
                                                                        ControlToValidate="txtComments" CssClass="mandatory" ValidateEmptyText="True" Display="Dynamic" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Button ID="cmdSave" runat="server" OnClick="cmdSave_Click" ValidationGroup="qa" />
                                                                    <asp:Label ID="lblSaveSpace" runat="server" Text=" "></asp:Label>
                                                                    <asp:Button ID="cmdOk" runat="server" />
                                                                    <asp:Label ID="lblOkSpace" runat="server" Text=" "></asp:Label>
                                                                    <asp:Button ID="cmdCommit" runat="server" OnClick="cmdCommit_Click" ValidationGroup="qa" />
                                                                    <asp:Label ID="lblCommitSpace" runat="server" Text=" "></asp:Label>
                                                                    <asp:Button ID="cmdAccept" runat="server" OnClick="cmdAccept_Click" ValidationGroup="qa" />
                                                                    <asp:Label ID="lblAcceptSpace" runat="server" Text=" "></asp:Label>
                                                                    <asp:Button ID="cmdReject" runat="server" OnClick="cmdReject_Click" ValidationGroup="qa" />
                                                                    <asp:Label ID="lblRejectSpace" runat="server" Text=" "></asp:Label>
                                                                    <asp:Button ID="cmdClose" runat="server" OnClick="cmdClose_Click" ValidationGroup="qa" />
                                                                    <asp:Label ID="lblCloseSpace" runat="server" Text=" "></asp:Label>
                                                                    <asp:Button ID="cmdPrint" runat="server" />
                                                                    <asp:Label ID="lblPrintSpace" runat="server" Text=" "></asp:Label>
                                                                    <asp:Button ID="cmdSubmit" runat="server" OnClick="cmdSubmit_Click" ValidationGroup="qa" />
                                                                    <asp:Label ID="lblSubmitSpace" runat="server" Text=" "></asp:Label>
                                                                    <asp:Button ID="cmdCancel" runat="server" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblAuditTrial" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:GridView ID="dbgAuditTrial" runat="server" Width="100%" SkinID="RegularGridView"
                                                            OnRowDataBound="dbgAuditTrial_RowDataBound" ShowHeaderWhenEmpty="True">
                                                            <Columns>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblUserName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="20%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAction" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="20%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDateTime" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="25%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblComment" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle Width="12%" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 5px;"></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td class="box_footer"></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style="height: 140px;">
                <td></td>
            </tr>
        </table>
        <asp:HiddenField ID="hinhCloseWindow" runat="server" />
        <asp:HiddenField ID="hinhSectionMonitored" runat="server" />
        <asp:HiddenField ID="hinhFieldMonitored" runat="server" />
        <input type="hidden" id="VisitID" name="VisitID" value="<%=Convert.ToString(ViewState["IMAGEVISITID"])%>" />
        <div id="overlay" class="overlay"></div>
        <div id="popup" class="popup">
            <table cellpadding="0" cellspacing="0" class="popuptable">
                <tr>
                    <td style="height: 25px" align="right"><a href="#">
                        <img src="../images/close.png" border="0" onclick="ClosePopup()" /></a>&nbsp;</td>
                </tr>
                <tr>
                    <td>
                        <iframe id="ifrmPopup" frameborder="0" scrolling="auto"></iframe>
                    </td>
                </tr>
            </table>
        </div>
        <div id="tooltipper" style="display: none" class="tooltip"></div>
    </form>
</body>
</html>

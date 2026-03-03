<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangeDataWithoutQry.aspx.cs" Inherits="Acceliant.CRF.ChangeDataWithoutQry" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title runat="server" id="pageTitle"></title>
    <link rel="stylesheet" type="text/css" href="../css/codebase/dhtmlxslider.css" />
    <link rel='stylesheet' href='../css/site.css' title='sitecss' />
    <script language="javascript" src="../Scripts/Smileys.js" type="text/javascript"> </script>
    <script language="javascript" src="..\scripts\calendar.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\partialdatecalendar.js" type="text/javascript"></script>
    <script language="javascript" src="scripts\CRF.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\Common.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script language="javascript" src="../Scripts/ImageMapping.js" type="text/javascript"> </script>
</head>
<script language="javascript" type="text/javascript">
    function ClosePage(crfid, visitid, secid) {
        CheckCloseStatus();
    }
    function CheckCloseStatus() {
        //var CloseStatus = document.getElementById('hinhCloseWindow').value;
        var tempVisitID = document.getElementById('hinhVisitID').value;
        var tempSectionID = document.getElementById('hinhSectionID').value;
        var tempCrfObjectID = document.getElementById('hinhCrfObjectID').value;
        var tempVersionID = document.getElementById('hinhVersionID').value;
        var strSectionType = document.getElementById('hinhSectionType').value;
        /*if (CloseStatus == "1") {
        if (strSectionType == "HEADER") {
        parent.location.href = "../CRF/CRFHeader.aspx?CRFOBJECTID=" + tempCrfObjectID + "&VISITID=" + tempVisitID + "&SECTIONID=" + tempSectionID + "&VERSIONID=" + tempVersionID;
        }
        else {
        parent.location.href = "../CRF/SectionCRF.aspx?VISITID=" + tempVisitID + "&SECTIONID=" + tempSectionID;
        }
        fnClose();
        }*/
        if (strSectionType == "HEADER") {
            parent.location.href = "../CRF/CRFHeader.aspx?CRFOBJECTID=" + tempCrfObjectID + "&VISITID=" + tempVisitID + "&SECTIONID=" + tempSectionID + "&VERSIONID=" + tempVersionID;
        }
        else {
            parent.location.href = "../CRF/SectionCRF.aspx?VISITID=" + tempVisitID + "&SECTIONID=" + tempSectionID;
        }
        ClosePopup();


    }

    function fnClose() {
        ClosePopup();
        return false;
    }


    function Validate() {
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
         var t = true;
         if (blnmissing == "1" && strFieldValue != "") {
             alert("Both field value and missing data value can't be set");
             t = false;
         }
         fnClose();
         return t;
     }

</script>
<script language="javascript" type="text/javascript">
    function ClientValidationUserComments(val, args) {
        var errorMessage = document.getElementById('<%=hinhUserCommentsErrMsg.ClientID%>').value;
        var objUserComments = document.getElementById('<%=txtUserComments.ClientID%>');
        if (args.Value.length == 0) {
            val.errormessage = errorMessage;
            objUserComments.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        else {
            args.IsValid = true;
            objUserComments.className = 'textBox';
        }
        return;
    }
</script>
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
<body style="margin: 0">
    <form id="frmChangeData" runat="server">
        <table id="ChangeDataTable" cellpadding="4" cellspacing="0" style="width: 100%;" class="crfTreeBackGroundColor">
            <tr>
                <td>
                    <asp:Label ID="lblHeader" runat="server" CssClass="textbold dyn-fore-color"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="height: 15px"></td>
            </tr>
            <tr>
                <td>
                    <span>
                        <asp:ValidationSummary ID="vsumUser" runat="server" CssClass="mandatory" />
                    </span>
                </td>
            </tr>
            <tr>
                <td style="height: 5px">
                    <table cellpadding="3" cellspacing="0" width="100%">
                        <tr>
                            <td style="width: 20%" valign="middle">
                                <asp:Label ID="lblFieldLabel" runat="server"></asp:Label>
                            </td>
                            <td style="width: 70%; height: 20px">
                                <div id="divField" runat="server"></div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <table>
                        <tr>
                            <td>
                                <asp:TextBox ID="txtUserComments" runat="server" Rows="4" TextMode="MultiLine"
                                    Width="279px">
                                </asp:TextBox>
                                <asp:HiddenField ID="hinhUserCommentsErrMsg" runat="server" />
                            </td>
                            <td>
                                <asp:CustomValidator ID="vcstUserComments" runat="server" ClientValidationFunction="ClientValidationUserComments"
                                    ControlToValidate="txtUserComments" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />">
                                </asp:CustomValidator>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="cmdSubmit" runat="server" SkinID="CRFButtonStyle"
                        OnClick="cmdSubmit_Click" />
                </td>
            </tr>
        </table>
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
        <asp:HiddenField ID="hinhCloseWindow" runat="server" />
        <asp:HiddenField ID="hinhVisitID" runat="server" />     
        <asp:HiddenField ID="hinhSectionID" runat="server" />
        <asp:HiddenField ID="hinhCrfObjectID" runat="server" />
        <asp:HiddenField ID="hinhVersionID" runat="server" />
        <asp:HiddenField ID="hinhSectionType" runat="server" />
        <asp:HiddenField ID="hinhSectionMonitored" runat="server" />
        <asp:HiddenField ID="hinhFieldMonitored" runat="server" />
        <asp:HiddenField ID="hinhSectionUnmonitorMsg" runat="server" />
        <asp:HiddenField ID="hinhFieldUnmonitorMsg" runat="server" />
        <input type="hidden" id="VisitID" name="VisitID" value="<%=ViewState["VISITID"].ToString()%>"/>
        <input type="hidden" id="hinhChangeDataMissing" name="hinhChangeDataMissing"/>
    </form>
</body>
</html>

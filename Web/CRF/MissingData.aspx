<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MissingData.aspx.cs" Inherits="Acceliant.CRF.MissingData" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title runat="server" id="pageTitle"></title>
    <script language="javascript" src="scripts\CRF.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\Common.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script language="javascript">
        function SetMissing(unkID, naID, ndID, othID, reasonID, missingID, missingReasonID) {
            if (document.getElementById('radOTH').checked == true) {
                var objComment = document.getElementById('txtMissingReason').value
                if (objComment.length <= 0) {
                    var errorMessage = document.getElementById('hinhErrMsg').value;
                    document.getElementById('lblErrormsg').innerHTML = errorMessage;
                    return false;
                }
            }
            var flag = false;
            var parentFieldID = window.parent.document.getElementById(missingID);

            var blnmissing = window.parent.$("#" + missingID).prev().attr("id");

            parentFieldID.value = "";
            if (document.getElementById(unkID).checked == true) {
                parentFieldID.value = "UNK";
                flag = true;
            }
            if (document.getElementById(naID).checked == true) {
                parentFieldID.value = "NA";
                flag = true;
            }
            if (document.getElementById(ndID).checked == true) {
                parentFieldID.value = "ND";
                flag = true;
            }
            if (document.getElementById(othID).checked == true) {
                parentFieldID.value = "OTH";
                flag = true;
            }

            if (flag) {
                window.parent.document.getElementById(missingReasonID).value = document.getElementById(reasonID).value;
            }
            else {
                window.parent.document.getElementById(missingReasonID).value = "";
            }

            if (flag) {
                if (blnmissing != undefined)
                    if (blnmissing.indexOf("hdnblnMissing_") > -1)
                        window.parent.document.getElementById(blnmissing).value = 1;

                if (window.parent.document.getElementById("img" + missingID) != null)
                    window.parent.document.getElementById("img" + missingID).style.visibility = "visible";
            }
            else {
                if (blnmissing != undefined)
                    if (blnmissing.indexOf("hdnblnMissing_") > -1)
                        window.parent.document.getElementById(blnmissing).value = 0;

                if (window.parent.document.getElementById("img" + missingID) != null)
                    window.parent.document.getElementById("img" + missingID).style.visibility = "hidden";
            }

            if (blnmissing != undefined) 
            {
                var IframeSpanId = "Spn_" + blnmissing;
                if (parent.document.getElementById(IframeSpanId) != undefined) {
                    CloseIframeSpan(blnmissing);
                }
                else {
                    CloseSpan();
                }
            }
            else {
                CloseSpan();
            }

            return false;
        }
        function LoadMissing(unkID, naID, ndID, othID, reasonID, missingID, missingReasonID, page, submission) {

            if (page == "SRE") {
                document.getElementById('hdnValue').value = window.parent.document.getElementById(missingID).value;
                document.getElementById(reasonID).value = window.parent.document.getElementById(missingReasonID).value;

            }
            else if (page == "MRE") {
                if (submission == "1") {
                    document.getElementById('hdnValue').value = missingID;
                    document.getElementById(reasonID).value = missingReasonID;
                }
                else if (submission == "0") {
                    document.getElementById('hdnValue').value = window.parent.document.getElementById(missingID).value;;
                    document.getElementById(reasonID).value = window.parent.document.getElementById(missingReasonID).value;
                }

            }
            switch (document.getElementById('hdnValue').value) {
                case "UNK":
                    document.getElementById(unkID).checked = true;
                    break;
                case "NA":
                    document.getElementById(naID).checked = true;
                    break;
                case "ND":
                    document.getElementById(ndID).checked = true;
                    break;
                case "OTH":
                    document.getElementById(othID).checked = true;
                    document.getElementById(reasonID).disabled = false;
                    break;
            }

            var blnmissing = window.parent.$("#" + missingID).prev().attr("id");
            if (blnmissing != "undefined") {
                var IframeSpanId = "Spn_" + blnmissing;
                if (parent.document.getElementById(IframeSpanId) != undefined) {
                    parent.document.getElementById(IframeSpanId).style.display = "block";
                }
            }
            return false;
        }

        function ShowHideReason(reasonID, flag) {
            if (flag == "1") {
                document.getElementById(reasonID).disabled = false;
            }
            else {
                document.getElementById(reasonID).value = "";
                document.getElementById(reasonID).disabled = true;
            }
        }
        function radioCheck(obj) {

            var radList = document.getElementsByName('MISSING');
            var setCheck = obj;
            var setValue = 'rad' + document.getElementById('hdnValue').value;
            for (var i = 0; i < radList.length; ++i) {
                if (radList[i].checked == true) {
                    setCheck = radList[i];
                    if (setCheck.value == setValue) {
                        setCheck.checked = false;
                    }

                }

            }

            for (var i = 0; i < radList.length; ++i) {

                radList[i].onclick = function () {
                    if (setCheck != this) {

                        setCheck = this;
                    }
                    else {
                        this.checked = false;
                        setCheck = null;
                    }
                };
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
    <table id="missingDataTable" cellpadding="4" cellspacing="0" style="width:100%;" class="crfTreeBackGroundColor">
    <tr><td>
        <asp:Label ID="lblHeader" runat="server" CssClass="textbold dyn-fore-color"></asp:Label>
        
    </td></tr>
           <tr>
            <td style="height:5px">
                 <asp:Label ID="lblErrormsg" runat="server" CssClass="mandatory"></asp:Label>
             

                </td>
        </tr>
           <tr>
            <td>
                <asp:RadioButton ID="radUNK" GroupName="MISSING"  runat="server"/>
                <asp:RadioButton ID="radNA" GroupName="MISSING" runat="server"/>
                <asp:RadioButton ID="radND" GroupName="MISSING" runat="server"/>
                <asp:RadioButton ID="radOTH" GroupName="MISSING" runat="server"/>
            </td>
        </tr>
        <tr>
          <td>
          <table cellpadding="4">
                     <tr>
          <td>
                <asp:Label ID="lblReason" runat="server"></asp:Label>
            </td>
        </tr>

          <tr><td>
              <asp:TextBox ID="txtMissingReason" runat="server" Height="37px" 
                  TextMode="MultiLine" Width="394px" Enabled="false"></asp:TextBox>
                &nbsp;</td>           
           
          <td>
              <asp:Button ID="cmdSubmit" CausesValidation="true"  runat="server" SkinID="CRFButtonStyle" />
            </td></tr>
            </table></td>
        </tr>
                     
    </table>
           <asp:HiddenField ID="hdnValue" Value="0" runat="server" />
        <asp:HiddenField ID="hinhErrMsg" runat="server" />
    </form>
</body>
</html>

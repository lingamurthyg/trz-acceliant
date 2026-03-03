<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="../EproSite.master"
    Inherits="Acceliant.EPRO.DataForm.DataFormEditor" Codebehind="DataFormEditor.aspx.cs" %>

<%@ Register src="../UserControls/EproFormMetaDataControl.ascx" tagname="EproFormMetaDataControl" tagprefix="uc1" %>
<%@ Register Src="../UserControls/NumericRating.ascx" TagName="NumericRating" TagPrefix="uc3" %>
<%@ Register Src="../UserControls/SmileyControl.ascx" TagName="Smiley" TagPrefix="uc2" %>
<%@ Register Src="../UserControls/VisualAnalogScale.ascx" TagName="Slider" TagPrefix="uc4" %>
<%@ Register Src="../UserControls/NumericScale.ascx" TagName="NumericSlider" TagPrefix="uc5" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
    <script type="text/javascript" language="javascript">
        function Fn_Test(strid) {
            var anni1 = document.getElementsByTagName('a');
            if (!strid)
                return;
            var radioButtons = document.getElementById("MainContent_EproForm_" + strid);
            for (var x = 0; x < radioButtons.cells.length; x++) {

                var radioButtons1 = document.getElementById("MainContent_EproForm_" + strid + "_" + x);

                if (radioButtons1.checked == true) {

                    var anni = document.getElementById(strid + x)
                    anni.className = 'annotation1';
                }
                else {
                    anni1[x].className = 'annotation';
                }

            }
        }
    </script>
    <script language="javascript" type="text/javascript">
        var MandatoryFields = '<%= Session["MandatoryFields"] %>';
        function CurrentNode(valueclick) {
            var count;
            if (valueclick == "Prev") {
                if (document.getElementById("MainContent_hdnCurrentNode").value == "") {
                    document.getElementById("MainContent_hdnCurrentNode").value = "0";
                }
                count = parseInt(document.getElementById("MainContent_hdnCurrentNode").value) - 1;
                document.getElementById("MainContent_hdnCurrentNode").value = count;
                return true;
            }
            else if (CheckMandatory()) {
                if (document.getElementById("MainContent_hdnCurrentNode").value == "") {
                    document.getElementById("MainContent_hdnCurrentNode").value = "0";
                }
                count = parseInt(document.getElementById("MainContent_hdnCurrentNode").value) + 1;
                document.getElementById("MainContent_hdnCurrentNode").value = count;
                return true;
            }
            else {
                return false;
            }
               
            
        }

        function CheckMandatory() {
            try {
                //alert("MainContent_EproForm_hdnMandatory :" + MandatoryFields);
                var mandatoryFileds = MandatoryFields;
                var message = "";
                if (mandatoryFileds != "") {
                    var fields = mandatoryFileds.split("|");
                    for (var i = 0; i < fields.length; i++) {
                        var mfiled = fields[i].split("$");
                        if (mfiled[0].indexOf("DATE*") >= 0) {
                            mfiled[0] = Trim(mfiled[0].replace("DATE*", ""));
                            var day = document.getElementById("MainContent_EproForm_D" + mfiled[0]);
                            var month = document.getElementById("MainContent_EproForm_M" + mfiled[0]);
                            var year = document.getElementById("MainContent_EproForm_Y" + mfiled[0]);
                            if (day.value == "-1" || month.value == "-1" || year.value == "-1") {
                                message = message + mfiled[1] + "\r\n";
                            }
                        }
                        else {
                            var ControlObject;
                            if (document.getElementById("MainContent_EproForm_" + mfiled[0]) != null)
                                ControlObject = document.getElementById("MainContent_EproForm_" + mfiled[0]);
                            else if (document.getElementById("MainContent_EproForm_" + mfiled[0] + "_TextBox1") != null)
                                ControlObject = document.getElementById("MainContent_EproForm_" + mfiled[0] + "_TextBox1");
                            else if (document.getElementById("MainContent_EproForm_" + mfiled[0] + "_txtRating") != null)
                                ControlObject = document.getElementById("MainContent_EproForm_" + mfiled[0] + "_txtRating");

                            if (ControlObject == "[object HTMLInputElement]") {
                                if (ControlObject.value == "" || ControlObject.value == "-1") {
                                    message = message + mfiled[1] + "\r\n";
                                }
                            }
                            else if (document.getElementById("MainContent_EproForm_" + mfiled[0]).value == "" || document.getElementById("MainContent_EproForm_" + mfiled[0]).value == "-1") {
                                message = message + mfiled[1] + "\r\n";
                            }
                        }
                    }
                    if (message != "") {
                        alert(message);
                        return false;
                    }
                    else {
                        return true;
                    }
                }
                else {
                    return true;
                }
            } catch (e) {

            }
                
        }

        function Trim(s) {
            var m = s.match(/^\s*(\S+(\s+\S+)*)\s*$/);
            return (m == null) ? "" : m[1];
        }
    </script>
    <script language="javascript" type="text/javascript">

    var invalidintegerrange = '<%= EproForm.invalidintegerrange %>';
    var enterinteger = '<%= EproForm.enterinteger %>';
    var dontentersystemkeyword = '<%= EproForm.dontentersystemkeyword %>';
    var dotwithchar = '<%= EproForm.dotwithchar %>';
    var underscorewithchar = '<%= EproForm.underscorewithchar %>';
    var specialcharsnotallowed = '<%= EproForm.specialcharsnotallowed %>';
    var invalidfloat = '<%= EproForm.invalidfloat %>';
    var deciamlformat = '<%= EproForm.deciamlformat %>';
    var timeformat = '<%= EproForm.timeformat %>';
    var invalidtime = '<%= EproForm.invalidtime %>';
    var invaliddate = '<%= EproForm.invaliddate %>';

    function IsNumeric(objctrl, isMobile) {
        document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = "";
        document.getElementById("MainContent_EproForm_lblMobileError").style.display = "none";
        obj = document.getElementById("MainContent_EproForm_" + objctrl);
        //	if (obj != '[object]') return true; 	
        //	if (obj.length>1) return true;
        re = /[\-+0-9\s]/gi; 		// Added by SPerumal for accepting negative values also.
        var temp = obj.value;
        newstr = temp.replace(re, "");

        if (newstr.length == 0) {

            if (parseInt(obj.value) < -2147483648 || parseInt(obj.value) > 2147483647) {
                if (isMobile == "True") {
                    document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = invalidintegerrange;
                    document.getElementById("MainContent_EproForm_lblMobileError").style.display = "block";
                }
                else {
                    alert(invalidintegerrange);
                }
                obj.value = '';
                obj.focus();
                return false;
            }
            return true;
        }
        else {
            if (isMobile == "True") {
                document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = enterinteger;
                document.getElementById("MainContent_EproForm_lblMobileError").style.display = "block";
            }
            else {
                alert(enterinteger);
            }
            obj.value = '';
            obj.focus();
            return false;
        }


    }

    function IsAlphaNumeric(objctrl, isMobile) {
        document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = "";
        document.getElementById("MainContent_EproForm_lblMobileError").style.display = "none";
        obj = document.getElementById("MainContent_EproForm_" + objctrl);
        //	if (obj != '[object]') return true; 	
        //	if (obj.length>1) return true;

        //Balaji added on 12-08-08 to escalate user "UNK" || "NA" || "ND" is system Keyword of missing data
        if (obj.value.toUpperCase() == 'UNK' || obj.value.toUpperCase() == 'NA' || obj.value.toUpperCase() == 'ND' || obj.value.toUpperCase() == 'OTH') {
            if (isMobile == "True") {
                document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = dontentersystemkeyword;
                document.getElementById("MainContent_EproForm_lblMobileError").style.display = "block";
            }
            else {
                alert(dontentersystemkeyword);
            }
            obj.value = '';
            obj.focus();
            return false;
        }
        //Balaji code ends here

        if (obj.value == '.') {
            if (isMobile == "True") {
                document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = dotwithchar;
                document.getElementById("MainContent_EproForm_lblMobileError").style.display = "block";
            }
            else {
                alert(dotwithchar);
            }
            obj.value = '';
            obj.focus();
            return false;
        }
        if (obj.value == '_') {
            if (isMobile == "True") {
                document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = underscorewithchar;
                document.getElementById("MainContent_EproForm_lblMobileError").style.display = "block";
            }
            else {
                alert(underscorewithchar);
            }
            obj.value = '';
            obj.focus();
            return false;
        }

        //re=/[A-Za-z0-9.()~!{};:'`|’”,<.>?@#^&*()+/\[\]\\=%#/_\-\s]/gi;
        //re = /[\A-Za-z0-9._\s]/gi;
        re = /^(?![\-\!\@\#\$\%\^\&\*\(\)\+\|\:\?\>\<\;\/\,\{\}\[\]\=\~\`\"\\]).*$/;
        var temp = obj.value;
        newstr = temp.replace(re, "");

        if (newstr.length == 0)
            return true;
        else {
            if (isMobile == "True") {
                document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = specialcharsnotallowed;
                document.getElementById("MainContent_EproForm_lblMobileError").style.display = "block";
            }
            else {
                alert(specialcharsnotallowed);
            }
            //obj.value='';  //Commented by Viji on 05-JUN-2009 for BUG-343
            obj.value = '';
            obj.focus();
            return false;
        }
    }

    function IsFloat2Decimal(objctrl, isMobile) {
        document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = "";
        document.getElementById("MainContent_EproForm_lblMobileError").style.display = "none";
        var inputfloat;
        obj = document.getElementById("MainContent_EproForm_" + objctrl);
        //	if (obj != '[object]') return true;      
        //	if (obj.length>1) return true;
        inputfloat = obj.value;
        if (inputfloat.length == 0) return true;

        if (inputfloat.search(/^[+-]?\d*\.?\d+$/) == -1) {
            if (isMobile == "True") {
                document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = invalidfloat;
                document.getElementById("MainContent_EproForm_lblMobileError").style.display = "block";
            }
            else {
                alert(invalidfloat);
            }
            obj.value = "";
            obj.focus();
            return false;
        }
        if (inputfloat.search(/^[+-]?\d*\.?[0-9]?[0-9]?[0-9]?[0-9]$/) == -1) {
            if (isMobile == "True") {
                document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = deciamlformat;
                document.getElementById("MainContent_EproForm_lblMobileError").style.display = "block";
            }
            else {
                alert(deciamlformat);
            }
            obj.value = "";
            obj.focus();
            return false;
        }
    }



    function IsTime(objctrl, isMobile) {
        document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = "";
        document.getElementById("MainContent_EproForm_lblMobileError").style.display = "none";
        //	if (obj != '[object]') return true; 	
        //	if (obj.length>1) return true;
        obj = document.getElementById("MainContent_EproForm_" + objctrl);
        field = obj;

        inputtime = field.value;
        if (inputtime == "")
            return true;
        if (inputtime.length != 4 || isNaN(inputtime) || inputtime.indexOf("+") != -1 || inputtime.indexOf(".") != -1) {
            if (isMobile == "True") {
                document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = timeformat;
                document.getElementById("MainContent_EproForm_lblMobileError").style.display = "block";
            }
            else {
                alert(timeformat);
            }
            prevval = field.value;
            obj.value = '';
            obj.focus();
            return false;
        }
        inputhour = inputtime.substring(0, 2);
        inputmin = inputtime.substring(2, 4);
        if (inputhour > 23 || inputhour < 0 || inputmin > 59 || inputmin < 0) {
            if (isMobile == "True") {
                document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = invalidtime;
                document.getElementById("MainContent_EproForm_lblMobileError").style.display = "block";
            }
            else {
                alert(invalidtime);
            }
            prevval = field.value;
            field.value = '';
            field.focus();
            return false;
        }
    }

    function ValidateDate(fieldId, isMobile) {
        document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = "";
        document.getElementById("MainContent_EproForm_lblMobileError").style.display = "none";
        objDay = document.getElementById("MainContent_EproForm_D" + fieldId);
        objMonth = document.getElementById("MainContent_EproForm_M" + fieldId);
        objYear = document.getElementById("MainContent_EproForm_Y" + fieldId);
        if (objDay.value != '-1' && objMonth.value != '-1' && objYear.value != '-1') {
            if (objMonth.value == 2 || objMonth.value == 'Feb') {
                if (objDay.value > 29) {
                    if (isMobile == "True") {
                        document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = invaliddate;
                        document.getElementById("MainContent_EproForm_lblMobileError").style.display = "block";
                    }
                    else {
                        alert(invaliddate);
                    }
                    document.getElementById("MainContent_EproForm_D" + fieldId).options[0].selected = true;
                    document.getElementById("MainContent_EproForm_D" + fieldId).focus();
                }
                else if (objDay.value == 29) {
                    var year = parseInt(objYear.value);
                    if (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)) {
                    }
                    else {
                        if (isMobile == "True") {
                            document.getElementById("MainContent_EproForm_lblMobileError").innerHTML = invaliddate;
                            document.getElementById("MainContent_EproForm_lblMobileError").style.display = "block";
                        }
                        else {
                            alert(invaliddate);
                        }
                        document.getElementById("MainContent_EproForm_D" + fieldId).options[0].selected = true;
                        document.getElementById("MainContent_EproForm_D" + fieldId).focus();
                    }
                }
            }
        }
    }

    
</script>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <table width="100%">
        <tr>
            <td>
                <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <h2>
                    <asp:Label ID="lblFormName" runat="server" Font-Bold="true"></asp:Label></h2>
                <asp:Label ID="lblSuccess" Visible="false" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 100%">
                <table border="1" width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <uc1:EproFormMetaDataControl ID="EproForm" runat="server" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Button ID="btnSave" Text="Save" runat="server" OnClick="btnSave_Click" />&nbsp;
                <asp:Button ID="btnSubmit" Text="Submit" runat="server" OnClick="btnSubmit_Click" OnClientClick="javascript:return CheckMandatory();" />&nbsp;
                    <asp:Button ID="btnCancel" Text="Cancel" runat="server" OnClick="btnCancel_Click" />
                <asp:Button ID="btnPrev" Text="Prev" Visible="false" runat="server" OnClientClick="javascript: if(!CurrentNode('Prev')) return false; " />
                <asp:Button ID="btnNext" Text="Next" Visible="false" runat="server" CausesValidation="true" OnClick="btnNext_Click" OnClientClick="javascript: if(!CurrentNode('Next')) return false; " />
            </td>
        </tr>
    </table>
    <input type="hidden" id="hdnCurrentNode" runat="server" />
    <input type="hidden" id="hdnimagfield" name="hdnimagfield" runat="server" clientidmode="Static" />

</asp:Content>

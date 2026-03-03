<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="Randomization.aspx.cs" Inherits="Acceliant.Subjects.Randomization" %>

<asp:Content ID="RandomizationContent" ContentPlaceHolderID="cphSubjects" runat="server">
    <script type="text/javascript">
        function AddRow() {
            document.getElementById('<%=btnRemove.ClientID%>').style.display = "";
            var totrowcount = parseInt(document.getElementById("<%=hdnRowCount.ClientID%>").value);
            totrowcount = totrowcount + 1;
            if (totrowcount == 12) {
                document.getElementById('<%=btnAdd.ClientID%>').style.display = "none";
            }
            document.getElementById("<%=hdnRowCount.ClientID%>").value = totrowcount;
            //Reference the GridView.
            var gridView = document.getElementById("<%=dbgGridTreatment.ClientID %>");

            //Reference the TBODY tag.
            var tbody = gridView.getElementsByTagName("tbody")[0];

            //Reference the first row.
            var row = tbody.getElementsByTagName("tr")[1];

            //Clone the reference first row.
            row = row.cloneNode(true);

            SetValue(row, totrowcount);

            //Add the row to the GridView.
            tbody.appendChild(row);
            return false;

        };


        function SetValue(row, rowcount) {
            var rowElements = row.getElementsByTagName("*");

            var newDatectrlID;
            for (var iter = 0; iter < rowElements.length; iter++) {
                var ctrl = rowElements[iter];
                if (ctrl.type == "text") {
                    var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + rowcount;
                    newDatectrlID = newctrlID;
                    ctrl.removeAttribute("id");
                    ctrl.setAttribute("id", newctrlID);
                    ctrl.removeAttribute("name");
                    ctrl.setAttribute("name", newctrlID);
                    ctrl.value = "";
                }
            }
        }
        function SubGrpAddValidation() {
            try {
                var Section = document.getElementById('<%=ddlGetSection.ClientID%>');
                var SectionVal = Section.options[Section.selectedIndex].value;
                var Field = document.getElementById('<%=ddlGetField.ClientID%>');
                var FieldVal = Field.options[Field.selectedIndex].value;
                if (FieldVal == "") {
                    document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "Please Choose Field";
                    return false;
                }
            }
            catch (err) {
                document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "Please Choose Field";
                return false;
            }
        }



        function validateTreatmentGrid() {
            try {
                var SiteSubCnt = 0; var FieldSubCnt = 0;
                var gridView = document.getElementById("<%=dbgGridTreatment.ClientID %>");
                var SubGroupFactor = document.getElementById("<%=ddlSubGroupFactor.ClientID %>");
                var SubGroupFactorVal = SubGroupFactor.options[SubGroupFactor.selectedIndex].value;
                var lblstatusmsg = document.getElementById("<%=lblStatusMsg.ClientID %>").value;
                var grid = document.getElementById("<%= dbgGridSite.ClientID%>");
                var Permutation = document.getElementById('<%=ddlPermutationtype.ClientID%>');
                var PermuVal = Permutation.options[Permutation.selectedIndex].value;
                var RandMethod = document.getElementById('<%=ddlRandomMethod.ClientID%>');
                var RandVal = RandMethod.options[RandMethod.selectedIndex].value;
                var SubGrpType = document.getElementById('<%=ddlsubgrp.ClientID%>');
                var SubGrpTypeVal = SubGrpType.options[SubGrpType.selectedIndex].value;
                var totalSub = document.getElementById("<%=txtNoOfSub.ClientID %>");
                var subjects = totalSub.value;
                var CombDepth = document.getElementById("<%=txtComDepth.ClientID %>");
                var CombDepthValue = CombDepth.value;
                var blckvalue = document.getElementById("<%=txtBlkSize.ClientID %>").value;
                var TrtCount = gridView.rows.length - 1;
                var tbody = gridView.getElementsByTagName("tbody")[0];
                for (var i = 1; i <= 2; i++) {
                    var row = tbody.getElementsByTagName("tr")[i];
                    var rowElements = row.getElementsByTagName("*");
                    for (var iter = 0; iter < rowElements.length; iter++) {
                        var ctrl = rowElements[iter];
                        if (ctrl.type == "text" && iter == "1") {
                            if (ctrl.value == "") {
                                document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhEnterTrt.ClientID%>").value;
                                return false;
                            }
                            else {
                                document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
                            }
                        }
                    }
                }
                if (subjects < TrtCount) {
                    document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=HinhSubCntLess.ClientID%>").value;
                    return false;
                }
                else {
                    document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
                }
                if (PermuVal == "Balanced") {
                    if (subjects == "") {
                        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhEntTotSub.ClientID%>").value;
                        return false;
                    }
                    else {
                        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
                    }
                }
                if (RandVal == "Block") {
                    if (blckvalue == "") {
                        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhBlkSize.ClientID%>").value;
                        return false;
                    }
                    else {
                        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
                        var remainder = blckvalue % TrtCount;
                        if (remainder != 0) {
                            document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhblkMulTrt.ClientID%>").value;
                            return false;
                        } else {
                            document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
                        }
                    }
                }
                if (RandVal == "Stratified") {
                    var SubGrpGridView = document.getElementById("<%=dbgGridsubgroup.ClientID %>");
                    var SubGrpGridCount = SubGrpGridView.rows.length;

                    if (SubGrpGridCount < 1) {
                        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhSecFld.ClientID%>").value;
                        return false;
                    }
                    else {
                        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
                    }

                    if (SubGrpTypeVal == "Group by Combination Depth") {

                        if (CombDepthValue == "") {
                            document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhCombDepth.ClientID%>").value;
                            return false;
                        }
                        else if (CombDepthValue > document.getElementById("<%=HinhFldCount.ClientID%>").value) {
                            document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhCombDepthGreater.ClientID%>").value;
                            return false;
                        }
                        else {
                            document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
                        }
                }
                else {
                    for (var i = 0; i < SubGrpGridView.rows.length - 1; i++) {
                        var txtSiteSub = $("input[id*=txtWeightage]")
                        if (txtSiteSub[i].value == '') {
                            document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhCombDepthWEightage.ClientID%>").value;
                            return false;
                        }
                        else {
                            document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
                        }
                    }
                }
            }

            if (SubGroupFactorVal == "1")//Site
            {
                for (var i = 0; i < grid.rows.length - 1; i++) {
                    var txtSiteSub = $("input[id*=txtsubsite]")
                    if (txtSiteSub[i].value == '') {
                        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhNoSubSites.ClientID%>").value;
                        return false;
                    }
                    else if (txtSiteSub[i].value < TrtCount) {
                        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhSubSiteNo.ClientID%>").value;
                            return false;
                        }
                        else {
                            SiteSubCnt = parseInt(SiteSubCnt) + parseInt(txtSiteSub[i].value);
                        }
                    if (RandVal == "Block") {
                        var remainder1 = txtSiteSub[i].value % blckvalue;
                        if (remainder1 != 0) {
                            document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhSubMulBlk.ClientID%>").value;
                            return false;
                        } else {
                            document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
                        }
                    }
                }
                if (SiteSubCnt > subjects) {
                    document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhSiteGreater.ClientID%>").value;
                    return false;
                }
            }
            else if (SubGroupFactorVal == "2") //Field
            {
                var ddlField = document.getElementById("<%=ddlFieldList.ClientID %>");
                var ddlFieldVal = ddlField.options[ddlField.selectedIndex].value;
                if (ddlFieldVal == 0) {
                    document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhFieldSelect.ClientID%>").value;
                    return false;
                }
                var gridField = document.getElementById("<%= dbgGridField.ClientID%>");

                for (var i = 0; i < gridField.rows.length - 1; i++) {
                    var txtsubfield = $("input[id*=txtsubfield]")
                    if (txtsubfield[i].value == '') {
                        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhNoSubField.ClientID%>").value;
                        return false;
                    }
                    else if (txtsubfield[i].value < TrtCount) {
                        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhSubFieldNo.ClientID%>").value;
                            return false;
                        }
                        else {
                            FieldSubCnt = parseInt(FieldSubCnt) + parseInt(txtsubfield[i].value);
                        }
                }
                if (FieldSubCnt > subjects) {
                    document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhFieldGreater.ClientID%>").value;
                    return false;
                }
            }
    }
    catch (err) {
        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhSecFld.ClientID%>").value;
        return false;
    }
}

function Calculation() {
    var grid = document.getElementById("<%= dbgGridSite.ClientID%>");
    var totalSub = document.getElementById("<%=txtNoOfSub.ClientID %>");
    var subjects = totalSub.value;
    if (subjects == "") {
        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhEntTotSub.ClientID%>").value;
        for (var i = 0; i < grid.rows.length - 1; i++) {
            var txtSiteSub = $("input[id*=txtsubsite]")
            txtSiteSub[i].value = '';
        }
        return false;
    }
    else {
        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
        for (var i = 0; i < grid.rows.length - 1; i++) {
            var txtSiteSub = $("input[id*=txtsubsite]")
            if (txtSiteSub[i].value != '') {
            }
        }
    }

}

function RemoveRow() {
    //Reference the GridView.
    var gridView = document.getElementById("<%=dbgGridTreatment.ClientID %>");

    //Reference the TBODY tag.
    var tbody = gridView.getElementsByTagName("tbody")[0];

    var totrowcount = parseInt(document.getElementById("<%=hdnRowCount.ClientID%>").value);
    if (totrowcount > 2) {
        var Removerow = tbody.getElementsByTagName("tr")[totrowcount];
        tbody.removeChild(Removerow);
        Removerow = Removerow.cloneNode(true);
        totrowcount = totrowcount - 1;
        document.getElementById("<%=hdnRowCount.ClientID%>").value = totrowcount;
        if (totrowcount <= 2) {
            document.getElementById('<%=btnRemove.ClientID%>').style.display = "none";
        }
        if (totrowcount <= 11) {
            document.getElementById('<%=btnAdd.ClientID%>').style.display = "";
        }
    }
    return false;
}
function SetGridColumn(Permutation, dbgtreatment) {
    var e = document.getElementById(Permutation);
    var Val = e.options[e.selectedIndex].value;
    if (Val == "Random") {
        var gridView = document.getElementById("<%=dbgGridTreatment.ClientID %>");
        rows = document.getElementById("<%=dbgGridTreatment.ClientID %>").rows;
        for (i = 0; i < rows.length; i++) {
            rows[i].cells[1].style.display = "none";
        }
    }
    else if (Val == "Balanced") {
        var gridView = document.getElementById("<%=dbgGridTreatment.ClientID %>");
        rows = document.getElementById("<%=dbgGridTreatment.ClientID %>").rows;
        for (i = 0; i < rows.length; i++) {
            rows[i].cells[1].style.display = "";
        }
    }
    var e1 = document.getElementById("<%=ddlRandomMethod.ClientID %>");
    var RndmMethod = e1.options[e1.selectedIndex].value;
    if ((Val == "Balanced") && (RndmMethod == "Simple")) {
        var ddlSubGrpFactor = document.getElementById('<%=ddlSubGroupFactor.ClientID%>');
        var ddlSubGrpFactorIndex = ddlSubGrpFactor.options.length;

        if (ddlSubGrpFactorIndex <= 2) {
            var newListItem = document.createElement('OPTION');
            newListItem.text = "Field";
            newListItem.value = "2";
            ddlSubGrpFactor.add(newListItem);
        }
        if (ddlSubGrpFactor.options[ddlSubGrpFactor.selectedIndex].value == "1") {
            document.getElementById('<%=pnlSiteList.ClientID%>').style.display = "";
            document.getElementById('<%=pnlFieldList.ClientID%>').style.display = "none";
        }
        if (ddlSubGrpFactor.options[ddlSubGrpFactor.selectedIndex].value == "2") {
            document.getElementById('<%=pnlSiteList.ClientID%>').style.display = "none";
            document.getElementById('<%=pnlFieldList.ClientID%>').style.display = "";
        }
    }
    else {

        var ddlSubGrpFactor = document.getElementById('<%=ddlSubGroupFactor.ClientID%>');
        var ddlSubGrpFactorIndex = ddlSubGrpFactor.options.length;

        if (ddlSubGrpFactorIndex > 2) {
            ddlSubGrpFactor.remove(ddlSubGrpFactorIndex - 1);
        }
        document.getElementById('<%=pnlSiteList.ClientID%>').style.display = "none";
        document.getElementById('<%=pnlFieldList.ClientID%>').style.display = "none";
    }
}
function SetContainerAllocationOnLoad(ConAllocation, dbgtreatment) {
    var elementRef = document.getElementById(ConAllocation);
    var inputs = elementRef.getElementsByTagName("input");
    var selected;
    for (var i = 0; i < inputs.length; i++) {
        if (inputs[i].checked) {
            selected = inputs[i];
            break;
        }
    }
    if (selected.value == "No") {
        rows = document.getElementById("<%=dbgGridTreatment.ClientID %>").rows;
        for (i = 0; i < rows.length; i++) {
            rows[i].cells[2].style.display = "none";
            rows[i].cells[3].style.display = "none";
        }
    }
    else {
        rows = document.getElementById("<%=dbgGridTreatment.ClientID %>").rows;
        for (i = 0; i < rows.length; i++) {
            rows[i].cells[2].style.display = "";
            rows[i].cells[3].style.display = "";
        }
    }
}

function SetContainerAllocationGridColumn(ConAllocation, dbgtreatment) {
    var elementRef = document.getElementById(ConAllocation);
    var inputs = elementRef.getElementsByTagName("input");
    var selected;
    for (var i = 0; i < inputs.length; i++) {
        if (inputs[i].checked) {
            selected = inputs[i];
            break;
        }
    }
    if (selected.value == "No") {
        rows = document.getElementById("<%=dbgGridTreatment.ClientID %>").rows;
        for (i = 0; i < rows.length; i++) {
            rows[i].cells[2].style.display = "none";
            rows[i].cells[3].style.display = "none";
        }
    }
    else {
        rows = document.getElementById("<%=dbgGridTreatment.ClientID %>").rows;
        for (i = 0; i < rows.length; i++) {
            rows[i].cells[2].style.display = "";
            rows[i].cells[3].style.display = "";
        }
    }
}

function SetSubGrp(SubGrp, txtComDepth) {
    try {
        var e1 = document.getElementById(SubGrp);
        var DdlSubGrp = e1.options[e1.selectedIndex].value;
        if (DdlSubGrp == "Group by Combination Depth") {
            document.getElementById('<%=trpnlCombDepth.ClientID%>').style.display = "";

        }
        else {
            document.getElementById('<%=trpnlCombDepth.ClientID%>').style.display = "none";
        }
    } catch (err) {
        return false;
    }
}
function SetBlockChanges(Random, Permutation, dbgtreatment) {
    var e1 = document.getElementById(Random);
    var RndmMethod = e1.options[e1.selectedIndex].value;
    var ddlPerm = document.getElementById(Permutation);
    var e = document.getElementById(Permutation);
    var Val = e.options[e.selectedIndex].value;
    var ddlSubGrp = document.getElementById('<%=ddlsubgrp.ClientID%>');
        var ddlSubGrpVal = ddlSubGrp.options[ddlSubGrp.selectedIndex].value;
        if (RndmMethod == "Block") {
            var gridView = document.getElementById("<%=dbgGridTreatment.ClientID %>");
        rows = document.getElementById("<%=dbgGridTreatment.ClientID %>").rows;
        for (i = 0; i < rows.length; i++) {
            rows[i].cells[1].style.display = "none";
        }
        ddlPerm.value = "Balanced";
        ddlPerm.disabled = true;
        document.getElementById('<%=trpnlblck.ClientID%>').style.display = "";
        document.getElementById('<%=trpnlSubGrpType.ClientID%>').style.display = "none";
        document.getElementById('<%=trpnlSgDetails.ClientID%>').style.display = "none";
        document.getElementById('<%=trdbgGridsubgroup.ClientID%>').style.display = "none";
        document.getElementById('<%=trpnlCombDepth.ClientID%>').style.display = "none";
    }
    else if (RndmMethod == "Simple") {
        ddlPerm.disabled = false;
        document.getElementById('<%=trpnlblck.ClientID%>').style.display = "none";
        document.getElementById('<%=trpnlSubGrpType.ClientID%>').style.display = "none";
        document.getElementById('<%=trpnlSgDetails.ClientID%>').style.display = "none";
        document.getElementById('<%=trdbgGridsubgroup.ClientID%>').style.display = "none";
        document.getElementById('<%=trpnlCombDepth.ClientID%>').style.display = "none";
    }
    else if (RndmMethod == "Stratified") {
        ddlPerm.value = "Balanced";
        ddlPerm.disabled = true;
        document.getElementById('<%=trpnlblck.ClientID%>').style.display = "none";
        document.getElementById('<%=trpnlSubGrpType.ClientID%>').style.display = "";
        if (ddlSubGrpVal == "Group by Combination Depth") {
            document.getElementById('<%=trpnlCombDepth.ClientID%>').style.display = "";
        }
        document.getElementById('<%=trpnlSgDetails.ClientID%>').style.display = "";
        document.getElementById('<%=trdbgGridsubgroup.ClientID%>').style.display = "";
    }

    var elementRef = document.getElementById('<%=radContainerAlocation.ClientID%>');
        var inputs = elementRef.getElementsByTagName("input");
        var selected;
        for (var i = 0; i < inputs.length; i++) {
            if (inputs[i].checked) {
                selected = inputs[i];
                break;
            }
        }
        if (selected.value == "No") {
            rows = document.getElementById("<%=dbgGridTreatment.ClientID %>").rows;
        for (i = 0; i < rows.length; i++) {
            rows[i].cells[2].style.display = "none";
            rows[i].cells[3].style.display = "none";
        }
    }
    else {
        rows = document.getElementById("<%=dbgGridTreatment.ClientID %>").rows;
        for (i = 0; i < rows.length; i++) {
            rows[i].cells[2].style.display = "";
            rows[i].cells[3].style.display = "";
        }
    }

    if (Val == "Random") {
        var gridView = document.getElementById("<%=dbgGridTreatment.ClientID %>");
        rows = document.getElementById("<%=dbgGridTreatment.ClientID %>").rows;
        for (i = 0; i < rows.length; i++) {
            rows[i].cells[1].style.display = "none";
        }
    }
    else if ((Val == "Balanced") && (RndmMethod == "Simple")) {
        var gridView = document.getElementById("<%=dbgGridTreatment.ClientID %>");
        rows = document.getElementById("<%=dbgGridTreatment.ClientID %>").rows;
        for (i = 0; i < rows.length; i++) {
            rows[i].cells[1].style.display = "";
        }
    }
    else if ((Val == "Balanced") && (RndmMethod == "Stratified")) {
        var gridView = document.getElementById("<%=dbgGridTreatment.ClientID %>");
        rows = document.getElementById("<%=dbgGridTreatment.ClientID %>").rows;
        for (i = 0; i < rows.length; i++) {
            rows[i].cells[1].style.display = "";
        }
    }

    if ((Val == "Balanced") && (RndmMethod == "Simple")) {
        var ddlSubGrpFactor = document.getElementById('<%=ddlSubGroupFactor.ClientID%>');
        var ddlSubGrpFactorIndex = ddlSubGrpFactor.options.length;

        if (ddlSubGrpFactorIndex <= 2) {
            var newListItem = document.createElement('OPTION');
            newListItem.text = "Field";
            newListItem.value = "2";
            ddlSubGrpFactor.add(newListItem);
        }
        if (ddlSubGrpFactor.options[ddlSubGrpFactor.selectedIndex].value == "1") {
            document.getElementById('<%=pnlSiteList.ClientID%>').style.display = "";
            document.getElementById('<%=pnlFieldList.ClientID%>').style.display = "none";
        }
        if (ddlSubGrpFactor.options[ddlSubGrpFactor.selectedIndex].value == "2") {
            document.getElementById('<%=pnlSiteList.ClientID%>').style.display = "none";
            document.getElementById('<%=pnlFieldList.ClientID%>').style.display = "";
        }
    }
    else {

        var ddlSubGrpFactor = document.getElementById('<%=ddlSubGroupFactor.ClientID%>');
        var ddlSubGrpFactorIndex = ddlSubGrpFactor.options.length;

        if (ddlSubGrpFactorIndex > 2) {
            ddlSubGrpFactor.remove(ddlSubGrpFactorIndex - 1);
        }
        if (ddlSubGrpFactor.options[ddlSubGrpFactor.selectedIndex].value == "1") {
            document.getElementById('<%=pnlSiteList.ClientID%>').style.display = "";
            document.getElementById('<%=pnlFieldList.ClientID%>').style.display = "none";
        }
        else {
            document.getElementById('<%=pnlSiteList.ClientID%>').style.display = "none";
            document.getElementById('<%=pnlFieldList.ClientID%>').style.display = "none";
        }
    }

}

function onlyNos(e, t) {
    try {
        if (window.event) {
            var charCode = window.event.keyCode;
        }
        else if (e) {
            var charCode = e.which;
        }
        else { return true; }
        if (charCode != 46 && charCode > 31
      && (charCode < 48 || charCode > 57)) {
            document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhposint.ClientID%>").value;
            return false;
        }
        document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
        return true;
    }
    catch (err) {
        alert(err.Description);
    }
}

    </script>

    <table style="width: 99%" cellpadding="0" cellspacing="10" border="0">
        <tr style="height: 28px;" valign="middle">
            <td>
                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                    <tr>
                        <td></td>
                        <td class="pageImage dyn-color" style="width: 1%">
                            <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                        </td>
                        <td valign="middle" align="left" style="width: 48%">
                            <asp:Label ID="lblTitle" runat="server" SkinID="HeaderText"></asp:Label>
                        </td>
                        <td valign="middle" align="right" style="width: 48%">
                            <asp:Label ID="lblMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
                            &nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="height: 20px" valign="top">

                <table width="100%" cellpadding="0" border="0">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="mandatoryText" colspan="8">
                                        <span>
                                            <asp:ValidationSummary ID="vsumGroups" runat="server" SkinID="Mandatory" ForeColor="Red" />
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="mandatoryText">
                                        <asp:Label ID="lblStatusMsg" runat="server" Font-Bold="true" SkinID="Mandatory" ForeColor="Red"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>

            </td>

        </tr>
        <tr>
            <td class="box_header" style="width: 100%">
                <table cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td style="width: 1%;"></td>
                        <td style="width: 80%;">
                            <asp:Label ID="lblRandomizationDetails" SkinID="DashboardText" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td>
                <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                    <tr>
                        <td style="width: 1%;"></td>
                        <td style="width: 10%;" align="left">
                            <asp:Label ID="lblRandomNumber" runat="server" SkinID="FieldText"></asp:Label>
                        </td>

                        <td style="width: 80%; height: 20px;" align="left" class="tdnowrap">
                            <asp:TextBox ID="txtRandomNumber" runat="server" Width="208px" MaxLength="10" onkeypress="return onlyNos(event,this);"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                    <tr>
                        <td style="width: 1%">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 10%" align="left" class="PageText">
                            <asp:Label ID="lblRandomMethod" runat="server" SkinID="FieldText"></asp:Label>
                        </td>

                        <td style="width: 80%" align="left">
                            <asp:DropDownList runat="server" ID="ddlRandomMethod">
                                <asp:ListItem Selected="True" Value="Simple"></asp:ListItem>
                                <asp:ListItem Value="Block"></asp:ListItem>
                                <asp:ListItem Value="Stratified"></asp:ListItem>
                            </asp:DropDownList>
                        </td>

                    </tr>

                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                    <tr>
                        <td style="width: 1%">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 10%" align="left" class="PageText">
                            <asp:Label ID="lblPermutationType" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 80%" align="left">
                            <asp:DropDownList runat="server" ID="ddlPermutationtype">
                                <asp:ListItem Selected="True" Value="Balanced"></asp:ListItem>
                                <asp:ListItem Value="Random"></asp:ListItem>
                            </asp:DropDownList>
                        </td>

                    </tr>

                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 100%" cellpadding="3" cellspacing="0" border="0">
                    <tr>
                        <td style="width: 1%">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 10%" align="left" class="PageText">
                            <asp:Label ID="lblContainerAlocation" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 80%;" align="left" class="tdnowrap">
                            <asp:RadioButtonList ID="radContainerAlocation" runat="server" RepeatDirection="Horizontal" SkinID="RadioButtonList">
                                <asp:ListItem Value="Yes"></asp:ListItem>
                                <asp:ListItem Value="No" Selected="True"></asp:ListItem>
                            </asp:RadioButtonList>

                        </td>

                    </tr>

                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 100%" cellpadding="3" cellspacing="1" border="0">
                    <tr>
                        <td style="width: 1%">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 10%" align="left">
                            <asp:Label ID="lblTreatement" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 80%" align="left">
                            <table>
                                <tr>
                                    <td>
                                        <asp:GridView ID="dbgGridTreatment" runat="server" SkinID="RegularGridView" Width="40%"
                                            ShowHeaderWhenEmpty="True" OnRowDataBound="dbgGridTreatment_RowDataBound" Style="margin-left: 0px">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtname" runat="server"></asp:TextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="15%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtitemWeightage" onkeypress="return onlyNos(event,this);" MaxLength="4" runat="server"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtcapsulespervisit" onkeypress="return onlyNos(event,this);" MaxLength="4" runat="server"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtcapsulesineachcontainer" onkeypress="return onlyNos(event,this);" MaxLength="4" runat="server"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                    <td>
                                        <asp:Button ID="btnAdd" runat="server" OnClientClick="return AddRow()" />
                                    </td>
                                    <td>
                                        <asp:Button ID="btnRemove" runat="server" Style="display: none;" OnClientClick="return RemoveRow()" />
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
                <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                    <tr>
                        <td style="width: 1%;"></td>
                        <td style="width: 10%;" align="left">
                            <asp:Label ID="lblnoofsub" runat="server" SkinID="FieldText"></asp:Label>
                        </td>

                        <td style="width: 80%; height: 20px;" align="left" class="tdnowrap">
                            <asp:TextBox ID="txtNoOfSub" runat="server" Width="208px" onkeypress="return onlyNos(event,this);" MaxLength="10"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="pnlimbalance" runat="server" Visible="false">

                    <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                        <tr>
                            <td style="width: 1%;"></td>
                            <td style="width: 10%;" align="left">
                                <asp:Label ID="lblimbalance" runat="server" SkinID="FieldText"></asp:Label>
                            </td>

                            <td style="width: 80%; height: 20px;" align="left" class="tdnowrap">
                                <asp:TextBox ID="txtimbalance" runat="server" Width="208px" onkeypress="return onlyNos(event,this);" MaxLength="50"></asp:TextBox>
                            </td>
                        </tr>
                    </table>

                </asp:Panel>
            </td>
        </tr>
        <tr>

            <td>
                <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                    <tr>
                        <td style="width: 1%;"></td>
                        <td style="width: 10%;" align="left">
                            <asp:Label ID="lbltrCode" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 80%; height: 20px;" align="left" class="tdnowrap">
                            <asp:TextBox ID="txttrCode" runat="server" Width="208px" MaxLength="100"></asp:TextBox>
                        </td>
                        <%-- <td style="width: 2%; height: 20px;" align="left" class="tdnowrap">
                            <asp:Label ID="lblPrefix" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 7%; height: 20px;" align="left" class="tdnowrap">
                            <asp:TextBox ID="txtprefix" runat="server" Width="75px" MaxLength="20"></asp:TextBox>
                        </td>
                        <td style="width: 1%; height: 20px;" align="left" class="tdnowrap">
                            <asp:Label ID="lblsuffix" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 70%; height: 20px;" align="left" class="tdnowrap">
                            <asp:TextBox ID="txtsuffix" runat="server" Width="75px" MaxLength="5"></asp:TextBox>
                        </td>--%>
                    </tr>
                </table>
            </td>

        </tr>
        <tr id="trpnlblck" runat="server" style="display: none;">

            <td>
                <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                    <tr>
                        <td style="width: 1%;"></td>

                        <td style="width: 10%;" align="left">
                            <asp:Label ID="lblBlkSize" runat="server" SkinID="FieldText"></asp:Label>
                        </td>

                        <td style="width: 80%; height: 20px;" align="left" class="tdnowrap">
                            <asp:TextBox ID="txtBlkSize" runat="server" Width="208px" MaxLength="4" onkeypress="return onlyNos(event,this);"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td>
                <asp:Panel ID="pnlSubGroup" runat="server" Visible="true">
                    <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                        <tr>
                            <td style="width: 1%;"></td>
                            <td style="width: 10%;" colspan="1" align="left">
                                <%--<asp:Label ID="lblsite" runat="server" SkinID="FieldText"></asp:Label>--%>
                                <asp:Label ID="lblSubGroupFactor" runat="server" Text="SubGroup Factor" SkinID="FieldText"></asp:Label>
                            </td>

                            <td style="width: 80%; height: 15px;" align="left">
                                <%--<asp:CheckBox ID="chksite" runat="server" OnCheckedChanged="cmd_chksiteCheckedChange" AutoPostBack="true" />--%>
                                <asp:DropDownList ID="ddlSubGroupFactor" runat="server" OnSelectedIndexChanged="ddlSubGroupFactor_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Selected="True" Value="0" Text=""></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Site"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Field"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <asp:Panel ID="pnlSiteList" runat="server" Style="display: none;">
                    <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                        <tr>
                            <td style="width: 1%;"></td>
                            <td style="width: 10%;" colspan="1" align="left"></td>

                            <td style="width: 80%; height: 15px;" align="left">
                                <div style="height: 150px; width: 450px; overflow: auto;">
                                    <asp:GridView ID="dbgGridSite" runat="server" SkinID="RegularGridView" Width="100%" OnRowDataBound="dbgGridSite_RowDataBound"
                                        ShowHeaderWhenEmpty="True">
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSite" runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle Width="70%" HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:TemplateField Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSiteID" runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtsubsite" onkeypress="return onlyNos(event,this);" MaxLength="4" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                                <HeaderStyle Width="30%" HorizontalAlign="Center" />
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel ID="pnlFieldList" runat="server" Style="display: none;">
                    <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                        <tr style="width: 100%;">
                            <td style="width: 1%;"></td>
                            <td style="width: 10%;" colspan="1" align="left" valign="top">
                                <asp:Label ID="lblSGFFieldName" runat="server" Text="Field Name" SkinID="FieldText"></asp:Label></td>

                            <td style="width: 80%; height: 150px;" align="left">
                                <asp:DropDownList ID="ddlFieldList" Width="208px" runat="server" OnSelectedIndexChanged="ddlFieldList_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                <br />
                                <br />
                                <div style="height: 150px; width: 650px; overflow: auto;">
                                    <asp:GridView ID="dbgGridField" runat="server" SkinID="RegularGridView" Width="100%" OnRowDataBound="dbgGridField_RowDataBound"
                                        ShowHeaderWhenEmpty="True">
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFieldName" runat="server"></asp:Label>
                                                    <asp:HiddenField ID="hinhCodeValue" runat="server" />
                                                </ItemTemplate>
                                                <HeaderStyle Width="70%" HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtsubfield" onkeypress="return onlyNos(event,this);" MaxLength="4" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                                <HeaderStyle Width="30%" HorizontalAlign="Center" />
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr id="trpnlSubGrpType" runat="server" style="display: none;">
            <td>
                <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                    <tr>
                        <td style="width: 1%">
                            <span class="mandatory">*</span>
                        </td>
                        <td style="width: 7.5%" align="left">
                            <asp:Label ID="lblsubgrp" Text="Sub-group type" runat="server" SkinID="FieldText"></asp:Label>
                        </td>

                        <td style="width: 60%" align="left">
                            <asp:DropDownList runat="server" ID="ddlsubgrp" AutoPostBack="true">
                                <asp:ListItem Selected="True" Value="Group by Combination Depth"></asp:ListItem>
                            </asp:DropDownList>

                        </td>

                    </tr>

                </table>
            </td>
        </tr>
        <tr id="trpnlCombDepth" runat="server" style="display: none;">
            <td>
                <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                    <tr>
                        <td style="width: 1%;"></td>
                        <td style="width: 7.5%;" align="left">
                            <asp:Label ID="lblComDepth" Text="Combination Depth" runat="server" SkinID="FieldText"></asp:Label>
                        </td>

                        <td style="width: 60%; height: 20px;" align="left" class="tdnowrap">
                            <asp:TextBox ID="txtComDepth" runat="server" Width="208px" MaxLength="50"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trpnlSgDetails" runat="server" style="display: none;">
            <td>
                <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                    <tr>
                        <td style="width: 3.5%;"></td>
                        <td style="width: 12%;" align="left">
                            <asp:Label ID="lblsubgrpdetails" Text="Sub Group Details" runat="server" SkinID="FieldText"></asp:Label>
                        </td>

                        <td style="width: 1%; height: 20px;" align="left" class="tdnowrap">
                            <asp:Label ID="lblGetSection" runat="server" Text="Section" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 7%; height: 20px;" align="left" class="tdnowrap">
                            <asp:DropDownList runat="server" ID="ddlGetSection" OnSelectedIndexChanged="ddlGetSection_SelectedIndexChanged"
                                AutoPostBack="True">
                            </asp:DropDownList>
                        </td>
                        <td style="width: 2%; height: 20px;" align="left" class="tdnowrap">
                            <asp:Label ID="lblGetField" runat="server" Text="Field" SkinID="FieldText"></asp:Label>
                        </td>
                        <td style="width: 3%; height: 20px;" align="left" class="tdnowrap">
                            <asp:DropDownList runat="server" ID="ddlGetField"></asp:DropDownList>
                        </td>
                        <td style="width: 65%" align="left" class="PageText">
                            <asp:Button ID="btngridaddrow" runat="server" Text="Add Row" OnClientClick="return SubGrpAddValidation()" OnClick="cmdAddRow_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trdbgGridsubgroup" runat="server" style="display: none;">
            <td>
                <table width="100%" cellpadding="2" cellspacing="0">
                    <tr>
                        <td style="width: 1%;"></td>
                        <td style="width: 11%;" align="left"></td>
                        <td style="width: 80%;">
                            <table style="width: 100%" cellpadding="3" cellspacing="1" border="0">
                                <tr>
                                    <td style="width: 50%" align="left">
                                        <div style="height: 150px; width: 370px; overflow: auto;">
                                            <asp:GridView ID="dbgGridsubgroup" runat="server" SkinID="RegularGridView" Width="50%" OnRowDataBound="dbgGridsubgroup_RowDataBound"
                                                ShowHeaderWhenEmpty="True">
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSection" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="SectionID" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSectinID" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblField" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="FieldID" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFieldID" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodeName" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="CodeValue" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodeValue" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtWeightage" onkeypress="return onlyNos(event,this);" MaxLength="4" runat="server"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </td>
                                    <td style="width: 50%" align="left" class="PageText">
                                        <asp:Button ID="btngridremoverow" runat="server" Text="Remove Row" Style="display: none;" OnClientClick="return RemoveRow()" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>

            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <asp:Panel ID="pnlRndCriteria" runat="server" Visible="true">
                    <table cellpadding="3" cellspacing="0" border="0" style="width: 100%">
                        <tr>
                            <td style="width: 1%;"></td>
                            <td style="width: 10%;" align="left">
                                <asp:Label ID="lblcriteria" runat="server" Text="Randomization Criteria" SkinID="FieldText"></asp:Label>
                            </td>

                            <td style="width: 80%; height: 15px;" align="left">
                                <table cellpadding="0" cellspacing="1" border="0" style="width: 60%" class="table-border">
                                    <tr class="GridViewHeaderStyle">
                                        <td align="center">
                                            <asp:Label ID="lblcVisit" runat="server"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblcSection" runat="server"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblcField" runat="server"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblcValue" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left">
                                            <asp:DropDownList ID="ddlcVisit" Width="230px" runat="server" OnSelectedIndexChanged="ddlcVisit_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList ID="ddlcSection" Width="230px" OnSelectedIndexChanged="ddlcSection_SelectedIndexChanged" AutoPostBack="true" runat="server"></asp:DropDownList>
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList ID="ddlcField" Width="230px" runat="server" OnSelectedIndexChanged="ddlcField_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList ID="ddlcValue" Width="230px" runat="server"></asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>

        <tr align="left">
            <td>
                <table cellpadding="10" cellspacing="2" border="0">
                    <tr>
                        <td align="left">&nbsp;&nbsp;<asp:Button ID="cmdGenerate" Text="Generate Plan" OnClientClick="return validateTreatmentGrid()" runat="server" OnClick="cmdGeneretae_Click" />
                            <asp:Button ID="cmdCancel" runat="server" Text="Cancel" OnClick="cmdCancel_Click" CausesValidation="false" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hdnRowCount" runat="server" Value="2" />
    <asp:HiddenField ID="hinhEnterTrt" runat="server" />
    <asp:HiddenField ID="hinhEntTotSub" runat="server" />
    <asp:HiddenField ID="hinhNoSubSites" runat="server" />
    <asp:HiddenField ID="hinhSubSiteNo" runat="server" />
    <asp:HiddenField ID="hinhSiteGreater" runat="server" />
    <asp:HiddenField ID="hinhposint" runat="server" />
    <asp:HiddenField ID="hinhBlkSize" runat="server" />
    <asp:HiddenField ID="hinhblkMulTrt" runat="server" />
    <asp:HiddenField ID="hinhSubMulBlk" runat="server" />
    <asp:HiddenField ID="hinhSecFld" runat="server" />
    <asp:HiddenField ID="hinhCombDepth" runat="server" />
    <asp:HiddenField ID="hinhCombDepthWEightage" runat="server" />
    <asp:HiddenField ID="hinhCombDepthGreater" runat="server" />
    <asp:HiddenField ID="HinhFldCount" runat="server" />
    <asp:HiddenField ID="HinhSubCntLess" runat="server" />
    <asp:HiddenField ID="hinhNoSubField" runat="server" />
    <asp:HiddenField ID="hinhSubFieldNo" runat="server" />
    <asp:HiddenField ID="hinhFieldGreater" runat="server" />
    <asp:HiddenField ID="hinhFieldSelect" runat="server" />
</asp:Content>

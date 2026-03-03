function SubmitData(visitid, sectionid, mrpresent, mrtblname, mrsrtblname, ispaper, editrowid, mrfixed) {
    //Call validateform method
    if (document.getElementById("hinhHeaderSubmitStatus") != null) {
        if (document.getElementById("hinhHeaderSubmitStatus").value == "0") {
            alert('You must submit CRF Header, before submit CRF data');
            return false;
        }
    }
    var retval = true;
    parent.document.getElementById("hinhsaveflag").value = "1";
    var retval = eval("parent.validateForm" + sectionid)(parent.document.forms[0], visitid);
    if (retval == false) {
        return false;
    }
    if (mrpresent == 1) {
        try {
            var tbl = parent.document.getElementById(mrtblname);
            var mrsrdatafilled = CheckTableValues(mrsrtblname);

            if (mrsrdatafilled && editrowid == "" && mrfixed == 0) {
                AddRowMRSR(mrtblname, mrsrtblname, mrfixed);
            }

            var tblRows = tbl.rows.length;
            var totrowcount = (tblRows - 1) / 2;
            parent.document.getElementById("hdnExitChk").value = "0";
            parent.document.getElementById("hdnMRRowCount").value = totrowcount;

            if (editrowid != "") {
                SetMRValue(mrsrtblname, editrowid, false);
            }
            else {
                if (mrfixed == 1 && mrsrtblname != "") {
                    SetMRValue(mrsrtblname, 0, true);
                }
            }

            var tblElements = tbl.getElementsByTagName("*");
            for (var iter = 0; iter < tblElements.length; iter++) {
                tblElements[iter].disabled = false;
            }
        }

        catch (err) {
            alert(err);
            return false;
        }
    }
    return true;
}

function SavePreferences(strMsg) {
    alert(strMsg);
    return true;
}

function DeleteRow(tblid, mrsrtblid, crfobjectid, visitid, sectionid, btnID, reasonreq, message) {
    var rowstodelete = "";

    var elements = parent.document.getElementById(tblid).getElementsByTagName("input");
    for (var iter = 0; iter < elements.length; iter++) {
        var obj = elements[iter];
        if (obj == null)
            continue;

        if (obj.type == "checkbox" || obj.type == "hidden") {
            if (obj.id.indexOf("chkRowNo_") > -1) {
                if (obj.checked) {
                    var objid = obj.id;
                    var rowid = objid.substring(objid.lastIndexOf("_") + 1, objid.length);
                    rowstodelete += rowid + ",";
                }
            }
        }
    }

    if (rowstodelete == "") {
        ShowAlert(message);
        return false;
    }
    else {
        parent.document.getElementById("hdnExitChk").value = "0";
        parent.document.getElementById("hdnRowsToDelete").value = rowstodelete;
    }

    if (reasonreq == 1) {
        if (document.getElementById("hdnDelFlag").value == "" && document.getElementById("hdnDelReason").value == "") {
            ShowPopup(600, 300, "DeleteRow.aspx?CRFOBJECTID=" + crfobjectid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&BTNID=" + btnID);
            return false;
        }
        else
            return true;
    }
    else {
        document.getElementById("hdnDelFlag").value = "1";
        SubmitData(visitid, sectionid, 1, tblid, mrsrtblid, 0, "", 0);
        return true;
    }
}

function OpenChangeReasonPage(crfobjectid, visitid, sectionid, btnID, editrowid, mrtablename, mrsrtablename, mrfixed, sitetype) {
    if (document.getElementById("hdnChangeDataFlag").value == "" && document.getElementById("hdnChangeDataReason").value == "") {
        ShowPopup(600, 300, "ChangeData.aspx?CRFOBJECTID=" + crfobjectid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&BTNID=" + btnID + "&EDITROWID=" + editrowid + "&MRTABLENAME=" + mrtablename + "&MRSRTABLENAME=" + mrsrtablename + "&MRFIXED=" + mrfixed + "&SITETYPE=" + sitetype);
        return false;
    }
    else
        return true;
}

function OpenEsignPage(crfobjectid, visitid, sectionid, versionid, subjectid, secname, esigtype, esigstatus) {
    if (esigtype == "SECTION") {
        if (esigstatus == "Sign") {
            ShowPopup(600, 300, "Esignature.aspx?CRFOBJECTID=" + crfobjectid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ESIGTYPE=" + esigtype + "&ESIGSTATUS=" + esigstatus + "&SECTIONNAME=" + secname + "&VERSIONID=" + versionid + "&SUBJECTID=" + subjectid);
        }
        else {
            ShowPopup(600, 300, "RevokeEsignature.aspx?CRFOBJECTID=" + crfobjectid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ESIGTYPE=" + esigtype + "&ESIGSTATUS=" + esigstatus + "&SECTIONNAME=" + secname + "&VERSIONID=" + versionid + "&SUBJECTID=" + subjectid);
        }
    }
    else {
        ShowPopup(600, 300, "Esignature.aspx?CRFOBJECTID=" + crfobjectid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ESIGTYPE=" + esigtype + "&ESIGSTATUS=" + esigstatus + "&SECTIONNAME=" + secname + "&VERSIONID=" + versionid + "&SUBJECTID=" + subjectid);
    }
    return false;
}

function OpenPrintPage(crfobjectid, versionid, subjectid, initials, sitetype) {
    ShowPopup(800, 500, "CRFPrintOptions.aspx?CRFOBJECTID=" + crfobjectid + "&VERSIONID=" + versionid + "&SUBJECTID=" + subjectid + "&SUBJECTINITIAL=" + initials + "&SITETYPE=" + sitetype);
    return false;
}

function OpenSpecificPrintPage(crfobjectid, visitid, sectionid, versionid, subjectid, initials, sitetype) {
    ShowPopup(800, 500, "CRFSpecificPrint.aspx?CRFOBJECTID=" + crfobjectid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&VERSIONID=" + versionid + "&SUBJECTID=" + subjectid + "&SUBJECTINITIAL=" + initials + "&SITETYPE=" + sitetype);
    return false;
}

function OpenDeletePage(crfobjectid, visitid, sectionid, versionid, secname, siteid, deltype, sitetype) {
    if (deltype == "Delete") {
        var GlobalUpdateMessage = document.getElementById("hinhGlobalUpdateMessage").value;
        if (GlobalUpdateMessage != "") {
            alert(GlobalUpdateMessage);
            return false;
        }
    }
    ShowPopup(600, 300, "SubjectSectionDelete.aspx?CRFOBJECTID=" + crfobjectid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&VERSIONID=" + versionid + "&SECTIONNAME=" + secname + "&SITEID=" + siteid + "&TYPE=" + deltype + "&SITETYPE=" + sitetype);
    return false;
}

function EditRow(displayrowid, crfid, visitid, sectionid, rowid) {
    document.getElementById("hdnExitChk").value = "";
    var currpage = document.getElementById("hinhCurrentPage").value;
    document.location.href = "SectionCRF.aspx?CURRENTPAGE=" + currpage + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&EDITROWID=" + rowid + "|" + displayrowid;
}

function MoveHeader() {

}

function SearchData(tblID, message) {
    var flag = false;
    try {
        var tbl = document.getElementById(tblID);
        if (tbl) {
            var ele = tbl.rows[0].getElementsByTagName("input");
            for (var iter = 0; iter < ele.length; iter++) {
                if (ele[iter].type == "text")
                    if (ele[iter].value.trim() != "")
                        flag = true;
            }
        }
        if (flag == false) {
            ShowAlert(message);
        }
        return flag;
    }
    catch (err) {
        return false;
    }
}

function ResetSearch(tblID) {
    var tbl = document.getElementById(tblID);
    if (tbl) {
        var ele = tbl.rows[0].getElementsByTagName("input");
        for (var iter = 0; iter < ele.length; iter++) {
            if (ele[iter].type == "text")
                ele[iter].value = "";
        }
    }
    return false;
}

function CloseSpan(fldid) {
    var spnIcons = parent.document.getElementsByTagName("span");
    if (spnIcons.length > 0) {
        for (var indx = 0; indx < spnIcons.length; indx++) {
            if (spnIcons[indx]) {
                if (spnIcons[indx].id.indexOf("spanIcons") > -1 &&
                    spnIcons[indx].id != fldid) {
                    spnIcons[indx].style.display = "none";
                }
                if (spnIcons[indx].id.indexOf("spanMREIcons") > -1 &&
                                    spnIcons[indx].id != fldid) {
                    spnIcons[indx].style.display = "none";
                }
            }
        }
    }
}

//SRE properties
function ShowSREFieldProperties(pageno, crfid, visitid, sectionid, fieldid, fieldname) {
    var spnIconID = "spanIcons" + fieldid;
    CloseSpan(spnIconID);
    if (document.getElementById(spnIconID).style.display == "block") {
        document.getElementById(spnIconID).style.display = "none";
    }
    else
        document.getElementById(spnIconID).style.display = "block";

    //Default Show Missing Data 
    ShowSREProperty(pageno, crfid, visitid, sectionid, fieldid, fieldname);
}

function ShowSREProperty(pageno, crfid, visitid, sectionid, fieldid, fieldname) {

    switch (pageno) {
        case 1:
            ShowProperty(fieldid, 500, 300, "RaiseManualQuery.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid + "&MRROWID=0", "");
            break;
        case 2:
            var strHeader;
            strHeader = "SECTION";
            if (document.forms[0].id == "frmCRFHeader")
                strHeader = "HEADER";
            ShowProperty(fieldid, 600, 250, "ChangeDataWithoutQry.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid + "&FROMPAGE=" + strHeader, "");
            break;
        case 3:
            var sourcefieldid;
            var spnIconID = "spanIcons" + fieldid;
            sourcefieldid = fieldname + "" + sectionid + "" + visitid;
            if (document.getElementById(sourcefieldid) != null) {
                if (document.getElementById(sourcefieldid).disabled == true) {
                    alert("Cannot select missing data for disabled fields");
                    parent.document.getElementById(spnIconID).style.display = "none";
                    break;
                }
            }
            var missingFldID = "MissingData_" + fieldname + sectionid + visitid;
            var missingFldReasonID = "MissingReason_" + fieldname + sectionid + visitid;
            ShowProperty(fieldid, 500, 175, "../CRF/MissingData.aspx?FROMPAGE=SRE&MISSINGFLDID=" + missingFldID + "&MISSINGFLDREASONID=" + missingFldReasonID + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid, "");
            break;
        case 4:
            var strHeader;
            strHeader = "SECTION";
            if (document.forms[0].id == "frmCRFHeader")
                strHeader = "HEADER";
            ShowProperty(fieldid, 750, 500, "../GlobalUpdate/GlobalUpdate.aspx?PAGETYPE=SRE&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid + "&FROMPAGE=" + strHeader, "");
            break;
        case 5:
            ShowProperty(fieldid, 600, 200, "../NotesAttachments/Notes.aspx?FROMPAGE=FIELD&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid + "&ROWID=0", "");
            break;
        case 6:
            ShowProperty(fieldid, 600, 200, "../NotesAttachments/Attachments.aspx?FROMPAGE=FIELD&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid + "&ROWID=0", "");
            break;
        case 7:
            ShowProperty(fieldid, 600, 200, "../LockUnlock/LockUnlock.aspx?FROMPAGE=FIELD&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid + "&ROWID=0", "");
            break;
        case 8:
            ShowProperty(fieldid, 600, 200, "MonitorUnMonitor.aspx?FROMPAGE=FIELD&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid + "&ROWID=0", "");
            break;
        case 9:
            ShowProperty(fieldid, 750, 300, "FieldAuditTrail.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid + "&MRROWID=0", "");
            break;
        case 9:
            ShowProperty(fieldid, 750, 300, "FieldAuditTrail.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid + "&MRROWID=0", "");
            break;
    }
}

function ShowFieldHelp(fieldid, rowid, hlpfilename) {
    ShowProperty(fieldid, 750, 300, "../ViewFile.aspx?FROMPAGE=CRF&FilePath=" + hlpfilename, rowid);
}


function ShowProperty(fieldid, width, height, url, rowid) {
    var ifrmID = "";

    if (rowid != "" && fieldid == "")
        ifrmID = "IFRM_" + rowid;

    if (fieldid != "" && rowid != "")
        ifrmID = "IFRM" + fieldid + "_" + rowid;

    if (fieldid != "" && rowid == "")
        ifrmID = "IFRM" + fieldid;

    document.getElementById(ifrmID).src = url;
}

//MRE Properties
function ShowMRERowProperties(obj, tblid, crfid, visitid, sectionid, rowid, disprowid) {
    var spnIconID = "spanMREIcons_Row_" + rowid;
    CloseSpan(spnIconID);
    var columnids = GetSelectedColumns(tblid);
    if (columnids != "") {
        document.getElementById("colprop_" + rowid).style.visibility = "visible";
        document.getElementById("rowprop_" + rowid).style.visibility = "hidden";
    }
    else {
        document.getElementById("colprop_" + rowid).style.visibility = "hidden";
        document.getElementById("rowprop_" + rowid).style.visibility = "visible";
    }

    if (document.getElementById(spnIconID).style.display == "block") {
        document.getElementById(spnIconID).style.display = "none";
    }
    else
        document.getElementById(spnIconID).style.display = "block";

    ShowMREProperty(5, crfid, visitid, sectionid, obj, tblid, disprowid);

    return false;
}

function GetSelectedColumns(tblid) {
    var tbl = document.getElementById(tblid);
    var tblrowele = tbl.rows[0].getElementsByTagName("input");
    var columnids = "";
    for (var iter = 0; iter < tblrowele.length; iter++) {
        if (tblrowele[iter].type == "checkbox") {
            if (tblrowele[iter].id.indexOf("cbSelect") > -1)
                if (tblrowele[iter].checked) {
                    var objid = tblrowele[iter].id;
                    var colid = objid.substring(objid.lastIndexOf("_") + 1, objid.length);
                    columnids = columnids + colid + ",";
                }
        }
    }
    return columnids;
}

function ShowMREProperty(pageno, crfid, visitid, sectionid, obj, tblid, disprowid) {
    var imgid = obj.id;
    var rowid = imgid.substring(imgid.lastIndexOf("_") + 1, imgid.length);

    var columnids = GetSelectedColumns(tblid);
    if (columnids != "")
        columnids = columnids.substr(0, columnids.length - 1);

    if (pageno == 1 || pageno == 2 || pageno == 4 || pageno == 9) {
        if (columnids == "") {
            ShowAlert("Please select a field");
            return false;
        }
    }
    else {
        if (columnids != "") {
            ShowAlert("Please un-select fields to enable row properties");
            return false;
        }
    }
    switch (pageno) {
        case 1:
            ShowProperty("", 500, 300, "RaiseManualQuery.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnids + "&MRROWID=" + rowid, rowid);
            break;
        case 2:
            ShowProperty("", 600, 200, "ChangeDataWithoutQry.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnids + "&MRROWID=" + rowid, rowid);
            break;
        case 3:
            var missingFldID = "MRMissingData_Row_" + rowid;
            var missingFldReasonID = "MRMissingReason_Row_" + rowid;
            ShowPopup("", 500, 175, "../CRF/MissingData.aspx?FROMPAGE=MRE&MISSINGFLDID=" + missingFldID + "&MISSINGFLDREASONID=" + missingFldReasonID + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ROWID=" + rowid, rowid);
            break;
        case 4:
            ShowProperty("", 750, 500, "../GlobalUpdate/GlobalUpdate.aspx?PAGETYPE=MRE&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnids + "&ROWID=" + rowid + "&DISPROWID=" + disprowid, rowid);
            break;
        case 5:
            ShowProperty("", 600, 200, "../NotesAttachments/Notes.aspx?FROMPAGE=ROW&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ROWID=" + rowid, rowid);
            break;
        case 6:
            ShowProperty("", 600, 200, "../NotesAttachments/Attachments.aspx?FROMPAGE=ROW&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ROWID=" + rowid, rowid);
            break;
        case 7:
            ShowProperty("", 600, 200, "../LockUnlock/LockUnlock.aspx?FROMPAGE=ROW&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ROWID=" + rowid, rowid);
            break;
        case 8:
            ShowProperty("", 750, 300, "MonitorUnMonitor.aspx?FROMPAGE=ROW&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnids + "&ROWID=" + rowid, rowid);
            break;
        case 9:
            ShowProperty("", 750, 300, "FieldAuditTrail.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnids + "&MRROWID=" + rowid, rowid);
            break;
    }
}

//MRESRE Properties
function ShowMRESRERowProperties(pageno, crfid, visitid, sectionid, columnid, columnname, rowid, disprowid) {
    var spnIconID = "spanMRESREIcons_Col_" + columnid + "_Row_" + rowid;
    CloseSpan(spnIconID);

    if (document.getElementById(spnIconID).style.display == "block") {
        document.getElementById(spnIconID).style.display = "none";
    }
    else
        document.getElementById(spnIconID).style.display = "block";

    //Default Show Help
    ShowMRESREProperty(pageno, crfid, visitid, sectionid, rowid, columnid, columnname, disprowid);

    return false;
}

function ShowMRESREProperty(pageno, crfid, visitid, sectionid, rowid, columnid, columnname, disprowid) {

    switch (pageno) {
        case 1:
            ShowProperty(columnid, 500, 300, "RaiseManualQuery.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnid + "&MRROWID=" + rowid, rowid);
            break;
        case 2:
            ShowProperty(columnid, 600, 200, "ChangeDataWithoutQry.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnid + "&MRROWID=" + rowid, rowid);
            break;
        case 3:
            var sourcefieldid;
            var spnIconID = "spanMRESREIcons_Col_" + columnid + "_Row_" + rowid;
            sourcefieldid = "MRSR_" + columnname + "_" + columnid + "_" + visitid + "_" + sectionid + "_" + rowid;
            if (document.getElementById(sourcefieldid).disabled == true) {
                alert("Cannot select missing data for disabled fields");
                parent.document.getElementById(spnIconID).style.display = "none";
                break;
            }
            var missingFldID = "MRSRMissingData_Col_" + columnid;
            var missingFldReasonID = "MRSRMissingReason_Col_" + columnid;
            ShowPopup(columnid, 500, 175, "../CRF/MissingData.aspx?FROMPAGE=MRE&MISSINGFLDID=" + missingFldID + "&MISSINGFLDREASONID=" + missingFldReasonID + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ROWID=" + rowid + "&COLUMNID=" + columnid, rowid);
            break;
        case 4:
            ShowProperty(columnid, 750, 500, "../GlobalUpdate/GlobalUpdate.aspx?PAGETYPE=MRESRE&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnid + "&ROWID=" + rowid + "&DISPROWID=" + disprowid, rowid);
            break;
        case 5:
            ShowProperty(columnid, 600, 200, "../NotesAttachments/Notes.aspx?FROMPAGE=FIELD&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnid + "&ROWID=" + rowid, rowid);
            break;
        case 6:
            ShowProperty(columnid, 600, 200, "../NotesAttachments/Attachments.aspx?FROMPAGE=FIELD&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnid + "&ROWID=" + rowid, rowid);
            break;
        case 7:
            ShowProperty(columnid, 600, 200, "../LockUnlock/LockUnlock.aspx?FROMPAGE=FIELD&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnid + "&ROWID=" + rowid, rowid);
            break;
        case 8:
            ShowProperty(columnid, 750, 300, "MonitorUnmonitor.aspx?FROMPAGE=FIELD&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnid + "&ROWID=" + rowid, rowid);
            break;
        case 9:
            ShowProperty(columnid, 750, 300, "FieldAuditTrail.aspx?FROMPAGE=FIELD&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnid + "&MRROWID=" + rowid, rowid);
            break;
    }
}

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
        sDateString = oDateFormat['FullYear'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['Date'];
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

function AutoFillReason(cboID, txtID) {
    var cbo = document.getElementById(cboID);
    var txt = document.getElementById(txtID);
    if (cbo.selectedIndex == 0)
        txt.value = "";
    else
        txt.value = cbo.options[cbo.selectedIndex].value;
}

function AddRowMR(tblID) {
    try {
        var tbl = document.getElementById(tblID);
        var tbod = tbl.rows[0].parentNode;
        var firstRow = tbl.rows[1];
        var secondRow = tbl.rows[2];
        var rowcount = parseInt(document.getElementById("RowCount").value);
        if (rowcount > 1000) {
            alert("Cannot add more than 1000 rows");
            return false;
        }
        var totrowcount = parseInt(document.getElementById("TotalRowCount").value);

        //Blank with defined series condition
        if (totrowcount == 0 && rowcount > 0) {
            totrowcount = rowcount;
        }

        var disprownum = rowcount + 1;
        var newrownum = totrowcount + 1;
        var newrow = firstRow.cloneNode(true);
        var proprow = secondRow.cloneNode(true);

        ResetCtrlIDs(newrow, newrownum, disprownum, 1);

        ResetCtrlIDs(proprow, newrownum, disprownum, 1);

        var rowEle = newrow.getElementsByTagName("td");
        for (var iter = 0; iter < rowEle.length; iter++) {
            rowEle[iter].style.backgroundColor = "transparent";
        }

        tbod.appendChild(newrow);
        tbod.appendChild(proprow);
        document.getElementById("RowCount").value = disprownum;
        document.getElementById("TotalRowCount").value = newrownum;
        document.getElementById("hdnExitChk").value = "1";
        return false;
    }
    catch (err) {
        return false;
    }
}

function AddRowMRSR(tblIDMR, tblIDMRSR, mrfixed) {
    try {
        var rowcount = parseInt(document.getElementById("RowCount").value);
        if (rowcount > 1000) {
            alert("Cannot add more than 1000 rows");
            return false;
        }
        var submittedrowcount = parseInt(document.getElementById("SubmittedRowCount").value);
        var addflag = document.getElementById("AddFlag").value;
        if ((rowcount != 1 && submittedrowcount == 0) ||
             (submittedrowcount > 0) ||
             (rowcount == 1 && addflag != "")
           ) {

            AddRowMR(tblIDMR);
        }
        var newrownum = parseInt(document.getElementById("RowCount").value);
        SetMRValue(tblIDMRSR, newrownum, false);
        ResetTableValues(tblIDMRSR);
        SetNextRowNo(newrownum);
        document.getElementById("TotalRowCount").value = newrownum;
        document.getElementById("AddFlag").value = "1";
        return false;
    }
    catch (err) {
        alert(err);
        return false;
    }
}

function SetMRValue(tblID, currentRowNum, mrfixed) {
    var tblElements = parent.document.getElementById(tblID).getElementsByTagName("input");
    for (var iter = 0; iter < tblElements.length; iter++) {
        if (tblElements[iter]) {
            var mrSRctrl = tblElements[iter];
            if (mrSRctrl.id.indexOf("MRSR_") == 0) {
                var mrctrl = mrSRctrl.id.replace("MRSR_", "MR_");

                if (mrfixed == false) {
                    mrctrl = mrctrl.slice(0, mrctrl.lastIndexOf("_")) + "_" + currentRowNum;
                }

                mrctrl = parent.document.getElementById(mrctrl);
                switch (mrctrl.type) {
                    case "text": mrctrl.value = mrSRctrl.value;
                        break;

                    case "checkbox": mrctrl.checked = mrSRctrl.checked;
                        break;

                    case "radio":
                        mrctrl = parent.document.getElementsByName(mrctrl.name);
                        mrSRctrl = parent.document.getElementsByName(mrSRctrl.name);
                        for (var radioIter = 0; radioIter < mrctrl.length; radioIter++) {
                            mrctrl[radioIter].checked = mrSRctrl[radioIter].checked;
                        }
                        break;
                }

            }
        }
    }

    tblElements = parent.document.getElementById(tblID).getElementsByTagName("select");
    for (var iter = 0; iter < tblElements.length; iter++) {
        if (tblElements[iter]) {
            var mrSRctrl = tblElements[iter];
            if (mrSRctrl.id.indexOf("MRSR_") == 0) {
                var mrctrl = mrSRctrl.id.replace("MRSR_", "MR_");

                if (mrfixed == false) {
                    mrctrl = mrctrl.slice(0, mrctrl.lastIndexOf("_")) + "_" + currentRowNum;
                }

                mrctrl = parent.document.getElementById(mrctrl);
                mrctrl.selectedIndex = mrSRctrl.selectedIndex;
            }
        }
    }
}

function SetNextRowNo(currentRowNum) {
    document.getElementById("rownum").innerText = currentRowNum + 1;
}

function ResetCtrlIDs(newRow, currentRowNum, disprownum, addflag) {

    var rowElements = newRow.getElementsByTagName("*");
    var newDatectrlID;
    for (var iter = 0; iter < rowElements.length; iter++) {
        var ctrl = rowElements[iter];
        if (!ctrl) continue;
        if (ctrl.type == "text" || ctrl.type == "checkbox" || ctrl.type == "select-one" || ctrl.type == "radio" || ctrl.type == "hidden") {
            var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + currentRowNum;

            if (ctrl.type == "text") {
                newDatectrlID = newctrlID;
            }
            ctrl.removeAttribute("id");
            ctrl.setAttribute("id", newctrlID);
            ctrl.removeAttribute("name");
            ctrl.setAttribute("name", newctrlID);

            if (newctrlID.toUpperCase() == "TXTROWNO" + "_" + currentRowNum) {
                ctrl.value = disprownum;
                continue;
            }
            if (newctrlID.toUpperCase() == "SELCHK" + "_" + currentRowNum) {
                ctrl.checked = false;
                continue;
            }

            if (addflag == 1) {
                ResetCtrl(ctrl);
            }
        }

        if (ctrl.src != null) {
            var imgsrc = ctrl.src;
            if (imgsrc.indexOf("Images/cal.png") > -1) {
                var ctrlFn = ctrl.getAttribute("OnMouseOver");
                var arrctrlFn;
                arrctrlFn = ctrlFn.split(",");
                //var newFn = arrctrlFn[0] + ",'" + newDatectrlID + "'," + arrctrlFn[2] + "," + arrctrlFn[3] + "," + arrctrlFn[4];
                var newFn;
                newFn = arrctrlFn[0] + ",'" + newDatectrlID + "',";
                for (Fnloop = 2; Fnloop < arrctrlFn.length - 1; Fnloop++) {
                    newFn = newFn + arrctrlFn[Fnloop] + ",";
                }
                newFn = newFn + arrctrlFn[arrctrlFn.length - 1];
                ctrl.removeAttribute("OnMouseOver");
                ctrl.setAttribute("OnMouseOver", newFn);
            }
        }
        if (ctrl.type == "button") {
            ctrl.style.visibility = "hidden";
        }
    }

    rowElements = newRow.getElementsByTagName("img");
    for (var iter = 0; iter < rowElements.length; iter++) {
        var ctrl = rowElements[iter];
        var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + currentRowNum;

        if (newctrlID != "") {
            ctrl.removeAttribute("id");
            ctrl.setAttribute("id", newctrlID);

            ctrl.removeAttribute("name");
            ctrl.setAttribute("name", newctrlID);
        }

        if (newctrlID.toUpperCase() == "IMGMRMISSINGDATA_ROW_" + currentRowNum)
            ctrl.style.visibility = "hidden";
    }

    rowElements = newRow.getElementsByTagName("a");
    for (var iter = 0; iter < rowElements.length; iter++) {      
        var ctrl = rowElements[iter];
        var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + currentRowNum;

        if (newctrlID != "") {
            ctrl.removeAttribute("id");
            ctrl.setAttribute("id", newctrlID);

            ctrl.removeAttribute("name");
            ctrl.setAttribute("name", newctrlID);
        }
        var ctrlFn1 = ctrl.getAttribute("OnClick");
        var arrctrlFn1;
        arrctrlFn1 = ctrlFn1.split(",");
        //var newFn1 = arrctrlFn1[0] + "," + arrctrlFn1[1] + "," + arrctrlFn1[2] + "," + arrctrlFn1[3] + "," + arrctrlFn1[4] + ",'" + currentRowNum + "'," + arrctrlFn1[6];
        var newFn1;
        newFn1 = arrctrlFn1[0] + "," + arrctrlFn1[1] + ",";
        for (Fnloop = 2; Fnloop < arrctrlFn1.length - 1; Fnloop++) {
            newFn1 = newFn1 + arrctrlFn1[Fnloop] + ",";
        }
        newFn1 = newFn1 + arrctrlFn1[arrctrlFn1.length - 1];
        ctrl.removeAttribute("onclick");
        ctrl.setAttribute("onclick", newFn1);
    }
    rowElements = newRow.getElementsByTagName("span");
    for (var iter = 0; iter < rowElements.length; iter++) {
        var ctrl = rowElements[iter];
        var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + currentRowNum;

        if (newctrlID != "") {
            ctrl.removeAttribute("id");
            ctrl.setAttribute("id", newctrlID);

            ctrl.removeAttribute("name");
            ctrl.setAttribute("name", newctrlID);
        }
    }

    //new table 
    rowElements = newRow.getElementsByTagName("table");
    for (var iter = 0; iter < rowElements.length; iter++) {
        var ctrl = rowElements[iter];
        var ctrlid = ctrl.id;
        if (ctrlid.indexOf("colprop") > -1) {
            var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + currentRowNum;

            if (newctrlID != "") {
                ctrl.removeAttribute("id");
                ctrl.setAttribute("id", newctrlID);

                ctrl.removeAttribute("name");
                ctrl.setAttribute("name", newctrlID);
            }
        }
        if (ctrlid.indexOf("rowprop") > -1) {
            var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + currentRowNum;

            if (newctrlID != "") {
                ctrl.removeAttribute("id");
                ctrl.setAttribute("id", newctrlID);

                ctrl.removeAttribute("name");
                ctrl.setAttribute("name", newctrlID);
            }
        }
    }


    //new iframe 
    rowElements = newRow.getElementsByTagName("iframe");
    for (var iter = 0; iter < rowElements.length; iter++) {
        var ctrl = rowElements[iter];
        var ctrlid = ctrl.id;
        if (ctrlid.indexOf("IFRM_") > -1) {
            var newctrlID = ctrl.id.slice(0, ctrl.id.lastIndexOf("_")) + "_" + currentRowNum;

            if (newctrlID != "") {
                ctrl.removeAttribute("id");
                ctrl.setAttribute("id", newctrlID);
                ctrl.removeAttribute("name");
                ctrl.setAttribute("name", newctrlID);
            }
        }     
    }

}

function ResetCtrl(ctrl) {
    var ctrlid;
    var defaultValue;
    defaultValue = "";
    ctrlid = ctrl.id;
    if (ctrlid != "") {
        if (objarrFields != null) {
            for (var i = 0; i < objarrFields.length; i++) {
                if (ctrlid.indexOf(objarrFields[i]) != -1) {
                    defaultValue = objarrFieldsValue[i];
                }
            }
        }
    }
    switch (ctrl.type) {
        case "text": ctrl.value = "";
            if (defaultValue != "")
                ctrl.value = defaultValue;
            break;

        case "checkbox": ctrl.checked = false;
            if (defaultValue == "0")
                ctrl.checked = true;
            break;

        case "radio":
            var radioEle = document.getElementsByName(ctrl.name);
            for (var cIter = 0; cIter < radioEle.length; cIter++)
                radioEle[cIter].checked = false;
            if (defaultValue != "") {
                var indextoSetdefaultvalue;
                indextoSetdefaultvalue = parseInt(defaultValue) - 1;
                for (var cIter = 0; cIter < radioEle.length; cIter++) {
                    if (cIter == indextoSetdefaultvalue) {
                        radioEle[cIter].checked = true;
                    }
                    else {
                        radioEle[cIter].checked = false;
                    }
                }
            }
            break;

        case "select-one": ctrl.selectedIndex = -1;
            if (defaultValue != "")
                ctrl.selectedIndex = defaultValue;
            break;

        case "hidden": ctrl.value = "";
            if (defaultValue != "")
                ctrl.value = defaultValue;
            break;
    }
}

function CheckCtrlValue(ctrl) {
    var retFlag = false;
    switch (ctrl.type) {
        case "text":
            if (ctrl.value != "")
                retFlag = true;
            break;

        case "checkbox":
            if (ctrl.checked == true)
                retFlag = true;
            break;

        case "radio":
            var radioEle = document.getElementsByName(ctrl.name);
            for (var cIter = 0; cIter < radioEle.length; cIter++) {
                if (radioEle[cIter].checked == true) {
                    retFlag = true;
                    break;
                }
            }
            break;

        case "select-one":
            if (ctrl.selectedIndex != -1 && ctrl.selectedIndex != 0)
                retFlag = true;
            break;

        case "hidden":
            if (ctrl.value != "")
                retFlag = true;
            break;
    }
    return retFlag;
}

//function CheckTableValues1(tblID) {
//    var tbl = parent.document.getElementById(tblID);
//   
//    var retval = false;
//    if (tbl != null) {
//        var tblElements = tbl.getElementsByTagName("*");
//        for (var iter = 0; iter < tblElements.length; iter++) {
//            if (CheckCtrlValue(tblElements[iter])) {
//                retval = true;
//                break;
//            }
//        }
//    }
//    return retval;
//}

function ResetTableValues(tblID) {
    var tbl = document.getElementById(tblID);
    var tblElements = tbl.getElementsByTagName("*");
    for (var iter = 0; iter < tblElements.length; iter++) {
        ResetCtrl(tblElements[iter]);
    }
    return false;
}

function CheckTableValues() {
    //To skip page unload event for save/submit
    if (parent.document.getElementById("hinhsaveflag").value != "1" || parent.document.getElementById("hinhmrsrtablename").value == "")
        return false;
    var flag = false;
    var tblID = parent.document.getElementById("hinhmrsrtablename").value;


    var tbl = parent.document.getElementById(tblID);
    var tblElements = tbl.getElementsByTagName("*");
    for (var iter = 0; iter < tblElements.length; iter++) {
        var retval = CheckCtrlValue(tblElements[iter]);
        if (retval == true) {
            parent.document.getElementById("hdnExitChk").value = "1";
            flag = true;
            break;
        }
    }
    return flag;
}

function ShowHideMRE(objMREID, objMRESREID, visitid) {
    var pnlMRE = document.getElementById(objMREID);
    var pnlMRESRE = document.getElementById(objMRESREID);
    var strmrfixed = document.getElementById("hinhmrtype").value;
    var strmrsrtblname = document.getElementById("hinhmrsrtablename").value;
    if (strmrfixed == 1 && strmrsrtblname != "") {
        SetMRValue(objMRESREID, 0, true);
    }
    if (pnlMRE.style.display == "block") {
        pnlMRE.style.display = "none";
        pnlMRESRE.style.display = "block";
    }
    else {
        pnlMRE.style.display = "block";
        pnlMRESRE.style.display = "none";
    }
    return false;
}

function confirmExit() {
    if (parent.document.getElementById("hdnChangeDataFlag").value != "Y") {
        CheckTableValues();
    }
    if (parent.document.getElementById("hdnExitChk"))
        if (parent.document.getElementById("hdnExitChk").value == "1")
            return "You have attempted to leave this page.  If you have made any changes to the fields without clicking the Save/Submit button, your changes will be lost.  Are you sure you want to exit this page?";
}


function CloseColumn(obj, tblID) {
    var objid = obj.id;
    var colid = objid.substring(objid.lastIndexOf("_") + 1, objid.length);
    document.getElementById("SPNHIDE_" + colid).style.display = "none";
    var tbl = document.getElementById(tblID);
    for (var iter = 1; iter < tbl.rows.length; iter++) {
        var spn = document.getElementById("SPNHIDE_" + iter + "_" + colid);
        if (spn)
            spn.style.display = "none";
    }
    document.getElementById("hinhHideCols").value = document.getElementById("hinhHideCols").value + colid + ",";
}

function ShowAllCols() {
    var tblname = document.getElementById("hinhmrtablename").value;
    var tbl = document.getElementById(tblname);
    var spanColl = tbl.getElementsByTagName("span");
    for (var iter = 0; iter < spanColl.length; iter++) {
        if (spanColl[iter].id.indexOf("SPNHIDE_") > -1) {
            spanColl[iter].style.display = "block";
        }
    }
    document.getElementById("hinhHideCols").value = "";
    return false;
}

function ShowAlert(message) {
    alert(message);
    return false;
}

function QueryConfirmationSubmitAlert(message, visitid, sectionid, mrpresent, mrtblname, mrsrtblname, ispaper, editrowid, mrfixed) {
    if (confirm(message)) {
        var retval = SubmitData(visitid, sectionid, mrpresent, mrtblname, mrsrtblname, ispaper, editrowid, mrfixed);
        return retval;
    }
    else
        return false;
}

function QueryConfirmationChangeAlert(message, crfobjectid, visitid, sectionid, btnID, editrowid, mrtablename, mrsrtablename, mrfixed, sitetype) {

    if (document.getElementById("hdnChangeDataFlag").value != "" && document.getElementById("hdnChangeDataReason").value != "") {
        OpenChangeReasonPage(crfobjectid, visitid, sectionid, btnID, editrowid, mrtablename, mrsrtablename, mrfixed, sitetype);
        return true;
    }
    if (confirm(message)) {
        var retval = OpenChangeReasonPage(crfobjectid, visitid, sectionid, btnID, editrowid, mrtablename, mrsrtablename, mrfixed, sitetype);
        return retval;
    }
    else
        return false;
}


function ShowQueryList(crfobjectid, visitid, secid, rowid, fieldid) {
    if (secid == "0") {
        parent.document.location.href = "../Queries/QueryList.aspx?FROMPAGE=CRF&CRFOBJECTID=" + crfobjectid + "&VISITID=" + visitid + "&SECTIONID=" + secid + "&MRROWID=" + rowid + "&FIELDID=" + fieldid;
        ClosePopup();
    }
    else {
        window.location.href = "../Queries/QueryList.aspx?FROMPAGE=CRF&CRFOBJECTID=" + crfobjectid + "&VISITID=" + visitid + "&SECTIONID=" + secid + "&MRROWID=" + rowid + "&FIELDID=" + fieldid;
    }
}


function DisableConditionalField(obj, flag) {
    obj = obj.getElementsByTagName('*');
    for (var i = 0; i < obj.length; i++) {
        if (obj[i]) {
            if (obj[i].type == "text" || obj[i].type == "radio" || obj[i].type == "checkbox" || obj[i].type == "select-one") {
                if (flag == 1)
                    obj[i].disabled = true;
                else
                    obj[i].style.display = "none";
                obj[i].style.backgroundColor = '#EFEFEF';
                ResetCtrl(obj[i]);
            }
        }
    }
}

function EnableConditionalField(obj, flag) {
    obj = obj.getElementsByTagName('*');
    for (var i = 0; i < obj.length; i++) {
        if (obj[i]) {
            if (obj[i].type == "text" || obj[i].type == "radio" || obj[i].type == "checkbox" || obj[i].type == "select-one") {
                if (flag == 1)
                    obj[i].disabled = false;
                else
                    obj[i].style.display = "";
                obj[i].style.backgroundColor = '#FFFFFF';
            }
        }
    }
}
var objarrFields;
var objarrFieldsValue;
function GetDefaultTableValues(lstrFieldInfo, lstrFieldValues) {
    parent.document.getElementById("hdnFieldInfo").value = lstrFieldInfo;
    parent.document.getElementById("hdnFieldValues").value = lstrFieldValues;
    var objFieldInfo;
    var objFieldValues;
    objFieldInfo = parent.document.getElementById("hdnFieldInfo").value;
    objFieldValues = parent.document.getElementById("hdnFieldValues").value;
    objarrFields = objFieldInfo.split("~^|$");
    objarrFieldsValue = objFieldValues.split("~^|$");
}
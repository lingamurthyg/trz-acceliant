var count = 1;
var str = "";
var FirstObject;
var FirstCheck = 0;
var clicked = false;
var arrMissingField = [];
var submitFlag = 0;
function ResetTabIndex(index) {
    var obj;
    if (index == 1) {
        obj = parent.document.forms[0].elements;
    }
    else if (index == 2) {
        var tblname = document.getElementById("hinhmrtablename").value;
        var tbl = document.getElementById(tblname);
        var tblElements = tbl.getElementsByTagName("*");
        if (tbl == "[object HTMLTableElement]") {
            obj = tblElements;
        }
        else
            return;
    }
    else if (index == 3) {
        var tblname = document.getElementById("hinhmrsrtablename").value;
        var tbl = document.getElementById(tblname);

        var tblElements = tbl.getElementsByTagName("*");
        if (tbl == "[object HTMLTableElement]") {
            obj = tblElements;
            count = 1;
        }
        else
            return;
    }

    for (i = 0; i < obj.length; i++) {
        var objType = obj[i];
        if (objType == "[object HTMLInputElement]" || objType == "[object HTMLOptionElement]" || objType == "[object HTMLImageElement]" || objType == "[object HTMLSelectElement]") {
            obj[i].removeAttribute("tabIndex");
            if (obj[i].readOnly == true || obj[i].type == "hidden" || obj[i].name == "checkqueryfield"
            || obj[i].disabled == true || (obj[i].onfocus != null && index == 1) || (obj[i].style.visibility == "hidden" && obj[i].type != "radio"))
                continue;
            if (obj[i].type != "undefined") {
                if ((obj[i].type == "text" && (index == 2 || index == 3)) ||
                    (obj[i].type == "text" && index == 1) ||
                    obj[i].type == "checkbox" ||
                    obj[i].type == "radio" || obj[i].type == "select-one" || obj[i].type == "textarea" || obj[i].type == "button") {

                    if (obj[i].type == "radio" && obj[i].style.visibility == "hidden")
                        if (obj[i].checked)
                            obj[i].checked = false;
                    obj[i].setAttribute("tabIndex", count++);
                }
            }
        }
    }

}


function SubmitData(visitid, sectionid, mrpresent, mrtblname, mrsrtblname, ispaper, editrowid, mrfixed) {
    if (document.getElementById("hinhSiteStatus") != null) {
        if (document.getElementById("hinhSiteStatus").value == "C") {
            alert(document.getElementById("hinhSiteClosedMsg").value);
            return false;
        }
    }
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
                submitFlag = 1;
                AddRowMRSR(mrtblname, mrsrtblname, mrfixed);
            }
            //hinMREDisID
            var id = parent.document.getElementById("hinMREDisID").value;
            parent.document.getElementById(id).value = tbl.style.display;
            var tblRows = tbl.rows.length;
            var totrowcount = (tblRows - 1) / 2;
            parent.document.getElementById("hdnExitChk").value = "0";
            parent.document.getElementById("hdnSubmitSection").value = "1";
            parent.document.getElementById("hdnMRRowCount").value = totrowcount;

            if (editrowid != "") {
                SetMRValue(mrsrtblname, editrowid, false);
            }
            else {
                if (mrfixed == 1 && mrsrtblname != "" && submitFlag == 0) {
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
    if (!clicked) {
        clicked = true;
        return true;
    }
    else {
        clicked = false;
        return false;
    }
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
    if (document.getElementById("hinhSiteStatus") != null) {
        if (document.getElementById("hinhSiteStatus").value == "C") {
            alert(document.getElementById("hinhSiteClosedMsg").value);
            return false;
        }
    }
    if (document.getElementById("hdnChangeDataFlag").value == "" || document.getElementById("hdnChangeDataReason").value == "") {
        ShowPopup(600, 300, "ChangeData.aspx?CRFOBJECTID=" + crfobjectid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&BTNID=" + btnID + "&EDITROWID=" + editrowid + "&MRTABLENAME=" + mrtablename + "&MRSRTABLENAME=" + mrsrtablename + "&MRFIXED=" + mrfixed + "&SITETYPE=" + sitetype);
        return false;
    }
    else
        return true;
}

function OpenMonitorPage(strURL) {
    if (document.getElementById("hinhSiteStatus") != null) {
        if (document.getElementById("hinhSiteStatus").value == "C") {
            alert(document.getElementById("hinhSiteClosedMsg").value);
            return false;
        }
    }
    return ShowPopup(800, 500, strURL);
}

function OpenFreezePage(strURL) {
    if (document.getElementById("hinhSiteStatus") != null) {
        if (document.getElementById("hinhSiteStatus").value == "C") {
            alert(document.getElementById("hinhSiteClosedMsg").value);
            return false;
        }
    }
    return ShowPopup(800, 500, strURL);
}

function OpenLockPage(strURL) {
    if (document.getElementById("hinhSiteStatus") != null) {
        if (document.getElementById("hinhSiteStatus").value == "C") {
            alert(document.getElementById("hinhSiteClosedMsg").value);
            return false;
        }
    }
    return ShowPopup(800, 500, strURL);
}

function OpenNotesPage(strURL) {
    if (document.getElementById("hinhSiteStatus") != null) {
        if (document.getElementById("hinhSiteStatus").value == "C") {
            alert(document.getElementById("hinhSiteClosedMsg").value);
            return false;
        }
    }
    return ShowPopup(800, 500, strURL);
}

function OpenAttachPage(strURL) {
    if (document.getElementById("hinhSiteStatus") != null) {
        if (document.getElementById("hinhSiteStatus").value == "C") {
            alert(document.getElementById("hinhSiteClosedMsg").value);
            return false;
        }
    }
    return ShowPopup(800, 500, strURL);
}
function OpenSectionAuditTrialPage(strURL) {
    if (document.getElementById("hinhSiteStatus") != null) {
        if (document.getElementById("hinhSiteStatus").value == "C") {
            alert(document.getElementById("hinhSiteClosedMsg").value);
            return false;
        }
    }
    return ShowPopup(930, 500, strURL);
}
function OpenEsignPage(crfobjectid, visitid, sectionid, versionid, subjectid, secname, esigtype, esigstatus) {
    if (document.getElementById("hinhSiteStatus") != null) {
        if (document.getElementById("hinhSiteStatus").value == "C") {
            alert(document.getElementById("hinhSiteClosedMsg").value);
            return false;
        }
    }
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
    if (document.getElementById("hinhSiteStatus") != null) {
        if (document.getElementById("hinhSiteStatus").value == "C") {
            alert(document.getElementById("hinhSiteClosedMsg").value);
            return false;
        }
    }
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
                if (spnIcons[indx].id.indexOf("spanMRESREIcons") > -1 &&
                                   spnIcons[indx].id != fldid) {
                    spnIcons[indx].style.display = "none";
                }
            }
        }
    }
}

function CloseIframeSpan(ifrmid) {
    var IframeSpanId = "Spn_" + ifrmid;
    parent.document.getElementById(IframeSpanId).style.display = "none";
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
    var NoAccess = "0";
    if (pageno != 9) {
        if (document.getElementById("hinhSiteStatus") != null) {
            if (document.getElementById("hinhSiteStatus").value == "C") {
                alert(document.getElementById("hinhSiteClosedMsg").value);
                NoAccess = "1";
            }
        }
    }
    if (NoAccess == "0") {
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
                var NotesFldID = "Notes" + fieldname + sectionid + visitid;
                ShowProperty(fieldid, 600, 200, "../NotesAttachments/Notes.aspx?FROMPAGE=FIELD&NOTESFIELDID=" + NotesFldID + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid + "&ROWID=0", "");
                break;
            case 6:
                var AttachFldID = "Attach" + fieldname + sectionid + visitid;
                ShowProperty(fieldid, 600, 200, "../NotesAttachments/Attachments.aspx?FROMPAGE=FIELD&ATTACHFIELDID=" + AttachFldID + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid + "&ROWID=0", "");
                break;
            case 10:
                ShowProperty(fieldid, 600, 200, "../FreezeUnFreeze/FreezeUnFreeze.aspx?FROMPAGE=FIELD&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid + "&ROWID=0", "");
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
}

function ShowFieldHelp(fieldid, rowid, hlpfilename) {
    ShowProperty(fieldid, 750, 300, "../ViewFile.aspx?FROMPAGE=CRF&FilePath=" + hlpfilename, rowid);
}


function ShowProperty(fieldid, width, height, url, rowid) {

    if (parent.document.getElementById("hdnChangeDataFlag") != null)
        parent.document.getElementById("hdnChangeDataFlag").value = "Y";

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
function ShowMRERowProperties(obj, tblid, crfid, visitid, sectionid, rowid, disprowid, missing) {
    var pageNo = 0;
    var spnIconID = "spanMREIcons_Row_" + rowid;
    CloseSpan(spnIconID);
    var columnids = GetSelectedColumns(tblid);
    var columnCount = columnids.split(',');
    if (columnCount.length > 2) {
        alert("Please Select Only One Field");
        return false;
    }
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
    else {
        document.getElementById(spnIconID).style.display = "block";
        if (document.getElementById("raiseqry_" + rowid) != null)
            pageNo = 1;
        else if (document.getElementById("changedata_" + rowid) != null)
            pageNo = 2;
        else if (document.getElementById("global_" + rowid) != null)
            pageNo = 4;
        else if (document.getElementById("audit_" + rowid) != null)
            pageNo = 9;
    }
    //ShowMREProperty(5, crfid, visitid, sectionid, obj, tblid, disprowid);
    //modified to show missing for MRE    
    if (missing == "1" && columnCount == "") {
        ShowMREProperty(3, crfid, visitid, sectionid, obj, tblid, disprowid);
    } else {
        ShowMREProperty(pageNo, crfid, visitid, sectionid, obj, tblid, disprowid);
    }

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
    var NoAccess = "0";
    if (pageno != 9) {
        if (document.getElementById("hinhSiteStatus") != null) {
            if (document.getElementById("hinhSiteStatus").value == "C") {
                alert(document.getElementById("hinhSiteClosedMsg").value);
                NoAccess = "1";
            }
        }
    }
    if (pageno == 0) {
        ShowProperty("", 500, 175, "", rowid);
    }
    if (NoAccess == "0") {
        var columnids = GetSelectedColumns(tblid);
        if (columnids != "")
            columnids = columnids.substr(0, columnids.length - 1);

        if (pageno == 1 || pageno == 2 || pageno == 4 || pageno == 9) {
            if (columnids == "") {
                ShowAlert("Please select a field");
                return false;
            }
        }
        //else {
        //    if (columnids != "") {
        //        ShowAlert("Please un-select fields to enable row properties");
        //        return false;
        //    }
        //}
        switch (pageno) {
            case 1:
                ShowProperty("", 500, 300, "RaiseManualQuery.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnids + "&MRROWID=" + rowid, rowid);
                break;
            case 2:
                ShowProperty("", 600, 200, "ChangeDataWithoutQry.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnids + "&MRROWID=" + rowid, rowid);
                break;
            case 3:
                var tbl = document.getElementById(tblid).getElementsByTagName("input");
                var columnids = GetSelectedColumns(tblid);
                var sourcefieldid;
                var tblRows = document.getElementById(tblid).rows;
                if (columnids.split(',').length == 2) {
                    var ColElem = columnids.split(',')[0];
                    for (var iter = 0; iter < tblRows.length; iter++) {
                        var RowEle = tblRows[iter].getElementsByTagName("input");
                        for (var RowEleiter = 0; RowEleiter < RowEle.length; RowEleiter++) {
                            var objEleid = RowEle[RowEleiter].id;
                            var EleRowid = objEleid.substring(objEleid.lastIndexOf("_") + 1, objEleid.length);
                            if (EleRowid == rowid) {
                                var Elename = objEleid.split('_');
                                if (Elename.length > 1 && Elename[2] == ColElem) {
                                    sourcefieldid = RowEle[RowEleiter].id;
                                }
                            }
                        }
                    }
                }

                //var spnIconID = "spanIcons" + fieldid;
                var spnIconID = "spanMREIcons_Row_" + rowid;
                // sourcefieldid = fieldname + "" + sectionid + "" + visitid;
                if (document.getElementById(sourcefieldid) != null) {
                    if (document.getElementById(sourcefieldid).disabled == true) {
                        alert("Cannot select missing data for disabled fields");
                        parent.document.getElementById(spnIconID).style.display = "none";
                        break;
                    }
                }
                //var sourcefieldid;
                //var spnIconID = "spanIcons" + fieldid;
                //sourcefieldid = fieldname + "" + sectionid + "" + visitid;
                //if (document.getElementById(sourcefieldid) != null) {
                //    if (document.getElementById(sourcefieldid).disabled == true) {
                //        alert("Cannot select missing data for disabled fields");
                //        parent.document.getElementById(spnIconID).style.display = "none";
                //        break;
                //    }
                //}
                //var missingFldID = "MissingData_" + fieldname + sectionid + visitid;
                //var missingFldReasonID = "MissingReason_" + fieldname + sectionid + visitid;
                //ShowProperty(fieldid, 500, 175, "../CRF/MissingData.aspx?FROMPAGE=SRE&MISSINGFLDID=" + missingFldID + "&MISSINGFLDREASONID=" + missingFldReasonID + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + fieldid, "");
                //break;

                var missingFldID = "MRMissingData_Row_" + rowid;
                var missingFldReasonID = "MRMissingReason_Row_" + rowid;
                ShowProperty("", 500, 175, "../CRF/MissingData.aspx?FROMPAGE=MRE&MISSINGFLDID=" + missingFldID + "&MISSINGFLDREASONID=" + missingFldReasonID + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ROWID=" + rowid, rowid);
                break;
            case 4:
                ShowProperty("", 750, 500, "../GlobalUpdate/GlobalUpdate.aspx?PAGETYPE=MRE&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnids + "&ROWID=" + rowid + "&DISPROWID=" + disprowid, rowid);
                break;
            case 5:
                var NotesFldID = "MRNotes_Row_" + rowid;
                ShowProperty("", 600, 200, "../NotesAttachments/Notes.aspx?FROMPAGE=ROW&NOTESFIELDID=" + NotesFldID + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ROWID=" + rowid, rowid);
                break;
            case 6:
                var AttachFldID = "MRAttach_Row_" + rowid;
                ShowProperty("", 600, 200, "../NotesAttachments/Attachments.aspx?FROMPAGE=ROW&ATTACHFIELDID=" + AttachFldID + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ROWID=" + rowid, rowid);
                break;
            case 10:
                ShowProperty("", 600, 200, "../FreezeUnFreeze/FreezeUnFreeze.aspx?FROMPAGE=ROW&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ROWID=" + rowid, rowid);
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
    var NoAccess = "0";
    if (pageno != 9) {
        if (document.getElementById("hinhSiteStatus") != null) {
            if (document.getElementById("hinhSiteStatus").value == "C") {
                alert(document.getElementById("hinhSiteClosedMsg").value);
                NoAccess = "1";
            }
        }
    }
    if (NoAccess == "0") {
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
                if (document.getElementById(sourcefieldid) != null) {
                    if (document.getElementById(sourcefieldid).disabled == true) {
                        alert("Cannot select missing data for disabled fields");
                        parent.document.getElementById(spnIconID).style.display = "none";
                        break;
                    }
                }
                var missingFldID = "MRSRMissingData_Col_" + columnid + "_" + visitid + "_" + sectionid + "_" + rowid;
                var missingFldReasonID = "MRSRMissingReason_Col_" + columnid + "_" + visitid + "_" + sectionid + "_" + rowid;
                ShowProperty(columnid, 500, 175, "../CRF/MissingData.aspx?FROMPAGE=MRE&MISSINGFLDID=" + missingFldID + "&MISSINGFLDREASONID=" + missingFldReasonID + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&ROWID=" + rowid + "&COLUMNID=" + columnid, rowid);
                break;
            case 4:
                ShowProperty(columnid, 750, 500, "../GlobalUpdate/GlobalUpdate.aspx?PAGETYPE=MRESRE&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnid + "&ROWID=" + rowid + "&DISPROWID=" + disprowid, rowid);
                break;
            case 5:
                var NotesFldID = "MRSRNotes_Col_" + columnid;
                ShowProperty(columnid, 600, 200, "../NotesAttachments/Notes.aspx?FROMPAGE=FIELD&NOTESFIELDID=" + NotesFldID + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnid + "&ROWID=" + rowid, rowid);
                break;
            case 6:
                var AttachFldID = "MRSRAttach_Col_" + columnid;
                ShowProperty(columnid, 600, 200, "../NotesAttachments/Attachments.aspx?FROMPAGE=FIELD&ATTACHFIELDID=" + AttachFldID + "&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnid + "&ROWID=" + rowid, rowid);
                break;
            case 10:
                ShowProperty(columnid, 600, 200, "../FreezeUnFreeze/FreezeUnFreeze.aspx?FROMPAGE=FIELD&CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + sectionid + "&FIELDID=" + columnid + "&ROWID=" + rowid, rowid);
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
    if (cbo.selectedIndex == 0 || cbo.options[cbo.selectedIndex].text == "If Other, Specify reason in comments below")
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
        var rowcount = "";
        var totrowcount = parseInt(document.getElementById("TotalRowCount").value);
        if (totrowcount > 0) {
            rowcount = totrowcount;
        } else {
            rowcount = parseInt(document.getElementById("RowCount").value);
        }
        if (rowcount > 1000) {
            alert("Cannot add more than 1000 rows");
            return false;
        }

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
        var visitid;
        visitid = document.getElementById("VisitID").value;
        UIRuleFunctions(visitid);
        ResetTabIndex(2);
        return false;
    }
    catch (err) {
        return false;
    }
}

function ConvertSRASMR(tblID) {
    try {
        var tbl = document.getElementById(tblID);
        var tbod = tbl.rows[0].parentNode;
        var firstRow = tbl.rows[1];
        var secondRow = tbl.rows[2];
        var rowcount = "";
        var totrowcount = parseInt(document.getElementById("TotalRowCount").value);
        var SpanrowNo = document.getElementById("rownum");
        if (SpanrowNo != null && parseInt(SpanrowNo.textContent) > 0) {
            rowcount = parseInt(document.getElementById("rownum").textContent);
            totrowcount = parseInt(document.getElementById("rownum").textContent);
        }
        else if (totrowcount > 0) {
            rowcount = totrowcount;
        } else {
            rowcount = parseInt(document.getElementById("RowCount").value);
        }
        if (rowcount > 1000) {
            alert("Cannot add more than 1000 rows");
            return false;
        }

        //Blank with defined series condition
        if (totrowcount == 0 && rowcount > 0) {
            totrowcount = rowcount;
        }
        var disprownum;
        var newrownum;
        if (SpanrowNo != null && parseInt(SpanrowNo.textContent) > 0) {
            disprownum = rowcount;
            newrownum = totrowcount;
        }
        else {
            disprownum = rowcount + 1;
            newrownum = totrowcount + 1;
        }

        if (SpanrowNo != null && parseInt(SpanrowNo.textContent) == 1) {
        }
        else {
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
        }
        document.getElementById("RowCount").value = disprownum;
        document.getElementById("TotalRowCount").value = newrownum;
        document.getElementById("hdnExitChk").value = "1";
        var visitid;
        visitid = document.getElementById("VisitID").value;
        UIRuleFunctions(visitid);
        ResetTabIndex(2);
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
        if (addflag == "") {
            CheckTableValues();
        }
        // if ((rowcount != 1 && submittedrowcount == 0) ||
        //    (submittedrowcount > 0) ||
        //   (rowcount == 1 && addflag != "")
        // ) {

        ConvertSRASMR(tblIDMR);

        // }
        var newrownum;
        if (document.getElementById("rownum").textContent != "")
            newrownum = parseInt(document.getElementById("rownum").textContent);
        else
            newrownum = parseInt(document.getElementById("RowCount").value);
        SetMRValue(tblIDMRSR, newrownum, false);
        var visitid;
        visitid = document.getElementById("VisitID").value;
        UIRuleFunctions(visitid);
        if (submitFlag == 0) {
            ResetTableValues(tblIDMRSR);
            SetNextRowNo(newrownum);
            document.getElementById("TotalRowCount").value = newrownum;
            document.getElementById("AddFlag").value = "1";
            ResetTabIndex(2);
            ResetTabIndex(3);
        }
        return false;
    }
    catch (err) {
        //alert(err);
        return false;
    }
}

function SetMRValue(tblID, currentRowNum, mrfixed) {
    var tblElements;
    if (parent.document.getElementById(tblID) == null)
        return;
    tblElements = parent.document.getElementById(tblID).getElementsByTagName("input");
    var mrctrl;
    for (var iter = 0; iter < tblElements.length; iter++) {
        if (tblElements[iter]) {
            var mrSRctrl = tblElements[iter];
            if (mrSRctrl.id.indexOf("MRSR") == 0 || mrSRctrl.id.indexOf("hdnblnMissing") == 0) {
                if (mrSRctrl.id.indexOf("MRSR_") == 0) {
                    mrctrl = mrSRctrl.id.replace("MRSR_", "MR_");
                }
                else if (mrSRctrl.id.indexOf("hdnblnMissing") == 0 || mrSRctrl.id.indexOf("MRSRMissing") == 0) {
                    if (mrSRctrl.id.indexOf("hdnblnMissing") == 0)
                        mrctrl = "MR" + mrSRctrl.id;
                    else if (mrSRctrl.id.indexOf("MRSRMissing") == 0)
                        mrctrl = mrSRctrl.id.replace("MRSRMissing", "MRMissing");

                }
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

                    case "hidden": mrctrl.value = mrSRctrl.value;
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
    if (submitFlag == 0) {
        var tblmissImgElement = parent.document.getElementById(tblID).getElementsByTagName("img");
        //imgMRSRMissingData_Col_11_0_3_1
        for (var iter = 0; iter < tblmissImgElement.length; iter++) {
            var ctrl = tblmissImgElement[iter];
            if (ctrl.id.indexOf("imgMRSRMissingData_Col_") > -1 && ctrl.src != null) {
                var imgsrc = ctrl.src;
                if (imgsrc.indexOf("missingsel") > -1) {
                    ctrl.style.visibility = "hidden";
                }
            }
        }
    }
}

function SetNextRowNo(currentRowNum) {
    document.getElementById("rownum").textContent = currentRowNum + 1;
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

            if (newctrlID.toUpperCase() == "HDNROWNO" + "_" + currentRowNum) {
                ctrl.value = disprownum;
                continue;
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
            if (imgsrc.indexOf("Images/qrypend.png") > -1) {
                ctrl.style.visibility = "hidden";
            }
            if (imgsrc.indexOf("Images/outstandingqry.png") > -1) {
                ctrl.style.visibility = "hidden";
            }
            if (imgsrc.indexOf("Images/qryapp.png") > -1) {
                ctrl.style.visibility = "hidden";
            }
            if (imgsrc.indexOf("Images/qryslvd.png") > -1) {
                ctrl.style.visibility = "hidden";
            }
            if (imgsrc.indexOf("Images/qryqc.png") > -1) {
                ctrl.style.visibility = "hidden";
            }
            if (imgsrc.indexOf("Images/qrypq.png") > -1) {
                ctrl.style.visibility = "hidden";
            }
            if (imgsrc.indexOf("Images/qryrcvd.png") > -1) {
                ctrl.style.visibility = "hidden";
            }
            if (imgsrc.indexOf("Images/notes.png") > -1) {
                ctrl.style.visibility = "hidden";
            }
            if (imgsrc.indexOf("Images/attach.png") > -1) {
                ctrl.style.visibility = "hidden";
            }
            if (imgsrc.indexOf("Images/lock.png") > -1) {
                ctrl.style.visibility = "hidden";
            }
            if (imgsrc.indexOf("Images/freeze.png") > -1) {
                ctrl.style.visibility = "hidden";
            }
            if (imgsrc.indexOf("Images/missing.png") > -1) {
                ctrl.style.visibility = "hidden";
            }
            if (imgsrc.indexOf("Images/qryclosed.png") > -1) {
                ctrl.style.visibility = "hidden";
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
        if (ctrlFn1 != null) {
            var arrctrlFn1;
            arrctrlFn1 = ctrlFn1.split(",");
            var newFn1 = arrctrlFn1[0] + "," + arrctrlFn1[1] + "," + arrctrlFn1[2] + "," + arrctrlFn1[3] + "," + arrctrlFn1[4] + ",'" + currentRowNum + "'," + arrctrlFn1[6] + "," + arrctrlFn1[7];

            ctrl.removeAttribute("onclick");
            if (ctrlFn1.indexOf("ShowMRERowProperties") > -1) {
                ctrl.setAttribute("onclick", newFn1);
            }
            else {
                ctrl.setAttribute("onclick", "return true;");
            }
        }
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

function CheckCtrlValues(ctrl) {
    var retFlag = false;
    switch (ctrl.type) {
        case "text":
            if (ctrl.value != "") {
                var res = ctrl.name.split('_');
                var ctlID = res[2] + "_" + res[3] + "_" + res[4] + "_" + res[5];
                arrMissingField.push("id" + ctlID + "|" + ctrl.value);
            }
            break;

        case "checkbox":
            if (ctrl.checked == true) {
                var res = ctrl.name.split('_');
                var ctlID = res[2] + "_" + res[3] + "_" + res[4] + "_" + res[5];
                arrMissingField.push("id" + ctlID + "|" + ctrl.checked.toString());
            }
            break;

        case "radio":
            var radioEle = document.getElementsByName(ctrl.name);
            for (var cIter = 0; cIter < radioEle.length; cIter++) {
                if (radioEle[cIter].checked == true) {
                    var res = ctrl.name.split('_');
                    var ctlID = res[2] + "_" + res[3] + "_" + res[4] + "_" + res[5];
                    arrMissingField.push("id" + ctlID + "|" + radioEle[cIter].checked.toString());
                    break;
                }
            }
            break;

        case "select-one":
            if (ctrl.selectedIndex != -1 && ctrl.selectedIndex != 0) {
                var res = ctrl.name.split('_');
                var ctlID = res[2] + "_" + res[3] + "_" + res[4] + "_" + res[5];
                arrMissingField.push("id" + ctlID + "|" + ctrl.selectedIndex);
            }
            break;

        case "hidden":
            if ((ctrl.value == "UNK" || ctrl.value == "NA" || ctrl.value == "ND" || ctrl.value == "OTH") && ctrl.name.indexOf("MRSRMissingData_Col_") == 0) {
                var res = ctrl.name.split('_');
                var ctlID = res[2] + "_" + res[3] + "_" + res[4] + "_" + res[5];
                if (arrMissingField.length > 0) {
                    for (i = 0; i < arrMissingField.length; i++) {
                        var searchresult = arrMissingField[i].indexOf("id" + ctlID + "|");
                        if (searchresult == 0) {
                            retFlag = true;
                            break;
                        }
                    }
                }
                //arrMissingField.push("id" + ctlID + "|" + ctrl.value);
            }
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
    //if (parent.document.getElementById("hinhsaveflag").value != "1" || parent.document.getElementById("hinhmrsrtablename").value == "")
    if (parent.document.getElementById("hinhmrsrtablename").value == "")
        return false;
    var flag = false;
    var tblID = parent.document.getElementById("hinhmrsrtablename").value;
    var tbl = parent.document.getElementById(tblID);
    if (tbl == null)
        return false;
    var tblElements = tbl.getElementsByTagName("*");
    arrMissingField = [];
    for (var iter = 0; iter < tblElements.length; iter++) {
        var missval = CheckCtrlValues(tblElements[iter]);
        if (missval == true) {
            alert("Both field value and missing data value cant be set");
            flag = false;
            clicked = true;
            break;
        }
        else {
            flag = true;
        }
    }
    if (flag) {
        for (var iter = 0; iter < tblElements.length; iter++) {
            var retval = CheckCtrlValue(tblElements[iter]);
            if (retval == true) {
                parent.document.getElementById("hdnExitChk").value = "1";
                flag = true;
                break;
            }
        }
    }
    return flag;
}

function CheckSRTableValues() {
    //To skip page unload event for save/submit 
    if (parent.document.getElementById("hinhsrtablename").value == "")
        return false;
    var flag = false;

    var tblMRID = parent.document.getElementById("hinhsrtablename").value;
    var tblMR = parent.document.getElementById(tblMRID);
    var tblMRElements = tblMR.getElementsByTagName("*");
    for (var iter = 0; iter < tblMRElements.length; iter++) {
        var retval = CheckCtrlValue(tblMRElements[iter]);
        if (retval == true) {
            parent.document.getElementById("hdnExitChk").value = "1";
            flag = true;
            break;
        }
    }
    return flag;
}

function ConfirmHideMRE(objMREID, objMRESREID, visitid, objhdntableid) {
    var r = confirm("You have attempted to leave this page.  If you have made any changes to the fields without clicking the Change Data button, your changes will be lost.  Are you sure you want to exit this page?");
    if (r == true) {
        var chckTblVw = ShowHideMRE(objMREID, objMRESREID, visitid, objhdntableid);
        return chckTblVw;
    } else {
        return false;
    }
}

function ShowHideMRE(objMREID, objMRESREID, visitid, objhdntableid) {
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
        parent.document.getElementById(objhdntableid).value = "0";
    }
    else {
        pnlMRE.style.display = "block";
        pnlMRESRE.style.display = "none";
        parent.document.getElementById(objhdntableid).value = "1";
    }
    return false;
}
function confirmExit() {
    if (parent.document.getElementById("hdnChangeDataFlag").value != "Y") {
        CheckTableValues();
    }

    if (parent.document.getElementById("hdnSubmitSection").value == "0") {
        if (parent.document.getElementById("hdnExitChk"))
            if (parent.document.getElementById("hdnExitChk").value == "1")
                return "You have attempted to leave this page.  If you have made any changes to the fields without clicking the Save/Submit button, your changes will be lost.  Are you sure you want to exit this page?";
    }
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
    var strhiddencol = "";
    for (var iter = 0; iter < spanColl.length; iter++) {
        if (spanColl[iter].id.indexOf("SPNHIDE_") > -1) {
            var strcolumnId = spanColl[iter].id;
            strcolumnId = strcolumnId.replace("SPNHIDE_", "");
            strhiddencol = strhiddencol + strcolumnId + ",";
            spanColl[iter].style.display = "block";
        }
    }

    var strTotalrowcount = document.getElementById("RowCount").value;
    var strhiddencolumns = document.getElementById("hinhHideCols").value;
    strhiddencolumns = strhiddencol.split(",");
    for (var i = 1; i <= strTotalrowcount ; i++) {
        for (var j = 0; j < strhiddencolumns.length - 1 ; j++) {
            var strhdncolumn = "SPNHIDE_" + i + "_" + strhiddencolumns[j];
            if (document.getElementById(strhdncolumn) != null)
                document.getElementById(strhdncolumn).style.display = "block";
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
    if (document.getElementById("hinhSiteStatus") != null) {
        if (document.getElementById("hinhSiteStatus").value == "C") {
            alert(document.getElementById("hinhSiteClosedMsg").value);
            return false;
        }
    }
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

function testRadio(objRd) {
    var allRadios = document.getElementsByName(objRd);
    var booRadio;
    var x = 0;
    for (x = 0; x < allRadios.length; x++) {
        allRadios[x].onclick = function () {
            if (booRadio == this) {
                this.checked = false;
                booRadio = null;
            } else {
                booRadio = this;
            }
        };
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

function OpenDrugAllocationPage(strURL) {
    return ShowPopup(700, 650, strURL);
}


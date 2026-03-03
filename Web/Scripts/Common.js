function IsNumeric(obj, strRangeAlertMsg, strErrorMsg) {
    if (obj == null) return true;
    re = /[\-0-9\s]/gi;
    var temp = obj.value
    newstr = temp.replace(re, "");
    if (newstr.length == 0) {
        if (parseInt(obj.value) < -2147483648 || parseInt(obj.value) > 9999999999) {
            alert(strRangeAlertMsg)
            obj.value = '';
            setTimeout(function () {
                obj.focus()
            }, 10);
            return false;
        }
        return true;
    }
    else {
        alert(strErrorMsg)
        obj.value = '';
        setTimeout(function () {
            obj.focus()
        }, 10);
        return false;
    }
}
function IsNumericandComma(obj) {
    re = /[\-0-9\s\,]/gi;
    var temp = obj.value
    newstr = temp.replace(re, "");

    if (newstr.length == 0) {

        if (parseInt(obj.value) < -2147483648 || parseInt(obj.value) > 2147483647) {

            alert("Enter values between 1 to  2147483646");
            obj.value = '';
            setTimeout(function () {
                obj.focus()
            }, 10);
            return false;
        }
        return true;
    }
    else {
        alert("Invalid number")
        obj.value = '';
        setTimeout(function () {
            obj.focus()
        }, 10);
        return false;
    }
}
function IsNumeric(obj) {
    re = /[\-0-9\s]/gi;
    var temp = obj.value
    newstr = temp.replace(re, "");

    if (newstr.length == 0) {

        if (parseInt(obj.value) < -2147483648 || parseInt(obj.value) > 9999999999) {

            alert("Enter values between 1 to  9999999999");
            obj.value = '';
            setTimeout(function () {
                obj.focus()
            }, 10);
            return false;
        }
        return true;
    }
    else {
        alert("Invalid number")
        obj.value = '';
        setTimeout(function () {
            obj.focus()
        }, 10);
        return false;
    }
}

//IsAlphaNumeric
function IsAlphaNumeric(pValue) {
    var pattern = /[&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\*\,\[\]\\\{\}\/\:\@\~\^\|]/gi;
    var Temp = pValue;
    if (pattern.test(Temp)) {
        return true;
    }
    else {
        return false;
    }
}

//IsAlphabetic
function IsAlphabetic(obj, strEnterTextAlert) {
    re = /[A-Za-z.\s]/gi;
    var temp = obj.value
    newstr = temp.replace(re, "");
    if (newstr.length == 0)
        return true;
    else {
        alert(strEnterTextAlert)
        obj.value = '';
        setTimeout(function () {
            obj.focus()
        }, 10);
        return false;
    }
}

//SpecialCharacterValidation
function SpecialCharacterValidation(pValue) {
    re = /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\*\,\[\]\_\\\{\}\/\:\@\~\^\|]/gi;
    var temp = pValue;
    var result;
    result = temp.match(re)
    if (temp.match(re) == null) {
        return true;
    }
    else {
        return false;
    }
}

//IsEmailValid
function IsEmailValid(pValue) {
    var Temp = pValue;
    var pattern = /^([a-zA-Z0-9_.-])+@([a-zA-Z0-9_.-])+\.([a-zA-Z])+([a-zA-Z])+/;
    if (pattern.test(Temp)) {
        return true;
    }
    else {
        return false;
    }

}

//IsZipAlphaNumeric
function IsZipAlphaNumeric(ElemName) {
    re = /[A-Za-z0-9()\-.\s]/gi;
    var temp = document.forms[0].elements[ElemName].value
    var newstr = temp.replace(re, "");
    if (newstr.length == 0)
        return true;
    else
        return false;
}

//IsValidPhone
function IsValidPhone(strPhoneNo) {
    //var pattern = /^\(?(\d{3})\)?[- ]?(\d{3})[- ]?(\d{4})$/;
    //if (pattern.test(strPhoneNo))
    //    return true;
    //else
    //    return false;
    return true; //Existing Code blocked to enter any type of phone number
}

//IsFieldEmpty
function IsFieldEmpty(obj) {

    if (obj == null) return true;
    var temp = obj.value

    re = /\S+/;
    news = temp.search(re);
    if (news == -1) {
        return false;
    }
    else {
        return true;
    }
}

//isWhitespace
function isWhitespace(strText) {
    var i;
    var flag = isEmpty(s);
    if (flag)
        return true;

    for (i = 0; i < s.length; i++) {
        var c = s.charAt(i);
        if (whitespace.indexOf(c) == -1) {
            return false;
        }
    }
    return true;
}


//isCharsInBag
function isCharsInBag(strText, bag) {
    var i;
    for (i = 0; i < strText.length; i++) {
        var c = strText.charAt(i);
        if (bag.indexOf(c) == -1)
            return false;
    }
    return true;
}

function isNumberInBag(temp, count) {
    re = /[0-9]/gi;
    var actualValue = temp;
    newstr = temp.replace(re, "");
    //alert(newstr.length);
    if (newstr.length == actualValue.length)
        return false;
    else
        return true;
}

//isCharsInBagForOtherLanguage

function IsValidWildCardSearch(obj, strEnterTextAlert) {
    //re = /[\*A-z.\s]/gi;
    ////re = ^[([A-z][*]?)$;
    //var temp = obj.value
    //newstr = temp.replace(re, "");
    //if (newstr.length == 0)
    //    return true;
    //else {
    //    alert(strEnterTextAlert)
    //    obj.value = '';
    //    obj.focus()
    //    return false;
    return true;
    //}
}

function SpecialCharacterValidation(pValue) {
    re = /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\*\,\[\]\_\\\{\}\/\:\@\~\^\|]/gi;
    var temp = pValue;
    var result;
    result = temp.match(re)
    if (temp.match(re) == null) {
        return true;
    }
    else {
        return false;
    }
}


function IsStreetAlphaNumeric(pValue) {
    re = /[^'"]/gi;
    var temp = pValue;
    newstr = temp.replace(re, "");
    if (newstr.length == 0) {
        return true;
    }
    else {
        return false;
    }
}

function HasSpecialCharactersAndNumbers(pValue) {
    re = /[0-9\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\*\,\[\]\_\\\{\}\-\/\:\@\~\^\|]/gi;
    var temp = pValue;
    var result;
    result = temp.match(re)
    if (temp.match(re) == null) {
        return true;
    }
    else {
        return false;
    }
}

function ValidateName(pValue) {
    re = /[0-9\&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\*\,\[\]\_\\\{\}\/\:\@\~\^\|]/gi;
    var temp = pValue;
    var result;
    result = temp.match(re)
    if (temp.match(re) == null) {
        return true;
    }
    else {
        return false;
    }
}
//HasSpecialCharactersWithoutComma
function HasSpecialCharactersWithoutComma(pValue) {
    re = /[&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\*\[\]\_\\\{\}\/\:\@\~\^\|]/gi;
    var temp = pValue;
    var result;
    result = temp.match(re)
    if (temp.match(re) == null) {
        return true;
    }
    else {
        return false;
    }
}
//HasSpecialCharactersWithoutCommaUnderscore
function HasSpecialCharactersWithoutCommaAndUnderscore(pValue) {
    re = /[&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\*\[\]\\\{\}\/\:\@\~\^\|]/gi;
    var temp = pValue;
    var result;
    result = temp.match(re)
    if (temp.match(re) == null) {
        return true;
    }
    else {
        return false;
    }
}
//ValidateMobile
function ValidateMobile(pValue) {
    re = /[-()]/gi;
    var temp = pValue;
    newstr = temp.replace(re, "0");
    if (isNaN(newstr)) {
        return false;
    }
    else {
        return true;
    }
}

function ValidateLoginID(pValue) {
    //re = /[&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\*\,\[\]\\\{\}\/\:\@\~\^\|\s]/gi;
    pattern = /[&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\*\,\[\]\\\{\}\/\:\@\~\^\|\s]/gi;
    var temp = pValue;
    var result;
    if (pattern.test(pValue)) {
        return false;
    }
    else {
        return true;
    }
}

function ValidatePassword(pValue) {
    pattern = /[&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\*\,\[\]\\\{\}\-\/\:\@\~\^\|\s]/gi;
    if (pattern.test(pValue)) {
        return false;
    }
    else {
        return true;
    }
}



//IsSpaceValidation
function IsSpaceValidation(pValue) {
    var flag = 0;
    var temp = pValue;
    var strtemp;
    if (temp != "") {
        strtemp = temp.split(" ");
        for (var i = 0; i < strtemp.length; i++) {
            if (strtemp[i] == "") {
                flag = 1;
                break;
            }
        }
        if (flag == 1) {
            return false;
        }

    }
    return true;
}
//ValidateWildCardSearch
function ValidateWildCardSearch(pValue) {
    re = /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\\[\]\_\\\{\}\/\:\@\~\^\|]/gi;
    var temp = pValue;
    var result;
    result = temp.match(re)
    if (temp.match(re) == null) {
        return true;
    }
    else {
        return false;
    }
}

function hasWhiteSpace(pValue) {
    reWhiteSpace = new RegExp(/^\s+$/);
    // Check for white space 
    if (reWhiteSpace.test(pValue)) {
        return false;
    }
    return true;
}
function ShowPopup(framewidth, frameheight, URL) {

    var bodyHeight = screen.height;
    var bodyWidth = screen.width + 350;
    var uagent = navigator.userAgent.toLowerCase();
    parent.document.documentElement.style.overflow = "hidden";
    if (uagent.search("windows") > -1) {
        bodyHeight = document.body.offsetHeight;
        bodyWidth = document.body.offsetWidth;
    }
    document.getElementById("overlay").style.display = "block";
    document.getElementById("overlay").style.width = bodyWidth + "px";
    document.getElementById("overlay").style.height = bodyHeight + "px";


    document.getElementById("popup").style.display = "block";
    document.getElementById("popup").style.width = framewidth + "px";
    document.getElementById("popup").style.height = frameheight + "px";

    document.getElementById("ifrmPopup").style.width = framewidth + "px";
    document.getElementById("ifrmPopup").style.height = frameheight + "px";

    document.getElementById("ifrmPopup").src = URL;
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

function IsSpecialCharForOtherLang(obj) {
    if (obj == null) return true;
    if (obj.value.length > 1) return true;

    if (obj.value == 'UNK' || obj.value == 'NA' || obj.value == 'ND' || obj.value == 'OTH') {
        alert(document.getElementById("hdnAlrt9").value);
        obj.value = ''
        setTimeout(function () {
            obj.focus()
        }, 10);
        return false;
    }

    if (obj.value == '.') {
        alert(document.getElementById("hdnAlrt10").value);
        obj.value = ''
        setTimeout(function () {
            obj.focus()
        }, 10);
        return false;
    }
    if (obj.value == '_') {
        alert(document.getElementById("hdnAlrt11").value);
        obj.value = ''
        setTimeout(function () {
            obj.focus()
        }, 10);
        return false;
    }


}

function IsAlphabetic(obj) {
    if (obj == null) return true;
    re = /[A-Za-z.\s]/gi;
    var temp = obj.value
    newstr = temp.replace(re, "");
    if (newstr.length == 0)
        return true;
    else {
        alert("Enter text only")
        obj.value = '';
        setTimeout(function () {
            obj.focus()
        }, 10);
        return false;
    }
}



function IsFloat(obj) {
    var inputfloat
    if (obj == null) return true;

    inputfloat = obj.value;
    if (inputfloat.length == 0) return true;
    if (inputfloat.search(/^[+-]?\d*\.?\d+$/) == -1) {
        alert("Invalid Float");
        obj.value = "";
        setTimeout(function () {
            obj.focus()
        }, 10);
        return false;
    }
}


function IsFloat2Decimal(obj) {
    var inputfloat
    if (obj == null) return true;
    inputfloat = obj.value;
    if (inputfloat.length == 0) return true;

    if (inputfloat.search(/^[+-]?\d*\.?\d+$/) == -1) {
        alert("Invalid Float");
        obj.value = "";
        setTimeout(function () {
            obj.focus()
        }, 10);
        return false;
    }
    //if (inputfloat.search(/^[+-]?\d*\.?[0-9]?[0-9]?[0-9]?[0-9]$/) == -1) {

    if (inputfloat.search(/^[0-9]{0,6}(\.[0-9]{1,2})?$/) == -1) {
        alert("More than two decimal places are not allowed");
        obj.value = "";
        setTimeout(function () {
            obj.focus()
        }, 10);
        return false;
    }
}



function IsTime(obj) {
    if (obj == null) return true;
    field = obj
    inputtime = field.value;
    if (inputtime == "")
        return true;
    if ((inputtime.length != 4 && inputtime.length != 6) || isNaN(inputtime) || inputtime.indexOf("+") != -1 || inputtime.indexOf(".") != -1) {
        alert("Please enter time in proper format");
        prevval = field.value;
        field.value = '';
        field.focus();
        return false;
    }
    inputhour = inputtime.substring(0, 2);
    inputmin = inputtime.substring(2, 4);
    if (inputhour > 23 || inputhour < 0 || inputmin > 59 || inputmin < 0) {
        alert("Invalid Time");
        prevval = field.value;
        field.value = '';
        field.focus();
        return false;
    }

}


function IsDateD(obj) {
    if (!obj) return true;
    field = obj
    var theInput = field.value;
    if (theInput.length == 0) return true;
    var days_of_month = new Array(31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31);
    var month, day, year, sep;
    var theOutput;

    if (theInput.indexOf("/") == -1 && theInput.indexOf("-") == -1) {
        month = theInput.substring(0, 2);
        day = theInput.substring(2, 4);
        year = theInput.substring(4, theInput.length);
        theOutput = month + "/" + day + "/" + year;
    }
    else {
        if (theInput.indexOf("/") != -1)
            sep = "/";
        else
            sep = "-";
        month = theInput.substring(0, theInput.indexOf(sep));
        day = theInput.substring(theInput.indexOf(sep) + 1, theInput.lastIndexOf(sep));
        year = theInput.substring(theInput.lastIndexOf(sep) + 1, theInput.length);
        theOutput = theInput;
    }
    var isinvalid = isNaN(day) || isNaN(month) || isNaN(year);

    if (isinvalid) {
        alert("Invalid Date (MM/DD/YYYY)");
        prevval = field.value;
        field.value = '';
        setTimeout(function () {
            field.focus()
        }, 10);
        return false;
    }

    isinvalid = isinvalid || day < 1 || day > 31 || month < 1 || month > 12 || year < 1800 || year > 2100 || day > days_of_month[month - 1];
    if ((month == 2) && (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0))) {
        if (day > 29) {
            isinvalid = true;
        }

        else {
            isinvalid = false;
        }

    }
    if (day <= 0) {
        isinvalid = true;
    }
    sep = "/";
    var outDate = month + sep + day + sep + year;

    if (!isinvalid) {
        if (day <= days_of_month[month - 1])
            field.value = outDate;
        else if ((month == 2) && (day == 29) && (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)))
            field.value = outDate;
        else
            isinvalid = true;
    }
    if (isinvalid) {
        alert("Invalid Date (MM/DD/YYYY)");
        prevval = field.value;
        field.value = '';
        setTimeout(function () {
            field.focus()
        }, 10);
        return false;
    }

}

function IsDateE(obj) {
    if (obj == null) return true;

    field = obj
    inpDate = field.value;
    if (inpDate.length == 0) return true;


    var days_of_month = new Array(31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31);
    var months = new Array("JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC");
    var sep = "";
    if (inpDate.indexOf("/") != -1)
        sep = "/";
    else if (inpDate.indexOf("-") != -1)
        sep = "-";
    if (sep == "") {
        day = inpDate.substring(0, 2);
        mon = inpDate.substring(2, 5);
        year = inpDate.substring(5, inpDate.length);
        sep = "/";
    }
    else {
        var day = inpDate.substring(0, inpDate.indexOf("-"));
        var mon = inpDate.substring(inpDate.indexOf("-") + 1, inpDate.lastIndexOf("-"));
        var year = inpDate.substring(inpDate.lastIndexOf("-") + 1, inpDate.length);
    }

    for (var i = 0; i < 12; ++i) {
        if (mon.toUpperCase() == months[i])
            break;
    }

    i = i + 1;
    var isinvalid = isNaN(day) || isNaN(i) || isNaN(year);

    sep = "-";
    var outDate = day + sep + mon + sep + year;

    if (!isinvalid) {
        if (day <= days_of_month[i - 1])
            field.value = outDate;
        else if ((mon.toUpperCase() == "FEB") && (day == 29) && (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)))
            field.value = outDate;
        else
            isinvalid = true;
    }
    if (isinvalid) {
        alert("Invalid Date (DD-MON-YYYY)");
        prevval = field.value;
        field.value = '';
        setTimeout(function () {
            field.focus()
        }, 10);
        return false;
    }

    isinvalid = isinvalid || day < 1 || day > 31 || i < 1 || i > 12 || year < 1800 || year > 2100 || day > days_of_month[i - 1];
    if ((mon.toUpperCase() == "FEB") && (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0))) {
        if (day > 29) {

            isinvalid = true;
        }
        else if (isNaN(day)) {
            isinvalid = isNaN(day);
        }
        else if (isNaN(year)) {
            isinvalid = isNaN(year);
        }
        else {
            isinvalid = false;
        }

    }
    if (day <= 0) {
        isinvalid = true;
    }
    if (isinvalid) {
        alert("Date is invalid (DD-MON-YYYY)");
        prevval = field.value;
        field.value = '';
        setTimeout(function () {
            field.focus()
        }, 10);
        return false;
    }

}


function IsDateC(obj) {
    if (obj == null) return true;

    field = obj
    var inpDate = field.value;
    if (inpDate.length == 0) return true;
    var days_of_month = new Array(31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31);
    var day, mon, year;
    var sep = "";
    if (inpDate.indexOf("/") != -1)
        sep = "/";
    else if (inpDate.indexOf("-") != -1)
        sep = "-";
    if (sep == "") {
        day = inpDate.substring(0, 2);
        mon = inpDate.substring(2, 4);
        year = inpDate.substring(4, inpDate.length);
        sep = "/";
    }
    else {
        day = inpDate.substring(0, inpDate.indexOf(sep));
        mon = inpDate.substring(inpDate.indexOf(sep) + 1, inpDate.lastIndexOf(sep));
        year = inpDate.substring(inpDate.lastIndexOf(sep) + 1, inpDate.length);
    }
    var outDate = day + sep + mon + sep + year;
    var isinvalid = isNaN(day) || isNaN(mon) || isNaN(year);
    isinvalid = isinvalid || day < 1 || day > 31 || mon < 1 || mon > 12 || year < 1800 || year > 2100;
    if (!isinvalid) {
        if (day <= days_of_month[mon - 1])
            field.value = outDate;
        else if ((mon == 2) && (day == 29) && (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)))
            field.value = outDate;
        else
            isinvalid = true;
    }
    if (isinvalid) {
        alert("Date is invalid (DD/MM/YYYY) ");
        prevval = field.value;
        field.value = '';
        setTimeout(function () {
            field.focus()
        }, 10);
        return false;
    }

}



function IsDateY(obj) {
    if (obj == null) return true;

    field = obj
    var inpDate = field.value;
    if (inpDate.length == 0) return true;
    var days_of_month = new Array(31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31);
    var day, mon, year;
    var sep = "";
    if (inpDate.indexOf("/") != -1)
        sep = "/";
    else if (inpDate.indexOf("-") != -1)
        sep = "-";
    if (sep == "") {
        year = inpDate.substring(0, 4);
        mon = inpDate.substring(4, 6);
        day = inpDate.substring(6, inpDate.length);
        sep = "/";
    }
    else {
        year = inpDate.substring(0, inpDate.indexOf(sep));
        mon = inpDate.substring(inpDate.indexOf(sep) + 1, inpDate.lastIndexOf(sep));
        day = inpDate.substring(inpDate.lastIndexOf(sep) + 1, inpDate.length);
    }
    var outDate = year + sep + mon + sep + day;
    var isinvalid = isNaN(day) || isNaN(mon) || isNaN(year);
    isinvalid = isinvalid || day < 1 || day > 31 || mon < 1 || mon > 12 || year < 1800 || year > 2100;
    if (!isinvalid) {
        if (day <= days_of_month[mon - 1])
            field.value = outDate;
        else if ((mon == 2) && (day == 29) && (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)))
            field.value = outDate;
        else
            isinvalid = true;
    }
    if (isinvalid) {
        alert("Date is invalid (YYYY/MM/DD) ");
        prevval = field.value;
        field.value = '';
        setTimeout(function () {
            field.focus()
        }, 10);
        return false;
    }

}




function MultilineLength(TxtArea, Mlength) {
    var input = TxtArea.value;
    var output = "";
    for (var i = 0; i < input.length; i++) {
        if ((input.charCodeAt(i) == 13) && (input.charCodeAt(i + 1) == 10)) {
            i++;
            output += "";
        }
        else {
            output += input.charAt(i);
        }
    }
    TxtArea.value = output;
    if (TxtArea.value.length > Mlength) {
        var result = confirm("Max. length " + Mlength + " has been exceeded. Truncate Text?");
        if (result) {
            TxtArea.value = TxtArea.value.substr(0, Mlength);
            setTimeout(function () {
                TxtArea.focus()
            }, 10);
            //TxtArea.focus();
        }
        else
            setTimeout(function () {
                TxtArea.focus()
            }, 10);
        // TxtArea.focus();
    }
}

function setTitleVal(txt) {
    txt.title = txt.value;
}


function getposOffset(what, offsettype) {
    var totaloffset = (offsettype == "left") ? what.offsetLeft : what.offsetTop;
    var parentEl = what.offsetParent;
    while (parentEl != null) {
        totaloffset = (offsettype == "left") ? totaloffset + parentEl.offsetLeft : totaloffset + parentEl.offsetTop;
        parentEl = parentEl.offsetParent;
    }
    return totaloffset;
}

function hidehint() {
    var objDivEle = document.getElementById("tooltipper");
    objDivEle.style.display = "none";
    objDivEle.style.left = 0;
    objDivEle.style.top = 0;
    objDivEle.style.width = 1;
    objDivEle.style.height = 1;
    objDivEle.innerHTML = "";
}
function showhint(menucontents, obj, event, tipwidth) {
    if (menucontents == "Help Text")
        return;
    var objDivEle = document.getElementById("tooltipper");
    objDivEle.style.display = "block";
    objDivEle.style.left = parseInt(getposOffset(obj, "left") + 30) + "px";
    objDivEle.style.top = parseInt(getposOffset(obj, "top") + 25) + "px";
    objDivEle.style.width = 200;
    objDivEle.style.height = 30;
    objDivEle.innerHTML = menucontents;
    obj.onmouseout = hidehint;
}


function CheckRuleforPartialDate(obj, objDD, objMM, objYY, objFlag) {
    var dd;
    var mm;
    var yy;
    var flag;
    var strFieldVal;
    dd = objDD;
    mm = objMM;
    yy = objYY;
    flag = objFlag;
    strFieldVal = obj.value;
    strFormat = dd + "" + mm + "" + yy;
    var oDate = "";
    var oMonth = "";
    var oYear = "";
    //C - DDMMYYYY
    //D - MMDDYYYY
    //Y - YYYYMMDD
    //E - DD-MON-YYYY
    if (objFlag == "C") {
        var strArray
        strArray = "";
        strArray = strFieldVal.split("/");
        oDate = strArray[0];
        oMonth = strArray[1];
        oYear = strArray[2];
    }
    else if (objFlag == "D") {
        var strArray
        strArray = "";
        strArray = strFieldVal.split("/");
        oDate = strArray[1];
        oMonth = strArray[0];
        oYear = strArray[2];
    }
    else if (objFlag == "Y") {
        var strArray
        strArray = "";
        strArray = strFieldVal.split("/");
        oDate = strArray[2];
        oMonth = strArray[1];
        oYear = strArray[0];
    }
    else if (objFlag == "E") {
        var strArray
        strArray = "";
        strArray = strFieldVal.split("-");
        oDate = strArray[0];
        oMonth = strArray[1];
        oYear = strArray[2];
    }

    var day = oDate;
    var month = oMonth;
    var year = oYear;

    if ((strFormat == "011") && ((month == "999" || month == "99") || year == "9999")) {
        alert("Please select month and year as it is mandatory");
        obj.value = "";
        setTimeout(function () {
            obj.focus()
        }, 10);
        return;
    }
    if ((strFormat == "101") && (day == "99" || year == "9999")) {
        alert("Please select day and year as it is mandatory");
        obj.value = "";
        setTimeout(function () {
            obj.focus()
        }, 10);
        return;
    }
    if ((strFormat == "110") && (day == "99" || (month == "999" || month == "99"))) {
        alert("Please select day and month as it is mandatory");
        obj.value = "";
        setTimeout(function () {
            obj.focus()
        }, 10);
        return;
    }
    if (strFormat == "001" && year == "9999") {
        alert("Please select year as it is mandatory");
        obj.value = "";
        setTimeout(function () {
            obj.focus()
        }, 10);
        return;
    }
    if (strFormat == "100" && day == "99") {
        alert("Please select day as it is mandatory");
        obj.value = "";
        setTimeout(function () {
            obj.focus()
        }, 10);
        return;
    }
    if (strFormat == "010" && (month == "999" || month == "99")) {
        alert("Please select month as it is mandatory");
        obj.value = "";
        setTimeout(function () {
            obj.focus()
        }, 10);
        return;
    }
}

function CheckPartialDate(obj, chFlag) {
    if (obj == null) return true;

    field = obj
    var inpDate = field.value;
    if (inpDate.length == 0) return true;

    var sep = "/";
    var day, month, year;
    if (chFlag == 'C') {
        if (inpDate.indexOf("/") == -1) {
            day = inpDate.substring(0, 2);
            month = inpDate.substring(2, 4);
            year = inpDate.substring(4, inpDate.length);
            inpDate = day + sep + month + sep + year;
        }
    }
    else if (chFlag == 'D') {
        if (inpDate.indexOf("/") == -1) {
            month = inpDate.substring(0, 2);
            day = inpDate.substring(2, 4);
            year = inpDate.substring(4, inpDate.length);
            inpDate = month + sep + day + sep + year;
        }
    }
    else if (chFlag == 'Y') {
        if (inpDate.indexOf("/") == -1) {
            year = inpDate.substring(0, 4);
            month = inpDate.substring(4, 6);
            day = inpDate.substring(6, inpDate.length);
            inpDate = year + sep + month + sep + day;
        }
    }
    else if (chFlag == 'E') {
        if (inpDate.indexOf("-") == -1) {
            day = inpDate.substring(0, 2);
            month = inpDate.substring(2, 5);
            year = inpDate.substring(5, inpDate.length);
            sep = "-";
            inpDate = day + sep + month + sep + year;
        }
    }

    var objRegexp;
    if (chFlag == 'C')
        objRegexp = new RegExp("^((([1-9]|0[1-9]|[12][0-9]|31|9{2})[/-]([13578]|0[13578]|1[02]|9{2})[/-](((19|20)[0-9]{2})|2100|9{4}))|(([1-9]|0[1-9]|[12][0-9]|30|9{2})[/-]([13456789]|0[13456789]|1[012]|9{2})[/-](((19|20)[0-9]{2})|2100|9{4}))|(([1-9]|0[1-9]|1[0-9]|2[0-8]|9{2})[/-](2|02|9{2})[/-](((19|20)[0-9]{2})|2100|9{4}))|((29|99)[/-](2|02|99)[/-]((1[6-9]|[2-9][0-9])(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|9{4})))$");
    else if (chFlag == 'D')
        objRegexp = new RegExp("^((([13578]|0[13578]|1[02]|9{2})[/-]([1-9]|0[1-9]|[12][0-9]|31|9{2})[/-](((19|20)[0-9]{2})|2100|9{4}))|(([13456789]|0[13456789]|1[012]|9{2})[/-]([1-9]|0[1-9]|[12][0-9]|30|9{2})[/-](((19|20)[0-9]{2})|2100|9{4}))|((2|02|9{2})[/-]([1-9]|0[1-9]|1[0-9]|2[0-8]|9{2})[/-](((19|20)[0-9]{2})|2100|9{4}))|((2|02|99)[/-](29|99)[/-]((1[6-9]|[2-9][0-9])(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|9{4})))$");
    else if (chFlag == 'Y')
        objRegexp = new RegExp("^(((((19|20)[0-9]{2})|2100|9{4})[/-]([13578]|0[13578]|1[02]|9{2})[/-]([1-9]|0[1-9]|[12][0-9]|31|9{2}))|((((19|20)[0-9]{2})|2100|9{4})[/-]([13456789]|0[13456789]|1[012]|9{2})[/-]([1-9]|0[1-9]|[12][0-9]|30|9{2}))|((((19|20)[0-9]{2})|2100|9{4})[/-](2|02|9{2})[/-]([1-9]|0[1-9]|1[0-9]|2[0-8]|9{2}))|(((1[6-9]|[2-9][0-9])(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|9{4})[/-](2|02|99)[/-](29|99)))$");
    else if (chFlag == 'E')
        objRegexp = new RegExp("^((([1-9]|0[1-9]|[12][0-9]|31|9{2})[-]([Jj][Aa][Nn]|[Mm][Aa][Rr]|[Mm][Aa][Yy]|[Jj][Uu][Ll]|[aA][Uu][gG]|[oO][Cc][Tt]|[Dd][Ee][Cc]|9{3})[-](((19|20)[0-9]{2})|2100|9{4}))|(([1-9]|0[1-9]|[12][0-9]|30|9{2})[-]([Jj][Aa][Nn]|[Mm][Aa][Rr]|[Aa][Pp][Rr]|[Mm][Aa][Yy]|[Jj][Uu][Nn]|[Jj][Uu][Ll]|[aA][Uu][gG]|[Ss][eE][pP]|[oO][Cc][Tt]|[Nn][oO][Vv]|[Dd][Ee][Cc]|9{3})[-](((19|20)[0-9]{2})|2100|9{4}))|(([1-9]|0[1-9]|1[0-9]|2[0-8]|9{2})[-]([Ff][Ee][bB]|9{3})[-](((19|20)[0-9]{2})|2100|9{4}))|((29|99)[-]([Ff][Ee][bB]|9{3})[-]((1[6-9]|[2-9][0-9])(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|9{4})))$");

    var isinvalid = objRegexp.exec(inpDate);
    if (isinvalid != null) {
        objRegexp = new RegExp("^((9{2}|9{4})[/-](9{2}|9{3})[/-](9{4}|9{2}))$");
        var isinvalidSub = objRegexp.exec(inpDate);
        if (isinvalidSub)
            isinvalid = null;
    }

    if (isinvalid == null) {
        if (chFlag == 'C')
            alert("Date is invalid(DD/MM/YYYY)");
        if (chFlag == 'D')
            alert("Date is invalid(MM/DD/YYYY)");
        if (chFlag == 'Y')
            alert("Date is invalid(YYYY/MM/DD)");
        if (chFlag == 'E')
            alert("Date is invalid(DD-MON-YYYY)");

        prevval = field.value;
        field.value = '';
        setTimeout(function () {
            field.focus()
        }, 10);
        return false;
    }
    field.value = inpDate;
}

function CheckFutureDate(obj, dateType) {
    var strArray;
    var strFieldVal = obj.value;
    if (strFieldVal == "")
        return;
    var day, month, year;
    strArray = strFieldVal.split("/");
    switch (dateType) {
        case 'D': day = strArray[1];
            month = strArray[0];
            year = strArray[2];
            break;
        case 'E': strArray = strFieldVal.split("-");
            day = strArray[0];
            month = strArray[1];
            year = strArray[2];
            break;
        case 'C':
            day = strArray[0];
            month = strArray[1];
            year = strArray[2];
            break;
        case 'Y': day = strArray[2];
            month = strArray[1];
            year = strArray[0];
            break;
    }
    if (day == "99" || month == "999" || year == "9999")
        return;
    if (dateType == 'E') {
        var temp = month.toUpperCase();
        switch (temp) {
            case "JAN": month = 1; break;
            case "FEB": month = 2; break;
            case "MAR": month = 3; break;
            case "APR": month = 4; break;
            case "MAY": month = 5; break;
            case "JUN": month = 6; break;
            case "JUL": month = 7; break;
            case "AUG": month = 8; break;
            case "SEP": month = 9; break;
            case "OCT": month = 10; break;
            case "NOV": month = 11; break;
            case "DEC": month = 12; break;
        }
    }

    var outdate = new Date(month + "/" + day + "/" + year);
    var sysdate = new Date();
    if (outdate > sysdate) {
        alert('Future date is not allowed here.');
        obj.value = '';
        setTimeout(function () {
            obj.focus()
        }, 10);
        return;
    }
}


function CompareDate(txtfrom, txtOp, txtto, dtype) {
    var From = txtfrom;
    var To = txtto;
    var Opt = txtOp;
    var strSplitFrom;
    var strSplitTo;

    if (txtfrom != "") {

        //C - DDMMYYYY
        //D - MMDDYYYY
        //Y - YYYYMMDD
        //E - DD-MON-YYYY


        if (txtfrom.indexOf('/') != -1) { strSplitFrom = From.split('/') } else { strSplitFrom = From.split('-') }
        if (txtto.indexOf('/') != -1) { strSplitTo = To.split('/') } else { strSplitTo = To.split('-') }

        var myDateFrom = new Date();
        var myDateTo = new Date();
        if (dtype == 'C') {
            myDateFrom.setFullYear(strSplitFrom[2], strSplitFrom[1] - 1, strSplitFrom[0]);
            myDateTo.setFullYear(strSplitTo[2], strSplitTo[1] - 1, strSplitTo[0]);
        }
        if (dtype == 'D') {
            myDateFrom.setFullYear(strSplitFrom[2], strSplitFrom[0] - 1, strSplitFrom[1]);
            myDateTo.setFullYear(strSplitTo[2], strSplitTo[0] - 1, strSplitTo[1]);
        }

        if (dtype == 'Y') {
            myDateFrom.setFullYear(strSplitFrom[0], strSplitFrom[1] - 1, strSplitFrom[2]);
            myDateTo.setFullYear(strSplitTo[0], strSplitTo[1] - 1, strSplitTo[2]);
        }
        if (dtype == 'E') {
            var monthFrom;
            var monthTo;

            if (strSplitFrom[1].toUpperCase() == "JAN") { monthFrom = 1; }
            else if (strSplitFrom[1].toUpperCase() == "FEB") { monthFrom = 2; }
            else if (strSplitFrom[1].toUpperCase() == "MAR") { monthFrom = 3; }
            else if (strSplitFrom[1].toUpperCase() == "APR") { monthFrom = 4; }
            else if (strSplitFrom[1].toUpperCase() == "MAY") { monthFrom = 5; }
            else if (strSplitFrom[1].toUpperCase() == "JUN") { monthFrom = 6; }
            else if (strSplitFrom[1].toUpperCase() == "JUL") { monthFrom = 7; }
            else if (strSplitFrom[1].toUpperCase() == "AUG") { monthFrom = 8; }
            else if (strSplitFrom[1].toUpperCase() == "SEP") { monthFrom = 9; }
            else if (strSplitFrom[1].toUpperCase() == "OCT") { monthFrom = 10; }
            else if (strSplitFrom[1].toUpperCase() == "NOV") { monthFrom = 11; }
            else if (strSplitFrom[1].toUpperCase() == "DEC") { monthFrom = 12; }

            if (strSplitTo[1].toUpperCase() == "JAN") { monthTo = 1; }
            else if (strSplitTo[1].toUpperCase() == "FEB") { monthTo = 2; }
            else if (strSplitTo[1].toUpperCase() == "MAR") { monthTo = 3; }
            else if (strSplitTo[1].toUpperCase() == "APR") { monthTo = 4; }
            else if (strSplitTo[1].toUpperCase() == "MAY") { monthTo = 5; }
            else if (strSplitTo[1].toUpperCase() == "JUN") { monthTo = 6; }
            else if (strSplitTo[1].toUpperCase() == "JUL") { monthTo = 7; }
            else if (strSplitTo[1].toUpperCase() == "AUG") { monthTo = 8; }
            else if (strSplitTo[1].toUpperCase() == "SEP") { monthTo = 9; }
            else if (strSplitTo[1].toUpperCase() == "OCT") { monthTo = 10; }
            else if (strSplitTo[1].toUpperCase() == "NOV") { monthTo = 11; }
            else if (strSplitTo[1].toUpperCase() == "DEC") { monthTo = 12; }


            myDateFrom.setFullYear(strSplitFrom[2], monthFrom - 1, strSplitFrom[0]);
            myDateTo.setFullYear(strSplitTo[2], monthTo - 1, strSplitTo[0]);
        }

        if (Opt == "<") { if (myDateFrom < myDateTo) { return true; } else { return false; } }
        if (Opt == "<=") { if (myDateFrom <= myDateTo) { return true; } else { return false; } }
        if (Opt == ">") { if (myDateFrom > myDateTo) { return true; } else { return false; } }
        if (Opt == ">=") { if (myDateFrom >= myDateTo) { return true; } else { return false; } }
        if (Opt == "==") { if (+myDateFrom == +myDateTo) { return true; } else { return false; } }
        if (Opt == "!=") { if (!(+myDateFrom == +myDateTo)) { return true; } else { return false; } }
    }
    else
        return false;
}
function RedirectToLogin(strTrialName) {
    parent.document.location.href = "../Portal/Login.aspx";
}

function IsSponsorValid(pValue) {
    var pattern = /^[\w-\s]+$/;
    if (pattern.test(pValue)) {
        return true;
    }
    else {
        return false;
    }
}

function IsProtocolNumberValid(pValue) {
    var pattern = /^[0-9a-zA-Z.\s]+$/;
    if (pattern.test(pValue)) {
        return true;
    }
    else {
        return false;
    }
}
$(document).ready(function () {
    //$("input").attr("autocomplete", "off");
    //$('form[autocomplete="off"] input, input[autocomplete="off"]').each(function () {

    //    var input = this;
    //    var name = $(input).attr('name');
    //    var id = $(input).attr('id');

    //    $(input).removeAttr('name');
    //    $(input).removeAttr('id');

    //    setTimeout(function () {
    //        $(input).attr('name', name);
    //        $(input).attr('id', id);
    //    }, 1);
    //});
    $("form").submit(function () {
        var inputs = document.getElementsByTagName('input'), input = null, flag = true;
        var pathname = window.location.pathname;
        var sPage = pathname.substring(pathname.lastIndexOf('/') + 1);
	if (sPage == 'GenerateReport.aspx' || sPage == 'SectionCRF.aspx' || sPage == 'SdtmExport.aspx'|| sPage == 'SearchDictionary.aspx'|| sPage == 'SearchResults.aspx'|| sPage == 'Suggestion.aspx')
            return;
        for (var i = 0, len = inputs.length; i < len; i++) {
            input = inputs[i];
            if (inputs[i].id == "cphMain_cphTrialManagement_txtBackupPath" || inputs[i].id == "cphMain_cphSite_txtEmail" || inputs[i].id == "cphMain_cphAdmin_txtEMail" || inputs[i].id == "cphMain_cphTrialManagement_txtEMail"
                || inputs[i].id == "cphMain_cphDSM_txtDepotEmail" || inputs[i].id == "cphMain_cphePRO_txtMailID" || inputs[i].id=="cphMain_cphSubjects_txttrCode") {
                return;
            }
            if (input.type == 'text') {
                if (input.value != "") {
                    var result = FieldValidationForSpecialCharacters(input.value);
                    if (result == false) {
                        input.value = "";
                        alert('Special characters are not allowed');
                        for (var i = 0, len = inputs.length; i < len; i++) {
                            if (inputs[i].type == 'password') {
                                inputs[i].value = "";
                            }
                        }
                        return false;
                    }
                }
            }
        }
    });
});

function FieldValidationForSpecialCharacters(pValue) {
    re = /[&\?\%\<\>\+\;\(\)\'\"\`\#\$\[\]\\\{\}\\@\~\^\|]/gi;
    var temp = pValue;
    var result;
    result = temp.match(re)
    if (temp.match(re) == null) {
        return true;
    }
    else {
        return false;
    }
}


function encryptValue(pValue) {
    var Base64 = { _keyStr: "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=", encode: function (e) { var t = ""; var n, r, i, s, o, u, a; var f = 0; e = Base64._utf8_encode(e); while (f < e.length) { n = e.charCodeAt(f++); r = e.charCodeAt(f++); i = e.charCodeAt(f++); s = n >> 2; o = (n & 3) << 4 | r >> 4; u = (r & 15) << 2 | i >> 6; a = i & 63; if (isNaN(r)) { u = a = 64 } else if (isNaN(i)) { a = 64 } t = t + this._keyStr.charAt(s) + this._keyStr.charAt(o) + this._keyStr.charAt(u) + this._keyStr.charAt(a) } return t }, decode: function (e) { var t = ""; var n, r, i; var s, o, u, a; var f = 0; e = e.replace(/[^A-Za-z0-9\+\/\=]/g, ""); while (f < e.length) { s = this._keyStr.indexOf(e.charAt(f++)); o = this._keyStr.indexOf(e.charAt(f++)); u = this._keyStr.indexOf(e.charAt(f++)); a = this._keyStr.indexOf(e.charAt(f++)); n = s << 2 | o >> 4; r = (o & 15) << 4 | u >> 2; i = (u & 3) << 6 | a; t = t + String.fromCharCode(n); if (u != 64) { t = t + String.fromCharCode(r) } if (a != 64) { t = t + String.fromCharCode(i) } } t = Base64._utf8_decode(t); return t }, _utf8_encode: function (e) { e = e.replace(/\r\n/g, "\n"); var t = ""; for (var n = 0; n < e.length; n++) { var r = e.charCodeAt(n); if (r < 128) { t += String.fromCharCode(r) } else if (r > 127 && r < 2048) { t += String.fromCharCode(r >> 6 | 192); t += String.fromCharCode(r & 63 | 128) } else { t += String.fromCharCode(r >> 12 | 224); t += String.fromCharCode(r >> 6 & 63 | 128); t += String.fromCharCode(r & 63 | 128) } } return t }, _utf8_decode: function (e) { var t = ""; var n = 0; var r = c1 = c2 = 0; while (n < e.length) { r = e.charCodeAt(n); if (r < 128) { t += String.fromCharCode(r); n++ } else if (r > 191 && r < 224) { c2 = e.charCodeAt(n + 1); t += String.fromCharCode((r & 31) << 6 | c2 & 63); n += 2 } else { c2 = e.charCodeAt(n + 1); c3 = e.charCodeAt(n + 2); t += String.fromCharCode((r & 15) << 12 | (c2 & 63) << 6 | c3 & 63); n += 3 } } return t } }
    var encValue = Base64.encode(pValue);
    return encValue;
}

$(document).ready(function () {
    $(document).bind("contextmenu", function (e) {
        return false;
    });
});

$(document).ready(
function disableNewTabClick() {
    var listCtrl = document.getElementsByTagName('a');
    for (var i = 0; i < listCtrl.length; i++) {
        listCtrl[i].onmousedown = function (event) {
            if (!event) event = window.event;
            if (event.ctrlKey) {
                alert("Functionality for Opening links in a new tab is disabled !");
                return false;
            } if (event.shiftKey) {
                alert("Functionality for Opening links in a new tab is disabled !");
                return false;
            } if (event.shiftKey && event.ctrlKey) {
                alert("Functionality for Opening links in a new tab is disabled !");
                return false;
            }
        }
    }
});
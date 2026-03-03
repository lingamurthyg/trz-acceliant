// JScript source code

//objField - Field object
//strRangeAlertMsg - Eg, Invalid Range message to be displayed when the entered value is out of range.
//strErrorMsg - E.g., Ivalid entry message to be displayed when entered value is not numeric
function IsNumeric(objField, strRangeAlertMsg, strErrorMsg) {
    if (obj != '[object]') return true;
    if (obj.length > 1) return true;
    re = /[\-0-9\s]/gi;
    var temp = obj.value
    newstr = temp.replace(re, "");

    if (newstr.length == 0) {

        if (parseInt(obj.value) < -2147483648 || parseInt(obj.value) > 2147483647) {

            alert(strRangeAlertMsg)
            obj.value = '';
            obj.focus()
            return false;
        }
        return true;
    }
    else {
        alert(strErrorMsg)
        obj.value = '';
        obj.focus()
        return false;
    }
}

//IsAlphaNumeric
function IsAlphaNumeric(pValue) {
    re = /[&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\*\,\[\]\\\{\}\/\:\@\~\^\|]/gi;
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
        obj.focus()
        return false;
    }
}

//SpecialCharacterValidation
function SpecialCharacterValidation(pValue) {
    re = /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\*\,\[\]\_\\\{\}\-\/\:\@\~\^\|]/gi;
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
    var pattern = /^\(?(\d{3})\)?[- ]?(\d{3})[- ]?(\d{4})$/;
    if (pattern.test(strPhoneNo))
        return true;
    else
        return false;
}

//IsFieldEmpty
function IsFieldEmpty(obj) {

    if (obj != '[object]') return true;
    if (obj.length > 1) return true;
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
    re = /[\*A-z.\s]/gi;
    //re = ^[([A-z][*]?)$;
    var temp = obj.value
    newstr = temp.replace(re, "");
    if (newstr.length == 0)
        return true;
    else {
        alert(strEnterTextAlert)
        obj.value = '';
        obj.focus()
        return false;
    }
}

function SpecialCharacterValidation(pValue) {
    re = /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\*\,\[\]\_\\\{\}\-\/\:\@\~\^\|]/gi;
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
    re = /[A-Za-z0-9-.,:#'\/\s]/gi;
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
    re = /[&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\*\,\[\]\\\{\}\/\:\@\~\^\|]/gi;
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

function ValidatePassword(pValue) {
    re = /[&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\*\,\[\]\\\{\}\-\/\:\@\~\^\|]/gi;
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
}

function ClosePopup() {
    parent.document.getElementById("ifrmPopup").src = "";
    parent.document.getElementById("overlay").style.display = "none";
    parent.document.getElementById("popup").style.display = "none";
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
    objDivEle.style.width = 300;
    objDivEle.style.height = 150;
    objDivEle.innerHTML = menucontents;
    obj.onmouseout = hidehint;
}
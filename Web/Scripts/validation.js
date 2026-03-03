function IsWildCardSearch(ElemName) {
    //re=/[A-Za-z.\s]/gi;
    re = /[A-Za-z0-9\-\*\,]/gi;
    //var temp = document.forms[0].elements[ElemName].value;
    var temp = ElemName.value;
    if (ElemName == "cptitle") {

        temp = temp.replace(/,/g, "");
    }
    newstr = temp.replace(re, "");
    if (newstr.length == 0)
        return true;
    else
        return false;
}

function CheckRuleforPartialDate(obj, objDD, objMM, objYY, objFlag) // Added by SPerumal for Partial date client side rules on 14-02-2009
{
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
        obj.focus();
        return;
    }
    if ((strFormat == "101") && (day == "99" || year == "9999")) {
        alert("Please select day and year as it is mandatory");
        obj.value = "";
        obj.focus();
        return;
    }
    if ((strFormat == "110") && (day == "99" || (month == "999" || month == "99"))) {
        alert("Please select day and month as it is mandatory");
        obj.value = "";
        obj.focus();
        return;
    }
    if (strFormat == "001" && year == "9999") {
        alert("Please select year as it is mandatory");
        obj.value = "";
        obj.focus();
        return;
    }
    if (strFormat == "100" && day == "99") {
        alert("Please select day as it is mandatory");
        obj.value = "";
        obj.focus();
        return;
    }
    if (strFormat == "010" && (month == "999" || month == "99")) {
        alert("Please select month as it is mandatory");
        obj.value = "";
        obj.focus();
        return;
    }
}


function IsNumeric(obj) {

    if (obj == null) return true;
    if (obj.length > 1) return true;
    re = /[\-0-9\s]/gi;			// Added by SPerumal for accepting negative values also.
    var temp = obj.value
    newstr = temp.replace(re, "");

    if (newstr.length == 0) {

        if (parseInt(obj.value) < -2147483648 || parseInt(obj.value) > 2147483647) {

            alert("Invalid range for input field.")
            obj.value = '';
            obj.focus()
            return false;
        }
        return true;
    }
    else {
        alert("Enter value as an Integer")
        obj.value = '';
        obj.focus()
        return false;
    }


}



function IsAlphaNumeric(obj) {

    if (obj == null) return true;
    if (obj.length > 1) return true;

    //Balaji added on 12-08-08 to escalate user "UNK" || "NA" || "ND" is system Keyword of missing data
    if (obj.value == 'UNK' || obj.value == 'NA' || obj.value == 'ND' || obj.value == 'OTH') {
        alert("Can not enter system key word as value.")
        obj.value = ''
        obj.focus();
        return false;
    }
    //Balaji code ends here

    if (obj.value == '.') {
        alert("Dot should accompany atleast one character")
        obj.value = ''
        obj.focus();
        return false;
    }
    if (obj.value == '_') {
        alert("Underscore should accompany atleast one character")
        obj.value = ''
        obj.focus();
        return false;
    }

    return true;
    /* commented for multilanguage support.
	re=/[A-Za-z0-9.()~!{};:'`|’”,<.>?@#^&*()+/\[\]\\=%#/_\-\s]/gi;
	var temp = obj.value
	newstr = temp.replace(re,"");

	if (newstr.length == 0)
		return true;
	else
	{
		alert("Special Characters Are Not Allowed");
		 //obj.value='';  //Commented by Viji on 05-JUN-2009 for BUG-343
		 obj.focus()
	  return false;
	}

	*/
}

function IsSpecialCharForOtherLang(obj) {
    if (obj == null) return true;
    if (obj.value.length > 1) return true;

    //Balaji added on 12-08-08 to escalate user "UNK" || "NA" || "ND" is system Keyword of missing data
    if (obj.value == 'UNK' || obj.value == 'NA' || obj.value == 'ND' || obj.value == 'OTH') {
        //alert("Can not enter system key word as value.")
        alert(document.getElementById("hdnAlrt9").value);
        obj.value = ''
        obj.focus();
        return false;
    }
    //Balaji code ends here

    if (obj.value == '.') {
        //alert("Dot should accompany atleast one character")
        alert(document.getElementById("hdnAlrt10").value);
        obj.value = ''
        obj.focus();
        return false;
    }
    if (obj.value == '_') {
        //alert("Underscore should accompany atleast one character")
        alert(document.getElementById("hdnAlrt11").value);
        obj.value = ''
        obj.focus();
        return false;
    }


    /*	re=/[A-Za-z0-9.()~!{};:'`|’”,<.>?@#^&*()+/\[\]\\=%#/_\-\s]/gi;
        var temp = obj.value
        newstr = temp.replace(re,"");
    
        if (newstr.length == 0)
            return true;
        else
        {
        alert("Inside else");
            //alert("Special Characters Are Not Allowed");
            alert(document.getElementById("hdnAlrt12").value);
             //obj.value='';  //Commented by Viji on 05-JUN-2009 for BUG-343
             obj.focus()
          return false;
        }
    */


}

function IsAlphabetic(obj) {
    if (obj == null) return true;
    if (obj.length > 1) return true;
    re = /[A-Za-z.\s]/gi;
    var temp = obj.value
    newstr = temp.replace(re, "");
    if (newstr.length == 0)
        return true;
    else {
        alert("Enter text only")
        obj.value = '';
        obj.focus()
        return false;
    }
}



function IsFloat(obj) {
    var inputfloat
    if (obj == null) return true;
    if (obj.length > 1) return true;
    inputfloat = obj.value;
    if (inputfloat.length == 0) return true;
    if (inputfloat.search(/^[+-]?\d*\.?\d+$/) == -1) {
        alert("Invalid Float");
        obj.value = "";
        obj.focus();
        return false;
    }
}


function IsFloat2Decimal(obj) {
    var inputfloat
    if (obj == null) return true;
    if (obj.length > 1) return true;
    inputfloat = obj.value;
    if (inputfloat.length == 0) return true;

    if (inputfloat.search(/^[+-]?\d*\.?\d+$/) == -1) {
        alert("Invalid Float");
        obj.value = "";
        obj.focus();
        return false;
    }
    //if (inputfloat.search(/^[+-]?\d*\.?[0-9]?[0-9]?[0-9]?[0-9]$/) == -1)
    //{
    if (inputfloat.search(/^[0-9]{0,6}(\.[0-9]{1,2})?$/) == -1) {
        alert("More than two decimal places are not allowed");
        obj.value = "";
        obj.focus();
        return false;
    }
}


function IsTime(obj) {
    if (obj == null) return true;
    if (obj.length > 1) return true;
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
    if (obj == null) return true;
    if (obj.length > 1) return true;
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
    // balaji added for lear year issue on 06-08-2008
    if (isinvalid) {
        alert("Invalid Date (MM/DD/YYYY)");
        prevval = field.value;
        field.value = '';
        field.focus();
        return false;
    }
    // balaji code ends here 

    isinvalid = isinvalid || day < 1 || day > 31 || month < 1 || month > 12 || year < 1800 || year > 2100 || day > days_of_month[month - 1];
    if ((month == 2) && (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0))) {
        if (day > 29) {
            isinvalid = true;
        }
            //To handle future leap years - Added by Satya - 21-01-2008
        else {
            isinvalid = false;
        }
        //Commented To handle future leap years - Added by Satya - 21-01-2008
        //if (day > days_of_month[month - 1]) 
        //{
        //	isinvalid = true;
        //}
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
        field.focus();
        return false;
    }

}

function IsDateE(obj) {
    if (obj == null) return true;
    if (obj.length > 1) return true;

    field = obj
    inpDate = field.value;
    if (inpDate.length == 0) return true;
    /*	if (inpDate.indexOf("-") == -1)
      {
        alert("Please enter date in DD-MON-YYYY format");
        prevval = field.value;
         field.value='';
        field.focus();
        return false;
    }*/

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
    //alert( "day :" + day + " mon :" + mon + " year :"+year);

    for (var i = 0; i < 12; ++i) {
        //alert(months[i]);
        if (mon.toUpperCase() == months[i])
            break;
    }

    //Commented To handle future leap years - by Satya - 21-01-2008
    /* var isinvalid = i == 12 || isNaN(day)  || isNaN(year);
       if (isinvalid == "")
   
   
     isinvalid = isinvalid || day < 1 || day > 31 || year < 1800 || year > 2100;
     
     if (!isinvalid)
     {
   
       if (day > days_of_month[i])
   //      if ((mon.toUpperCase() =="FEB") && (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)) && (day != 29))
         if ((mon.toUpperCase() =="FEB") && (((year % 4 == 0) && (year % 100 != 0))) && (day != 29))
           isinvalid = true;
     }
     
     if (!isinvalid)
     {
       if (day > days_of_month[i])
           isinvalid = true;
     }
     */
    //To handle future leap years - Added by Satya - 21-01-2008
    i = i + 1;
    var isinvalid = isNaN(day) || isNaN(i) || isNaN(year);
    // balaji added for lear year issue on 06-08-2008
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
        field.focus();
        return false;
    }
    // balaji code ends here 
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
        //if (day > days_of_month[i-1]) 
        //{
        //isinvalid = true;
        //}
    }
    if (day <= 0) {
        isinvalid = true;
    }
    if (isinvalid) {
        alert("Date is invalid (DD-MON-YYYY)");
        prevval = field.value;
        field.value = '';
        field.focus();
        return false;
    }

}


function IsDateC(obj) {
    if (obj == null) return true;
    if (obj.length > 1) return true;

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
        field.focus();
        return false;
    }

}



function IsDateY(obj) {
    if (obj == null) return true;
    if (obj.length > 1) return true;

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
        field.focus();
        return false;
    }

}


//added by raja for Partial date Validation
function CheckPartialDate(obj, chFlag) {
    if (obj == null) return true;
    if (obj.length > 1) return true;

    field = obj
    var inpDate = field.value;
    if (inpDate.length == 0) return true;

    // Start - Adding seperator - Prab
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
    // End - Adding seperator - Prab 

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
        field.focus();
        return false;
    }
    // Start - Adding seperator - Prab
    field.value = inpDate;
    // End - Adding seperator - Prab 
}
//raja

//function writen by balaji.k.jeyaram on 01-10-2008.To check text area length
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
            TxtArea.focus();
        }
        else
            TxtArea.focus();
    }
}

function setTitleVal(txt) {
    txt.title = txt.value;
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
        obj.focus();
        return;
    }
}

var horizontal_offset = "9px"
var vertical_offset = "0"
var ie = document.all
var ns6 = document.getElementById && !document.all

function getposOffset(what, offsettype) {
    var totaloffset = (offsettype == "left") ? what.offsetLeft : what.offsetTop;
    var parentEl = what.offsetParent;
    while (parentEl != null) {
        totaloffset = (offsettype == "left") ? totaloffset + parentEl.offsetLeft : totaloffset + parentEl.offsetTop;
        parentEl = parentEl.offsetParent;
    }
    return totaloffset;
}

function iecompattest() {
    return (document.compatMode && document.compatMode != "BackCompat") ? document.documentElement : document.body
}

function clearbrowseredge(obj, whichedge) {
    var edgeoffset = (whichedge == "rightedge") ? parseInt(horizontal_offset) * -1 : parseInt(vertical_offset) * -1
    if (whichedge == "rightedge") {
        var windowedge = ie && !window.opera ? iecompattest().scrollLeft + iecompattest().clientWidth - 30 : window.pageXOffset + window.innerWidth - 40
        dropmenuobj.contentmeasure = dropmenuobj.offsetWidth
        if (windowedge - dropmenuobj.x < dropmenuobj.contentmeasure)
            edgeoffset = dropmenuobj.contentmeasure + obj.offsetWidth + parseInt(horizontal_offset)
    }
    else {
        var windowedge = ie && !window.opera ? iecompattest().scrollTop + iecompattest().clientHeight - 15 : window.pageYOffset + window.innerHeight - 18
        dropmenuobj.contentmeasure = dropmenuobj.offsetHeight
        if (windowedge - dropmenuobj.y < dropmenuobj.contentmeasure)
            edgeoffset = dropmenuobj.contentmeasure - obj.offsetHeight
    }
    return edgeoffset
}

function showhint(menucontents, obj, e, tipwidth) {
    if (menucontents == "Help Text") {
        return;
    }
    if (menucontents == "") {
        return;
    }
    if ((ie || ns6) && document.getElementById("hintbox")) {
        dropmenuobj = document.getElementById("hintbox")
        dropmenuobj.innerHTML = menucontents
        dropmenuobj.style.left = dropmenuobj.style.top = -500
        //alert(tipwidth)
        var helpTextLen = menucontents.length;
        if (helpTextLen >= 2 && helpTextLen < 25) {
            tipwidth = 100;
        }
        else if (helpTextLen >= 25 && helpTextLen < 50) {
            tipwidth = 200;
        }
        else if (helpTextLen >= 50 && helpTextLen < 75) {
            tipwidth = 300;
        }
        else if (helpTextLen >= 75 && helpTextLen < 100) {
            tipwidth = 350;
        }
        else if (helpTextLen >= 100 && helpTextLen < 200) {
            tipwidth = 400;
        }
        else if (helpTextLen >= 200 && helpTextLen < 500) {
            tipwidth = 450;
        }
        else {
            tipwidth = 500;
        }
        tipwidth = tipwidth + "px"
        if (tipwidth != "") {
            dropmenuobj.widthobj = dropmenuobj.style
            dropmenuobj.widthobj.width = tipwidth
        }

        dropmenuobj.x = getposOffset(obj, "left")
        dropmenuobj.y = getposOffset(obj, "top")
        dropmenuobj.style.left = dropmenuobj.x - clearbrowseredge(obj, "rightedge") + obj.offsetWidth + "px"
        dropmenuobj.style.top = dropmenuobj.y - clearbrowseredge(obj, "bottomedge") + "px"
        dropmenuobj.style.visibility = "visible"
        obj.onmouseout = hidetip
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


function hidetip(e) {
    dropmenuobj.style.visibility = "hidden"
    dropmenuobj.style.left = "-500px"
}

function createhintbox() {
    var divblock = document.createElement("div")
    divblock.setAttribute("id", "hintbox")
    document.body.appendChild(divblock)
}

if (window.addEventListener)
    window.addEventListener("load", createhintbox, false)
else if (window.attachEvent)
    window.attachEvent("onload", createhintbox)
else if (document.getElementById)
    window.onload = createhintbox

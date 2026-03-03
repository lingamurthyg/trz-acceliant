// JScript source code

//objField - Field object
//strRangeAlertMsg - Eg, Invalid Range message to be displayed when the entered value is out of range.
//strErrorMsg - E.g., Ivalid entry message to be displayed when entered value is not numeric
function IsNumeric(objField, strRangeAlertMsg, strErrorMsg) 
{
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
    else 
    {
        alert(strErrorMsg)
        obj.value = '';
        obj.focus()
        return false;
    }
}

//IsAlphaNumeric
function IsAlphaNumeric(obj) {

    if (obj != '[object]') return true; 
    re = /[A-Za-z0-9.\s]/gi;
    var temp = obj.value;
    newstr = temp.replace(re, "");
    if (newstr.length == 0)
        return true;
    else
        return false;
}

//IsAlphabetic
function IsAlphabetic(obj, strEnterTextAlert)
{
	re=/[A-Za-z.\s]/gi;
	var temp = obj.value
	newstr = temp.replace(re,"");
	if (newstr.length == 0)
		return true;
	else
	{
	  alert(strEnterTextAlert)
	  obj.value='';		  
	  obj.focus()
	  return false;
	 } 
}

//SpecialCharacterValidation
function SpecialCharacterValidation(pValue) 
{
    re =  /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\*\,\[\]\_\\\{\}\-\/\:\@\~\^\|]/gi;
    var temp = pValue;
    var result;
    result = temp.match(re)
    if (temp.match(re) == null) 
    {
        return true;
    }
    else 
    {
        return false;
    }
}

//IsEmailValid
function IsEmailValid(obj) {

    if (obj != '[object]') return true;
    if (obj.length > 1) return true;
	var Temp  = 	obj.value;
	var pattern = /^([a-zA-Z0-9_.-])+@([a-zA-Z0-9_.-])+\.([a-zA-Z])+([a-zA-Z])+/;
	if (pattern.test(Temp)) 
    {
        return true;
	}
	else 
    {
        return false;
	}

}

//IsZipAlphaNumeric
function IsZipAlphaNumeric(ElemName)
{
	re=/[A-Za-z0-9()\-.\s]/gi;
	var temp = document.forms[0].elements[ElemName].value
	var newstr = temp.replace(re,"");
	if (newstr.length == 0)
		return true;
	else
	  return false;
}

//IsValidPhone
function IsValidPhone(obj, strValidPhoneAlert, strValidFaxAlert, strValidzipAlert) 
{
    if (obj != '[object]') return true;
    if (obj.length > 1) return true;
	var temp = obj.value
	if( temp.length == 1)
	{
	    if(ElemName == 'sitephone' || ElemName == 'siteotherphone' || ElemName == 'cpworkphone'|| ElemName == 'cpotherphone' || ElemName == 'cpfax')	
			//alert("Please give a valid phone number");
            alert(strValidPhoneAlert);
	    else if (ElemName == 'sitefax')
	   	    //alert("Please give a valid fax number");
            alert(strValidFaxAlert);
	    else if(ElemName == 'zipcode')
		    //alert("Please give a valid zipcode");
            alert(strValidzipAlert);
	    return false;
	}

	var rePhone = /^(\+\d)*\s*(\(\d{3}\)\s*)*\d{3}(-{0,1}|\s{0,1})\d{2}(-{0,1}|\s{0,1})\d{2}$/;
	if (str.match(rePhone)) 
    {
        return true;
    } 
    else 
    {
        return false;
    }
}

//IsFieldEmpty
function IsFieldEmpty(obj) {

    if (obj != '[object]') return true;
    if (obj.length > 1) return true;
    var temp = obj.value

	re = /\S+/;
	news = temp.search(re);
	if (news == -1)
	{
		return false;
	}
	else
	{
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

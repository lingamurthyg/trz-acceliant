//Added by manju p for localization on 08th Apr, 2011
    
	function HasSpecialCharactersForSearch(pValue) {
        //re = /[\&\?\%\<\>]/gi;        
        //re = /[\&\?\%\<\>\=\+\;\(\)\'\"]/gi;
		re = /[\&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\[\]\_\\\{\}\/\:\@\~\^\|]/gi;
        var temp = pValue;
        var result;
        result = temp.match(re)
        if (temp.match(re) == null) {
            //alert("no match");
            return true;
        }
        else {
            //alert("math found " + result[0]  );
            return false;
        }
    }
	
	function HasSpecialCharacters(pValue) {
        //re = /[\&\?\%\<\>]/gi;        
        //re = /[\&\?\%\<\>\=\+\;\(\)\'\"]/gi;
	re = /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\*\,\[\]\_\\\{\}\-\/\:\@\~\^\|]/gi;
        var temp = pValue;
        var result;
        result = temp.match(re)
        if (temp.match(re) == null) {
            //alert("no match");
            return true;
        }
        else {
            //alert("math found " + result[0]  );
            return false;
        }
    }


	function HasSpecialCharactersforWildCard(pValue) {
        //re = /[\&\?\%\<\>]/gi;        
        //re = /[\&\?\%\<\>\=\+\;\(\)\'\"]/gi;
	//re = /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\*\,\[\]\_\\\{\}\-\/\:\@\~\^\|]/gi;
	re = /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\,\[\]\_\\\{\}\-\/\:\@\~\^\|]/gi;
        var temp = pValue;
        var result;
        result = temp.match(re)
        if (temp.match(re) == null) {
            //alert("no match");
            return true;
        }
        else {
            //alert("math found " + result[0]  );
            return false;
        }
    }


    function SpecialCharactersForSubject(pValue) {
        re = /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\*\,\[\]\\\{\}\/\:\@\~\^\|]/gi;
        var temp = pValue;
        var result;
        result = temp.match(re)
        if (temp.match(re) == null) {
            //alert("no match");
            return true;
        }
        else {
            //alert("math found " + result[0]  );
            return false;
        }
    }
    
    //Added by manju p for localization on 09th Apr, 2011
    function isCharsInBagForOtherLanguage(s) {
        var i;
        var bag;
        //bag = "&?'%<>+()=;";
        bag = "&?'%<>+().`=;!#$*,[]_\"{}-/:@~^|\\";
        for (i = 0; i < s.length; i++) {
            var c = s.charAt(i);
            if (bag.indexOf(c) != -1) {
                //alert("INBAG - contains special chars - which is not allowed");
                return false;
            }
        }
        return true;
    }
    
    function HasSpecialCharactersWithoutComma(s) {
        var i;
        var bag;
        //bag = "&?'%<>+()=;";
        bag = "&?'%<>+().`=;!#$*[]_\"{}-/:@~^|\\";
        for (i = 0; i < s.length; i++) {
            var c = s.charAt(i);
            if (bag.indexOf(c) != -1) {
                //alert("INBAG - contains special chars - which is not allowed");
                return false;
            }
        }
        return true;
    }
    
    //this function returns false, if the input string contains any of the given special characters
    function isCharsInGivenBagForOtherLanguage(s, specialCharsBag) {
        var i;
        var bag;
        bag = specialCharsBag; //"&?'%<>+()=;";
        for (i = 0; i < s.length; i++) {
            var c = s.charAt(i);
            if (bag.indexOf(c) != -1) {
                return false;
            }
        }
        return true;
    }

    function isCharsInBagForLoginID(s) {
        var i;
        var bag;
        bag = "&?'%<>+()=;`~!@#$^*-{}[]\\|;:,./\" ";
        for (i = 0; i < s.length; i++) {
            var c = s.charAt(i);
            if (bag.indexOf(c) != -1) {
                return false;
            }
        }
        return true;
    }


function HasSpecialCharactersForSubject(pValue) {
        //re = /[\&\?\%\<\>]/gi;        
        //re = /[\&\?\%\<\>\=\+\;\(\)\'\"]/gi;
		re = /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\,\[\]\\\{\}\/\:\@\~\^\|]/gi;
        var temp = pValue;
        var result;
        result = temp.match(re)
        if (temp.match(re) == null) {
            //alert("no match");
            return true;
        }
        else {
            //alert("math found " + result[0]  );
            return false;
        }
    }

/* space  * , - should be excluded */
function HasSpecialCharactersExcludeWideChar(pValue) {
        //re = /[\&\?\%\<\>]/gi;        
        //re = /[\&\?\%\<\>\=\+\;\(\)\'\"]/gi;
		re = /[\&\?\%\<\>\=\+\;\(\)\'\"\`\#\$\[\]\\\{\}\/\:\@\~\^\|]/gi;
        var temp = pValue;
        var result;
        result = temp.match(re)
        if (temp.match(re) == null) {
            //alert("no match");
            return true;
        }
        else {
            //alert("math found " + result[0]  );
            return false;
        }
    }

	/* Added by manju p on 23 Aug, UAT bug fix - 563 -*/
function IsNumeric(temp)
{
	re=/[0-9]/gi;
	
	var actualValue = temp ; 
	newstr = temp.replace(re,"");
	//alert(newstr.length);
	if (newstr.length == actualValue.length)
		return true;
	else
	  return false;
}
function isNumberInBag(temp,count) 
{
	re=/[0-9]/gi;
	
	var actualValue = temp ; 
	newstr = temp.replace(re,"");
	//alert(newstr.length);
	if (newstr.length == actualValue.length)
		return false;
	else
	    return true;
}
function HasSpecialCharsForRules(pValue)
{
	//re=/[a-zA-Z0-9.,]/gi;'Commented by jyothi for CR-4208
	re=/[A-Za-z0-9-_ ]/gi;//'Added by jyothi for CR-4208
	var temp = pValue
	newstr = temp.replace(re,"");
	if (newstr.length == 0)
		return true;
	else
	    return false;
}
function isCharsInBagForUser(pValue)
{
	//re=/[a-zA-Z0-9.,]/gi;'Commented by jyothi for CR-4208
	re=/[A-Za-z0-9-_, ]/gi;//'Added by jyothi for CR-4208
	var temp = pValue
	newstr = temp.replace(re,"");
	if (newstr.length == 0)
		return true;
	else
	    return false;
}
function HasSpecialCharactersForDate(pValue) {
        //re = /[\&\?\%\<\>]/gi;        
        //re = /[\&\?\%\<\>\=\+\;\(\)\'\"]/gi;
	re = /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\*\,\[\]\_\{\}\-\:\@\~\^\|]/gi;
        var temp = pValue;
        var result;
        result = temp.match(re)
        if (temp.match(re) == null) {
            //alert("no match");
            return true;
        }
        else {
            //alert("math found " + result[0]  );
            return false;
        }
    }
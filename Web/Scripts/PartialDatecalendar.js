

var oGlobalArray = new Array();
var oGlobalDateFormat = "";
var oGlobalInputID;
var oDBDate;
var oDBValue;
var oPDate;
var oPMonth;
var oPYear;
var oIsPartialDate;
var iStartYear;
var iEndYear;
var sFirstLoad;
var DayMandatory;
var MonthMandatory;
var YearMandatory;
oIsPartialDate = "1";
sFirstLoad = "1";
var oInputID = "";
function fnInitPartialDateCalendar(oTarget, sInputID, sCustom, sDateFormat, sStartYear, sEndYear, DayM, MonM, YearM) {
    if (document.getElementById(sInputID).disabled == true)
        return;
   	//var oEvent = arguments.callee.caller.arguments[0] || window.event;
    //var oTarget = oEvent.target || oEvent.srcElement;
    iStartYear = sStartYear;
    iEndYear = sEndYear;
    oInputID = sInputID;
    DayMandatory = DayM;
    MonthMandatory = MonM;
    YearMandatory = YearM;
    oTarget.style.cursor = 'pointer';
	oTarget.onclick = function(e) {
	    oGlobalDateFormat = sDateFormat
	    oGlobalInputID = sInputID;
	    _fnPartialSetCalendar(e, sInputID, sCustom);
	};
	document.getElementById(sInputID).blur();
}

function _fnPartialSetCalendar(e, sInputID, sCustom)
{
	
	var oCalendarArray	= new Array();
	var oInput			= window.document.getElementById(sInputID);
	var oEvent			= e || window.event;
	var sDivId			= '_div' + sInputID;
	var oDiv			= window.document.getElementById(sDivId);
	var oDay			= _fnPartialGetWeekDays();
	var oDate			= new Date();
	var bDrag			= true;
	var bClose			= false;
	var bExpiry			= false;
	var iDayElapse		= 0;
	var bRestrict		= false;
	var iDayLimit		= 0;
	var bDropHide		= false;
	var oDropArray		= new Array();
	var iTop			= 5;
	var iLeft			= 5;
    
       
	if (oInput.value != '') {
        var oInputArray = new Array();
        oDBValue = document.getElementById(oGlobalInputID).value;
	   
	    if (oGlobalDateFormat == "1")   //Example = 01/01/00  dd/mm/yy  1 oPYear.substring(2, 4)
	    {      
	         oInputArray = oDBValue.split('/'); 
	        oPDate = oInputArray[0];
	        oPMonth = oInputArray[1];
	        oPYear = oInputArray[2];
	        
	    }
	    else if (oGlobalDateFormat == "2")  //Example = 01/01/0000  dd/mm/yyyy      2
	    {
	        oInputArray = oDBValue.split('/');
	        oPDate = oInputArray[0];
	        oPMonth = oInputArray[1];
	        oPYear = oInputArray[2];
        }
	    else if (oGlobalDateFormat == "3")     //Example = 0000-01-01 yyyy/mm/dd       3
	    {
	        if (oDBValue.indexOf('-') != -1)
	            oInputArray = oDBValue.split('-');
	        else
	            oInputArray = oDBValue.split('/');
	        oPDate = oInputArray[2];
	        oPMonth = oInputArray[1];
	        oPYear = oInputArray[0];
	    }
	    else if (oGlobalDateFormat == "4")  //Example = Jan-01-0000 Mmm/dd/yyyy     4
	    {
	        oInputArray = oDBValue.split('-');
	        oPDate = oInputArray[1];
	        oPMonth = parseInt(_fnPartialGetMonthNumber(oInputArray[0]));
	        if(oPMonth != 999)
	          oPMonth = parseInt(oPMonth) + 1;
	        oPYear = oInputArray[2];
	        //document.getElementById(oGlobalInputID).value = _fnPartialGetMonthNumberForPartialDate(oPMonth) + "-" + oPDate + "-" + oPYear;
	    }
	    else if (oGlobalDateFormat == "5")  //Example = 01-Jan-0000 dd/Mmm/yyyy     5
	    {
	        oInputArray = oDBValue.split('-');
	        oPDate = oInputArray[0];
	        oPMonth = parseInt(_fnPartialGetMonthNumber(oInputArray[1]));
	        if(oPMonth != 999)
	          oPMonth = parseInt(oPMonth) + 1;
	        oPYear = oInputArray[2];
	       
	        //document.getElementById(oGlobalInputID).value = oPDate + "-" + _fnPartialGetMonthNumberForPartialDate(oPMonth) + "-" + oPYear;
	    }
	    else if (oGlobalDateFormat == "6") //Example = 01/01/0000  mm/dd/yyyy      6
	    {
	        oInputArray = oDBValue.split('/');
	        oPDate = oInputArray[1];
	        oPMonth = oInputArray[0];
	        oPYear = oInputArray[2];
	        
	        //document.getElementById(oGlobalInputID).value = oPMonth + "/" + oPDate + "/" + oPYear;
	    }
	    
	    if(oPDate != 99 && oPMonth != 99 && oPYear != 9999) 
	    {
            sCustom = "year="+oPYear+",month="+oPMonth+",date="+oPDate+",top=20,left=20,drag=false";
            oIsPartialDate = "1";
        }
        else
        {
            sCustom = 'top=20,left=20,drag=false';
            oIsPartialDate = "0";
        }
	    
	}
	else {
	    oPDate = '';
	    oPMonth = '';
	    oPYear = '';
	}
   
    if(!oDiv)
	{
		oDiv			= window.document.createElement('div');
		oDiv.id			= sDivId;
		oDiv.className	= 'mainDiv_';
		oDiv.name		= 'calendar';
		oDiv.style.position	= 'absolute';
		window.document.body.appendChild(oDiv);
    }
   
	if(sCustom != undefined || sCustom != '') {
	    sCustom = String(sCustom).toLowerCase();
	 
		if(sCustom.indexOf('year') != -1    )
		{
		    var sYear = _fnPartialGetValue(sCustom, 'year');
		    if(sYear.length == 4 && !isNaN(Number(sYear)))
				oDate.setFullYear(sYear);
		}
		if(sCustom.indexOf('month') != -1)
		{
			var sMonth = _fnPartialGetValue(sCustom, 'month');
			if(sMonth.length < 3 && sMonth > 0 && !isNaN(Number(sMonth)))
				oDate.setMonth(sMonth - 1);
		}
		if(sCustom.indexOf('date') != -1)
		{
			var sDate = _fnPartialGetValue(sCustom, 'date');
			if(sDate > 0 && !isNaN(Number(sDate)))
				oDBDate = sDate;
				
		}
		if(sCustom.indexOf('top') != -1)
		{
			var sTop = _fnPartialGetValue(sCustom, 'top');
			if(!isNaN(Number(sTop)))
				iTop = Number(sTop);
		}
		if(sCustom.indexOf('left') != -1)
		{
			var sLeft = _fnPartialGetValue(sCustom, 'left');
			if(!isNaN(Number(sLeft)))
				iLeft = Number(sLeft);
		}
		if(sCustom.indexOf('drag') != -1)
		{
			var sDrag = _fnPartialGetValue(sCustom, 'drag');
			if(sDrag == 'true' || sDrag == 'false')
			{
				bDrag = window.eval(sDrag);
			}
		}
		if(sCustom.indexOf('close') != -1)
		{
			var sClose = _fnPartialGetValue(sCustom, 'close');
			if(sClose == 'true' || sClose == 'false')
			{
				bClose = window.eval(sClose);
			}
		}
		if(sCustom.indexOf('expiry') != -1)
		{
			var bExpiry = _fnPartialGetValue(sCustom, 'expiry');
			if(bExpiry == 'true' || bExpiry == 'false')
			{
				bExpiry = window.eval(bExpiry);
			}
		}
		if(sCustom.indexOf('elapse') != -1)
		{
			var sDayElapse = _fnPartialGetValue(sCustom, 'elapse');
			if(!isNaN(Number(sDayElapse)))
				iDayElapse = Number(sDayElapse);
		}
		if(sCustom.indexOf('restrict') != -1)
		{
			var bRestrict = _fnPartialGetValue(sCustom, 'restrict');
			if( bRestrict == 'true' ||  bRestrict == 'false')
			{
				 bRestrict = window.eval( bRestrict);
			}
		}
		if(sCustom.indexOf('limit') != -1)
		{
			var sDayLimit = _fnPartialGetValue(sCustom, 'limit');
			if(!isNaN(Number(sDayLimit)))
				iDayLimit = Number(sDayLimit);
		}
		if(sCustom.indexOf('style') != -1)
		{
			var sStyle = _fnPartialGetValue(sCustom, 'style');
			if(sStyle.indexOf('.css') != -1)
			{
				var oLink = window.document.getElementsByTagName('link');
				var oStyle;
				for(var iCounter = 0; iCounter < oLink.length; iCounter++)
				{
					if(oLink[iCounter].title == 'calendar')
					{
						oStyle = oLink[iCounter];
						break;
					}
				}
				var sStylePath = '';
				if(String(oStyle.href).lastIndexOf('/') != -1)
				{
					var iSlashIndex	= String(oStyle.href).lastIndexOf('/');
					sStylePath		= String(oStyle.href).substring(0, iSlashIndex+1);
				}
				oStyle.href = sStylePath + sStyle;
			}
		}
		if(sCustom.indexOf('instance') != -1)
		{
			var sInstance = _fnPartialGetValue(sCustom, 'instance');
			if(sInstance == 'single')
			{
				var oDivs = window.document.getElementsByTagName('div');
				for(var iCounter = 0; iCounter < oDivs.length; iCounter++)
				{
					if(oDivs[iCounter].name == 'calendar')
					{
						oDivs[iCounter].style.display = 'none';
					}
				}
			}
		}
		if(sCustom.indexOf('dropdown') != -1)
		{
			if(String(window.navigator.appName).indexOf('Microsoft') != -1)
			{
				var sDrop = _fnPartialGetValue(sCustom, 'dropdown');
				if(sDrop == 'hide')
				{
					var oElements = window.document.getElementsByTagName('select');
					for(var iCounter = 0; iCounter < oElements.length; iCounter++)
					{
						if(oElements[iCounter].style.display != 'none')
						{
							oElements[iCounter].style.display = 'none';
							oDropArray.push(oElements[iCounter]);
						}
					}
					bDropHide = true;
				}
			}
		}
	}

	if(window.document.documentElement.scrollTop > 0)
	{
		oDiv.style.top  = (parseInt(oEvent.clientY) + parseInt(window.document.documentElement.scrollTop)  + parseInt(iTop))  + 'px';
		oDiv.style.left = (parseInt(oEvent.clientX) + parseInt(window.document.documentElement.scrollLeft) + parseInt(iLeft)) + 'px';
	}
	else
	{
		oDiv.style.top  = (parseInt(oEvent.clientY) + parseInt(window.document.body.scrollTop)  + parseInt(iTop))  + 'px';
		oDiv.style.left = (parseInt(oEvent.clientX) + parseInt(window.document.body.scrollLeft) + parseInt(iLeft)) + 'px';
	}	
	if(bDrag)
	{
		Drag.init(oDiv);
	}
	
	oCalendarArray['Input']		= oInput;
	oCalendarArray['Div']		= oDiv;
	oCalendarArray['Date']		= oDate;
	oCalendarArray['Day']		= oDay;
	oCalendarArray['Drag']		= bDrag;
	oCalendarArray['Close']		= bClose;
	oCalendarArray['Expiry']	= bExpiry;
	oCalendarArray['Elapse']	= iDayElapse;
	oCalendarArray['Restrict']	= bRestrict;
	oCalendarArray['Limit']		= iDayLimit;
	oCalendarArray['Drop']		= bDropHide;
	oCalendarArray['Selects']	= oDropArray;

	var iIndex = _fnPartialAddCalendarArray(oCalendarArray);
	_fnPartialCreateCalendar(iIndex);
	if(oIsPartialDate == "0")
	{
	    document.getElementById('sDate').value  = oPDate;
        document.getElementById('sMonth').value = oPMonth;
        document.getElementById('sYear').value = oPYear;
    }
}



function _fnPartialCreateCalendar(iIndex)
{
	var oCalendarArray	= oGlobalArray[iIndex];
	var sYear			= oCalendarArray['Date'].getFullYear();
	var sMonth			= oCalendarArray['Date'].getMonth();
	var oLayout			= new Array();

	oLayout.push(_fnPartialGetTitleRow(iIndex));
	oLayout.push(_fnPartialGetPartialDateRow(iIndex, iStartYear, iEndYear, DayMandatory, MonthMandatory, YearMandatory)); // PartialDate set year range
	oLayout.push(_fnPartialGetYearRow(iIndex));
	oLayout.push(_fnPartialGetMonthRow(iIndex));
	oLayout.push(_fnPartialGetCalendarRows(iIndex));
    
	oLayout.push("</table>");

	oCalendarArray['Div'].innerHTML = oLayout.join('');
	oCalendarArray['Div'].style.display = 'inline';
	oCalendarArray, sYear, sMonth, oLayout = null;
}


function _fnPartialGetTitleRow(iIndex)
{
	var oCalendarArray	= oGlobalArray[iIndex];
	var oRowLayout		= new Array();
	var sCursor			= 'cursor:move';
	
	if(!oCalendarArray['Drag'])
		sCursor			= 'cursor:default';

	//oRowLayout.push("<table cellspacing='1' cellpadding='0' border='0' class='calendarTable_' onMouseDown=\"_fnPartialMoveDivAbove('"+iIndex+"')\">");
	oRowLayout.push("<table cellspacing='1' cellpadding='0' border='0' class='calendarTable_'>");
	oRowLayout.push("<tr>");
	oRowLayout.push("<td align='center' valign='middle' colspan='"+oCalendarArray['Day'].length+"' style='"+sCursor+"'>");

	oRowLayout.push("<table cellspacing='0' cellpadding='2' border='0' width='100%'>");
	oRowLayout.push("<tr>");
	oRowLayout.push("<td align='left' valign='middle' class='titleRow_' width='90%'>");
	oRowLayout.push("Partial Date Calendar :</td>");
	oRowLayout.push("<td align='right' valign='middle' class='titleRow_'>");
	oRowLayout.push("<a href=\"javascript:_fnPartialClearValue('"+iIndex+"')\" title='Clear Date Value from Input' class='linksButton_'>C</a></td>");
	oRowLayout.push("<td align='right' valign='middle' class='titleRow_'>");
	oRowLayout.push("<a href=\"javascript:_fnPartialCloseCalendar('"+iIndex+"')\" title='Close Calendar' class='linksButton_'>X</a></td>");
	oRowLayout.push("</tr>");
	oRowLayout.push("</table>");
	
	oRowLayout.push("</td>");
	oRowLayout.push("</tr>");

	return oRowLayout.join('');
	oCalendarArray = null;
}

function _fnPartialGetYearRow(iIndex) {
    var oCalendarArray = oGlobalArray[iIndex];
    var iYear = window.parseInt(oCalendarArray['Date'].getFullYear(), 10);
    if (iEndYear < iYear && sFirstLoad == "1") {
        iYear = iStartYear;
        sFirstLoad = "0";
    }

    var iPreviousYear = iYear - 1;
    var iNextYear = iYear + 1;
    var oRowLayout = new Array();
    if (iPreviousYear < iStartYear)
        iPreviousYear = iStartYear;
    else if (iNextYear > iEndYear)
        iNextYear = iEndYear;    
    
    oRowLayout.push("<tr>");
    oRowLayout.push("<td align='center' valign='middle' colspan='" + oCalendarArray['Day'].length + "' class='yearHeadingRow_'>");

    oRowLayout.push("<table cellspacing='0' cellpadding='0' border='0' width='100%' class='yearHeadingRow_'>");
    oRowLayout.push("<tr>");
    oRowLayout.push("<td align='center' valign='middle' width='15'>");
    oRowLayout.push("<a href=\"javascript:_fnPartialGetSelectedYear('" + iIndex + "', '" + iPreviousYear + "')\"");
    oRowLayout.push(" title='Previous Year " + iPreviousYear + "' class='linksCalendar_'>&lt;</a></td>");
    oRowLayout.push("<td align='center' valign='middle'>");
    oRowLayout.push("Year " + iYear);
    oRowLayout.push("</td>");
    oRowLayout.push("<td align='center' valign='middle' width='12'>");
    oRowLayout.push("<a href=\"javascript:_fnPartialShowYears('" + iIndex + "')\" title='Select Year' class='linksCalendar_' style='font-size:10px'>v</a></td>");
    oRowLayout.push("<td align='center' valign='middle' width='15'>");
    oRowLayout.push("<a href=\"javascript:_fnPartialGetSelectedYear('" + iIndex + "', '" + iNextYear + "')\"");
    oRowLayout.push(" title='Next Year " + iNextYear + "' class='linksCalendar_'>&gt;</a></td>");
    oRowLayout.push("</tr>");
    oRowLayout.push("</table>");

    oRowLayout.push("</td>");
    oRowLayout.push("</tr>");
    return oRowLayout.join('');
}

function daysInMonth(month, year) {
    return new Date(year, month, 0).getDate();
}

function SelectPartialDate(iIndex) {
    var oPDate;
    var oPMonth;
    var oPYear;
    var d = new Date();

    oPDate = document.getElementById('sDate').value;
    oPMonth = document.getElementById('sMonth').value;
    oPYear = document.getElementById('sYear').value;
    if (oPDate == 0) {
        alert("Please select a value for date");
        return;
    }
    if (oPMonth == 0) {
        alert("Please select a value for month");
        return;
    }
    if (oPYear == 0) {
        alert("Please select a value for year");
        return;
    }
    
    if (oGlobalDateFormat == "4" || oGlobalDateFormat == "5") {
        if (oPDate != 99 && oPMonth != 999 && oPYear != 9999) {
            alert("Please select at least one partial date value");
            return;
        }
    }
    else {
        if (oPDate != 99 && oPMonth != 99 && oPYear != 9999) {
            alert("Please select at least one partial date value");
            return;
        }
    }

    if (oGlobalDateFormat == "1")   //Example = 01/01/00  dd/mm/yy          1   
        document.getElementById(oGlobalInputID).value = oPDate + "/" + oPMonth + "/" + oPYear.substring(2, 4);
    else if (oGlobalDateFormat == "2")  //Example = 01/01/0000  dd/mm/yyyy      2
        document.getElementById(oGlobalInputID).value = oPDate + "/" + oPMonth + "/" + oPYear;
    else if (oGlobalDateFormat == "3")     //Example = 0000-01-01 yyyy/mm/dd       3
        document.getElementById(oGlobalInputID).value = oPYear + "-" + oPMonth + "-" + oPDate;
    else if (oGlobalDateFormat == "4")  //Example = Jan-01-0000 Mmm/dd/yyyy     4
        document.getElementById(oGlobalInputID).value = _fnPartialGetMonthNumberForPartialDate(oPMonth) + "-" + oPDate + "-" + oPYear;
    else if (oGlobalDateFormat == "5")  //Example = 01-Jan-0000 dd/Mmm/yyyy     5
        document.getElementById(oGlobalInputID).value = oPDate + "-" + _fnPartialGetMonthNumberForPartialDate(oPMonth) + "-" + oPYear;
    else if (oGlobalDateFormat == "6") //Example = 01/01/0000  mm/dd/yyyy      6
        document.getElementById(oGlobalInputID).value = oPMonth + "/" + oPDate + "/" + oPYear;
    
    _fnPartialCloseCalendar(iIndex);
 }


function _fnPartialGetPartialDateRow(iIndex, iStartYear, iEndYear, DayMandatory, MonthMandatory, YearMandatory) {  // PartialDate
    
	var oCalendarArray	= oGlobalArray[iIndex];
	var iYear			= window.parseInt(oCalendarArray['Date'].getFullYear(), 10);
	var iPreviousYear	= iYear - 1;		
	var iNextYear		= iYear + 1;
	var oRowLayout = new Array();
	var d = new Date();

	if(document.getElementById('sYear') != null)
	    d.setFullYear = document.getElementById('sYear').value;
	if (document.getElementById('sMonth') != null)
	    d.setMonth = document.getElementById('sMonth').value;

	//var iNoDays = daysInMonth(d.getMonth() + 1, d.getFullYear());
	var iNoDays = 31;

	oRowLayout.push("<tr>");
	oRowLayout.push("<td align='center' valign='middle' colspan='"+oCalendarArray['Day'].length+"' class='yearHeadingRow_'>");

	oRowLayout.push("<table cellspacing='0' cellpadding='0' border='0' width='100%' class='yearHeadingRow_'>");
	oRowLayout.push("<tr height='5px'>");
	oRowLayout.push("<td colspan='5'>");
	oRowLayout.push("</td>");
	oRowLayout.push("</tr>");
	oRowLayout.push("<tr>");
	oRowLayout.push("<td align='center' valign='middle'>");
	oRowLayout.push("&nbsp;<select class='PageText' name='sDate' id='sDate'>");
	oRowLayout.push("<option value='0'>..</option>");
	for (var i = 1; i <= iNoDays; i++) {
	    if(i <= 9)
	    {
	      i = "0"+i;
	    }
	    oRowLayout.push("<option value='" + i + "'>" + i + "</option>");
	}
	if (DayMandatory == "0") {
	    oRowLayout.push("<option value='99'>99</option>");
	}
    oRowLayout.push("</select>");
	oRowLayout.push("</td>");
	oRowLayout.push("<td  align='center' valign='middle'>");
	oRowLayout.push("&nbsp;<select class='PageText' name='sMonth' id='sMonth'>");
	oRowLayout.push("<option value='0'>..</option>");
	oRowLayout.push("<option value='01'>January</option>");
	oRowLayout.push("<option value='02'>February</option>");
	oRowLayout.push("<option value='03'>March</option>");
	oRowLayout.push("<option value='04'>April</option>");
	oRowLayout.push("<option value='05'>May</option>");
	oRowLayout.push("<option value='06'>June</option>");
	oRowLayout.push("<option value='07'>July</option>");
	oRowLayout.push("<option value='08'>August</option>");
	oRowLayout.push("<option value='09'>September</option>");
	oRowLayout.push("<option value='10'>October</option>");
	oRowLayout.push("<option value='11'>November</option>");
	oRowLayout.push("<option value='12'>December</option>");
	if (oGlobalDateFormat == "4" || oGlobalDateFormat == "5") {
	    if (MonthMandatory == "0") {
	        oRowLayout.push("<option value='999'>999</option>");
	    }
	}
	else {
	    if (MonthMandatory == "0") {
	        oRowLayout.push("<option value='99'>99</option>");
	    }
	}
	oRowLayout.push("</select>");
	oRowLayout.push("</td>");
	oRowLayout.push("<td  align='center' valign='middle'>");
	oRowLayout.push("&nbsp;<select class='PageText' name='sYear' id='sYear'>");
	oRowLayout.push("<option value='0'>..</option>");
	for (var i = iStartYear; i <= iEndYear; i++) {
        oRowLayout.push("<option value='"+i+"'>"+i+"</option>");
	}
	if (YearMandatory == "0") {
	    oRowLayout.push("<option value='9999'>9999</option>");
	}
	oRowLayout.push("</select>");
	oRowLayout.push("</td>");
	oRowLayout.push("<td align='middle'>");
	oRowLayout.push("&nbsp;<input class='ButtonStyle' type='button' name='btnSubmit' id='btnSubmit' value='Ok' onclick=javascript:SelectPartialDate('" + iIndex + "');>");
	oRowLayout.push("</td>");
	oRowLayout.push("</tr>");
	oRowLayout.push("<tr height='5px'>");
	oRowLayout.push("<td colspan='5'>");
	oRowLayout.push("</td>");
	oRowLayout.push("</tr>");
	oRowLayout.push("</table>");
    oRowLayout.push("</td>");
    oRowLayout.push("</tr>");
    
    return oRowLayout.join('');
}


function _fnPartialGetMonthRow(iIndex)
{
	var oCalendarArray	= oGlobalArray[iIndex];
	var iMonth			= parseInt(oCalendarArray['Date'].getMonth(), 10);
	var sPreviousMonth	= _fnPartialGetCalendarMonth(iMonth - 1);	
	var sNextMonth		= _fnPartialGetCalendarMonth(iMonth + 1);	
	
	var sCurrentMonth	= _fnPartialGetCalendarMonth(iMonth);
	var oRowLayout		= new Array();

	oRowLayout.push("<tr>");
	oRowLayout.push("<td align='center' valign='middle' colspan='"+oCalendarArray['Day'].length+"' class='monthHeadingRow'>");

	oRowLayout.push("<table cellspacing='0' cellpadding='1' border='0' width='100%'>");
	oRowLayout.push("<tr class='monthHeadingRow_'>");
	oRowLayout.push("<td align='center' valign='middle' width='15'>");

	if(sPreviousMonth == undefined)
	{
		sPreviousMonth = _fnPartialGetCalendarMonth(11);
	}
	oRowLayout.push("<a href=\"javascript:_fnPartialGetSelectedMonth('"+iIndex+"', '"+(iMonth - 1)+"')\"");
	oRowLayout.push(" title='Previous Month "+sPreviousMonth+"' class='linksCalendar_'>&lt;</a>");

	oRowLayout.push("</td>");
	oRowLayout.push("<td align='center' valign='middle'>");
	oRowLayout.push(sCurrentMonth);
	oRowLayout.push("</td>");
	oRowLayout.push("<td align='center' valign='middle' width='15'>");
	oRowLayout.push("<a href=\"javascript:_fnPartialShowAllMonths('"+iIndex+"')\" title='Select Month' class='linksCalendar_' style='font-size:10px'>v</a></td>");
	oRowLayout.push("<td align='center' valign='middle' width='15'>");

	if(sNextMonth == undefined)
	{
		sNextMonth = _fnPartialGetCalendarMonth(0);
	}
	oRowLayout.push("<a href=\"javascript:_fnPartialGetSelectedMonth('"+iIndex+"', '"+(iMonth + 1)+"')\"");
	oRowLayout.push(" title='Next Month "+sNextMonth+"' class='linksCalendar_'>&gt;</a>");

	oRowLayout.push("</td>");
	oRowLayout.push("</tr>");
	oRowLayout.push("</table>");

	oRowLayout.push("</td>");
	oRowLayout.push("</tr>");
	
	return oRowLayout.join('');
}


function _fnPartialGetCalendarRows(iIndex)
{
   	var oCalendarArray	= oGlobalArray[iIndex];
	var oRowLayout 		= new Array();

	oRowLayout.push("<tr>");

	for(counter = 0; counter < oCalendarArray['Day'].length; counter++)
	{
		oRowLayout.push("<td align='center' valign='middle' class='daysHeadingCell_'>");
		oRowLayout.push(oCalendarArray['Day'][counter].substring(0, 2) + "</td>");
	}

	oRowLayout.push("</tr>");

	var oDate		= new Date();
	var iCurrYear	= oDate.getFullYear();
	var iCurrMonth	= oDate.getMonth();
	var iCurrDate	= oDate.getDate();
	
		
	var iDayElapse	= (60 * 60 * 24 * 1000) * oCalendarArray['Elapse']; //No of Day
	var iExpiryDate	= window.parseInt(oDate.getTime()) + iDayElapse;
	var iDayLimit	= (60 * 60 * 24 * 1000) * oCalendarArray['Limit']; //No of Day
	var iLimitDate	= window.parseInt(oDate.getTime()) + iDayLimit;
	
	var iYear	= oCalendarArray['Date'].getFullYear();
	var iMonth	= oCalendarArray['Date'].getMonth();
	
	var oTmpDate	= new Date();				
	oTmpDate.setDate(1);
	oTmpDate.setMonth(iMonth);
	oTmpDate.setFullYear(iYear);
	
	var iFirstDay			= oTmpDate.getDay();
	var iNumberOfDays		= _fnPartialGetDaysCount(iMonth, iYear);
	var iDaysLoopCounter	= Math.ceil((iFirstDay + iNumberOfDays) / oCalendarArray['Day'].length);

	var iCellCounter = 0;
	var iDateCounter = 0;
	var iCalendarDay = 0;
	
	for(counter = 0; counter < iDaysLoopCounter; counter++)
	{
		oRowLayout.push("<tr>");
		for(count = 0; count < oCalendarArray['Day'].length; count++)
		{
			if(iCellCounter < iFirstDay || iDateCounter >= iNumberOfDays)
			{
				oRowLayout.push("<td align='center' valign='middle' class='blankCell_'>");
				oRowLayout.push("&nbsp;</td>");
			}
			else
			{
				iDateCounter++;
				iCalendarDay = iDateCounter;
				
				oTmpDate.setDate(iDateCounter);
				
				if(oCalendarArray['Expiry'] == true && oCalendarArray['Restrict'] == true) //for Range
				{
					if(iExpiryDate <= oTmpDate.getTime() && iLimitDate >= oTmpDate.getTime())
					{
					    if(iYear == iCurrYear && iMonth == iCurrMonth && iDateCounter == iCurrDate)
							oRowLayout.push("<td class='todayDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='todayDateCell_'");
						else if(count == 0)	
							oRowLayout.push("<td class='sundayDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='sundayDateCell_'");
						else
							oRowLayout.push("<td class='normalDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='normalDateCell_'");
					
						oRowLayout.push(" onclick=\"_fnPartialAssignDate('"+iIndex+"', this.innerHTML)\"");
						oRowLayout.push(">" + iDateCounter + "</td>");
					}
					else
					{
						oRowLayout.push("<td align='center' valign='middle' class='disabledCell_'>");
						oRowLayout.push(iDateCounter + "</td>");
					}	
				}
				else if(oCalendarArray['Expiry'] == true) //for Expiry
				{
					if(iExpiryDate <= oTmpDate.getTime())
					{
						if(iYear == iCurrYear && iMonth == iCurrMonth && iDateCounter == iCurrDate)
							oRowLayout.push("<td class='todayDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='todayDateCell_'");
						else if(count == 0)	
							oRowLayout.push("<td class='sundayDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='sundayDateCell_'");
						else
							oRowLayout.push("<td class='normalDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='normalDateCell_'");
					
						oRowLayout.push(" onclick=\"_fnPartialAssignDate('"+iIndex+"', this.innerHTML)\"");
						oRowLayout.push(">" + iDateCounter + "</td>");
					}
					else
					{
						oRowLayout.push("<td align='center' valign='middle' class='disabledCell_'>");
						oRowLayout.push(iDateCounter + "</td>");
					}	
				}
				else if(oCalendarArray['Restrict'] == true) //for Limit
				{
					if(iLimitDate >= oTmpDate.getTime())
					{
						if(iYear == iCurrYear && iMonth == iCurrMonth && iDateCounter == iCurrDate)
							oRowLayout.push("<td class='todayDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='todayDateCell_'");
						else if(count == 0)	
							oRowLayout.push("<td class='sundayDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='sundayDateCell_'");
						else
							oRowLayout.push("<td class='normalDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='normalDateCell_'");
					
						oRowLayout.push(" onclick=\"_fnPartialAssignDate('"+iIndex+"', this.innerHTML)\"");
						oRowLayout.push(">" + iDateCounter + "</td>");
					}
					else
					{
						oRowLayout.push("<td align='center' valign='middle' class='disabledCell_'>");
						oRowLayout.push(iDateCounter + "</td>");
					}	
				}
				else
				{
				    if(iYear == iCurrYear && iMonth == iCurrMonth && iDateCounter == iCurrDate && oIsPartialDate != "1")
				        oRowLayout.push("<td class='todayDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='todayDateCell_'");
				    else if(iDateCounter == oDBDate && oIsPartialDate == "1")
				        oRowLayout.push("<td class='todayDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='todayDateCell_'");
				    else if (iYear == iCurrYear && iMonth == iCurrMonth && iDateCounter == iCurrDate)
				        oRowLayout.push("<td class='todayDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='todayDateCell_'");
					else if(count == 0)	
						oRowLayout.push("<td class='sundayDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='sundayDateCell_'");
					else
						oRowLayout.push("<td class='normalDateCell_' onMouseOver=this.className='dateOver_' onMouseOut=this.className='normalDateCell_'");
			
					oRowLayout.push(" onclick=\"_fnPartialAssignDate('"+iIndex+"', this.innerHTML)\"");
					oRowLayout.push(">" + iDateCounter + "</td>");
				}	
			}

			iCellCounter++;
		}
		oRowLayout.push("</tr>");
	}
	return oRowLayout.join('');
}

function _fnPartialGetSelectedYear(iIndex, iYear)
{
	var oCalendarArray		= oGlobalArray[iIndex];
	var oDate				= oCalendarArray['Date'];

	oDate.setFullYear(iYear);
	oCalendarArray['Date']	= oDate;
	oGlobalArray[iIndex]	= oCalendarArray;
	_fnPartialCreateCalendar(iIndex);
	oCalendarArray			= null;
}

function _fnPartialGetSelectedMonth(iIndex, iMonth)
{
	var oCalendarArray		= oGlobalArray[iIndex];
	var oDate				= oCalendarArray['Date'];
	
	if(Number(oDate.getDate()) == 31)
		oDate.setDate(oDate.getDate()+1)
	else
		oDate.setMonth(iMonth);

	oCalendarArray['Date']	= oDate;
	oGlobalArray[iIndex]	= oCalendarArray;
	_fnPartialCreateCalendar(iIndex);
	oCalendarArray			= null;
}


function _fnPartialShowYears(iIndex, sPrevious, sNext) {
    var oCalendarArray = oGlobalArray[iIndex];
    var iRecordPerRow = 3;
    var iRowCounter = 0;
    var iYears = 12;
    var iCurrentYear;

    if (sPrevious == undefined && sNext == undefined) {
        iCurrentYear = oCalendarArray['Date'].getFullYear();
    }
    else {
        iCurrentYear = (sPrevious == undefined) ? sNext : sPrevious;
    }

    iCurrentYear = parseInt(iCurrentYear, 10);

    if (iCurrentYear < iStartYear) iCurrentYear = iStartYear;        // Set here for year Range
    else if(iCurrentYear > iEndYear) iCurrentYear = iEndYear;

    sPrevious = iCurrentYear - 12;
    sNext = iCurrentYear + 12;


    var oLayout = new Array();

    oLayout.push(_fnPartialGetTitleRow(iIndex));
    oLayout.push(_fnPartialGetYearRow(iIndex));
    oLayout.push(_fnPartialGetSelectedYearRows(iIndex, sPrevious, sNext));

    for (iCounter = 0; iCounter < iYears; iCounter++) {
        if (iRowCounter % iRecordPerRow == 0) oLayout.push("<tr>");

        oLayout.push("<td width='" + Math.floor((iYears / iRecordPerRow) * 100) + "' class='yearCell_' onmouseover=\"this.className='yearOver_'\" onmouseout=\"this.className='yearCell_'\" onclick=\"_fnPartialGetSelectedYear('" + iIndex + "', this.innerHTML)\">");
        oLayout.push(iCurrentYear + "</td>");

        iCurrentYear++;
        iRowCounter++;
        if (iRowCounter % iRecordPerRow == 0) oLayout.push("</tr>");
    }

    oLayout.push("</table>");

    oCalendarArray['Div'].innerHTML = oLayout.join('');
    oCalendarArray['Div'].style.display = 'inline';
    oCalendarArray, iRecordPerRow, iRowCounter, iYears, iCurrentYear, oLayout = null;
}


function _fnPartialGetSelectedYearRows(iIndex, sPrevious, sNext)
{
	var oCalendarArray	= oGlobalArray[iIndex];
	var oLayout			= new Array();

	oLayout.push("<tr>");
	oLayout.push("<td align='center' valign='middle' colspan='"+oCalendarArray['Day'].length+"' class='monthHeadingRow'>");

	oLayout.push("<table cellspacing='0' cellpadding='1' border='0' width='100%'>");
	oLayout.push("<tr class='monthHeadingRow_'>");

	oLayout.push("<td align='center' valign='middle' width='15'>");
	oLayout.push("<a href=\"javascript:_fnPartialShowYears('"+iIndex+"', '"+sPrevious+"', undefined)\"");
	oLayout.push(" title='Previous 15 Years' class='linksCalendar_'>&lt;</a>");
	oLayout.push("</td>");

	oLayout.push("<td align='center' valign='middle'>Select Year</td>");
	oLayout.push("<td align='center' valign='middle' width='15'>");
	oLayout.push("<a href=\"javascript:_fnPartialShowYears('"+iIndex+"', undefined, '"+sNext+"')\"");
	oLayout.push(" title='Next 15 Years' class='linksCalendar_'>&gt;</a>");
	oLayout.push("</td>");

	oLayout.push("</tr>");
	oLayout.push("</table>");

	oLayout.push("</td>");
	oLayout.push("</tr>");

	return oLayout.join('');
}


function _fnPartialShowAllMonths(iIndex)
{
	var oCalendarArray	= oGlobalArray[iIndex];
	var iRecordPerRow	= 3;
	var iRowCounter		= 0;
	var iMonths			= 12;

	var oLayout			= new Array();

	oLayout.push(_fnPartialGetTitleRow(iIndex));
	oLayout.push(_fnPartialGetYearRow(iIndex));
	oLayout.push(_fnPartialGetMonthRow(iIndex));

	for(iCounter = 0; iCounter < iMonths; iCounter++)
	{
		if(iRowCounter % iRecordPerRow == 0) oLayout.push("<tr>");

		oLayout.push("<td width='"+Math.floor((iMonths / iRecordPerRow) * 100)+"' class='monthCell_' onmouseover=\"this.className='monthOver_'\" onmouseout=\"this.className='monthCell_'\" onclick=\"_fnPartialGetSelectedMonth('"+iIndex+"', _fnPartialGetMonthNumber(this.innerHTML))\">");
        oLayout.push(_fnPartialGetCalendarMonth(iCounter).substring(0,3) + "</td>");

		iRowCounter++;
		if(iRowCounter % iRecordPerRow == 0) oLayout.push("</tr>");
	}

	oLayout.push("</table>");

	oCalendarArray['Div'].innerHTML		= oLayout.join('');
	oCalendarArray['Div'].style.display	= 'inline';
	oCalendarArray, iRecordPerRow, iRowCounter, iMonths, oLayout = null;
}


function _fnPartialAssignDate(iIndex, sDay) {
   	var oCalendarArray	= oGlobalArray[iIndex];
	var oDay			= oCalendarArray['Day'];
	var oDate			= oCalendarArray['Date'];
	oDate.setDate(sDay);
	var	oDateFormat		= new Array();
	var sMonth			= oDate.getMonth();
	var sDate			= oDate.getDate();
	var sHours			= oDate.getHours();
	var sMinutes		= oDate.getMinutes();
	var sSeconds		= oDate.getSeconds();
	
	sMonth				= (++sMonth) < 10 ? '0' + sMonth : sMonth;
	sDate				= sDate < 10 ? '0' + sDate : sDate;
	sHours				= sHours < 10 ? '0' + sHours : sHours;
	sMinutes			= sMinutes < 10 ? '0' + sMinutes : sMinutes;
	sSeconds			= sSeconds < 10 ? '0' + sSeconds : sSeconds;
	
	oDateFormat['FullYear']			= String(oDate.getFullYear());
	oDateFormat['Year']				= oDateFormat['FullYear'].substring(2,4);
	oDateFormat['FullMonthName']	= _fnPartialGetCalendarMonth(oDate.getMonth());
	oDateFormat['MonthName']		= oDateFormat['FullMonthName'].substring(0,3);
	oDateFormat['Month']			= sMonth;
	oDateFormat['Date']				= sDate;
	oDateFormat['FullDay']			= oDay[oDate.getDay()];
	oDateFormat['Day']				= oDateFormat['FullDay'].substring(0, 3);
	oDateFormat['Hours']			= sHours;
	oDateFormat['Minutes']			= sMinutes;
	oDateFormat['Seconds']			= sSeconds;
	
	var sDateString;
	try
	{
		sDateString = fnSetDateFormat(oDateFormat);
		if(!sDateString)
		{
			//Example = 01/Jan/0000 Mmm/dd/yyyy
			sDateString = oDateFormat['Date'] +"/"+ oDateFormat['MonthName'] +"/"+ oDateFormat['FullYear'];
		}
	}
	catch(e)
	{
		sDateString = oDateFormat['FullYear'] +"-"+ oDateFormat['Month'] +"-"+ oDateFormat['Date'];
	}
	
	oCalendarArray['Input'].value = sDateString;
	
	if(oCalendarArray['Drop'])
		_fnPartialShowsSelects(iIndex);
	
	//if(oCalendarArray['Close'])
	_fnPartialCloseCalendar(iIndex);

	if (document.getElementById(oInputID).onblur)
	    document.getElementById(oInputID).onblur();
}


//**********************************************************

function _fnPartialAddCalendarArray(oCalendarArray)
{
	var iArrayIndex = oGlobalArray.length;
	oGlobalArray.push(oCalendarArray);
	return iArrayIndex;
}

function _fnPartialGetValue(sCustom, sValue)
{
	try
	{
		var oValue;
		var oCustom = sCustom.split(',');
		for(var iCounter = 0; iCounter < oCustom.length; iCounter++)
		{
			oValue = oCustom[iCounter].split('=');
			if(oValue[0] == sValue)
				return oValue[1];
		}
	}
	catch(e)
	{
		return null;
	}
}


function _fnPartialClearValue(iIndex)
{
	var oCalendarArray	= oGlobalArray[iIndex];
	var oInput			= oCalendarArray['Input'];
	oInput.value		= '';
}


function _fnPartialCloseCalendar(iIndex)
{
	var oCalendarArray		= oGlobalArray[iIndex];
	var oDiv				= oCalendarArray['Div'];
	
	if(oCalendarArray['Drop'])
		_fnPartialShowsSelects(iIndex);
		
	oDiv.innerHTML			= '';
	oDiv.style.display		= 'none';
	oGlobalArray[iIndex]	= null;
}

function _fnPartialShowsSelects(iIndex)
{
	var oCalendarArray		= oGlobalArray[iIndex];
	var oSelects			= oCalendarArray['Selects'];
	for(var counter = 0; counter < oSelects.length; counter++)
	{
		oSelects[counter].style.display = 'inline';
	}
}

var iCounterIndex = 500;
function _fnPartialMoveDivAbove(iIndex)
{
	var oCalendarArray	= oGlobalArray[iIndex];
	var oDiv			= oCalendarArray['Div'];
	oDiv.style.zIndex	= ++iCounterIndex;
}



function _fnPartialShowStatus(sMsg)
{
	window.status = sMsg;
	return false;
}



function _fnPartialGetWeekDays()
{
	var oDays = new Array();

	oDays.push('Sunday');
	oDays.push('Monday');
	oDays.push('Tuesday');
	oDays.push('Wednesday');
	oDays.push('Thursday');
	oDays.push('Friday');
	oDays.push('Saturday');

	return oDays;
}



function _fnPartialGetCalendarMonth(iMonth)
{
	var oMonths = new Array();

	oMonths.push('January');
	oMonths.push('February');
	oMonths.push('March');
	oMonths.push('April');
	oMonths.push('May');
	oMonths.push('June');
	oMonths.push('July');
	oMonths.push('August');
	oMonths.push('September');
	oMonths.push('October');
	oMonths.push('November');
	oMonths.push('December');
	
	return oMonths[iMonth];
}



function _fnPartialGetMonthNumber(sMonthName) {
    var oMonths = new Array();

    oMonths['Jan'] = '00';
    oMonths['Feb'] = '01';
    oMonths['Mar'] = '02';
    oMonths['Apr'] = '03';
    oMonths['May'] = '04';
    oMonths['Jun'] = '05';
    oMonths['Jul'] = '06';
    oMonths['Aug'] = '07';
    oMonths['Sep'] = '08';
    oMonths['Oct'] = '09';
    oMonths['Nov'] = '10';
    oMonths['Dec'] = '11';
    oMonths['99'] = '99';


    return oMonths[sMonthName];
}

function _fnPartialGetMonthNumberForPartialDate(sMonthNum) {
    var oMonths = new Array();
    oMonths['01'] = 'Jan';
    oMonths['02'] = 'Feb';
    oMonths['03'] = 'Mar';
    oMonths['04'] = 'Apr';
    oMonths['05'] = 'May';
    oMonths['06'] = 'Jun';
    oMonths['07'] = 'Jul';
    oMonths['08'] = 'Aug';
    oMonths['09'] = 'Sep';
    oMonths['10'] = 'Oct';
    oMonths['11'] = 'Nov';
    oMonths['12'] = 'Dec';
    oMonths['999'] = '999';


    return oMonths[sMonthNum];
}



function _fnPartialGetDaysCount(iMonth, iYear)
{
	var oDaysCount = new Array();

	oDaysCount.push(31);
	oDaysCount.push(_fnPartialIsLeapYear(iYear) ? 29 : 28);
	oDaysCount.push(31);
	oDaysCount.push(30);
	oDaysCount.push(31);
	oDaysCount.push(30);
	oDaysCount.push(31);
	oDaysCount.push(31);
	oDaysCount.push(30);
	oDaysCount.push(31);
	oDaysCount.push(30);
	oDaysCount.push(31);

	return oDaysCount[iMonth];
}


function _fnPartialIsLeapYear(iYear)
{
	var bReturnValue;
	((iYear%4 == 0) && (iYear%100 != 0) || (iYear%400 == 0)) ? bReturnValue = true : bReturnValue = false;
	return bReturnValue;
}


//Drag
var Drag = {

	obj : null,

	init : function(o, oRoot, minX, maxX, minY, maxY, bSwapHorzRef, bSwapVertRef, fXMapper, fYMapper)
	{
		//o.onmousedown	= Drag.start;

		o.hmode			= bSwapHorzRef ? false : true ;
		o.vmode			= bSwapVertRef ? false : true ;

		o.root = oRoot && oRoot != null ? oRoot : o ;

		if (o.hmode  && isNaN(parseInt(o.root.style.left  ))) o.root.style.left   = "0px";
		if (o.vmode  && isNaN(parseInt(o.root.style.top   ))) o.root.style.top    = "0px";
		if (!o.hmode && isNaN(parseInt(o.root.style.right ))) o.root.style.right  = "0px";
		if (!o.vmode && isNaN(parseInt(o.root.style.bottom))) o.root.style.bottom = "0px";

		o.minX	= typeof minX != 'undefined' ? minX : null;
		o.minY	= typeof minY != 'undefined' ? minY : null;
		o.maxX	= typeof maxX != 'undefined' ? maxX : null;
		o.maxY	= typeof maxY != 'undefined' ? maxY : null;

		o.xMapper = fXMapper ? fXMapper : null;
		o.yMapper = fYMapper ? fYMapper : null;

		//o.root.onDragStart	= new Function();
		//o.root.onDragEnd	= new Function();
		//o.root.onDrag		= new Function();
	},

	start : function(e)
	{
		var o = Drag.obj = this;
		e = Drag.fixE(e);
		var y = parseInt(o.vmode ? o.root.style.top  : o.root.style.bottom);
		var x = parseInt(o.hmode ? o.root.style.left : o.root.style.right );
		//o.root.onDragStart(x, y);

		o.lastMouseX	= e.clientX;
		o.lastMouseY	= e.clientY;

		if (o.hmode) {
			if (o.minX != null)	o.minMouseX	= e.clientX - x + o.minX;
			if (o.maxX != null)	o.maxMouseX	= o.minMouseX + o.maxX - o.minX;
		} else {
			if (o.minX != null) o.maxMouseX = -o.minX + e.clientX + x;
			if (o.maxX != null) o.minMouseX = -o.maxX + e.clientX + x;
		}

		if (o.vmode) {
			if (o.minY != null)	o.minMouseY	= e.clientY - y + o.minY;
			if (o.maxY != null)	o.maxMouseY	= o.minMouseY + o.maxY - o.minY;
		} else {
			if (o.minY != null) o.maxMouseY = -o.minY + e.clientY + y;
			if (o.maxY != null) o.minMouseY = -o.maxY + e.clientY + y;
		}

		document.onmousemove	= Drag.drag;
		document.onmouseup	= Drag.end;

		return false;
	},

	drag : function(e)
	{
		e = Drag.fixE(e);
		var o = Drag.obj;

		var ey	= e.clientY;
		var ex	= e.clientX;
		var y = parseInt(o.vmode ? o.root.style.top  : o.root.style.bottom);
		var x = parseInt(o.hmode ? o.root.style.left : o.root.style.right );
		var nx, ny;

		if (o.minX != null) ex = o.hmode ? Math.max(ex, o.minMouseX) : Math.min(ex, o.maxMouseX);
		if (o.maxX != null) ex = o.hmode ? Math.min(ex, o.maxMouseX) : Math.max(ex, o.minMouseX);
		if (o.minY != null) ey = o.vmode ? Math.max(ey, o.minMouseY) : Math.min(ey, o.maxMouseY);
		if (o.maxY != null) ey = o.vmode ? Math.min(ey, o.maxMouseY) : Math.max(ey, o.minMouseY);

		nx = x + ((ex - o.lastMouseX) * (o.hmode ? 1 : -1));
		ny = y + ((ey - o.lastMouseY) * (o.vmode ? 1 : -1));

		if (o.xMapper)		nx = o.xMapper(y)
		else if (o.yMapper)	ny = o.yMapper(x)

		Drag.obj.root.style[o.hmode ? "left" : "right"] = nx + "px";
		Drag.obj.root.style[o.vmode ? "top" : "bottom"] = ny + "px";
		Drag.obj.lastMouseX	= ex;
		Drag.obj.lastMouseY	= ey;

		//Drag.obj.root.onDrag(nx, ny);
		return false;
	},

	end : function()
	{
		document.onmousemove = null;
		document.onmouseup   = null;
		//Drag.obj.root.onDragEnd(	parseInt(Drag.obj.root.style[Drag.obj.hmode ? "left" : "right"]), 
		//				parseInt(Drag.obj.root.style[Drag.obj.vmode ? "top" : "bottom"]));
		Drag.obj = null;
	},

	fixE : function(e)
	{
		if (typeof e == 'undefined') e = window.event;
		if (typeof e.layerX == 'undefined') e.layerX = e.offsetX;
		if (typeof e.layerY == 'undefined') e.layerY = e.offsetY;
		return e;
	}
	
};
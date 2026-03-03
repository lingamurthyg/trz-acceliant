<%@ Page Language="C#" AutoEventWireup="true" Title="Patient Registration View Page" MasterPageFile="../EproSite.master" Inherits="Acceliant.EPRO.Registration.PatientRegistrationView" Codebehind="PatientRegistrationView.aspx.cs" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
    <title>EPRo - My Profile</title>
    <link href="../Styles/calendar.css" rel="stylesheet" type="text/css" />
     <script language="javascript" type="text/javascript">

         var MblReqMsg = '<%= MblReqMsg %>';
         var VldMblMsg = '<%= VldMblMsg %>';
         var MailReqMsg = '<%= MailReqMsg %>';
         var VlMailMsg = '<%= VlMailMsg %>';

         var lastnamealphbets = '<%= lastnamealphbets %>';
         var lastnamereq = '<%= lastnamereq %>';
         var firstnamealphbets = '<%= firstnamealphbets %>';
         var firstnamereq = '<%= firstnamereq %>';
         var initialalphbets = '<%= initialalphbets %>';
         var cityalphbets = '<%= cityalphbets %>';
         var statealphbets = '<%= statealphbets %>';
         var valmsgzip = '<%= valmsgzip %>';
         var valmsghomephone = '<%= valmsghomephone %>';
         var valmsgworkphone = '<%= valmsgworkphone %>';
         var valmsgprefmsgphone = '<%= valmsgprefmsgphone %>';
         var valmsgssn = '<%= valmsgssn %>';
         var valmsgdateformat_ddmmmyyyy = '<%= valmsgdateformat_ddmmmyyyy %>';
         var valmsgdobfutedate = '<%= valmsgdobfutedate %>';
         var noofquestioninnumber = '<%= noofquestioninnumber %>';

         var controlPrefix = "MainContent_";

         function HasSpecialCharacters(pValue) {
             re = /[\&\?\!\%\<\>\=\+\;\(\)\'\"\.\`\#\$\*\,\[\]\_\\\{\}\-\/\:\@\~\^\|]/gi;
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
         function HasSpecialCharactersforZip(pValue) {
             re = /[\&\?\%\<\>\=\+\;\(\)\'\"\.\`\#\$\*\,\[\]\_\\\{\}\/\:\@\~\^\|]/gi;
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
         function IsNumeric(temp) {
             re = /[0-9]/gi;

             var actualValue = temp;
             newstr = temp.replace(re, "");
             //alert(newstr.length);
             if (newstr.length == actualValue.length)
                 return true;
             else
                 return false;
         }

         function Validate() {
             var message = "";
             var blnFlag = false;
             var regEx;
             if (document.getElementById(controlPrefix + "txtMobile").value == "") {
                 //message = "Mobile number is Required. \r\n";
                 message = MblReqMsg + "\r\n";
             }
             else {
                 //regEx = /^[\0-9\-]+$/;
                 regEx = /^(\d*)$/;
                 blnFlag = regEx.test(document.getElementById(controlPrefix + "txtMobile").value);
                 if (!blnFlag) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtMobile").focus();
                     }
                     //message = message + "Mobile number should contain only numbers.\r\n";
                     message = message + VldMblMsg + "\r\n";

                 }
             }
             var mailId = document.getElementById(controlPrefix + "txtMailID");
             if (mailId.value == "") {
                 if (message == "") {
                     document.getElementById(controlPrefix + "txtMailID").focus();
                 }
                 //message = message + "Mail ID is Required. \r\n";
                 message = message + MailReqMsg + "\r\n";
             }
             else {
                 regEx = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z]{2,4})+$/; ;
                 blnFlag = regEx.test(mailId.value);
                 if (!blnFlag) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtMailID").focus();
                     }
                     //message = message + "Please enter valid MailID. \r\n";
                     message = message + VlMailMsg + "\r\n";
                 }
             }

               regEx = /^[a-zA-Z ']+$/;
             //regEx = /^(?!(\d))(?![\-\!\@\#\$\%\^\&\*\(\)\+\_\|\:\?\>\<\;\.\/\,\"\{\}\[\]\=\~\`\\]).*$/;

             var validationValue = document.getElementById(controlPrefix + "txtLastName").value;
             var blnFlag;
             var blnNum;
             if (Trim(validationValue) != "") {
                 //  blnFlag = regEx.test(validationValue);
                 blnFlag = HasSpecialCharacters(validationValue);
                 blnNum = IsNumeric(validationValue);
                 if ((blnFlag == false) || (blnNum == false)) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtLastName").focus();
                     }
                     message = message + lastnamealphbets + "\r\n";
                 }
             }
             else {
                 if (message == "") {
                     document.getElementById(controlPrefix + "txtLastName").focus();
                 }
                 message = message + lastnamereq +"\r\n";
             }
             validationValue = document.getElementById(controlPrefix + "txtFirstName").value;
             if (Trim(validationValue) != "") {
                 // blnFlag = regEx.test(validationValue);
                 blnFlag = HasSpecialCharacters(validationValue);
                 blnNum = IsNumeric(validationValue);
                 if ((blnFlag == false) || (blnNum == false)) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtFirstName").focus();
                     }
                     message = message + firstnamealphbets +"\r\n";
                 }
             }
             else {
                 if (message == "") {
                     document.getElementById(controlPrefix + "txtFirstName").focus();
                 }
                 message = message + firstnamereq +"\r\n";
             }
             regEx = /^[a-zA-Z .']+$/;
            // regEx = /^(?!(\d))(?![\-\!\@\#\$\%\^\&\*\(\)\+\_\|\:\?\>\<\;\/\,\"\{\}\[\]\=\~\`\\]).*$/;

             validationValue = document.getElementById(controlPrefix + "txtInitial").value;
             if (Trim(validationValue) != "") {
                 //blnFlag = regEx.test(validationValue);
                 blnFlag = HasSpecialCharacters(validationValue);
                 blnNum = IsNumeric(validationValue);
                 if ((blnFlag == false) || (blnNum == false)) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtInitial").focus();
                     }
                     message = message + initialalphbets +"\r\n";
                 }
             }
             regEx = /^[a-zA-Z ]+$/;
            // regEx = /^(?!(\d))(?![\-\!\@\#\$\%\^\&\*\(\)\+\_\|\:\?\>\<\;\.\'\/\,\"\{\}\[\]\=\~\`\\]).*$/;

             validationValue = document.getElementById(controlPrefix + "txtCity").value;
             if (Trim(validationValue) != "") {
                 // blnFlag = regEx.test(validationValue);
                 blnFlag = HasSpecialCharacters(validationValue);
                 blnNum = IsNumeric(validationValue);
                 if ((blnFlag == false) || (blnNum == false)) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtCity").focus();
                     }
                     message = message + cityalphbets +"\r\n";
                 }
             }
             validationValue = document.getElementById(controlPrefix + "txtState").value;
             if (Trim(validationValue) != "") {
                 blnFlag = HasSpecialCharacters(validationValue);
                 blnNum = IsNumeric(validationValue);
                 if ((blnFlag == false) || (blnNum == false)) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtState").focus();
                     }
                     message = message + statealphbets +"\r\n";
                 }
             }

             regEx =/^[-0-9a-zA-Z ]+$/;
             validationValue = document.getElementById(controlPrefix + "txtZIP").value;
             if (Trim(validationValue) != "") {
                 //blnFlag = regEx.test(validationValue);
                 blnFlag = HasSpecialCharactersforZip(validationValue);
                 if (!blnFlag) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtZIP").focus();
                     }
                     message = message + valmsgzip +"\r\n";
                 }
             }

             regEx = /^[0-9 -]+$/;
             validationValue = document.getElementById(controlPrefix + "txtHomePhone").value;
             if (Trim(validationValue) != "") {
                 blnFlag = regEx.test(validationValue);
                 if (!blnFlag) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtHomePhone").focus();
                     }
                     message = message + valmsghomephone + "\r\n";
                 }
             }
             validationValue = document.getElementById(controlPrefix + "txtWorkPhone").value;
             if (Trim(validationValue) != "") {
                 blnFlag = regEx.test(validationValue);
                 if (!blnFlag) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtWorkPhone").focus();
                     }
                     message = message + valmsgworkphone +"\r\n";
                 }
             }

             validationValue = document.getElementById(controlPrefix + "txtPrefMsgPhone").value;
             if (Trim(validationValue) != "") {
                 blnFlag = regEx.test(validationValue);
                 if (!blnFlag) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtPrefMsgPhone").focus();
                     }
                     message = message + valmsgprefmsgphone + "\r\n";
                 }
             }

             regEx = /^[0-9]+$/;
             validationValue = document.getElementById(controlPrefix + "txtSSN").value;
             if (Trim(validationValue) != "") {
                 blnFlag = regEx.test(validationValue);
                 if (!blnFlag) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtSSN").focus();
                     }
                     message = message + valmsgssn + "\r\n";
                 }
             }
             validationValue = document.getElementById(controlPrefix + "txtEditNoOfQuestions").value;
             if (Trim(validationValue) != "") {
                 blnFlag = regEx.test(validationValue);
                 if (!blnFlag) {
                     if (message == "") {
                         document.getElementById(controlPrefix + "txtEditNoOfQuestions").focus();
                     }
                     message = message + noofquestioninnumber +"\r\n";
                 }
             }
             regEx = /^(\d|\d\d)-(Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)(-\d{4})?$/;
             validationValue = document.getElementById("txtPatientDOB").value;
             if (Trim(validationValue) != "") {
                 blnFlag = regEx.test(validationValue);
                 if (!blnFlag) {
                     message = message + valmsgdateformat_ddmmmyyyy +"\r\n";
                 }
                 else {
                     var dt = new Date();
                     var dob = validationValue.split('-');
                     var mon;
                     if (dob[1] == "Jan") {
                         mon = "01";
                     }
                     else if (dob[1] == "Feb") {
                         mon = "02";
                     }
                     else if (dob[1] == "Mar") {
                         mon = "03";
                     }
                     else if (dob[1] == "Apr") {
                         mon = "04";
                     }
                     else if (dob[1] == "May") {
                         mon = "05";
                     }
                     else if (dob[1] == "Jun") {
                         mon = "06";
                     }
                     else if (dob[1] == "Jul") {
                         mon = "07";
                     }
                     else if (dob[1] == "Aug") {
                         mon = "08";
                     }
                     else if (dob[1] == "Sep") {
                         mon = "09";
                     }
                     else if (dob[1] == "Oct") {
                         mon = "10";
                     }
                     else if (dob[1] == "Nov") {
                         mon = "11";
                     }
                     else if (dob[1] == "Dec") {
                         mon = "12";
                     }
                     var isFutureDate = false;
                     if (parseInt(dob[2]) > dt.getFullYear()) 
                     {
                         isFutureDate = true;
                     }
                     else if (parseInt(dob[2]) == dt.getFullYear()) 
                     {
                         if (parseInt(mon) > (dt.getMonth() + 1)) 
                         {
                             isFutureDate = true;
                         }
                         else if (parseInt(mon) == (dt.getMonth() + 1)) 
                         {
                             var dt1;
                             if (dob[0].substring(0, 1) == "0") 
                             {
                                 dt1 = dob[0].substring(1, 2);
                             }
                             else {
                                 dt1 = dob[0];
                             }
                             if (parseInt(dt1) > dt.getDate()) {
                                 isFutureDate = true;
                             }
                             else if (parseInt(dt1) == dt.getDate()) 
                             {
                                 isFutureDate = false;
                             }
                             else 
                             {
                                 isFutureDate = false;
                             }
                         }
                         else 
                         {
                             isFutureDate = false;
                         }
                     }
                     

                     if (isFutureDate) {
                         message = message + valmsgdobfutedate + "\r\n";
                     }
                 }
             }

             if (message != "") {
                 alert(message);
                 return false;
             }
         }

         function Trim(s) {
             var m = s.match(/^\s*(\S+(\s+\S+)*)\s*$/);
             return (m == null) ? "" : m[1];
         }
         
     </script>

    <%--  Calender Script--%>
     <script language="javascript" type="text/javascript" >

         // Array of max days in month in a year and in a leap year
         monthMaxDays = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
         monthMaxDaysLeap = [31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
         hideSelectTags = [];

         function getRealYear(dateObj) {
             return (dateObj.getYear() % 100) + (((dateObj.getYear() % 100) < 39) ? 2000 : 1900);
         }

         function getDaysPerMonth(month, year) {
             /* 
             Check for leap year. These are some conditions to check year is leap year or not...
             1.Years evenly divisible by four are normally leap years, except for... 
             2.Years also evenly divisible by 100 are not leap years, except for... 
             3.Years also evenly divisible by 400 are leap years. 
             */
             if ((year % 4) == 0) {
                 if ((year % 100) == 0 && (year % 400) != 0)
                     return monthMaxDays[month];

                 return monthMaxDaysLeap[month];
             }
             else
                 return monthMaxDays[month];
         }

         function createCalender(year, month, day) {
             // current Date

             var curDate = new Date();
             var curDay = curDate.getDate();
             var curMonth = curDate.getMonth();
             var curYear = getRealYear(curDate)

             // if a date already exists, we calculate some values here
             if (!year) {
                 var year = curYear;
                 var month = curMonth;
             }

             var yearFound = 0;
             for (var i = 0; i < document.getElementById('selectYear').options.length; i++) {
                 if (document.getElementById('selectYear').options[i].value == year) {
                     document.getElementById('selectYear').selectedIndex = i;
                     yearFound = true;
                     break;
                 }
             }
             if (!yearFound) {
                 document.getElementById('selectYear').selectedIndex = 0;
                 year = document.getElementById('selectYear').options[0].value;
             }
             document.getElementById('selectMonth').selectedIndex = month;

             // first day of the month.
             var fristDayOfMonthObj = new Date(year, month, 1);
             var firstDayOfMonth = fristDayOfMonthObj.getDay();

             continu = true;
             firstRow = true;
             var x = 0;
             var d = 0;
             var trs = []
             var ti = 0;
             while (d <= getDaysPerMonth(month, year)) {
                 if (firstRow) {
                     trs[ti] = document.createElement("TR");
                     if (firstDayOfMonth > 0) {
                         while (x < firstDayOfMonth) {
                             trs[ti].appendChild(document.createElement("TD"));
                             x++;
                         }
                     }
                     firstRow = false;
                     var d = 1;
                 }
                 if (x % 7 == 0) {
                     ti++;
                     trs[ti] = document.createElement("TR");
                 }
                 if (day && d == day) {
                     var setID = 'calenderChoosenDay';
                     var styleClass = 'choosenDay';
                     var setTitle = 'this day is currently selected';
                 }
                 else if (d == curDay && month == curMonth && year == curYear) {
                     var setID = 'calenderToDay';
                     var styleClass = 'toDay';
                     var setTitle = 'this day today';
                 }
                 else {
                     var setID = false;
                     var styleClass = 'normalDay';
                     var setTitle = false;
                 }
                 var td = document.createElement("TD");
                 td.className = styleClass;
                 if (setID) {
                     td.id = setID;
                 }
                 if (setTitle) {
                     td.title = setTitle;
                 }
                 td.onmouseover = new Function('highLiteDay(this)');
                 td.onmouseout = new Function('deHighLiteDay(this)');
                 if (targetEl)
                     td.onclick = new Function('pickDate(' + year + ', ' + month + ', ' + d + ')');
                 else
                     td.style.cursor = 'default';
                 td.appendChild(document.createTextNode(d));
                 trs[ti].appendChild(td);
                 x++;
                 d++;
             }
             return trs;
         }

         function showCalender(elPos, tgtEl) {
             targetEl = false;

             if (document.getElementById(tgtEl)) {
                 targetEl = document.getElementById(tgtEl);
             }
             else {
                 if (document.forms[0].elements[tgtEl]) {
                     targetEl = document.forms[0].elements[tgtEl];
                 }
             }

             var calTable = document.getElementById('calenderTable');

             var positions = [0, 0];
             var positions = getParentOffset(elPos, positions);
             calTable.style.left = positions[0] + 'px';
             calTable.style.top = positions[1] + 'px';

             calTable.style.display = 'block';

             var matchDate = new RegExp('^\d\d-(Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)(-\d{4})?$');
             var m = matchDate.exec(targetEl.value);
             if (m == null) {
                 trs = createCalender(false, false, false);
                 showCalenderBody(trs);
             }
             else {

                 if (m[1].substr(0, 1) == 0)
                     m[1] = m[1].substr(1, 1);
                 if (m[2].substr(0, 1) == 0)
                     m[2] = m[2].substr(1, 1);
                 m[2] = m[2] - 1;
                 trs = createCalender(m[3], m[2], m[1]);
                 showCalenderBody(trs);
             }

             hideSelect(document.body, 1);
         }
         function showCalenderBody(trs) {
             var calTBody = document.getElementById('calender');
             while (calTBody.childNodes[0]) {
                 calTBody.removeChild(calTBody.childNodes[0]);
             }
             for (var i in trs) {
                 calTBody.appendChild(trs[i]);
             }
         }
         function setAlert() {
             alert('test alert');
         }
         function setYears(sy, ey) {
             // current Date

             var curDate = new Date();
             var curYear = getRealYear(curDate);
             if (sy)
                 startYear = curYear;
             if (ey)
                 endYear = curYear;
             document.getElementById('selectYear').options.length = 0;
             var j = 0;
             for (y = ey; y >= sy; y--) {
                 document.getElementById('selectYear')[j++] = new Option(y, y);
             }
         }
         function hideSelect(el, superTotal) {
             if (superTotal >= 100) {
                 return;
             }

             var totalChilds = el.childNodes.length;
             for (var c = 0; c < totalChilds; c++) {
                 var thisTag = el.childNodes[c];
                 if (thisTag.tagName == 'SELECT') {
                     if (thisTag.id != 'selectMonth' && thisTag.id != 'selectYear') {
                         var calenderEl = document.getElementById('calenderTable');
                         var positions = [0, 0];
                         var positions = getParentOffset(thisTag, positions); // nieuw
                         var thisLeft = positions[0];
                         var thisRight = positions[0] + thisTag.offsetWidth;
                         var thisTop = positions[1];
                         var thisBottom = positions[1] + thisTag.offsetHeight;
                         var calLeft = calenderEl.offsetLeft;
                         var calRight = calenderEl.offsetLeft + calenderEl.offsetWidth;
                         var calTop = calenderEl.offsetTop;
                         var calBottom = calenderEl.offsetTop + calenderEl.offsetHeight;

                         if (
					(
                         /* check if it overlaps horizontally */
						(thisLeft >= calLeft && thisLeft <= calRight)
							||
						(thisRight <= calRight && thisRight >= calLeft)
							||
						(thisLeft <= calLeft && thisRight >= calRight)
					)
						&&
					(
                         /* check if it overlaps vertically */
						(thisTop >= calTop && thisTop <= calBottom)
							||
						(thisBottom <= calBottom && thisBottom >= calTop)
							||
						(thisTop <= calTop && thisBottom >= calBottom)
					)
				) {
                             hideSelectTags[hideSelectTags.length] = thisTag;
                             thisTag.style.display = 'none';
                         }
                     }

                 }
                 else if (thisTag.childNodes.length > 0) {
                     hideSelect(thisTag, (superTotal + 1));
                 }
             }
         }
         function closeCalender() {
             for (var i = 0; i < hideSelectTags.length; i++) {
                 hideSelectTags[i].style.display = 'block';
             }
             hideSelectTags.length = 0;
             document.getElementById('calenderTable').style.display = 'none';
         }
         function highLiteDay(el) {
             el.className = 'hlDay';
         }
         function deHighLiteDay(el) {
             if (el.id == 'calenderToDay')
                 el.className = 'toDay';
             else if (el.id == 'calenderChoosenDay')
                 el.className = 'choosenDay';
             else
                 el.className = 'normalDay';
         }
         function pickDate(year, month, day) {
             month++;
             day = day < 10 ? '0' + day : day;
             month = month < 10 ? '0' + month : month;
             if (!targetEl) {
                 alert('target for date is not set yet');
             }
             else {
                 var mon;
                 if (month == "01") {
                     mon = "Jan";
                 }
                 else if (month == "02") {
                     mon = "Feb";
                 }
                 else if (month == "03") {
                     mon = "Mar";
                 }
                 else if (month == "04") {
                     mon = "Apr";
                 }
                 else if (month == "05") {
                     mon = "May";
                 }
                 else if (month == "06") {
                     mon = "Jun";
                 }
                 else if (month == "07") {
                     mon = "Jul";
                 }
                 else if (month == "08") {
                     mon = "Aug";
                 }
                 else if (month == "09") {
                     mon = "Sep";
                 }
                 else if (month == "10") {
                     mon = "Oct";
                 }
                 else if (month == "11") {
                     mon = "Nov";
                 }
                 else if (month == "12") {
                     mon = "Dec";
                 }
                 targetEl.value = day + '-' + mon + '-' + year;
                 // targetEl.NumberFormat = "mmmm dd, yyyy"
                 closeCalender();
             }
         }
         function getParentOffset(el, positions) {
             positions[0] += el.offsetLeft;
             positions[1] += el.offsetTop;
             if (el.offsetParent)
                 positions = getParentOffset(el.offsetParent, positions);
             return positions;
         }
        

     </script>
 </asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <h2>
        <asp:Label ID="lblPatientPrifile" runat="server"> </asp:Label> </h2>
    <p>
    </p>
    <div>
        <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
    </div>
    <div>
        <asp:MultiView ID="mvProfile" runat="server" ActiveViewIndex="0">
            <asp:View ID="DispView" runat="server">
                <table width="100%" border="0" cellspacing="0" cellpadding="0" class="font2" id="Table5">
                    <tr>
                        <th width="2%" background="../../image/createpanel_tab_left.png" scope="col" height="18">
                        </th>
                        <th width="38%" background="../../image/createpanel_tab_bg.png" class="EPROSubheader">
                            <asp:Label ID="lblPatientPersonnelInfo" runat="server"></asp:Label>
                        </th>
                        <th width="2%" background="../../image/createpanel_tab_right.png" scope="col">
                            &nbsp;
                        </th>
                        <th width="38%" scope="col">
                            &nbsp;
                        </th>
                        <th width="20%" scope="col">
                            &nbsp;
                        </th>
                    </tr>
                </table>
                <table border="1" style="border: none;" width="100%" cellspacing="0" cellpadding="2"
                    id="Table6">
                    <tr>
                        <td bordercolor="#61AFDA">
                            <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                <tr>
                                    <td width="2%">
                                        &nbsp;
                                    </td>
                                    <td align="left" width="20%" >
                                        <asp:Label ID="lblViewFirstName" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td align="left" width="1%" >:</td>
                                    <td align="left">
                                        <asp:Label ID="lblFirstName" runat="server" class="label"></asp:Label>
                                    </td>
                                    <td width="2%">
                                    </td>
                                    <td align="left" width="10%"  >
                                        <asp:Label ID="lblViewLastName" runat="server" class="label-view"></asp:Label>
                                    </td>
                                    <td align="left" width="1%" >:</td>
                                    <td>
                                        <asp:Label ID="lblLastName" runat="server" class="label"></asp:Label>
                                    </td>
                                    <td width="2%">
                                    </td>
                                    <td align="left" width="10%">
                                        <asp:Label ID="lblViewInitial" runat="server" class="label-view"></asp:Label>
                                    </td>
                                    <td align="left" width="1%" >:</td>
                                    <td width="25%">
                                        <asp:Label ID="lblInitialValue" runat="server" class="label"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="2%">
                                        &nbsp;
                                    </td>
                                    <td>
                                         <asp:Label ID="lblViewDOB" runat="server" class="label-view"></asp:Label>
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:Label ID="lblDOB" runat="server" class="label"></asp:Label>
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblViewEMail" runat="server" class="label-view"></asp:Label>
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:Label ID="lblEMail" runat="server" class="label"></asp:Label>
                                    </td>
                                    <td>
                                    </td>
                                    <td> 
                                        <asp:Label ID="lblViewMarried" runat="server" class="label-view"></asp:Label>
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:Label ID="lblMerried" runat="server" class="label"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="2%">
                                        &nbsp;
                                    </td>
                                    <td>
                                        <asp:Label ID="lblViewMobile" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:Label ID="lblMobile" runat="server" class="label"></asp:Label>
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblViewWorkPhone" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:Label ID="lblWorkPhone" runat="server" class="label"></asp:Label>
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblViewHomePhone" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:Label ID="lblHomePhone" runat="server" class="label"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="2%">
                                        &nbsp;
                                    </td>
                                    <td> 
                                        <asp:Label ID="lblViewPrefMsgPhone" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:Label ID="lblPrefMsgPhone" runat="server" class="label"></asp:Label>
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblViewSSN" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:Label ID="lblSSN" runat="server" class="label"></asp:Label>
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblViewGender" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:Label ID="lblGender" runat="server" class="label"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblViewAddress" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td>:</td>
                                    <td colspan="7">
                                        <%--<asp:Label ID="lblAddress" runat="server" class="label" style="white-space:normal;" ></asp:Label>--%>
                                       <asp:TextBox ID="lblAddress" runat="server" Wrap="true" ReadOnly="true" BorderStyle="None" BorderWidth="0" Width="600px" class="label" ></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="2%">
                                    </td>
                                    <td>
                                         <asp:Label ID="lblViewAltAddress" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td>:</td>
                                    <td colspan="7">
                                        <%--<asp:Label ID="lblAltAddress" runat="server" class="label" style="word-wrap:break-all;"></asp:Label>--%>
                                         <asp:TextBox ID="lblAltAddress" runat="server" Wrap="true" ReadOnly="true" BorderStyle="None" BorderWidth="0" Width="600px" class="label"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="2%">
                                        &nbsp;
                                    </td>
                                    <td>
                                        <asp:Label ID="lblViewCity" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:Label ID="lblCityName" runat="server" class="label"></asp:Label>
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblViewState" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:Label ID="lblStateName" runat="server" class="label" ></asp:Label>
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblViewZip" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:Label ID="lblZipValue" runat="server" class="label"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="2%">
                                    </td>
                                    <td>
                                        <asp:Label ID="lblViewSite" runat="server" class="label-view"></asp:Label> 
                                    </td>
                                    <td>:</td>
                                    <td colspan="2">
                                        <asp:Label ID="lblSiteName" runat="server" class="label"></asp:Label>
                                    </td>
                                    <td colspan="5">
                                        <asp:Label ID="lblViewNoOfQuestions" runat="server" class="label-view"></asp:Label> 
                                    </td><td>:</td>
                                    <td><asp:Label ID="lblViewNoOfQuestionsValue" runat="server" class="label"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Button ID="lbtnChangeView" runat="server" OnClick="lbtnEdit_Click" />
                        </td>
                    </tr>
                </table>
            </asp:View>
            <asp:View ID="EditView" runat="server">
                <table width="100%" border="0" cellspacing="0" cellpadding="0" class="font2" id="Table2">
                    <tr>
                        <th width="2%" background="../../image/createpanel_tab_left.png" scope="col" height="18">
                        </th>
                        <th width="38%" background="../../image/createpanel_tab_bg.png" class="font2">
                            <%--<b>Patient Registration</b>--%>
                        </th>
                        <th width="2%" background="../../image/createpanel_tab_right.png" scope="col">
                            &nbsp;
                        </th>
                        <th width="38%" scope="col">
                            &nbsp;
                        </th>
                        <th width="20%" scope="col">
                            &nbsp;
                        </th>
                    </tr>
                </table>
                <table width="80%" border="0" cellspacing="0" cellpadding="2">
                    <tr>
                        <td width="10">
                            &nbsp;
                        </td>
                        <td class="style2">
                            <asp:Label ID="lblEditFirstName" runat="server"></asp:Label>
                            &nbsp;:&nbsp;<span id="Span3" style="color:red;">*</span><br clear="all"/>
                            <asp:TextBox ID="txtFirstName" runat="server" MaxLength="30" Width="171px"></asp:TextBox>
                        </td>
                        <td class="style3">
                            <asp:Label ID="lblEditLastName" runat="server"></asp:Label>
                            &nbsp;:&nbsp;<span id="Span4" style="color:red;">*</span><br clear="all"/>
                            <asp:TextBox ID="txtLastName" runat="server" MaxLength="30" Width="171px"></asp:TextBox>
                        </td>
                        <td width="60PX">
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblEditInitial" runat="server"></asp:Label>
                            &nbsp;:&nbsp;<br />
                            <asp:TextBox ID="txtInitial" runat="server" MaxLength="20"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td width="10">
                            &nbsp;
                        </td>
                        <td colspan="2" class="style1">
                            <asp:Label ID="lblEditAddress" runat="server"></asp:Label>
                            &nbsp;:&nbsp;<br />
                            <asp:TextBox ID="txtAddress" runat="server" MaxLength="200" Width="362px"></asp:TextBox>
                        </td>
                        <td width="10">
                            &nbsp;
                        </td>
                        <td>
                         <asp:Label ID="lblEditSex" runat="server"></asp:Label>
                            &nbsp;:&nbsp;<br />
                            <asp:DropDownList ID="drpdnlSex" runat="server">
                            </asp:DropDownList>
                            <%--<asp:TextBox ID="txtSex" runat="server" MaxLength="15"></asp:TextBox>--%>
                       </td>
                    </tr>
                    <tr>
                        <td width="10">
                            &nbsp;
                        </td>
                        <td colspan="4" class="style1">
                            <asp:Label ID="lblEditAltAddress" runat="server"></asp:Label>
                            &nbsp;:&nbsp;<br />
                            <asp:TextBox ID="txtAltAddress" runat="server" MaxLength="200" Width="362px"></asp:TextBox>
                        </td>
                        
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td colspan="1">
                            <asp:Label ID="lblEditCity" runat="server" />&nbsp;:&nbsp;<br />
                            <asp:TextBox ID="txtCity" runat="server" MaxLength="30" Width="171px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEditState" runat="server" />&nbsp;:&nbsp;<br />
                            <asp:TextBox ID="txtState" runat="server" MaxLength="30" Width="171px"></asp:TextBox>
                        </td>
                        <td width="10">
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblEditZip" runat="server" />&nbsp;:&nbsp;<br />
                            <asp:TextBox ID="txtZIP" runat="server" MaxLength="10" Width="171px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td width="10">
                            &nbsp;
                        </td>
                        <td class="style3">
                            <asp:Label ID="lblEditHomePhone" runat="server" />&nbsp;:&nbsp;<br />
                            <asp:TextBox ID="txtHomePhone" runat="server" MaxLength="20" Width="171px"></asp:TextBox>
                        </td>
                        <td class="style2">
                            <asp:Label ID="lblEditWorkPhone" runat="server"></asp:Label>
                            &nbsp;:&nbsp;<br />
                            <asp:TextBox ID="txtWorkPhone" runat="server" MaxLength="20" Width="171px"></asp:TextBox>
                        </td>
                        <td width="10">
                            &nbsp;
                        </td>
                        <td class="style1">
                            <asp:Label ID="lblEditMobile" runat="server"></asp:Label>
                            &nbsp;:&nbsp;<span id="Span2" style="color:red;">*</span><br clear="all"/>
                            <asp:TextBox ID="txtMobile" runat="server" MaxLength="20" Width="171px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td width="10">
                            &nbsp;
                        </td>
                        <td class="style3">
                            <asp:Label ID="lblEditPrefMsgPhone" runat="server"></asp:Label>
                            &nbsp;:&nbsp;<br />
                            <asp:TextBox ID="txtPrefMsgPhone" runat="server" MaxLength="20" Width="171px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEditSSN" runat="server"></asp:Label>
                            &nbsp;:&nbsp;<br />
                            <asp:TextBox ID="txtSSN" runat="server" MaxLength="16" Width="171px"></asp:TextBox>
                        </td>
                        <td width="10">
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblEditMailID" runat="server"></asp:Label>
                            &nbsp;:&nbsp;<span id="Span1" style="color:red;">*</span><br clear="all"/>
                            <asp:TextBox ID="txtMailID" runat="server" MaxLength="255" Width="171px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td width="10">
                            &nbsp;
                        </td>
                        <td class="style3" valign="top">
                            <asp:Label ID="lblEditPatientDOB" runat="server"></asp:Label>&nbsp; (DD-MMM-YYYY)<br clear="all" />
                            <asp:TextBox ID="txtPatientDOB" runat="server" MaxLength="30" Width="135px" ClientIDMode="Static"></asp:TextBox>&nbsp;<%-- <a href="#" onClick="setYears(1947, 2050);showCalender(this, 'datum1');"><img src="calender.png"></a>--%><a href="#"  onClick="setYears(1947, 2050);
       showCalender(this, 'txtPatientDOB');"><img src="../Images/calendar.gif" alt="" style="border:none; "/></a></td>
                        <td class="style2">
                            <asp:Label ID="lblEditMarrital" runat="server"></asp:Label>
                            &nbsp;:&nbsp;<br />
                            <asp:DropDownList ID="drpdnlMarrital" runat="server">
                              </asp:DropDownList>
                            <%--<asp:TextBox ID="txtMarrital" runat="server" MaxLength="30"></asp:TextBox>--%>
                        </td>
                        <td width="10">
                            &nbsp;
                        </td>
                        <td>
                        
                        <asp:Label ID="lblEditNoOfQuestions" runat="server"></asp:Label>&nbsp;:
                                <br />
                                <asp:TextBox ID="txtEditNoOfQuestions" runat="server" MaxLength="2"></asp:TextBox>
                            
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4"> &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" OnClientClick="return Validate();">
                            </asp:Button>
                            &nbsp;&nbsp;
                            <asp:Button ID="lbtnChangeEdit" runat="server" OnClick="lbtnCancel_Click">
                            </asp:Button>
                        </td>
                    </tr>
                </table>
            </asp:View>
        </asp:MultiView>
    </div>

     <%--   For calender control--%>

     <table id="calenderTable">
        <tbody id="calenderTableHead">
          <tr>
            <td colspan="4" align="center">
	          <select onChange="showCalenderBody(createCalender(document.getElementById('selectYear').value,
	           this.selectedIndex, false));" id="selectMonth">
	              <option value="0">Jan</option>
	              <option value="1">Feb</option>
	              <option value="2">Mar</option>
	              <option value="3">Apr</option>
	              <option value="4">May</option>
	              <option value="5">Jun</option>
	              <option value="6">Jul</option>
	              <option value="7">Aug</option>
	              <option value="8">Sep</option>
	              <option value="9">Oct</option>
	              <option value="10">Nov</option>
	              <option value="11">Dec</option>
	          </select>
            </td>
            <td colspan="2" align="center">
			    <select onChange="showCalenderBody(createCalender(this.value, 
				document.getElementById('selectMonth').selectedIndex, false));" id="selectYear">
				</select>
			</td>
            <td align="center">
			    <a href="#" onClick="closeCalender();"><font color="#003333" size="+1">X</font></a>
			</td>
		  </tr>
       </tbody>
       <tbody id="calenderTableDays">
         <tr style="">
           <td>Sun</td><td>Mon</td><td>Tue</td><td>Wed</td><td>Thu</td><td>Fri</td><td>Sat</td>
         </tr>
       </tbody>
       <tbody id="calender"></tbody>
    </table>
  
</asp:Content>


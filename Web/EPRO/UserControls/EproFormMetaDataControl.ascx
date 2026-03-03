<%@ Control Language="C#" AutoEventWireup="true" EnableViewState="false"
    Inherits="Acceliant.EPRO.UserControls.EproFormMetaDataControl" Codebehind="EproFormMetaDataControl.ascx.cs" %>
<%@ Register Src="VisualAnalogScale.ascx" TagName="Slider" TagPrefix="uc1" %>
<%@ Register Src="SmileyControl.ascx" TagName="Smiley" TagPrefix="uc2" %>
<%@ Register Src="NumericRating.ascx" TagName="NumericRating" TagPrefix="uc3" %>
<%@ Register Src="NumericScale.ascx" TagName="NumericSlider" TagPrefix="uc4" %>
<link href="../UserControls/Styles/Site.css" rel="stylesheet" type="text/css" />
<link href="../../UserControls/Styles/Site.css" rel="stylesheet" type="text/css" />
<link href="../UserControls/Styles/annimg.css" rel="stylesheet" type="text/css" />

<script language="javascript" type="text/javascript">

    function HighlightPain(painTable, painCell) {
        var classname = 'numeric-rating-';
        rating = document.getElementById(painTable).rows[0].cells[painCell].childNodes[0].data;
        classname = classname + rating;
        document.getElementById(painTable).setAttribute("class", classname);
    }

    function RemoveHighlightPain(painTable, resultText) {
        var form = document.forms['form1'];

        if (form.elements[resultText].value == null) {
            document.getElementById(painTable).setAttribute("class", "blank");
        }
        else {
            var classname = 'numeric-rating-';
            classname = classname + form.elements[resultText].value;
            document.getElementById(painTable).setAttribute("class", classname);
        }
    }

    function SetValue(ratingTable, resultText, rating) {
        var form = document.forms['form1'];
        form.elements[resultText].value = rating;

        var classname = 'numeric-rating-';
        rating = document.getElementById(ratingTable).rows[0].cells[rating].childNodes[0].data;
        classname = classname + rating;
        document.getElementById(ratingTable).setAttribute("class", classname);
    }

    function HighlightPainImage(img) {

        rating = document.getElementById(img).alt;
        document.getElementById(img).setAttribute("class", "mapping-image");
    }

    function NoHighlightPainImage(img, resultText) {

        var form = document.forms['form1'];

        var defaultImageName = img.toString().substring(0, img.toString().length - 1);

        if (form.elements[resultText].value == null) {
            document.getElementById(img).setAttribute("class", "transparent-mapping-image");
        }
        else {
            // Make all the images transparent
            for (var i = 0; i <= 3; i++) {

                imageName = defaultImageName + i;
                document.getElementById(imageName).setAttribute("class", "transparent-mapping-image");
            }

            // Get the rating value
//            var rating = form.elements[resultText].value;
//            if (rating != "-1" && rating != "") {
//                imageName = defaultImageName + (parseInt(rating) - 1);
//                document.getElementById(imageName).setAttribute("class", "mapping-image");
//            }
            var rating = form.elements[resultText].value;
            imageName = defaultImageName + rating;
            document.getElementById(imageName).setAttribute("class", "mapping-image");
            
        }
    }

    function SetPainImageValue(img, resultText, rating) {

        var form = document.forms['form1'];
        form.elements[resultText].value = rating;

        document.getElementById(img).setAttribute("class", "mapping-image");
    }

</script>
<script type="text/javascript" language="javascript">
    //    Radio group Image Map code

    function fn_Radio(radioGroupId, strid, codeListName) {

        var anni1 = document.getElementsByTagName('a');
        var anni = document.getElementById(strid);
        anni.className = 'annotation1';
        for (j = 0; j < anni1.length; ++j) {
            if (anni1[j].id != strid) {

                if (anni1[j].id.indexOf("EproimgCTRL") > 0) {

                    anni1[j].className = 'annotation';
                }

            }
        }


        if (!radioGroupId)
            return;
        var radioButtons = document.getElementById("MainContent_EproForm_" + radioGroupId).getElementsByTagName('input');

        for (var x = 0; x < radioButtons.length; x++) {

            var radioButtons1 = document.getElementById("MainContent_EproForm_" + radioGroupId + "_" + x);
            if (radioButtons[x].id == "MainContent_EproForm_" + radioGroupId + "_" + codeListName) {
                radioButtons1.checked = true;

            }
            else {

                radioButtons1.checked = false;
            }
        }


    }
</script>
<script type="text/javascript" language="javascript">
    //    Check box group Image Map code

    function fn_Chkbox(chkBoxId, strid, codeListName) {

        var anni1 = document.getElementsByTagName('a');
        var anni = document.getElementById(strid);

        var checkBox = document.getElementById("MainContent_EproForm_" + chkBoxId).getElementsByTagName('input');

        for (var x = 0; x < checkBox.length; x++) {

            var checkBox1 = document.getElementById("MainContent_EproForm_" + chkBoxId + "_" + x);
            if (checkBox1.checked == true) {

                anni.className = 'annotation';
                checkBox1.checked = false;
            }
            else {
                anni.className = 'annotation1';
                checkBox1.checked = true;
            }
        }
    }
</script>
<script type="text/javascript" language="javascript">
    //    Drop Down List Image Map code

    function fn_DropDownList(drpdnlId, strid, codeListName) {

        var anni1 = document.getElementsByTagName('a');
        var anni = document.getElementById(strid);
        anni.className = 'annotation1';
        for (j = 0; j < anni1.length; ++j) {
            if (anni1[j].id != strid) {

                if (anni1[j].id.indexOf("EproimgCTRL") > 0) {

                    anni1[j].className = 'annotation';
                }

            }
        }


        if (!drpdnlId)
            return;
        var dropDownList = document.getElementById("MainContent_EproForm_" + drpdnlId);

        for (var x = 0; x < dropDownList.length; x++) {

            var dropDownList1 = dropDownList[x].getAttribute('value');
            if (dropDownList1 == codeListName) {

                dropDownList[x].selected = true;

            }
            else {

                dropDownList[x].selected = false;
            }
        }


    }
</script>
<script type="text/javascript" language="javascript">
    function Fn_Test1(strid) {


        var anni1 = document.getElementsByTagName('a');
        //   var anni = document.getElementById(strid);
        // anni.className = 'annotation1';

        if (!strid)
            return;
        var radioButtons = document.getElementById("MainContent_EproForm_" + strid);


        for (var x = 0; x < radioButtons.cells.length; x++) {

            var radioButtons1 = document.getElementById("MainContent_EproForm_" + strid + "_" + x);

            if (radioButtons1.checked == true) {

                var anni = document.getElementById("a" + strid + x)
                anni.className = 'annotation1';
            }
            else {

                anni1[x].className = 'annotation';
            }

        }
    }
</script>
<%--<script language="javascript" type="text/javascript" src="../UserControls/Styles/annimg.js" />--%>

<script>    window.dhx_globalImgPath = "../UserControls/codebase/imgs/";</script>
<script  src="../UserControls/codebase/dhtmlxcommon.js"></script>
<script  src="../UserControls/codebase/dhtmlxslider.js"></script>
<script  src="../UserControls/codebase/ext/dhtmlxslider_start.js"></script>
<link rel="STYLESHEET" type="text/css" href="../UserControls/codebase/dhtmlxslider.css">
<script language="javascript" type="text/javascript">
    var aI = {

        init: function () {
            if (!document.getElementById ||
        !document.createElement ||
        !document.getElementsByTagName)
                return;
            var anni = document.getElementsByTagName('img');
            for (var i = 0; i < anni.length; i++) {
                if ((anni[i].className.search(/\bannotated\b/) != -1) &&
          (anni[i].getAttribute('usemap') != null)) {
                    aI.prepImage(anni[i]);
                }
            }
        },

        prepImage: function (img) {
            var mapName = img.getAttribute('usemap');
            if (mapName.substr(0, 1) == '#') mapName = mapName.substr(1);
            var mapObjs = document.getElementsByName(mapName);
            if (mapObjs.length != 1) return;
            var mapObj = mapObjs[0];
            var areas = mapObj.getElementsByTagName('area');
            img.areas = [];
            for (var j = areas.length - 1; j >= 0; j--) {
                if (areas[j].getAttribute('shape').toLowerCase() == 'rect') {
                    var coo = areas[j].getAttribute('coords').split(',');
                    if (coo.length != 4) break;
                    var a = document.createElement('a');
                    a.associatedCoords = coo;
                    a.style.width = (parseInt(coo[2]) - parseInt(coo[0])) + 'px';
                    a.style.height = (parseInt(coo[3]) - parseInt(coo[1])) + 'px';
                    var thisAreaPosition = aI.__getAreaPosition(img, coo);
                    a.style.left = thisAreaPosition[0] + 'px';
                    a.style.top = thisAreaPosition[1] + 'px';
                    if (navigator.appName == 'Microsoft Internet Explorer') {
                        if (areas[j].getAttribute('class').toLowerCase() == 'annotation') {

                            a.className = 'annotation';
                        }
                        else {
                            a.className = 'annotation1';
                        }
                    }
                    else {
                        if (areas[j].getAttribute('class').toLowerCase() == 'annotation') {

                            a.className = 'annotation';
                        }
                        else {
                            a.className = 'annotation1';
                        }
                    }
                    a.id = "aEproimgCTRL" + areas[j].id;

                    var href = areas[j].getAttribute('href');
                    if (href) {
                        a.href = href;
                    } else {
                        // set an explicit href, otherwise it doesn't count as a link
                        // for IE
                        a.href = "#";
                    }
                    a.title = areas[j].getAttribute('title');
                    var s = document.createElement('span');
                    s.appendChild(document.createTextNode(''));
                    a.appendChild(s);

                    img.areas[img.areas.length] = a;
                    document.getElementsByTagName('body')[0].appendChild(a);

                    aI.addEvent(a, "mouseover",
          function () {
              clearTimeout(aI.hiderTimeout);
          }
          );

                    if ((typeof showNiceTitle == 'function') &&
            (typeof hideNiceTitle == 'function')) {
                        a.setAttribute('nicetitle', a.title);
                        a.title = '';
                        aI.addEvent(a, "mouseover", showNiceTitle);
                        //aI.addEvent(a,"mouseout",hideNiceTitle);
                    }

                }
            }
            aI.addEvent(img, "mouseover", aI.showAreas);
            //aI.addEvent(img,"mouseout",aI.hideAreas);
        },

        __getAreaPosition: function (img, coo) {
            var aleft = (img.offsetLeft + parseInt(coo[0]));
            var atop = (img.offsetTop + parseInt(coo[1]));
            var oo = img;
            while (oo.offsetParent) {
                oo = oo.offsetParent;
                aleft += oo.offsetLeft;
                atop += oo.offsetTop;
            }
            return [aleft, atop];
        },

        __setAreas: function (t, disp) {
            if (!t || !t.areas) return;
            for (var i = 0; i < t.areas.length; i++) {
                t.areas[i].style.display = disp;
            }
        },

        showAreas: function (e) {
            var t = null;
            if (e && e.target) t = e.target;
            if (window.event && window.event.srcElement) t = window.event.srcElement;
            // Recalculate area positions
            if (typeof (t.areas) != "undefined") {
                for (var k = 0; k < t.areas.length; k++) {
                    var thisAreaPosition = aI.__getAreaPosition(t, t.areas[k].associatedCoords);
                    t.areas[k].style.left = thisAreaPosition[0] + 'px';
                    t.areas[k].style.top = thisAreaPosition[1] + 'px';

                }
                aI.__setAreas(t, 'block');
            }
        },
        hideAreas: function (e) {
            var t = null;
            if (e && e.target) t = e.target;
            if (window.event && window.event.srcElement) t = window.event.srcElement;
            clearTimeout(aI.hiderTimeout);
            aI.hiderTimeout = setTimeout(
      function () { aI.__setAreas(t, 'none') }, 300);
        },

        addEvent: function (elm, evType, fn, useCapture) {
            // cross-browser event handling for IE5+, NS6 and Mozilla
            // By Scott Andrew
            if (elm.addEventListener) {
                elm.addEventListener(evType, fn, useCapture);
                return true;
            } else if (elm.attachEvent) {
                var r = elm.attachEvent("on" + evType, fn);
                return r;
            } else {
                elm['on' + evType] = fn;
            }
        }
    }

    aI.addEvent(window, "load", aI.init);
</script>

<script language="javascript" type="text/javascript">
    function UIRules(id, ruleText, disabledFields, sectionId, ctrlType) {
        var ctrlID = document.getElementsByName("MainContent_EproForm_" + id);
        var disFileds;
        //        if (disabledFields.indexOf(',') != -1) {

        disFileds = disabledFields.split(',');
        //        }
        //        else {

        //            disFileds = disabledFields;
        //        }

        if (ctrlType == 'radio') {
            var objrblSelection = '';
            //var radioButtons = ctrlID.getElementsByTagName('input');            
            var radioButtons = document.getElementById("MainContent_EproForm_" + id).getElementsByTagName('input');
            for (var i = 0; i < radioButtons.length; i++) {
                if (radioButtons(i).checked) {
                    objrblSelection = radioButtons(i).value;
                    break;
                }
            }
            objrblSelection = "\"" + objrblSelection + "\"";
            ruleText = ruleText.replace('ruletext', objrblSelection);
            // var disFileds = disabledFields.split(',');
            //            alert("ruleText :" + ruleText);
            //            var cond = eval(ruleText);
            //            alert("cond :" + cond);
            if (eval(ruleText)) {
                for (var i = 0; i < disFileds.length; i++) {
                    UIRuleDateField(disFileds[i], true);
                    if (document.getElementById("MainContent_EproForm_" + disFileds[i]) != null) {
                        document.getElementById("MainContent_EproForm_" + disFileds[i]).disabled = true;
                        var typeofCtrl = document.getElementById("MainContent_EproForm_" + disFileds[i]).type;
                        RemoveDisabledFieldValue(typeofCtrl, disFileds[i]);
                        if (typeofCtrl == 'text') {
                            document.getElementById("MainContent_EproForm_" + disFileds[i]).style.backgroundColor = '#C4C4C4';
                        }
                       
                    }
                    else {
                        document.getElementById("MainContent_EproForm_hdnDisableFields").value = disFileds[i] + ",";
                    }
                        
                }
            }
            else {
                for (var i = 0; i < disFileds.length; i++) {
                    UIRuleDateField(disFileds[i], false);
                    if (document.getElementById("MainContent_EproForm_" + disFileds[i]) != null) {
                        document.getElementById("MainContent_EproForm_" + disFileds[i]).disabled = false;
                        if (document.getElementById("MainContent_EproForm_" + disFileds[i]).type == 'text') {
                            document.getElementById("MainContent_EproForm_" + disFileds[i]).style.backgroundColor = '';
                        }
                        
                    }
                }
            }

        }
        else if (ctrlType == 'combobox') {

            var ctrlValue = document.getElementById("MainContent_EproForm_" + id).options[document.getElementById("MainContent_EproForm_" + id).selectedIndex].value;
            ctrlValue = "\"" + ctrlValue + "\"";
            ruleText = ruleText.replace('ruletext', ctrlValue);
            var cond = eval(ruleText);
            if (cond) {
                for (var i = 0; i < disFileds.length; i++) {
                    UIRuleDateField(disFileds[i], true);
                    if (document.getElementById("MainContent_EproForm_" + disFileds[i]) != null) {
                        document.getElementById("MainContent_EproForm_" + disFileds[i]).disabled = true;
                        var typeofCtrl = document.getElementById("MainContent_EproForm_" + disFileds[i]).type;
                        RemoveDisabledFieldValue(typeofCtrl, disFileds[i]);
                        if (document.getElementById("MainContent_EproForm_" + disFileds[i]).type == 'text') {
                            document.getElementById("MainContent_EproForm_" + disFileds[i]).style.backgroundColor = '#C4C4C4';
                        }
                    }
                    else {
                        document.getElementById("MainContent_EproForm_hdnDisableFields").value = disFileds[i] + ",";
                    }
                }
            }
            else {
                for (var i = 0; i < disFileds.length; i++) {
                    UIRuleDateField(disFileds[i], false);
                    if (document.getElementById("MainContent_EproForm_" + disFileds[i]) != null) {
                        document.getElementById("MainContent_EproForm_" + disFileds[i]).disabled = false;
                        if (document.getElementById("MainContent_EproForm_" + disFileds[i]).type == 'text') {
                            document.getElementById("MainContent_EproForm_" + disFileds[i]).style.backgroundColor = '';
                        }
                       
                    }
                }

            }
        }
        else if (ctrlType == 'edit') {

            //var ctrlValue = document.getElementById('" + id + "').value;
            var ctrlValue = document.getElementById("MainContent_EproForm_" + id).value;
            if (ctrlValue == "") {
                for (var i = 0; i < disFileds.length; i++) {
                    UIRuleDateField(disFileds[i], false);
                    if (document.getElementById("MainContent_EproForm_" + disFileds[i]) != null) {
                        document.getElementById("MainContent_EproForm_" + disFileds[i]).disabled = false;
                        if (document.getElementById("MainContent_EproForm_" + disFileds[i]).type == 'text') {
                            document.getElementById("MainContent_EproForm_" + disFileds[i]).style.backgroundColor = '';
                        }
                        
                    }
                }
            }
            else {
                ctrlValue = "\"" + ctrlValue + "\"";
                ruleText = ruleText.replace('ruletext', ctrlValue);
                //var cond = eval(ruleText);
                if (eval(ruleText)) {
                    for (var i = 0; i < disFileds.length; i++) {
                        UIRuleDateField(disFileds[i], true);
                        if (document.getElementById("MainContent_EproForm_" + disFileds[i]) != null) {
                            var typeofCtrl = document.getElementById("MainContent_EproForm_" + disFileds[i]).type;
                            RemoveDisabledFieldValue(typeofCtrl, disFileds[i]);
                            document.getElementById("MainContent_EproForm_" + disFileds[i]).disabled = true;
                            if (document.getElementById("MainContent_EproForm_" + disFileds[i]).type == 'text') {
                                document.getElementById("MainContent_EproForm_" + disFileds[i]).style.backgroundColor = '#C4C4C4';
                            }
                        }
                        else {
                            document.getElementById("MainContent_EproForm_hdnDisableFields").value = disFileds[i] + ",";
                        }
                    }
                }
                else {
                    for (var i = 0; i < disFileds.length; i++) {
                        UIRuleDateField(disFileds[i], false);
                        if (document.getElementById("MainContent_EproForm_" + disFileds[i]) != null) {
                            document.getElementById("MainContent_EproForm_" + disFileds[i]).disabled = false;
                            if (document.getElementById("MainContent_EproForm_" + disFileds[i]).type == 'text') {
                                document.getElementById("MainContent_EproForm_" + disFileds[i]).style.backgroundColor = '';
                            }
                        }
                    }
                }
            }

        }
        else if (ctrlType == 'check') {
            //var ctrlValue = document.getElementById('" + id + "').options[document.getElementById('" + id + "').selectedIndex].value;
            var ctrlValue = document.getElementById("MainContent_EproForm_" + id).options[document.getElementById("MainContent_EproForm_" + id).selectedIndex].value;
            ctrlValue = "\"" + ctrlValue + "\"";
            ruleText = ruleText.replace('ruletext', ctrlValue);
            var cond = eval(ruleText);
            if (cond) {
                for (var i = 0; i < disFileds.length; i++) {
                    UIRuleDateField(disFileds[i], true);
                    if (document.getElementById("MainContent_EproForm_" + disFileds[i]) != null) {
                        var typeofCtrl = document.getElementById("MainContent_EproForm_" + disFileds[i]).type;
                        RemoveDisabledFieldValue(typeofCtrl, disFileds[i]);
                        document.getElementById("MainContent_EproForm_" + disFileds[i]).disabled = true;
                        if (document.getElementById("MainContent_EproForm_" + disFileds[i]).type == 'text') {
                            document.getElementById("MainContent_EproForm_" + disFileds[i]).style.backgroundColor = '#C4C4C4';
                        }
                        
                    }
                    else {
                        document.getElementById("MainContent_EproForm_hdnDisableFields").value = disFileds[i] + ",";
                    }
                }
            }
            else {
                for (var i = 0; i < disFileds.length; i++) {
                    UIRuleDateField(disFileds[i], false);
                    if (document.getElementById("MainContent_EproForm_" + disFileds[i]) != null) {
                        document.getElementById("MainContent_EproForm_" + disFileds[i]).disabled = false;
                        if (document.getElementById("MainContent_EproForm_" + disFileds[i]).type == 'text') {
                            document.getElementById("MainContent_EproForm_" + disFileds[i]).style.backgroundColor = '';
                        }
                        
                    }
                }
            }
        }
    }

    function UIRuleDateField(ctrlId, disableField) {
        objDay = document.getElementById("MainContent_EproForm_D" + ctrlId);
        objMonth = document.getElementById("MainContent_EproForm_M" + ctrlId);
        objYear = document.getElementById("MainContent_EproForm_Y" + ctrlId);
        if (objDay != null) {
            if (disableField == true) {
                objDay.disabled = true;
                objMonth.disabled = true;
                objYear.disabled = true;
                objDay.value = '-1';
                objMonth.value = '-1';
                objYear.value = '-1';
                objDay.style.backgroundColor = '#C4C4C4';
                objMonth.style.backgroundColor = '#C4C4C4';
                objYear.style.backgroundColor = '#C4C4C4';
            }
            else {
                objDay.disabled = false;
                objMonth.disabled = false;
                objYear.disabled = false;
                objDay.style.backgroundColor = '';
                objMonth.style.backgroundColor = '';
                objYear.style.backgroundColor = '';
            }
        }
    }
    function RemoveDisabledFieldValue(contorltype, id) {
//        if (contorltype == 'radio') {
//            var radioButtons = document.getElementById("MainContent_EproForm_" + id).getElementsByTagName('input');
//            for (var i = 0; i < radioButtons.length; i++) {
//                if (radioButtons(i).checked) {
//                    radioButtons(i).checked = false;
//                }
//            }
//        }
        if (contorltype == 'select-one' || contorltype == 'check') {
        document.getElementById("MainContent_EproForm_" + id).selectedIndex = "-1";
        }
        else if (contorltype == 'text') {
            document.getElementById("MainContent_EproForm_" + id).value = "";
        }
    }

</script>

<script language="javascript" type="text/javascript">

     function calculate_age(ctrlId, derivedfield, sectionId) {

         //var DOB = document.getElementById(ctrlId).value;
         var DOB = "";
         objDay = document.getElementById("MainContent_EproForm_D" + ctrlId);
         objMonth = document.getElementById("MainContent_EproForm_M" + ctrlId);
         objYear = document.getElementById("MainContent_EproForm_Y" + ctrlId);
         if (objDay.value != '-1' && objMonth.value != '-1' && objYear.value != '-1') {
             var DOB = objMonth.value + "/" + objDay.value + "/" + objYear.value;
             var dateofbirth = DOB.split('/');


             var birth_month = dateofbirth[0];
             var birth_day = dateofbirth[1];
             var birth_year = dateofbirth[2];

             today_date = new Date();
             today_year = today_date.getFullYear();
             today_month = today_date.getMonth();
             today_day = today_date.getDate();
             age = today_year - birth_year;

             if (today_month < (birth_month - 1)) {

                 age--;

             }

             if (((birth_month - 1) == today_month) && (today_day < birth_day)) {

                 age--;

             }

             // return age;
             if (document.getElementById("MainContent_EproForm_" + derivedfield) != null) {
                 document.getElementById("MainContent_EproForm_" + derivedfield).innerText = age;
             }
             else {
                     document.getElementById("MainContent_EproForm_hdnDerivedFileds").value = derivedfield + ":" + age +"!";
                 
             }
             
         }

     }

     function SUM(ctrlId, derivedfield, sectionId) {

         var sum;
         var drvFileds = derivedfield.split(',');
         if (drvFileds != null) {
             for (var i = 0; i < drvFileds.length; i++) {

                 if (sum != null) {

                     sum = sum + Number(document.getElementById("MainContent_EproForm_" + drvFileds[i]).value);

                     // sum = sumtotal(sum,Number(document.getElementById('a' + sectionId + drvFileds[i]).value));

                 }
                 else {
                     sum = Number(document.getElementById("MainContent_EproForm_" + drvFileds[i]).value);
                 }
             }

             document.getElementById(ctrlId).value = sum;
         }
         else {
             alert('invalid');
         }

     }

     function MULT(ctrlId, derivedfield, sectionId) {
         var mult;
         var drvFileds = derivedfield.split(',');
         if (drvFileds != null) {
             for (var i = 0; i < drvFileds.length; i++) {

                 if (mult != null) {

                     mult = mult * Number(document.getElementById("MainContent_EproForm_" + drvFileds[i]).value);

                 }
                 else {
                     mult = Number(document.getElementById("MainContent_EproForm_" + drvFileds[i]).value);
                 }
             }

             document.getElementById(ctrlId).value = mult;
         }
         else {
             alert('invalid');
         }

     }

     //    function multtotal(numberA, numberB) {
     //        return numberA * numberB
     //    }

     function AVG(ctrlId, derivedfield, sectionId) {
         var avg;
         var drvFileds = derivedfield.split(',');
         if (drvFileds != null) {
             for (var i = 0; i < drvFileds.length; i++) {

                 if (avg != null) {

                     avg = avg + Number(document.getElementById("MainContent_EproForm_" + drvFileds[i]).value);

                 }
                 else {
                     avg = Number(document.getElementById("MainContent_EproForm_" + drvFileds[i]).value);
                 }
             }

             avg = avg / drvFileds.length;

             document.getElementById(ctrlId).value = avg;
         }
         else {
             alert('invalid');
         }

     }

     function KgToLbconvert(ctrlId, derivedfield, sectionId) {

         var kilos = Number(document.getElementById("MainContent_EproForm_" + ctrlId).value);
         // convert to 2 decimal places 

         var pounds = (kilos * 2.2).toFixed(2);


         if (document.getElementById("MainContent_EproForm_" + derivedfield) != null) {
             document.getElementById("MainContent_EproForm_" + derivedfield).innerText = pounds;
         }
         else {
             document.getElementById("MainContent_EproForm_hdnDerivedFileds").value = derivedfield + ":" + pounds + "!";

         }

         //document.getElementById("MainContent_EproForm_" + sectionId + derivedfield).value = pounds;

     }

     function KgToPoundsconvert(ctrlId, derivedfield, sectionId) {

         var pounds = Number(document.getElementById("MainContent_EproForm_" + ctrlId).value);

         // convert to 2 decimal places 
         var kilos = (pounds / 2.2).toFixed(2);

         if (document.getElementById("MainContent_EproForm_" + derivedfield) != null) {
             document.getElementById("MainContent_EproForm_" + derivedfield).innerText = kilos;
         }
         else {
             document.getElementById("MainContent_EproForm_hdnDerivedFileds").value = derivedfield + ":" + kilos + "!";
         }

         //document.getElementById(ctrlId).value = kilos;

     }

     function KgToGramsconvert(ctrlId, derivedfield, sectionId) {

         var kilos = Number(document.getElementById("MainContent_EproForm_" + ctrlId).value);

         // convert to 2 decimal places 
         var grms = (kilos * 1000);

         if (document.getElementById("MainContent_EproForm_" + derivedfield) != null) {
             document.getElementById("MainContent_EproForm_" + derivedfield).innerText = grms;
         }
         else {
             document.getElementById("MainContent_EproForm_hdnDerivedFileds").value = derivedfield + ":" + grms + "!";
         }

         //document.getElementById(ctrlId).value = grms;

     }

     function GramsToMgramsconvert(ctrlId, derivedfield, sectionId) {

         var grms = Number(document.getElementById("MainContent_EproForm_" + ctrlId).value);

         // convert to 2 decimal places 
         var mgrms = (grms * 1000);

         if (document.getElementById("MainContent_EproForm_" + derivedfield) != null) {
             document.getElementById("MainContent_EproForm_" + derivedfield).innerText = mgrms;
         }
         else {
             document.getElementById("MainContent_EproForm_hdnDerivedFileds").value = derivedfield + ":" + mgrms + "!";
         }
         //document.getElementById(ctrlId).value = mgrms;

     }


     function roundit(which) {
         return Math.round(which * 100) / 100
     }

     function CMtoFEETconvert(ctrlId, derivedfield, sectionId) {

         var cm = Number(document.getElementById("MainContent_EproForm_" + ctrlId).value);

         if (document.getElementById("MainContent_EproForm_" + derivedfield) != null) {
             document.getElementById("MainContent_EproForm_" + derivedfield).innerText = roundit(cm / 30.48);
         }
         else {
             document.getElementById("MainContent_EproForm_hdnDerivedFileds").value = derivedfield + ":" + roundit(cm / 30.48) + "!";
         }

         //document.getElementById(ctrlId).value = roundit(cm / 30.48);
         //var integerNumber = Math.floor("1.7E+3");


         // inch.value = roundit(cm.value / 2.54);


     }

     //    function inchconvert() {
     //        with (document.cminch) {
     //            cm.value = roundit(inch.value * 2.54);
     //            feet.value = roundit(inch.value / 12);
     //        }
     //    }

     function FEETtoCMconvert(ctrlId, derivedfield, sectionId) {

         var feet = Number(document.getElementById("MainContent_EproForm_" + ctrlId).value);

         if (document.getElementById("MainContent_EproForm_" + derivedfield) != null) {
             document.getElementById("MainContent_EproForm_" + derivedfield).innerText = roundit(feet * 30.48);
         }
         else {
             document.getElementById("MainContent_EproForm_hdnDerivedFileds").value = derivedfield + ":" + roundit(feet * 30.48) + "!";
         }

         //document.getElementById(ctrlId).value = roundit(feet * 30.48);
         //inch.value = roundit(feet.value * 12);

     }

     //-->
</script>

<table>
    <tr>
        <td>
            <asp:Label ID="lblMobileError" runat="server" style="display:none; color:Red"></asp:Label>
        </td>
    </tr>
</table>
<table width="100%">
    <tr>
        <td>
            <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
            
        </td>
    </tr>
    <tr>
        <td>
            <asp:ScriptManager ID="ScriptManager2" runat="server" AsyncPostBackTimeout="300">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="updatePanel1" runat="server">
                <contenttemplate>                              
            </contenttemplate>
                <%-- <input type="hidden" id="hdnRdbImgIds" runat="server" />
             <input type="hidden" id="hdnChkImgIds" runat="server" />      --%>
            </asp:UpdatePanel>
        </td>
    </tr>
    <tr>
        <td>
            <input type="hidden" id="hdnDerivedFileds" runat="server" />
            <input type="hidden" id="hdnDisableFields" runat="server" />
        </td>
    </tr>
</table>

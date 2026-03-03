function HighlightPain(painTable, painCell) {
    var classname = 'numeric-rating-';
    rating = document.getElementById(painTable).rows[0].cells[painCell].childNodes[0].data;
    classname = classname + rating;
    document.getElementById(painTable).className = classname;
}

function HighlightPainImage(img) {
    rating = document.getElementById(img).alt;
    document.getElementById(img).className = "mapping-image";
}

function RemoveHighlightPain(painTable, resultText) {
    var form = document.forms[0];
    if (form.elements[resultText].value == null) {
        document.getElementById(painTable).className = "blank";
    }
    else {
        var classname = 'numeric-rating-';
        classname = classname + form.elements[resultText].value;
        document.getElementById(painTable).className = classname;
    } 
}

function NoHighlightPainImage(img, resultText) {
    var form = document.forms[0];
    var defaultImageName = img.toString().substring(0, img.toString().length - 1);
    if (form.elements[resultText].value == null) {
        document.getElementById(img).className = "transparent-mapping-image";
    }
    else {
        for (var i = 0; i <= 3; i++) {
            imageName = defaultImageName + i;
            document.getElementById(imageName).className = "transparent-mapping-image";
        }
        var rating = form.elements[resultText].value;
        imageName = defaultImageName + rating;
        imageName = defaultImageName + document.getElementById(resultText).value;
        if (document.getElementById(imageName) != null) {
            document.getElementById(imageName).className = "mapping-image";
        } 
    } 
}

function SetPainImageValue(img, resultText, rating, fldid, fldindx) {
    var defaultImageName = img.toString().substring(0, img.toString().length - 1);
    for (var i = 0; i <= 3; i++) {
        imageName = defaultImageName + i;
        document.getElementById(imageName).className = "transparent-mapping-image";
    }
    var form = document.forms[0];
    var objRd = document.getElementsByTagName("input");
    for (var i = 0; i < objRd.length; ++i) {
        if (objRd[i].type == "radio") {
            if (objRd[i].id == fldid) {
                objRd[i].checked = false;
                if (objRd[i].value == rating) {
                    objRd[i].checked = true;
                }
            }
        }
    }
    document.getElementById(resultText).value = fldindx;
    document.getElementById(img).className = "mapping-image";
}

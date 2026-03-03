function fn_LoadImageMapForCheck()
	 {
  var chkMapGrp = document.getElementsByTagName('input'); 
  var mapArea = document.getElementsByTagName('area'); 
  var visitid = document.forms[0].VisitID.value; 
  for (var x =0; x<chkMapGrp.length; ++x) 
	{
		if (chkMapGrp[x].type == "checkbox") 
		{
			if (chkMapGrp[x].checked) 
			{
				var strAreaName = "AREA" +chkMapGrp[x].name.substring(0, parseInt(chkMapGrp[x].name.length - visitid.length)); 
				for (var y=0; y<mapArea.length; ++y) 
				{
					if (strAreaName == mapArea[y].id) 
					{
						var strAreaId = mapArea[y].id; 
						var mapLnk = document.getElementById('aEproimgCTRL' + strAreaId); 
						mapLnk.className = 'annotationsel'; 
					}
				}
			}
		}
	}
}

function fn_Chkbox(strAreaId, strCtrlId, strSeq)
{
  var obj = document.getElementById(strAreaId + "0"); 
  var mapLnk = document.getElementById('aEproimgCTRL' + strAreaId ); 
  var checkboxgrp = document.getElementsByTagName('input'); 
  strCtrlId = strCtrlId + document.forms[0].VisitID.value; 
  for (var x=0; x<checkboxgrp.length; ++x) 
  { 
		if (checkboxgrp[x].name == strCtrlId) 
		{ 
			if (checkboxgrp[x].checked) 
			{ 
				checkboxgrp[x].checked = false; 
				//mapLnk.className = 'annotation'; 
				var mapArea = document.getElementsByTagName('area');
				var visitid = document.forms[0].VisitID.value;
				var strAreaName = "AREA" +checkboxgrp[x].name.substring(0, parseInt(checkboxgrp[x].name.length - visitid.length));
				for (var y=0; y<mapArea.length; ++y) 
				{
					if (strAreaName == mapArea[y].id)
					{
						var strAreaId = mapArea[y].id;
						var mapLnk = document.getElementById('aEproimgCTRL' + strAreaId);
						mapLnk.className = 'annotation';
					}
				}
			}
 else
 { 
				checkboxgrp[x].checked = true; 
				//mapLnk.className = 'annotationsel'; 
				var mapArea = document.getElementsByTagName('area'); 
				var visitid = document.forms[0].VisitID.value; 
				var strAreaName = "AREA" +checkboxgrp[x].name.substring(0, parseInt(checkboxgrp[x].name.length - visitid.length)); 
				for (var y=0; y<mapArea.length; ++y) 
				{ 
					if (strAreaName == mapArea[y].id) 
					{ 
						var strAreaId = mapArea[y].id; 
						var mapLnk = document.getElementById('aEproimgCTRL' + strAreaId); 
						mapLnk.className = 'annotationsel'; 
					} 
				} 
			} 
		} 
  } 
}


function fn_LoadImageMapForRadio(strCtrlId,strCodeValues)
{
  var chkMapGrp = document.getElementsByTagName('input'); 
  var mapArea = document.getElementsByTagName('area'); 
  var visitid = document.getElementById("VisitID").value; 
	strCtrlId = strCtrlId + visitid;
	var valarr = strCodeValues.split(',');
	var flag = false;
  for (var x =0; x<chkMapGrp.length; ++x) 
	{
		if (chkMapGrp[x].type == "radio") 
		{
		if (chkMapGrp[x].name == strCtrlId)
		{
			if (chkMapGrp[x].checked) 
			{
				var strAreaName = chkMapGrp[x].id.substring(0, parseInt(chkMapGrp[x].name.length - visitid.length)); 
				for (var y=0; y<mapArea.length; ++y)
				{
						for(var z=0;z<valarr.length;z++)
						{
							if(chkMapGrp[x].value == valarr[z])
							{
								var strAreaId = mapArea[z].id;  
								var mapLnk = document.getElementById('aEproimgCTRL' + strAreaId);  
								mapLnk.className = 'annotationsel';  
								flag = true;
								break;
							}
						}
					if(flag)
						break;
					}
				}
			}
		}
	}
}

function fn_Radio(strAreaId, strCtrlId, strAreaName, strValue)
{
  var mapLnk = document.getElementById('aEproimgCTRL' + strAreaName + strAreaId);  
  var radiogrp = document.getElementsByTagName('input');  
  strCtrlId = strCtrlId + document.getElementById("VisitID").value;  
  var mapAreas = document.getElementsByTagName('area');  
  for (var y=0; y<mapAreas.length; ++y)  
	{
		var strAreaId = mapAreas[y].id; 
		var mapLnk1 = document.getElementById('aEproimgCTRL' + strAreaId);   
		mapLnk1.className = 'annotation';   
	}
	var checkIndex;   
	var clickIndex;   
	checkIndex=-1;   
	clickIndex=-1;   
  for (var x=0; x<radiogrp.length; ++x) 
  { 
		if (radiogrp[x].type == "radio")  
		{ 
			if (radiogrp[x].name == strCtrlId) 
			{ 
				if(radiogrp[x].checked) 
					checkIndex=x; 
				radiogrp[x].checked = false; 
				if (radiogrp[x].value == strValue) 
				{ 
					clickIndex=x; 
					radiogrp[x].checked = true; 
					mapLnk.className = 'annotationsel'; 
				} 
				if(checkIndex == clickIndex) 
				{ 
					radiogrp[x].checked = false; 
					mapLnk.className = 'annotation'; 
				} 
			} 
		} 
	}
}

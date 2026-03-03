<html>
<head runat="server">
<meta http-equiv="content-type" content="text-html; charset=utf-8">

<script language="javascript" type="text/javascript">
    function fn_trial() {
        var _objTrialName;

        _objTrialName = "defaulttrial"; // Change here with Trial Name

         document.hfrmdefaultpage.action = "../Portal/Login.aspx?TrialName=" + _objTrialName;
         document.hfrmdefaultpage.submit();
    }
</script>
</head>
<body onload = "fn_trial()">
<form name="hfrmdefaultpage"  method="post" action="" > 
<input type="hidden" name="hinhTrialName"> 
</form>
</body>
</html>


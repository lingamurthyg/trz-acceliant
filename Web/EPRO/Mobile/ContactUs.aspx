<%@ Page Title="" Language="C#" MasterPageFile="MobilePage.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.Mobile.ContactUs" Codebehind="ContactUs.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<title></title>
<script language="javascript" type="text/javascript">

    var NameReq = '<%= NameReq %>';
    var NameInAlphabets = '<%= NameInAlphabets %>';
    var MailReq = '<%= MailReq %>';
    var ValidMail = '<%= ValidMail %>';
    var SubjectReq = '<%= SubjectReq %>';
    var MessageBody = '<%= MessageBody %>';

    var controlPrefix = "MainContent_";
    function txtAreaMaxLength(field, maxlen) {

        var txtArea = document.getElementById(controlPrefix + field);
        if (txtArea.value.length > maxlen) {
            txtArea.value = txtArea.value.substring(0, maxlen);
        }
    }
    function Validate() 
    {
        var message = "";
        var blnFlag = false;
        var regEx;
        var validationValue = document.getElementById(controlPrefix + "tbxContactName").value;
        if (Trim(validationValue) == "") {
            document.getElementById(controlPrefix + "tbxContactName").value = "";
            //message = "Mobile number is Required. #";
            message = NameReq + " #";
        }
        else {
            // regEx = /^[a-zA-Z ']+$/;

            regEx = /^(?!(\d))(?![\-\!\@\#\$\%\^\&\*\(\)\+\_\|\:\?\>\<\;\.\/\,\"\{\}\[\]\=\~\`\\]).*$/;

            blnFlag = regEx.test(validationValue);
            if (!blnFlag) {
                message = message + NameInAlphabets + "#";
            }
        }

        var mailId = document.getElementById(controlPrefix + "tbxContactEmail");
        if (Trim(mailId.value) == "") {
            //message = message + "Mail ID is Required. #";
            document.getElementById(controlPrefix + "tbxContactEmail").value = "";
            message = message + MailReq + " #";
        }
        else {
            regEx = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z]{2,4})+$/; ;
            blnFlag = regEx.test(mailId.value);
            if (!blnFlag) {
                //message = message + "Please enter valid MailID. #";
                message = message + ValidMail + " #";
            }
        }
        var validationValue1 = document.getElementById(controlPrefix + "txtSubject").value;
        if (Trim(validationValue1) == "") {
            //message = "Mobile number is Required. #";
            document.getElementById(controlPrefix + "txtSubject").value = "";
            message = message + SubjectReq + " #";
        }
        var validationValue2 = document.getElementById(controlPrefix + "txtMessage").value;
        if (Trim(validationValue2) == "") {
            //message = "Mobile number is Required. #";
            document.getElementById(controlPrefix + "txtMessage").value = "";
            message = message + MessageBody + " #";
        }

        if (message != "") {
            //            document.getElementById(controlPrefix + "lblErrorMessage").style.dispaly = "block";
            //document.getElementById(controlPrefix + "lblErrorMessage").visible = true;
            document.getElementById(controlPrefix + "hdnValMessage").value = message;
            
            
        }
        else
        {
            document.getElementById(controlPrefix + "hdnValMessage").value = "";
        }
    }
    function Trim(s) {
        var m = s.match(/^\s*(\S+(\s+\S+)*)\s*$/);
        return (m == null) ? "" : m[1];
    }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
<table width="100%" cellpadding="0" cellspacing="0" border="0" class="contentpaneopen">
<tr>
	<td colspan="2" width="100%">
		<h5 id="h5Header" runat="server"></h5>	</td>
</tr>
<tr>
    <td colspan="2" width="100%">
        <asp:Label ID="lblErrorMessage" runat="server" Visible="false"></asp:Label>
    </td>
</tr>
<tr>
<td style="width:10%"></td>
	<td  style="width:90%">
		<div>
			<asp:Label ID="lblContactName" runat="server"></asp:Label>&nbsp;:&nbsp;*
			<br />
            <asp:TextBox ID="tbxContactName" runat="server" MaxLength="30" class="inputbox"></asp:TextBox>
			<br />
            <asp:Label ID="lblContactEmail" runat="server"></asp:Label>&nbsp;:&nbsp;*
			<br />
            <asp:TextBox ID="tbxContactEmail" runat="server"  MaxLength="30" class="inputbox"></asp:TextBox>
			<br />
             <asp:Label ID="lblSubject" runat="server"></asp:Label>&nbsp;:&nbsp;*
			<br />
            <asp:TextBox ID="txtSubject" runat="server"  MaxLength="30" class="inputbox"></asp:TextBox>
			<br />
            <asp:Label id="lblMessage" runat="server"></asp:Label>&nbsp;:&nbsp;*
			<br />
            <textarea ID="txtMessage" rows="2" cols="25" runat="server" onkeyup="txtAreaMaxLength('txtMessage',4000)"></textarea>
			<br />
            <asp:CheckBox ID="chkEmailCopy" runat="server" />
			<br />
            <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" OnClientClick="return Validate();" />
            &nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnReset" runat="server" Text="  Reset  " onclick="btnReset_Click"/>
		</div>
	<br />
	</td>
</tr>
</table>
<input type="hidden" id="hdnValMessage" runat="server" />
</asp:Content>


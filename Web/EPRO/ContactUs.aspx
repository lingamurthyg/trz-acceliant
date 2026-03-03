<%@ Page Language="C#" MasterPageFile="EproSite.master" Title="Contact Us Page" AutoEventWireup="true" Inherits="Acceliant.EPRO.ContactUs" Codebehind="ContactUs.aspx.cs" %>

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
            if (message == "") {
                document.getElementById(controlPrefix + "tbxContactName").focus();
            }
            message = NameReq + " \r\n";
        }
        else {
            //regEx = /^[a-zA-Z ']+$/;
            regEx = /^(?!(\d))(?![\-\!\@\#\$\%\^\&\*\(\)\+\_\|\:\?\>\<\;\.\/\,\"\{\}\[\]\=\~\`\\]).*$/;

            blnFlag = regEx.test(validationValue);
            if (!blnFlag) {
                if (message == "") {
                    document.getElementById(controlPrefix + "tbxContactName").focus();
                }
                message = message + NameInAlphabets + "\r\n";
            }
        }

        var mailId = document.getElementById(controlPrefix + "tbxContactEmail");
        if (Trim(mailId.value) == "") {
            document.getElementById(controlPrefix + "tbxContactEmail").value = "";
            if (message == "") {
                document.getElementById(controlPrefix + "tbxContactEmail").focus();
            }
            message = message + MailReq + " \r\n";
        }
        else {
            regEx = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z]{2,4})+$/; ;
            blnFlag = regEx.test(mailId.value);
            if (!blnFlag) {
                if (message == "") {
                    document.getElementById(controlPrefix + "tbxContactEmail").focus();
                }
                //message = message + "Please enter valid MailID. \r\n";
                message = message + ValidMail + " \r\n";
            }
        }
        var validationValue1 = document.getElementById(controlPrefix + "txtSubject").value;
        if (Trim(validationValue1) == "") {
            //message = "Mobile number is Required. \r\n";
            document.getElementById(controlPrefix + "txtSubject").value = "";
            if (message == "") {
                document.getElementById(controlPrefix + "txtSubject").focus();
            }
            message = message + SubjectReq + " \r\n";
        }
        var validationValue2 = document.getElementById(controlPrefix + "txtMessage").value;
        if (Trim(validationValue2) == "") {
            //message = "Mobile number is Required. \r\n";
            document.getElementById(controlPrefix + "txtMessage").value = "";
            if (message == "") {
                document.getElementById(controlPrefix + "txtMessage").focus();
            }
            message = message + MessageBody + " \r\n";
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
<table width="100%" cellpadding="0" cellspacing="0" border="0" class="contentpaneopen">
<tr>
	<td colspan="2" width="100%">
		<h2 id="h2Header" runat="server"></h2>	</td>
</tr>
<tr>
    <td colspan="2" width="100%">
        <asp:Label ID="lblErrorMessage" runat="server" Visible="false"></asp:Label>
    </td>
</tr>
<tr>
<td style="width:10%"></td>
	<td  style="width:90%">
	<br /><br />
		<div>
                <asp:Label ID="lblContactName" runat="server"></asp:Label> :&nbsp;<span id="Span2" style="color:red;">*</span>
			<br />
            <asp:TextBox ID="tbxContactName" runat="server" MaxLength="30" class="inputbox"></asp:TextBox>
			<br />
            <asp:Label ID="lblContactEmail" runat="server"></asp:Label> :&nbsp;<span id="Span1" style="color:red;">*</span>
			<br />
            <asp:TextBox ID="tbxContactEmail" runat="server"  MaxLength="30" class="inputbox"></asp:TextBox> 
			<br />
             <asp:Label ID="lblSubject" runat="server"></asp:Label> :&nbsp;<span id="Span3" style="color:red;">*</span>
			<br />
            <asp:TextBox ID="txtSubject" runat="server"  MaxLength="30" class="inputbox"></asp:TextBox>
			<br /><br />
            <asp:Label id="lblMessage" runat="server"></asp:Label> :&nbsp;<span id="Span4" style="color:red;">*</span>
			<br />
            <textarea ID="txtMessage" rows="10" cols="50" runat="server" onkeyup="txtAreaMaxLength('txtMessage',4000)"></textarea>
			<br />
            <asp:CheckBox ID="chkEmailCopy" runat="server" />
			<br />
			<br />
            <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" OnClientClick="return Validate();" />
            &nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnReset" runat="server"  onclick="btnReset_Click"/>
		</div>
	<br />
	</td>
</tr>
</table>
</asp:Content>


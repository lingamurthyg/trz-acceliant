<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RaiseManualQuery.aspx.cs" Inherits="Acceliant.CRF.RaiseManualQuery" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title runat="server" id="pageTitle"></title>
    <script language="javascript" src="scripts\CRF.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\Common.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script language="javascript">
        function SubmitManualQuery(txtID, message) {
            if (document.getElementById(txtID).value.length > 4000) {
                alert(message);
                return false;
            }
            return true;
        }

        function ClosePage(crfid, visitid, secid) {
            parent.document.location.href = "SectionCRF.aspx?CRFOBJECTID=" + crfid + "&VISITID=" + visitid + "&SECTIONID=" + secid;
            ClosePopup();
        }
    </script>
</head>
    <script language="javascript" type="text/javascript">
        function ClientValidationUserComments(val, args) {
            var errorMessage = document.getElementById('<%=hinhUserCommentsErrMsg.ClientID%>').value.split('|');
            var objUserComments = document.getElementById('<%=txtReason.ClientID%>');
            var Index = -1;
            var UserComments  = args.Value;
            if (args.Value.length == 0) {
                Index = 0;
            }
            else if (args.Value.length > 4000) {
                Index = 1;
            }
            if (Index == -1) {
                args.IsValid = true;
                objUserComments.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objUserComments.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
    </script>
<script type="text/javascript">
    $(document).ready(function () {
        /*dialogue box center align code*/
        jQuery.fn.center = function () {

            this.css("position", "absolute");
            this.css("top", Math.max(0, (($(window).height() - $(this).outerHeight()) / 2) + $(window).scrollTop()) + "px");
            this.css("left", Math.max(0, (($(window).width() - $(this).outerWidth()) / 2) + $(window).scrollLeft()) + "px");
            return this;
        }
        $(".dyn-color").css("background-color", "<%=strColor%>");
        $(".dyn-fore-color").css("color", "<%=strColor%>");
    });
    </script>
<body style="margin:0">
    <form id="frmManualQry" runat="server">
    <table id="ManualQrytbl" cellpadding="4" cellspacing="0" style="width:100%;" class="crfTreeBackGroundColor">
        <tr>
            <td>
                <asp:Label ID="lblHeader" runat="server"  CssClass="textbold dyn-fore-color"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
            <span>
                <asp:ValidationSummary ID="vsumUser" runat="server" CssClass="mandatory" />
            </span>
            </td>
        </tr
        <tr>
          <td>
              <asp:Label ID="lblFieldLabel" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table>
                    <tr>
                        <td>
                            <asp:Label ID="lblApprovalRequired" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td>
                            <asp:RadioButtonList ID="rdlApprovalRequired" runat="server" 
                                RepeatDirection="Horizontal" SkinID="RadioButtonList">
                                <asp:ListItem Value="1" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="0"></asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
          <td>
             <table cellpadding="0" cellspacing="0" style="width:60%;">
             <tr>
             <td colspan="2">
                <asp:Label ID="lblDescription" runat="server" SkinID="FieldBoldText"></asp:Label>
             </td>
             </tr>
             <tr>
             <td>
                <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Height="75px" 
                    width="90%"></asp:TextBox>
                <asp:hiddenfield id="hinhUserCommentsErrMsg" runat="server" />
             </td>
             <td>
            <asp:CustomValidator ID="vcstUserComments" runat="server" ClientValidationFunction="ClientValidationUserComments"
                ControlToValidate="txtReason" CssClass="mandatory" ValidateEmptyText="True" text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
             </td>
             </tr>
             </table>

            </td>
        </tr>
     
        <tr>
            <td align="left">
                <asp:Button ID="cmdSubmit" runat="server" onclick="cmdSubmit_Click"/>
            </td>
        </tr>
     
    </table>
    </form>
</body>
</html>

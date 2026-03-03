<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangeData.aspx.cs" Inherits="Acceliant.CRF.ChangeData" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title runat="server" id="pageTitle"></title>
    <script language="javascript" src="scripts\CRF.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\Common.js" type="text/javascript"></script>
     <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script language="javascript">        
        function SubmitChangeData(visitid, sectionid, mrpresent, btnID, txtID, message, editrowid, mrtablename, mrsrtablename, mrfixed, ispaper) {
            if (document.getElementById(txtID).value.length == 0) {
                alert(document.getElementById('hinhErrMsg').value);
                return false;
            }
            if (cboReason.value == "Select") {
                alert('Please select a Reason');
                return false;
            }
            if (document.getElementById(txtID).value.length > 4000) {
                alert(message);
                return false;
            }
            parent.document.getElementById("hdnChangeDataFlag").value = 'Y';
            var retval = SubmitData(visitid, sectionid, mrpresent, mrtablename, mrsrtablename, ispaper, editrowid, mrfixed);
            if (retval == true) {
                parent.document.getElementById("hdnChangeDataReason").value = document.getElementById(txtID).value;
                parent.document.getElementById(btnID).click();
                ClosePopup();
            }
            return false;
        }
    </script>
</head>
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
<body  style="margin:0">
    <form id="frmChangeData" runat="server">
    <table id="changedatatable" cellpadding="4" cellspacing="0" width="100%" style="height:150px" class="crfTreeBackGroundColor">
        <tr>
            <td>
                <asp:Label ID="lblHeader" runat="server" CssClass="textbold dyn-fore-color"></asp:Label>
            </td>
        </tr>
        <tr><td style="height:10px"></td></tr>
           <tr>
          <td>
                <asp:Label ID="lblReason" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
          <td>
              <asp:DropDownList ID="cboReason" runat="server">
              </asp:DropDownList>
            </td>
        </tr>
        <tr>
          <td>
                <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Height="134px" 
                    width="98%"></asp:TextBox>
            </td>
        </tr>
     
        <tr>
            <td align="left">
                <asp:Button ID="cmdSubmit" runat="server" SkinID="CRFButtonStyle" />
            </td>
        </tr>
     
    </table>
    <asp:HiddenField ID="hinhErrMsg" runat="server" />
    </form>
</body>
</html>

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CRFHeader.aspx.cs" Inherits="Acceliant.CRF.CRFHeader" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title runat="server" id="pageTitle"></title>
    <script language="javascript" src="..\scripts\calendar.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\partialdatecalendar.js" type="text/javascript"></script>
    <link rel='stylesheet' href='../css/calendar.css' title='calendar'/>
    <script language="javascript" src="scripts\CRF.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\Common.js" type="text/javascript"></script>
       <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script language="javascript" type="text/javascript">
        function CloseHeader() {
            if(parent.document.getElementById("hdnHeaderSubmiFlag"))
                parent.document.getElementById("hdnHeaderSubmiFlag").value = "SUBMITTED";
            ClosePopup();
        }
        function SubmitHeaderData(visitid, sectionid) {
            var retval = eval("validateForm" + sectionid)(document.forms[0], visitid);
            if (retval == false) {
                return false;
            }
            if (parent.document.getElementById("hinhHeaderSubmitStatus") != null) {
                parent.document.getElementById("hinhHeaderSubmitStatus").value = "1";
            }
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
<body style="margin:0">
    <form id="frmCRFHeader" runat="server">
     <asp:Label ID="lblScript" runat="server"></asp:Label>
    <table id="headertable" style="width:100%" cellpadding="3" cellspacing="1" class="crfTreeBackGroundColor">
        <tr>
            <td style="height:5px">
                <asp:Label ID="lblSectionHeader" runat="server" CssClass="textbold dyn-fore-color"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Button ID="cmdSubmit" runat="server" onclick="cmdSubmit_Click" SkinID="CRFButtonStyle"/>
            </td>
        </tr>
        <tr>
            <td style="height:5px">
            </td>
        </tr>
        <tr><td style="width:100%">
            <table cellpadding="3" cellspacing="1" class="dashboard_content" style="width:100%">
                <tr class="tbl_header">
                    <td colspan="3">

                        <asp:Label ID="lblHeader" runat="server"  CssClass="textbold dyn-fore-color"></asp:Label></td>
                </tr>
                <tr class="crfbgcolor">
                    <td style="width:20%">
                        <asp:Label ID="lblSite" runat="server" SkinID="FieldBoldText"></asp:Label>
                    </td>
                    <td style="width:5%">:</td>
                    <td>
                        <asp:Label ID="lblSiteVal" runat="server" SkinID="FieldText"></asp:Label></td>
                </tr>
                <tr class="crfbgcolor">
                    <td>
                        <asp:Label ID="lblScreeningID" runat="server" SkinID="FieldBoldText"></asp:Label>
                    </td>
                    <td style="width:5%">:</td>
                    <td>
                        <asp:Label ID="lblScreeningIDVal" runat="server" SkinID="FieldText"></asp:Label></td>
                </tr>
                <tr class="crfbgcolor">
                    <td>
                        <asp:Label ID="lblSubjectID" runat="server" SkinID="FieldBoldText"></asp:Label></td>
                       <td style="width:2%">:</td>
                    <td>
                        <asp:Label ID="lblSubjectIDVal" runat="server" SkinID="FieldText"></asp:Label></td>

                </tr>
                <tr class="crfbgcolor">
                    <td>
                        <asp:Label ID="lblInitials" runat="server" SkinID="FieldBoldText"></asp:Label></td>
                       <td style="width:5%">:</td>
                    <td>
                        <asp:Label ID="lblInitialsVal" runat="server" SkinID="FieldText"></asp:Label></td>
                </tr>
                <tr class="crfbgcolor">
                    <td>
                        <asp:Label ID="lblScreeningDate" runat="server" SkinID="FieldBoldText"></asp:Label></td>
                        <td style="width:5%">:</td>
                    <td>
                       <asp:Label ID="lblScreeningDateVal" runat="server" SkinID="FieldText"></asp:Label></td>
                </tr>
                <tr class="crfbgcolor">
                    <td>
                        <asp:Label ID="lblEnrollmentDate" runat="server" SkinID="FieldBoldText"></asp:Label></td>
                        <td style="width:5%">:</td>
                    <td>
                         <asp:Label ID="lblEnrollmentDateVal" runat="server" SkinID="FieldText"></asp:Label></td>
                </tr>
            </table>
       
        </td></tr>
        <tr>
        <td>
            <asp:Xml ID="xmlHeaderCRF" runat="server"></asp:Xml>
        </td>
        </tr>
    </table>
      <div id="overlay" class="overlay"></div> 
    <div id="popup" class="popup"> 
        <table cellpadding="0" cellspacing="0" class="popuptable">
            <tr>
                <td style="height:25px" align="right"><a href="#"><img src="../images/close.png" border="0" onclick="ClosePopup()"/></a>&nbsp;</td>
            </tr>
            <tr>
                <td><iframe id="ifrmPopup" frameborder="0" scrolling="auto"></iframe></td>
            </tr>
        </table>
    </div>
        <div id="tooltipper" style="display:none" class="tooltip"></div>
    </form>
</body>
</html>

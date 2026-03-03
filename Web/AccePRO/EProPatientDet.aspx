<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EProPatientDet.aspx.cs" Inherits="Acceliant.AccePRO.EProPatientDet" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<script type="text/javascript" src="../Scripts/jquery.min.js"></script>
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
<script language="javascript" type="text/javascript">
    function fnClose() {
        //window.close();
        ClosePopup();
        return false;
    }
</script>
<script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px">
    <form id="frmPatientDet" runat="server">
    <table cellpadding="4" cellspacing="0" width="100%" border="0">
        <tr>
            <td>
                <table style="width: 100%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                    <tr>
                        <td class="box_header">
                            <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 85%">
                                        <asp:Label ID="lblEproPatientInfoHeading" SkinID="DashboardText" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 3px">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                cellpadding="0" border="0">
                                <tr class="dashboard_content">
                                    <td valign="top">
                                        <table width="100%" cellpadding="2" cellspacing="2">
                    <tr>
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblFirstNameLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblFirstName" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr class="GridViewAlternatingRowStyle">
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblLastNameLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblLastName" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblSurNameLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblSurName" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr class="GridViewAlternatingRowStyle">
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblAddressLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblAddress" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblAltAddressLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblAltAddress" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr class="GridViewAlternatingRowStyle">
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblCityLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblCity" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblStateLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblState" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr class="GridViewAlternatingRowStyle">
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblZipLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblZip" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblHomePhoneLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblHomePhone" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr class="GridViewAlternatingRowStyle">
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblWorkPhoneLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblWorkPhone" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblMobileLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblMobile" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr class="GridViewAlternatingRowStyle">
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblEmailIDLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblEmailID" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblPrefMessLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblPrefMess" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr class="GridViewAlternatingRowStyle">
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblSSNLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblSSN" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblDOBLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblDOB" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr class="GridViewAlternatingRowStyle">
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblMarrStatusLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblMarrStatus" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblGenderLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblGender" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr class="GridViewAlternatingRowStyle">
                        <td class="fonth" width="50%" nowrap="nowrap">
                            <asp:Label ID="lblSiteNameLabel" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblSiteName" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" align="center">
                            <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>

                </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td class="box_footer">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
                    <tr>
                        <td>
                            <asp:Button ID="cmdClose" runat="server" />
                        </td>
                    </tr>
    </table>
    </form>
</body>
</html>

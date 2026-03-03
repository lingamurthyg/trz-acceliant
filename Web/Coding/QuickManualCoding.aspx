<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuickManualCoding.aspx.cs" Inherits="Acceliant.Coding.QuickManualCoding" %>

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
<script type="text/javascript" language="javascript">
    function CloseWindow() {
        if (document.getElementById('hinhClose').value == 1) {
            var Values = document.getElementById('hinhJobID').value + "|" + document.getElementById('hinhPaceJobID').value + "|" + document.getElementById('hinhVTermID').value + "|" + document.getElementById('hinhLLTName').value + "|" + document.getElementById('hinhCTermCode').value + "|" + document.getElementById('hinhVTerm').value + "|" + document.getElementById('hinhDictCode').value + "|QuickManualCoding";
            parent.QuickManualCodingSubmit(Values, document.getElementById('hinhEnteredValues').value);
        }
    }  
</script>
<body onload="CloseWindow()">
    <form id="form1" runat="server">
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="tdnowrap" valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 5px;">
            <td>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table width="99%" cellpadding="0" border="0" align="right">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <asp:ValidationSummary ID="vsumMessages" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="tdnowrap" valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblEnterTerm" runat="server" SkinID="FieldText"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                        <asp:TextBox ID="txtEnterTerm" runat="server" Width="50%" MaxLength="50"></asp:TextBox>
                                        &nbsp;<asp:Button ID="cmdDone" runat="server" OnClick="cmdDone_Click" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
        <asp:HiddenField ID="hinhClose" runat="server" />
        <asp:HiddenField ID="hinhValues" runat="server" />
        <asp:HiddenField ID="hinhEnteredValues" runat="server" />
        <asp:HiddenField ID="hinhDictCode" runat="server" />
        <asp:HiddenField ID="hinhVTermID" runat="server" />
        <asp:HiddenField ID="hinhLLTName" runat="server" />
        <asp:HiddenField ID="hinhVTerm" runat="server" />
        <asp:HiddenField ID="hinhJobID" runat="server" />
        <asp:HiddenField ID="hinhPaceJobID" runat="server" />
        <asp:HiddenField ID="hinhCTermCode" runat="server" />
    </form>
</body>
</html>
